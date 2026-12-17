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
/// i same przechodzą do kroniki; spacja / Esc / klik — od razu kronika; po przegranej napisów nie
/// ma. Zrzuty do testy/wyniki/napisy-*.png. 10.12 (prośba użytkownika: „napisy końcowe mają być czarne i z czcionką Arial
/// pogrubioną… Sekcja muzyka ma mieć kolor czarno-biały i daj tam gdzieś logo tego Pillow Bleach, mają być mocno
/// wyróżnieni”): czarne tło, krój o miarach Ariala, w sekcji muzyki biała plama z czarnym logo (nie pas przez cały
/// ekran — „mają być małe akcenty białe”), dłużej na środku ekranu.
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
        Assert.InRange(trwaly, 12, 90);
    }

    [Fact]
    public void CzarneTloArialIMuzykaZBialaPlamaILogo()
    {
        przygotuj();
        const int W = 1280, H = 720;
        using var p = new PlotnoSkia(W, H);
        // Arial pogrubiony — w systemie bez Ariala Liberation Sans z dane/czcionki (te same miary), nie krój zapasowy
        double Szer(string kroj) { p.font = kroj; return p.measureText("Paweł Gierczyński — Obliczenia i balans").width; }
        var arial = Szer($"bold 30px {Fonts.KROJ_ARIAL}");
        var liberation = Szer("bold 30px \"Liberation Sans\"");
        wyj.WriteLine($"szerokość napisu: Arial {arial:F1}, Liberation Sans {liberation:F1}");
        Assert.InRange(arial, liberation * 0.99, liberation * 1.01);
        Assert.True(Kroje.Ma("Liberation Sans"), "Liberation Sans z dane/czcionki się nie wczytał");

        var app = new Kontekst { ctx = p, w = W, h = H };
        app.zarejestruj(new EkranNapisow(app));
        app.zarejestruj(new EkranKroniki(app));
        app.idz("napisy", Skonczona("uwolnienie:Pobożni"));
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        double teraz = 5000, od = teraz;
        bool sprawdzonoTlo = false;
        int plamaNajwieksza = 0;
        var srodkiPlamy = new List<(double t, double y)>();
        static bool Biel(byte[] px, int i) => px[i] > 200 && px[i + 1] > 200 && px[i + 2] > 200;
        static bool Czern(byte[] px, int i) => px[i] < 60 && px[i + 1] < 60 && px[i + 2] < 60;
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
            // nigdy biały pas przez cały ekran: lewy i prawy brzeg zawsze czarne, żaden wiersz nie jest w połowie biały
            int bialych = 0, pierwszy = -1, ostatni = -1;
            var czarneWWierszu = new int[H];
            for (int y = 0; y < H; y++)
            {
                Assert.True(Czern(px, (y * W + 2) * 4) && Czern(px, (y * W + W - 3) * 4), $"biały brzeg ekranu w wierszu {y} po {t:F1} s");
                int wWierszu = 0, bieg = 0, najdluzszy = 0, ostatniaBiel = -1000;
                var czarneMiedzy = 0;
                for (int x = 0; x < W; x++)
                {
                    var i = (y * W + x) * 4;
                    if (Biel(px, i)) { wWierszu++; bieg++; if (x < W / 2) najdluzszy = Math.Max(najdluzszy, bieg); ostatniaBiel = x; }
                    else
                    {
                        bieg = 0;
                        // ciemny piksel między białymi w lewej połowie (kreska logo w plamie): biel ≤ 25 px w lewo i w prawo
                        if (x < W / 2 && x - ostatniaBiel <= 25 && Czern(px, i))
                            for (int d = 1; d <= 25 && x + d < W; d++) if (Biel(px, i + d * 4)) { czarneMiedzy++; break; }
                    }
                }
                Assert.True(wWierszu < W / 2, $"wiersz {y} po {t:F1} s jest w ponad połowie biały — pas zamiast akcentu");
                bialych += wWierszu;
                czarneWWierszu[y] = czarneMiedzy;
                // wiersz plamy: długi ciągły bieg bieli w lewej połowie (kreski liter są krótsze, kreski logo go przerywają
                // — dlatego plama to wszystko od pierwszego do ostatniego takiego wiersza)
                if (najdluzszy >= 45) { if (pierwszy < 0) pierwszy = y; ostatni = y; }
            }
            var wysPlamy = pierwszy < 0 ? 0 : ostatni - pierwszy + 1;
            if (wysPlamy >= H * 0.12) srodkiPlamy.Add((t, (pierwszy + ostatni) / 2.0));
            if (wysPlamy > plamaNajwieksza)
            {
                plamaNajwieksza = wysPlamy;
                var czarnychWPlamie = 0;
                for (int y = pierwszy; y <= ostatni; y++) czarnychWPlamie += czarneWWierszu[y];
                if (wysPlamy >= H * 0.2)
                {
                    // biel to akcent: kilka procent ekranu, a w plamie czarne kreski logo
                    var udzial = bialych / (double)(W * H);
                    Assert.InRange(udzial, 0.01, 0.08);
                    Assert.True(czarnychWPlamie > 400, $"w białej plamie prawie nic czarnego ({czarnychWPlamie}) — nie ma logo?");
                    Assert.True(p.ZapiszPng(Path.Combine(katalog, "napisy-muzyka.png")));
                }
            }
        }
        var trwaly = (teraz - od) / 1000;
        // plama zwalnia na środku: tyle czasu jej środek jest w pasie ±10% wysokości wokół środka ekranu,
        // a przy stałej prędkości byłoby 0,2 / 0,075 = 2,7 s
        var naSrodku = srodkiPlamy.Count(s => Math.Abs(s.y - H / 2.0) <= H * 0.1) / 30.0;
        var bezZwolnienia = 0.2 / 0.075;
        wyj.WriteLine($"napisy trwały {trwaly:F1} s; plama: {plamaNajwieksza} px wysokości, środek przy środku ekranu {naSrodku:F1} s (bez zwolnienia {bezZwolnienia:F1} s)");
        Assert.Equal("kronika", app.aktywny?.nazwa);
        Assert.InRange(plamaNajwieksza, H * 0.2, H * 0.45);
        Assert.True(naSrodku > bezZwolnienia + 1.2, $"sekcja muzyki nie zwalnia: {naSrodku:F1} s");
        Assert.InRange(trwaly, 12, 90);
    }

    /// <summary>
    /// Sekcje dodane 10.12 (użytkownik: Programowanie, Testerzy, Efekty dźwiękowe, Podziękowania na razie puste, i dawne
    /// propozycje): są w treści w tej kolejności, obrazki z menu są w danych, a logo Dollum widać na początku napisów
    /// (brązowa beczka w środku ekranu).
    /// </summary>
    [Fact]
    public void NoweSekcjeIObrazkiZMenu()
    {
        var t = NapisyKoncowe.TEKST;
        int Dzial(string n) => Array.FindIndex(t, w => w.rodzaj == NapisyKoncowe.Rodzaj.Dzial && w.tekst == n);
        string[] Pod(string n)
        {
            var i = Dzial(n) + 1;
            var l = new List<string>();
            for (; i < t.Length && t[i].rodzaj is NapisyKoncowe.Rodzaj.Linijka or NapisyKoncowe.Rodzaj.Drobna; i++) l.Add(t[i].tekst);
            return l.ToArray();
        }
        var kolejnosc = new[] { "Inicjator", "Programowanie", "Podłożenie głosu", "Efekty dźwiękowe", "Grafika", "Obliczenia i balans", "Testerzy", "Narzędzia", "Kroje pisma", "Podziękowania" };
        var miejsca = kolejnosc.Select(Dzial).ToArray();
        Assert.All(miejsca, m => Assert.True(m >= 0));
        Assert.Equal(miejsca.OrderBy(m => m), miejsca);
        Assert.Equal(new[] { "Patryk Brych" }, Pod("Programowanie"));
        Assert.Equal(new[] { "Patryk Brych" }, Pod("Efekty dźwiękowe"));
        Assert.Equal(new[] { "Patryk Brych", "Martyna Sadło", "Oliwia Latko", "Anastazja Shutko" }, Pod("Testerzy"));
        Assert.Empty(Pod("Podziękowania"));
        Assert.Contains(t, w => w.rodzaj == NapisyKoncowe.Rodzaj.Cytat && w.tekst.Contains("riveder le stelle"));
        Assert.Equal(NapisyKoncowe.Rodzaj.Ostatnia, t[^1].rodzaj);

        przygotuj();
        var obrazki = t.Where(w => w.rodzaj == NapisyKoncowe.Rodzaj.Obraz).Select(w => w.tekst).ToArray();
        Assert.Equal(2, obrazki.Length);
        Assert.All(obrazki, o => Assert.True(Zasoby.Istnieje(o), $"brak {o}"));

        const int W = 1280, H = 720;
        using var p = new PlotnoSkia(W, H);
        var app = new Kontekst { ctx = p, w = W, h = H };
        app.zarejestruj(new EkranNapisow(app));
        app.zarejestruj(new EkranKroniki(app));
        app.idz("napisy", Skonczona("uwolnienie:Pobożni"));
        double teraz = 5000, od = teraz;
        var brazu = 0;
        while (teraz - od < 9000)
        {
            teraz += 1000.0 / 30;
            app.aktywny!.krok(1000.0 / 30, teraz);
            p.setTransform(1, 0, 0, 1, 0, 0);
            app.aktywny.rysuj(p, W, H, teraz);
            var px = Piksele(p, W, H);
            var tu = 0;
            for (int i = 0; i < px.Length; i += 4)
                if (px[i] > 70 && px[i] > px[i + 1] + 25 && px[i + 1] > px[i + 2] + 10) tu++;
            if (tu > brazu) { brazu = tu; Assert.True(p.ZapiszPng(Path.Combine(Sciezka.Testy, "wyniki", "napisy-dollum.png"))); }
        }
        wyj.WriteLine($"beczka Dollum: najwięcej {brazu} brązowych pikseli");
        Assert.True(brazu > 300, $"nie widać logo Dollum na początku napisów ({brazu})");
    }

    /// <summary>17.12: karta „Krąg Czwarty — wkrótce” — biały tytuł na środku, żar szczeliny pod nim (zrzut napisy-karta.png).</summary>
    [Fact]
    public void KartaKreguCzwartego()
    {
        przygotuj();
        const int W = 1280, H = 720;
        using var p = new PlotnoSkia(W, H);
        EkranNapisow.RysujKarte(p, W, H, H / 38.0, EkranNapisow.KARTA_MS / 2);
        Directory.CreateDirectory(Path.Combine(Sciezka.Testy, "wyniki"));
        Assert.True(p.ZapiszPng(Path.Combine(Sciezka.Testy, "wyniki", "napisy-karta.png")));
        var px = Piksele(p, W, H);
        int biel = 0, zar = 0;
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                var i = (y * W + x) * 4;
                if (y > H * 0.4 && y < H * 0.52 && px[i] > 220 && px[i + 1] > 220 && px[i + 2] > 220) biel++;
                if (y > H * 0.65 && px[i] > 180 && px[i] > px[i + 2] + 80) zar++;
            }
        wyj.WriteLine($"karta: {biel} białych pikseli tytułu, {zar} pikseli żaru");
        Assert.True(biel > 2000, $"nie widać „KRĄG CZWARTY” ({biel})");
        Assert.True(zar > 500, $"nie widać szczeliny z żarem ({zar})");
    }

    /// <summary>17.12: pominięcie w czasie napisów skacze do karty „Krąg Czwarty — wkrótce”, a na karcie — do kroniki.</summary>
    [Fact]
    public void PominiecieNajpierwKartaPotemKronika()
    {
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
            Assert.Equal("napisy", app.aktywny?.nazwa);
            // od razu drugi raz — za wcześnie (to mógł być ten sam klik), karta zostaje
            pomin(app.aktywny!);
            Assert.Equal("napisy", app.aktywny?.nazwa);
            app.aktywny!.krok(16, 1600); app.aktywny.rysuj(p, 640, 360, 1600);
            pomin(app.aktywny);
            Assert.Equal("kronika", app.aktywny?.nazwa);
        }
    }

    [Fact]
    public void PoPrzegranejNapisowNieMa()
    {
        Assert.False(EkranNapisow.PoPartii(Skonczona("upadek:Lud")));
        Assert.False(EkranNapisow.PoPartii(Skonczona("sen")));
        Assert.True(EkranNapisow.PoPartii(Skonczona("uwolnienie:Rycerze")));
    }
}
