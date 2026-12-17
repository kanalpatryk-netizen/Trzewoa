using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Testy;

/// <summary>
/// Podgląd interfejsu na ekranie gry: okno postaci dla każdej roli (i dla grupy), drzewo ulepszeń.
/// Uruchamia się tylko z TRZEWIA_PODGLAD=1 (zapis do testy/wyniki/interfejs-*.png).
/// </summary>
public class PodgladInterfejsu
{
    readonly ITestOutputHelper wyj;
    public PodgladInterfejsu(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class DaneZFolderu : IDaneGry
    {
        readonly string folder;
        public DaneZFolderu(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    sealed class Kontekst : IKontekst
    {
        public IPlotno ctx { get; init; } = null!;
        public double w { get; init; }
        public double h { get; init; }
        public Dzwiek dzwiek { get; } = new Dzwiek();
        public Muzyka muzyka { get; } = new Muzyka();
        public Gesty gesty { get; } = new Gesty();
        readonly Dictionary<string, Ekran> ekrany = new();
        public void idz(string nazwa, object? dane = null) { }
        public void zarejestruj(Ekran ekran) => ekrany[ekran.nazwa] = ekran;
        public Ekran? ekran(string nazwa) => ekrany.TryGetValue(nazwa, out var e) ? e : null;
    }

    [Fact]
    public void OknoPostaciIDrzewo()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        SettingsStore.ustawienia.rycinaWWatku = false;
        Fonts.zaladujKroje();
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        foreach (var (W, H) in new[] { (1600, 900), (1280, 720) })
        {
            using var p = new PlotnoSkia(W, H);
            var app = new Kontekst { ctx = p, w = W, h = H };
            var gra = new EkranGry(app);
            app.zarejestruj(gra);
            gra.wejdz("samouczek");
            gra.nowaGra(5, zWstepem: false);
            gra.nasluch = _ => { };
            double teraz = 1000;
            void klatki(int n)
            {
                for (int i = 0; i < n; i++) { teraz += 16.7; gra.krok(16.7, teraz); }
                p.setTransform(1, 0, 0, 1, 0, 0);
                gra.rysuj(p, W, H, teraz);
            }
            klatki(300);
            var sim = gra.sim;
            void zrzut(string nazwa)
            {
                klatki(2);
                var plik = Path.Combine(katalog, $"interfejs-{nazwa}-{W}.png");
                Assert.True(p.ZapiszPng(plik));
                wyj.WriteLine(plik);
            }
            foreach (var rola in new[] { "rycerz", "robotnik", "pobozny" })
            {
                var c = sim.creatures.First(k => !k.dead && SLud.rolaPostaci(k) == rola);
                gra.zaznaczeni.Clear(); gra.zaznaczeni.Add(c.id);
                zrzut($"okno-{rola}");
            }
            gra.zaznaczeni.Clear();
            foreach (var c in sim.creatures.Where(k => !k.dead && SLud.rolaPostaci(k) != null).Take(3)) gra.zaznaczeni.Add(c.id);
            zrzut("okno-grupa");
            gra.zaznaczeni.Clear();
            gra.klawisz(Keybinds.akcjaDlaKlawisza("u"), new Klawisz { key = "u" });
            zrzut("drzewo");
            // z kupionymi: dwa węzły obrażeń, jeden kopania
            sim.krew = 100; sim.zelazo = 3;
            DrzewoUlepszen.kup(sim, "obrazenia"); DrzewoUlepszen.kup(sim, "obrazenia"); DrzewoUlepszen.kup(sim, "kopanie");
            zrzut("drzewo-kupione");
            gra.wyjdz();
        }
    }
}
