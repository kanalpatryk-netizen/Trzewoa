// Tablice atlasu: rycina, nazwa, łaciński podpis, kilka zdań o tym, czym to jest, i jedno — kiedy z tego korzystać.
// Teksty biorą liczby z nastaw, żeby nie kłamały po strojeniu.
//
// (11.12) Prośba użytkownika: „usuń każdą pozostałość i relikwie po pierwszych wersjach gry”. Atlas opisuje tylko obecną
// grę — trzeci krąg, grabarzy, mnichów, rycerza i Cerbera: bez rytu „Nakarm”, wiadra z góry, konwoju, przeciętej liny,
// szeptów, kapliczek, rdzenia, fal Strażników, pamięci góry i pisma w skale. Działy: lud, ołtarz, zasoby, krąg i droga
// w dół (kolejność — NastawyWygladAtlas.ATLAS.grupy). Identyfikatory tablic zostały — po nich atlas pamięta odkrycia.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyGora;
using static Trzewia.Nastawy.NastawyRytual;
using static Trzewia.Nastawy.NastawyMoce;
using static Trzewia.Nastawy.NastawyWydarzenia;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyDlon;
using static Trzewia.Nastawy.NastawyAniol;
using static Trzewia.Nastawy.NastawyPomieszczenia;
using static Trzewia.Nastawy.NastawyKruszce;
using static Trzewia.Nastawy.NastawyPolecenia;
using static Trzewia.Nastawy.NastawyOltarz;
using static Trzewia.Nastawy.NastawyZabytki;
using static Trzewia.Nastawy.NastawyZbroja;
using static Trzewia.Nastawy.NastawyPomnik;
using static Trzewia.Nastawy.NastawyWalka;
using static Trzewia.Nastawy.NastawyLoch;
using static Trzewia.Atlas.RycinyAtlasu;
using Trzewia.Nastawy;

namespace Trzewia.Atlas
{
    /// <summary>
    /// Tablica z atlasu: rycina, nazwa, łaciński podpis, kilka zdań o tym, czym to jest, i jedno — kiedy z tego korzystać.
    /// grupa: 'lud' | 'oltarz' | 'zasoby' | 'krag' | 'droga'.
    /// </summary>
    public sealed class Tablica
    {
        public string id = "", grupa = "", nazwa = "", lacina = "", opis = "", kiedy = "";
        /// <summary>Koszt w słowach (Cud, „Módl się”).</summary>
        public string? koszt;
        public Action<PlotnoRyciny> rycina = null!;
    }

    public static class Tablice
    {
        public static readonly Dictionary<string, string> NAZWY_GRUP = new Dictionary<string, string>
        {
            ["lud"] = "Twoi potępieni", ["oltarz"] = "Ołtarz i cuda", ["zasoby"] = "Czym płacisz i czym żyją",
            ["krag"] = "Trzeci krąg", ["droga"] = "Droga w dół",
        };

        static string S(double v) => Js.Js.S(v);
        /// <summary>Pole opcjonalne nastaw.</summary>
        static string S(double? v) => v is { } x ? Js.Js.S(x) : "—";

        static double R(double v) => Math.Floor(v + 0.5);
        /// <summary>Próg w procentach — teksty tablic biorą liczby z nastaw.</summary>
        static string proc(double x) => $"{Js.Js.S(R(x * 100))}%";
        /// <summary>Liczba z przecinkiem dziesiętnym.</summary>
        static string ulamek(double x) => Js.Js.S(x).Replace(".", ",");

        static string kosztSlowami(string v, string narzedzie)
        {
            var c = Moce.cost(v, narzedzie);
            var cz = new List<string>();
            if (c.krew != 0) cz.Add($"{S(c.krew)} krwi");
            if (c.wiara != 0) cz.Add($"{S(c.wiara)} wiary");
            return cz.Count > 0 ? string.Join(", ", cz) : "nic";
        }

        static readonly string[] CZESCI_ZBROI = { "helm", "naramienniki", "napiersnik", "nakolanniki", "tarcza" };
        static readonly Dictionary<string, string> NAZWY_CZESCI = new Dictionary<string, string> { ["helm"] = "hełm", ["napiersnik"] = "napierśnik", ["naramienniki"] = "naramienniki", ["nakolanniki"] = "nakolanniki", ["tarcza"] = "tarcza" };
        static string wymagania(RuchRycerza d) =>
            string.Join(" + ", new[] { d.weteran == true ? "weteran" : "" }.Concat((d.zbroja ?? Array.Empty<string>()).Select(z => NAZWY_CZESCI.TryGetValue(z, out var n) ? n : z)).Where(x => x != ""));

        /// <summary>Opis tablicy „Walka rycerza” — wyliczany z ruchów.</summary>
        static string opisWalkiRycerza()
        {
            var ruchy = IdRuchuRycerza.Select(i => RUCHY_RYCERZA[i]).ToList();
            string grupa(Func<RuchRycerza, bool> f) => string.Join(", ", ruchy.Where(d => d.rodzaj == "atak" && f(d)).Select(d => d.nazwa.ToLowerInvariant()));
            var zbr = string.Join(", ", ruchy.Where(d => d.rodzaj == "atak" && d.zbroja != null && d.weteran != true).Select(d => $"{d.nazwa.ToLowerInvariant()} ({wymagania(d)})"));
            return $"Rycerz walczy ruchami — każdy to osobna, długa animacja z zamachem, uderzeniem i powrotem do gardy, a rana pada dokładnie wtedy, gdy spada ostrze. Zawsze: {grupa(d => d.weteran != true && d.zbroja == null)}. Tylko weteran: {grupa(d => d.weteran == true)}. Tylko w zbroi z kuźni: {zbr}. Broni się sam: z tarczą zasłania się blokiem (zostaje ułamek rany), weteran paruje ostrzem i od razu kontruje, w nakolannikach robi unik, w napierśniku przyjmuje cios na blachę i tnie. Mała rana tylko go wzdryga, duża przerywa atak, a najcięższe ciosy Cerbera zwalają go z nóg — wstaje, podpierając się mieczem. Iskry, odpryski i odrzut są tym większe, im mocniejszy cios.";
        }

        /// <summary>Opis tablicy „Walka Cerbera” — wyliczany z ruchów Cerbera.</summary>
        static string opisWalkiDemona()
        {
            string z(string r) => string.Join(", ", IdRuchuBossa.Select(i => RUCHY_BOSSA[i]).Where(d => d.rodzaj == r)
                .Select(d => d.nazwa.ToLowerInvariant() + (d.zycieDo is { } zd && zd != 0 ? $" (gdy życia mniej niż {S(R(zd * 100))}%)" : "")));
            return $"Cerber walczy dziewiętnastoma ruchami, każdy z długim zamachem — widać, co nadchodzi. W zwarciu: {z("atak")}. Na obszar: {z("obszar")}. Z dystansu: {z("dystans")}. Do tego {z("zdolnosc")}. Gdy rycerz bierze zamach, czasem zasłania się łapą (zostaje połowa rany — fintę przepuszcza); po ciężkim ciosie się chwieje i nie bije, a przy połowie i ćwierci życia pada na przednie łapy, a potem ryczy. Ciosy z góry, podcięcie i szarża mogą powalić rycerza, przygniecenie trzyma go pod łapą.";
        }

        public static Tablica? tablica(string id) => TABLICE.FirstOrDefault(t => t.id == id);

        static Tablica[]? tablice;
        /// <summary>Wszystkie tablice, w kolejności działów i spisu.</summary>
        public static Tablica[] TABLICE => (tablice ??= zbuduj());

        static Tablica[] zbuduj() => new Tablica[]
        {
            // ---------------------------------------------------------------- lud
            new Tablica
            {
                id = "rasa-0", grupa = "lud", nazwa = "Twoi potępieni", lacina = "Damnati tui",
                opis = $"Twój lud to stała drużyna: {S(LUD.start.robotnik)} grabarzy, {S(LUD.start.pobozny)} mnichów i {S(LUD.start.rycerz)} rycerz. Nikt się w niej nie rodzi i nikt sam nie dochodzi — każda śmierć to strata na całą partię. Poległych przywraca tylko wskrzeszenie przy ołtarzu, a nowe ręce daje czasem dłoń anielska.",
                kiedy = "Pilnuj, żeby zawsze był ktoś, kto się modli — bez mnichów pieczęć zejścia nie pęknie, a gdy zginie ostatni, partia przepada.",
                rycina = postac(Race.GOBLIN, "modli"),
            },
            new Tablica
            {
                id = "role", grupa = "lud", nazwa = "Role ludu", lacina = "Officia",
                opis = $"Mnisi modlą się — przy ołtarzu, za innych i w krypcie nad pieczęcią zejścia, którą kruszy tylko ich modlitwa. Grabarze kopią tylko na twój rozkaz, a poza tym znoszą jedzenie z zapasów tym, którzy stoją na warcie, i chodzą na taras po trupy. Rycerz jest jeden, ale ma miecz i {S(LUD.role.rycerz.hp)} razy więcej życia; poza wartą pilnuje swoich, a na końcu walczy z Cerberem. Zaczyna w samej kolczudze — resztę zbroi wykuwa mu kuźnia. Gdy rycerza zabraknie, grabarze zakładają hełmy i walczą zamiast niego.",
                kiedy = "W oknie postaci widać jej zamiar i ile jeszcze go trzyma, a pod spodem — co możesz jej kazać.",
                rycina = postac(Race.GOBLIN, "kopie", 1, "robotnik"),
            },
            new Tablica
            {
                id = "rozkazy", grupa = "lud", nazwa = "Drużyna i rozkazy", lacina = "Imperium",
                opis = "Na karcie „Twoi potępieni” stoją trzy ramki ról z liczbą żywych: klik zaznacza całą rolę, drugi wiezie do niej kamerę. Postać zaznaczasz kliknięciem (z Shiftem dokładasz) albo ramką przeciągniętą myszą — pusta ramka przy zaznaczonych grabarzach oznacza skałę do wykucia. Widok przesuwasz prawym albo środkowym przyciskiem. Klik mapy przy zaznaczonych to „idź tam”: trzymają posterunek — mnich się modli, rycerz pilnuje — aż rozkaz odwołasz. Mnich i rycerz idą tylko tam, dokąd prowadzi droga (inaczej mówią w dymku, dlaczego nie); grabarz przekopuje się sam, a wskazana skała to „kop tam” (ruda — „kop żyłę”). Plan pomieszczenia grabarze kują; w warsztacie i kuźni pracują, w sypialni śpią.",
                kiedy = "Klawisze: A — grabarze, S — mnisi, D — rycerz, Q — okno postaci, G — kop drogę wiernych, V — odwołaj rozkaz, B — budowa; Esc albo prawy przycisk — odznacz. Bez rozkazu grabarze nie kopią.",
                rycina = postac(Race.GOBLIN, "idzie", 1, "rycerz"),
            },
            new Tablica
            {
                id = "sila", grupa = "lud", nazwa = "Siła", lacina = "Vis corporis",
                opis = $"Każdy z twoich ma poziom siły. Na start rycerz ma {S(Sila.NaStart("rycerz"))}, grabarz {S(Sila.NaStart("robotnik"))}, a mnich {S(Sila.NaStart("pobozny"))}. Siła rośnie od pracy: od chodzenia (po posadzce i po schodach), od kopania (każdy wykuty kafel) i od walki (każdy zadany cios). Każdy następny poziom wymaga więcej pracy niż poprzedni. Poziom i to, ile brakuje do następnego, widać w oknie postaci obok nazwy roli, a kto nabierze siły, woła o tym głośno. Dźwignię w starej komnacie ciągnie tylko ten, kto ma siłę co najmniej {S(Dzwignia.POTRZEBA)}. Każdy poziom ponad ten, z którym ktoś zaczynał, to +{S(R(Sila.ZA_POZIOM * 100))}% szybkości kopania i mocy ciosu.",
                kiedy = $"Grabarze kopią najwięcej, więc najszybciej nabierają siły — po kilku minutach kopania mają {S(Dzwignia.POTRZEBA)} i mogą ciągnąć dźwignię. Rycerz zaczyna z {S(Sila.NaStart("rycerz"))} i rośnie głównie w walce. Mnisi chodzą mało, więc zostają słabi.",
                rycina = postac(Race.GOBLIN, "kopie", 1, "robotnik"),
            },
            new Tablica
            {
                id = "weterani", grupa = "lud", nazwa = "Weterani i aureole", lacina = "Veterani",
                opis = $"Kto przeżyje w ludzie {S(R(LUD.weteranPo / 7200))} minuty, staje się weteranem: póki najedzony, a lud wierny, ma +{S(R((LUD.weteranPremia - 1) * 100))}% siły, szybkości, kopania i modlitwy. Jasna aureola znaczy wzmocnienie (weteran, hełm, błogosławieństwo), czerwona — osłabienie (okaleczony, zatruty).",
                kiedy = "Okno postaci mówi, jaki to stan i kiedy minie. Weterana warto karmić — głodny traci premię.",
                rycina = postac(Race.GOBLIN, "modli"),
            },
            new Tablica
            {
                id = "obled", grupa = "lud", nazwa = "Obłęd", lacina = "Insania",
                opis = $"Trzewia ranią też duszę. Obłęd rośnie powoli z każdą minutą pod ziemią, mocniej z każdą zjedzoną porcją trupa (najmocniej, gdy ktoś gryzie go na surowo) i wtedy, gdy Cerber połknie kogoś z ludu — krzyk słyszą wszyscy. Najpierw przychodzi niepokój: mamrocze i trochę wolniej pracuje. Obłąkany pracuje dużo wolniej i co chwilę ma napad — staje, krzyczy, nie słucha rozkazów. W pełnym obłędzie napady są częste, a w napadzie rani się, czasem śmiertelnie. Obłędu nie da się uleczyć.",
                kiedy = "Stan umysłów ludu widać na drugiej stronie księgi. Mięso z trupów ratuje przed głodem, ale płaci się za nie rozumem — a małe racje gryzą umysł jeszcze mocniej.",
                rycina = obledRycina,
            },
            new Tablica
            {
                id = "zbroja", grupa = "lud", nazwa = "Zbroja rycerza", lacina = "Armatura militis",
                opis = $"Rycerz zaczyna w kolczudze, z mieczem i w płaszczu — bez hełmu, z odsłoniętą twarzą. Resztę wykuwa kuźnia, a każda część, którą nosi, coś mu daje: {string.Join(", ", CZESCI_ZBROI.Select(id => $"{CZESC[id].nazwa} — {CZESC[id].skutek}"))}. Gdy na wieszaku coś czeka, nie ma rozkazu ani walki, a rycerz jest syty, sam idzie do kuźni: staje pod wieszakiem, zdejmuje część, przykłada ją na miejsce i dopina — część błyska, a nad nim widać, co mu dała. Potem wraca na wartę. Każda część zajmuje mu {ulamek(ZBROJA.zakladanieTikow / 120)} sekundy.",
                kiedy = "Nie chcesz czekać? Zaznacz rycerza i wskaż kuźnię — pójdzie od razu (gdy nic nie wisi, odmówi). Co nosi, widać w oknie postaci, a miecz i zbroję (kolczugę, przeszywanicę, brygantynę, płytę) zmienisz w oknie ekwipunku: kwadracik ze skrzynią albo I.",
                rycina = zbrojaRycina,
            },
            new Tablica
            {
                id = "walkaRycerza", grupa = "lud", nazwa = "Walka rycerza", lacina = "Ars pugnandi",
                opis = opisWalkiRycerza(),
                kiedy = $"Weteranem zostaje po {S(R(LUD.weteranPo / 7200))} minutach w ludzie — póki syty, a lud wierny. Kuj mu zbroję: każda część odblokowuje nowe ruchy.",
                rycina = walkaRycerzaRycina,
            },
            new Tablica
            {
                id = "helmy", grupa = "lud", nazwa = "Hełmy grabarzy", lacina = "Fossores armati",
                opis = $"Gdy zginie rycerz, grabarze zakładają żelazne hełmy i biorą kilofy do walki: mają {S(R((LUD.helm.hp - 1) * 100))}% więcej życia i biją jak rycerz — trzymają wartę i walczą z Cerberem. Gdy rycerz wróci do ludu (wskrzeszony przy ołtarzu), hełmy zdejmują.",
                kiedy = "To ostatnia obrona, nie zastępstwo — grabarz w hełmie walczy zamiast kopać i nosić jedzenie.",
                rycina = postac(Race.GOBLIN, "walczy", 1, "robotnik", true),
            },
            new Tablica
            {
                id = "trupy", grupa = "lud", nazwa = "Polegli", lacina = "Corpora",
                opis = $"Kto z ludu umrze, nie znika: jego ciało leży tam, gdzie padł, i póki leży, da się go wskrzesić przy ołtarzu. Nie zostaje nic po porwanych przez dłoń z otchłani i po połkniętych przez Cerbera. Gdy ciał jest więcej niż {S(LUD.trupyMax)}, najstarsze rozsypują się w kości.",
                kiedy = "Ciała mówią, gdzie lud ginie — tam poślij rycerza albo nie posyłaj nikogo.",
                rycina = postac(Race.GOBLIN, "spi"),
            },

            // ---------------------------------------------------------------- ołtarz i cuda
            new Tablica
            {
                id = "oltarz", grupa = "oltarz", nazwa = "Ołtarz", lacina = "Altare",
                opis = "Kamienny ołtarz z krzyżem stoi od początku na środku sali, w promieniu światła, który pada z rozety katedry na powierzchni przez szyb nad ołtarzem. Podłoga sali jest z kamienia — nikt go nie podkopie ani nie przetnie drogi do niego, a w sali nic się nie zawali. Kliknij ołtarz: otworzy się okno z rytuałami i ich ceną we krwi. Rytuał odprawia mnich, który stoi przy ołtarzu — zaznacz go i kliknij ołtarz albo w oknie „przywołaj mnicha”. Klęczy, aż skończy; gdy odejdzie albo zginie, rytuał przepada, a krew wraca.",
                kiedy = "Krew to paliwo rytuałów — zbieraj ją z bitew i ofiar, a wydawaj na modlitwę, szał rycerza i wskrzeszanie poległych.",
                rycina = oltarzRycina,
            },
            new Tablica
            {
                id = "rytual-modlitwa", grupa = "oltarz", nazwa = "Modlitwa przy ołtarzu", lacina = "Oratio ad altare",
                opis = $"Mnich klęczy przy ołtarzu, od krzyża biją promienie, a złote iskry płyną od niego do krzyża. Przez {S(R(OLTARZ.rytualy.modlitwa.tikow / 120))} sekund wiara rośnie — razem o {S(OLTARZ.rytualy.modlitwa.wiara)}.",
                kiedy = $"Gdy masz krew, a brak ci wiary na Cud. Kosztuje {S(OLTARZ.rytualy.modlitwa.krew)} krwi.",
                rycina = rytualRycina("modlitwa", "modli"),
            },
            new Tablica
            {
                id = "rytual-szal", grupa = "oltarz", nazwa = "Szał krwi", lacina = "Furor sanguinis",
                opis = $"Mnich unosi księgę, krew spływa po krzyżu do misy, a wokół ołtarza zapala się krąg czerwonych znaków. Na koniec czerwona smuga leci do rycerza: przez {S(R(OLTARZ.rytualy.szal.trwa / 7200))} minutę żarzy się czerwoną aurą i bije {ulamek(OLTARZ.rytualy.szal.sila)} raza mocniej. Gdy rycerza brak, szał rozpala grabarza w hełmie.",
                kiedy = $"Przed walką z Cerberem — odpraw go, gdy pieczęć pęka po raz ostatni. Kosztuje {S(OLTARZ.rytualy.szal.krew)} krwi.",
                rycina = rytualRycina("szal", "czyta"),
            },
            new Tablica
            {
                id = "rytual-wskrzeszenie", grupa = "oltarz", nazwa = "Wskrzeszenie", lacina = "Resurrectio",
                opis = $"W oknie ołtarza wybierasz, kogo przywrócić — z poległych, których ciała jeszcze leżą. Ciało blednie i rozsypuje się w jasne iskry, które płyną do ołtarza; nad mensą unosi się ta sama postać, z szarej coraz barwniejsza, i po {S(R(OLTARZ.rytualy.wskrzeszenie.tikow / 120))} sekundach staje obok ołtarza — z tą samą rolą i twarzą, zdrowa. Porwanych przez dłoń z otchłani i połkniętych przez Cerbera wskrzesić się nie da: nie zostaje po nich ciało.",
                kiedy = $"Jedyny sposób, żeby drużyna znów była cała. Kosztuje {S(OLTARZ.rytualy.wskrzeszenie.krew)} krwi.",
                rycina = wskrzeszenieRycina,
            },
            new Tablica
            {
                id = "rytual-ofiara-krwi", grupa = "oltarz", nazwa = "Ofiara krwi", lacina = "Sacrificium sanguinis",
                opis = $"Mnich przy ołtarzu upuszcza krwi: krople spadają do misy, misa się napełnia, a kropla leci do księgi — +{S(LUD.okaleczenieKrew)} krwi. Potem jest okaleczony (−{S(R((1 - LUD.okaleczenie) * 100))}% życia, siły i szybkości), póki nie prześpi {S(R(POMIESZCZENIA.sypialnia.snuTikow / 7200))} minuty w sypialni. Okaleczony drugi raz krwi nie odda.",
                kiedy = "Gdy brak krwi na rytuał, a mnich może potem odpocząć.",
                rycina = rytualRycina("ofiaraKrwi", "modli"),
            },
            new Tablica
            {
                id = "rytual-ofiara-zycia", grupa = "oltarz", nazwa = "Ofiara życia", lacina = "Sacrificium vitae",
                opis = $"Mnich oddaje życie na ołtarzu: krąg ciemnoczerwonych znaków, słup czerwonego światła — i +{S(LUD.ofiaraKrew)} krwi. Ostatniego mnicha ołtarz nie przyjmie: bez niego nikt nie odprawi rytuału ani nie pomodli się nad pieczęcią. Jego ciało zostaje przy ołtarzu — można go potem wskrzesić.",
                kiedy = "Ostateczność. Drużyna jest stała, a wskrzeszenie kosztuje więcej krwi, niż daje ofiara.",
                rycina = ofiaraZyciaRycina,
            },
            new Tablica
            {
                id = "ryt-znak", grupa = "oltarz", nazwa = "Cud", lacina = "Signum manifestum",
                opis = $"W oknie mnicha: światło z góry wokół niego — jawny cud widziany w promieniu {S(MOCE.znakZasieg)} kafli. Każdy, kto go widzi, wierzy mocniej (+{proc(MOCE.objawienieOddanie)}) i mniej się boi, a oddanie ludu rośnie o {proc(MOCE.objawienieNacja)}. Światło Cudu odpycha dłoń z otchłani (do {S(DLON.cudPromien)} kafli).",
                kiedy = "Gdy lud wierzy za słabo, żeby sam posłał wartę do krypty — i zawsze tam, gdzie spod ziemi bije czerwona łuna.",
                koszt = kosztSlowami("znak", "objawienie"),
                rycina = cudRycina,
            },
            new Tablica
            {
                id = "ryt-szept", grupa = "oltarz", nazwa = "„Módl się”", lacina = "Ora",
                opis = "W oknie mnicha: „Módl się” posyła go od razu do krypty, nad pieczęć zejścia, bez względu na to, jak mocno wierzy lud; idzie tylko wtedy, gdy prowadzi tam droga. „Przerwij modlitwę” zawraca go do swoich — przez minutę sam nie pójdzie się modlić.",
                kiedy = "Gdy droga wiernych jest gotowa, poślij obu mnichów — pieczęć pęka szybciej, gdy modlą się razem. Zabierz im jedzenie z głowy: wartę karmią grabarze.",
                koszt = kosztSlowami("szept", "modl"),
                rycina = modlSieRycina,
            },
            new Tablica
            {
                id = "modlitwaZaInnych", grupa = "oltarz", nazwa = "Modlitwa za innych", lacina = "Oratio pro aliis",
                opis = $"Mnich, który się modli — na rozkaz „Módl się za innych”, przy ołtarzu albo w krypcie — błogosławi swoich w promieniu {S(BLOGOSLAWIENSTWO.promien)} kafli: rany się goją ({ulamek(BLOGOSLAWIENSTWO.leczenie)} życia na sekundę), a każdy dostaje dar swojej roli na {S(R(BLOGOSLAWIENSTWO.trwa / 120))} s po wyjściu z kręgu — rycerz bije mocniej i szybciej chodzi, grabarz szybciej kopie, mnich mocniej się modli, a każdy wolniej głodnieje. Siebie nie błogosławi. Ciągnący dźwignię się nie modlą.",
                kiedy = "Postaw modlącego się za innych za rycerzem w walce albo przy kopaczach drogi.",
                rycina = modlitwaZaInnychRycina,
            },
            new Tablica
            {
                id = "oddanie", grupa = "oltarz", nazwa = "Oddanie i modlitwa", lacina = "Devotio",
                opis = $"Oddanie to to, jak mocno lud w ciebie wierzy — od 0 do 100%; widać je w księdze, w złożonych dłoniach, które napełniają się złotem, i w oknie postaci. Kto wierzy, ten się modli: przy ołtarzu i w krypcie nad pieczęcią zejścia. Każda modlitwa daje ci wiarę i trochę podnosi oddanie. Najszybciej podniesie je Cud. Przy {proc(PIELGRZYMKA.oddanieNacji)} lud sam wyśle wartę do krypty.",
                kiedy = "Najprościej: Cud przy mnichach, jedzenie dla warty — albo „Módl się” w oknie mnicha (i „poślij” na karcie wydarzenia).",
                rycina = oddanieRycina,
            },
            new Tablica
            {
                id = "dlon-anielska", grupa = "oltarz", nazwa = "Dłoń anielska", lacina = "Manus angelica",
                opis = $"Czasem — najwcześniej po {S(R(ANIOL.pierwszaPo / 7200))} minutach, najwyżej {S(ANIOL.maxNaPartie)} razy w partii — z góry, przez skałę, sączy się słup złotego światła i schodzi w nim jasna dłoń, palcami w dół. Daje dar, który sama wybiera, za darmo: {DAR.podkop.nazwa.ToLowerInvariant()} — {DAR.podkop.opis} (droga idzie schodami, więc nikt nie utknie w przepaści, a ruda trafia do księgi); {DAR.ludzie.nazwa.ToLowerInvariant()} — {DAR.ludzie.opis}, póki ludu jest mniej niż {S(ANIOL.dary.ludzie.maksLudu)}; {DAR.krew.nazwa.ToLowerInvariant()} — {DAR.krew.opis}. Potem wraca w światło.",
                kiedy = "Nie wywołasz jej — przychodzi sama. Dar ludzi to jedyna, poza wskrzeszeniem, droga do nowych rąk w drużynie.",
                rycina = dlonAnielska,
            },

            // ---------------------------------------------------------------- zasoby
            new Tablica
            {
                id = "krew", grupa = "zasoby", nazwa = "Krew", lacina = "Sanguis",
                opis = $"W księdze, na karcie „Zasoby”: kropla napełnia się tak wysoko, ile krwi masz, a pod nią cienki pasek z kreską — tyle trzeba na najtańszy rytuał. Zaczynasz z {S(Math.Max(0, LUD.krewStart - GORA.koszmarKrew))}, mieści się jej najwyżej {S(GORA.krewMax)} — nadmiar przepada. Płaci ci ją każda śmierć i ofiary przy ołtarzu: krwi mnicha (+{S(LUD.okaleczenieKrew)}) i jego życia (+{S(LUD.ofiaraKrew)}).",
                kiedy = "Wydajesz ją na rytuały przy ołtarzu, na liny i na wybory na kartach wydarzeń.",
                rycina = zasobRycina("krew", (150, 40, 26), "rgba(120,20,12,0.85)", 0.66),
            },
            new Tablica
            {
                id = "wiara", grupa = "zasoby", nazwa = "Wiara", lacina = "Fides",
                opis = $"W księdze, na karcie „Zasoby” — twój zapas, najwyżej {S(GORA.wiaraMax)}. Rośnie za każdym razem, gdy ktoś się do ciebie modli: przy ołtarzu, a najmocniej w krypcie nad pieczęcią zejścia; do tego każdy krzyż z warsztatu. Nie myl jej z oddaniem: wiara to twoja waluta, oddanie to to, jak mocno wierzy lud.",
                kiedy = "Płacisz nią za Cud, „Módl się” i wybory na kartach wydarzeń.",
                rycina = zasobRycina("wiara", (240, 194, 78), "rgba(150,110,30,0.85)"),
            },
            new Tablica
            {
                id = "wiadro", grupa = "zasoby", nazwa = "Zapasy w krypcie", lacina = "Penus cryptae",
                opis = $"Z góry nic nie zjeżdża. Na start w sali z ołtarzem stoi {S(Zapasy.NA_START.Length)} pojemników z jabłkami: drewniane wiadra po {S(Zapasy.PORCJI_WIADRA)} porcji i worki po {S(Zapasy.PORCJI_WORKA)}. Każdy może z nich jeść, do syta, a grabarze donoszą z nich jedzenie warcie. Nie odnawiają się — puste wiadro zostaje puste, worek opada i się marszczy. Liczba „jedzenie” w księdze to porcje w zapasach: jabłka, mięso w workach i trupy w rzeźni. Gdy na każdego z ludu zostaje mniej niż {S(Zapasy.PORCJI_NA_GLOWE)} porcje, grabarze sami idą po trupy (patrz „Trupy potępionych”).",
                kiedy = "Zapasy wystarczą na kilka minut. Nie trzymaj ludu daleko od sali — każda droga w głąb to dłuższa droga po jedzenie; gdy zapasy się kończą, pilnuj grabarzy na tarasie.",
                rycina = postac(Race.GOBLIN, "je"),
            },
            new Tablica
            {
                id = "racje", grupa = "zasoby", nazwa = "Racje", lacina = "Demensum",
                opis = $"W księdze, przy jedzeniu, ustawiasz rację: {string.Join(", ", Racje.POZIOMY.Select(ulamek))} porcji na kęs (1 — zwykła). Mniejszy kęs syci mniej, ale nie w tej samej mierze, więc przy małych racjach zapasy starczają na dłużej — za to głód wraca szybciej, lud częściej chodzi jeść, słabnie, wolniej się leczy i łatwiej traci rozum. Przy dużych racjach odwrotnie: jedzenie znika szybciej, a dobrze karmieni są silniejsi.",
                kiedy = "Tnij racje, gdy zapasy się kończą, a na taras po trupy jeszcze za wcześnie; zwiększ je przed walką z Cerberem.",
                rycina = postac(Race.GOBLIN, "je"),
            },
            new Tablica
            {
                id = "trupy-potepionych", grupa = "zasoby", nazwa = "Trupy potępionych", lacina = "Cadavera damnatorum",
                opis = $"Na tarasie kręgu Cerber obchodzi żarłoków leżących w błocie: idzie wolno od jednego do drugiego, staje i jednego zabija — zostaje trup (połkniętego nie ma co zbierać). Trup leży {S(R(Zapasy.TRUP_LEZY / 7200))} minuty, potem cień wstaje z błota. Gdy zapasów jest mniej niż {S(Zapasy.PORCJI_NA_GLOWE)} porcje na każdego z ludu — albo gdy klikniesz kółko „mięso” obok księgi — grabarz idzie po trupa: liną w szybie na taras, zarzuca go na plecy (z nim chodzi wolniej) i wraca do rzeźni w sali. Tam kładzie go na ziemi, ćwiartuje i nosi mięso do worków — z człowieka jest {S(Mieso.Z_CZLOWIEKA)} porcji, a porcja mięsa syci {ulamek(Mieso.SYCI)} raza bardziej niż jabłko. Gdy grabarzy nie ma, idzie rycerz, a gdy i jego — mnich.",
                kiedy = $"To ryzyko: kto stanie na tarasie bliżej Cerbera niż {S(Zapasy.WZROK)} kafli, tego Cerber goni — szybciej, niż idzie grabarz z trupem na plecach — i gdy dopadnie, połyka go w całości. Grabarze zawracają, gdy się zbliża, a goniony rzuca trupa i ucieka. A kto je mięso z trupów, ten powoli traci rozum (patrz „Obłęd”).",
                rycina = postac(Race.GOBLIN, "kopie", 1, "robotnik"),
            },
            new Tablica
            {
                id = "kruszce", grupa = "zasoby", nazwa = "Kruszce", lacina = "Ferrum et aurum",
                opis = $"Żelazo i złoto — dwie liczby w księdze, obok wiary, krwi i jedzenia. Nikt ich nie nosi: gdy grabarz rozbije kafel rudy, okruch sam leci do księgi i dodaje {S(KRUSZCE.zelazoZaKafel)} żelaza albo {S(KRUSZCE.zlotoZaKafel)} złota. Żelazo leży w kępach rdzawej rudy w płytkiej warstwie, tuż pod salą; złoto — w żółtych grudkach pod dnami jaskiń w warstwie środkowej, głębiej i twardsze. Wskaż zaznaczonemu grabarzowi rudę, a wykuje całą kępę — kafel po kaflu, najdalej {S(POLECENIA.zylaZasieg)} kafli od wskazanego. W dół schodzi stopniami, a podłogi pod złotą kreską drogi wiernych nie rusza.",
                kiedy = "Kop, póki jest czas: z żelaza kuźnia wykuje zbroję dla rycerza, a ze złota warsztat zrobi krzyże i różańce, które zamienią się w wiarę. Po złoto trzeba zejść głęboko — a jedzenie jest tylko w sali, więc pilnuj, żeby grabarz miał którędy wrócić (schodami, po linie albo drogą wiernych).",
                rycina = kruszce,
            },
            new Tablica
            {
                id = "warsztat", grupa = "zasoby", nazwa = "Warsztat", lacina = "Officina",
                opis = $"Grabarz, któremu wskażesz gotowy warsztat, staje przy stole: topi złoto w tyglu i kuje z niego krzyż, różaniec albo krucyfiks. Na sztukę idzie {S(POMIESZCZENIA.warsztat.zlotoNaSztuke)} złota i {S(R(POMIESZCZENIA.warsztat.tikowNaSztuke / 120))} sekund pracy. Gotowa rozbłyskuje i od razu zamienia się w {S(POMIESZCZENIA.warsztat.wiaraZaSztuke)} wiary — krzyż leci do księgi. Dwóch przy stole pracuje szybciej. Bez złota grabarz czeka przy stole, a nad warsztatem stoi „brak złota”.",
                kiedy = "Złoto leży głęboko, pod dnami jaskiń — warsztat zamienia je w wiarę na Cud i modlitwę.",
                rycina = warsztatRycina,
            },
            new Tablica
            {
                id = "kuznia", grupa = "zasoby", nazwa = "Kuźnia", lacina = "Fabrica armorum",
                opis = $"Grabarz przy kowadle wykuwa z żelaza kolejne części zbroi rycerza: {string.Join(", ", POMIESZCZENIA.kuznia.czesci.Select(c => $"{c.nazwa} ({S(c.zelazo)} żelaza)"))}. Palenisko bucha, młot dzwoni, iskry lecą w takt uderzeń, a gotowa część błyska nad kowadłem i trafia na wieszak. Bez żelaza grabarz czeka, a nad kuźnią widać, czego brakuje. Ulepszenia zlecone w oknie ekwipunku („Ulepsz” przy broni albo stroju) idą przed zbroją: grabarz podnosi poziom rzeczy — do piątego — za 2 żelaza na drugi poziom, 4 na trzeci, 6 na czwarty i 8 na piąty.",
                kiedy = "Kuj zbroję przed walką z Cerberem. Gotowe części czekają na wieszaku, aż rycerz przyjdzie je założyć. Ile zostało do końca ulepszenia, widać w oknie ekwipunku.",
                rycina = kuzniaRycina,
            },

            // ---------------------------------------------------------------- trzeci krąg
            new Tablica
            {
                id = "warstwy", grupa = "krag", nazwa = "Warstwy kręgu", lacina = "Strata circuli",
                opis = "Pod tarasem trzeciego kręgu, gdzie w błocie leżą żarłocy, a Cerber obchodzi swoich, ciągnie się skała. Z tarasu prowadzą w dół dwa szyby: szerszy — pod rozetą katedry, z której pada światło na ołtarz — i węższy, w którym wisi lina; oba do sali z ołtarzem. Nad salą leży czapa skały nie do ruszenia, a cały krąg otacza gruba rama, której nikt nie przekuje. Niżej trzy warstwy: płytka — miękka skała i kępy rdzawego żelaza; środkowa — zwykła skała, małe jaskinie ze złotem pod dnem i ruiny; głęboka — twarda skała, kuje się najwolniej. Na samym dole loch, a w nim krypta z pieczęcią zejścia do kręgu czwartego.",
                kiedy = "Każda warstwa w dół to dłuższa droga z powrotem do zapasów. Żelazo leży tuż pod salą, po złoto trzeba zejść do środkowej, a droga wiernych prowadzi przez wszystkie trzy — z zakrętem przez starą komnatę z dźwignią — aż do stalowej bramy lochu.",
                rycina = warstwyRycina,
            },
            new Tablica
            {
                id = "pomieszczenia", grupa = "krag", nazwa = "Budowa", lacina = "Conclavia",
                opis = $"Menu „Budowa” (młotek obok księgi albo klawisz B) i szablon: sypialnia ({S(POMIESZCZENIA.szablony.sypialnia.w)}×{S(POMIESZCZENIA.szablony.sypialnia.h)}), warsztat i kuźnia ({S(POMIESZCZENIA.szablony.warsztat.w)}×{S(POMIESZCZENIA.szablony.warsztat.h)}), korytarz, szyb, lina i dół na urobek. Pod kursorem widać obrys: jasny — wolno, czerwony — nie, i dlaczego. Pokój stoi na płaskiej, litej podłodze i ma wejście z boku, na poziomie podłogi albo o kafel wyżej lub niżej. Korytarz i szyb zaczynają się tam, gdzie stoi lud: korytarz ciągniesz w bok (wysoki na {S(POMIESZCZENIA.korytarzWys)} kafle), szyb w dół — to proste schody, więc da się nim wrócić. Planu nie położysz w skale nie do ruszenia ani pod złotą kreską drogi wiernych; prawy przycisk na planie go skreśla.",
                kiedy = "Plan kują tylko grabarze, których zaznaczysz i którym go wskażesz — wolni sami nic nie biorą. Kując plan, grabarz sięga też nad głowę.",
                rycina = pomieszczeniaRycina,
            },
            new Tablica
            {
                id = "kopanie", grupa = "krag", nazwa = "Urobek i dół", lacina = "Terra egesta",
                opis = $"Skała i ziemia nie znikają od razu — grabarz odłupuje je kawałek po kawałku, a urobek sypie mu się pod nogi. Zanim zacznie kuć, przygotowuje kilof, łopatę i kosz na plecy, a pochodnię osadza w żelaznym uchwycie na ścianie obok siebie; gdy przodek odejdzie dalej, niż sięga jej światło, wraca po nią i osadza ją bliżej. Gdy przy przodku leży {S(KopanieZiemi.PELNO)} miar urobku, przestaje kuć: łopatą ładuje go do kosza ({S(KopanieZiemi.KOSZ)} miar), zanosi do dołu na urobek i wysypuje. Dół wyznaczasz sam w menu „Budowa”: przeciągasz go w bok od miejsca, gdzie stoi lud — wejdzie w podłogę albo komorą w ścianę szybu, do {S(KopanieZiemi.DOL_MAKS)} kafli szeroki i {S(KopanieZiemi.DOL_GLEBOKOSC)} głęboki. Pełny dół zasypuje się od dna i znika.",
                kiedy = "Wyznacz dół, zanim grabarze zaczną drążyć drogę wiernych — bez niego po kilku kafelkach staną przy przodku i będą czekać. Im bliżej przodka dół, tym krócej noszą kosze; gdy przodek zejdzie głęboko, wykop nowy dół niżej.",
                rycina = postac(Race.GOBLIN, "kopie", 1, "robotnik"),
            },
            new Tablica
            {
                id = "sypialnia", grupa = "krag", nazwa = "Sypialnia", lacina = "Dormitorium",
                opis = $"Każdy z ludu — grabarz, mnich, rycerz — wskazany na gotową sypialnię kładzie się na posłaniu. Po {S(R(POMIESZCZENIA.sypialnia.snuTikow / 120))} sekundach snu traci osłabienia: okaleczenie i zatrucie (czerwona aureola rozpływa się), wstaje wypoczęty i wraca do swoich zajęć. Głodny najpierw idzie jeść, a potem wraca spać. Obłędu sen nie leczy.",
                kiedy = "Poślij tam mnicha po ofierze krwi przy ołtarzu albo kogoś zatrutego — po minucie snu wróci do pełni sił.",
                rycina = sypialniaRycina,
            },
            new Tablica
            {
                id = "lina", grupa = "krag", nazwa = "Lina", lacina = "Funis",
                opis = $"„Budowa” → „lina”: kliknij miejsce, gdzie ma wisieć hak (albo przeciągnij w górę). Jedyny warunek: lina nie trzyma się powietrza — jej górny koniec musi być uczepiony skały: stropu tuż nad nią, krawędzi półki obok albo ściany przy górze; bez tego obrys jest czerwony. Wieszasz ją ty, od razu — nikt z ludu jej nie buduje: z żelaznego haka wbitego w skałę spada zwój, rozwija się aż do podłogi, a lina chwilę się kołysze. {S(POMIESZCZENIA.linyDarmowe)} pierwszych lin jest za darmo, każda następna kosztuje {S(POMIESZCZENIA.linaKrew)} krwi. Po linie każdy z ludu wchodzi i schodzi w obie strony. Na zakrętach drogi wiernych lina spada sama, gdy zakręt jest wykopany — za darmo.",
                kiedy = "Gdy ktoś zszedł w głąb i nie ma jak wrócić, albo gdy półka z rudą wisi za wysoko. Wieszaj przy krawędzi półki — po linie wchodzi się na nią. Darmowe liny szybko się kończą.",
                rycina = linaRycina,
            },
            new Tablica
            {
                id = "schody", grupa = "krag", nazwa = "Schody", lacina = "Gradus",
                opis = "W górę lud wchodzi najwyżej o jeden stopień — na wyższą półkę się nie wdrapie: musi wykuć sobie w skale schody albo wejść po linie, którą powiesisz. W dół zsuwa się szybem po ścianach albo zeskakuje z niewysokiej półki; kto spadnie z wysoka, potłucze się, a w głęboką przepaść sam nie skoczy.",
                kiedy = "Grabarz, któremu każesz iść tam, dokąd nie ma przejścia, sam wykuwa schody. Droga wiernych to szyb od wnęki przy sali do lochu: kopacze schodzą w głąb po drabinie, którą przedłużają za sobą. Gdy odcinek jest wykopany do dna, grabarze stawiają w nim od dołu schody kręcone: kołowrotem opuszczają ciosane stopnie, a murarze z rusztowania osadzają je jeden po drugim (rozkaz „Buduj schody drogi wiernych” — grabarze, którzy długo nie mają co robić, idą pomóc sami). Do tego czasu szybem chodzi się po drabinie, w obie strony.",
                rycina = postac(Race.GOBLIN, "wspina"),
            },
            new Tablica
            {
                id = "ruiny", grupa = "krag", nazwa = "Ruiny", lacina = "Ruinae",
                opis = $"W środkowej warstwie leżą zawalone budowle — {S(ZABYTKI.ruiny.odIlu)}–{S(ZABYTKI.ruiny.doIlu)} w kręgu: kaplica z łukami i filarami, stara kopalnia z odrzwiami z belek i porzuconym wózkiem albo kawałek miasta, dwa domy i ulica pod łukiem bramy. Zamurowane w skale, częściowo zawalone (gruz, zwalone belki) — trzeba się do nich przekopać. Mur z ciosów kuje się jak skała. W każdej leży zabytek; w ciemności czasem błyśnie.",
                kiedy = "Wyślij grabarza rozkazem „kop tam” do ruin — gdy ktoś z ludu stanie przy zabytku, odkryje go. Pamiętaj o drodze powrotnej: jedzenie jest tylko w sali.",
                rycina = ruinyRycina,
            },
            new Tablica
            {
                id = "zabytki", grupa = "krag", nazwa = "Zabytki", lacina = "Reliquiae",
                opis = $"Kto z ludu stanie przy zabytku, odkrywa go: z ruin sypie się kurz, zabytek rozbłyskuje i unosi się w świetle, a świat staje i pyta: „Weź” czy „Zostaw”. Weź — premia i kara dla całego ludu, na zawsze (sen w sypialni kary nie zdejmie): zabytek leci do rąk odkrywcy, ten unosi go nad głowę, a fala światła zapala każdemu jasną i czerwoną aureolę. Zostaw — zabytek opada i gaśnie. Relikwiarz świętego: {ZABYTEK.relikwiarz.premia}, ale {ZABYTEK.relikwiarz.kara}. Miecz krzyżowca: {ZABYTEK.miecz.premia}, ale {ZABYTEK.miecz.kara}. Kielich: {ZABYTEK.kielich.premia}, ale {ZABYTEK.kielich.kara}. Księga: {ZABYTEK.ksiega.premia}, ale {ZABYTEK.ksiega.kara}.",
                kiedy = "Bierz to, czego kara najmniej ci szkodzi: relikwiarz, gdy droga już wykopana; miecz przed Cerberem, jeśli drużyna trzyma się razem; kielich tylko przy pełnych zapasach.",
                rycina = zabytkiRycina,
            },
            new Tablica
            {
                id = "wydarzenia", grupa = "krag", nazwa = "Wydarzenia", lacina = "Aestus",
                opis = $"Co {S(R(WYDARZENIA.odstep / 120))}–{S(R((WYDARZENIA.odstep + WYDARZENIA.rozrzut) / 120))} sekund coś się dzieje: nadchodzi zaraza, lud prosi o znak, mnisi chcą zejść do krypty, głębia proponuje układ, plony się psują, strop nad drogą wiernych pęka. Czas wtedy staje, a karta pokazuje dwa albo trzy wybory — każdy z ceną i jednym zdaniem skutku.",
                kiedy = "Zepsute jedzenie lepiej oczyścić albo wylać, niż zjeść. Podparty strop oszczędza grabarzom kopania.",
                rycina = wydarzeniaRycina,
            },
            new Tablica
            {
                id = "dlon", grupa = "krag", nazwa = "Dłoń z otchłani", lacina = "Manus ex abysso",
                opis = $"Rzadko, najwcześniej po {S(R(DLON.pierwszaPo / 7200))} minutach i najwyżej {S(DLON.maxNaPartie)} razy w partii. Otchłań to nieznane — ta część kręgu, której nikt nie widział albo o której zapomniano. Gdy ktoś z ludu stanie daleko od swoich, a pod nim zaczyna się otchłań, spod ziemi sączy się czerwona łuna, a on (czasem dwoje naraz) staje jak wryty. Z głębi, zawsze od dołu, wznosi się ogromna dłoń — po {S(R((DLON.wstaje + DLON.siega) / 120))} sekundach sięga, chwyta ich i zapada się z nimi w ciemność. Nie zostaje nawet ciało — krew i tak spływa do ciebie.",
                kiedy = "Nie stawiaj ludu nad nieznanym daleko od swoich. Gdy otchłań pod kimś zaczerwieni się — rzuć Cud przy nim, zanim dłoń chwyci.",
                rycina = dlonOtchlani,
            },
            new Tablica
            {
                id = "pauza", grupa = "krag", nazwa = "Pauza", lacina = "Tempus suspensum",
                opis = "Czas możesz zatrzymać (spacja). Rozkazy wydane w pauzie rysują się jako szkice, rezerwują koszt i dzieją się naraz, gdy puścisz czas. Przy kartach wydarzeń i zabytkach gra staje sama.",
                kiedy = "Zatrzymuj świat, gdy musisz trafić — i przy każdym kryzysie.",
                rycina = pauza,
            },

            // ---------------------------------------------------------------- droga w dół
            new Tablica
            {
                id = "droga", grupa = "droga", nazwa = "Droga do wolności", lacina = "Via liberationis",
                opis = $"Wygrywasz, gdy rycerz pokona Cerbera, który śpi pod pieczęcią zejścia na dnie kręgu. Po kolei: mnisi się modlą (wiara); lud uwierzy na {proc(PIELGRZYMKA.oddanieNacji)} albo sam poślesz mnichów rozkazem „Módl się” (oddanie); grabarze na twój rozkaz wykopią drogę wiernych — szyb ze schodami od wnęki przy sali, przez starą komnatę z dźwignią, do bramy lochu (droga); pieczęć słucha tylko tych, którzy zeszli wykopaną drogą: mnisi modlą się w krypcie i ją kruszą, rycerz trzyma wartę (pieczęć); gdy pieczęć pęknie do końca, zeskakuje Cerber — jego śmierć to twoja wolność.",
                kiedy = "Chroń rycerza — bez niego Cerbera biją grabarze w hełmach albo mnisi księgami.",
                rycina = drogaRycina,
            },
            new Tablica
            {
                id = "pielgrzymka", grupa = "droga", nazwa = "Warta w krypcie", lacina = "Peregrinatio",
                opis = $"Gdy oddanie ludu przekroczy {proc(PIELGRZYMKA.oddanieNacji)}, od {S(PIELGRZYMKA.minPielgrzymow)} do {S(PIELGRZYMKA.maxPielgrzymow)} najwierniejszych, najedzonych mnichów samo schodzi do krypty i modli się nad pieczęcią zejścia. Czekają, aż grabarze dokopią drogę (złotą kreskę), a rycerz idzie z nimi na wartę. Rozkaz „Módl się” posyła mnicha od razu, bez względu na wiarę ludu.",
                kiedy = "Warta głoduje pierwsza — zapasy są tylko w sali, więc pilnuj, żeby grabarze donosili jej jedzenie (i żeby było co nosić: zapasy się nie odnawiają).",
                rycina = wartaRycina,
            },
            new Tablica
            {
                id = "brama", grupa = "droga", nazwa = "Dźwignia i stalowa brama", lacina = "Porta ferrea",
                opis = $"Droga wiernych skręca: pierwszy szyb schodzi do starej komnaty z pajęczynami, w której stoi duża dźwignia, komnatą idzie się w bok, a drugi szyb schodzi na przedproże lochu z pieczęcią zejścia. Do lochu wchodzi się tylko przez stalową bramę. Dźwignię ciągnie ten, kto ma siłę co najmniej {S(Dzwignia.POTRZEBA)} — dowolnej roli (rozkaz „Do dźwigni”); słabszy jej nie ruszy. Mieszczą się dwaj: razem podnoszą kratę do końca w {S(R(BRAMA.otwieranie / 120))} s, jeden sam — w {S(R(BRAMA.otwieranie / Dzwignia.SAM / 120))} s. Gdy puszczą, dźwignia wraca, a krata powoli opada ({S(R(BRAMA.opadanie / 120))} s). Wyprostowanym przejdzie się od {S(R(BRAMA.idzieOd * 100))}% otwarcia, niżej trzeba się przeczołgać — do {S(R(BRAMA.czolgaOd * 100))}%. Na nadprożu bramy pięć run zapala się kolejno, ile otwarta.",
                kiedy = $"Najpierw postaw pod bramą tych, którzy mają wejść, potem poślij do dźwigni dwóch silnych — siłę {S(Dzwignia.POTRZEBA)} najprędzej mają grabarze, którzy dużo kopali. Jeden też da radę, tylko wolniej. Ciągnący zdążą potem zejść z komnaty i przejść, zanim krata opadnie. Wejście w mur lochu jest nie do przekucia — tylko brama.",
                rycina = dzwigniaRycina,
            },
            new Tablica
            {
                id = "skorupa", grupa = "droga", nazwa = "Pieczęć zejścia", lacina = "Signaculum descensus",
                opis = $"Na dnie kręgu, w krypcie lochu, na cokole z wyrytymi znakami stoi pieczęć zejścia do kręgu czwartego: kamienne koło, w nim wyryty trójgłowy pies, dookoła runy, na krzyż dwa łańcuchy — pod nią śpi Cerber. Kilof jej nie ruszy; kruszy ją tylko modlitwa: gdy w krypcie modli się co najmniej {S(RYTUAL.potrzebaWiernych)} mnich z oddaniem od {proc(RYTUAL.minOddanie)}. Pęka w trzech stanach: przy {S(POMNIK.stany[0])}% biegną po niej rysy świecące czerwono od spodu, a w wyrytym psie budzi się pierwsza para oczu; przy {S(POMNIK.stany[1])}% odpadają kawałki i gruz zbiera się u stóp; przy {S(POMNIK.stany[2])}% żarzą się wszystkie trzy pary oczu, a spod pieczęci bije łuna niższych kręgów. Każde pęknięcie idzie wolniej od poprzedniego. Przy 100% pieczęć rozpada się w gruz i otwiera się zejście — a z góry zeskakuje Cerber.",
                kiedy = "Trzymaj w krypcie mnichów, najedzonych i wierzących — pieczęć pęka bez przerw aż do końca, a wtedy zeskakuje Cerber.",
                rycina = pieczecRycina,
            },
            new Tablica
            {
                id = "boss", grupa = "droga", nazwa = DEMON.nazwa, lacina = "Canis triceps",
                opis = $"Gdy pieczęć zejścia pęknie do końca, rozpada się w gruz i otwiera się studnia do kręgu czwartego — a z góry, za potępionymi, zeskakuje Cerber: ląduje w pyle, przysiada i wyje na trzy gardła. Trójgłowy pies — doberman, wilk i pitbull — z wężowym ogonem, zakrwawionymi paszczami i żarzącymi się ślepiami. Rani go tylko rycerz albo grabarz w hełmie ({S(DEMON.hp)} życia, po równo na trzy głowy: pasek bieżącej głowy zbija się do zera, a pustą głowę trzeba ściąć — rycerz „Ścięciem głowy”). Każda głowa ma swój atak: pitbull gryzie, wilk wyje (kto stoi blisko, pada ogłuszony), doberman zieje ogniem. Głowy ścina się po kolei: pitbull, wilk, doberman; z każdą ściętą Cerber gryzie słabiej. Gdy w krypcie modlą się mnisi, słabnie; bez modlitwy się zrasta — ale ścięte głowy nie odrastają.",
                kiedy = "Rycerz na Cerbera, mnisi do modlitwy, grabarze przy drodze. Życie Cerbera i jego głów widać na pasku u góry ekranu.",
                rycina = cerberRycina,
            },
            new Tablica
            {
                id = "walkaDemona", grupa = "droga", nazwa = "Walka Cerbera", lacina = "Furor canis",
                opis = opisWalkiDemona(),
                kiedy = "Nie stój z rycerzem przed Cerberem, gdy ten wciąga powietrze (ogień) albo kuli się do skoku — a gdy padnie na łapy, to twoja chwila.",
                rycina = walkaCerberaRycina,
            },
            new Tablica
            {
                id = "dlon-rzut", grupa = "droga", nazwa = "Rzut rycerzem", lacina = "Manus iaciens",
                opis = $"W walce z Cerberem dłoń z otchłani mu pomaga. Gdy rycerz stoi przy Cerberze, podłoga obok niego pęka i wyrasta z niej dłoń — obejmuje go palcami jak naczynie (nie pięścią), podnosi, bierze zamach w tył i ciska nim w górę i w bok, z dala od Cerbera; palce rozwierają się gwałtownie, odgięte do tyłu. Rycerz koziołkuje pod sam strop, uderza o niego i spada — traci {S(R(DLON.demon.rzut.rana * 100))}% życia i leży ogłuszony {S(R(DLON.demon.rzut.ogluszenie / 120))} s (nad głową krążą gwiazdki).",
                kiedy = "Nie da się go uniknąć — ale ogłuszony rycerz wstaje sam. Pilnuj, żeby był najedzony i miał życie na taki upadek.",
                rycina = p => RysDlonDemona.rycinaDloniDemona(p.ctx, p.w, p.h, p.t, "rzut"),
            },
            new Tablica
            {
                id = "dlon-tarcza", grupa = "droga", nazwa = "Tarcza z dłoni", lacina = "Manus scutum",
                opis = $"Między rycerzem a Cerberem wyrasta z podłogi otwarta dłoń, wnętrzem do rycerza, palce rozczapierzone jak mur, i drży z wysiłku. Przez {S(R(DLON.demon.tarcza.stoi / 120))} s Cerbera nic nie rani: każdy cios odbija się od dłoni (iskry, fala na wnętrzu dłoni) i odrzuca atakującego. Cerber w tym czasie czeka za nią.",
                kiedy = "Przeczekaj — dłoń sama zapadnie się w podłogę. Bez modlitwy w krypcie Cerber za tarczą się zrasta.",
                rycina = p => RysDlonDemona.rycinaDloniDemona(p.ctx, p.w, p.h, p.t, "tarcza"),
            },
            new Tablica
            {
                id = "dlon-zawal", grupa = "droga", nazwa = "Zawał stropu", lacina = "Ruina fornicis",
                opis = $"Gdy rycerz idzie na Cerbera z daleka, strop krypty między nimi pęka i przebijają się przez niego szpony zagięte w hak. Drą skałę szarpnięciami, płaskie uderzenie — i kolumna stropu spada lawiną głazów. Zostaje ściana gruzu, która odcina Cerbera: nie przechodzi na drugą stronę i zrasta się {S(DLON.demon.zawal.zrastanie)} razy szybciej. Rycerz staje, gdy przed nim sypie się strop. Po {S(R(DLON.demon.zawal.trwa / 120))} s gruz kruszy się i osypuje sam.",
                kiedy = "Zaznacz grabarzy i wskaż im gruz — rozkują go wcześniej, a rycerz szybciej dojdzie do Cerbera.",
                rycina = p => RysDlonDemona.rycinaDloniDemona(p.ctx, p.w, p.h, p.t, "zawal"),
            },
            new Tablica
            {
                id = "rdzen", grupa = "droga", nazwa = "Ostatnie uderzenie", lacina = "Ictus ultimus",
                opis = "Gdy rycerz zetnie Cerberowi ostatnią głowę (albo zada ostatnie uderzenie, gdy głów ścięto mniej), czas na chwilę zwalnia, a kamera jedzie do Cerbera. Pies wyje, wali się na przednie łapy i pada w kałużę własnej krwi; łby opadają, ślepia gasną jedno po drugim, z kikutów i paszcz leje się krew, a nad kryptą wisi czerwona mgła. Droga w dół stoi otworem — to koniec gry.",
                kiedy = "Ostatni cios zadaje rycerz (albo grabarz w hełmie, albo mnich księgą, gdy walczących brak).",
                rycina = uderzenieRycina,
            },
            new Tablica
            {
                id = "sen", grupa = "droga", nazwa = "Przegrana", lacina = "Casus",
                opis = "Przegrywasz, gdy nie żyje już żaden mnich — tylko ich modlitwa kruszy pieczęć zejścia, a nowych nikt nie wyda. Najczęstsza droga do porażki to głód: zapasy w sali się nie odnawiają, a po trupy potępionych grabarze wychodzą na taras pod nosem Cerbera.",
                kiedy = "Trzymaj lud razem i grabarzy przy życiu — jedzenie jest tylko w sali, a warcie w krypcie donoszą je grabarze. Nie wysyłaj do krypty ostatniego mnicha bez straży.",
                rycina = przegranaRycina,
            },
        };
    }
}
