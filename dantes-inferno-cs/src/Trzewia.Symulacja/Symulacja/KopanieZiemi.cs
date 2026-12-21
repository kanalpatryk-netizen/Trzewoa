// Kopanie ziemi (prośba użytkownika z 10.12): „usuń system bloków — ma to być rzeczywisty system kamieni i ziemi, który się
// wykopuje kawałek po kawałku […] Kopacz idący kopać pierwsze przygotowuje sobie łopatę, kilof, rzeczy, żeby zbierać tę
// ziemię i wywozić ją na górę, a pochodnię stawia na ścianie, a nie pod sobą, i ta pochodnia wtedy nie ma być częścią jego
// postaci — bierze ją i stawia gdzie indziej dopiero, gdy światło do niego nie sięga. Ziemię będzie trzeba gdzieś wynosić,
// gracz sam będzie musiał zbudować dół, do którego będzie się wywoziło ziemię”.
//
// Jak to działa w symulacji:
//   - Kucie kafla (Stworzenia.digTile) sypie urobek kawałek po kawałku — tyle, ile przybyło postępu — na podłogę pod
//     kopiącym: rośnie kupka ziemi albo kamieni (Kupka). Kafel znika dopiero, gdy postęp dojdzie do końca, ale rysunek
//     (Engraver) odłupuje z niego kawałki po drodze, więc skała nie znika kostkami.
//   - Grabarz, zanim zacznie kuć, przygotowuje narzędzia (kilof, łopata, kosz na plecy), potem wiesza pochodnię na ścianie
//     przy sobie (na rysunku: w żelaznym uchwycie). Pochodnia tkwi tam (StanKopania.pochodnie), a nie w jego ręce —
//     świeci ona, nie on; gdy przodek odejdzie od niej dalej, niż sięga jej światło, grabarz wraca po nią, zdejmuje ją
//     i wiesza bliżej. (Jeśli zostawił ją bardzo daleko albo nie ma do niej drogi — zostawia ją, niech się dopala, i zapala
//     nową. Tak samo, gdy porzuci kopanie na dłużej.)
//   - Gdy przy przodku leży już PELNO urobku, grabarz przestaje kuć: łopatą ładuje urobek do kosza (po LOPATA na rzut),
//     niesie go do najbliższego dołu na urobek (Pomieszczenie „dol”), wysypuje i wraca do przodka. Gdy przy tym samym
//     przodku pracuje drugi, ten kuje dalej (do dwa razy większej kupy): jeden kuje, drugi nosi.
//   - Dół buduje gracz (menu budowy): przeciąga się go w bok od miejsca, gdzie lud stoi — kolumny obok, DOL_GLEBOKOSC
//     rzędów od tej wysokości w dół: w podłodze sali to dół, w ścianie szybu — komora. Ziemia z samego dołu idzie na wał
//     przy krawędzi (nie trzeba jej wynosić). Pełny dół zasypuje się rząd po rzędzie, od dna; gdy zasypie się do końca —
//     znika i trzeba wykopać nowy. Bez dołu grabarze nie mają gdzie wysypać urobku: kuć dalej nie mogą (czekają, a kronika
//     przypomina o dole).
//
// Działa tylko przy zmianach kręgu (ZmianyKregu.Aktywne) i własnym wyłączniku (Wlaczone). Bez nich nowe pola zostają puste
// (null), więc zapis i skrót stanu są bit w bit jak w TS, a gra jak przed tą zmianą.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Symulacja.Tiles;
using static Trzewia.Symulacja.Droga;
using static Trzewia.Symulacja.Lud;
using static Trzewia.Symulacja.Dziennik;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Kopanie ziemi (StanLudu.kopanie): kupki urobku i pochodnie na ścianach.</summary>
    public sealed class StanKopania
    {
        public List<Kupka> kupki = new List<Kupka>();
        public List<PochodniaScienna> pochodnie = new List<PochodniaScienna>();
        /// <summary>Licznik numerów pochodni.</summary>
        public double nr;
        /// <summary>Tik ostatniego przypomnienia w kronice: „nie ma gdzie wysypać urobku”.</summary>
        public double? brakDoluT;
    }

    /// <summary>Kupka urobku na podłodze: kafel (pusty, pod nim podłoga), ile w niej ziemi i ile kamieni.</summary>
    public sealed class Kupka
    {
        public double x, y;
        public double ziemia, kamien;
        /// <summary>Tik, w którym zaczęła rosnąć (rysunek: kształt i kamienie losuje się od niego).</summary>
        public double od;
    }

    /// <summary>Pochodnia powieszona na ścianie przez grabarza.</summary>
    public sealed class PochodniaScienna
    {
        public double id;
        /// <summary>Kafel, z którego ją powieszono — tu się staje, żeby ją zdjąć.</summary>
        public double x, y;
        /// <summary>Płomień (kafle, ułamkowo).</summary>
        public double px, py;
        /// <summary>-1 — na ścianie po lewej, 1 — po prawej, 0 — na skale za plecami.</summary>
        public double strona;
        /// <summary>Czyja (id grabarza).</summary>
        public double kto;
        public double od;
        /// <summary>Zostawiona (za daleko, właściciel zginął): od kiedy się dopala.</summary>
        public double? porzuconaOd;
        /// <summary>
        /// (20.12, światło i mrok) Na jakiej głębokości wisi: na bocznej ścianie — tam, gdzie stał grabarz, na skale za
        /// plecami — na tylnej ścianie. Null (zapis sprzed głębi) — jak dawniej rysunek: blisko przodu albo pod tylną ścianą.
        /// </summary>
        public double? d;
    }

    public static class KopanieZiemi
    {

        // ------------------------------------------------------------------------------------------------ liczby (tiki: 120 na sekundę)

        /// <summary>Przygotowanie narzędzi: kilof, łopata, kosz na plecy (od scalenia z beta 2.0 1 s — było 1,5 s).</summary>
        public const double PRZYGOTOWANIE = 120;
        /// <summary>Zapalenie i powieszenie pochodni na ścianie.</summary>
        public const double WIESZANIE = 110;
        /// <summary>Zdjęcie pochodni ze ściany.</summary>
        public const double ZDEJMOWANIE = 80;
        /// <summary>Ile urobku bierze jedna łopata i ile tików trwa zamach.</summary>
        public const double LOPATA = 6, LOPATA_TIKOW = 60;
        /// <summary>
        /// Ile urobku mieści kosz (urobek liczy się w kaflach: wykuty kafel daje 1). Miara jest umowna — od scalenia
        /// z beta 2.0 (skończone zapasy w krypcie) kosz, przodek i dół mieszczą 3 × więcej niż na początku (16, 16, 8),
        /// żeby noszenie nie wydłużało partii ponad to, na co starcza jedzenia.
        /// </summary>
        public const double KOSZ = 48;
        /// <summary>Wysypanie kosza do dołu.</summary>
        public const double WYSYPYWANIE = 100;
        /// <summary>Tyle urobku przy przodku — dalej nie kuje, póki go nie wyniesie.</summary>
        public const double PELNO = 48;
        /// <summary>„Przy przodku”: kupki najwyżej tyle kafli od miejsca, gdzie stoi kopiący.</summary>
        public const double PRZY_PRZODKU = 3;
        /// <summary>
        /// (12.12, łąka) Sprzątanie po robocie: po skończonym rozkazie grabarz wynosi urobek, który został przy przodku —
        /// po kupki najwyżej tyle kafli dalej i najwyżej tyle razy (wyjść po urobek i kursów do dołu) na jeden rozkaz.
        /// </summary>
        public const double SPRZATANIE_ZASIEG = 24, SPRZATANIE_RAZY = 12;
        /// <summary>Jak daleko (kafle) sięga światło pochodni na ścianie — dalej grabarz ją przenosi.</summary>
        public const double ZASIEG_POCHODNI = 10;
        /// <summary>Po pochodnię wraca najwyżej z tak daleka (kafle w linii prostej); dalej — zapala nową.</summary>
        public const double PO_POCHODNIE_MAKS = 40;
        /// <summary>
        /// Pochodnia na ścianie pali się tyle tików (3 minuty) od zapalenia i gaśnie sama — także ta, przy której grabarz
        /// wciąż kuje (21.12, prośba Patryka: „zwykłe pochodnie mają się same gasić po 3 minutach”); wtedy zapala nową.
        /// Pod koniec (PRZYGASA — ostatnia część czasu) płomień słabnie.
        /// </summary>
        public const double PALI_SIE = 7200 * 3;
        public const double PRZYGASA = 0.25;
        /// <summary>Po tylu tikach bez kucia grabarz odkłada narzędzia (następnym razem znów je przygotuje).</summary>
        public const double ODKLADA_NARZEDZIA = 120 * 20;
        /// <summary>Faza chodzenia (po pochodnię, z koszem, z powrotem) trwa najwyżej tyle — dłużej: nie dojdzie.</summary>
        public const double CHODZI_MAKS = 120 * 40;
        /// <summary>Dół: ile ma rzędów (od rzędu, w którym stoi lud, w dół), szerokość od–do, ile urobku mieści kafel dołu.</summary>
        public const double DOL_GLEBOKOSC = 3, DOL_MIN = 2, DOL_MAKS = 8, DOL_NA_KAFEL = 24;
        /// <summary>
        /// Grabarz z przygotowanym kilofem kuje tyle razy szybciej: kucie i wynoszenie to teraz dwie osobne prace (dawniej
        /// „kucie” liczyło w sobie wszystko), więc samo kucie idzie sprawniej — a partia nie trwa dwa razy dłużej.
        /// (Na gałęzi kopania 2,4; od scalenia z beta 2.0 — 4, a łopata bierze 6 miar zamiast 4: droga wiernych gotowa
        /// średnio po niecałych 9 min, ok. minutę później niż bez kopania.)
        /// </summary>
        public const double KILOF = 4;
        /// <summary>Kronika przypomina o braku dołu najwyżej co tyle tików.</summary>
        public const double BRAK_DOLU_CO = 7200;

        public static StanKopania stan(Sim sim) => sim.lud.kopanie ??= new StanKopania();

        /// <summary>Kafel ziemi (sypkiej i miękkiej skały) — reszta kruszy się na kamienie.</summary>
        public static bool ziemia(double t) => t == T.SOIL || t == T.MIEKKA;

        /// <summary>Mnożnik siły kucia: grabarz z przygotowanymi narzędziami — KILOF, reszta — 1.</summary>
        public static double mnoznikKucia(Creature c) => c.narzedzia == true ? KILOF : 1;

        public static double ile(Kupka k) => k.ziemia + k.kamien;

        /// <summary>Ile urobku mieści dół.</summary>
        public static double pojemnosc(Pomieszczenie p) => p.pojemnosc ?? p.w * p.h * DOL_NA_KAFEL;
        /// <summary>Ile jeszcze się zmieści.</summary>
        public static double wolne(Pomieszczenie p) => Math.Max(0, pojemnosc(p) - (p.urobek ?? 0));
        /// <summary>Rząd, na którym stoi lud przy dole (z niego wysypuje się urobek) — górny rząd dołu.</summary>
        public static double rzadNadDolem(Pomieszczenie p) => p.y;
        /// <summary>Kolumna wejścia: tu stał lud, gdy dół wytyczano (przy niej leży wał z ziemi z dołu).</summary>
        public static double wejscie(Pomieszczenie p) => (p.kier ?? 1) < 0 ? p.x + p.w : p.x - 1;
        /// <summary>Ile rzędów dołu jest już zasypanych (od dna).</summary>
        public static double zasypaneRzedy(Pomieszczenie p) => p.zasypane ?? 0;

        public static IEnumerable<Pomieszczenie> doly(Sim sim) => sim.pomieszczenia.Where(p => p.rodzaj == "dol");

        /// <summary>Gotowe doły, w których jest jeszcze miejsce i przy których jest skąd wysypać urobek (grunt albo kładka).</summary>
        public static List<Pomieszczenie> dolyZMiejscem(Sim sim) => doly(sim).Where(p => p.gotowe && wolne(p) > 1e-6 && dostepny(sim, p)).ToList();

        /// <summary>Czy przy dole jest miejsce, z którego da się wysypać urobek, stojąc na gruncie.</summary>
        public static bool dostepny(Sim sim, Pomieszczenie p)
        {
            for (var x = p.x - 1; x <= p.x + p.w; x++) if (miejsceWysypu(sim, p, x, rzadNadDolem(p))) return true;
            return false;
        }

        /// <summary>Stąd się wysypuje urobek do dołu: rząd nad dołem, na gruncie albo na kładce (nie z liny ani z drabiny).</summary>
        public static bool miejsceWysypu(Sim sim, Pomieszczenie p, double x, double y) => nadDolem(sim, p, x, y) && stanowisko(sim, x, y);

        /// <summary>
        /// Czy plan dołu da się jeszcze kuć: przy którymś jego litym kaflu jest miejsce na gruncie, z którego się go sięga
        /// (Pomieszczenia.siegaPlanu). Komora w ścianie szybu, pod której wejściem szyb poszedł już w dół, zanim ją wykuto,
        /// zawisła — z drabiny nikt jej nie kuje.
        /// </summary>
        public static bool daSieKopac(Sim sim, Pomieszczenie p)
        {
            var w = sim.world;
            foreach (var i in p.kafle)
            {
                double tx = i % w.w, ty = JS.ToInt32(i / w.w);
                if (!w.solid(tx, ty)) continue;
                for (var sy = ty - 1; sy <= ty + Trzewia.Nastawy.NastawyPomieszczenia.POMIESZCZENIA.zasiegWGore; sy++)
                    for (var sx = tx - 1; sx <= tx + 1; sx++)
                        if (w.inb(sx, sy) && w.passable(sx, sy) && Pomieszczenia.siegaPlanu(sx, sy, tx, ty) && stanowisko(sim, sx, sy)) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------------------------------------ grunt pod nogami

        /// <summary>
        /// Lity grunt pod (x, y) — tu się pracuje: kuje, ładuje, wysypuje, osadza pochodnię. Także postawione już stopnie
        /// schodów drogi i woda, w której się brodzi. Drabina w surowym szybie drogi (kafle `schody`, zanim staną stopnie)
        /// i lina dają się przejść, ale przy robocie nikt na nich nie wisi w powietrzu.
        /// </summary>
        public static bool naGruncie(Sim sim, double x, double y)
        {
            var w = sim.world;
            if (!w.inb(x, y + 1)) return true;
            if (w.solid(x, y + 1) || w.water[w.idx(x, y + 1)] >= 4) return true;
            return naStopniach(sim, x, y) || naKladce(sim, x, y);
        }

        /// <summary>
        /// Kładka nad gotowym dołem: deska na kołkach nad skrajną kolumną (tam, skąd zwisa lina), w rzędzie nad dołem.
        /// Z niej się wysypuje urobek, także do komory w ścianie szybu, pod którą szyb poszedł już w dół — wchodzi się
        /// na nią z drabiny.
        /// </summary>
        public static bool naKladce(Sim sim, double x, double y)
        {
            foreach (var p in sim.pomieszczenia)
                if (p.rodzaj == "dol" && p.gotowe && y == rzadNadDolem(p) && (x == p.x || x == p.x + p.w - 1)) return true;
            return false;
        }

        /// <summary>Na postawionych stopniach schodów drogi (budowa albo gotowe — od najwyższego stopnia w dół).</summary>
        static bool naStopniach(Sim sim, double x, double y)
        {
            var w = sim.world;
            if (!w.inb(x, y) || w.schody[w.idx(x, y)] != 1) return false;
            var n = BudowaSchodow.numerOdcinka(sim, x, y);
            if (n < 0 || BudowaSchodow.etapOdcinka(sim, n) == "kopanie") return false;
            return y + 1 >= BudowaSchodow.wysokoscSzczytu(sim, n) - 0.01;
        }

        /// <summary>
        /// Miejsce pracy grabarza: da się tu stać (Droga.stoi) — a przy kopaniu ziemi tylko na gruncie (bez kopania ziemi
        /// tak jak dawniej, bit w bit).
        /// </summary>
        public static bool stanowisko(Sim sim, double x, double y) => stoi(sim, x, y) && (naGruncie(sim, x, y));

        /// <summary>Wisi nad pustką na drabinie surowego szybu albo na linie — stąd się nie pracuje, najpierw schodzi się na dno.</summary>
        public static bool wisi(Sim sim, double x, double y) =>
            sim.world.inb(x, y + 1) && sim.world.passable(x, y + 1) && stoi(sim, x, y) && !naGruncie(sim, x, y);

        /// <summary>Dno pod (x, y): gdzie stanie ten, kto zejdzie po drabinie albo linie (rząd; bez zejścia — y).</summary>
        public static double dnoPod(Sim sim, double x, double y)
        {
            var yy = y;
            while (yy - y < 60 && wisi(sim, x, yy)) yy++;
            return yy;
        }

        /// <summary>Dół (gotowy albo plan), do którego należy kafel — albo null.</summary>
        public static Pomieszczenie? dolKafla(Sim sim, double i)
        {
            foreach (var p in sim.pomieszczenia) if (p.rodzaj == "dol" && p.kafle.Contains(i)) return p;
            return null;
        }

        /// <summary>Czy (x, y) to miejsce, z którego wysypuje się urobek do dołu: rząd nad dołem, od krawędzi do krawędzi.</summary>
        public static bool nadDolem(Sim sim, Pomieszczenie p, double x, double y) =>
            y == rzadNadDolem(p) && x >= p.x - 1 && x <= p.x + p.w && sim.world.passable(x, y);

        public static Kupka? kupkaW(Sim sim, double x, double y)
        {
            var st = sim.lud.kopanie;
            if (st == null) return null;
            foreach (var k in st.kupki) if (k.x == x && k.y == y) return k;
            return null;
        }

        /// <summary>
        /// Podłoga pod (x, y): pierwszy pusty kafel w dół, pod którym jest lity grunt (albo null — pod spodem przepaść).
        /// Na drabinie, linie i schodach szybu urobek się nie trzyma — spada na dno.
        /// </summary>
        static (double x, double y)? podloga(Sim sim, double x, double y)
        {
            var w = sim.world;
            for (double yy = y, n = 0; n < 40 && w.inb(x, yy); yy++, n++)
            {
                if (!w.passable(x, yy)) return null;
                if (naPodlodze(sim, x, yy)) return (x, yy);
            }
            return null;
        }

        /// <summary>Czy kupka na (x, y) leży na litym gruncie (drabina, lina i stopnie szybu jej nie utrzymają).</summary>
        static bool naPodlodze(Sim sim, double x, double y) => !sim.world.inb(x, y + 1) || sim.world.solid(x, y + 1);

        /// <summary>Dosypuje urobku do kupki na podłodze pod (x, y).</summary>
        public static void dosyp(Sim sim, double x, double y, double ile, bool kamien)
        {
            if (ile <= 0) return;
            var p = podloga(sim, x, y);
            if (p == null) return;
            var k = kupkaW(sim, p.Value.x, p.Value.y);
            if (k == null) { k = new Kupka { x = p.Value.x, y = p.Value.y, od = sim.tick }; stan(sim).kupki.Add(k); }
            if (kamien) k.kamien += ile; else k.ziemia += ile;
        }

        /// <summary>Ile urobku leży przy (x, y) — w kupkach najwyżej r kafli dalej.</summary>
        public static double urobekPrzy(Sim sim, double x, double y, double r)
        {
            var st = sim.lud.kopanie;
            if (st == null) return 0;
            double s = 0;
            foreach (var k in st.kupki) if (Math.Abs(k.x - x) <= r && Math.Abs(k.y - y) <= r) s += ile(k);
            return s;
        }

        /// <summary>Najbliższa kupka przy (x, y) (najwyżej r kafli) — albo null.</summary>
        public static Kupka? kupkaPrzy(Sim sim, double x, double y, double r)
        {
            var st = sim.lud.kopanie;
            if (st == null) return null;
            Kupka? naj = null; double nd = double.MaxValue;
            foreach (var k in st.kupki)
            {
                if (Math.Abs(k.x - x) > r || Math.Abs(k.y - y) > r || ile(k) <= 1e-6) continue;
                var d = Math.Abs(k.x - x) + Math.Abs(k.y - y) * 1.5;
                if (d < nd) { nd = d; naj = k; }
            }
            return naj;
        }

        public static PochodniaScienna? pochodnia(Sim sim, double? id)
        {
            if (id == null) return null;
            var st = sim.lud.kopanie;
            if (st == null) return null;
            foreach (var p in st.pochodnie) if (p.id == id) return p;
            return null;
        }

        /// <summary>Moc pochodni na ścianie (0..1): pełna, a w ostatniej części czasu palenia (PRZYGASA) słabnie do zera.</summary>
        public static double moc(Sim sim, PochodniaScienna p) =>
            Math.Max(0, Math.Min(1, (1 - (sim.tick - p.od) / PALI_SIE) / PRZYGASA));

        /// <summary>Czy światło pochodni sięga głowy postaci. (20.12, światło i mrok: sięga kulą — liczy się też odległość w głąb.)</summary>
        public static bool oswietla(PochodniaScienna p, Creature c)
            => JS.Hypot(JS.Hypot(c.x - p.px, c.y - 0.7 - p.py), p.d is double d ? (c.gd ?? 0) - d : 0) <= ZASIEG_POCHODNI;

        /// <summary>Urobek z kucia (Stworzenia.digTile): `ile` — o tyle przybyło postępu kafla.</summary>
        public static void urobekKucia(Sim sim, Creature c, double t, double x, double y, double ile)
        {
            if (ile <= 0 || rolaPostaci(c) == null) return;
            var w = sim.world;
            var dol = dolKafla(sim, w.idx(x, y));
            // ziemia z samego dołu (i wnęki nad nim) idzie na wał przy krawędzi
            if (dol != null) { dol.wal = (dol.wal ?? 0) + ile; return; }
            // spada pod kopiącego (stoi przy przodku); spod nóg — na jego podłogę
            dosyp(sim, Math.Floor(c.x), Math.Floor(c.y), ile, !ziemia(t));
        }

        /// <summary>Kafel wykuty do końca (Stworzenia.digTile): w dole — lina przy krawędzi, kupka nad nim spada niżej.</summary>
        public static void wykuty(Sim sim, double x, double y)
        {
            var w = sim.world;
            var d = dolKafla(sim, w.idx(x, y));
            if (d != null) linyDolu(sim, d);
            var st = sim.lud.kopanie;
            if (st == null) return;
            foreach (var k in st.kupki.ToList()) if (k.x == x && k.y == y - 1) przesyp(sim, k);
        }

        /// <summary>Kupka bez podłogi zsypuje się niżej (łączy się z tamtejszą); bez miejsca — znika.</summary>
        static void przesyp(Sim sim, Kupka k)
        {
            var st = stan(sim);
            st.kupki.Remove(k);
            var p = podloga(sim, k.x, k.y);
            if (p == null) return;
            var tam = kupkaW(sim, p.Value.x, p.Value.y);
            if (tam == null) { k.x = p.Value.x; k.y = p.Value.y; st.kupki.Add(k); }
            else { tam.ziemia += k.ziemia; tam.kamien += k.kamien; }
        }

        /// <summary>Kolumny z liną: skrajne kolumny dołu, od górnego rzędu do przedostatniego (z dna wychodzi się po niej).</summary>
        public static void linyDolu(Sim sim, Pomieszczenie d)
        {
            var w = sim.world;
            var dno = d.y + d.h - 1 - zasypaneRzedy(d);
            foreach (var x in new[] { d.x, d.x + d.w - 1 })
            {
                for (var y = rzadNadDolem(d); y < dno; y++)
                {
                    if (!w.inb(x, y)) continue;
                    var i = w.idx(x, y);
                    if (w.passable(x, y)) w.lina[i] = 1;
                }
            }
        }

        /// <summary>Zdejmuje liny dołu (plan skreślony, dół zasypany).</summary>
        public static void zdejmijLiny(Sim sim, Pomieszczenie d)
        {
            var w = sim.world;
            foreach (var x in new[] { d.x, d.x + d.w - 1 })
                for (var y = rzadNadDolem(d); y < d.y + d.h; y++) if (w.inb(x, y)) w.lina[w.idx(x, y)] = 0;
        }

        /// <summary>Dół wykuty do końca (Pomieszczenia.tikPomieszczen).</summary>
        public static void dolGotowy(Sim sim, Pomieszczenie d)
        {
            d.pojemnosc = d.w * d.h * DOL_NA_KAFEL;
            d.urobek ??= 0;
            linyDolu(sim, d);
        }

        /// <summary>
        /// Krok kopania ziemi (z ZmianyKregu.tik): pochodnie się dopalają, kupki bez podłogi zsypują się, pełne rzędy dołów
        /// zasypują się (od dna), a gdy grabarze czekają bez dołu — kronika przypomina, że trzeba go wykopać.
        /// </summary>
        public static void tik(Sim sim)
        {
            if (sim.tick % 30 != 0) return;
            var st = sim.lud.kopanie;
            var w = sim.world;
            if (st != null)
            {
                foreach (var p in st.pochodnie)
                {
                    if (p.porzuconaOd != null) continue;
                    var c = sim.creatureById(p.kto);
                    if (c == null || c.dead || c.pochodnia != p.id) { p.porzuconaOd = sim.tick; continue; }
                    // odszedł od roboty (jeść, spać, na inny rozkaz) — pochodnia zostaje na ścianie i się dopala, a on
                    // bierze nową (przy postaci znów świeci jego pochodnia)
                    if (c.kopFaza == null && c.job != Job.DIG && c.job != Job.DESCEND && sim.tick - (c.kujeT ?? -1e9) > 600)
                    {
                        p.porzuconaOd = sim.tick;
                        c.pochodnia = null;
                    }
                }
                // każda pochodnia na ścianie gaśnie sama po PALI_SIE od zapalenia (jej grabarz, jeśli wciąż kuje, zapala nową)
                st.pochodnie.RemoveAll(p => sim.tick - p.od >= PALI_SIE);
                foreach (var k in st.kupki.ToList())
                {
                    if (ile(k) <= 1e-6 || !w.inb(k.x, k.y) || !w.passable(k.x, k.y)) { st.kupki.Remove(k); continue; }
                    if (!naPodlodze(sim, k.x, k.y)) przesyp(sim, k);
                }
            }
            foreach (var d in doly(sim).ToList())
            {
                if (!d.gotowe) continue;
                zasypujDol(sim, d);
            }
            if (sim.creatures.Any(c => !c.dead && c.kopFaza == "czeka") && sim.tick - ((st?.brakDoluT) ?? -1e9) >= BRAK_DOLU_CO)
            {
                var k = sim.creatures.First(c => !c.dead && c.kopFaza == "czeka");
                stan(sim).brakDoluT = sim.tick;
                var jestDol = dolyZMiejscem(sim).Count > 0;
                sim.gdzie(k.x, k.y).log(jestDol
                    ? "Grabarze nie dojdą do dołu na urobek — wykop nowy bliżej przodka (menu budowy: dół na urobek)."
                    : "Grabarze nie mają gdzie wysypać urobku — wykop dół na urobek (menu budowy), inaczej nie kują dalej.", "swiat", "dol-na-urobek");
            }
        }

        /// <summary>Pełne rzędy dołu stają się ziemią (od dna); dół pełny do końca znika z listy.</summary>
        static void zasypujDol(Sim sim, Pomieszczenie d)
        {
            var w = sim.world;
            var naRzad = d.w * DOL_NA_KAFEL;
            var pelnych = Math.Min(d.h, Math.Floor((d.urobek ?? 0) / naRzad + 1e-9));
            while (zasypaneRzedy(d) < pelnych)
            {
                var y = d.y + d.h - 1 - zasypaneRzedy(d);
                // ktoś stoi w tym rzędzie — poczeka, aż wyjdzie
                if (sim.creatures.Any(c => !c.dead && Math.Floor(c.y) == y && Math.Floor(c.x) >= d.x && Math.Floor(c.x) < d.x + d.w)) return;
                for (var x = d.x; x < d.x + d.w; x++)
                {
                    if (!w.passable(x, y)) continue;
                    w.set(x, y, T.SOIL);
                    sim.spark(x + 0.5, y + 0.3, "dust");
                }
                d.zasypane = zasypaneRzedy(d) + 1;
                // kupki w zasypanym rzędzie (wpadły do dołu) idą do urobku dołu
                var st = sim.lud.kopanie;
                if (st != null) foreach (var k in st.kupki.ToList()) if (k.y == y && k.x >= d.x && k.x < d.x + d.w) st.kupki.Remove(k);
                linyDolu(sim, d);
            }
            if (zasypaneRzedy(d) >= d.h)
            {
                zdejmijLiny(sim, d);
                sim.pomieszczenia = sim.pomieszczenia.Where(p => p != d).ToList();
                foreach (var c in sim.creatures) if (c.dolId == d.id) c.dolId = null;
                sim.gdzie(d.x + d.w / 2, d.y).log("Dół na urobek pełny — zasypali go. Na dalszy urobek trzeba wykopać nowy dół.", "swiat", "dol-pelny");
                zapisz(sim, "praca", $"dół na urobek ({JS.S(d.x)}, {JS.S(d.y)}) zasypany do pełna", d.x, d.y);
            }
        }

    }

    public static partial class Stworzenia
    {
        static bool kopieZRozkazu(Creature c) => c.job == Job.DIG || c.job == Job.DESCEND;

        static void fazaKopacza(Sim sim, Creature c, string faza, string? zamiar = null)
        {
            if (c.kopFaza == null) c.kopRozkaz = c.polecenie?.od ?? -1;
            c.kopFaza = faza; c.kopFazaOd = sim.tick;
            // pochodnię osadza na ścianie za plecami (nie na skale, którą zaraz rozkuje) — odwraca się do niej
            if (faza == "wiesza") c.face = -kierunekPrzodka(sim, c);
            c.droga = null; c.drogaKopie = false;
            if (zamiar != null) { c.zamiar = zamiar; c.zamiarDo = sim.tick + 240; }
        }

        static void koniecFazy(Sim sim, Creature c)
        {
            c.kopFaza = null; c.kopFazaOd = null; c.kopRozkaz = null;
            c.droga = null; c.drogaKopie = false;
        }

        /// <summary>Kafel, którego urobku nie trzeba wynosić: dół (idzie na wał) i gruz, którym Cerber zasypał drogę.</summary>
        static bool bezWynoszenia(Sim sim, double x, double y)
        {
            var w = sim.world;
            var i = w.idx(x, y);
            if (KopanieZiemi.dolKafla(sim, i) != null) return true;
            var zas = sim.lud.krag?.zasypane;
            return zas != null && zas.Contains(i);
        }

        /// <summary>
        /// Kopanie ziemi, przed kuciem kafla (Stworzenia.digTile): grabarz najpierw przygotowuje narzędzia, wiesza pochodnię,
        /// a gdy przy przodku leży za dużo urobku — wynosi go. False — zamiast kuć zaczyna to (albo już to robi).
        /// </summary>
        static bool przedKuciem(Sim sim, Creature c, double x, double y)
        {
            if (rolaPostaci(c) != "robotnik" || !kopieZRozkazu(c)) return true;
            if (c.kopFaza != null) return false;
            c.narzedziaT = sim.tick;
            if (c.narzedzia != true)
            {
                fazaKopacza(sim, c, "przygotowuje", "przygotowuje narzędzia: kilof, łopatę i kosz");
                return false;
            }
            var p = KopanieZiemi.pochodnia(sim, c.pochodnia);
            if (p == null)
            {
                c.pochodnia = null;
                fazaKopacza(sim, c, "wiesza", "zapala pochodnię i wiesza ją na ścianie");
                c.kopX = Math.Floor(c.x); c.kopY = Math.Floor(c.y);
                return false;
            }
            if (!KopanieZiemi.oswietla(p, c))
            {
                // światło nie sięga przodka: wraca po pochodnię — albo, gdy za daleko, zostawia ją i zapala nową
                c.kopX = Math.Floor(c.x); c.kopY = Math.Floor(c.y);
                if (JS.Hypot(c.x - p.px, c.y - p.py) <= KopanieZiemi.PO_POCHODNIE_MAKS) { fazaKopacza(sim, c, "po-pochodnie", "światło nie sięga przodka — idzie po pochodnię"); return false; }
                p.porzuconaOd = sim.tick; c.pochodnia = null;
                fazaKopacza(sim, c, "wiesza", "pochodnia została daleko — zapala nową");
                return false;
            }
            if (bezWynoszenia(sim, x, y)) return true;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            // gdy inny grabarz wynosi już urobek spod tego przodka, ten kuje dalej (jeden kuje, drugi nosi) — przestaje
            // dopiero przy dwa razy większej kupie
            var limit = wynosiInny(sim, c, cx, cy) ? KopanieZiemi.PELNO * 2 : KopanieZiemi.PELNO;
            if (KopanieZiemi.urobekPrzy(sim, cx, cy, KopanieZiemi.PRZY_PRZODKU) < limit && (c.kosz ?? 0) < KopanieZiemi.KOSZ) return true;
            c.kopX = cx; c.kopY = cy;
            zacznijWynoszenie(sim, c);
            return false;
        }

        /// <summary>Czy inny grabarz wynosi urobek spod przodka przy (x, y) (ładuje, niesie, wysypuje albo z koszem wraca).</summary>
        static bool wynosiInny(Sim sim, Creature c, double x, double y)
        {
            foreach (var o in sim.creatures)
            {
                if (o == c || o.dead || o.kopX == null || o.kopY == null) continue;
                if (o.kopFaza != "laduje" && o.kopFaza != "niesie" && o.kopFaza != "wysypuje" && o.kopFaza != "wraca") continue;
                if (Math.Abs(o.kopX.Value - x) <= KopanieZiemi.PRZY_PRZODKU + 1 && Math.Abs(o.kopY.Value - y) <= KopanieZiemi.PRZY_PRZODKU + 1) return true;
            }
            return false;
        }

        /// <summary>
        /// (12.12, łąka — samouczek) Rozkaz kopania się skończył, a przy przodku został urobek: grabarz nie zostawia go
        /// na ziemi — ładuje do kosza i niesie do dołu, a potem wraca po resztę (rozkaz trwa, póki jest co nosić, najwyżej
        /// SPRZATANIE_RAZY razy). True — zaczął to (rozkaz trwa). W kręgach bez zmian: tam urobek wynosi się tylko przy
        /// pełnym przodku (PELNO), a resztka zostaje do następnej roboty w pobliżu.
        /// </summary>
        internal static bool sprzatajPoRobocie(Sim sim, Creature c, Polecenie p)
        {
            if (!sim.laka || rolaPostaci(c) != "robotnik" || (p.prob ?? 0) >= KopanieZiemi.SPRZATANIE_RAZY) return false;
            var st = sim.lud.kopanie;
            var wKoszu = (c.kosz ?? 0) > 1e-6;
            if ((st == null || st.kupki.Count == 0) && !wKoszu) return false;
            if (KopanieZiemi.dolyZMiejscem(sim).Count == 0) return false;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            Kupka? cel = null;
            var przyNim = KopanieZiemi.urobekPrzy(sim, cx, cy, KopanieZiemi.PRZY_PRZODKU) > 1e-6 && KopanieZiemi.stanowisko(sim, cx, cy);
            if (!przyNim && !wKoszu)
            {
                // najbliższa kupka w zasięgu (dalsze to już nie resztki tej roboty)
                var best = double.MaxValue;
                foreach (var k in st!.kupki)
                {
                    var d = Math.Abs(k.x - cx) + Math.Abs(k.y - cy);
                    if (d <= KopanieZiemi.SPRZATANIE_ZASIEG && d < best) { best = d; cel = k; }
                }
                if (cel == null) return false;
            }
            p.prob = (p.prob ?? 0) + 1;
            c.job = Job.DIG; c.jt = 0; c.droga = null;
            if (cel != null)
            {
                // "wraca" do kupki: dojdzie — rozkaz znów sprawdzi, co leży przy nim, i zacznie ładować
                c.kopX = cel.x; c.kopY = cel.y;
                fazaKopacza(sim, c, "wraca", "idzie po urobek, który został przy przodku");
                return true;
            }
            // po wysypaniu nie wraca do przodka (kopX pusty): rozkaz sprawdzi, czy coś jeszcze zostało
            c.kopX = null; c.kopY = null;
            if (przyNim && (c.kosz ?? 0) < KopanieZiemi.KOSZ - 1e-6) fazaKopacza(sim, c, "laduje", "sprząta po robocie — ładuje urobek do kosza");
            else fazaKopacza(sim, c, "niesie", "sprząta po robocie — niesie urobek do dołu");
            return true;
        }

        /// <summary>Urobek przy przodku: ładuje do kosza (jeśli jest dół) albo czeka na dół.</summary>
        static void zacznijWynoszenie(Sim sim, Creature c)
        {
            if (KopanieZiemi.dolyZMiejscem(sim).Count == 0) { fazaKopacza(sim, c, "czeka", "nie ma gdzie wysypać urobku — trzeba wykopać dół"); return; }
            if ((c.kosz ?? 0) >= KopanieZiemi.KOSZ - 1e-6) { fazaKopacza(sim, c, "niesie", "niesie urobek w koszu do dołu"); return; }
            fazaKopacza(sim, c, "laduje", "ładuje urobek łopatą do kosza");
        }

        /// <summary>
        /// Kopanie ziemi, w kroku stworzenia przed wyborem zajęcia: grabarz w fazie pracy (narzędzia, pochodnia, wynoszenie
        /// urobku) robi ją, a nie swoje zajęcie. True — ten tik zajęty.
        /// </summary>
        internal static bool krokKopacza(Sim sim, Creature c)
        {
            if (rolaPostaci(c) != "robotnik") return false;
            if (c.pochodnia != null && KopanieZiemi.pochodnia(sim, c.pochodnia) == null) c.pochodnia = null;
            // narzędzia odkłada po dłuższej przerwie w kopaniu (następnym razem przygotuje je od nowa)
            if (c.narzedzia == true && c.kopFaza == null && !kopieZRozkazu(c) && sim.tick - (c.narzedziaT ?? 0) > KopanieZiemi.ODKLADA_NARZEDZIA) { c.narzedzia = null; c.narzedziaT = null; }
            if (c.kopFaza == null) return false;
            // coś ważniejszego (nowy rozkaz, ucieczka, głód, dłoń z otchłani) — przerywa
            var glodny = c.hunger > Trzewia.Nastawy.NastawyLud.LUD.glodSam && (sim.tick + c.id) % 120 == 0 && najblizszaSpizarnia(sim, c.x, c.y, true) != null;
            if (!kopieZRozkazu(c) || (c.polecenie?.od ?? -1) != (c.kopRozkaz ?? -1) || glodny || c.wDloni == true || c.lot != null || c.naLinie != null
                || (c.zamarlyDo != null && sim.tick < c.zamarlyDo))
            {
                koniecFazy(sim, c);
                c.jt = 0;
                return false;
            }
            c.narzedziaT = sim.tick;
            var w = sim.world;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            // praca na miejscu (narzędzia, pochodnia, łopata, kosz, czekanie) tylko na gruncie: kto wisi na drabinie w szybie
            // albo na linie (ktoś wykuł mu spod nóg kafel), ten schodzi na dno i zaczyna od nowa
            if (c.kopFaza is "przygotowuje" or "wiesza" or "zdejmuje" or "laduje" or "wysypuje" or "czeka" && KopanieZiemi.wisi(sim, cx, cy))
            {
                if (c.kopFaza == "wysypuje") { fazaKopacza(sim, c, "niesie"); return true; }
                if (c.kopFaza == "zdejmuje") { fazaKopacza(sim, c, "po-pochodnie"); return true; }
                zejdzNaDno(sim, c);
                c.kopFazaOd = sim.tick;
                return true;
            }
            var trwa = sim.tick - (c.kopFazaOd ?? sim.tick);
            switch (c.kopFaza)
            {
                case "przygotowuje":
                    trzymajSieNaMiejscu(sim, c);
                    if (trwa >= KopanieZiemi.PRZYGOTOWANIE) { c.narzedzia = true; koniecFazy(sim, c); }
                    return true;
                case "wiesza":
                    trzymajSieNaMiejscu(sim, c);
                    if (trwa >= KopanieZiemi.WIESZANIE) { powiesPochodnie(sim, c); koniecFazy(sim, c); }
                    return true;
                case "po-pochodnie":
                {
                    var p = KopanieZiemi.pochodnia(sim, c.pochodnia);
                    if (p == null) { c.pochodnia = null; fazaKopacza(sim, c, "wraca"); return true; }
                    var jest = idzDoFazy(sim, c, (x, y) => Math.Abs(x - p.x) <= 1 && y == p.y, trwa);
                    if (jest == true) { c.face = p.px >= c.x ? 1 : -1; fazaKopacza(sim, c, "zdejmuje", "zdejmuje pochodnię ze ściany"); }
                    else if (jest == null) { p.porzuconaOd = sim.tick; c.pochodnia = null; fazaKopacza(sim, c, "wraca"); }
                    return true;
                }
                case "zdejmuje":
                {
                    trzymajSieNaMiejscu(sim, c);
                    if (trwa < KopanieZiemi.ZDEJMOWANIE) return true;
                    var p = KopanieZiemi.pochodnia(sim, c.pochodnia);
                    if (p != null) KopanieZiemi.stan(sim).pochodnie.Remove(p);
                    c.pochodnia = null;
                    fazaKopacza(sim, c, "wraca", "niesie pochodnię do przodka");
                    return true;
                }
                case "laduje":
                {
                    trzymajSieNaMiejscu(sim, c);
                    var k = KopanieZiemi.kupkaPrzy(sim, cx, cy, KopanieZiemi.PRZY_PRZODKU);
                    if (k != null) c.face = k.x + 0.5 >= c.x ? 1 : k.x + 0.5 < c.x - 0.3 ? -1 : c.face;
                    if (trwa > 0 && trwa % KopanieZiemi.LOPATA_TIKOW == 0 && k != null)
                    {
                        // jedna łopata zgarnia z kupek przy przodku (najbliższe pierwsze), aż będzie pełna — urobek leży
                        // rozsypany po kilku kaflach, a zamach po okruch z każdego to strata czasu
                        var lopata = Math.Min(KopanieZiemi.LOPATA, KopanieZiemi.KOSZ - (c.kosz ?? 0));
                        for (var kk = k; kk != null && lopata > 1e-6; kk = KopanieZiemi.kupkaPrzy(sim, cx, cy, KopanieZiemi.PRZY_PRZODKU))
                        {
                            var wez = Math.Min(lopata, KopanieZiemi.ile(kk));
                            var kam = KopanieZiemi.ile(kk) > 0 ? wez * kk.kamien / KopanieZiemi.ile(kk) : 0;
                            kk.kamien -= kam; kk.ziemia -= wez - kam;
                            if (kk.kamien < 1e-9) kk.kamien = 0;
                            if (kk.ziemia < 1e-9) kk.ziemia = 0;
                            if (KopanieZiemi.ile(kk) <= 1e-6) KopanieZiemi.stan(sim).kupki.Remove(kk);
                            c.kosz = (c.kosz ?? 0) + wez;
                            c.koszKamien = (c.koszKamien ?? 0) + kam;
                            lopata -= wez;
                        }
                    }
                    var pelny = (c.kosz ?? 0) >= KopanieZiemi.KOSZ - 1e-6;
                    if (pelny || (k == null && trwa > 0))
                    {
                        if ((c.kosz ?? 0) > 1e-6) fazaKopacza(sim, c, "niesie", "niesie urobek w koszu do dołu");
                        else koniecFazy(sim, c);
                    }
                    return true;
                }
                case "niesie":
                {
                    var doly = KopanieZiemi.dolyZMiejscem(sim);
                    if (doly.Count == 0) { fazaKopacza(sim, c, "czeka", "nie ma gdzie wysypać urobku — trzeba wykopać dół"); return true; }
                    var jest = idzDoFazy(sim, c, (x, y) => doly.Any(d => KopanieZiemi.miejsceWysypu(sim, d, x, y)), trwa);
                    if (jest == true)
                    {
                        var d = doly.FirstOrDefault(q => KopanieZiemi.miejsceWysypu(sim, q, cx, cy));
                        if (d == null) { c.droga = null; return true; }
                        c.dolId = d.id;
                        c.face = d.x + d.w / 2 >= c.x ? 1 : -1;
                        fazaKopacza(sim, c, "wysypuje", "wysypuje urobek do dołu");
                    }
                    else if (jest == null) fazaKopacza(sim, c, "czeka", "nie dojdzie do dołu na urobek — trzeba wykopać dół bliżej");
                    return true;
                }
                case "wysypuje":
                {
                    trzymajSieNaMiejscu(sim, c);
                    if (trwa < KopanieZiemi.WYSYPYWANIE) return true;
                    var d = Pomieszczenia.pomieszczenieId(sim, c.dolId);
                    if (d != null)
                    {
                        d.urobek = Math.Min(KopanieZiemi.pojemnosc(d), (d.urobek ?? 0) + (c.kosz ?? 0));
                        d.kamienie = (d.kamienie ?? 0) + (c.koszKamien ?? 0);
                        sim.spark(d.x + d.w / 2, d.y + 0.5, "dust");
                    }
                    c.kosz = null; c.koszKamien = null; c.dolId = null;
                    fazaKopacza(sim, c, "wraca", "wraca do przodka");
                    return true;
                }
                case "wraca":
                {
                    if (c.kopX == null || c.kopY == null) { koniecFazy(sim, c); return false; }
                    double kx = c.kopX.Value, ky = c.kopY.Value;
                    var jest = idzDoFazy(sim, c, (x, y) => Math.Abs(x - kx) <= 1 && Math.Abs(y - ky) <= 1, trwa);
                    if (jest != false) { koniecFazy(sim, c); c.kopX = null; c.kopY = null; if (jest == null) c.jt = 0; }
                    return true;
                }
                case "czeka":
                {
                    trzymajSieNaMiejscu(sim, c);
                    c.zamiar = "nie ma gdzie wysypać urobku — trzeba wykopać dół"; c.zamiarDo = sim.tick + 60;
                    // co jakiś czas sprawdza, czy już jest dół (wtedy ładuje i niesie)
                    if (trwa > 0 && trwa % 60 == 0 && KopanieZiemi.dolyZMiejscem(sim).Count > 0) zacznijWynoszenie(sim, c);
                    return true;
                }
            }
            koniecFazy(sim, c);
            return false;
        }

        /// <summary>
        /// Chód w fazie kopacza: do kafla spełniającego `cel` — drogą szukaną raz (brak budżetu tiku — w następnym).
        /// True — na miejscu, null — nie dojdzie (nie ma drogi albo idzie za długo), false — idzie.
        /// </summary>
        static bool? idzDoFazy(Sim sim, Creature c, Func<double, double, bool> cel, double trwa)
        {
            var w = sim.world;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            // na miejscu — stojąc na gruncie (z drabiny w szybie ani z liny się nie wysypuje i nie wyjmuje pochodni)
            if (cel(cx, cy) && KopanieZiemi.stanowisko(sim, cx, cy)) { c.droga = null; return true; }
            if (trwa > KopanieZiemi.CHODZI_MAKS) return null;
            if (c.droga == null)
            {
                if (!stoi(sim, cx, cy)) { trzymajSieNaMiejscu(sim, c); return false; }
                if (budzetDrog() <= 0) return false;
                var d = szukajDrogi(sim, c, (_i, x, y) => cel(x, y) && KopanieZiemi.stanowisko(sim, x, y), 9000);
                if (d == null) return null;
                if (d.Count == 0) return true;
                c.droga = d; c.drogaI = 0; c.drogaKopie = false;
                var k = d[d.Count - 1];
                c.kopCelX = k % w.w; c.kopCelY = JS.ToInt32(k / w.w);
            }
            idz(sim, c, c.kopCelX ?? cx, c.kopCelY ?? cy, false);
            return false;
        }

        /// <summary>
        /// Wisi na drabinie surowego szybu albo na linie, a ma pracować: schodzi po niej o krok w dół, ku dnu (rysunek:
        /// wspina się po drabinie). Kafel niżej musi być przechodni (KopanieZiemi.wisi to sprawdza).
        /// </summary>
        internal static void zejdzNaDno(Sim sim, Creature c)
        {
            var w = sim.world;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            c.droga = null; c.drogaKopie = false;
            c.vy = 0;
            // rysunek: po ostatnim uderzeniu nie zjeżdża w pozie kucia (kuje „teraz” przez 24 tiki od uderzenia)
            if (c.kujeT != null && sim.tick - c.kujeT < 24) c.kujeT = sim.tick - 24;
            krok(sim, c, w.idx(cx, cy + 1));
        }

        /// <summary>W którą stronę kuje (przodek): ostatnio kuty kafel, a bez niego — tam, gdzie patrzy.</summary>
        static double kierunekPrzodka(Sim sim, Creature c)
        {
            var kier = c.kujeX != null && sim.tick - (c.kujeT ?? -1e9) < 600 ? JS.Sign(c.kujeX.Value - Math.Floor(c.x)) : 0;
            if (kier == 0) kier = c.face >= 0 ? 1 : -1;
            return kier;
        }

        /// <summary>
        /// Gdzie zawiśnie pochodnia grabarza, który stoi tu i patrzy jak teraz: strona (0 — skała za plecami, w głębi: tylna
        /// ściana; ±1 — boczna ściana) i miejsce płomienia (kafle).
        /// </summary>
        internal static (double strona, double px, double py) miejscePochodni(World w, Creature c)
        {
            double sx = Math.Floor(c.x), sy = Math.Floor(c.y);
            // przodek jest za jego plecami: na początku wieszania odwrócił się od niego (fazaKopacza) — pochodnia wisi
            // na ścianie przed nim, nie na skale, którą zaraz rozkuje
            var kier = c.face >= 0 ? -1 : 1;
            double strona = 0, px = sx + 0.5 - kier * 0.32, py = sy - 0.15;
            // ściana tuż za plecami, na wysokości głowy — tam pochodnia tkwi w uchwycie
            if (w.solid(sx - kier, sy - 1) || w.solid(sx - kier, sy))
            {
                strona = -kier;
                px = sx + 0.5 - kier * 0.42;
            }
            // nisko nad głową strop — pochodnia schodzi niżej
            if (w.solid(sx, sy - 1)) py = sy + 0.12;
            return (strona, px, py);
        }

        /// <summary>Wiesza swoją pochodnię na ścianie przy sobie: na ścianie za plecami albo z boku, na wysokości głowy.</summary>
        static void powiesPochodnie(Sim sim, Creature c)
        {
            double sx = Math.Floor(c.x), sy = Math.Floor(c.y);
            var kier = c.face >= 0 ? -1 : 1;
            var (strona, px, py) = miejscePochodni(sim.world, c);
            var st = KopanieZiemi.stan(sim);
            var p = new PochodniaScienna { id = ++st.nr, x = sx, y = sy, px = px, py = py, strona = strona, kto = c.id, od = sim.tick };
            // (20.12, światło i mrok) w głębi: na bocznej ścianie tam, gdzie stoi, na skale za plecami — na tylnej ścianie
            if (ChodWGlab.Aktywne(sim)) p.d = ChodWGlab.glebiaPochodni(c, strona);
            st.pochodnie.Add(p);
            c.pochodnia = p.id;
            c.face = kier;
            zapisz(sim, "praca", $"{kto(sim, c)} osadza pochodnię w uchwycie na ścianie ({JS.S(sx)}, {JS.S(sy)})", sx, sy);
        }
    }
}
