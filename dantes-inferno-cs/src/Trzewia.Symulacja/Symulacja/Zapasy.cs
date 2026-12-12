// (Krąg ze zmianami, 6.12 — prośba użytkownika) ZAPASY W KRYPCIE I TRUPY POTĘPIONYCH:
//   „w naszej krypcie będzie domyślnie postawione parę (około 6) wiader i worków z jabłkami — to zapasy, nie będą się
//    odnawiać, nie będzie można kupić więcej jedzenia; gdy się skończą, trzeba będzie wyjść na powierzchnię i brać na dół
//    potępionych, którzy nie żyją, i ich jeść. Co będzie ryzykowne, bo może nas wtedy zjeść Cerber. Spowolnij jego ruchy —
//    na powierzchni jest stanowczo za szybki (oraz za mały). I usuń konwój z jedzeniem (zapisz to roboczo).”
//
// 1. ZAPASY: na start w sali z siedzibą (krypcie) stoi NA_START — wiadra i worki jabłek (WiadroJedzenia z polem `zapas`,
//    faza „stoi”). Z góry nic już nie zjeżdża (Wiadro.tikWiader, Wiadro.wiadroTeraz), „Nakarm” odmawia
//    (Wiadro.wiadroNaZadanie), kart, które za krew dają jedzenie („głód”, „wymiera”), nie ma (Wydarzenia). Konwój jest
//    wyłączony roboczo — kod rysunku zostaje (Rysunek/Swiat/Konwoj.cs, Krag/KonwojKregu.cs; docs/zapasy-i-trupy.md).
// 2. CERBER NA TARASIE ma stan (PowierzchniaKregu), a nie wzór z tiku: idzie do celu (V_IDZIE — trzy razy wolniej niż
//    dawny średni chód), przy celu szarpie potępionego (T_SZARPIE) i zostawia trupa; kto z ludu stanie na tarasie w zasięgu
//    WZROK, tego goni (V_GONI — wolniej niż biegnie grabarz bez ciężaru, tyle co z trupem na plecach) i, gdy dopadnie
//    paszczą (PASZCZA), pożera w całości — zostaje tylko krew. Zgubiony (zszedł do szybu, uciekł dalej niż PORZUCA) —
//    Cerber wraca do obchodu.
// 3. TRUPY: po każdym zabójstwie (oprócz połknięcia w całości) trup leży na tarasie TRUP_LEZY tików i ma porcje
//    (porcjiTrupa). Gdy zapasów (z tym, co już niosą) jest mniej niż PORCJI_NA_GLOWE na każdego z ludu, grabarz idzie do
//    liny w szybie kosza (Stworzenia: planujWyprawePoTrupa, doTrup), wspina się na taras, idzie do trupa, zarzuca go na
//    plecy (wolniej z nim chodzi), wraca, schodzi i kładzie trupa w krypcie — leży tam jak wiadro, każdy z niego je.
//    Na tarasie ruch jest poza zwykłą fizyką (krokWyprawy): po linie w pionie, po tarasie w poziomie (kładka nad szybem
//    ze światłem jest tylko na rysunku).
// 4. RYZYKO: trupa wybiera się tak, żeby Cerber — tam, dokąd idzie, i przy postoju — był dalej niż ODSTEP przez całą
//    wyprawę; dokąd pójdzie potem, lud nie wie. Na tarasie grabarz zawraca, gdy Cerber się zbliża (ALARM), ucieka przed nim
//    od szybu, gdy ten stoi między nim a liną, a goniony z bliska rzuca trupa i ucieka.
// 5. (6.12, prośba użytkownika: „branie ludzi ma być bardziej niebezpieczne niż jest teraz”) zarzucenie trupa na plecy
//    trwa dłużej (BIERZE_TIKOW) i słychać je dalej (HALAS — Cerber zwęszy z WZROK + HALAS), z trupem idzie się wolniej
//    (NIESIE_WOLNIEJ), a Cerber biegnie szybciej niż niosący (V_GONI), widzi dalej i dłużej goni. Trup daje teraz mięso
//    (Mieso.Z_CZLOWIEKA porcji) — kładzie się go w rzeźni w krypcie i ćwiartuje (Symulacja/Mieso.cs).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyStworzenia;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Trup potępionego na tarasie kręgu — ofiara Cerbera albo trup rzucony w ucieczce.</summary>
    public sealed class TrupPotepionego
    {
        public double id;
        /// <summary>Numer postoju Cerbera (rysunek: kształt szczątków) i sposób zabicia (Zabijanie, 0…4).</summary>
        public double k, wariant;
        public double x, zwrot;
        /// <summary>Ile porcji jedzenia (0 — połknięty, została ręka i krew).</summary>
        public double porcje;
        /// <summary>Kiedy Cerber zaczął go szarpać, kiedy zginął, od kiedy leży (da się go zabrać), do kiedy leży.</summary>
        public double od, zabite, lezyOd, @do;
    }

    /// <summary>Taras kręgu przy zapasach: Cerber ze stanem, trupy potępionych i liczniki.</summary>
    public sealed class PowierzchniaKregu
    {
        /// <summary>Cerber: gdzie jest, gdzie był tik temu, zwrot, cel marszu, numer postoju.</summary>
        public double x, xPoprz, zwrot = 1, cel, k;
        /// <summary>„idzie” | „szarpie” | „goni” | „zre”.</summary>
        public string faza = "idzie";
        public double od;
        /// <summary>Kogo z ludu goni albo pożera.</summary>
        public double? ofiara;
        public double nr;
        public List<TrupPotepionego> trupy = new List<TrupPotepionego>();
        /// <summary>Ilu z ludu pożarł, ile razy gonił, ile trupów zniesiono do krypty, czy zapasy już stoją.</summary>
        public double zjedzonych, poscigow, zniesionych;
        public bool? postawione;
        /// <summary>Do kiedy po porzuconym pościgu nie wypatruje ludu (wraca do obchodu).</summary>
        public double spokojDo;
        /// <summary>(6.12, Mieso.cs) trupy położone w rzeźni w krypcie i zlecenia „zdobądź mięso” (kółko obok księgi).</summary>
        public List<TrupWKrypcie>? rzeznia;
        public double? zlecenia;
    }

    public static class Zapasy
    {

        /// <summary>
        /// Jedzenie jest tylko w zapasach — w krypcie albo (11.12, łąka samouczka) w obozie: z góry nic nie zjeżdża, je się
        /// z wiader i worków, mięso idzie przez rzeźnię do worków.
        /// </summary>
        public static bool Aktywne(Sim sim) => !sim.spokojnySwiat || sim.laka;

        /// <summary>
        /// Taras kręgu nad kryptą: Cerber, trupy potępionych, wyprawy po linie w szybie kosza. Na łące go nie ma — mięso
        /// daje stado owiec (Owce.cs, WyprawaPoOwce.cs).
        /// </summary>
        public static bool Taras(Sim sim) => !sim.spokojnySwiat && !sim.laka;

        public const string ODMOWA_NAKARM = "Z góry nic już nie zjedzie — jest tylko to, co stoi w krypcie, i trupy potępionych na tarasie.";

        // ───────────────────────────── zapasy w krypcie

        /// <summary>Pojemniki na start (od lewej) i ich kolumny względem środka sali.</summary>
        public static readonly string[] NA_START = { "wiadro", "worek", "wiadro", "worek", "worek", "wiadro" };
        static readonly double[] KOLUMNY = { -13, -12, -11, -9, -8, -7 };
        public const double PORCJI_WIADRA = 13, PORCJI_WORKA = 11;
        public static double porcjiPojemnika(string rodzaj) => rodzaj == "wiadro" ? PORCJI_WIADRA : PORCJI_WORKA;
        /// <summary>Gdzie w krypcie kładą trupy: kolumny względem środka sali (na prawo od liny).</summary>
        public static readonly double[] NA_TRUPY = { 9, 10, 11, 12, 13 };

        // ───────────────────────────── trupy

        /// <summary>
        /// Porcje mięsa w trupie: (6.12, użytkownik: „jeden człowiek ma dawać 16 pożywienia”) Mieso.Z_CZLOWIEKA — tylko
        /// połknięty w całości (wariant 2) nie zostawia nic.
        /// </summary>
        public static double porcjiTrupa(double wariant) => wariant == 2 ? 0 : Mieso.Z_CZLOWIEKA;
        /// <summary>Tyle tików trup leży na tarasie, potem cień żarłoka wstaje z błota (3 minuty).</summary>
        public const double TRUP_LEZY = 21600;

        // ───────────────────────────── Cerber na tarasie

        /// <summary>
        /// Chód obchodu i bieg w pościgu (kafle na tik; grabarz idzie 0,115, z trupem na plecach — 0,058). (6.12: goni szybciej
        /// niż niosący trupa — goniony z trupem ucieknie tylko, gdy go rzuci.)
        /// </summary>
        public const double V_IDZIE = 0.03, V_GONI = 0.084;
        /// <summary>Postój przy potępionym (szarpie i zabija), pożeranie złapanego z ludu (tiki).</summary>
        public const double T_SZARPIE = 440, T_ZRE = 720;
        /// <summary>Widzi lud na tarasie z tylu kafli (przy szarpaniu — z BLISKO_PRZY_ZERZE), gubi pościg dalej niż PORZUCA.</summary>
        public const double WZROK = 24, BLISKO_PRZY_ZERZE = 9, PORZUCA = 38;
        /// <summary>(6.12) zarzucanie trupa na plecy słychać dalej: Cerber zwęszy je z o tyle kafli większej odległości.</summary>
        public const double HALAS = 12;
        /// <summary>Pościg trwa najwyżej tyle tików; potem Cerber odpuszcza i przez SPOKOJ nikogo nie wypatruje.</summary>
        public const double T_POSCIG = 3000, SPOKOJ = 900;
        /// <summary>Paszcza sięga tyle kafli od środka Cerbera (rysunek: SKALA_CERBERA razy większy niż dawniej).</summary>
        public const double PASZCZA = 3;
        /// <summary>Ofiara przy postoju leży tyle kafli przed jego środkiem.</summary>
        public const double ODSUNIECIE_OFIARY = 6;
        /// <summary>Rysunek: Cerber na tarasie tyle razy większy niż w TS (użytkownik: „za mały”).</summary>
        public const double SKALA_CERBERA = 1.6;

        // ───────────────────────────── wyprawy po trupy

        /// <summary>Po trupy idą, gdy porcji (z niesionymi) jest mniej niż tyle na każdego z ludu.</summary>
        public const double PORCJI_NA_GLOWE = 6;
        /// <summary>
        /// Pieczęć pękła po raz ostatni (albo się rozpada) — po zejściu Cerbera na tarasie nie przybędzie trupów, a walka trwa
        /// minutami: składają zapas o tyle porcji na głowę większy.
        /// </summary>
        public const double NA_WALKE = 6;
        /// <summary>Trup na plecach: chód × tyle; zarzucenie na plecy trwa tyle tików.</summary>
        public const double NIESIE_WOLNIEJ = 0.5, BIERZE_TIKOW = 300;
        /// <summary>
        /// Plan wyprawy: przewidziany Cerber dalej niż ODSTEP przez całą wyprawę. Z głodu (porcji mniej niż jedna na głowę)
        /// ryzykują więcej — wystarczy ODSTEP_Z_GLODU.
        /// </summary>
        public const double ODSTEP = 25, ODSTEP_Z_GLODU = 15;
        /// <summary>Na tarasie: Cerber bliżej niż ALARM i idzie w jego stronę (albo goni) — zawraca; z trupem goniony z bliska RZUCA.</summary>
        public const double ALARM = 23, RZUCA = 9;
        /// <summary>W szybie pod wylotem czeka najwyżej tyle tików, aż Cerber odejdzie, potem schodzi.</summary>
        public const double CZEKA_W_SZYBIE = 2400;
        /// <summary>
        /// Po trupa dalej niż NAJDALEJ kafli od szybu nie idą (długa wyprawa — Cerber zdąży wybrać nowy cel). Z głodu albo gdy
        /// Cerbera nie ma na tarasie — do NAJDALEJ_Z_GLODU (6.12, teren tarasu: bliskie trupy schodzą pierwsze, a gdy zostają
        /// same dalekie, krypta umierała z głodu przy pięciu trupach na tarasie).
        /// </summary>
        public const double NAJDALEJ = 55, NAJDALEJ_Z_GLODU = 90;
        /// <summary>Odcięty od szybu i głodny (ponad LUD.glodSam) je z trupa na tarasie, nie dalej niż tyle kafli od siebie.</summary>
        public const double JE_NA_TARASIE_DO = 16;

        // ───────────────────────────── stan

        public static PowierzchniaKregu powierzchnia(Sim sim)
        {
            var k = Krag.stanKregu(sim);
            if (k.powierzchnia == null)
            {
                var p = new PowierzchniaKregu { k = 1, faza = "idzie", od = sim.tick };
                p.x = p.xPoprz = Krag.celCerbera(sim, 0);
                p.cel = Krag.celCerbera(sim, 1);
                p.zwrot = p.cel >= p.x ? 1 : -1;
                k.powierzchnia = p;
            }
            return k.powierzchnia;
        }

        /// <summary>Lud chodzi po tarasie w tych granicach (dalej — skraj przepaści i ściany leja).</summary>
        static double ludXa(Sim sim) => 12;
        static double ludXb(Sim sim) => sim.world.w - 20;

        static int zywychLudu(Sim sim)
        {
            var n = 0;
            foreach (var c in sim.creatures) if (!c.dead && Lud.rolaPostaci(c) != null) n++;
            return n;
        }

        static string nazwa(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            return r == "robotnik" ? "grabarza" : r == "rycerz" ? "rycerza" : "mnicha";
        }

        // ───────────────────────────── zapasy na start

        /// <summary>Stawia zapasy w krypcie (raz na partię). False — już stoją albo nie ma sali.</summary>
        public static bool postawNaStart(Sim sim)
        {
            var p = powierzchnia(sim);
            var w = sim.world;
            if (p.postawione == true || w.salaOltarza.x1 < 0) return false;
            p.postawione = true;
            var cx = w.salaStart.x; var y = w.salaStart.y;
            for (var i = 0; i < NA_START.Length; i++)
            {
                var x = cx + KOLUMNY[i];
                if (!w.passable(x, y)) continue;
                Wiadro.dodajZapas(sim, x, y, NA_START[i], porcjiPojemnika(NA_START[i]));
            }
            return true;
        }

        /// <summary>Porcje w krypcie (zapasy i zniesione trupy) — to, co zostało.</summary>
        public static double porcjiWZapasach(Sim sim)
        {
            double n = 0;
            foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) n += Math.Max(0, wd.porcje);
            return n;
        }

        // ───────────────────────────── lina w szybie kosza

        /// <summary>Kafel pod liną w krypcie (dno kolumny szybu kosza) — stąd się wspina.</summary>
        public static (double x, double y) stopaLiny(Sim sim)
        {
            var w = sim.world;
            double x = w.szybWiadraX, y = w.szybWiadraDol;
            while (y + 1 < w.h && w.passable(x, y + 1)) y++;
            return (x, y);
        }

        /// <summary>Szyb kosza wolny od tarasu do dna (nikt go nie zasypał).</summary>
        static bool szybWolny(Sim sim)
        {
            var w = sim.world;
            var (x, y) = stopaLiny(sim);
            for (var yy = World.SURFACE_Y - 1; yy <= y; yy++) if (!w.passable(x, yy)) return false;
            return true;
        }

        // ───────────────────────────── trupy na tarasie

        public static TrupPotepionego? trup(Sim sim, double? id)
        {
            if (id == null || sim.lud.krag?.powierzchnia == null) return null;
            foreach (var t in sim.lud.krag.powierzchnia.trupy) if (t.id == id) return t;
            return null;
        }

        /// <summary>Trupy na tarasie jako zabójstwa Cerbera (rysunek szczątków i tłumu — Potepieni).</summary>
        public static List<ZabicieCerbera> zabiciaNaTarasie(Sim sim)
        {
            var wynik = new List<ZabicieCerbera>();
            var p = sim.lud.krag?.powierzchnia;
            if (p == null) return wynik;
            foreach (var t in p.trupy)
                // szczątki widać od chwili, gdy leży (od = zabite = lezyOd: rysunek czeka, aż skończy się scena zabijania)
                wynik.Add(new ZabicieCerbera { k = t.k, x = t.x, zwrot = t.zwrot, od = t.lezyOd, zabite = t.lezyOd, @do = t.@do, wariant = t.wariant });
            return wynik;
        }

        /// <summary>Cerber na tarasie do rysunku (Krag.cerberNaPowierzchni).</summary>
        public static CerberNaKregu cerberNaTarasie(Sim sim)
        {
            var p = powierzchnia(sim);
            var u = p.faza == "szarpie" ? (sim.tick - p.od) / T_SZARPIE : p.faza == "zre" ? (sim.tick - p.od) / T_ZRE : 0;
            return new CerberNaKregu
            {
                x = p.x, y = World.SURFACE_Y - 1, zwrot = p.zwrot,
                idzie = p.faza == "idzie" || p.faza == "goni" ? 1 : 0,
                szarpie = p.faza == "szarpie" || p.faza == "zre" ? Math.Max(0.001, Math.Min(1, u)) : 0,
                jest = Krag.cerberNaTarasie(sim),
                k = p.k,
                // pożera złapanego z ludu: połyka go w całości
                wariant = p.faza == "zre" ? 2 : Krag.wariantZabicia(sim, p.k),
                goni = p.faza == "goni",
            };
        }

        // ───────────────────────────── Cerber: krok

        /// <summary>Czy postać jest na tarasie kręgu (wyszła z szybu) — tylko tam sięga jej Cerber.</summary>
        public static bool naTarasie(Creature c) => !c.dead && c.race == Race.GOBLIN && c.straznik != true && c.y < World.SURFACE_Y - 0.5;

        static Creature? wypatrz(Sim sim, PowierzchniaKregu p, double zasieg)
        {
            Creature? best = null; var bd = double.PositiveInfinity;
            foreach (var c in sim.creatures)
            {
                if (!naTarasie(c)) continue;
                // (6.12) kto zarzuca trupa na plecy, hałasuje — słychać go dalej
                var d = Math.Abs(c.x - p.x) - (c.poTrupa == "bierze" ? HALAS : 0);
                if (d <= zasieg && d < bd) { bd = d; best = c; }
            }
            return best;
        }

        static bool idzDo(Sim sim, PowierzchniaKregu p, double x, double v)
        {
            // (teren tarasu) w grzęzawisku, po głazach i po ciałach Cerber też zwalnia, choć mniej niż lud
            v *= TerenTarasu.mnoznik(sim, p.x, true);
            var dx = x - p.x;
            if (Math.Abs(dx) > 0.05) p.zwrot = dx > 0 ? 1 : -1;
            if (Math.Abs(dx) <= v) { p.x = x; return true; }
            p.x += Math.Sign(dx) * v;
            return false;
        }

        static void nastepnyCel(Sim sim, PowierzchniaKregu p)
        {
            p.k++;
            p.cel = Krag.celCerbera(sim, p.k);
            p.faza = "idzie"; p.od = sim.tick; p.ofiara = null;
        }

        /// <summary>Postój: Cerber szarpie potępionego, który leży przed nim — po zabiciu zostaje trup.</summary>
        static void zacznijSzarpac(Sim sim, PowierzchniaKregu p)
        {
            p.faza = "szarpie"; p.od = sim.tick;
            var wariant = Krag.wariantZabicia(sim, p.k);
            var w = sim.world;
            var x = Math.Max(2, Math.Min(w.w - 3, p.x + p.zwrot * ODSUNIECIE_OFIARY));
            p.trupy.Add(new TrupPotepionego
            {
                id = ++p.nr, k = p.k, wariant = wariant, x = x, zwrot = p.zwrot, porcje = porcjiTrupa(wariant),
                od = sim.tick, zabite = sim.tick + T_SZARPIE * 0.45, lezyOd = sim.tick + T_SZARPIE, @do = sim.tick + TRUP_LEZY,
            });
        }

        /// <summary>Szarpanie przerwane (rusza w pościg): potępiony jeszcze żył — przeżył; już nie — leży od teraz.</summary>
        static void przerwijSzarpanie(Sim sim, PowierzchniaKregu p)
        {
            var t = p.trupy.LastOrDefault(q => q.k == p.k && q.lezyOd > sim.tick);
            if (t == null) return;
            if (sim.tick < t.zabite) p.trupy.Remove(t);
            else t.lezyOd = sim.tick;
        }

        static void zacznijPogon(Sim sim, PowierzchniaKregu p, Creature c)
        {
            if (p.faza == "szarpie") przerwijSzarpanie(sim, p);
            p.faza = "goni"; p.od = sim.tick; p.ofiara = c.id; p.poscigow++;
            p.zwrot = c.x >= p.x ? 1 : -1;
            sim.gdzie(c.x, c.y).log($"Cerber zwęszył na tarasie {nazwa(c)} i rusza za nim w trzy paszcze!", "krew", "cerber-goni",
                n => $"Cerber goni twoich po tarasie ({JS.S(n)}).");
        }

        static void pozryj(Sim sim, PowierzchniaKregu p, Creature c)
        {
            // (6.12, panel dewelopera) nieśmiertelnego Cerber chwyta, ale nie połknie — wypluwa i odchodzi
            if (c.niesmiertelny == true)
            {
                for (var i = 0; i < 4; i++) sim.spark(c.x + sim.rng.range(-0.6, 0.6), c.y + 0.5, "hit");
                sim.gdzie(c.x, c.y).log($"Cerber chwycił na tarasie {nazwa(c)}, ale nie zdołał go połknąć (nieśmiertelny — panel dewelopera).", "krew");
                nastepnyCel(sim, p); p.spokojDo = sim.tick + SPOKOJ;
                return;
            }
            // niesiony trup przepada razem z nim
            c.niesieTrup = null; c.trupWariant = null; c.poTrupa = null; c.trupCel = null;
            var kto = nazwa(c);
            sim.kill(c, "pożarty przez Cerbera na tarasie kręgu", "zjedzony");
            p.zjedzonych++;
            // (6.12) krzyk połykanego słyszą wszyscy — obłęd
            Obled.Pozarty(sim);
            p.faza = "zre"; p.od = sim.tick; p.ofiara = c.id;
            p.zwrot = c.x >= p.x ? 1 : -1;
            for (var i = 0; i < 8; i++) sim.spark(c.x + sim.rng.range(-0.6, 0.6), c.y + 0.5, "hit");
            sim.gdzie(c.x, c.y).log($"Cerber dopadł na tarasie {kto} i połknął go w całości. Zostały krew i błoto.", "krew", "cerber-zjadl",
                n => $"Cerber pożarł na tarasie już {JS.S(n)} twoich.");
        }

        /// <summary>Krok tarasu — raz na tik, z Krag.tikKregu.</summary>
        public static void tikPowierzchni(Sim sim)
        {
            if (!Aktywne(sim)) return;
            var p = powierzchnia(sim);
            p.xPoprz = p.x;
            if (sim.tick % 60 == 0) p.trupy.RemoveAll(t => sim.tick >= t.@do || (t.porcje <= 0 && t.wariant != 2));
            // po rozbiciu pieczęci Cerber zszedł w trzewia — na tarasie spokój (trupy leżą dalej)
            if (!Krag.cerberNaTarasie(sim)) return;
            switch (p.faza)
            {
                case "idzie":
                {
                    var lup = sim.tick >= p.spokojDo ? wypatrz(sim, p, WZROK) : null;
                    if (lup != null) { zacznijPogon(sim, p, lup); break; }
                    if (idzDo(sim, p, p.cel, V_IDZIE)) zacznijSzarpac(sim, p);
                    break;
                }
                case "szarpie":
                {
                    var lup = sim.tick >= p.spokojDo ? wypatrz(sim, p, BLISKO_PRZY_ZERZE) : null;
                    if (lup != null) { zacznijPogon(sim, p, lup); break; }
                    if (sim.tick - p.od >= T_SZARPIE) nastepnyCel(sim, p);
                    break;
                }
                case "goni":
                {
                    var o = p.ofiara is double id ? sim.creatureById(id) : null;
                    if (sim.tick - p.od > T_POSCIG)
                    {
                        // za długo — odpuszcza (lud wie, że może przejść)
                        nastepnyCel(sim, p); p.spokojDo = sim.tick + SPOKOJ;
                        break;
                    }
                    if (o == null || !naTarasie(o) || Math.Abs(o.x - p.x) > PORZUCA)
                    {
                        var inny = wypatrz(sim, p, WZROK);
                        if (inny != null) { p.ofiara = inny.id; break; }
                        nastepnyCel(sim, p);
                        break;
                    }
                    // przyparty do skraju tarasu nie ucieknie — paszcza sięga do granicy, po której chodzi lud
                    idzDo(sim, p, o.x, V_GONI);
                    if (Math.Abs(o.x - p.x) <= PASZCZA) pozryj(sim, p, o);
                    break;
                }
                default:
                    if (sim.tick - p.od >= T_ZRE) nastepnyCel(sim, p);
                    break;
            }
        }

        // ───────────────────────────── przewidywanie Cerbera (plan wyprawy)

        /// <summary>
        /// Gdzie lud spodziewa się Cerbera za `dt` tików: dojdzie do celu, przy nim postoi; dokąd pójdzie potem — nie wie,
        /// więc zakłada, że zostanie przy celu (stąd ryzyko). Goniący albo pożerający — null (teraz na taras nie wychodzą).
        /// </summary>
        static double? przewidzCerbera(Sim sim, PowierzchniaKregu p, double dt)
        {
            if (!Krag.cerberNaTarasie(sim)) return double.NaN;
            if (p.faza == "goni" || p.faza == "zre") return null;
            if (p.faza == "szarpie") return p.x;
            // (teren tarasu) po prawdziwym terenie — w grzęzawisku i na głazach wolniej
            return TerenTarasu.poCzasie(sim, p.x, p.cel, V_IDZIE, dt, true);
        }

        /// <summary>Wyprawa bezpieczna według przewidywań: lud na tarasie (od `t0` do `t1`, w x od `ludX(t)`) daleko od Cerbera.</summary>
        static bool bezpiecznie(Sim sim, PowierzchniaKregu p, double t0, double t1, Func<double, double> ludX, double odstep)
        {
            for (var t = t0; t <= t1 + 30; t += 30)
            {
                var cx = przewidzCerbera(sim, p, t);
                if (cx == null) return false;
                if (double.IsNaN(cx.Value)) continue;
                if (Math.Abs(cx.Value - ludX(Math.Min(t, t1))) < odstep) return false;
            }
            return true;
        }

        /// <summary>Głód w krypcie: porcji (z niesionymi) mniej niż jedna na głowę — wyprawy ryzykują więcej.</summary>
        public static bool zGlodu(Sim sim) => porcjiZDrogi(sim) < zywychLudu(sim);

        /// <summary>Ile tików wspina się po linie z krypty na taras (i schodzi) — z szybkością tej postaci.</summary>
        static (double wGore, double wDol) czasLiny(Sim sim, Creature c)
        {
            var (_, ly) = stopaLiny(sim);
            var v = CzasDoJedzenia.szybkosc(sim, c);
            var h = ly - (World.SURFACE_Y - 1);
            return (h / (v * STWORZENIA.wspinanie), h / (v * STWORZENIA.schodzenie));
        }

        /// <summary>
        /// Trup, po który warto iść teraz: leży (albo będzie leżał, zanim dojdzie), nikt inny po niego nie idzie, zdąży przed
        /// rozkładem, a Cerber według przewidywań będzie daleko przez całą wyprawę. Najkrótsza wyprawa wygrywa.
        /// </summary>
        public static TrupPotepionego? wybierzTrupa(Sim sim, Creature c, double doLinyTikow)
        {
            var p = powierzchnia(sim);
            if (!szybWolny(sim)) return null;
            var (lx, _) = stopaLiny(sim);
            var wyjscie = lx + 0.5;
            var v = CzasDoJedzenia.szybkosc(sim, c);
            var (wGore, _) = czasLiny(sim, c);
            var glod = zGlodu(sim);
            var odstep = glod ? ODSTEP_Z_GLODU : ODSTEP;
            var najdalej = glod || !Krag.cerberNaTarasie(sim) ? NAJDALEJ_Z_GLODU : NAJDALEJ;
            var zajete = new HashSet<double>();
            foreach (var o in sim.creatures) if (!o.dead && o != c && idziePoTrupa(o) && o.trupCel is double tc) zajete.Add(tc);
            TrupPotepionego? best = null; var bt = double.PositiveInfinity;
            foreach (var t in p.trupy)
            {
                if (t.porcje <= 0 || zajete.Contains(t.id) || t.x < ludXa(sim) || t.x > ludXb(sim) || Math.Abs(t.x - wyjscie) > najdalej) continue;
                var t0 = doLinyTikow + wGore;
                // (teren tarasu) czas drogi po grzęzawiskach, głazach i ciałach, nie po prostej
                double tTam = TerenTarasu.czas(sim, wyjscie, t.x, v), tWroc = TerenTarasu.czas(sim, t.x, wyjscie, v * NIESIE_WOLNIEJ);
                var na = Math.Max(t0 + tTam, t.lezyOd - sim.tick);
                var t1 = na + BIERZE_TIKOW + tWroc;
                if (sim.tick + t1 >= t.@do) continue;
                double ludX(double s) => s < t0 + tTam ? TerenTarasu.poCzasie(sim, wyjscie, t.x, v, Math.Max(0, s - t0))
                    : s < na + BIERZE_TIKOW ? t.x
                    : TerenTarasu.poCzasie(sim, t.x, wyjscie, v * NIESIE_WOLNIEJ, s - na - BIERZE_TIKOW);
                if (!bezpiecznie(sim, p, t0, t1, ludX, odstep)) continue;
                if (t1 < bt) { bt = t1; best = t; }
            }
            return best;
        }

        /// <summary>Porcji na głowę, poniżej których idą po trupy: więcej, gdy zbliża się walka (zapas na czas bez Cerbera na tarasie).</summary>
        public static double naGlowe(Sim sim)
        {
            var s = sim.lud.pomnik;
            var przedWalka = s != null && (s.faza != "stoi" || s.stan >= Nastawy.NastawyPomnik.POMNIK.stany.Length);
            return PORCJI_NA_GLOWE + (przedWalka ? NA_WALKE : 0);
        }

        /// <summary>
        /// Czy trzeba iść po trupy: porcji w krypcie (z niesionymi i tymi, po które już idą) mniej niż naGlowe na głowę. Gdy Cerbera
        /// nie ma na tarasie (zszedł do walki), zbierają wszystko, co tam leży — nic im nie grozi.
        /// </summary>
        public static bool trzebaTrupow(Sim sim) => !Krag.cerberNaTarasie(sim) || porcjiZDrogi(sim) < zywychLudu(sim) * naGlowe(sim)
            // (6.12) kółko „zdobądź mięso”: zleconych trupów więcej, niż jest teraz wypraw
            || Mieso.zlecenia(sim) > naWyprawie(sim);

        /// <summary>
        /// Jedzenie w krypcie i w drodze (niesione trupy i te, po które idą, trupy w rzeźni, niesione mięso i małe zapasy) —
        /// (6.12) liczone w porcjach jabłek: porcja mięsa syci Mieso.SYCI razy bardziej.
        /// </summary>
        public static double porcjiZDrogi(Sim sim)
        {
            var S = Mieso.SYCI;
            double n = 0;
            foreach (var wd in Wiadro.wiadra(sim)) if (wd.faza != "odjezdza") n += wd.porcje + Mieso.miesaW(wd) * (S - 1);
            foreach (var t in Mieso.trupyWKrypcie(sim)) n += t.mieso * S;
            foreach (var c in sim.creatures)
            {
                if (c.dead) continue;
                if (c.niesieTrup is double nt) n += nt * S;
                else if (idziePoTrupa(c) && trup(sim, c.trupCel) is { } t) n += t.porcje * S;
                // (11.12, łąka) idzie po owcę
                else if (c.owcaCel != null && c.job == Job.TRUP && Owce.owca(sim, c.owcaCel) is { } ow) n += Owce.miesa(ow) * S;
                if (c.niesieMieso is double nm) n += nm * S;
                if (c.tobolek is double tb) n += tb + (c.tobolekMieso ?? 0) * (S - 1);
            }
            return n;
        }

        /// <summary>Ilu jest teraz na wyprawie po trupa (idzie do liny, na linie, na tarasie, znosi trupa).</summary>
        public static int naWyprawie(Sim sim)
        {
            var n = 0;
            foreach (var c in sim.creatures) if (!c.dead && (idziePoTrupa(c) || c.poTrupa != null || c.niesieTrup != null)) n++;
            return n;
        }

        /// <summary>Idzie do liny po wybranego trupa albo już jest na wyprawie.</summary>
        static bool idziePoTrupa(Creature c) => (c.trupCel != null || c.owcaCel != null) && (c.job == Job.TRUP || c.poTrupa != null);

        /// <summary>
        /// Najwyżej tylu naraz: jedna wyprawa, gdy w krypcie jeszcze coś jest; dwie, gdy brakuje ponad 40%; trzy, gdy
        /// Cerbera nie ma na tarasie.
        /// </summary>
        public static int wyprawNaRaz(Sim sim) => !Krag.cerberNaTarasie(sim) ? 3 : porcjiZDrogi(sim) < zywychLudu(sim) * naGlowe(sim) * 0.6 ? 2
            // (6.12) zleconych kilka trupów naraz — idą najwyżej dwaj
            : Mieso.zlecenia(sim) >= 2 ? 2 : 1;

        // ───────────────────────────── wyprawa: ruch po linie i po tarasie

        /// <summary>Pod liną — zaczyna się wspinać.</summary>
        public static void zacznijWspinaczke(Sim sim, Creature c)
        {
            var (lx, _) = stopaLiny(sim);
            c.poTrupa = "w_gore"; c.poTrupaOd = sim.tick;
            c.x = lx + 0.5; c.droga = null; c.vy = 0;
            c.zamiar = "wspina się po linie na taras kręgu — po trupa potępionego"; c.zamiarDo = sim.tick + 600;
        }

        static void faza(Sim sim, Creature c, string f) { c.poTrupa = f; c.poTrupaOd = sim.tick; }

        /// <summary>Krok w poziomie po tarasie: true — doszedł.</summary>
        static bool poTarasie(Sim sim, Creature c, double x, double v)
        {
            c.y = World.SURFACE_Y - 1;
            x = Math.Max(ludXa(sim), Math.Min(ludXb(sim), x));
            // (teren tarasu) brnie w grzęzawisku, wspina się po głazach, przełazi po ciałach
            v *= TerenTarasu.mnoznik(sim, c.x);
            var dx = x - c.x;
            if (Math.Abs(dx) > 0.02) c.face = dx > 0 ? 1 : -1;
            if (Math.Abs(dx) <= v) { c.x = x; return true; }
            c.x += Math.Sign(dx) * v;
            return false;
        }

        /// <summary>Cerber blisko i idzie w tę stronę (albo goni) — trzeba zawracać.</summary>
        static bool zagrozenie(Sim sim, PowierzchniaKregu p, Creature c)
        {
            if (!Krag.cerberNaTarasie(sim)) return false;
            var d = c.x - p.x;
            if (Math.Abs(d) >= ALARM) return false;
            if (p.faza == "goni" || p.faza == "zre") return true;
            if (p.faza == "szarpie") return Math.Abs(d) < BLISKO_PRZY_ZERZE + 3;
            return Math.Sign(p.cel - p.x) == Math.Sign(d) || Math.Abs(d) < WZROK + 1;
        }

        /// <summary>Trup rzucony na taras w ucieczce — leży, póki się nie rozłoży; ktoś może po niego wrócić.</summary>
        static void rzucTrupa(Sim sim, Creature c)
        {
            var p = powierzchnia(sim);
            if (c.niesieTrup is double n && n > 0)
                p.trupy.Add(new TrupPotepionego
                {
                    id = ++p.nr, k = p.k * 1000 + p.nr, wariant = c.trupWariant ?? 0, x = c.x, zwrot = c.face >= 0 ? 1 : -1, porcje = n,
                    od = sim.tick, zabite = sim.tick, lezyOd = sim.tick, @do = sim.tick + TRUP_LEZY * 0.5,
                });
            c.niesieTrup = null; c.trupWariant = null;
            sim.efekt(c.x, c.y - 1, "mysl", "rzuca trupa i ucieka!");
        }

        /// <summary>
        /// Odcięty od szybu i głodny: idzie do najbliższego trupa po swojej stronie Cerbera (nie bliżej Cerbera niż sam jest)
        /// i je z niego w błocie, jak żarłocy tego kręgu. False — nie ma takiego trupa.
        /// </summary>
        static bool jedzNaTarasie(Sim sim, PowierzchniaKregu p, Creature c, double v)
        {
            TrupPotepionego? best = null; var bd = JE_NA_TARASIE_DO;
            var odCerbera = Math.Abs(c.x - p.x);
            foreach (var t in p.trupy)
            {
                if (t.porcje <= 0 || sim.tick < t.lezyOd || Math.Abs(t.x - p.x) < Math.Min(odCerbera, ALARM)) continue;
                var d = Math.Abs(t.x - c.x);
                if (d < bd) { bd = d; best = t; }
            }
            if (best == null) return false;
            if (!poTarasie(sim, c, best.x, v)) { c.zamiar = "odcięty od szybu i głodny — idzie do trupa w błocie"; c.zamiarDo = sim.tick + 120; return true; }
            c.zamiar = "odcięty od szybu — gryzie trupa potępionego w błocie"; c.zamiarDo = sim.tick + 120;
            if ((sim.tick + c.id) % Nastawy.NastawyWiadro.WIADRO.jedzenieCo == 0 && best.porcje > 0)
            {
                // (7.12) kęs — tyle, ile racja
                var ile = Math.Min(best.porcje, Racje.kes(sim));
                best.porcje -= ile; sim.meals++;
                c.hunger = Math.Max(0, c.hunger - Racje.syci(sim, ile, true));
                Obled.ZjadlTrupa(sim, c, ile, true);
                c.hp = Math.Min(Lud.maxHp(sim, c), c.hp + STWORZENIA.kesLeczy * Racje.leczenie(sim));
                sim.spark(c.x, c.y + 0.6, "spore");
            }
            return true;
        }

        /// <summary>Kto niesie trupa i słabnie z głodu, odgryza z niego porcję.</summary>
        public static void jeZNiesionego(Sim sim, Creature c)
        {
            if (!(c.niesieTrup is double n) || n <= 0 || c.hunger <= LUD.zjadaNiesione) return;
            // (7.12) kęs — tyle, ile racja
            var ile = Math.Min(n, Racje.kes(sim));
            c.niesieTrup = n - ile; sim.meals++;
            c.hunger = Math.Max(0, c.hunger - Racje.syci(sim, ile, true));
            Obled.ZjadlTrupa(sim, c, ile, true);
            c.hp = Math.Min(Lud.maxHp(sim, c), c.hp + STWORZENIA.kesLeczy * Racje.leczenie(sim));
            if (c.niesieTrup <= 0) { c.niesieTrup = null; c.trupWariant = null; }
        }

        /// <summary>
        /// Ruch wyprawy po trupa poza zwykłą fizyką (z Stworzenia.krokStworzenia, jak krokNaLinie): po linie w pionie, po
        /// tarasie w poziomie. True — ten tik zajęła wyprawa; false — zszedł do krypty i chodzi już jak zwykle.
        /// </summary>
        public static bool krokWyprawy(Sim sim, Creature c)
        {
            var f = c.poTrupa;
            if (f == null) return false;
            if (!Aktywne(sim)) { c.poTrupa = null; return false; }
            var p = powierzchnia(sim);
            var (lx, ly) = stopaLiny(sim);
            var sx = lx + 0.5;
            var v = CzasDoJedzenia.szybkosc(sim, c);
            var zTrupem = c.niesieTrup is double nt && nt > 0;
            var vTaras = zTrupem ? v * NIESIE_WOLNIEJ : v;
            c.vy = 0; c.droga = null;
            jeZNiesionego(sim, c);
            var od = sim.tick - (c.poTrupaOd ?? sim.tick);
            switch (f)
            {
                case "w_gore":
                {
                    c.x += Math.Max(-0.06, Math.Min(0.06, sx - c.x));
                    c.wspina = sim.tick;
                    var cel = trup(sim, c.trupCel);
                    // pod wylotem: Cerber blisko — wisi na linie i czeka; za długo albo trupa już nie ma — schodzi
                    if (cel == null || od > CZEKA_W_SZYBIE + 1200) { c.trupCel = null; faza(sim, c, "w_dol"); return true; }
                    if (c.y <= World.SURFACE_Y + 1.2 && Krag.cerberNaTarasie(sim) && (Math.Abs(p.x - sx) < ALARM + 4 || Math.Abs(p.x - cel.x) < ALARM || p.faza == "goni"))
                    {
                        c.zamiar = "wisi na linie pod wylotem szybu — czeka, aż Cerber odejdzie"; c.zamiarDo = sim.tick + 120;
                        return true;
                    }
                    c.y -= v * STWORZENIA.wspinanie;
                    if (c.y <= World.SURFACE_Y - 1)
                    {
                        c.y = World.SURFACE_Y - 1; c.x = sx;
                        faza(sim, c, "idzie");
                        c.zamiar = "wyszedł na taras kręgu — idzie po trupa potępionego"; c.zamiarDo = sim.tick + 600;
                    }
                    return true;
                }
                case "idzie":
                case "bierze":
                {
                    var cel = trup(sim, c.trupCel);
                    if (cel == null || cel.porcje <= 0 || zagrozenie(sim, p, c))
                    {
                        if (cel != null && zagrozenie(sim, p, c)) sim.efekt(c.x, c.y - 1, "mysl", "Cerber! z powrotem do szybu");
                        c.trupCel = null; faza(sim, c, "wraca");
                        return true;
                    }
                    if (f == "idzie")
                    {
                        // trup jeszcze w paszczach (Cerber kończy szarpać) — czeka z dala
                        var docel = sim.tick < cel.lezyOd ? cel.x + Math.Sign(sx - cel.x) * 4 : cel.x;
                        if (poTarasie(sim, c, docel, vTaras) && sim.tick >= cel.lezyOd && Math.Abs(c.x - cel.x) < 0.1)
                        {
                            faza(sim, c, "bierze");
                            c.zamiar = "zarzuca na plecy trupa potępionego"; c.zamiarDo = sim.tick + BIERZE_TIKOW;
                        }
                        return true;
                    }
                    c.y = World.SURFACE_Y - 1;
                    if (od >= BIERZE_TIKOW)
                    {
                        p.trupy.Remove(cel);
                        c.niesieTrup = cel.porcje; c.trupWariant = cel.wariant; c.trupCel = null;
                        faza(sim, c, "wraca");
                        c.zamiar = "niesie na plecach trupa potępionego do szybu"; c.zamiarDo = sim.tick + 900;
                    }
                    return true;
                }
                case "wraca":
                {
                    var d = c.x - p.x;
                    var goniMnie = p.faza == "goni" && p.ofiara == c.id;
                    if (goniMnie) c.fear = Math.Max(c.fear, 0.9);
                    if (zTrupem && goniMnie && Math.Abs(d) < RZUCA) { rzucTrupa(sim, c); vTaras = v; }
                    // Cerber stoi między nim a liną — ucieka od szybu i czeka, aż ten przejdzie
                    // (Cerber, który odpuścił pościg, przez chwilę nikogo nie wypatruje — wtedy przemyka obok niego)
                    var miedzy = Krag.cerberNaTarasie(sim) && sim.tick >= p.spokojDo && Math.Sign(sx - c.x) == Math.Sign(p.x - c.x) && Math.Abs(p.x - c.x) < Math.Abs(sx - c.x) + PASZCZA + 1;
                    // odcięty i głodny — gryzie trupa w błocie (po swojej stronie Cerbera), zamiast umierać z głodu na tarasie
                    if (miedzy && !zTrupem && c.hunger > LUD.glodSam && jedzNaTarasie(sim, p, c, vTaras)) return true;
                    // ucieka tylko, gdy Cerber idzie na niego (goni, zbliża się, szarpie tuż obok); stojący dalej — czeka w błocie
                    var naMnie = p.faza == "goni" || (p.faza == "idzie" && Math.Sign(p.cel - p.x) == Math.Sign(d) && Math.Abs(p.cel - p.x) > 0.5)
                        || (p.faza == "szarpie" && Math.Abs(d) < BLISKO_PRZY_ZERZE + 3);
                    if (miedzy && naMnie && Math.Abs(d) < ALARM + 2)
                    {
                        poTarasie(sim, c, c.x + Math.Sign(d) * 10, vTaras);
                        c.zamiar = "Cerber odciął mu drogę do szybu — ucieka po tarasie"; c.zamiarDo = sim.tick + 120;
                        return true;
                    }
                    if (miedzy && Math.Abs(d) < ALARM + 8)
                    {
                        c.y = World.SURFACE_Y - 1;
                        c.zamiar = "przypadł do błota — czeka, aż Cerber przejdzie"; c.zamiarDo = sim.tick + 120;
                        return true;
                    }
                    if (poTarasie(sim, c, sx, vTaras))
                    {
                        faza(sim, c, "w_dol");
                        c.zamiar = zTrupem ? "schodzi po linie z trupem potępionego na plecach" : "schodzi po linie do krypty"; c.zamiarDo = sim.tick + 600;
                    }
                    return true;
                }
                default: // w_dol
                {
                    c.x += Math.Max(-0.06, Math.Min(0.06, sx - c.x));
                    c.wspina = sim.tick;
                    c.y += v * STWORZENIA.schodzenie;
                    if (c.y >= ly)
                    {
                        c.y = ly; c.x = sx;
                        c.poTrupa = null; c.poTrupaOd = null; c.trupCel = null;
                        c.fear = Math.Min(c.fear, 0.3);
                        c.jt = 0;
                        return false;
                    }
                    return true;
                }
            }
        }

        // ───────────────────────────── w krypcie
        // (6.12) zniesiony trup nie leży już w krypcie jak wiadro — kładzie się go w rzeźni i ćwiartuje (Symulacja/Mieso.cs)
    }
}
