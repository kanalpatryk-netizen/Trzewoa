// Port: alpha-1/src/sim/creatures.ts (typy: Job, Thought, Creature, makeCreature) i sim.ts (Clan, Particle, PK, ChronicleEntry)
using System;
using Trzewia.Nastawy;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyStworzenia;

namespace Trzewia.Symulacja
{
    /// <summary>Zajęcie stworzenia (enum Job w TS — numery idą do zapisu, kolejność bez zmian).</summary>
    public static class Job
    {
        public const int WANDER = 0, DIG = 1, EAT = 2, PRAY = 3, BUILD = 4, FIGHT = 5, FLEE = 6, BREED = 7, HAUL = 8, SLAVE = 9, DESCEND = 10;

        public const int SACRIFICE = 12;
        /// <summary>Trol nie umiera z głodu — zasypia w skale i czeka, aż coś przejdzie obok.</summary>
        public const int SLEEP = 13;
        /// <summary>Żużlowiec wraca do ognia; Prządka wysysa wziętego w jarzmo.</summary>
        public const int HEAT = 14, DRAIN = 15;
        /// <summary>Wierni idą pod skorupę rdzenia i modlą się tam, aż kamień ustąpi.</summary>
        public const int PIELGRZYM = 16;
        /// <summary>Remake v1: robotnik zbiera grzyb (albo zapasy ze starej spiżarni) do siedziby.</summary>
        public const int ZBIERA = 17;
        /// <summary>Remake v1: głodny idzie zjeść ze spiżarni w siedzibie.</summary>
        public const int ZAPAS = 18;
        /// <summary>Remake v1: robotnik niesie jedzenie głodnemu pobożnemu albo rycerzowi tam, gdzie ten stoi.</summary>
        public const int DOSTAWA = 19;
        /// <summary>Remake v1: rycerz trzyma wartę z boku przedsionka, gdy pobożni modlą się pod rdzeniem.</summary>
        public const int WARTA = 20;
        /// <summary>Remake v1: stoi w wyznaczonym miejscu przy obozie — pobożny się tam modli, rycerz pilnuje, robotnik odpoczywa.</summary>
        public const int STOI = 21;
        /// <summary>Remake v2: skrajnie głodny biegnie pod linę zjeżdżającego wiadra (potem wspina się po niej — sim/wiadro.ts).</summary>
        public const int LINA = 22;
        /// <summary>6.11: robotnik buduje schody drogi wiernych (sim/budowa-schodow.ts).</summary>
        public const int SCHODY = 23;
        /// <summary>
        /// Krąg ze zmianami (6.12, Symulacja/Zapasy.cs): zapasy w krypcie się kończą — idzie po linę w szybie kosza, wspina
        /// się na taras kręgu po trupa potępionego i znosi go do krypty.
        /// </summary>
        public const int TRUP = 24;
        /// <summary>(6.12, Symulacja/Tobolki.cs) mały zapas: pakuje worek w krypcie, niesie go za prowadzącym, podnosi z ziemi.</summary>
        public const int TOBOLEK = 25;
    }

    /// <summary>Myśl, którą wkładasz stworzeniu do głowy. Znika, gdy zostanie wykonana.</summary>
    public static class Thought
    {
        public const int NONE = 0, DIG_DOWN = 1, KILL_KIN = 2, PROPHESY = 3, FLEE_UP = 4, BREED = 5;
        /// <summary>Szept „módl się”: idzie pod skorupę rdzenia i modli się tam jak pielgrzym.</summary>
        public const int PRAY_CORE = 6;
    }

    public sealed class PoGruzie { public double x, y, @do; }
    public sealed class BudowaPostaci { public double odcinek; public string rola = "murarz"; public double? ktory; }
    public sealed class Oberwal { public double t; public bool mocno; }
    public sealed class Naprawa { public string faza = "wspina"; public double od, x, dno; }
    public sealed class Lot { public double vx, vy, od; public double? stropT; }
    public sealed class Drgniecie { public double t, sila, kier; }

    /// <summary>Ruch walki w toku (sim/walka.ts) — cios, obrona albo reakcja; rysunek odgrywa go od tego samego tiku.</summary>
    public sealed class RuchTrwa
    {
        public string id = "";
        /// <summary>od którego tiku i ile trwa</summary>
        public double od, dl;
        /// <summary>na kogo (id stworzenia, −1 — nikt)</summary>
        public double cel;
        /// <summary>ile trafień już padło i ile każde zadało (ujemne — zablokowane, 0 — chybione)</summary>
        public double traf;
        public List<double> zadane = new List<double>();
        /// <summary>reakcja: skąd przyszedł cios (−1/1) i jak mocny (ułamek życia); wariant (zachwianie: 2 — klęka)</summary>
        public double? kier, sila, wariant;
        /// <summary>przemieszczenie: skąd (szarża) i dokąd</summary>
        public double? x0, y0, cx, cy;
        /// <summary>
        /// Walka według wzorów (WalkaWzor): tempo ruchu (k — cała animacja k razy dłuższa), długość ruchu w danych
        /// i tik jedynego trafienia (= „czas” broni). Null — ruch jak dotąd.
        /// </summary>
        public double? tempo, dl0, trafT;
        /// <summary>Etap 6 (GlowyCerbera): która głowa Cerbera atakuje (0 doberman, 1 wilk, 2 pitbull). Null — ciało.</summary>
        public double? glowa;
    }

    /// <summary>
    /// Stworzenie (interface Creature w TS). Pola nazywają się jak w TS — zapis gry jest ten sam. Pola opcjonalne
    /// (`?:` w TS) są tu nullowalne: null = undefined (brak w zapisie).
    /// </summary>
    public sealed class Creature
    {
        public double id;
        public int race;
        public int clan;
        public double x, y;
        public double vy;
        public double hp;
        public double hunger;
        public double fear;
        public double devotion;
        public double age;
        public int job;
        public double jx, jy, jt;
        public double dig;
        /// <summary>niesiona ruda</summary>
        public double carry;
        /// <summary>Jak długo to nosi — po czasie i tak chowa łup dla klanu.</summary>
        public double carryT;
        /// <summary>-1 / 1</summary>
        public double face;
        public double anim;
        public int thought;
        /// <summary>Ile tików stoi w miejscu — bez tego zalany korytarz zatrzymuje kolonię na zawsze.</summary>
        public double stall;
        public double lx, ly;
        public bool prophet;
        /// <summary>Wzięty w jarzmo — Prządki nie rodzą, tylko przerabiają cudze dzieci na swoje.</summary>
        public bool slave;
        /// <summary>szaleństwo z głębokości</summary>
        public double mad;
        public bool dead;
        /// <summary>Tik, w którym ostatnio podciągał się w górę — przy ścianie wtedy nie spada.</summary>
        public double? wspina;
        /// <summary>Wyznaczona droga do celu zajęcia (indeksy kafli) i miejsce na niej. Nie trafia do zapisu.</summary>
        [BezZapisu] public List<double>? droga;
        public double? drogaI;
        /// <summary>Remake v2: droga wiedzie przez skałę — lite kafle na niej kuje po kolei (szukajKopiac w droga.ts).</summary>
        public bool? drogaKopie;
        /// <summary>Remake v2: kierunek schodów, które kuje na przełaj pod górę (−1 / 1).</summary>
        public double? schody;
        /// <summary>Kiedy (tik) i który kafel ostatnio kuł — dla rysunku.</summary>
        public double? kujeT, kujeX, kujeY;
        /// <summary>Remake v1: rola w ludzie (pobozny, robotnik, rycerz); brak = pobożny.</summary>
        public string? rola;
        public bool? okaleczony;
        public double? bezSpizarniDo;
        public double? bezModlitwyDo;
        public double? dostawaDla;
        public PoGruzie? poGruzie;
        public BudowaPostaci? budowa;
        public double? bezczynnyOd;
        public XY? doObozu;
        public string? zamiar;
        public double? zamiarDo;
        public bool? kopieDroge;
        /// <summary>'magma' | 'woda' | 'glod' | 'starosc' | 'przysypany' | 'upadek' | 'grzybnia'</summary>
        public string? rana;
        public bool? modliPrzyObozie;
        public double? blogDo, blogOd, blogT;
        public bool? wyprawa;
        public double? odOgnia;
        public double? zatrutyDo;
        public double? zamarlyDo;
        public bool? straznik;
        public string? boss;
        /// <summary>
        /// Krąg Trzeci (krag-3-beta, 16.11): Cerber — głowy ścięte przez rycerza (0 doberman, 1 wilk, 2 pitbull): tik, skąd
        /// spadła (x0, y0 — kafle, w chwili cięcia), gdzie leży (x, y — kafel nad posadzką) i w którą stronę patrzył pies.
        /// </summary>
        public List<GlowaOdcieta>? glowyOdciete;
        /// <summary>Krąg Trzeci: obżarstwo (0…1+, przy 1 pada w błoto) i do kiedy leży w błocie (Symulacja/Krag.cs).</summary>
        public double? obzarstwo;
        public double? wBlocieDo;
        public double? ciosT;
        public double? ksiegaT;
        /// <summary>Walka według wzorów (WalkaWzor): od którego tiku trwa zamach (Cień, lud, księga). Null — bez zamachu.</summary>
        public double? atakOd;
        public double? hpMax;
        public double? zasypT;
        public XY? posterunek;
        public double? od;
        public double? szalDo;
        public Polecenie? polecenie;
        /// <summary>'buduje' | 'spi' | 'modli' | 'czyta' | 'zaklada' | 'skleja' | 'kreci'</summary>
        public string? czynnosc;
        public double? snu;
        public Odmowa? odmowa;
        public Oberwal? oberwal;
        public double? chwytOd;
        public double? poprzX;
        public bool? helm;
        public List<string>? zbroja;
        public double? doKuzni;
        public double? zakladanie;
        public double? zbrojaBezDo;
        public Naprawa? naprawia;
        public bool? wDloni;
        public Lot? lot;
        public double? ogluszonyDo;
        public double? przystanDo;
        public RuchTrwa? ruch;
        public Drgniecie? drgniecie;
        public string? kombo;
        public double? ogluszonyAtakDo;
        public double? pali;
        public string? ruchPoprz;
        public bool? rykPo;
        public double? rykT;
        public double? rozkazOd;
        public double? chwiejT;
        public double? linaDo;
        public double? naLinie;
        public bool? naWiadrze;
        /// <summary>
        /// Krąg ze zmianami (6.12, Symulacja/Zapasy.cs) — wyprawa po trupa potępionego: faza ruchu po linie i po tarasie
        /// kręgu, poza zwykłą fizyką („w_gore”, „idzie”, „bierze”, „wraca”, „w_dol”; null — chodzi jak zwykle), od kiedy
        /// trwa, po którego trupa idzie (id na tarasie), ile porcji niesie w trupie i jaki to trup (wariant zabicia).
        /// </summary>
        public string? poTrupa;
        public double? poTrupaOd, trupCel, niesieTrup, trupWariant;
        /// <summary>
        /// (17.12, Symulacja/TarasKregu.cs) taras kręgu w trzech wymiarach: głębia na tarasie (0 — przedni skraj, TarasKregu.GLEB —
        /// ściana z jaskinią Cerbera; null — nie stoi na tarasie). y postaci na tarasie to y rzutu (TarasKregu.yNaTarasie), więc
        /// to, co rysuje się przy postaci (pierścień, dymek, iskry), trafia tam, gdzie ona stoi.
        /// </summary>
        public double? gl;
        /// <summary>
        /// (20.12, Symulacja/ChodWGlab.cs) głębia pod ziemią: gdzie w głębi wykutej pustki stoi postać (0 — przedni skraj,
        /// przekrój; Glebia.GLEBIA — tylna ściana; null — 0), dokąd w głąb idzie (null — zostaje, gdzie jest) i x z końca
        /// poprzedniego kroku (czy szła w bok — wtedy w głąb idzie po drodze, a stojąc, najpierw dochodzi w głąb).
        /// </summary>
        public double? gd, gdCel, gdX;
        /// <summary>(20.12) Tik, w którym ostatnio szła w głąb — rysunek pokazuje wtedy chód. Nie idzie do zapisu.</summary>
        [BezZapisu] public double? gdRuchT;
        /// <summary>(20.12, ChodWGlab — światło i mrok) Tik, dla którego policzono `wMroku`, i wynik. Nie idą do zapisu.</summary>
        [BezZapisu] public double? mrokT;
        [BezZapisu] public bool mrok;
        /// <summary>
        /// (17.12) wyjście na taras na rozkaz gracza: „w_gore” (po linie w szybie kosza), „chodzi” (po tarasie, poza zwykłą
        /// fizyką), „w_dol” (po linie do krypty); null — nie.
        /// </summary>
        public string? taras;
        /// <summary>(17.12) pył w pysk Cerbera — znów może rzucić od tego tiku; zamach na tarasie: od kiedy, przerwa do kiedy.</summary>
        public double? pylDo, zamachTarasOd, ciosTarasDo;
        /// <summary>(17.12) niesie trzy głowy Cerbera do ołtarza.</summary>
        public bool? glowyNiesie;
        /// <summary>
        /// Etap 8 (Krąg, ZmianyKregu — Symulacja/Sila.cs): poziom siły (null — jeszcze nie urósł: tyle, ile daje rola),
        /// punkty zebrane ku następnemu poziomowi i gdzie postać stała tik temu (z tego liczy się chód).
        /// </summary>
        public double? poziomSily, punktySily;
        public double? sladX, sladY;
        /// <summary>
        /// Kopanie ziemi (KopanieZiemi, prośba z 10.12): faza pracy grabarza ('przygotowuje' | 'wiesza' | 'po-pochodnie' |
        /// 'zdejmuje' | 'laduje' | 'niesie' | 'wysypuje' | 'wraca' | 'czeka') i od kiedy trwa; czy ma przygotowane narzędzia
        /// (i kiedy ich ostatnio używał); ile urobku niesie w koszu (w tym kamieni); jego pochodnia na ścianie (null — w ręce);
        /// dół, do którego wysypuje; przodek, do którego wraca; cel chodu w fazie.
        /// </summary>
        public string? kopFaza;
        public double? kopFazaOd;
        public bool? narzedzia;
        public double? narzedziaT;
        public double? kosz, koszKamien;
        public double? pochodnia;
        public double? dolId;
        public double? kopX, kopY, kopCelX, kopCelY;
        /// <summary>Rozkaz, przy którym zaczęła się faza (tik wydania; -1 — bez rozkazu): inny rozkaz przerywa fazę.</summary>
        public double? kopRozkaz;
        /// <summary>
        /// (6.12, Krąg ze zmianami — Symulacja/Obled.cs) obłęd 0…1 (null — jeszcze nic), do kiedy trwa napad, kiedy następny;
        /// czy niesione porcje są z trupa (kto je zje, dostaje obłędu jak przy wiadrze z trupem).
        /// </summary>
        public double? obled, obledNapadDo, obledNastepny;
        public bool? carryTrup;
        /// <summary>(6.12, panel dewelopera) nieśmiertelny: Sim.kill go nie zabija — wstaje z pełnym życiem.</summary>
        public bool? niesmiertelny;
        /// <summary>
        /// (6.12, Krąg ze zmianami — Symulacja/Mieso.cs) rzeźnia w krypcie: „kladzie” (zdejmuje trupa z pleców na ziemię),
        /// „cwiartuje” (klęczy przy nim i ćwiartuje), „doWorka” (niesie mięso do worka), „wklada” (wkłada je do worka);
        /// od kiedy, przy którym trupie (TrupWKrypcie.id), ile porcji mięsa niesie i do którego worka.
        /// </summary>
        public string? rzeznia;
        public double? rzezniaOd, rzezniaTrup, niesieMieso, rzezniaWorek;
        /// <summary>
        /// (6.12, Krąg ze zmianami — Symulacja/Tobolki.cs) mały zapas: ile porcji niesie w worku (i ile z nich to mięso),
        /// co robi z workiem („po” — idzie do zapasów, „pakuje”, „niesie”, „za” — niesie swój za prowadzącym, „do” — idzie
        /// dorzucić go do worka na ziemi, „bierze” — idzie podnieść worek z ziemi), ile ma spakować, za kim idzie, przy
        /// którym pojemniku albo worku (WiadroJedzenia.id) i od kiedy.
        /// </summary>
        public double? tobolek, tobolekMieso, tobolekIle, tobolekZa, tobolekCel, tobolekOd;
        public string? tobolekStan;
        /// <summary>
        /// (11.12, łąka — Symulacja/Owce.cs) wyprawa po owcę: po którą idzie (Owca.id), co z nią robi („lapie” — chwyta ją,
        /// „zarzyna”, „podnosi” — zarzuca zabitą na plecy) i od kiedy. Mięso niesie potem jak trupa (niesieTrup).
        /// </summary>
        public double? owcaCel, owcaFazaOd;
        public string? owcaFaza;
        /// <summary>
        /// (11.12, łąka — Symulacja/Wilk.cs) wilk z lasu (Strażnik w ciele zwierzęcia — rycerze biją go jak Strażnika): co robi
        /// („idzie”, „skrada”, „goni”, „je”, „walczy”, „ucieka”, „wyje”), od kiedy i na którą owcę poluje.
        /// </summary>
        public bool? wilk;
        public string? wilkStan;
        public double? wilkOd, wilkOwca;

        /// <summary>{ ...c } z JS — płytka kopia (np. pozorny wędrowiec z przedsionka w powrotSpodRdzenia).</summary>
        public Creature Kopia() => (Creature)MemberwiseClone();
    }

    /// <summary>Pole, które nie idzie do zapisu gry (ani do skrótu stanu).</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class BezZapisuAttribute : Attribute { }

    /// <summary>Krąg Trzeci: ścięta głowa Cerbera (Creature.glowyOdciete).</summary>
    public sealed class GlowaOdcieta { public double nr, tick, x0, y0, x, y, zwrot; }

    public sealed class Clan
    {
        public int id;
        public int race;
        public string name = "";
        /// <summary>gniazdo</summary>
        public double hx, hy;
        public double pop;
        public double cap;
        /// <summary>ile cię czci</summary>
        public double devotion;
        /// <summary>zniesiona ruda</summary>
        public double stock;
        public JsMap<double, double> grudge = new JsMap<double, double>();
        public double founded;
        public bool dead;
        /// <summary>Kuźnie klanu — Żużlowcy wychodzą z ognia, nie z gniazda.</summary>
        public List<double> forges = new List<double>();
        public double? kuto;
        public bool? zSzeptu;
        public bool? powrotOk;
        public double? powrotT;
        /// <summary>odcień, żeby odróżnić nacje tej samej rasy</summary>
        public double tint;
        /// <summary>Postęp kruszenia skorupy rdzenia — należy do nacji, nie do konkretnych wiernych.</summary>
        public double rytual;
        /// <summary>Ile pęknięć ta nacja już wykuła modlitwą.</summary>
        public double pekniecia;
        /// <summary>v4.1 beta: cecha nacji (id z nastawy/cechy.ts); brak = bez cechy.</summary>
        public string? cecha;
    }

    public sealed class Particle { public double x, y, vx, vy, life, max; public int kind; }

    public static class PK { public const int EMBER = 0, SPORE = 1, BLOOD = 2, PRAY = 3, DUST = 4, GLINT = 5; }

    public sealed class ChronicleEntry
    {
        public double tick;
        public string text = "";
        /// <summary>'krew' | 'wiara' | 'otchlan' | 'swiat' | 'koniec'</summary>
        public string kind = "swiat";
        public string? key;
        public double? n;
        /// <summary>Miejsce zdarzenia — po kliknięciu w zapiskach kamera tam skacze.</summary>
        public double? x, y;
    }

    /// <summary>Krótki znak nad światem (render/efekty.ts: Efekt).</summary>
    public sealed class Efekt
    {
        public double x, y;
        /// <summary>'kopniecie' | 'zasiew' | 'mysl' | 'cud' | 'skaza' | 'zawal' | 'smierc' | 'objawienie' | 'szept'</summary>
        public string rodzaj = "";
        public double t, max;
        public string? tekst;
        /// <summary>(20.12, ChodWGlab) Głębia pod ziemią, gdy znak stoi przy postaci w głębi (null — przekrój).</summary>
        public double? d;
    }

    public static partial class Stworzenia
    {
        /// <summary>Numer nadaje symulacja: licznik wspólny dla wszystkich gór sprawiał, że ta sama góra w drugiej partii żyła inaczej.</summary>
        public static Creature makeCreature(int race, int clan, double x, double y, double id)
        {
            var d = Races.RACES[race];
            var K = STWORZENIA;
            return new Creature
            {
                id = id, race = race, clan = clan, x = x, y = y, vy = 0,
                hp = d.maxHp, hunger = K.glodNaStart, fear = 0, devotion = K.oddanieNaStart, age = 0,
                job = Job.WANDER, jx = x, jy = y, jt = 0, dig = 0, carry = 0, carryT = 0,
                face = 1, anim = 0, thought = Thought.NONE, stall = 0, lx = x, ly = y, prophet = false, slave = false, mad = 0, dead = false,
            };
        }
    }
}
