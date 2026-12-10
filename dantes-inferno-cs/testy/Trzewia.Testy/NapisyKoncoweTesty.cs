using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Oprawa walki, etap 7b (Aplikacja/Screens/EkranNapisow.cs): po wygranej w Kręgu Trzecim napisy końcowe płyną same
/// i same przechodzą do kroniki; spacja / Esc / klik — od razu kronika; po przegranej (i w Kręgu jak w TS) napisów nie
/// ma. Zrzuty do testy/wyniki/napisy-*.png. 10.12 (prośba użytkownika: „napisy końcowe mają być czarne i z czcionką Arial
/// pogrubioną… Sekcja muzyka ma mieć kolor czarno-biały i daj tam gdzieś logo tego Pillow Bleach, mają być mocno
/// wyróżnieni”): czarne tło, krój o miarach Ariala, biała plansza muzyki z czarnym logo, dłużej na środku ekranu.
/// </summary>
public class NapisyKoncoweTesty
{
    readonly ITestOutputHelper wyj;
    public NapisyKoncoweTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class Kontekst : IKontekst
    {
        public IPlotno ctx { get; init; } = null!;
        public double w { get; init; }
        public double h { get; init; }
        public Dzwiek dzwiek { get; } = new Dzwiek();
        public Muzyka muzyka { get; } = new Muzyka();
        public Gesty gesty { get; } = new Gesty();
        readonly Dictionary<string, Ekran> ekrany = new();
        public Ekran? aktywny;
        public void idz(string nazwa, object? dane = null)
        {
            if (!ekrany.TryGetValue(nazwa, out var e)) return;
            aktywny?.wyjdz();
            aktywny = e;
            e.rozmiar(w, h);
            e.wejdz(dane);
        }
        public void zarejestruj(Ekran ekran) => ekrany[ekran.nazwa] = ekran;
        public Ekran? ekran(string nazwa) => ekrany.TryGetValue(nazwa, out var e) ? e : null;
    }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone;
        public WKregu() { Krag.Ustaw(true); ZmianyKregu.Wlaczone = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; Krag.Ustaw(false); }
    }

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

    static void przygotuj()
    {
        Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Fonts.zaladujKroje();
    }

    static Sim Skonczona(string koniec) { var s = new Sim(3); s.ending = koniec; return s; }

    /// <summary>Piksele płótna jako RGBA (bez mnożenia przez alfę).</summary>
    static byte[] Piksele(PlotnoSkia p, int w, int h)
    {
        var px = new byte[w * h * 4];
        var info = new SkiaSharp.SKImageInfo(w, h, SkiaSharp.SKColorType.Rgba8888, SkiaSharp.SKAlphaType.Unpremul);
        var uchwyt = System.Runtime.InteropServices.GCHandle.Alloc(px, System.Runtime.InteropServices.GCHandleType.Pinned);
        try { Assert.True(p.Migawka()!.ReadPixels(info, uchwyt.AddrOfPinnedObject(), w * 4, 0, 0)); }
        finally { uchwyt.Free(); }
        return px;
    }

    [Fact]
    public void PoWygranejNapisyPlynaISamePrzechodzaDoKroniki()
    {
        using var _ = new WKregu();
        przygotuj();
        const int W = 1280, H = 720;
        using var p = new PlotnoSkia(W, H);
        var app = new Kontekst { ctx = p, w = W, h = H };
        app.zarejestruj(new EkranNapisow(app));
        app.zarejestruj(new EkranKroniki(app));
        var sim = Skonczona("uwolnienie:Pobożni");
        Assert.True(EkranNapisow.PoPartii(sim));
        app.idz("napisy", sim);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        double teraz = 5000, od = teraz;
        var zrzuty = new[] { 3.0, 9.0, 20.0 };
        var zapisane = 0;
        while (app.aktywny?.nazwa == "napisy" && teraz - od < 120000)
        {
            teraz += 1000.0 / 30;
            app.aktywny.krok(1000.0 / 30, teraz);
            if (app.aktywny?.nazwa != "napisy") break;
            p.setTransform(1, 0, 0, 1, 0, 0);
            app.aktywny.rysuj(p, W, H, teraz);
            var s = (teraz - od) / 1000;
            if (zapisane < zrzuty.Length && s >= zrzuty[zapisane]) Assert.True(p.ZapiszPng(Path.Combine(katalog, $"napisy-{++zapisane}.png")));
        }
        var trwaly = (teraz - od) / 1000;
        wyj.WriteLine($"napisy trwały {trwaly:F1} s");
        Assert.Equal("kronika", app.aktywny?.nazwa);
        Assert.InRange(trwaly, 12, 60);
    }

    [Fact]
    public void CzarneTloArialIPlanszaMuzykiZLogo()
    {
        using var _ = new WKregu();
        przygotuj();
        const int W = 1280, H = 720;
        using var p = new PlotnoSkia(W, H);
        // Arial pogrubiony — w systemie bez Ariala Liberation Sans z dane/czcionki (te same miary), nie krój zapasowy
        double Szer(string kroj) { p.font = kroj; return p.measureText("Paweł Gierczyński — Obliczenia i balans").width; }
        var arial = Szer($"bold 30px {Fonts.KROJ_ARIAL}");
        var liberation = Szer("bold 30px \"Liberation Sans\"");
        var zapasowy = Szer("bold 30px sans-serif");
        wyj.WriteLine($"szerokość napisu: Arial {arial:F1}, Liberation Sans {liberation:F1}, sans-serif {zapasowy:F1}");
        Assert.InRange(arial, liberation * 0.99, liberation * 1.01);
        Assert.True(Kroje.Ma("Liberation Sans"), "Liberation Sans z dane/czcionki się nie wczytał");

        var app = new Kontekst { ctx = p, w = W, h = H };
        app.zarejestruj(new EkranNapisow(app));
        app.zarejestruj(new EkranKroniki(app));
        app.idz("napisy", Skonczona("uwolnienie:Pobożni"));
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        double teraz = 5000, od = teraz, plansza = 0, najdluzszaPlansza = 0;
        int bialychNajwiecej = 0;
        bool sprawdzonoTlo = false;
        static bool Biel(byte[] px, int i) => px[i] > 225 && px[i + 1] > 225 && px[i + 2] > 225;
        while (app.aktywny?.nazwa == "napisy" && teraz - od < 120000)
        {
            teraz += 1000.0 / 30;
            app.aktywny.krok(1000.0 / 30, teraz);
            if (app.aktywny?.nazwa != "napisy") break;
            p.setTransform(1, 0, 0, 1, 0, 0);
            app.aktywny.rysuj(p, W, H, teraz);
            var px = Piksele(p, W, H);
            var t = (teraz - od) / 1000;
            if (!sprawdzonoTlo && t >= 3)
            {
                // czarne tło bez łuny: rogi i dół ekranu
                foreach (var (x, y) in new[] { (4, 4), (W - 5, 4), (4, H - 5), (W / 2, H - 5), (W / 4, H * 3 / 4) })
                {
                    var i = (y * W + x) * 4;
                    Assert.True(px[i] < 4 && px[i + 1] < 4 && px[i + 2] < 4, $"tło w ({x},{y}) nie jest czarne: {px[i]},{px[i + 1]},{px[i + 2]}");
                }
                sprawdzonoTlo = true;
            }
            // plansza muzyki: biały pas przez całą szerokość — czy zakrywa środek ekranu (lewy brzeg na wysokości środka)
            if (Biel(px, ((H / 2) * W + 2) * 4))
            {
                plansza += 1.0 / 30;
                najdluzszaPlansza = Math.Max(najdluzszaPlansza, plansza);
                // gdzie pas jest najwyżej: liczymy białe wiersze lewego brzegu, a w pasie czarne kreski logo i nazwisk
                int bialych = 0, czarnychWPasie = 0;
                for (int y = 0; y < H; y++)
                {
                    if (!Biel(px, (y * W + 2) * 4)) continue;
                    bialych++;
                    for (int x = 0; x < W; x += 2) { var i = (y * W + x) * 4; if (px[i] < 60 && px[i + 1] < 60 && px[i + 2] < 60) czarnychWPasie++; }
                }
                if (bialych > bialychNajwiecej)
                {
                    bialychNajwiecej = bialych;
                    if (bialych > H * 0.3) { Assert.True(czarnychWPasie > 1500, $"na planszy muzyki prawie nic czarnego ({czarnychWPasie})"); Assert.True(p.ZapiszPng(Path.Combine(katalog, "napisy-muzyka.png"))); }
                }
            }
            else plansza = 0;
        }
        var trwaly = (teraz - od) / 1000;
        // bez zwolnienia pas zakrywałby środek przez (wysokość pasa) / prędkość; ze zwolnieniem — o ponad 1,5 s dłużej
        var bezZwolnienia = bialychNajwiecej / (0.075 * H);
        wyj.WriteLine($"napisy trwały {trwaly:F1} s; plansza muzyki: {bialychNajwiecej} px wysokości, na środku {najdluzszaPlansza:F1} s (bez zwolnienia {bezZwolnienia:F1} s)");
        Assert.Equal("kronika", app.aktywny?.nazwa);
        Assert.InRange(bialychNajwiecej, H * 0.3, H * 0.6);
        Assert.True(najdluzszaPlansza > bezZwolnienia + 1.5, $"plansza muzyki nie zwalnia: {najdluzszaPlansza:F1} s");
        Assert.InRange(trwaly, 12, 60);
    }

    [Fact]
    public void PominiecieOdRazuDoKroniki()
    {
        using var _ = new WKregu();
        przygotuj();
        using var p = new PlotnoSkia(640, 360);
        var app = new Kontekst { ctx = p, w = 640, h = 360 };
        app.zarejestruj(new EkranNapisow(app));
        app.zarejestruj(new EkranKroniki(app));
        foreach (var pomin in new Action<Ekran>[]
        {
            e => e.klawisz(Keybinds.akcjaDlaKlawisza("Escape"), new Klawisz { key = "Escape" }),
            e => e.klawisz(Keybinds.akcjaDlaKlawisza(" "), new Klawisz { key = " " }),
            e => e.dotyk(new Wskaznik { clientX = 100, clientY = 100, button = 0, buttons = 1 }, Faza.dol),
        })
        {
            app.idz("napisy", Skonczona("uwolnienie:Pobożni"));
            app.aktywny!.krok(16, 1000); app.aktywny.rysuj(p, 640, 360, 1000);
            pomin(app.aktywny);
            Assert.Equal("kronika", app.aktywny?.nazwa);
        }
    }

    [Fact]
    public void PoPrzegranejIBezZmianKreguNapisowNieMa()
    {
        using (new WKregu())
        {
            Assert.False(EkranNapisow.PoPartii(Skonczona("upadek:Lud")));
            Assert.False(EkranNapisow.PoPartii(Skonczona("sen")));
            Assert.True(EkranNapisow.PoPartii(Skonczona("uwolnienie:Rycerze")));
        }
        using (new WKregu())
        {
            ZmianyKregu.Wlaczone = false;
            Assert.False(EkranNapisow.PoPartii(Skonczona("uwolnienie:Pobożni")));
        }
    }
}
