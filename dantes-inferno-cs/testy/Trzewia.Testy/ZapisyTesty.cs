using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;

namespace Trzewia.Testy;

/// <summary>
/// 11.12 (prośba użytkownika): wiele zapisów — każdy z podpisem, datą i miniaturą obrazu gry z chwili zapisu;
/// „Wczytaj zapis” w menu otwiera spis zapisów, „Zapisz” jest w menu w czasie gry, a na górze menu stoi „Kontynuuj”.
/// </summary>
public class ZapisyTesty : IDisposable
{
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

    /// <summary>Pliki gracza tylko dla tego testu — zapisy innych testów nie mieszają się z tymi.</summary>
    sealed class PlikiTestu : IPlikiGracza
    {
        public readonly Dictionary<string, string> pliki = new();
        public string? Czytaj(string nazwa) => pliki.TryGetValue(nazwa, out var t) ? t : null;
        public bool Zapisz(string nazwa, string tresc) { pliki[nazwa] = tresc; return true; }
        public string Folder => "";
        public IReadOnlyList<string> Lista() => pliki.Keys.ToList();
        public bool Usun(string nazwa) => pliki.Remove(nazwa);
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

    const int W = 1366, H = 820;
    readonly IPlikiGracza dawnePliki = Gospodarz.Pliki;
    readonly PlikiTestu pliki = new();
    readonly PlotnoSkia p = new(W, H);
    readonly Kontekst app;
    readonly EkranGry gra;
    readonly EkranMenu menu;
    readonly EkranZapisow zapisy;
    double teraz = 1000;

    public ZapisyTesty()
    {
        Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Gospodarz.Pliki = pliki;
        Plotno.Fabryka ??= new FabrykaSkia();
        SettingsStore.ustawienia.rycinaWWatku = false;
        Fonts.zaladujKroje();
        Zapisy.odswiez();
        app = new Kontekst { ctx = p, w = W, h = H };
        gra = new EkranGry(app); app.zarejestruj(gra);
        menu = new EkranMenu(app); app.zarejestruj(menu);
        zapisy = new EkranZapisow(app); app.zarejestruj(zapisy);
    }

    public void Dispose()
    {
        Gospodarz.Pliki = dawnePliki;
        Zapisy.odswiez();
        p.Dispose();
    }

    void klatki(int n)
    {
        for (int i = 0; i < n; i++)
        {
            teraz += 1000.0 / 60;
            app.aktywny!.krok(1000.0 / 60, teraz);
        }
        p.setTransform(1, 0, 0, 1, 0, 0);
        // menu i ekran zapisów liczą wejście od zegara rzeczywistego — rysunek „po wejściu”
        app.aktywny!.rysuj(p, W, H, app.aktywny is EkranGry ? teraz : Wydajnosc.Teraz() + 5000);
    }

    void wcisnij(string key) => app.aktywny!.klawisz(Keybinds.akcjaDlaKlawisza(key), new Klawisz { key = key });

    /// <summary>Partia trwa, gracz wciska Esc — jest w menu (to samo menu jest pauzą).</summary>
    void partiaIPauza(double ziarno = 5)
    {
        app.idz("gra", "samouczek");
        gra.nowaGra(ziarno, zWstepem: false);
        gra.nasluch = _ => { };
        klatki(400);
        app.idz("menu");
        klatki(2);
    }

    static string? zrzuty => Environment.GetEnvironmentVariable("TRZEWIA_ZRZUTY_ZAPISOW");
    void zrzut(string nazwa) { if (zrzuty != null) p.ZapiszPng(Path.Combine(zrzuty, nazwa + ".png")); }

    List<string> widoczneWMenu()
    {
        var lista = (System.Collections.IList)typeof(EkranMenu).GetField("pozycje", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(menu)!;
        var wynik = new List<string>();
        foreach (var poz in lista)
        {
            var widoczna = (Func<bool>)poz!.GetType().GetField("widoczna")!.GetValue(poz)!;
            if (widoczna()) wynik.Add((string)poz.GetType().GetField("id")!.GetValue(poz)!);
        }
        return wynik;
    }

    [Fact]
    public void ZapisMaPodpisDateIMiniatureIWracaPoWczytaniu()
    {
        partiaIPauza();
        Assert.True(gra.moznaZapisac);
        Assert.NotNull(gra.kadrWyjscia);            // miniatura z chwili wyjścia z gry do menu
        var tick = gra.sim.tick;
        var id = Zapisy.nowyId();
        Assert.True(Zapisy.zapisz(gra.sim, id, "Przed bramą", gra.kadrWyjscia));
        var o = Assert.Single(Zapisy.lista(), z => !z.auto);
        Assert.Equal("Przed bramą", o.nazwa);
        Assert.Equal(tick, o.tick);
        Assert.InRange(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - o.data, 0, 60_000);
        Assert.StartsWith("dziś, ", Zapisy.data(o.data));
        var obraz = Zapisy.miniatura(o);
        Assert.NotNull(obraz);
        Assert.Equal(384, obraz!.width);
        Assert.InRange(obraz.height, 200, 260);       // proporcje okna gry

        // drugi zapis dostaje następny numer, autozapis stoi osobno; spis od najnowszego
        var id2 = Zapisy.nowyId();
        Assert.NotEqual(id, id2);
        Assert.True(Zapisy.zapisz(gra.sim, id2, Zapisy.domyslnaNazwa(id2), null));
        Assert.Equal($"Zapis {id2}", Zapisy.lista().First(z => !z.auto).nazwa);

        // wczytanie wybranego zapisu przywraca partię z tej chwili
        app.idz("gra", "wczytaj:" + id);
        Assert.Same(gra, app.aktywny);
        Assert.Equal(tick, gra.sim.tick);

        Assert.True(Zapisy.usun(id2));
        Assert.DoesNotContain(Zapisy.lista(), z => z.id == id2);
        Assert.DoesNotContain(pliki.pliki.Keys, k => k.Contains($"zapis-{id2}"));
    }

    [Fact]
    public void MenuKontynuujNaGorzeZapiszWGrzeWczytajZapisOtwieraSpis()
    {
        // bez gry i bez zapisu: „Zapisz” schowane, „Kontynuuj” i „Wczytaj zapis” nieaktywne
        app.idz("menu"); klatki(60);
        Assert.Equal("wroc", widoczneWMenu()[0]);
        Assert.DoesNotContain("zapisz", widoczneWMenu());
        zrzut("menu-bez-gry");

        // w czasie gry (Esc → menu): na górze „Kontynuuj” i wybrane od razu, jest „Zapisz”
        partiaIPauza();
        klatki(60);
        Assert.Equal(new[] { "wroc", "nowa", "zapisz", "wczytaj" }, widoczneWMenu().Take(4));
        zrzut("menu-pauza");

        // „Zapisz” → ekran zapisów: pierwsza karta „Nowy zapis” z miniaturą; Enter, podpis, Enter — zapisane, z powrotem w menu
        wcisnij("ArrowDown"); wcisnij("ArrowDown"); wcisnij("Enter");
        Assert.Same(zapisy, app.aktywny);
        klatki(40);
        zrzut("zapisz-pusto");
        wcisnij("Enter");
        foreach (var z in "Przy szybie") wcisnij(z.ToString());
        klatki(2);
        zrzut("zapisz-podpis");
        wcisnij("Enter");
        Assert.Same(menu, app.aktywny);
        var o = Assert.Single(Zapisy.lista(), z => !z.auto);
        Assert.Equal("Przy szybie", o.nazwa);

        // jeszcze dwa zapisy później w partii, żeby spis miał co pokazać
        app.idz("gra"); klatki(300); app.idz("menu");
        Zapisy.zapisz(gra.sim, Zapisy.nowyId(), "Pod pierwszym kręgiem", gra.kadrWyjscia);
        app.idz("gra"); klatki(300); app.idz("menu");
        Zapisy.zapisz(gra.sim, Zapisy.nowyId(), "Przed nocą", gra.kadrWyjscia);
        klatki(60);

        // „Wczytaj zapis” otwiera spis; Enter wczytuje wybrany
        app.idz("zapisy", new EkranZapisow.Dane { tryb = "wczytaj" });
        klatki(40);
        Assert.Same(zapisy, app.aktywny);
        zrzut("wczytaj-spis");
        wcisnij("Delete"); klatki(30);
        zrzut("wczytaj-usun");
        wcisnij("Enter");                        // domyślnie „zostaw” — nic nie znika
        Assert.Equal(3, Zapisy.lista().Count(z => !z.auto));
        wcisnij("Delete"); wcisnij("ArrowLeft"); wcisnij("Enter");   // „usuń” — najnowszy zapis znika
        Assert.Equal(new[] { "Pod pierwszym kręgiem", "Przy szybie" }, Zapisy.lista().Where(z => !z.auto).Select(z => z.nazwa));
        wcisnij("End"); wcisnij("Enter");          // najstarszy: „Przy szybie”
        Assert.Same(gra, app.aktywny);
        Assert.Equal(o.tick, gra.sim.tick);

        // bez trwającej gry (np. po uruchomieniu) „Kontynuuj” wczytuje ostatni nieskończony zapis
        var swiezy = new Kontekst { ctx = p, w = W, h = H };
        var gra2 = new EkranGry(swiezy); swiezy.zarejestruj(gra2);
        var menu2 = new EkranMenu(swiezy); swiezy.zarejestruj(menu2);
        swiezy.idz("menu");
        menu2.klawisz(null, new Klawisz { key = "Enter" });
        Assert.Same(gra2, swiezy.aktywny);
        Assert.Equal(Zapisy.ostatniNieskonczony()!.tick, gra2.sim.tick);
    }
}
