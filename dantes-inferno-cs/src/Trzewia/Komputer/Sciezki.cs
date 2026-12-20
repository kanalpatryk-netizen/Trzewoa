using System.Reflection;
using Trzewia.Rdzen;

namespace Trzewia.Komputer;

/// <summary>
/// Gdzie Trzewia.exe trzyma rzeczy. Dane gry (grafika, dźwięki, filmy, kroje, nastawy) leżą w folderze `dane/` obok
/// programu — w wersji jednoplikowej są w środku programu. Rzeczy gracza (zapis, ustawienia, klawisze, osiągnięcia,
/// atlas, dziennik) idą do `Dokumenty\My Games\Trzewia\` (na Linuksie `~/.local/share/Trzewia`), jak w grach ze Steama — nie do folderu gry, który bywa
/// tylko do odczytu (Program Files) i który podmienia się przy aktualizacji.
/// </summary>
public sealed class Sciezki : IPlikiGracza, IDaneGry
{
    /// <summary>Folder z Trzewia.exe.</summary>
    public static readonly string Gra = AppContext.BaseDirectory;

    /// <summary>Folder `dane/` obok programu.</summary>
    public static readonly string Dane = Path.Combine(Gra, "dane");

    /// <summary>
    /// `Dokumenty\My Games\Trzewia` (Windows sam przekierowuje Dokumenty do OneDrive, jeśli tak ustawiono).
    /// Zmienna środowiskowa TRZEWIA_GRACZ podmienia folder — dla testów, żeby nie ruszały prawdziwych zapisów.
    /// </summary>
    public static readonly string Gracz = UstalGracza();

    public string Folder => Gracz;

    static string UstalGracza()
    {
        var wlasny = Environment.GetEnvironmentVariable("TRZEWIA_GRACZ");
        if (!string.IsNullOrEmpty(wlasny)) return wlasny;
        // Linux (10.11, użytkownik gra na Linux Mint): .NET podaje jako „Dokumenty” katalog domowy, więc pliki gracza
        // idą tam, gdzie trzymają je gry na Linuksie: $XDG_DATA_HOME/Trzewia, zwykle ~/.local/share/Trzewia
        if (OperatingSystem.IsLinux())
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (string.IsNullOrEmpty(xdg)) xdg = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
            return Path.Combine(xdg, "Trzewia");
        }
        var dokumenty = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrEmpty(dokumenty)) dokumenty = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Path.Combine(dokumenty, "My Games", "Trzewia");
    }

    public string? Czytaj(string nazwa)
    {
        try
        {
            var p = Path.Combine(Gracz, nazwa);
            return File.Exists(p) ? File.ReadAllText(p) : null;
        }
        catch (Exception e) { Dziennik.Pisz($"nie czytam {nazwa}: {e.Message}"); return null; }
    }

    /// <summary>
    /// Zapis atomowy: najpierw do pliku tymczasowego, potem podmiana. Gdy prąd zgaśnie albo OneDrive akurat
    /// synchronizuje, zostaje stary plik albo nowy — nigdy przerwany w połowie.
    /// </summary>
    public bool Zapisz(string nazwa, string tresc)
    {
        try
        {
            Directory.CreateDirectory(Gracz);
            var p = Path.Combine(Gracz, nazwa);
            var tmp = p + ".tmp";
            using (var f = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var w = new StreamWriter(f, new System.Text.UTF8Encoding(false)))
            {
                w.Write(tresc);
                w.Flush();
                f.Flush(true);
            }
            File.Move(tmp, p, overwrite: true);
            return true;
        }
        catch (Exception e) { Dziennik.Pisz($"nie zapisuję {nazwa}: {e.Message}"); return false; }
    }

    public IReadOnlyList<string> Lista()
    {
        try { return Directory.Exists(Gracz) ? Directory.GetFiles(Gracz).Select(Path.GetFileName).OfType<string>().ToList() : new List<string>(); }
        catch (Exception e) { Dziennik.Pisz($"nie widzę plików gracza: {e.Message}"); return new List<string>(); }
    }

    public bool Usun(string nazwa)
    {
        try { var p = Path.Combine(Gracz, nazwa); if (File.Exists(p)) File.Delete(p); return true; }
        catch (Exception e) { Dziennik.Pisz($"nie usuwam {nazwa}: {e.Message}"); return false; }
    }

    static readonly Assembly Program = typeof(Sciezki).Assembly;

    /// <summary>Plik z dane/, a gdy go nie ma (wersja jednoplikowa) — zasób wbudowany w program.</summary>
    public Stream? Otworz(string sciezka)
    {
        var p = Path.Combine(Dane, sciezka);
        if (File.Exists(p)) return File.OpenRead(p);
        return Program.GetManifestResourceStream("dane/" + sciezka);
    }
}

/// <summary>Przełączniki Trzewia.exe z wiersza poleceń (gracz żadnego nie potrzebuje; są dla twórców i do testów).</summary>
public static class Uruchomienie
{
    /// <summary>"angle" | "opengl" | null — według ustawień.</summary>
    public static string? Droga;
    public static bool Okno, Pomiar, Licznik;
    /// <summary>Rozmiar okna w pikselach ekranu; 0 — okno zmaksymalizowane, jak w wersji Electron.</summary>
    public static int RozmiarW, RozmiarH;
    /// <summary>Zamknij grę po tylu sekundach (0 — bez końca).</summary>
    public static double PoSekundach;
    public static string? Zrzut, EkranStartowy;
    /// <summary>Zapisz wszystkie nastawy do dane/nastawy/*.json i zakończ.</summary>
    public static bool WypiszNastawy;
    /// <summary>Oprawa walki (Komputer/ZrzutyWalki.cs): katalog na zrzuty walki z bossem bez okna; null — zwykła gra.</summary>
    public static string? ZrzutyWalki;
    /// <summary>Ziarno partii zrzutów (domyślnie 3) i odstęp zwykłych zrzutów w sekundach gry (domyślnie 0,5).</summary>
    public static double? Ziarno;
    public static double CoIleS;
    /// <summary>Okno zapisu zrzutów walki: od tylu sekund od początku zapisu, najdłużej tyle sekund (0 — do końca).</summary>
    public static double OdS, NajdluzejS;
    /// <summary>Oprawa, etap 2: księga zwinięta w walce z bossem (VisualConfig.ZwinietaKsiega) — domyślnie wyłączona.</summary>
    public static bool ZwinietaKsiega;
    /// <summary>Zrzuty walki: ile sekund przed pęknięciem pieczęci zacząć (domyślnie 3).</summary>
    public static double? PrzedS;
    /// <summary>Zrzuty walki jako film: tylko klatki co --co-ile (bez serii przy zdarzeniach) — równy odstęp do wideo.</summary>
    public static bool Film;
    /// <summary>Oprawa, etap 7b: zamiast walki same trzy przerywniki ścięcia głów, klatka co --co-ile (domyślnie 0,1 s).</summary>
    public static bool PodgladPrzerywnikow;
    /// <summary>Oprawa, etap 7c: zamiast walki wstęp Kręgu — film (okno --od/--najdluzej) i scena wejścia, klatka co --co-ile.</summary>
    public static bool PodgladWstepu;
    /// <summary>Film całej partii (menu, wstęp, budowa w przyspieszeniu, walka, kronika) — katalog na klatki.</summary>
    public static string? FilmPelnejGry;
    /// <summary>Film całej partii bez przyspieszenia: budowa też w zwykłym tempie (1×), klatka co 1/30 s — nic nie pominięte.</summary>
    public static bool ZwykleTempo;
    /// <summary>Film pełnej gry, odcinek: zapisz tylko klatki [KlatkiOd, KlatkiDo) — kilka odcinków naraz na kilku rdzeniach.</summary>
    public static long KlatkiOd, KlatkiDo = long.MaxValue;
    /// <summary>Odcinek: tyle klatek przed KlatkiOd rysuje się bez zapisu (cząsteczki, kamera, rycina dochodzą do stanu).</summary>
    public static long Rozgrzewka = 300;
    /// <summary>Oprawa, etap 7d: katalog na tablice podglądu nowych ludzi (Komputer/PodgladLudzi.cs); null — zwykła gra.</summary>
    public static string? PodgladLudzi;
    /// <summary>Oprawa, etap 7d: katalog na upieczone arkusze nowych ludzi (Komputer/PiekarniaLudzi.cs); null — zwykła gra.</summary>
    public static string? WypieczLudzi;
    /// <summary>Piekarnia ludzi: tylko ten arkusz (np. „rycerz-6-z5”).</summary>
    public static string? TylkoArkusz;

    public const string Pomoc = """
        Trzewia.exe [przełączniki]
          --dev            tryb deweloperski (w TS: npm run dev): okienko dewelopera, przyspieszanie czasu, dziennik na konsoli
          --konsola        wpisy dziennika także na konsolę
          --angle          karta przez ANGLE (Direct3D 11) — domyślnie na Windows
          --opengl         karta przez zwykły OpenGL
          --okno           start w oknie, nawet gdy w ustawieniach jest pełny ekran
          --rozmiar WxH    rozmiar okna w pikselach (np. 1920x1080)
          --licznik        licznik wydajności (F3) od startu
          --po N           zamknij po N sekundach (pomiary, testy)
          --zrzut plik.png przed zamknięciem zapisz obraz ostatniej klatki
          --pomiar         przed zamknięciem wypisz wynik licznika F3
          --ekran nazwa    bez filmu intro, po ładowaniu od razu ten ekran: gra (nowa partia), samouczek, ustawienia,
                           osiagniecia, bestiariusz (atlas), menu; „proba” — ekran próbny bez ładowania; „wczytaj” — gra
                           z najnowszego zapisu
          --wypisz-nastawy zapisz wszystkie liczby gry do dane/nastawy/*.json (punkt wyjścia do zmian) i zakończ
          --zwinieta-ksiega  w walce z bossem księga zwinięta do paska (próba z planu oprawy, domyślnie wyłączona)
          --przed S          zrzuty walki: zacznij S sekund przed pęknięciem pieczęci (domyślnie 3)
          --film             zrzuty walki: tylko klatki co --co-ile, bez serii przy zdarzeniach, JPEG (do złożenia filmu)
          --zrzuty-walki KATALOG
                           bez okna: bot gra partię do walki z bossem i zapisuje klatki PNG i klatki.json (porównania
                           oprawy przed/po; rozmiar z --rozmiar, domyślnie 1920x1080); z nim:
          --ziarno N       ziarno partii (domyślnie 3)
          --co-ile S       zwykłe zrzuty co S sekund gry (domyślnie 0.5); przy zdarzeniach — seria klatka po klatce
          --od S, --najdluzej S
                           zapisuj dopiero od S sekund zapisu / kończ po S sekundach (szybkie próby strojenia)
          --podglad-przerywnikow
                           zamiast walki same trzy przerywniki ścięcia głów Cerbera (pitbull, wilk, doberman), klatka
                           co --co-ile s filmu (domyślnie 0.1), JPEG — do szybkiego obejrzenia bez rozgrywania partii
          --podglad-wstepu zamiast walki wstęp Kręgu: film (od --od s, najwyżej --najdluzej s) i scena wejścia
                           (szóstka idzie do szybu), klatka co --co-ile s (domyślnie 0.5), JPEG
          --podglad-ludzi KATALOG
                           bez okna: tablice PNG nowych ludzi (etap 7d) — stroje w kilku wielkościach obok starych
                           arkuszy, pozy i animacje
          --wypiecz-ludzi KATALOG
                           bez okna: piecze arkusze nowych ludzi (etap 7d) do KATALOGU (w repozytorium:
                           dane/grafika/duszki-ludzie) — te same animacje i poziomy co stare arkusze; --tylko NAZWA
                           piecze jeden arkusz (np. rycerz-6-z5)
          --film-pelny KATALOG
                           bez okna: cała partia Dante's Inferno od menu — „Nowa gra”, wstęp (film i
                           scena wejścia), budowa w przyspieszeniu aż do pęknięcia pieczęci, walka z Cerberem w
                           zwykłym tempie (obie cutscenki), kronika; klatki JPEG + klatki.json (--ziarno, --rozmiar)
          --zwykle-tempo   film pełnej gry bez przyspieszenia: budowa też w zwykłym tempie (1×), od menu do kroniki
                           każda sekunda gry to sekunda filmu (30 klatek)
          --klatki OD:DO   film pełnej gry: zapisz tylko klatki od OD do DO (bez DO), wcześniejsze licz bez rysunku —
                           kilka odcinków naraz na kilku rdzeniach (OD powyżej końca: tylko policz klatki)
          --rozgrzewka N   odcinek: N klatek przed OD rysuje się bez zapisu (domyślnie 300)
        """;

    public static void Ustaw(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i], nast = i + 1 < args.Length ? args[i + 1] : "";
            switch (a)
            {
                case "--dev": Tryb.Dev = true; break;
                case "--konsola": Tryb.NaKonsole = true; break;
                case "--opengl": Droga = "opengl"; break;
                case "--angle": Droga = "angle"; break;
                case "--okno": Okno = true; break;
                case "--pomiar": Pomiar = true; break;
                case "--licznik": Licznik = true; break;
                case "--ekran": EkranStartowy = nast; i++; break;
                case "--po": PoSekundach = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--zrzut": Zrzut = nast; i++; break;
                case "--rozmiar":
                    var cz = nast.Split('x', 'X', '×');
                    if (cz.Length == 2) { RozmiarW = int.Parse(cz[0]); RozmiarH = int.Parse(cz[1]); }
                    i++; break;
                case "--wypisz-nastawy": WypiszNastawy = true; break;
                case "--zrzuty-walki": ZrzutyWalki = nast; i++; break;
                case "--ziarno": Ziarno = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--co-ile": CoIleS = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--od": OdS = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--najdluzej": NajdluzejS = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--zwinieta-ksiega": ZwinietaKsiega = true; break;
                case "--przed": PrzedS = double.Parse(nast, System.Globalization.CultureInfo.InvariantCulture); i++; break;
                case "--film": Film = true; break;
                case "--podglad-przerywnikow": PodgladPrzerywnikow = true; break;
                case "--podglad-wstepu": PodgladWstepu = true; break;
                case "--film-pelny": FilmPelnejGry = nast; i++; break;
                case "--zwykle-tempo": ZwykleTempo = true; break;
                case "--klatki":
                    var kl = nast.Split(':');
                    KlatkiOd = long.Parse(kl[0]);
                    KlatkiDo = kl.Length > 1 && kl[1] != "" ? long.Parse(kl[1]) : long.MaxValue;
                    i++; break;
                case "--rozgrzewka": Rozgrzewka = long.Parse(nast); i++; break;
                case "--podglad-ludzi": PodgladLudzi = nast; i++; break;
                case "--wypiecz-ludzi": WypieczLudzi = nast; i++; break;
                case "--tylko": TylkoArkusz = nast; i++; break;
                case "--pomoc": case "-h": case "--help": Console.WriteLine(Pomoc); Environment.Exit(0); break;
            }
        }
    }
}
