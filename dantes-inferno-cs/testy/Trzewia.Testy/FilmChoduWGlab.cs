using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Film poglądowy: chodzenie w głąb pod ziemią i światło z mrokiem (Symulacja/ChodWGlab.cs) — lud rozchodzi się
/// po głębi sali, rozkaz kliknięciem w posadzkę w głębi, grabarz z pochodnią, postać w mroku. Klatki JPEG 1280×720 do
/// testy/wyniki/film-chodu/SCENA/ (TRZEWIA_FILM=1, wybór scen: TRZEWIA_SCENY=G,H,I,J). Film składa się ffmpeg-iem.
/// </summary>
public class FilmChoduWGlab
{
    readonly ITestOutputHelper wyj;
    public FilmChoduWGlab(ITestOutputHelper wyj) { this.wyj = wyj; }
    const int VW = 1280, VH = 720;

    sealed class Dane : Rdzen.IDaneGry
    {
        readonly string folder;
        public Dane(string folder) { this.folder = folder; }
        public Stream? Otworz(string s) { var p = Path.Combine(folder, s.Replace('/', Path.DirectorySeparatorChar)); return File.Exists(p) ? File.OpenRead(p) : null; }
    }

    static void krok(Sim sim) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
    static void doTiku(Sim sim, double tik) { while (sim.tick < tik && sim.ending == null) krok(sim); }

    /// <summary>Zaznaczenie i rozkazy na mapie — jak w grze (złoty pierścień, proporczyk, nić do celu).</summary>
    sealed class Warstwy : IWarstwySterowania
    {
        readonly Sim sim;
        public readonly List<double> zaznaczeni = new();
        public Warstwy(Sim sim) { this.sim = sim; }
        public double? wybrany => null;
        public void podglad(IPlotno ctx, Camera cam, double teraz) { }
        public void zaznaczenie(IPlotno ctx, Camera cam, double teraz) => Druzyna.rysujZaznaczenie(ctx, sim, cam, teraz, zaznaczeni);
        public void polecenia(IPlotno ctx, Camera cam, double teraz) => Druzyna.rysujPoleceniaNaMapie(ctx, sim, cam, teraz, zaznaczeni, null);
        public void znacznikiLudu(IPlotno ctx, Camera cam, double teraz) { }
        public void rozkazy(IPlotno ctx, Camera cam, double teraz) { }
        public void cel(IPlotno ctx, Camera cam, double teraz) { }
    }

    sealed class Nagrywarka
    {
        readonly PlytaSwiata plyta = new PlytaSwiata();
        readonly PlotnoSkia p = new PlotnoSkia(VW, VH);
        readonly string katalog;
        public int n;
        public double x, y, zoom;
        bool pierwsza = true;
        public Camera cam = new Camera(VW, VH);
        public Nagrywarka(string katalog)
        {
            this.katalog = katalog;
            if (Directory.Exists(katalog)) Directory.Delete(katalog, true);
            Directory.CreateDirectory(katalog);
            plyta.rycina.resize(VW, VH);
        }

        /// <summary>Kamera tej klatki (przed krokiem symulacji — żeby klik liczył się na tym, co widać).</summary>
        public Camera Ustaw(Sim sim, double tx, double ty, double tz, double gladko)
        {
            if (pierwsza) { x = tx; y = ty; zoom = tz; pierwsza = false; }
            else { x += (tx - x) * gladko; y += (ty - y) * gladko; zoom += (tz - zoom) * gladko; }
            cam = new Camera(VW, VH) { x = x, y = y, zoom = zoom };
            cam.clamp(sim.world.w, sim.world.h);
            return cam;
        }

        public void Klatka(Sim sim, string podpis, IWarstwySterowania? warstwy = null, Action<IPlotno>? nad = null, string? podpis2 = null)
        {
            var teraz = 5000 + n * 1000.0 / 30;
            plyta.rycina.klatka(sim, cam, teraz, true);
            p.setTransform(1, 0, 0, 1, 0, 0);
            p.fillStyle = "#000"; p.fillRect(0, 0, VW, VH);
            plyta.Rysuj(p, sim, cam, teraz, false, 0.5, sterowanie: warstwy);
            nad?.Invoke(p);
            // podpis sceny przez pierwsze 3,5 s, drugi napis (co się dzieje) — póki jest
            if (n < 105)
            {
                var a = Math.Min(1, Math.Min(n / 15.0, (105 - n) / 20.0));
                napis(podpis, VH - 40, 30, a);
            }
            if (podpis2 != null) napis(podpis2, n < 105 ? VH - 84 : VH - 40, 24, 1);
            Assert.True(p.ZapiszJpg(Path.Combine(katalog, $"k{n:D5}.jpg"), 90));
            n++;
        }

        void napis(string t, double y, int px, double a)
        {
            p.save();
            p.globalAlpha = a;
            p.font = $"italic {px}px {Ink.SERIF}"; p.textAlign = "left"; p.textBaseline = "bottom";
            p.fillStyle = "rgba(0,0,0,0.65)"; p.fillText(t, 42, y + 2);
            p.fillStyle = "rgb(232,206,160)"; p.fillText(t, 40, y);
            p.restore();
        }
    }

    /// <summary>Kursor i fala w miejscu kliknięcia (k: 0…1 od kliknięcia).</summary>
    static void klik(IPlotno ctx, double x, double y, double k)
    {
        ctx.save();
        if (k < 1)
        {
            ctx.strokeStyle = Barwa.Rgba(246, 216, 142, 0.9 * (1 - k));
            ctx.lineWidth = 2.5;
            var r = 8 + k * 34;
            ctx.beginPath(); ctx.ellipse(x, y, r, r * 0.45, 0, 0, Math.PI * 2); ctx.stroke();
        }
        // strzałka kursora
        var s = k < 0.15 ? 0.85 : 1;
        ctx.translate(x, y); ctx.scale(s, s);
        ctx.beginPath();
        ctx.moveTo(0, 0); ctx.lineTo(0, 22); ctx.lineTo(5.5, 17); ctx.lineTo(9.5, 26); ctx.lineTo(13, 24.5); ctx.lineTo(9, 15.5); ctx.lineTo(16, 15.5); ctx.closePath();
        ctx.fillStyle = "rgba(250,240,220,0.97)"; ctx.fill();
        ctx.strokeStyle = "rgba(20,12,8,0.95)"; ctx.lineWidth = 1.6; ctx.stroke();
        ctx.restore();
    }

    static Creature? postac(Sim sim, string rola) => sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == rola);

    [Fact]
    public void Nagraj()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_FILM") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        Rdzen.SettingsStore.ustawienia.jasnosc = 1.8;
        Fonts.zaladujKroje();
        var sceny = (Environment.GetEnvironmentVariable("TRZEWIA_SCENY") ?? "G,H,I,J").Split(',');
        var baza = Path.Combine(Sciezka.Testy, "wyniki", "film-chodu");
        const int S = 30;

        if (sceny.Contains("G"))
        {
            // początek partii: szóstka schodzi do sali i rozchodzi się po całej głębi posadzki
            var sim = new Sim(3); doTiku(sim, 20);
            var r = new Nagrywarka(Path.Combine(baza, "G"));
            var s = sim.world.salaStart;
            for (int i = 0; i < 10 * S; i++)
            {
                r.Ustaw(sim, s.x + 1, s.y - 2.2, 22 + i * 0.01, 1);
                for (int k = 0; k < 4; k++) krok(sim);
                r.Klatka(sim, "Lud chodzi po całej głębi sali");
            }
        }
        if (sceny.Contains("H"))
        {
            // rozkaz kliknięciem: mnich idzie w głąb, pod tylną ścianę, potem do przodu
            var sim = new Sim(3); doTiku(sim, 1500);
            var r = new Nagrywarka(Path.Combine(baza, "H"));
            var s = sim.world.salaStart;
            var c = sim.creatures.Where(q => !q.dead && Lud.rolaPostaci(q) == "pobozny").OrderBy(q => Math.Abs(q.x - s.x)).First();
            var w = new Warstwy(sim);
            w.zaznaczeni.Add(c.id);
            double kx = 0, ky = 0; var kn = -1000; string? co = null;
            var cam = r.Ustaw(sim, s.x + 1, s.y - 2.2, 23, 1);
            void kliknij(double wx, double wy, double d, string opis)
            {
                var (ex, ey, _) = Glebia3D.ekran(sim, cam, wx, wy, d);
                var pod = Glebia3D.posadzkaPod(sim, cam, ex, ey);
                Assert.NotNull(pod);
                var wr = Polecenia.wydajGrupie(sim, new[] { c.id }, pod.Value.x, pod.Value.y, pod.Value.d);
                wyj.WriteLine($"klik ({ex:0},{ey:0}) → kafel ({pod.Value.x},{pod.Value.y}) głębia {pod.Value.d:0.00}, przyjęli {wr.przyjeli}");
                kx = ex; ky = ey; kn = r.n; co = opis;
            }
            for (int i = 0; i < 16 * S; i++)
            {
                cam = r.Ustaw(sim, s.x + 1, s.y - 2.2, 23, 1);
                if (i == 25) kliknij(c.x + 6.5, s.y + 1 - 0.02, Glebia.GLEBIA - 0.9, "klik w posadzkę pod tylną ścianą — idzie tam, w głąb");
                if (i == 8 * S) kliknij(c.x - 9.5, s.y + 1 - 0.02, 0.4, "klik przy przednim skraju — wraca do przodu");
                for (int k = 0; k < 3; k++) krok(sim);
                var t = (r.n - kn) / 24.0;
                r.Klatka(sim, "Rozkaz: klik w posadzkę w głębi", w, ctx => { if (t < 2.2) klik(ctx, kx, ky, Math.Min(1, t)); }, r.n - kn < 4 * S ? co : null);
            }
            wyj.WriteLine($"mnich #{c.id}: głębia {c.gd:0.00}");
        }
        if (sceny.Contains("I"))
        {
            // grabarz przy przodku: pochodnia wisi na swojej głębokości (na skale za plecami — pod tylną ścianą)
            var sim = new Sim(3);
            double tik = -1, kto = -1;
            while (sim.tick < 60000 && tik < 0)
            {
                krok(sim);
                if (sim.tick < 4000) continue;
                foreach (var q in sim.creatures)
                    if (!q.dead && q.kopFaza == "wiesza" && Stworzenia.miejscePochodni(sim.world, q).strona == 0) { tik = sim.tick; kto = q.id; break; }
            }
            wyj.WriteLine($"grabarz #{kto} wiesza pochodnię pod tylną ścianą w tiku {tik}");
            Assert.True(tik > 0);
            var sim2 = new Sim(3); doTiku(sim2, tik - 300);
            var c = sim2.creatureById(kto)!;
            var r = new Nagrywarka(Path.Combine(baza, "I"));
            for (int i = 0; i < 11 * S; i++)
            {
                r.Ustaw(sim2, c.x, c.y - 1.6, 27, 0.06);
                for (int k = 0; k < 3; k++) krok(sim2);
                var opis = c.kopFaza == "wiesza" ? "idzie pod tylną ścianę i wiesza tam pochodnię" : c.kopFaza == null && c.pochodnia != null ? "pochodnia świeci kulą z tej głębokości, na której wisi" : null;
                r.Klatka(sim2, "Grabarz i jego pochodnia", podpis2: opis);
            }
        }
        if (sceny.Contains("J"))
        {
            // postać w mroku: ciemny sierp przy głowie i „ciemno… ciemno…” — szukamy chwili, w której ktoś naprawdę
            // zamamrotał, i zaczynamy scenę 4,5 s wcześniej (2 tiki na klatkę), żeby myśl wypadła w środku sceny
            var sim = new Sim(3);
            double tik = -1, kto = -1;
            while (sim.tick < 120000 && tik < 0)
            {
                krok(sim);
                if (sim.tick < 9000) continue;
                foreach (var e in sim.efekty)
                {
                    if (e.t > 1 || e.tekst != ChodWGlab.MAMROTANIE) continue;
                    var q = sim.creatures.FirstOrDefault(q => !q.dead && q.x == e.x && Math.Abs(q.y - 0.6 - e.y) < 1e-9);
                    if (q != null && Lud.rolaPostaci(q) != null) { tik = sim.tick; kto = q.id; break; }
                }
            }
            wyj.WriteLine($"#{kto} mamrocze w mroku w tiku {tik}");
            Assert.True(tik > 0);
            const int NA_KLATKE = 2;
            var sim2 = new Sim(3); doTiku(sim2, tik - (int)(4.5 * S) * NA_KLATKE);
            var c = sim2.creatureById(kto)!;
            var r = new Nagrywarka(Path.Combine(baza, "J"));
            for (int i = 0; i < 10 * S; i++)
            {
                r.Ustaw(sim2, c.x, c.y - 1.2, 46, 0.07);
                for (int k = 0; k < NA_KLATKE; k++) krok(sim2);
                var mrok = ChodWGlab.wMroku(sim2, c);
                r.Klatka(sim2, "W mroku pracuje się wolniej, a obłęd rośnie dwa razy szybciej",
                    podpis2: i > 3.5 * S ? (mrok ? $"{Lud.NAZWA_ROLI[Lud.rolaPostaci(c)!]}: w mroku — ciemny sierp przy głowie" : $"{Lud.NAZWA_ROLI[Lud.rolaPostaci(c)!]}: w świetle") : null);
            }
        }
    }
}
