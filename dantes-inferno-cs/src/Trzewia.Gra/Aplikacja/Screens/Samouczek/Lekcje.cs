// (12.12, prośba użytkownika) NOWY SAMOUCZEK — „kompletnie inny, nie ma być w Dante's Inferno… nawet nie ma być w kopalni,
// tylko na łące… zamiast ludu, który się je, mają być owce… kopanie w dół ma działać normalnie, tak samo jak budowanie…
// samouczek ma uczyć wszystkiego, co jest do tej pory dostępne w grze”.
//
// TREŚĆ NAUKI: lekcje na łące (świat World.generujLake). Każda lekcja ma słowo pasterza (po co), kroki do odhaczenia —
// każdy krok zalicza się sam, gdy gracz naprawdę zrobi to, o co chodzi (zdarzenie z ekranu gry albo stan świata) —
// i zdanie na koniec. Wskazania: miejsce na łące (kafle) albo pole interfejsu (piksele). Logika — EkranSamouczka.cs,
// wygląd tabliczki — EkranSamouczka.Rysuj.cs.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyOltarz;
using SLud = Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Aplikacja
{
    /// <summary>Na co wskazuje nauka: miejsce na łące (kafle) albo pole interfejsu (piksele ekranu).</summary>
    public sealed class Wskazanie
    {
        /// <summary>True — miejsce w świecie (x, y, r w kaflach); false — prostokąt na ekranie (o).</summary>
        public bool swiat;
        public double x, y, r;
        public Obszar o;
        /// <summary>Napis przy wskazaniu („tutaj”, „grabarz”).</summary>
        public string? podpis;
        /// <summary>Świat: pokaz przeciągnięcia — od (x, y) o tyle kafli (dół, szyb, ramka).</summary>
        public double ciagnijX, ciagnijY;

        public static Wskazanie Swiat(double x, double y, double r, string? podpis = null, double ciagnijX = 0, double ciagnijY = 0) =>
            new Wskazanie { swiat = true, x = x, y = y, r = r, podpis = podpis, ciagnijX = ciagnijX, ciagnijY = ciagnijY };

        public static Wskazanie? Pole(Obszar? o, string? podpis = null) => o is { } q ? new Wskazanie { o = q, podpis = podpis } : null;

        /// <summary>Pole w oknie postaci (możliwość) — albo null, gdy okna nie ma.</summary>
        public static Wskazanie? Pole(PoleOkna? p, string? podpis = null) => p != null ? Pole(new Obszar(p.x, p.y, p.w, p.h), podpis) : null;
    }

    /// <summary>Jeden krok lekcji — jedno krótkie polecenie.</summary>
    public sealed class Krok
    {
        public Func<EkranSamouczka, string> tekst = _ => "";
        /// <summary>Klawisze z klawiszologii, które to robią (rysowane jako klawisze; na telefonie znikają).</summary>
        public Akcja[] klawisze = Array.Empty<Akcja>();
        /// <summary>Dopisek o myszy albo palcu („prawy przycisk myszy”).</summary>
        public string? mysz;
        public Func<EkranSamouczka, Wskazanie?>? wskaz;
        /// <summary>Pokaz gestu na płycie: 'przeciagnij' | 'kolko'.</summary>
        public string? gest;
        /// <summary>Czy krok zrobiony — zdarzenie z ekranu gry (null przy sprawdzaniu stanu) albo stan świata.</summary>
        public Func<EkranSamouczka, ZdarzenieGry?, bool>? gotowe;
        /// <summary>Krok opisowy — kończy go „Rozumiem”.</summary>
        public bool rozumiem;
        /// <summary>Krok stanu (zaznaczenie, wybrany plan): gdy przestanie być prawdą, nauka cofa się do niego.</summary>
        public bool cofa;
        /// <summary>Krok czekania (grabarze kopią, rycerz walczy) — czas płynie wtedy szybciej.</summary>
        public bool czekaj;
        /// <summary>Przy wejściu w krok.</summary>
        public Action<EkranSamouczka>? wejdz;
    }

    /// <summary>Lekcja: tytuł, słowo pasterza, kroki i zdanie na koniec.</summary>
    public sealed class Lekcja
    {
        public string tytul = "";
        /// <summary>Co mówi stary pasterz — po co ta lekcja (jedno, dwa zdania).</summary>
        public string slowo = "";
        public List<Krok> kroki = new List<Krok>();
        /// <summary>Co się właśnie stało i co jeszcze warto wiedzieć.</summary>
        public Func<EkranSamouczka, string> koniec = _ => "";
        /// <summary>Przed lekcją: kamera, zaznaczenie, zasoby na naukę.</summary>
        public Action<EkranSamouczka>? przygotuj;
        /// <summary>Lekcja liny przy jamie u wejścia na schody: do niej (włącznie) lina nie spada tam sama (StanLaki.bezLinyWejscia).</summary>
        public bool linaWejscia;
    }

    public static class Lekcje
    {
        static string S(double x) => JS.S(x);
        static Func<EkranSamouczka, string> T(string t) => _ => t;

        // ------------------------------------------------------------------ kroki, które się powtarzają

        /// <summary>„Zaznacz grabarzy / mnichów / rycerza” — ramka roli w księdze albo klawisz.</summary>
        static Krok zaznaczRole(string rola, string tekst) => new Krok
        {
            tekst = T(tekst),
            klawisze = new[] { rola == "robotnik" ? Akcja.robotnicy : rola == "pobozny" ? Akcja.pobozni : Akcja.rycerz },
            wskaz = s => Wskazanie.Pole(s.gra.miejscePolaDruzyny("rola", rola)),
            gotowe = (s, _) => s.zaznaczeniCalaRola(rola),
            cofa = true,
        };

        /// <summary>„Wybierz w menu budowy…” — najpierw młotek (menu zamknięte), potem kafel szablonu.</summary>
        static Krok wybierzSzablon(string szablon, string tekst) => new Krok
        {
            tekst = T(tekst),
            klawisze = new[] { Akcja.planuj },
            wskaz = s => s.gra.menuBudowy ? Wskazanie.Pole(s.gra.poleBudowy("szablon", szablon)) : Wskazanie.Pole(s.gra.poleBudowy("buduj"), "budowa"),
            gotowe = (s, _) => s.gra.szablon == szablon,
            cofa = true,
        };

        /// <summary>„Zaznacz grabarzy i dotknij planu” — rozkaz przyjęty na plan tego rodzaju.</summary>
        static Krok grabarzeNaPlan(string rodzaj, string tekst, Func<Pomieszczenie, bool>? jaki = null) => new Krok
        {
            tekst = T(tekst),
            klawisze = new[] { Akcja.robotnicy },
            wskaz = s => s.planRodzaju(rodzaj, jaki) is { } p ? Wskazanie.Swiat(p.x + p.w / 2, p.y + p.h / 2, Math.Max(p.w, p.h) / 2 + 0.8, "plan") : null,
            gotowe = (s, _) => s.ktosNaPlanie(rodzaj, jaki),
            // plan leży — planowanie się kończy (inaczej dotknięcie planu kładłoby następny); w grze robi to Esc
            wejdz = s => s.gra.ustawSzablon(null),
        };

        // ------------------------------------------------------------------ lekcje

        static List<Lekcja>? lekcje;
        /// <summary>Wszystkie lekcje (budowane raz).</summary>
        public static List<Lekcja> WSZYSTKIE => lekcje ??= zbuduj();

        static List<Lekcja> zbuduj() => new List<Lekcja>
        {
            // 1 ---------------------------------------------------------------------------------------------------- kamera
            new Lekcja
            {
                tytul = "Łąka",
                slowo = "Pielgrzymi rozbili obóz na łące i czekają na twój znak. Zanim cokolwiek im każesz, rozejrzyj się.",
                przygotuj = s => s.pokazObozu(13),
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Przesuń widok: przeciągnij płytę prawym przyciskiem myszy."), mysz = "na ekranie dotykowym — palcem", gest = "przeciagnij",
                        gotowe = (s, z) => z?.typ == "kamera" && s.kameraOdeszla(3),
                    },
                    new Krok
                    {
                        tekst = T("Przybliż i oddal widok kółkiem myszy."), klawisze = new[] { Akcja.przyblizenie, Akcja.oddalenie }, mysz = "albo dwoma palcami", gest = "kolko",
                        gotowe = (s, z) => z?.typ == "kamera" && z.rodzaj == "zoom" && s.zoomZmieniony(0.25),
                    },
                    new Krok
                    {
                        tekst = T("Naciśnij C — kamera wróci do obozu."), klawisze = new[] { Akcja.kamera },
                        gotowe = (_, z) => z?.typ == "kamera" && z.rodzaj == "powrot",
                    },
                },
                koniec = T("Pośrodku obozu stoi kapliczka, obok dymi ognisko. Po lewej namioty i worki z jabłkami, po prawej rzeźnia, dźwignia i zagroda owiec. Pod trawą jest ziemia, a niżej skała: wszystko da się kopać."),
            },

            // 2 ------------------------------------------------------------------------------------------------ lud i role
            new Lekcja
            {
                tytul = "Pielgrzymi",
                slowo = "Twój lud to garstka pielgrzymów: dwóch mnichów, trzech grabarzy i rycerz. Każdy potrafi co innego.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.pokazObozu(13); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Mnisi modlą się, odprawiają rytuały przy kapliczce i sprowadzają cud. Grabarze kopią, budują, noszą i ubijają owce. Rycerz walczy — także z wilkiem."),
                        rozumiem = true,
                    },
                    zaznaczRole("robotnik", "Zaznacz grabarzy: dotknij ich ramki w księdze pod płytą albo naciśnij A."),
                    zaznaczRole("pobozny", "Teraz mnichów: ich ramka albo S."),
                    zaznaczRole("rycerz", "I rycerza: ramka albo D."),
                    new Krok
                    {
                        tekst = T("Zaznacz kilku naraz ramką: przeciągnij lewym przyciskiem po płycie wokół postaci."), mysz = "palcem — przytrzymaj i ciągnij",
                        wskaz = s => s.wskazLudu("ludzie"),
                        gotowe = (_, z) => z?.typ == "zaznaczono" && z.rodzaj == "ramka" && z.ile >= 1,
                    },
                },
                koniec = T("Shift z kliknięciem dokłada albo zdejmuje jedną postać. Esc odznacza wszystkich."),
            },

            // 3 ------------------------------------------------------------------------------------------------ sterowanie
            new Lekcja
            {
                tytul = "Prowadź sam",
                slowo = "Każdego pielgrzyma możesz poprowadzić sam, krok po kroku — jak pasterz, który idzie przodem stada.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.pokazObozu(16); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Dotknij jednego grabarza na płycie — od razu przejdzie pod twoje sterowanie."),
                        wskaz = s => s.wskazPostac("robotnik", "grabarz"),
                        gotowe = (s, _) => s.gra.postacSterowana != null,
                        cofa = true,
                    },
                    new Krok
                    {
                        tekst = T("Prowadź go klawiszami W, A, S, D albo strzałkami. Kamera pójdzie za nim."), mysz = "na telefonie — strzałki na płycie",
                        wejdz = s => s.zapamietajPozycje(),
                        gotowe = (s, _) => s.sterowanaOdeszla(3),
                    },
                    new Krok
                    {
                        tekst = T("Naciśnij Q — zobaczysz jego okno: co robi i co może."), klawisze = new[] { Akcja.sterowanie },
                        gotowe = (s, z) => z?.typ == "sterowanie" && !z.stoi && s.gra.zaznaczeni.Count == 1,
                    },
                    new Krok
                    {
                        tekst = T("W oknie są jego możliwości: dotknij którejś albo wybierz ją cyfrą. Q wraca do prowadzenia, a Esc puszcza postać."),
                        rozumiem = true,
                    },
                },
                koniec = T("Grabarz prowadzony w ścianę kuje ją. Puszczony wraca do swoich zajęć: je, gdy jest głodny, i pracuje sam."),
            },

            // 4 --------------------------------------------------------------------------------------------------- rozkazy
            new Lekcja
            {
                tytul = "Rozkazy",
                slowo = "Całą gromadę prowadzi się jednym dotknięciem: zaznaczasz, a potem wskazujesz miejsce.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.pokazObozu(13); },
                kroki = new List<Krok>
                {
                    zaznaczRole("robotnik", "Zaznacz grabarzy (A)."),
                    new Krok
                    {
                        tekst = T("Dotknij trawy przy namiotach — pójdą tam."),
                        wskaz = s => Wskazanie.Swiat(s.cx - 23 + 0.5, s.nadTrawa + 0.4, 2.2, "tutaj"),
                        gotowe = (_, z) => z?.typ == "polecenie" && z.rodzaj == "idz" && z.przyjeli > 0,
                    },
                    new Krok
                    {
                        tekst = T("Zmieniłeś zdanie? Naciśnij V — rozkaz przepada, a oni wracają do swoich zajęć."), klawisze = new[] { Akcja.odwolaj },
                        mysz = "albo przycisk „odwołaj” przy młotku",
                        wskaz = s => Wskazanie.Pole(s.gra.poleBudowy("odwolaj")),
                        gotowe = (_, z) => z?.typ == "polecenie" && z.rodzaj == "odwolaj",
                    },
                },
                koniec = T("Kto nie może dojść, odmawia — w miejscu rozkazu miga wtedy czerwony krzyżyk. Rozkaz trwa, póki go nie wykonają albo nie odwołasz."),
            },

            // 5 ------------------------------------------------------------------------------------------------------ wilk
            new Lekcja
            {
                tytul = "Wilk",
                slowo = "Z lasu wychodzi wilk. Poluje na owce, a kto stanie mu na drodze, też oberwie.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.przywolajWilka(); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Wilk wychodzi spomiędzy drzew i idzie na stado w zagrodzie."), czekaj = true,
                        wskaz = s => s.wskazWilka(),
                        gotowe = (s, _) => s.wilkNaLace(),
                    },
                    new Krok
                    {
                        tekst = T("Rycerz sam rusza na wilka, gdy ten podejdzie. Możesz go posłać: zaznacz rycerza (D) i dotknij trawy przy wilku."),
                        klawisze = new[] { Akcja.rycerz },
                        wskaz = s => s.wskazWilka(),
                        gotowe = (s, _) => s.rycerzWalczy() || s.wilkPrzegnany(),
                    },
                    new Krok
                    {
                        tekst = T("Walka trwa. Ranny wilk ucieka do lasu, a zabity już nie wróci."), czekaj = true,
                        wskaz = s => s.wskazWilka(),
                        gotowe = (s, _) => s.wilkPrzegnany(),
                    },
                },
                koniec = T("Za zamkniętą bramą owce są bezpieczne — przez płot wilk nie przejdzie. Rycerza chroni zbroja z kuźni (o niej dalej). Gdy rycerz zginie, grabarze zakładają hełmy i walczą zamiast niego."),
            },

            // 6 --------------------------------------------------------------------------------------------- dół na urobek
            new Lekcja
            {
                tytul = "Dół na urobek",
                slowo = "Grabarz kopie kawałek po kawałku, a urobek musi gdzieś wynieść. Zanim zaczniesz kopać, przygotuj dół.",
                przygotuj = s => { s.gra.odznaczWszystkich(); if (s.propozycjaDolu() is { } d) s.pokazMiejsce(d.x - 2, d.y, 15); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Otwórz menu budowy: młotek nad księgą albo B."), klawisze = new[] { Akcja.planuj },
                        wskaz = s => Wskazanie.Pole(s.gra.poleBudowy("buduj"), "budowa"),
                        gotowe = (s, _) => s.gra.menuBudowy || s.gra.szablon != null,
                    },
                    wybierzSzablon("dol", "Wybierz „dół na urobek”."),
                    new Krok
                    {
                        tekst = T("Przeciągnij po trawie w bok, zaczynając tam, gdzie stoi się na ziemi — jak pokazuje strzałka."),
                        wskaz = s => s.propozycjaDolu() is { } d ? Wskazanie.Swiat(d.x + 0.5, d.y + 0.5, 1.4, "przeciągnij", d.x2 - d.x, 0) : null,
                        gotowe = (s, z) => (z?.typ == "plan" && z.rodzaj == "dol") || s.planRodzaju("dol") != null,
                    },
                    grabarzeNaPlan("dol", "Zaznacz grabarzy (A) i dotknij planu dołu — wykopią go."),
                    new Krok
                    {
                        tekst = T("Patrz: grabarze biorą kilofy i łopaty, kopią dół, a ziemię z niego sypią na wał obok."), czekaj = true,
                        wskaz = s => s.planRodzaju("dol") is { } p ? Wskazanie.Swiat(p.x + p.w / 2, p.y + p.h / 2, Math.Max(p.w, p.h) / 2 + 0.8) : null,
                        gotowe = (s, _) => s.sim.pomieszczenia.Any(p => p.rodzaj == "dol" && p.gotowe),
                    },
                },
                koniec = T("Gotowy dół przyjmuje urobek z kopania. Pełny zasypuje się do równa — wtedy trzeba wykopać nowy. Bez dołu grabarze nie mają gdzie wysypać ziemi i przestają kopać. Planowanie kończy Esc albo prawy przycisk; prawy przycisk na planie go skreśla."),
            },

            // 7 --------------------------------------------------------------------------------------------- kopanie ramką
            new Lekcja
            {
                tytul = "Kopanie",
                slowo = "Teraz możesz kopać. Najprościej ramką: zaznaczasz grabarzy i obwodzisz ziemię, którą mają wybrać.",
                przygotuj = s => { s.gra.ustawSzablon(null); s.gra.odznaczWszystkich(); if (s.propozycjaPasa() is { } p) s.pokazMiejsce(p.x + p.w / 2, p.y, 15); },
                kroki = new List<Krok>
                {
                    zaznaczRole("robotnik", "Zaznacz grabarzy (A)."),
                    new Krok
                    {
                        tekst = T("Przeciągnij ramkę lewym przyciskiem po pasie ziemi pod trawą — jeden rząd w głąb."),
                        wskaz = s => s.propozycjaPasa() is { } p ? Wskazanie.Swiat(p.x, p.y + 0.5, 1.1, "od tu…", p.w, 0) : null,
                        gotowe = (_, z) => z?.typ == "polecenie" && z.rodzaj == "obszar" && z.przyjeli > 0,
                    },
                    new Krok
                    {
                        tekst = T("Grabarz najpierw szykuje narzędzia, potem kuje. Urobek zostaje przy przodku — gdy zbierze się go kupa albo robota się skończy, grabarz ładuje go łopatą do kosza i niesie do dołu."),
                        czekaj = true,
                        wskaz = s => s.wskazKopiacego(),
                        gotowe = (s, _) => s.urobekWDolach() > 0,
                    },
                    new Krok
                    {
                        tekst = T("Pamiętaj: lud wchodzi w górę najwyżej o jeden stopień. Z głębszej jamy sam nie wyjdzie — dlatego w głąb kopie się schodami."),
                        rozumiem = true,
                    },
                },
                koniec = T("Grabarz zaznaczony i skierowany na skałę też kopie — dotknij jej, a pójdzie kuć. Ramka nie ma granic: obwiedź, ile chcesz."),
            },

            // 8 ------------------------------------------------------------------------------------------------------ szyb
            new Lekcja
            {
                tytul = "Szyb w głąb",
                slowo = "Szyb to schody w głąb ziemi: schodzi się nim i nim wraca.",
                przygotuj = s => { s.gra.odznaczWszystkich(); if (s.propozycjaSzybu() is { } p) s.pokazMiejsce(p.x - 3, p.y + 3, 14); },
                kroki = new List<Krok>
                {
                    wybierzSzablon("szyb", "Otwórz menu budowy (B) i wybierz „szyb”."),
                    new Krok
                    {
                        tekst = T("Przeciągnij od miejsca, gdzie stoi się na trawie, w bok i w dół — schody pójdą skosem."),
                        wskaz = s => s.propozycjaSzybu() is { } p ? Wskazanie.Swiat(p.x + 0.5, p.y + 0.5, 1.3, "przeciągnij", p.x2 - p.x, p.y2 - p.y) : null,
                        gotowe = (s, z) => (z?.typ == "plan" && z.rodzaj == "szyb") || s.planRodzaju("szyb") != null,
                    },
                    grabarzeNaPlan("szyb", "Zaznacz grabarzy (A) i dotknij planu szybu."),
                    new Krok
                    {
                        tekst = T("Kopią stopień po stopniu. Gdy zejdą w ciemność, grabarz zawiesi na ścianie pochodnię."), czekaj = true,
                        wskaz = s => s.wskazPochodni() ?? s.wskazKopiacego(),
                        gotowe = (s, _) => s.pochodniaWSzybie() || s.wykutychZPlanu("szyb") >= 10,
                    },
                },
                koniec = T("Pochodnia świeci tylko na kilka kroków. Gdy przodek odejdzie dalej, grabarz przenosi ją bliżej, a zostawiona — dopala się i gaśnie."),
            },

            // 9 -------------------------------------------------------------------------------------------------- korytarz
            new Lekcja
            {
                tytul = "Korytarz",
                slowo = "Szybem schodzi się w głąb, korytarzem idzie w bok — prosto, na wysokość człowieka. Tak dochodzi się pod ziemią do żył rudy i złota.",
                przygotuj = s => { s.gra.odznaczWszystkich(); if (s.dnoSzybu() is { } d) s.pokazMiejsce(d.x - 3, d.y - 1, 14); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Korytarz zaczyna się tam, gdzie się stoi — tu: na dnie szybu. Poczekaj, aż grabarze się do niego dokopią."), czekaj = true,
                        wskaz = s => s.wskazKopiacego(),
                        gotowe = (s, _) => s.szybGotowy(),
                    },
                    wybierzSzablon("korytarz", "Otwórz menu budowy i wybierz „korytarz”."),
                    new Krok
                    {
                        tekst = T("Przeciągnij od dna szybu w bok, dalej od schodów — jak pokazuje strzałka."),
                        wskaz = s => s.propozycjaKorytarza() is { } k ? Wskazanie.Swiat(k.x + 0.5, k.y + 0.5, 1.3, "przeciągnij", k.x2 - k.x, 0) : null,
                        gotowe = (s, z) => (z?.typ == "plan" && z.rodzaj == "korytarz") || s.planRodzaju("korytarz") != null,
                    },
                    grabarzeNaPlan("korytarz", "Zaznacz grabarzy (A) i dotknij planu korytarza."),
                    new Krok
                    {
                        tekst = T("Kują chodnik w bok, a urobek noszą schodami na górę, do dołu."), czekaj = true,
                        wskaz = s => s.wskazKopiacego(),
                        gotowe = (s, _) => s.planLekcji("korytarz") is { gotowe: true } || s.wykutychZPlanu("korytarz") >= 6,
                    },
                },
                koniec = T("Korytarz idzie prosto w bok, najwyżej na trzydzieści kroków, a jego podłoga musi być lita. Z korytarza, tak jak z szybu, kuje się izby."),
            },

            // 10 ----------------------------------------------------------------------------------------- ciemność i obłęd
            new Lekcja
            {
                tytul = "Ciemność",
                slowo = "Trzewia ziemi nie są dla ludzi. Kto długo przebywa pod ziemią, powoli traci rozum.",
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Pod ziemią rośnie obłęd — powoli, ale nie mija i nie da się go uleczyć. Niespokojny pracuje wolniej, obłąkany miewa napady."),
                        rozumiem = true,
                    },
                    new Krok
                    {
                        tekst = T("Dotknij zagiętego rogu kartki w księdze — na drugiej stronie zobaczysz, co dzieje się w głowach ludu."),
                        wskaz = s => Wskazanie.Pole(s.poleKsiegi("kartka")),
                        gotowe = (_, _) => Ksiega.Strona == 1,
                    },
                    new Krok
                    {
                        tekst = T("Wróć na pierwszą stronę tym samym rogiem."),
                        wskaz = s => Wskazanie.Pole(s.poleKsiegi("kartka")),
                        gotowe = (_, _) => Ksiega.Strona == 0,
                    },
                },
                koniec = T("Trzymaj lud jak najwięcej na trawie, a pod ziemię posyłaj do pracy, nie na zawsze."),
            },

            // 11 --------------------------------------------------------------------------------------------- izba w skale
            new Lekcja
            {
                tytul = "Izba w skale",
                slowo = "Pod ziemią wykuwa się izby: kuźnię, warsztat i sypialnię. Plan kładziesz w skale, a grabarze go wykuwają.",
                przygotuj = s => { s.gra.odznaczWszystkich(); if (s.propozycjaIzby("kuznia") is { } p) s.pokazMiejsce(p.x, p.y, 14); },
                kroki = new List<Krok>
                {
                    wybierzSzablon("kuznia", "Otwórz menu budowy i wybierz „kuźnię”."),
                    new Krok
                    {
                        tekst = T("Dotknij skały przy szybie, tam gdzie świeci znak — obrys musi być jasny, nie czerwony."),
                        wskaz = s => s.propozycjaIzby("kuznia") is { } p ? Wskazanie.Swiat(p.x + 0.5, p.y - 0.5, 2.4, "tutaj") : null,
                        gotowe = (s, _) => s.planRodzaju("kuznia", p => p.naZiemi != true) != null,
                    },
                    grabarzeNaPlan("kuznia", "Zaznacz grabarzy (A) i dotknij planu — wykują izbę.", p => p.naZiemi != true),
                },
                koniec = T("Kuźnia przerabia żelazo na zbroję dla rycerza i ulepsza rzeczy z ekwipunku, warsztat — złoto na wiarę. Żelazo i złoto grabarze wybierają z żył: rdzawej i złotej skały. Gotowa izba pojawi się w oknie grabarza jako „Pracuj w kuźni”."),
            },

            // 12 ----------------------------------------------------------------------------------------------- ekwipunek
            new Lekcja
            {
                tytul = "Ekwipunek",
                slowo = "Każdy pielgrzym niesie swoje rzeczy: broń, strój i skrzynię z zapasem. Co cięższe, mocniej bije albo lepiej chroni — ale ciąży w marszu.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.pokazObozu(13); },
                kroki = new List<Krok>
                {
                    zaznaczRole("rycerz", "Zaznacz rycerza: jego ramka w księdze albo D."),
                    new Krok
                    {
                        tekst = T("W oknie rycerza, po prawej, jest mały kwadracik ze skrzynią. Dotknij go albo naciśnij I."),
                        klawisze = new[] { Akcja.ekwipunek },
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("ekwipunek"), "ekwipunek"),
                        gotowe = (s, _) => s.gra.otwarteOknoEkwipunku,
                        cofa = true,
                    },
                    new Krok
                    {
                        tekst = T("U góry to, co rycerz ma na sobie, niżej jego skrzynia. Dotknij „Przeszywanicy” — jest dużo lżejsza od kolczugi."),
                        wskaz = s => s.poleRzeczy("zaloz", "przeszywanica", "załóż"),
                        // stan, nie zdarzenie: kto wrócił do lekcji w przeszywanicy, nie musi jej zdejmować i zakładać
                        gotowe = (s, _) => s.rycerzNosi("przeszywanica"),
                    },
                    new Krok
                    {
                        tekst = T("Statystyki pod skrzynią już się zmieniły: w lżejszym stroju rycerz chodzi szybciej i wolniej głodnieje, ale słabiej go chroni. Zielone liczby są lepsze niż na początku, czerwone — gorsze."),
                        rozumiem = true,
                    },
                    new Krok
                    {
                        tekst = T("Przy rzeczach na sobie jest „Ulepsz”: kuźnia podniesie poziom za żelazo. Dotknij go przy mieczu."),
                        wskaz = s => s.poleRzeczy("ulepsz", "miecz", "ulepsz"),
                        gotowe = (s, _) => s.ulepszenieRycerza(),
                    },
                },
                koniec = T("Ulepszenie czeka w kolejce kuźni: zrobi je grabarz, który w niej pracuje, gdy będzie żelazo — w oknie widać, ile już zrobił. Każdy zaczyna z rzeczami na 1. poziomie, najwyższy jest 5. Okno zamyka ×, kwadracik, I albo Esc."),
            },

            // 13 ---------------------------------------------------------------------------------------------- dom na łące
            new Lekcja
            {
                tytul = "Dom na łące",
                slowo = "Na trawie izby się nie wykuwa — stawia się ją z drewna. Ten sam plan, inna robota.",
                przygotuj = s => { s.gra.odznaczWszystkich(); if (s.propozycjaDomu() is { } p) s.pokazMiejsce(p.x, p.y, 14); },
                kroki = new List<Krok>
                {
                    wybierzSzablon("sypialnia", "Otwórz menu budowy i wybierz „sypialnię”."),
                    new Krok
                    {
                        tekst = T("Dotknij trawy na wolnej łące, po lewej za namiotami."),
                        wskaz = s => s.propozycjaDomu() is { } p ? Wskazanie.Swiat(p.x + 0.5, p.y - 1, 2.8, "tutaj") : null,
                        gotowe = (s, _) => s.planRodzaju("sypialnia", p => p.naZiemi == true) != null,
                    },
                    grabarzeNaPlan("sypialnia", "Zaznacz grabarzy (A) i dotknij planu — postawią dom.", p => p.naZiemi == true),
                    new Krok
                    {
                        tekst = T("Grabarze stawiają podwalinę, potem ściany z bali, krokwie i gonty."), czekaj = true,
                        wskaz = s => s.planRodzaju("sypialnia", p => p.naZiemi == true) is { } p ? Wskazanie.Swiat(p.x + p.w / 2, p.y + p.h / 2, p.w / 2 + 1) : null,
                        gotowe = (s, _) => s.sim.pomieszczenia.Any(p => p.rodzaj == "sypialnia" && p.naZiemi == true && p.gotowe),
                    },
                },
                koniec = T("Dom na trawie stoi z drewna, izba pod ziemią jest wykuta w skale — działają tak samo. W sypialni zmęczony zrzuca osłabienia: w jego oknie wybierz „Idź spać”."),
            },

            // 14 --------------------------------------------------------------------------------------------------- księga
            new Lekcja
            {
                tytul = "Księga",
                slowo = "Księga pod płytą mówi wszystko o twoim ludzie i o tym, czym płacisz.",
                przygotuj = s => { s.gra.ustawSzablon(null); s.gra.odznaczWszystkich(); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Wiara rośnie, gdy mnisi się modlą — płacisz nią za cud i szepty. Krew płynie z każdej śmierci i z ofiar — płacisz nią za rytuały i liny. Jedzenie to jabłka w workach i mięso."),
                        wskaz = s => Wskazanie.Pole(s.obszarZasobow()),
                        rozumiem = true,
                    },
                    new Krok
                    {
                        tekst = T("Dotknij plakietki przy jedzeniu — otworzysz okno racji."),
                        wskaz = s => Wskazanie.Pole(s.poleKsiegi("racje")),
                        gotowe = (s, _) => s.gra.otwarteOknoRacji,
                    },
                    new Krok
                    {
                        tekst = T("Wybierz rację: suta syci lepiej, ale szybciej opróżnia worki; głodowa oszczędza jedzenie, lecz lud słabnie."),
                        wskaz = s => Wskazanie.Pole(s.gra.obszarWyborow("racje")),
                        gotowe = (s, _) => !s.gra.otwarteOknoRacji,
                    },
                    new Krok
                    {
                        tekst = T("Złożone dłonie to oddanie — jak mocno lud w ciebie wierzy. Rośnie od cudów i modlitw, a spada, gdy milczysz."),
                        rozumiem = true,
                    },
                    new Krok
                    {
                        tekst = T("Księga zasłania dół płyty. Dotknij medalionu z księgą nad jej środkiem — zjedzie w dół ekranu razem z młotkiem."),
                        wskaz = s => Wskazanie.Pole(s.gra.zakladkaKsiegi),
                        gotowe = (s, _) => s.gra.panelDolnySchowany,
                    },
                    new Krok
                    {
                        tekst = T("Został sam medalion. Dotknij go jeszcze raz — księga wróci na miejsce."),
                        wskaz = s => Wskazanie.Pole(s.gra.zakladkaKsiegi),
                        gotowe = (s, _) => !s.gra.panelDolnySchowany,
                    },
                },
                koniec = T("Gdy na coś cię nie stać, możliwość w oknie postaci przygasa i mówi, czego brakuje."),
            },

            // 15 ---------------------------------------------------------------------------------------- jedzenie na drogę
            new Lekcja
            {
                tytul = "Jedzenie na drogę",
                slowo = "Kto pracuje daleko od obozu, nie wraca co chwilę do worków. Daj mu jedzenie na drogę.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.pokazObozu(14); },
                kroki = new List<Krok>
                {
                    zaznaczRole("robotnik", "Zaznacz grabarzy (A)."),
                    new Krok
                    {
                        tekst = T("W ich oknie wybierz „Zrób mały zapas”."),
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("tobolek")),
                        gotowe = (s, _) => s.gra.otwarteOknoZapasu,
                    },
                    new Krok
                    {
                        tekst = T("Wybierz, jaką część jedzenia mają zabrać."),
                        wskaz = s => Wskazanie.Pole(s.gra.obszarWyborow("zapas")),
                        gotowe = (_, z) => z?.typ == "polecenie" && z.rodzaj == "tobolek" && z.przyjeli > 0,
                    },
                    new Krok
                    {
                        tekst = T("Kto niesie wór, je z niego. „Upuść wór” kładzie go na ziemi jako mały zapas dla wszystkich, a „Weź wór” znów go podnosi."),
                        rozumiem = true,
                    },
                },
                koniec = T("Jabłek w workach ubywa. Na łące jest jednak stado — o mięsie za chwilę."),
            },

            // 16 ------------------------------------------------------------------------------------------ siła i dźwignia
            new Lekcja
            {
                tytul = "Siła i brama",
                slowo = "Owce stoją w zagrodzie za ciężką bramą. Podnosi ją dźwignia — ale ruszy ją tylko ktoś silny.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.silaRycerza(); s.pokazMiejsce(s.sim.world.kociol.x + 3, s.nadTrawa, 13); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = _ => $"Siła rośnie od chodzenia, kucia i walki — widać ją w oknie postaci. Dźwignię pociągnie tylko ktoś z siłą {S(Dzwignia.POTRZEBA)}. Na czas nauki rycerz ma ją od razu.",
                        rozumiem = true,
                    },
                    zaznaczRole("rycerz", "Zaznacz rycerza (D)."),
                    new Krok
                    {
                        tekst = T("W jego oknie wybierz „Do dźwigni — podnieś bramę”."),
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("dzwignia")),
                        gotowe = (s, _) => s.sim.creatures.Any(c => !c.dead && c.polecenie?.dzwignia == true) || Brama.bramaOtwarta(s.sim),
                    },
                    new Krok
                    {
                        tekst = T("Rycerz ciągnie dźwignię, a brama zagrody idzie w górę."), czekaj = true,
                        wskaz = s => Wskazanie.Swiat(s.sim.world.brama.x0 + 0.5, s.nadTrawa - 0.5, 2.2, "brama"),
                        gotowe = (s, _) => Brama.bramaOtwarta(s.sim),
                    },
                },
                koniec = T("Puszczona brama powoli opada. Póki jest podniesiona, owce wychodzą paść się na łąkę, a najedzone same wracają do zagrody."),
            },

            // 17 --------------------------------------------------------------------------------------------- owce i mięso
            new Lekcja
            {
                tytul = "Owce i mięso",
                slowo = "Owce dają mięso, sytniejsze od jabłek. Grabarz złapie jedną, zarżnie ją i zaniesie do rzeźni.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.zapamietajMieso(); s.pokazMiejsce(s.sim.world.zagroda.x0 - 4, s.nadTrawa, 12); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Dotknij kółka z mięsem obok księgi — zlecisz grabarzom owcę."),
                        wskaz = s => Wskazanie.Pole(s.gra.poleBudowy("mieso")),
                        gotowe = (s, z) => (z?.typ == "polecenie" && z.rodzaj == "mieso" && z.przyjeli > 0) || s.owcaZlecona(),
                    },
                    new Krok
                    {
                        tekst = T("Grabarz idzie do stada, łapie owcę i ją zarzyna."), czekaj = true,
                        wskaz = s => s.wskazRzeznika(),
                        gotowe = (s, _) => s.owcaZarznieta(),
                    },
                    new Krok
                    {
                        tekst = T("Niesie ją do rzeźni, ćwiartuje i chowa mięso do worka."), czekaj = true,
                        wskaz = s => s.wskazRzeznika() ?? Wskazanie.Swiat(s.cx + 11, s.nadTrawa, 2.4, "rzeźnia"),
                        gotowe = (s, _) => s.miesaPrzybylo(),
                    },
                },
                koniec = T("Prawy klik w kółko odwołuje zlecenia. Owiec przybywa same: jagnięta rodzą się, póki w stadzie są co najmniej dwie dorosłe. Nie wybij całego stada."),
            },

            // 18 ------------------------------------------------------------------------------------------------ kapliczka
            new Lekcja
            {
                tytul = "Kapliczka",
                slowo = "Kapliczka w obozie to twój ołtarz. Mnich odprawia przy niej rytuały — płacisz za nie krwią.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.zapewnijKrew(OLTARZ.rytualy.modlitwa.krew + 10); s.pokazMiejsce(s.sim.world.oltarz.x, s.nadTrawa, 15); },
                kroki = new List<Krok>
                {
                    zaznaczRole("pobozny", "Zaznacz mnichów (S)."),
                    new Krok
                    {
                        tekst = T("Dotknij kapliczki — mnich pójdzie do niej, a otworzy się okno rytuałów."),
                        // skrzynka z figurką, ponad głowami: przy słupie stoją pielgrzymi, a dotknięta postać bierze palec przed kapliczką
                        wskaz = s => Wskazanie.Swiat(s.sim.world.oltarz.x + 0.5, s.nadTrawa - 1.75, 1.8, "kapliczka"),
                        gotowe = (s, z) => s.gra.otwarteOknoOltarza || (z?.typ == "oltarz" && z.rodzaj == "okno"),
                    },
                    new Krok
                    {
                        tekst = _ => $"Gdy mnich stanie przy kapliczce, wybierz „Modlitwę” ({S(OLTARZ.rytualy.modlitwa.krew)} krwi) — od krzyża pójdą promienie, a wiara urośnie.",
                        wskaz = s => Wskazanie.Pole(s.polePoleOltarza("modlitwa")),
                        gotowe = (_, z) => z?.typ == "oltarz" && z.rodzaj == "modlitwa",
                        // mnisi idą już do kapliczki — ich okno nie jest potrzebne, a zasłaniałoby tabliczkę
                        wejdz = s => s.gra.odznaczWszystkich(),
                    },
                    new Krok
                    {
                        tekst = T("Szał krwi rozpala rycerza na minutę. Wskrzeszenie przywraca poległego, póki leży jego ciało. Ofiary krwi i życia dają krew — za cenę, którą widać na przycisku."),
                        rozumiem = true,
                    },
                },
                koniec = T("Rytuał przepada, gdy mnich odejdzie od kapliczki — krew wtedy wraca."),
            },

            // 19 ------------------------------------------------------------------------------------------------------ cud
            new Lekcja
            {
                tytul = "Cud",
                slowo = "Mnich potrafi sprowadzić cud: światło z nieba, które widzą wszyscy dookoła.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.zapewnijWiare(Moce.cost("znak", "objawienie").wiara + 5); s.pokazObozu(14); },
                kroki = new List<Krok>
                {
                    zaznaczRole("pobozny", "Zaznacz mnichów (S)."),
                    new Krok
                    {
                        tekst = _ => $"W oknie wybierz „Cud” ({S(Moce.cost("znak", "objawienie").wiara)} wiary) — albo naciśnij 3.", klawisze = new[] { Akcja.znak },
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("cud")),
                        gotowe = (_, z) => (z?.typ == "moc" || z?.typ == "rozkaz") && z.czasownik == "znak",
                    },
                },
                koniec = T("Cud podnosi oddanie każdego, kto go zobaczył — złożone dłonie w księdze napełniają się złotem."),
            },

            // 20 ------------------------------------------------------------------------------------------- droga wiernych
            new Lekcja
            {
                tytul = "Droga wiernych",
                slowo = "Pod obozem, w starej grocie, stoi kamień. Kiedy mnisi się przy nim pomodlą, kamień pęknie. Najpierw trzeba do niego dojść.",
                przygotuj = s => { s.gra.odznaczWszystkich(); s.zapewnijWiare(Moce.cost("szept", "modl").wiara * 2 + 5); s.pokazMiejsce(s.sim.world.kamien.x, s.sim.world.kamien.y - 6, 11); },
                kroki = new List<Krok>
                {
                    zaznaczRole("robotnik", "Zaznacz grabarzy (A)."),
                    new Krok
                    {
                        tekst = T("Naciśnij G — albo wybierz w ich oknie „Kop drogę wiernych”."), klawisze = new[] { Akcja.kopDroge },
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("droga")),
                        gotowe = (s, z) => (z?.typ == "polecenie" && z.rodzaj == "droga" && z.przyjeli > 0) || s.drogaWykopana(),
                    },
                    new Krok
                    {
                        tekst = T("Kopią schodami w dół, aż do groty. Póki czekasz, czas płynie szybciej."), czekaj = true,
                        wskaz = s => s.wskazCzolaDrogi(),
                        gotowe = (s, _) => s.drogaWykopana(),
                    },
                    zaznaczRole("pobozny", "Zaznacz mnichów (S)."),
                    new Krok
                    {
                        tekst = _ => $"W oknie wybierz „Módl się” ({S(Moce.cost("szept", "modl").wiara)} wiary) — albo naciśnij 2.", klawisze = new[] { Akcja.szept },
                        wskaz = s => Wskazanie.Pole(s.gra.poleOkna("modl")),
                        gotowe = (s, z) => (z?.typ == "szept" && z.narzedzie == "modl") || s.mnichPrzyKamieniu(),
                    },
                    new Krok
                    {
                        tekst = T("Mnich schodzi drogą wiernych do groty i klęka przy kamieniu."), czekaj = true,
                        wskaz = s => Wskazanie.Swiat(s.sim.world.kamien.x + 0.5, s.sim.world.kamien.y, 2, "kamień"),
                        gotowe = (s, _) => s.mnichPrzyKamieniu(),
                    },
                },
                koniec = T("Kamień kruszy się od modlitwy — powoli, a im więcej mnichów klęczy, tym szybciej. Zaznaczonego mnicha odwołasz „Przerwij modlitwę”."),
            },

            // 21 ----------------------------------------------------------------------------------------------------- lina
            new Lekcja
            {
                tytul = "Lina",
                slowo = "Schody drogi wiernych podcięły darń przy wejściu — osypała się i została jama. Od obozu zejdziesz do niej łatwo, ale z łąki za schodami nikt już nie wróci: ściana jamy jest za wysoka.",
                linaWejscia = true,
                przygotuj = s => { s.gra.odznaczWszystkich(); s.zapewnijKrew(10); if (s.propozycjaLiny() is { } p) s.pokazMiejsce(p.x, p.y + 1, 15); },
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Lud wchodzi w górę najwyżej o jeden stopień. Na wyższym uskoku potrzebna jest lina: wisi z haka wbitego w krawędź, a wspina się po niej w obie strony."),
                        wskaz = s => s.propozycjaLiny() is { } p ? Wskazanie.Swiat(p.x + 0.5, p.y + 2, 2.2, "jama") : null,
                        rozumiem = true,
                    },
                    wybierzSzablon("lina", "Otwórz menu budowy i wybierz „linę”."),
                    new Krok
                    {
                        tekst = T("Dotknij jamy tuż przy jej krawędzi od strony obozu, tam gdzie świeci znak. Hak wbije się w krawędź, a lina spadnie na dno."),
                        wskaz = s => s.propozycjaLiny() is { } p ? Wskazanie.Swiat(p.x + 0.5, p.y + 0.5, 1.4, "hak") : null,
                        gotowe = (s, z) => (z?.typ == "plan" && z.rodzaj == "lina") || s.linaWJamie(),
                    },
                },
                koniec = s => $"Lina wisi od razu — nikt jej nie buduje. Powiesisz ją wszędzie, gdzie jest uskok i skała na hak: w jamie, w szybie, w grocie (w dołach na urobek grabarze wieszają je sami). Kilka pierwszych jest za darmo, każda następna kosztuje krew (teraz: {(Pomieszczenia.cenaLiny(s.sim) is var c && c > 0 ? $"{S(c)} krwi" : "jeszcze za darmo")}).",
            },

            // 22 ----------------------------------------------------------------------------------------------- karta losu
            new Lekcja
            {
                tytul = "Karta losu",
                slowo = "Czasem lud sam czegoś od ciebie chce albo coś się wydarza. Wtedy pokazuje się karta, a czas staje.",
                przygotuj = s => s.gra.odznaczWszystkich(),
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Przeczytaj kartę i wybierz jedną z odpowiedzi."),
                        wejdz = s => s.pokazKarte(),
                        gotowe = (_, z) => z?.typ == "wydarzenie",
                    },
                },
                koniec = T("Każdy wybór ma cenę i skutek, napisane wprost. W prawdziwej grze karty przychodzą same."),
            },

            // 23 ------------------------------------------------------------------------------------------- czas i kronika
            new Lekcja
            {
                tytul = "Czas i kronika",
                slowo = "Na koniec dwie rzeczy, które przydadzą się w każdej chwili.",
                przygotuj = s => s.gra.odznaczWszystkich(),
                kroki = new List<Krok>
                {
                    new Krok
                    {
                        tekst = T("Naciśnij spację — czas stanie, a rama płyty zapłonie złotem."), klawisze = new[] { Akcja.pauza },
                        wskaz = s => s.przyciskPauzy(),
                        gotowe = (_, z) => z?.typ == "pauza" && z.stoi,
                    },
                    new Krok
                    {
                        tekst = T("W pauzie rozkazy, cud i szepty czekają jako szkice i dzieją się po puszczeniu czasu. Puść czas — znów spacja."), klawisze = new[] { Akcja.pauza },
                        wskaz = s => s.przyciskPauzy(),
                        gotowe = (s, z) => (z?.typ == "pauza" && !z.stoi) || (z == null && !s.gra.pauza && s.bylaPauza),
                    },
                    new Krok
                    {
                        tekst = T("Naciśnij K — otworzysz zapiski: kronikę wszystkiego, co się wydarzyło."), klawisze = new[] { Akcja.zapiski },
                        gotowe = (s, _) => s.gra.zapiski,
                    },
                    new Krok
                    {
                        tekst = T("Zamknij zapiski — K albo Esc."), klawisze = new[] { Akcja.zapiski },
                        gotowe = (s, _) => !s.gra.zapiski,
                    },
                },
                koniec = T("Nad płytą zawsze stoi jedno zdanie: co teraz najpilniejsze. Dotknij go, a kamera pojedzie na miejsce."),
            },
        };
    }
}
