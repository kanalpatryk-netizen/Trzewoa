using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Ujęcia do trailera gry (klatki JPEG 1920×1080, 30 kl/s) — samo pole gry, bez interfejsu poza okiem Cerbera i łbami.
/// Montaż, napisy i dźwięk składa narzedzia/trailer/montaz.py. Uruchamia się tylko z TRZEWIA_TRAILER=katalog
/// (ujęcia w podkatalogach katalog/A…E); TRZEWIA_SCENY=ABCDE wybiera sceny (do liczenia w kilku procesach naraz).
/// </summary>
public class FilmTrailera
{
    const int W = 1920, H = 1080;
    /// <summary>Zoomy z podglądów (1600 px szerokości) przeliczone na 1920.</summary>
    const double S = 1.2;
    readonly ITestOutputHelper wyj;
    public FilmTrailera(ITestOutputHelper wyj) { this.wyj = wyj; }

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

    /// <summary>Kamera filmu: jedna płyta świata na całe ujęcie (rycina i cząstki żyją między klatkami).</summary>
    sealed class Zdjecia : IDisposable
    {
        readonly PlytaSwiata plyta = new PlytaSwiata();
        readonly PlotnoSkia p = new PlotnoSkia(W, H);
        readonly PlotnoSkia hudPusty = new PlotnoSkia(4, 4);
        readonly string katalog;
        readonly Sim sim;
        int nr;
        public double teraz = 5000;
        public Zdjecia(Sim sim, string katalog)
        {
            this.sim = sim; this.katalog = katalog;
            Directory.CreateDirectory(katalog);
            foreach (var f in Directory.GetFiles(katalog, "k*.jpg")) File.Delete(f);
            plyta.rycina.resize(W, H);
        }
        public int Klatek => nr;

        /// <summary>Kroki symulacji bez zdjęć (z botem).</summary>
        public void Przewin(int tikow)
        {
            for (var i = 0; i < tikow && sim.ending == null; i++) Krok();
        }

        void Krok()
        {
            sim.step();
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
        }

        /// <summary>
        /// Ujęcie: n klatek, co klatkę tyle tików symulacji; kamera(u) daje (x, y, zoom) dla u od 0 do 1;
        /// przed(klatka) — wtrącenie przed krokiem (np. cios), wstrzas(klatka) — drgnięcie kamery w kaflach.
        /// </summary>
        public void Ujecie(int n, double tikiNaKlatke, Func<double, (double x, double y, double z)> kamera, bool hud = false,
            Action<int>? przed = null, Func<int, double>? wstrzas = null)
        {
            double dlug = 0;
            for (var i = 0; i < n; i++)
            {
                przed?.Invoke(i);
                dlug += tikiNaKlatke;
                while (dlug >= 1) { Krok(); dlug -= 1; }
                teraz += 1000.0 / 30 * Math.Max(0.5, Math.Min(2, tikiNaKlatke / 2));
                var u = n <= 1 ? 0 : i / (double)(n - 1);
                var (x, y, z) = kamera(u);
                var ws = wstrzas?.Invoke(i) ?? 0;
                if (ws > 0) { x += Math.Sin(i * 2.7) * ws; y += Math.Cos(i * 3.9) * ws * 0.6; }
                var cam = new Camera(W, H) { x = x, y = y, zoom = z, maxZoom = 200, minZoom = 1 };
                cam.clamp(sim.world.w, sim.world.h);
                plyta.rycina.klatka(sim, cam, teraz, true);
                p.setTransform(1, 0, 0, 1, 0, 0);
                p.globalAlpha = 1; p.globalCompositeOperation = "source-over";
                p.fillStyle = "#000"; p.fillRect(0, 0, W, H);
                plyta.Rysuj(p, sim, cam, teraz, false, 0.5);
                if (hud) HudCerbera.rysuj(p, sim, cam, new Plate { x = 0, y = 0, w = W, h = H }, teraz);
                Assert.True(p.ZapiszJpg(Path.Combine(katalog, $"k{nr++:D5}.jpg"), 90));
            }
        }

        /// <summary>HUD Cerbera ma własną pamięć (łby w locie) — rozgrzewka bez zapisu.</summary>
        public void RozgrzejHud(Camera cam) { for (var i = 0; i < 20; i++) HudCerbera.rysuj(hudPusty, sim, cam, new Plate { x = 0, y = 0, w = W, h = H }, teraz); }

        public void Dispose() { p.Dispose(); hudPusty.Dispose(); }
    }

    static double Gladko(double u) => u * u * (3 - 2 * u);
    static double Lerp(double a, double b, double u) => a + (b - a) * u;

    [Fact]
    public void Ujecia()
    {
        var katalog = Environment.GetEnvironmentVariable("TRZEWIA_TRAILER");
        if (string.IsNullOrEmpty(katalog)) return;
        Rdzen.Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        Fonts.zaladujKroje();
        var sceny = Environment.GetEnvironmentVariable("TRZEWIA_SCENY") ?? "ABCDE";
        if (sceny.Contains('A')) SceneA(Path.Combine(katalog, "A"));
        if (sceny.Contains('B')) SceneB(Path.Combine(katalog, "B"));
        if (sceny.Contains('C')) SceneCD(Path.Combine(katalog, "C"), Path.Combine(katalog, "D"));
        if (sceny.Contains('E')) SceneE(Path.Combine(katalog, "E"));
    }

    /// <summary>A: taras w deszczu i dusze na niebie, potem zjazd w dół, w ciemność pod ziemią.</summary>
    void SceneA(string kat)
    {
        var sim = PodgladTarasu.Przewin(3, 6000);
        using var z = new Zdjecia(sim, kat);
        var w = sim.world;
        double sy = World.SURFACE_Y;
        // A1: z nieba pełnego dusz w dół, na taras (4 s)
        z.Ujecie(120, 2, u => (Lerp(w.w * 0.30, w.w * 0.38, Gladko(u)), Lerp(sy - 13, sy - 5, Gladko(u)), Lerp(26, 13, Gladko(u)) * S));
        // A2: zjazd z tarasu w głąb, najazd na światło sali (5 s)
        z.Ujecie(150, 2, u => (Lerp(w.w * 0.42, w.szybX, Gladko(u)), Lerp(sy - 3, sy + 8.5, Gladko(u)), Lerp(13, 42, u * u) * S));
        wyj.WriteLine($"A: {z.Klatek} klatek, szyb {w.szybX}, rdzeń ({w.coreX},{w.coreY}), powierzchnia {sy}");
    }

    /// <summary>B: grabarz kuje w ciemności z pochodnią (dwa ujęcia z bliska).</summary>
    void SceneB(string kat)
    {
        var sim = PodgladTarasu.Przewin(3, 2000);
        using var z = new Zdjecia(sim, kat);
        for (var ujecie = 0; ujecie < 2; ujecie++)
        {
            Creature? kto = null;
            for (var i = 0; i < 40000 && kto == null; i++)
            {
                z.Przewin(1);
                if (sim.tick % 30 != 0) continue;
                kto = sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == "robotnik" && c.kopFaza == null
                    && sim.tick - (c.kujeT ?? -1e9) < 5 && c.y > World.SURFACE_Y + 3);
            }
            Assert.NotNull(kto);
            double kx = kto!.x, ky = kto.y - 0.4;
            var zoomOd = ujecie == 0 ? 62 : 70;
            var zoomDo = ujecie == 0 ? 74 : 84;
            z.Ujecie(105, 2, u =>
            {
                kx += (kto.x - kx) * 0.06; ky += (kto.y - 0.4 - ky) * 0.06;
                return (kx, ky, Lerp(zoomOd, zoomDo, u) * S);
            });
            wyj.WriteLine($"B{ujecie}: grabarz ({kto.x:0.0},{kto.y:0.0}) tik {sim.tick}");
            z.Przewin(7200);
        }
        wyj.WriteLine($"B: {z.Klatek} klatek");
    }

    /// <summary>
    /// C: wyprawa po trupy na taras — oko czujności się otwiera, Cerber wypada z jaskini.
    /// D: walka — ciosy, ścięte łby lecą do medalionów, bezgłowe cielsko pada.
    /// </summary>
    void SceneCD(string katC, string katD)
    {
        var sim = PodgladTarasu.Przewin(3, 6000);
        var p = Zapasy.powierzchnia(sim);
        var jx = TarasKregu.jaskiniaX(sim);
        double gleb = TarasKregu.GLEB;
        var lud = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();
        var rycerz = lud.First(c => Lud.rolaPostaci(c) == "rycerz");
        var walczacy = new List<Creature> { rycerz };
        walczacy.AddRange(lud.Where(c => Lud.rolaPostaci(c) == "robotnik").Take(2));
        // nikt nie umiera od ciosów, dopóki scenariusz nie zechce
        foreach (var c in walczacy) c.niesmiertelny = true;
        for (var i = 0; i < walczacy.Count; i++)
        {
            var c = walczacy[i];
            Polecenia.przerwij(sim, c);
            c.taras = "chodzi"; c.poTrupa = null;
            TarasKregu.postaw(sim, c, jx + 11 + i * 2.2, gleb * 0.35 + i * 1.4);
            c.polecenie = new Polecenie { typ = "taras", x = jx + 3 + i * 1.8, y = World.SURFACE_Y - 1, g = gleb * 0.45 + i * 1.2, od = sim.tick, na = true };
        }
        if (p.faza != "jaskinia") { p.faza = "jaskinia"; p.od = sim.tick; }
        p.czujnosc = 0;
        using (var z = new Zdjecia(sim, katC))
        {
            var cam0 = new Camera(W, H) { x = jx, y = 1, zoom = 20 * S };
            z.RozgrzejHud(cam0);
            // C1: trójka idzie przez taras ku jaskini (3 s)
            z.Ujecie(90, 2, u => (Lerp(jx + 12, jx + 6, Gladko(u)), Lerp(World.SURFACE_Y - 5.5, World.SURFACE_Y - 6, u), Lerp(20, 24, u) * S), hud: true,
                przed: i => { p.czujnosc = Math.Min(0.55, i / 90.0 * 0.55); if (p.faza != "jaskinia") { p.faza = "jaskinia"; } });
            // C2: najazd na wylot jaskini, oko otwiera się do czerwieni (3 s)
            z.Ujecie(90, 2, u => (jx, Lerp(World.SURFACE_Y - 6, World.SURFACE_Y - 7.5, Gladko(u)), Lerp(22, 34, Gladko(u)) * S), hud: true,
                przed: i => { p.czujnosc = Math.Min(0.97, 0.55 + i / 90.0 * 0.42); if (p.faza != "jaskinia") { p.faza = "jaskinia"; } });
            wyj.WriteLine($"C: {z.Klatek} klatek, faza {p.faza}");
        }
        // pogoń: oko pełne — Cerber wypada na rycerza
        p.spokojDo = 0;
        typeof(CerberTarasu).GetMethod("zacznijPogon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .Invoke(null, new object[] { sim, p, rycerz });
        using (var z = new Zdjecia(sim, katD))
        {
            var cam0 = new Camera(W, H) { x = jx, y = 1, zoom = 20 * S };
            z.RozgrzejHud(cam0);
            double cx = jx, cy = World.SURFACE_Y - 6;
            // w trailerze nikt nie sypie pyłem — Cerber ma atakować, nie kichać
            foreach (var c in walczacy) c.pylDo = sim.tick + 1e7;
            (double, double, double) zaCerberem(double zoom, double k = 0.12)
            {
                var y = TarasKregu.yNaTarasie(sim, p.x, p.g) - 1.6;
                cx += (p.x + p.zwrot * 1.2 - cx) * k; cy += (y - cy) * k;
                return (cx, cy, zoom * S);
            }
            double sila = 0;
            double ws(int i) { sila *= 0.86; return sila; }
            void cios(double rana) { CerberTarasu.zran(sim, rycerz, rana); sila = 0.3; }
            // cios, który zostawia Cerbera z tyle życia (ścina dokładnie jeden łeb)
            void ciosDo(double zostaje) { cios(Math.Max(1, CerberTarasu.zycie(p) - zostaje)); sila = 0.55; }
            void bezKichania() { if (p.faza == "odstraszony") { p.faza = "goni"; p.od = sim.tick; } }
            // D1: wypada z jaskini (2,5 s) — kamera blisko, drży
            z.Ujecie(75, 2, u => zaCerberem(Lerp(46, 38, u), 0.25), hud: true,
                przed: i => { if (i == 0) { sila = 0.5; } bezKichania(); }, wstrzas: ws);
            wyj.WriteLine($"D1: faza {p.faza}, Cerber ({p.x:0.0},{p.g:0.0})");
            // D2: walka — ciosy rycerza; pierwszy łeb (3 s)
            var ciosy1 = new HashSet<int> { 10, 22, 34, 46, 58 };
            z.Ujecie(90, 2, u => zaCerberem(Lerp(40, 46, u)), hud: true,
                przed: i => { if (ciosy1.Contains(i)) { if (i == 58) ciosDo(3950); else cios(120); } bezKichania(); }, wstrzas: ws);
            wyj.WriteLine($"D2: faza {p.faza}, życie {CerberTarasu.zycie(p):0}, ścięte {p.sciete?.Count ?? 0}");
            // D3: drugi łeb (2,5 s), kamera trochę dalej
            z.Ujecie(75, 2, u => zaCerberem(Lerp(32, 36, u)), hud: true,
                przed: i => { if (i % 14 == 5) { if (i >= 60) ciosDo(1950); else cios(100); } bezKichania(); }, wstrzas: ws);
            wyj.WriteLine($"D3: faza {p.faza}, życie {CerberTarasu.zycie(p):0}, ścięte {p.sciete?.Count ?? 0}");
            // D4: Cerber dopada grabarza i go połyka (2 s)
            var ofiara = walczacy[1];
            ofiara.niesmiertelny = false;
            var pozryj = typeof(CerberTarasu).GetMethod("pozryj", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
            z.Ujecie(60, 2, u => zaCerberem(Lerp(44, 52, u), 0.2), hud: true,
                przed: i =>
                {
                    bezKichania();
                    if (i == 4) { var (hx, hg) = CerberTarasu.glowa(p); TarasKregu.postaw(sim, ofiara, hx + p.zwrot * 1.2, hg); }
                    if (i == 18 && !ofiara.dead) { pozryj.Invoke(null, new object[] { sim, p, ofiara }); sila = 0.6; }
                }, wstrzas: ws);
            wyj.WriteLine($"D4: faza {p.faza}, grabarz martwy {ofiara.dead}");
            // D5: ostatni łeb, cielsko pada (3,5 s)
            z.Ujecie(105, 2, u => zaCerberem(Lerp(42, 54, u), 0.08), hud: true,
                przed: i => { if (i == 12) ciosDo(0); bezKichania(); }, wstrzas: ws);
            wyj.WriteLine($"D5: faza {p.faza}, życie {CerberTarasu.zycie(p):0}, ścięte {p.sciete?.Count ?? 0}; {z.Klatek} klatek");
        }
    }

    /// <summary>E: pieczęć pęka pod modlitwą, rozpada się; potem łby na ołtarzu i zapadanie ziemi.</summary>
    void SceneE(string kat)
    {
        var sim = new Sim(8);
        using var z = new Zdjecia(sim, kat);
        var m = Pomnik.miejscePomnika(sim);
        var s = Pomnik.stanPomnika(sim);
        (double, double, double) krypta(double zoom) => (m.x, m.y - 1.8, zoom * 1.6 * S);
        // pękanie: 2 s z każdego stanu (od chwili pęknięcia)
        for (var stan = 1; stan <= 3; stan++)
        {
            while (sim.ending == null && s.faza == "stoi" && s.stan < stan && sim.tick < 60 * 7200) z.Przewin(1);
            z.Ujecie(60, 2, u => krypta(Lerp(18 + stan * 2, 20 + stan * 2, u)), wstrzas: i => i < 12 ? 0.25 * (1 - i / 12.0) : 0);
            wyj.WriteLine($"E stan {s.stan}: tik {sim.tick}");
        }
        while (sim.ending == null && s.faza == "stoi" && sim.tick < 60 * 7200) z.Przewin(1);
        z.Ujecie(90, 2, u => krypta(Lerp(24, 20, u)), wstrzas: i => i < 25 ? 0.4 * (1 - i / 25.0) : 0);
        wyj.WriteLine($"E rozpad: tik {sim.tick}, faza {s.faza}");
        while (sim.ending == null && s.faza != "otwarty" && sim.tick < 60 * 7200) z.Przewin(1);
        var p = Zapasy.powierzchnia(sim);
        p.sciete = new List<double>(CerberTarasu.KOLEJNOSC.Select(n => (double)n));
        p.scieteTik = new List<double> { sim.tick, sim.tick, sim.tick };
        p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
        while (sim.ending == null && s.faza != "ofiara" && sim.tick < 60 * 7200) z.Przewin(1);
        // ofiara: łby na ołtarz (przyspieszone ×6), potem zapadanie w czasie rzeczywistym z drżeniem
        z.Ujecie(120, 12, u => krypta(Lerp(20, 24, u)));
        while (sim.ending == null && s.faza != "zapada" && sim.tick < 70 * 7200) z.Przewin(1);
        z.Ujecie(150, 2, u => krypta(Lerp(24, 18, Gladko(u))), wstrzas: i => 0.35 * (1 - i / 150.0));
        wyj.WriteLine($"E: {z.Klatek} klatek, faza {s.faza}, koniec {sim.ending}");
    }
}
