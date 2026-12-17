using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Podgląd tarasu kręgu (taras w trzech wymiarach, jaskinia Cerbera) — zrzuty do oka, bez porównania.
/// Uruchamia się tylko z TRZEWIA_PODGLAD=1 (zapis do testy/wyniki/taras-*.png).
/// </summary>
public class PodgladTarasu
{
    readonly ITestOutputHelper wyj;
    public PodgladTarasu(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class DaneZFolderu : Rdzen.IDaneGry
    {
        readonly string folder;
        public DaneZFolderu(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    /// <summary>Symulacja przewinięta do tiku (z botem) — wspólna dla zrzutów.</summary>
    public static Sim Przewin(double ziarno, double tik)
    {
        var sim = new Sim(ziarno);
        while (sim.tick < tik && sim.ending == null) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
        return sim;
    }

    public static void Zrzut(Sim sim, string plik, double x, double y, double zoom, int VW = 1600, int VH = 900, double teraz = 5000, bool hud = false)
    {
        var cam = new Camera(VW, VH) { x = x, y = y, zoom = zoom };
        cam.clamp(sim.world.w, sim.world.h);
        var plyta = new PlytaSwiata();
        plyta.rycina.resize(VW, VH);
        using var p = new PlotnoSkia(VW, VH);
        plyta.rycina.klatka(sim, cam, teraz, true);
        p.fillStyle = "#000"; p.fillRect(0, 0, VW, VH);
        plyta.Rysuj(p, sim, cam, teraz, false, 0.5);
        if (hud) for (var i = 0; i < 40; i++) HudCerbera.rysuj(i == 39 ? p : new PlotnoSkia(4, 4), sim, cam, new Plate { x = 0, y = 0, w = VW, h = VH }, teraz);
        Assert.True(p.ZapiszPng(plik));
    }

    [Fact]
    public void Zrzuty()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var tik = double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_TIK") ?? "6000");
        var sim = Przewin(3, tik);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var w = sim.world;
        foreach (var (nazwa, x, y, zoom) in new[] { ("szeroko", w.w * 0.42, 4.0, 9.0), ("blisko", w.w * 0.36, 7.0, 16.0), ("lina", w.szybWiadraX, 7.0, 14.0) })
        {
            var plik = Path.Combine(katalog, $"taras-{nazwa}.png");
            Zrzut(sim, plik, x, y, zoom);
            wyj.WriteLine($"{nazwa} → {plik}");
        }

        // łeb wychylony z jaskini: oko czujności otwarte w trzech czwartych
        var p = Zapasy.powierzchnia(sim);
        var jx = TarasKregu.jaskiniaX(sim);
        if (p.faza == "jaskinia")
        {
            p.czujnosc = 0.75;
            Zrzut(sim, Path.Combine(katalog, "taras-leb.png"), jx, 1.0, 18.0, hud: true);
        }

        // walka: rycerz i grabarze na tarasie przed jaskinią, Cerber wypada i goni
        var lud = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();
        var walczacy = lud.Where(c => Lud.rolaPostaci(c) != "pobozny").Take(3).ToList();
        for (var i = 0; i < walczacy.Count; i++)
        {
            var c = walczacy[i];
            Polecenia.przerwij(sim, c);
            c.taras = "chodzi"; c.poTrupa = null;
            TarasKregu.postaw(sim, c, jx + 6 + i * 2.2, TarasKregu.GLEB * 0.45 + i * 1.5);
            c.polecenie = new Polecenie { typ = "taras", x = c.x, y = World.SURFACE_Y - 1, g = c.gl, od = sim.tick, na = true };
        }
        p.czujnosc = 1;
        for (var t = 0; t < 900 && p.faza != "goni"; t++) sim.step();
        for (var t = 0; t < 240; t++) sim.step();
        wyj.WriteLine($"walka: faza {p.faza}, Cerber ({p.x:0.0}, {p.g:0.0}), życie {CerberTarasu.zycie(p):0}");
        Zrzut(sim, Path.Combine(katalog, "taras-walka.png"), p.x + 3, TarasKregu.yNaTarasie(sim, p.x, p.g) - 1, 24.0, hud: true);
        for (var t = 0; t < 600 && p.faza != "goni"; t++) sim.step();
        for (var t = 0; t < 90; t++) sim.step();
        wyj.WriteLine($"walka2: faza {p.faza}, Cerber ({p.x:0.0}, {p.g:0.0}), życie {CerberTarasu.zycie(p):0}");
        Zrzut(sim, Path.Combine(katalog, "taras-walka2.png"), p.x + 3, TarasKregu.yNaTarasie(sim, p.x, p.g) - 1, 24.0, teraz: 5700, hud: true);
        // dwa łby ścięte: drugi jeszcze w locie do medalionu
        p.hp = 1900; p.sciete = new List<double> { GlowyCerbera.PITBULL, GlowyCerbera.WILK }; p.scieteTik = new List<double> { sim.tick - 2000, sim.tick - 60 };
        Zrzut(sim, Path.Combine(katalog, "taras-glowy.png"), p.x + 3, TarasKregu.yNaTarasie(sim, p.x, p.g) - 1, 20.0, teraz: 6100, hud: true);
    }
}

/// <summary>Podgląd ofiary z łbów na ołtarzu i zapadania ziemi (TRZEWIA_PODGLAD=1; testy/wyniki/ofiara-*.png).</summary>
public class PodgladOfiary
{
    readonly ITestOutputHelper wyj;
    public PodgladOfiary(ITestOutputHelper wyj) { this.wyj = wyj; }

    [Fact]
    public void Zrzuty()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new DaneZFolderuOfiary(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var sim = new Sim(8);
        void krok() { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
        while (sim.ending == null && sim.tick < 45 * 7200 && sim.lud.pomnik?.faza != "otwarty") krok();
        var p = Zapasy.powierzchnia(sim);
        p.sciete = new List<double>(CerberTarasu.KOLEJNOSC.Select(n => (double)n));
        p.scieteTik = new List<double> { sim.tick, sim.tick, sim.tick };
        p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
        while (sim.ending == null && sim.lud.pomnik?.faza != "ofiara" && sim.tick < 60 * 7200) krok();
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var m = Pomnik.miejscePomnika(sim);
        var s = sim.lud.pomnik!;
        foreach (var (nazwa, doTiku, faza) in new[] { ("1-poczatek", 100.0, "ofiara"), ("2-dwa", 1300.0, "ofiara"), ("3-trzy", 2000.0, "ofiara"), ("4-zapada", 300.0, "zapada"), ("5-koniec", 520.0, "zapada") })
        {
            while (sim.ending == null && !(s.faza == faza && sim.tick - s.od >= doTiku)) krok();
            var plik = Path.Combine(katalog, $"ofiara-{nazwa}.png");
            PodgladTarasu.Zrzut(sim, plik, m.x, m.y - 2.5, 20, teraz: 5000 + sim.tick * 8.33);
            wyj.WriteLine($"{nazwa}: faza {s.faza} t={sim.tick - s.od} → {plik}");
        }
    }

    sealed class DaneZFolderuOfiary : Rdzen.IDaneGry
    {
        readonly string folder;
        public DaneZFolderuOfiary(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }
}
