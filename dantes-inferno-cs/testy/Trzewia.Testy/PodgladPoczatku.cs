using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Podgląd początku gry: otwory w przednim skraju tarasu (szyb światła, szyb liny) i wejście do drogi wiernych
/// w kopalni — kadry w chwilach, gdy ktoś przechodzi nad otworem albo wchodzi do szybu drogi
/// (TRZEWIA_PODGLAD=1; testy/wyniki/poczatek-*.png).
/// </summary>
public class PodgladPoczatku
{
    readonly ITestOutputHelper wyj;
    public PodgladPoczatku(ITestOutputHelper wyj) { this.wyj = wyj; }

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

    /// <summary>Kadr bliżej, niż pozwala gra (do oglądania stóp nad otworem).</summary>
    public static void Kadr(Sim sim, string plik, double x, double y, double zoom, int VW = 1280, int VH = 720)
    {
        var cam = new Camera(VW, VH) { x = x, y = y, zoom = zoom };
        cam.clamp(sim.world.w, sim.world.h);
        cam.zoom = zoom; cam.x = x; cam.y = y;
        var plyta = new PlytaSwiata();
        plyta.rycina.resize(VW, VH);
        using var p = new PlotnoSkia(VW, VH);
        var teraz = 5000 + sim.tick * 8.333;
        plyta.rycina.klatka(sim, cam, teraz, true);
        p.fillStyle = "#000"; p.fillRect(0, 0, VW, VH);
        plyta.Rysuj(p, sim, cam, teraz, false, 0.5);
        Assert.True(p.ZapiszPng(plik));
    }

    [Fact]
    public void Kadry()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var ziarno = double.TryParse(Environment.GetEnvironmentVariable("TRZEWIA_ZIARNO"), out var zz) ? zz : 3;
        var sim = new Sim(ziarno);
        var w = sim.world;
        var o0 = w.odcinkiDrogi[0];
        var wd = Wiadro.wiadra(sim).FirstOrDefault(q => q.szyb == true);
        var linaX = wd != null ? wd.x + 0.5 : w.szybWiadraX + 0.5;
        wyj.WriteLine($"ziarno {ziarno}: szybX {w.szybX}, szybWiadraX {w.szybWiadraX} (lina {linaX}), sala {w.salaOltarza.x0}..{w.salaOltarza.x1} × {w.salaOltarza.y0}..{w.salaOltarza.y1}");
        wyj.WriteLine($"droga 0: {o0.x0}..{o0.x1} × {o0.y0}..{o0.y1}; taras {TarasKregu.xa(sim)}..{TarasKregu.xb(sim)}, jaskinia {TarasKregu.jaskiniaX(sim)}");
        // kafle liny i schodów w wierzchu drogi
        for (var y = o0.y0 - 2; y <= o0.y0 + 6; y++)
        {
            var wiersz = "";
            for (var x = o0.x0 - 4; x <= o0.x1 + 4; x++)
            {
                var i = w.idx(x, y);
                wiersz += w.lina[i] == 1 ? 'L' : w.schody[i] == 1 ? 'S' : w.solid(x, y) ? '#' : '.';
            }
            wyj.WriteLine($"  y {y}: {wiersz}");
        }
        Kadr(sim, Path.Combine(katalog, "poczatek-sala.png"), (w.salaOltarza.x0 + w.salaOltarza.x1) / 2.0 - 6, w.salaOltarza.y1 - 3, 26);
        Kadr(sim, Path.Combine(katalog, "poczatek-taras-otwory.png"), (w.szybX + linaX) / 2, World.SURFACE_Y - 3, 34);

        var nad = 0; var wDrodze = 0;
        double nastNad = 0, nastDroga = 0;
        while (sim.tick < 8 * 7200 && sim.ending == null && (nad < 6 || wDrodze < 8))
        {
            Krok(sim);
            if (sim.tick % 6 != 0) continue;
            foreach (var c in sim.creatures)
            {
                if (c.dead || Lud.rolaPostaci(c) == null) continue;
                // taras: przy przednim skraju nad otworem szybu światła albo liny
                if (c.gl is double g && g < 1.2 && nad < 6 && sim.tick >= nastNad
                    && (Math.Abs(c.x - (w.szybX + 0.5)) < 1.6 || Math.Abs(c.x - linaX) < 1.2))
                {
                    nad++; nastNad = sim.tick + 240;
                    var plik = Path.Combine(katalog, $"poczatek-nad-otworem-{nad}.png");
                    Kadr(sim, plik, c.x, c.y - 1, 34);
                    wyj.WriteLine($"nad otworem {nad}: tik {sim.tick} {Lud.rolaPostaci(c)} x={c.x:F2} gl={g:F2} y={c.y} taras={c.taras} zamiar={c.zamiar}");
                }
                // kopalnia: w wierzchu szybu drogi wiernych, nad pustką
                if (c.gl == null && c.x >= o0.x0 - 1 && c.x <= o0.x1 + 1 && c.y >= o0.y0 - 1 && c.y <= o0.y0 + 6 && wDrodze < 8 && sim.tick >= nastDroga)
                {
                    var fx = Math.Floor(c.x); var fy = Math.Floor(c.y);
                    var podSpodem = w.inb(fx, fy + 1) && !w.solid(fx, fy + 1);
                    if (!podSpodem) continue;
                    wDrodze++; nastDroga = sim.tick + 30;
                    var plik = Path.Combine(katalog, $"poczatek-droga-{wDrodze}.png");
                    Kadr(sim, plik, c.x, c.y, 40);
                    var i = w.idx(fx, fy);
                    wyj.WriteLine($"droga {wDrodze}: tik {sim.tick} {Lud.rolaPostaci(c)} x={c.x:F2} y={c.y} lina={w.lina[i]} schody={w.schody[i]} wspina={c.wspina} job={c.job} zamiar={c.zamiar}");
                }
            }
        }
        wyj.WriteLine($"koniec: tik {sim.tick}, nad otworem {nad}, w drodze {wDrodze}");
    }
    /// <summary>
    /// Sekwencje kadrów (TRZEWIA_PODGLAD=1, TRZEWIA_SEKWENCJA=1): ktoś wchodzi z sali do szybu drogi wiernych (gdy szyb ma już
    /// kilka kafli), ktoś przechodzi przy otworze szybu światła i ktoś wychodzi z liny na taras — co kilka tików, kamera za nim
    /// (testy/wyniki/sekw-*.png i dziennik pozycji).
    /// </summary>
    [Fact]
    public void Sekwencje()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1" || Environment.GetEnvironmentVariable("TRZEWIA_SEKWENCJA") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        foreach (var f in Directory.GetFiles(katalog, "sekw-*.png")) File.Delete(f);
        var ziarno = double.TryParse(Environment.GetEnvironmentVariable("TRZEWIA_ZIARNO"), out var zz) ? zz : 3;
        var sim = new Sim(ziarno);
        var w = sim.world;
        var o0 = w.odcinkiDrogi[0];
        var sp = BudowaSchodow.spirala(sim, o0);
        var wd = Wiadro.wiadra(sim).FirstOrDefault(q => q.szyb == true);
        var linaX = wd != null ? wd.x + 0.5 : w.szybWiadraX + 0.5;
        var dr = BudowaSchodow.pozycjaDrabiny(sp);
        wyj.WriteLine($"drabina x={dr.x:F2} głębia {dr.glebia:F2}; szyb drogi {o0.x0}..{o0.x1}, ys {sp.ys}");
        // rodzaj → (ile sekwencji zostało, numer kadru)
        var zostalo = new Dictionary<string, int> { ["droga"] = 2, ["swiatlo"] = 2, ["lina"] = 2 };
        string? rodzaj = null; Creature? sledzony = null; var kadr = 0; double koniec = 0; var nr = new Dictionary<string, int>();
        var poprzX = new Dictionary<double, double>();
        while (sim.tick < 8 * 7200 && sim.ending == null && (zostalo.Values.Any(v => v > 0) || rodzaj != null))
        {
            Krok(sim);
            if (rodzaj == null && sim.tick % 6 == 0)
            {
                var glab = BudowaSchodow.dolDrabiny(sim, 0) - sp.ys;
                foreach (var c in sim.creatures)
                {
                    if (c.dead || Lud.rolaPostaci(c) == null) continue;
                    string? r = null;
                    if (zostalo["droga"] > 0 && glab >= 6 && c.gl == null && c.x >= o0.x1 + 1 && c.x < o0.x1 + 2.5 && Math.Floor(c.y) == sp.ys - 1 && c.droga != null
                        && c.droga.Any(i => i % w.w >= o0.x0 && i % w.w <= o0.x1 && Math.Floor(i / w.w) > sp.ys + 1)) r = "droga";
                    else if (zostalo["swiatlo"] > 0 && c.gl is double g && g < 3 && Math.Abs(c.x - (w.szybX + 0.5)) < 4.5 && Math.Abs(c.x - (w.szybX + 0.5)) > 3.5
                        && poprzX.TryGetValue(c.id, out var px) && Math.Abs(c.x - (w.szybX + 0.5)) < Math.Abs(px - (w.szybX + 0.5)) - 0.05) r = "swiatlo";
                    else if (zostalo["lina"] > 0 && c.gl == null && Math.Abs(c.x - linaX) < 0.3 && c.y < World.SURFACE_Y + 2 && c.y > World.SURFACE_Y - 0.5 && (c.taras == "w_gore" || c.poTrupa == "w_gore")) r = "lina";
                    if (r == null) { poprzX[c.id] = c.x; continue; }
                    rodzaj = r; sledzony = c; kadr = 0; koniec = sim.tick + (r == "droga" ? 200 : 240);
                    nr[r] = nr.TryGetValue(r, out var n0) ? n0 + 1 : 1;
                    zostalo[r]--;
                    wyj.WriteLine($"— {r} {nr[r]}: tik {sim.tick}, {Lud.rolaPostaci(c)} {c.id}, zamiar: {c.zamiar}");
                    break;
                }
            }
            if (rodzaj != null && sledzony != null && sim.tick % 5 == 0)
            {
                var c = sledzony;
                var plik = Path.Combine(katalog, $"sekw-{rodzaj}{nr[rodzaj]}-{kadr++:D3}.png");
                var zoom = rodzaj == "droga" ? 40 : 34;
                double kx = rodzaj == "droga" ? (o0.x0 + o0.x1) / 2.0 + 1.5 : c.x, ky = rodzaj == "droga" ? sp.ys + 1 : World.SURFACE_Y - 2;
                Kadr(sim, plik, kx, ky, zoom, 800, 450);
                var fx = Math.Floor(c.x); var fy = Math.Floor(c.y);
                var ns = Schody.naSchodach(sim, c);
                wyj.WriteLine($"  {kadr - 1:D3} tik {sim.tick} x={c.x:F2} y={c.y:F2} gl={(c.gl is double gg ? gg.ToString("F2") : "-")} schody={(w.inb(fx, fy) ? w.schody[w.idx(fx, fy)] : 0)} stoi={Droga.stoi(sim, fx, fy)} rys={(ns == null ? "-" : ns.tryb + " dx=" + ns.dx.ToString("F2"))} zamiar={c.zamiar}");
                if (sim.tick >= koniec || c.dead) { rodzaj = null; sledzony = null; }
            }
        }
        wyj.WriteLine($"koniec: tik {sim.tick}");
    }

    /// <summary>
    /// Obejście otworów (TRZEWIA_PODGLAD=1): grabarz z rozkazem „taras” idzie przy przednim skraju spod liny na drugą stronę
    /// szybu światła i z powrotem — kadr co 8 tików, kamera za nim (testy/wyniki/obejscie-*.png).
    /// </summary>
    [Fact]
    public void Obejscie()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        foreach (var f in Directory.GetFiles(katalog, "obejscie-*.png")) File.Delete(f);
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        p.faza = "jaskinia"; p.od = sim.tick; p.polowanieDo = sim.tick + 1e6; p.czujnosc = 0;
        var c = sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == "robotnik");
        Polecenia.przerwij(sim, c);
        c.poTrupa = null; c.taras = "chodzi"; c.hunger = 0;
        var otw = TarasKregu.otwory(sim);
        double prawo = otw.Max(o => o.x1) + 2.5, lewo = otw.Min(o => o.x0) - 2.5;
        TarasKregu.postaw(sim, c, prawo, 0.3);
        var kadr = 0;
        foreach (var cel in new[] { lewo, prawo })
        {
            c.polecenie = new Polecenie { typ = "taras", x = cel, y = World.SURFACE_Y - 1, g = 0.3, od = sim.tick, na = false };
            for (int i = 0; i < 2000 && c.polecenie?.na != true; i++)
            {
                sim.step();
                if (sim.tick % 8 != 0) continue;
                Kadr(sim, Path.Combine(katalog, $"obejscie-{kadr++:D3}.png"), c.x, World.SURFACE_Y - 2.5, 34, 800, 450);
                wyj.WriteLine($"  {kadr - 1:D3} tik {sim.tick} x={c.x:F2} g={c.gl:F2} nad otworem={TarasKregu.nadOtworem(sim, c.x, c.gl ?? 0, 0)}");
            }
        }
    }
}
