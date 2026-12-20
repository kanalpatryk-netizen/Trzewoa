using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Film o łbach Cerbera na linach: spadają, dwaj najsilniejsi wiążą je, wloką, niosą tobół, spuszczają w szyb i zrzucają
/// do ostatniej krypty. TRZEWIA_FILM_LBY=katalog — klatki JPG (30 na sekundę; nudne odcinki drogi szybciej);
/// TRZEWIA_KADRY_LBY=1 — tylko kadry w kluczowych chwilach (testy/wyniki/lby-*.png).
/// </summary>
public class FilmLbow
{
    readonly ITestOutputHelper wyj;
    public FilmLbow(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class Dane : Rdzen.IDaneGry
    {
        readonly string folder;
        public Dane(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    static void Krok(Sim sim)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
    }

    [Fact]
    public void Film()
    {
        var film = Environment.GetEnvironmentVariable("TRZEWIA_FILM_LBY");
        var kadry = Environment.GetEnvironmentVariable("TRZEWIA_KADRY_LBY") == "1";
        if (film == null && !kadry) return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var wyniki = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(wyniki);
        if (film != null) Directory.CreateDirectory(film);

        var sim = new Sim(double.TryParse(Environment.GetEnvironmentVariable("TRZEWIA_ZIARNO"), out var zz) ? zz : 8);
        while (sim.ending == null && sim.tick < 45 * 7200 && sim.lud.pomnik?.faza != "otwarty") Krok(sim);
        Assert.Equal("otwarty", sim.lud.pomnik?.faza);
        // Cerber pada na środku tarasu; łby spadają jeden po drugim
        var p = Zapasy.powierzchnia(sim);
        double cx = TarasKregu.jaskiniaX(sim) + 9, cg = 6;
        p.x = cx; p.g = cg; p.xPoprz = cx; p.gPoprz = cg; p.zwrot = 1;
        p.sciete = new List<double>(); p.scieteTik = new List<double>();
        var k = 0;
        foreach (var nr in CerberTarasu.KOLEJNOSC)
        {
            p.sciete.Add(nr); p.scieteTik.Add(sim.tick + 70 * k);
            var (hx, hg) = CerberTarasu.glowa(p);
            LbyNaLinach.spadl(sim, nr, hx, hg, p.x, p.g, p.zwrot);
            var L0 = Zapasy.powierzchnia(sim).lby!;
            L0.tik[^1] = sim.tick + 70 * k;
            k++;
        }
        p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
        var L = p.lby!;

        // kamera: płynnie za tym, co się dzieje
        double kx = cx, ky = TarasKregu.yNaTarasie(sim, cx, cg) - 1.5, kzoom = 70;
        (double x, double y, double zoom) cel()
        {
            Creature? A = L.kto.Count > 0 ? sim.creatureById(L.kto[0].id) : null;
            Creature? B = L.kto.Count > 1 ? sim.creatureById(L.kto[1].id) : null;
            var xo = LbyNaLinach.xOtworu(sim);
            var (ox, oy) = OfiaraZGlow.miejsceOfiary(sim);
            switch (L.faza)
            {
                case "leza":
                case "zbieraja":
                case "wiaza":
                {
                    var xs = new List<(double x, double y)>();
                    for (var i = 0; i < L.nr.Count; i++) xs.Add((L.x[i], TarasKregu.yNaTarasie(sim, L.x[i], L.g[i])));
                    foreach (var c in new[] { A, B }) if (c != null && c.gl != null) xs.Add((c.x, c.y));
                    return (xs.Average(q => q.x), xs.Average(q => q.y) - 1.5, 70);
                }
                case "dzwigaja": case "niosa":
                    return (L.tx, TarasKregu.yNaTarasie(sim, L.tx, L.tg) - 1.5, 70);
                case "spuszcza":
                    return (L.wx, L.wy - 2, 50);
                case "schodza":
                    return A != null ? (A.x, A.y - 1, 60) : (L.wx, L.wy, 60);
                case "dzwigaja_dol": case "niosa_dol":
                    return (L.wx, L.wy - 1, 70);
                default:
                {
                    // po puszczeniu kamera zjeżdża za tobołem do ołtarza
                    var m = Pomnik.miejscePomnika(sim);
                    var u = L.faza == "wrzucone" ? (sim.tick - L.od) / LbyNaLinach.T_RZUT : 0;
                    var dol = sim.lud.pomnik?.faza is "ofiara" or "zapada" ? Math.Clamp((u - 0.6) / 0.5, 0, 1) : 0;
                    if (sim.lud.pomnik?.faza == "zapada") dol = 1;
                    return (xo, oy + 1.5 + (m.y - 2 - oy - 1.5) * dol, 60 - 12 * dol);
                }
            }
        }

        // kamera bliżej niż pozwala gra (zbliżenie do filmu); rycina w tej samej skali
        var plyta = new PlytaSwiata();
        PlotnoSkia rysuj(int VW, int VH)
        {
            var zoom = kzoom * VW / 1600.0;
            var cam = new Camera(VW, VH) { x = kx, y = ky, zoom = zoom };
            cam.clamp(sim.world.w, sim.world.h);
            cam.zoom = zoom; cam.x = kx; cam.y = ky;
            plyta.rycina.resize(VW, VH);
            var pl = new PlotnoSkia(VW, VH);
            var teraz = 5000 + sim.tick * 8.333;
            plyta.rycina.klatka(sim, cam, teraz, true);
            pl.fillStyle = "#000"; pl.fillRect(0, 0, VW, VH);
            plyta.Rysuj(pl, sim, cam, teraz, false, 0.5);
            return pl;
        }

        var klatek = 0;
        var kadryZrobione = new HashSet<string>();
        void kadr(string nazwa)
        {
            if (!kadry || !kadryZrobione.Add(nazwa)) return;
            using var pl = rysuj(1600, 900);
            Assert.True(pl.ZapiszPng(Path.Combine(wyniki, $"lby-{nazwa}.png")));
            wyj.WriteLine($"kadr {nazwa}: tik {sim.tick} faza {L.faza}");
        }
        void klatka()
        {
            var (tx, ty, tz) = cel();
            if (klatek == 0) { kx = tx; ky = ty; kzoom = tz; }
            // skok (np. z tarasu na dół) — szybciej
            var a = Math.Abs(tx - kx) + Math.Abs(ty - ky) > 25 ? 0.25 : 0.07;
            kx += (tx - kx) * a; ky += (ty - ky) * a; kzoom += (tz - kzoom) * 0.05;
            if (film != null)
            {
                using var pl = rysuj(1280, 720);
                Assert.True(pl.ZapiszJpg(Path.Combine(film, $"k{klatek:D5}.jpg"), 88));
            }
            klatek++;
        }

        // tiki na klatkę: przy pracy rąk — jak w grze (4 = 30 kl./s), w drodze — szybciej
        double tikiNaKlatke()
        {
            var co = L.kto.Count > 0 ? L.kto[0].co : "";
            switch (L.faza)
            {
                case "leza": return sim.tick - L.tik[^1] < 200 ? 3 : 16;
                case "zbieraja": return co is "wiaze_leb" ? 6 : 10;
                case "wiaza": return 8;
                case "dzwigaja": case "dzwigaja_dol": return 4;
                case "niosa": case "niosa_dol": case "schodza": return 14;
                case "spuszcza": return 8;
                case "na_miejscu": return 10;
                default: return 4;
            }
        }

        var od = sim.tick;
        double nastepna = sim.tick;
        double? koniecPo = null;
        var limit = sim.tick + 12 * 7200;
        while (sim.tick < limit)
        {
            Krok(sim);
            var f = sim.lud.pomnik?.faza;
            if (sim.tick >= nastepna) { klatka(); nastepna = sim.tick + tikiNaKlatke(); }
            if (L.faza == "leza" && sim.tick - od == 60) kadr("1-spadaja");
            if (L.faza == "zbieraja" && L.kto.Any(n => n.co == "wiaze_leb") && sim.tick % 4 == 0) kadr("2-wiaze-leb");
            if (L.faza == "zbieraja" && L.kto.Any(n => n.co == "wlecze") && sim.tick % 4 == 0 && L.kto.First(n => n.co == "wlecze") is { } w && sim.tick - w.od > 120) kadr("3-wlecze");
            if (L.faza == "wiaza" && L.od >= 0 && sim.tick - L.od == 500) kadr("4-wiaza");
            if (L.faza == "dzwigaja" && sim.tick - L.od == 60) kadr("5-dzwiga");
            if (L.faza == "niosa" && sim.tick - L.od == 400) kadr("6-niosa");
            if (L.faza == "spuszcza" && sim.tick - L.od == 60) kadr("7-spuszcza");
            if (L.faza == "niosa_dol" && sim.tick - L.od == 300) kadr("8-niosa-dol");
            if (L.faza == "wrzucone" && sim.tick - L.od == 200) kadr("9-rozhustuje");
            if (L.faza == "wrzucone" && sim.tick - L.od == 330) kadr("10-leci");
            if (f == "ofiara" && sim.tick - sim.lud.pomnik!.od == 1500) kadr("11-ofiara");
            if (f == "zapada") koniecPo ??= sim.tick + 400;
            if (sim.tick >= koniecPo || sim.ending != null) break;
        }
        wyj.WriteLine($"klatek {klatek}, {(sim.tick - od) / 120:F0} s gry, koniec {sim.ending}");
    }
}
