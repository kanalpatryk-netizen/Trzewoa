// (Krąg ze zmianami, 6.12 — prośba użytkownika) MIĘSO I RZEŹNIA W KRYPCIE:
//   „co do brania ludzi z góry na pożywienie — to ma być pełna animacja tego, jak bierze się go na dół, kładzie na ziemi
//    i przyrządza. Po przygotowaniu człowieka do zjedzenia nie ma się powiększać liczba jabłek w workach, tylko w workach
//    ma się pojawiać mięso, które syci bardziej. Jeden człowiek ma dawać 16 pożywienia. I daj też komendę (jako kółko na
//    dole na lewo od książki), która nakazuje zdobyć mięso.” Potem: „gdy nie ma już jabłek, ikonka jedzenia w księdze też
//    ma się zmienić na mięso”.
//
// 1. Grabarz znosi trupa po linie (Zapasy.krokWyprawy), idzie z nim do rzeźni w krypcie (kolumny na prawo od liny) i tam
//    KŁADZIE go na ziemi (T_KLADZIE — zdejmuje z pleców), potem klęczy przy nim i ĆWIARTUJE (T_CWIARTUJE, z szybkością
//    kopania — obłąkany wolniej; co chwilę bryzga krew, trup na rysunku ubywa, przybywa kawałków mięsa), na koniec NIESIE
//    MIĘSO do worka i WKŁADA je (T_WKLADA). Trup leży na ziemi jako TrupWKrypcie (PowierzchniaKregu.rzeznia).
// 2. Mięso trafia do worków (WiadroJedzenia „worek” z polem `mieso`): do worka, w którym nie ma już jabłek i jest miejsce
//    (W_WORKU), a gdy takiego nie ma — obok stawia się nowy worek. Z człowieka jest Z_CZLOWIEKA porcji (połknięty w całości
//    — nic). Porcja mięsa syci SYCI razy bardziej niż jabłko; kto je zje, dostaje obłędu (Obled.ZjadlTrupa).
// 3. Jedząc z pojemnika, bierze się najpierw jabłka, potem mięso (Wiadro.zrodlaJedzenia liczy, ile wzięto mięsa).
// 4. Odejść od ćwiartowania może (rozkaz, napad) — trup leży dalej, a przyrządzi go ten, kto pierwszy będzie wolny.
//    Głodny rzeźnik nie odchodzi: odgryza z trupa na surowo i ćwiartuje dalej. Trup w rzeźni jest też źródłem jedzenia
//    (Wiadro.zrodlaJedzenia) — głodni gryzą go na surowo, choćby nie był poćwiartowany (inaczej lud umierał z głodu obok
//    trupa, którego nikt nie miał siły przyrządzić).
// 5. ZLECENIA: kółko „mięso” obok księgi zleca wyprawę po trupa, choćby zapasów było dość (najwyżej ZLECEN_NAJWIECEJ naraz);
//    zlecenie spada, gdy trup leży w rzeźni.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyStworzenia;
using static Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Trup potępionego położony na ziemi w rzeźni w krypcie — czeka na poćwiartowanie.</summary>
    public sealed class TrupWKrypcie
    {
        public double id;
        /// <summary>Kafel, na którym leży (pod nim podłoga), zwrot i jak zginął (Zapasy.porcjiTrupa, rysunek).</summary>
        public double x, y, zwrot = 1, wariant;
        /// <summary>Ile porcji mięsa z niego będzie (zjedzone na surowo — ubywa).</summary>
        public double mieso;
        /// <summary>Poćwiartowany w tej części (0…1).</summary>
        public double postep;
        /// <summary>Kto teraz przy nim klęczy (null — leży i czeka).</summary>
        public double? kto;
        /// <summary>Kiedy go położono.</summary>
        public double od;
    }

    public static class Mieso
    {
        /// <summary>Tyle porcji mięsa daje jeden człowiek (użytkownik: „jeden człowiek ma dawać 16 pożywienia”).</summary>
        public const double Z_CZLOWIEKA = 16;
        /// <summary>Porcja mięsa syci tyle razy bardziej niż jabłko.</summary>
        public const double SYCI = 1.6;
        /// <summary>Tyle porcji mięsa mieści worek.</summary>
        public const double W_WORKU = 16;
        /// <summary>Zdejmuje trupa z pleców i kładzie go na ziemi; ćwiartuje (przy zwykłej szybkości kopania); wkłada mięso do worka (tiki).</summary>
        public const double T_KLADZIE = 150, T_CWIARTUJE = 1800, T_WKLADA = 120;
        /// <summary>Co tyle tików ćwiartowania bryzga krew.</summary>
        public const double KREW_CO = 45;
        /// <summary>Najwięcej zleceń „zdobądź mięso” naraz.</summary>
        public const double ZLECEN_NAJWIECEJ = 3;
        /// <summary>Gdzie stawia się nowy worek na mięso: kolumny względem środka krypty (obok worków i wiader z jabłkami).</summary>
        static readonly double[] KOLUMNY_WORKOW = { -15, -16, -5, -4, -17, -18, -3, -19, -20 };

        // ───────────────────────────── ile czego

        /// <summary>Ile porcji mięsa jest w pojemniku (stary trup leżący w krypcie — cały jest mięsem).</summary>
        public static double miesaW(WiadroJedzenia wd) => wd.zapas == "trup" ? Math.Max(0, wd.porcje) : Math.Min(Math.Max(0, wd.porcje), Math.Max(0, wd.mieso ?? 0));
        /// <summary>Ile porcji jabłek jest w pojemniku.</summary>
        public static double jablekW(WiadroJedzenia wd) => Math.Max(0, wd.porcje) - miesaW(wd);

        /// <summary>Jabłka we wszystkich zapasach (krypta i małe zapasy na ziemi).</summary>
        public static double jablek(Sim sim)
        {
            double n = 0;
            foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) n += jablekW(wd);
            return n;
        }

        /// <summary>Mięso we wszystkich zapasach (krypta i małe zapasy na ziemi).</summary>
        public static double miesa(Sim sim)
        {
            double n = 0;
            foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) n += miesaW(wd);
            return n;
        }

        /// <summary>Jabłek już nie ma, a jedzenie jest (albo było) — księga pokazuje mięso zamiast jabłka.</summary>
        public static bool tylkoMieso(Sim sim) => Zapasy.Aktywne(sim) && jablek(sim) <= 0;

        /// <summary>(11.12) Co leży w rzeźni i co się niesie na plecach (biernik): w kręgu trup potępionego, na łące — owca.</summary>
        public static string trupa(Sim sim) => sim.laka ? "owcę" : "trupa potępionego";

        /// <summary>(11.12) Zdejmuje to z pleców i kładzie na ziemi — w kręgu trupa, na łące owcę.</summary>
        public static string kladzie(Sim sim) => sim.laka ? "zdejmuje owcę z pleców i kładzie ją na ziemi" : "zdejmuje z pleców trupa potępionego i kładzie go na ziemi";

        /// <summary>O ile porcja zmniejsza głód.</summary>
        public static double posilek(bool mieso) => LUD.posilek * (mieso ? SYCI : 1);

        // ───────────────────────────── rzeźnia

        public static List<TrupWKrypcie> trupyWKrypcie(Sim sim) => sim.lud.krag?.powierzchnia?.rzeznia ?? new List<TrupWKrypcie>();

        public static TrupWKrypcie? trupWKrypcie(Sim sim, double? id)
        {
            if (id == null) return null;
            foreach (var t in trupyWKrypcie(sim)) if (t.id == id) return t;
            return null;
        }

        /// <summary>Rzeźnia: kolumna na prawo od liny (Zapasy.NA_TRUPY), na której nic nie leży — najbliżej liny.</summary>
        public static (double x, double y) miejsceRzezni(Sim sim)
        {
            var w = sim.world;
            var cx = w.salaStart.x; var y = w.salaStart.y;
            var best = (x: cx + Zapasy.NA_TRUPY[0], y); var bn = int.MaxValue;
            foreach (var dx in Zapasy.NA_TRUPY)
            {
                var x = cx + dx;
                if (!w.passable(x, y) || w.passable(x, y + 1)) continue;
                var n = 0;
                foreach (var t in trupyWKrypcie(sim)) if (Math.Abs(t.x - x) < 1.5) n++;
                foreach (var o in sim.creatures) if (!o.dead && o.niesieTrup != null && o.rzeznia == "kladzie" && Math.Abs(Math.Floor(o.x) - x) < 1.5) n++;
                if (n < bn) { bn = n; best = (x, y); }
            }
            return best;
        }

        /// <summary>Doszedł z trupem do rzeźni — zdejmuje go z pleców (Stworzenia.doRzeznia kończy to po T_KLADZIE).</summary>
        public static void zacznijKlasc(Sim sim, Creature c)
        {
            c.rzeznia = "kladzie"; c.rzezniaOd = sim.tick;
            c.droga = null;
            c.job = Job.TRUP; c.jt = T_KLADZIE + 600; c.zamiarDo = sim.tick + c.jt;
            c.zamiar = kladzie(sim);
        }

        /// <summary>Trup na ziemi przed tym, kto go niósł — od teraz go ćwiartuje.</summary>
        public static TrupWKrypcie? polozTrupa(Sim sim, Creature c)
        {
            if (!(c.niesieTrup is double n) || n <= 0) { c.niesieTrup = null; c.trupWariant = null; c.rzeznia = null; return null; }
            var w = sim.world;
            var p = Zapasy.powierzchnia(sim);
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            if (!w.passable(cx, cy)) { cx = c.jx; cy = c.jy; }
            // przed sobą, gdy tam równo — inaczej pod nogami
            var kier = c.face >= 0 ? 1 : -1;
            var x = cx + kier;
            if (!(w.passable(x, cy) && !w.passable(x, cy + 1))) x = cx;
            var y = cy;
            while (y + 1 < w.h && w.passable(x, y + 1)) y++;
            var t = new TrupWKrypcie { id = ++p.nr, x = x, y = y, zwrot = -kier, wariant = c.trupWariant ?? 0, mieso = n, od = sim.tick, kto = c.id };
            (p.rzeznia ??= new List<TrupWKrypcie>()).Add(t);
            p.zniesionych++;
            if ((p.zlecenia ?? 0) > 0) p.zlecenia = p.zlecenia - 1;
            c.niesieTrup = null; c.trupWariant = null;
            c.rzeznia = "cwiartuje"; c.rzezniaOd = sim.tick; c.rzezniaTrup = t.id;
            sim.spark(x + 0.5, y + 0.8, "dust");
            if (sim.laka)
                sim.gdzie(x, y).log($"Owca leży w rzeźni obozu — będzie z niej {Tobolki.porcjiSlowo(n)} baraniny.", "swiat", "trup-zniesiony",
                    k => $"Do rzeźni trafiło już {JS.S(k)} owiec.");
            else
                sim.gdzie(x, y).log($"Zniesiono do krypty trupa potępionego — położony w rzeźni, będzie z niego {Tobolki.porcjiSlowo(n)} mięsa.", "swiat", "trup-zniesiony",
                    k => $"Zniesiono do krypty już {JS.S(k)} trupów potępionych.");
            return t;
        }

        /// <summary>Poćwiartowany: mięso na ręce, trup znika — niesie mięso do worka.</summary>
        public static void skonczCwiartowanie(Sim sim, Creature c, TrupWKrypcie t)
        {
            var p = Zapasy.powierzchnia(sim);
            p.rzeznia?.Remove(t);
            for (var i = 0; i < 3; i++) sim.spark(t.x + 0.5, t.y + 0.7, "hit");
            if (t.mieso <= 0) { koniec(c); return; }
            c.niesieMieso = t.mieso;
            c.rzeznia = "doWorka"; c.rzezniaOd = sim.tick; c.rzezniaTrup = null;
            c.rzezniaWorek = workNaMieso(sim, c)?.id;
            c.droga = null;
            c.zamiar = "niesie mięso do worka"; c.zamiarDo = sim.tick + 900; c.jt = 900;
        }

        /// <summary>Mięso w worku — ile się zmieściło; reszta (gdy worek pełny) idzie do następnego.</summary>
        public static void wlozDoWorka(Sim sim, Creature c, WiadroJedzenia wd)
        {
            var n = c.niesieMieso ?? 0;
            var miejsce = jablekW(wd) > 0 ? 0 : Math.Max(0, W_WORKU - miesaW(wd));
            var k = Math.Min(n, miejsce);
            if (k > 0)
            {
                wd.mieso = miesaW(wd) + k;
                wd.porcje = Math.Max(0, wd.porcje) + k;
                wd.pelne = Math.Max(wd.pelne, W_WORKU);
                sim.spark(wd.x + 0.5, wd.cel + 0.3, "hit");
            }
            var zostalo = n - k;
            if (zostalo > 0)
            {
                c.niesieMieso = zostalo;
                c.rzeznia = "doWorka"; c.rzezniaOd = sim.tick;
                c.rzezniaWorek = workNaMieso(sim, c)?.id;
                return;
            }
            if (sim.laka)
                sim.gdzie(wd.x, wd.cel).log($"W worku w obozie przybyło baraniny ({Tobolki.porcjiSlowo(n)}).", "swiat", "mieso-w-worku",
                    k2 => $"Do worków trafiła już baranina z {JS.S(k2)} owiec.");
            else
                sim.gdzie(wd.x, wd.cel).log($"W worku w krypcie przybyło mięsa ({Tobolki.porcjiSlowo(n)}). Żarłocy jedzą żarłoków.", "swiat", "mieso-w-worku",
                    k2 => $"Do worków trafiło już mięso z {JS.S(k2)} potępionych.");
            koniec(c);
        }

        /// <summary>Koniec pracy w rzeźni — planer weźmie następne zajęcie od razu.</summary>
        static void koniec(Creature c)
        {
            c.rzeznia = null; c.rzezniaOd = null; c.rzezniaTrup = null; c.rzezniaWorek = null; c.niesieMieso = null;
            c.czynnosc = null; c.jt = 0;
        }

        /// <summary>
        /// Odchodzi od ćwiartowania (głód, rozkaz, napad): trup leży dalej i czeka; kto kładł trupa — kładzie go od razu.
        /// Mięso na rękach niesie dalej (do worka — planer tego pilnuje).
        /// </summary>
        public static void porzuc(Sim sim, Creature c)
        {
            if (c.rzeznia == "kladzie" && c.niesieTrup != null) polozTrupa(sim, c);
            if (c.rzeznia == "cwiartuje")
            {
                var t = trupWKrypcie(sim, c.rzezniaTrup);
                if (t != null && t.kto == c.id) t.kto = null;
                c.rzeznia = null; c.rzezniaOd = null; c.rzezniaTrup = null; c.czynnosc = null;
            }
        }

        /// <summary>Trup w rzeźni, którego nikt teraz nie ćwiartuje (najbliższy w linii prostej).</summary>
        public static TrupWKrypcie? wolnyTrup(Sim sim, Creature c)
        {
            TrupWKrypcie? best = null; var bd = double.PositiveInfinity;
            foreach (var t in trupyWKrypcie(sim))
            {
                if (t.kto is double k && sim.creatureById(k) is { } o && !o.dead && o.rzeznia == "cwiartuje" && o.rzezniaTrup == t.id) continue;
                var d = JS.Hypot(t.x - c.x, t.y - c.y);
                if (d < bd) { bd = d; best = t; }
            }
            return best;
        }

        /// <summary>
        /// Worek na mięso: najpełniejszy z tych, w których nie ma już jabłek i jest miejsce; gdy takiego nie ma — nowy worek
        /// obok pozostałych (a gdy tam ciasno — tam, gdzie stoi niosący).
        /// </summary>
        public static WiadroJedzenia? workNaMieso(Sim sim, Creature? c)
        {
            WiadroJedzenia? best = null; double bm = -1;
            foreach (var wd in Wiadro.wiadra(sim))
            {
                if (wd.zapas != "worek" || wd.faza != "stoi" || jablekW(wd) > 0) continue;
                var m = miesaW(wd);
                if (m >= W_WORKU) continue;
                if (m > bm) { bm = m; best = wd; }
            }
            if (best != null) return best;
            var w = sim.world;
            var cx = w.salaStart.x; var y = w.salaStart.y;
            foreach (var dx in KOLUMNY_WORKOW)
            {
                var x = cx + dx;
                if (!w.inb(x, y) || !w.passable(x, y) || w.passable(x, y + 1)) continue;
                if (Wiadro.wiadra(sim).Any(q => q.zapas != null && Math.Abs(q.x - x) < 0.5)) continue;
                return nowyWorek(sim, x, y);
            }
            if (c == null) return null;
            return nowyWorek(sim, Math.Floor(c.x), Math.Floor(c.y));
        }

        static WiadroJedzenia nowyWorek(Sim sim, double x, double y)
        {
            var wd = Wiadro.dodajZapas(sim, x, y, "worek", 0);
            wd.pelne = W_WORKU; wd.mieso = 0;
            return wd;
        }

        // ───────────────────────────── zlecenia „zdobądź mięso”

        /// <summary>Ile zleceń „zdobądź mięso” czeka (trupów, które mają jeszcze zejść do krypty).</summary>
        public static double zlecenia(Sim sim) => sim.lud.krag?.powierzchnia?.zlecenia ?? 0;

        /// <summary>Kółko „mięso”: jeszcze jedna wyprawa po trupa. Zwraca napis dla gracza.</summary>
        public static string zlecMieso(Sim sim)
        {
            if (!Zapasy.Aktywne(sim)) return "Tu nie ma po co wychodzić na taras.";
            var p = Zapasy.powierzchnia(sim);
            var n = p.zlecenia ?? 0;
            if (sim.laka)
            {
                // (11.12) łąka: po owcę z zagrody
                if (n >= ZLECEN_NAJWIECEJ) return $"Już zlecone: {JS.S(n)} owce — więcej naraz nie pójdą.";
                p.zlecenia = n + 1;
                sim.log(n == 0 ? "Rozkaz: zdobyć mięso — grabarz przyniesie owcę." : $"Rozkaz: zdobyć mięso — zleconych owiec: {JS.S(n + 1)}.", "swiat");
                return n == 0 ? (Owce.zywych(sim) == 0 ? "Grabarz pójdzie po owcę — ale na łące nie ma już owiec." : "Grabarz pójdzie po owcę — do zagrody wejdzie tylko przez otwartą bramę.")
                    : $"Zleconych owiec: {JS.S(n + 1)}.";
            }
            if (n >= ZLECEN_NAJWIECEJ) return $"Już zlecone: {JS.S(n)} trupy — więcej naraz nie pójdą.";
            p.zlecenia = n + 1;
            sim.log(n == 0 ? "Rozkaz: zdobyć mięso — grabarz wyjdzie na taras po trupa potępionego." : $"Rozkaz: zdobyć mięso — zleconych trupów: {JS.S(n + 1)}.", "swiat");
            return n == 0 ? "Grabarz wyjdzie na taras po trupa — gdy Cerber będzie dość daleko." : $"Zleconych trupów: {JS.S(n + 1)}.";
        }

        /// <summary>Prawy klik w kółko: zlecenia odwołane (kto już poszedł, wraca z trupem albo bez).</summary>
        public static void odwolajZlecenia(Sim sim)
        {
            var p = sim.lud.krag?.powierzchnia;
            if (p != null) p.zlecenia = null;
        }
    }

    public static partial class Stworzenia
    {
        /// <summary>
        /// Rzeźnia (Job.TRUP z Creature.rzeznia): kładzie trupa, ćwiartuje go klęcząc przy nim, niesie mięso do worka
        /// i wkłada. Ruch po krypcie — zwykłym chodem.
        /// </summary>
        static void doRzeznia(Sim sim, Creature c)
        {
            var od = sim.tick - (c.rzezniaOd ?? sim.tick);
            c.czynnosc = null;
            switch (c.rzeznia)
            {
                case "kladzie":
                {
                    c.droga = null;
                    trzymajSieNaMiejscu(sim, c);
                    c.zamiar = Mieso.kladzie(sim);
                    if (od >= Mieso.T_KLADZIE) Mieso.polozTrupa(sim, c);
                    return;
                }
                case "cwiartuje":
                {
                    var t = Mieso.trupWKrypcie(sim, c.rzezniaTrup);
                    if (t == null) { c.rzeznia = null; c.rzezniaTrup = null; c.jt = 0; return; }
                    if (Math.Abs(c.x - (t.x + 0.5)) > 1.7 || Math.Abs(Math.Floor(c.y) - t.y) > 1)
                    {
                        c.zamiar = $"idzie poćwiartować {Mieso.trupa(sim)}";
                        idz(sim, c, t.x, t.y, false);
                        return;
                    }
                    t.kto = c.id;
                    c.droga = null;
                    c.face = t.x + 0.5 >= c.x ? 1 : -1;
                    c.czynnosc = "buduje";
                    var tempo = mnoznik(sim, c, "kopanie");
                    t.postep = Math.Min(1, t.postep + tempo / Mieso.T_CWIARTUJE);
                    c.zamiar = $"ćwiartuje {Mieso.trupa(sim)} ({JS.S(Math.Floor(t.postep * 100))}%)";
                    c.zamiarDo = sim.tick + 120;
                    if ((sim.tick + c.id) % Mieso.KREW_CO == 0) sim.spark(t.x + 0.5, t.y + 0.7, "hit");
                    // głodny odgryza na surowo z tego, co ćwiartuje (raz na chwilę)
                    if (c.hunger > K.idzieJesc && t.mieso > 0 && (sim.tick + c.id) % Nastawy.NastawyWiadro.WIADRO.jedzenieCo == 0)
                    {
                        // (7.12) kęs — tyle, ile racja
                        var ile = Math.Min(t.mieso, Racje.kes(sim));
                        t.mieso -= ile; sim.meals++;
                        c.hunger = Math.Max(0, c.hunger - Racje.syci(sim, ile, true));
                        Obled.ZjadlTrupa(sim, c, ile, true);
                    }
                    if (t.postep >= 1) Mieso.skonczCwiartowanie(sim, c, t);
                    return;
                }
                case "doWorka":
                {
                    var wd = Wiadro.wiadroId(sim, c.rzezniaWorek);
                    if (wd == null || wd.zapas != "worek" || Mieso.jablekW(wd) > 0 || Mieso.miesaW(wd) >= Mieso.W_WORKU)
                    {
                        wd = Mieso.workNaMieso(sim, c);
                        c.rzezniaWorek = wd?.id;
                        if (wd == null) return;
                    }
                    jeZNiesionegoMiesa(sim, c);
                    if (Math.Abs(c.x - (wd.x + 0.5)) < 1.3 && Math.Abs(Math.Floor(c.y) - wd.cel) <= 1)
                    {
                        c.rzeznia = "wklada"; c.rzezniaOd = sim.tick; c.droga = null;
                        return;
                    }
                    c.zamiar = "niesie mięso do worka";
                    idz(sim, c, wd.x, wd.cel, false);
                    return;
                }
                case "wklada":
                {
                    var wd = Wiadro.wiadroId(sim, c.rzezniaWorek);
                    if (wd == null) { c.rzeznia = "doWorka"; c.rzezniaOd = sim.tick; return; }
                    c.droga = null;
                    c.face = wd.x + 0.5 >= c.x ? 1 : -1;
                    c.zamiar = "wkłada mięso do worka";
                    if (od >= Mieso.T_WKLADA) Mieso.wlozDoWorka(sim, c, wd);
                    return;
                }
                default:
                    c.rzeznia = null; c.jt = 0;
                    return;
            }
        }

        /// <summary>Kto niesie mięso i słabnie z głodu, zjada porcję z tego, co niesie.</summary>
        static void jeZNiesionegoMiesa(Sim sim, Creature c)
        {
            if (!(c.niesieMieso is double n) || n <= 0 || c.hunger <= LUD.zjadaNiesione) return;
            // (7.12) kęs — tyle, ile racja
            var ile = Math.Min(n, Racje.kes(sim));
            c.niesieMieso = n - ile; sim.meals++;
            c.hunger = Math.Max(0, c.hunger - Racje.syci(sim, ile, true));
            Obled.ZjadlTrupa(sim, c, ile);
            if (c.niesieMieso <= 0) { c.niesieMieso = null; c.rzeznia = null; c.rzezniaWorek = null; c.jt = 0; }
        }

        /// <summary>
        /// Planer: praca w rzeźni. `nowa` false — ciągnie to, co zaczął (kładzie, ćwiartuje, niesie mięso); głodny odchodzi
        /// od ćwiartowania (trup czeka). `nowa` true — wolny grabarz (gdy grabarzy nie ma — ktokolwiek) bierze się za trupa,
        /// którego nikt nie ćwiartuje. True — zaplanował.
        /// </summary>
        static bool planujRzeznie(Sim sim, Creature c, string rola, bool glodny, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga, PodrozF podroz, bool nowa)
        {
            if (!nowa)
            {
                if (c.rzeznia == null) return false;
                if (!Zapasy.Aktywne(sim)) { c.rzeznia = null; c.niesieMieso = null; return false; }
                // (głodny nie odchodzi od trupa — odgryza z niego na surowo, doRzeznia)
                double tx, ty;
                if (c.rzeznia == "cwiartuje")
                {
                    var t = Mieso.trupWKrypcie(sim, c.rzezniaTrup);
                    if (t == null) { c.rzeznia = null; return false; }
                    tx = t.x; ty = t.y;
                }
                else if (c.rzeznia == "doWorka" || c.rzeznia == "wklada")
                {
                    var wd = Wiadro.wiadroId(sim, c.rzezniaWorek) ?? Mieso.workNaMieso(sim, c);
                    if (wd == null) { c.rzeznia = null; c.niesieMieso = null; return false; }
                    c.rzezniaWorek = wd.id; tx = wd.x; ty = wd.cel;
                }
                else { tx = Math.Floor(c.x); ty = Math.Floor(c.y); }
                var d = Math.Abs(tx - Math.Floor(c.x)) > 1 || Math.Abs(ty - Math.Floor(c.y)) > 1 ? droga((x, y) => Math.Abs(x - tx) <= 1 && Math.Abs(y - ty) <= 1, LUD.dostawaLimit) : null;
                if (d != null) naDroge(d, tx, ty); else { c.jx = tx; c.jy = ty; c.droga = null; }
                zamiar(c.rzeznia == "cwiartuje" ? $"ćwiartuje {Mieso.trupa(sim)}" : c.rzeznia == "kladzie" ? (sim.laka ? "kładzie owcę na ziemi" : "kładzie trupa potępionego na ziemi") : "niesie mięso do worka", Job.TRUP, (d != null ? podroz(d) : 0) + Mieso.T_CWIARTUJE + 600);
                return true;
            }
            if (!Zapasy.Aktywne(sim) || glodny || c.rzeznia != null || c.carry > 0 || c.tobolekStan != null || c.niesieTrup != null || c.poTrupa != null) return false;
            if (c.polecenie != null || c.wyprawa == true || c.job == Job.PIELGRZYM) return false;
            if (Mieso.trupyWKrypcie(sim).Count == 0) return false;
            var role = liczRole(sim);
            if (!(rola == "robotnik" || role.robotnik == 0)) return false;
            var tr = Mieso.wolnyTrup(sim, c);
            if (tr == null) return false;
            var dd = droga((x, y) => Math.Abs(x - tr.x) <= 1 && Math.Abs(y - tr.y) <= 1, LUD.dostawaLimit);
            if (dd == null) return false;
            naDroge(dd, tr.x, tr.y);
            tr.kto = c.id;
            c.rzeznia = "cwiartuje"; c.rzezniaOd = sim.tick; c.rzezniaTrup = tr.id;
            zamiar($"idzie poćwiartować {Mieso.trupa(sim)}", Job.TRUP, podroz(dd) + Mieso.T_CWIARTUJE + 600);
            return true;
        }
    }
}
