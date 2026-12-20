// (17.12, prośba użytkownika) CERBER NA TARASIE W TRZECH WYMIARACH — jaskinia, oko czujności, walka, pył, trzy łby.
//   „po lewej stronie ma być jaskinia, w której jest Cerber, i wyłania się raz na jakiś czas stamtąd jego głowa (…)
//    potępieni mają być głównie obok tej jaskini (…) jeśli nasza postać wyjdzie, Cerber ma zacząć ją gonić dopiero, gdy
//    podejdziemy wystarczająco blisko (ma pojawić się ikonka oka, które coraz bardziej się otwiera; jeśli się otworzy, ma
//    się zrobić czerwone), wtedy Cerber wybiega i atakuje. Nasza postać ma szansę się obronić: jeśli Cerber jest blisko,
//    postać — obojętne jaka — automatycznie (bez ingerencji gracza) ma rzucić mu pył w pysk, przez co na chwilę się go
//    odstraszy. Cerber ma mieć 6000 punktów życia, 1,6 razy większą ochronę i 2,3 raza większy atak. Cała walka ma odbyć
//    się na tarasie; gdy utniemy mu głowę, ma ona się pojawić w lewym górnym rogu ekranu, potem kolejna, a potem ostatnia.”
//
// 1. JASKINIA („jaskinia”): Cerber leży w jaskini w tylnej ścianie tarasu (TarasKregu.jaskiniaX) i się zrasta (ZRASTA, nie
//    ponad próg najbliższego łba). Co T_W_JASKINI_OD…DO tików wychodzi na łowy: idzie do potępionego blisko jaskini
//    („idzie”; 18.12: trzy razy na cztery po stronie liny — KU_LINIE), szarpie go (T_SZARPIE — zostaje trup, jak dotąd)
//    i wraca („wraca”).
// 2. OKO (czujność 0…1): rośnie, gdy ktoś z ludu stoi na tarasie bliżej niż OKO_ZASIEG od Cerbera (w jaskini — od jej
//    wylotu), tym szybciej, im bliżej; kto zarzuca trupa na plecy, hałasuje (dwa razy szybciej). Bez nikogo w zasięgu
//    opada. Pełne — Cerber wypada i goni najbliższego („goni”).
// 3. WALKA: Cerber podbiega i atakuje łbami (bronie z GlowyCerbera razy ATAK = 2,3): pitbull gryzie jednego, wilk wyje
//    (rani i ogłusza każdego w promieniu), doberman zieje ogniem przed siebie (nie do zablokowania). Rycerz broni się jak
//    w dawnej walce (Walka.przyjmijCios). Komu skończy się życie, tego Cerber połyka („zre”). Pancerz Cerbera:
//    WalkaWzor.P_CERBER = 50 (użytkownik: „daj Cerberowi pancerz 50”).
// 4. PYŁ (TarasKregu.chodzi → rzucPyl): Cerber bliżej niż PYL_ZASIEG — postać rzuca mu pył w pysk (raz na PYL_CO tików), on
//    cofa się od niej przez PYL_ODSTRASZA tików („odstraszony”) i nie atakuje.
// 5. ŁBY: przy 4000, 2000 i 0 życia spada łeb (pitbull, wilk, doberman) — trafia do lewego górnego rogu ekranu i leży
//    na tarasie najwyżej 5 m od cielska (LbyNaLinach). Bez trzeciego Cerber kona („kona”) i leży martwy („martwy”).
//    Łby wiążą i zrzucają do ostatniej krypty dwaj najsilniejsi (LbyNaLinach, OfiaraZGlow).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class CerberTarasu
    {
        // ───────────────────────────── liczby

        /// <summary>Życie Cerbera (użytkownik: 6000).</summary>
        public const double HP = 6000;
        /// <summary>Progi życia, przy których spada kolejny łeb, i ich kolejność: pitbull, wilk, doberman.</summary>
        public static readonly double[] PROGI = { 4000, 2000, 0 };
        public static readonly int[] KOLEJNOSC = { GlowyCerbera.PITBULL, GlowyCerbera.WILK, GlowyCerbera.DOBERMAN };
        /// <summary>Atak łbów razy tyle (użytkownik: „2,3 raza większy atak”).</summary>
        public const double ATAK = 2.3;
        /// <summary>Oko: zasięg (kafle), przyrost na tik tuż przy Cerberze (dalej mniej), spadek na tik bez nikogo w zasięgu.</summary>
        public const double OKO_ZASIEG = 16, OKO_PRZYROST = 0.005, OKO_SPADEK = 0.0004;
        /// <summary>W jaskini leży tyle tików między łowami (losowo z przedziału).</summary>
        public const double T_W_JASKINI_OD = 2400, T_W_JASKINI_DO = 5400;
        /// <summary>Łowy: potępiony leży od wylotu jaskini (w bok) najbliżej i najdalej o tyle kafli.</summary>
        public const double LOWY_OD = 7, LOWY_DO = 26;
        /// <summary>
        /// (18.12, balans — użytkownik wybrał „Trupy bliżej liny”) Tyle łowów (ułamek) Cerber robi po stronie liny, między
        /// jaskinią a liną — trupy leżą wtedy w zasięgu wypraw z krypty; reszta po drugiej stronie jaskini. Wcześniej po
        /// połowie: trupy z dalekiej strony były dla wypraw za daleko (za NAJDALEJ od liny) albo wymagały przejścia pod samym
        /// wylotem, i po skruszeniu pieczęci krypta głodowała w długiej walce (bot: 2 wygrane na 6, przegrane z głodu).
        /// </summary>
        public const double KU_LINIE = 0.75;
        /// <summary>Pył: Cerber bliżej niż tyle kafli od postaci; postać rzuca raz na tyle tików (20 s); odstrasza na tyle (3 s).</summary>
        public const double PYL_ZASIEG = 3.5, PYL_CO = 2400, PYL_ODSTRASZA = 360;
        /// <summary>Odstraszony pyłem odskakuje o tyle kafli przez tyle tików — resztę odstraszenia stoi w miejscu.</summary>
        public const double ODSKOK = 2.2, T_ODSKOK = 50;
        /// <summary>Łeb sięga tyle kafli przed środek cielska; paszcza dosięga tyle od łba.</summary>
        public const double GLOWA_DX = 2.4, ZASIEG_GLOWY = 1.7;
        /// <summary>Cielsko (do ciosów ludu): pół długości (x) i pół grubości (głębia).</summary>
        public const double CIALO_X = 2.6, CIALO_G = 0.8;
        /// <summary>Ogień dobermana: tyle kafli przed łbem, tyle w głąb w obie strony.</summary>
        public const double OGIEN_DL = 5.5, OGIEN_G = 1.6;
        /// <summary>W jaskini zrasta się o tyle życia na tik (nie ponad próg najbliższego łba).</summary>
        public const double ZRASTA = 0.01;
        /// <summary>
        /// Smycz: Cerber nie odchodzi od wylotu jaskini dalej niż na tyle kafli — kto ucieknie dalej (lina jest po drugiej
        /// stronie tarasu), tego nie goni; bez nikogo w zasięgu smyczy wraca pod jaskinię.
        /// </summary>
        public const double SMYCZ = 24;
        /// <summary>Połyka złapanego tyle tików; kona tyle; bez nikogo na tarasie po tylu tikach wraca do jaskini.</summary>
        public const double T_ZRE_WALKA = 360, T_KONA = 600, ZAPOMINA = 900;
        /// <summary>W jaskini stoi tak głęboko (za tylną ścianą — widać tylko łeb, gdy wygląda).</summary>
        public const double W_JASKINI_G = TarasKregu.GLEB + 1.6;

        // ───────────────────────────── stan

        public static PowierzchniaKregu stan(Sim sim) => Zapasy.powierzchnia(sim);
        public static double zycie(PowierzchniaKregu p) => p.hp ?? HP;

        /// <summary>Cerber żyje (nie kona i nie leży martwy).</summary>
        public static bool zywy(Sim sim)
        {
            var p = sim.lud.krag?.powierzchnia;
            return p == null || (p.faza != "kona" && p.faza != "martwy");
        }

        /// <summary>Walka trwa: goni, połyka złapanego albo cofa się przed pyłem.</summary>
        public static bool walczy(Sim sim)
        {
            var p = sim.lud.krag?.powierzchnia;
            return p != null && Zapasy.Taras(sim) && (p.faza == "goni" || p.faza == "zre" || p.faza == "odstraszony");
        }

        /// <summary>Można go ciąć: żyje i jest na tarasie (nie w jaskini).</summary>
        public static bool mozeOberwac(Sim sim)
        {
            var p = sim.lud.krag?.powierzchnia;
            return p != null && zywy(sim) && p.faza != "jaskinia" && p.g <= TarasKregu.GLEB;
        }

        /// <summary>Ile łbów już spadło (0…3).</summary>
        public static int scietych(Sim sim) => sim.lud.krag?.powierzchnia?.sciete?.Count ?? 0;

        /// <summary>Łeb (punkt paszczy) na tarasie.</summary>
        public static (double x, double g) glowa(PowierzchniaKregu p) => (p.x + p.zwrot * GLOWA_DX, p.g);

        /// <summary>Odległość punktu (x, g) od cielska Cerbera (0 — dotyka).</summary>
        public static double odCielska(Sim sim, double x, double g)
        {
            var p = stan(sim);
            return JS.Hypot(Math.Max(0, Math.Abs(x - p.x) - CIALO_X), Math.Max(0, Math.Abs(g - p.g) - CIALO_G));
        }

        static double hasz(Sim sim, double n) { var s = Math.Sin((n * 7919 + JS.ToInt32(sim.seed) * 31) * 12.9898) * 43758.5453; return s - Math.Floor(s); }

        /// <summary>Lud, który stoi teraz na tarasie (z głębią): wyszedł na rozkaz albo po trupa.</summary>
        public static IEnumerable<Creature> ludNaTarasie(Sim sim)
        {
            foreach (var c in sim.creatures) if (TarasKregu.naTarasie(c) && c.race == Race.GOBLIN && c.straznik != true && Lud.rolaPostaci(c) != null) yield return c;
        }

        // ───────────────────────────── krok

        /// <summary>Krok Cerbera na tarasie — raz na tik, z Zapasy.tikPowierzchni.</summary>
        public static void tik(Sim sim, PowierzchniaKregu p)
        {
            p.xPoprz = p.x; p.gPoprz = p.g;
            switch (p.faza)
            {
                case "martwy": return;
                case "kona":
                    if (sim.tick - p.od >= T_KONA)
                    {
                        p.faza = "martwy"; p.od = sim.tick;
                        sim.gdzie(p.x, TarasKregu.yNaTarasie(sim, p.x, p.g)).log("Cerber leży martwy w błocie tarasu. Trzy łby trzeba związać i zrzucić do ostatniej krypty.", "koniec", "cerber-martwy");
                    }
                    return;
                case "jaskinia":
                {
                    p.x = TarasKregu.jaskiniaX(sim); p.g = W_JASKINI_G;
                    zrasta(p);
                    if (oko(sim, p)) break;
                    if (sim.tick >= p.polowanieDo) naLowy(sim, p);
                    break;
                }
                case "idzie":
                {
                    if (oko(sim, p)) break;
                    if (idzDo(sim, p, p.cel, p.celG, Zapasy.V_IDZIE)) zacznijSzarpac(sim, p);
                    break;
                }
                case "szarpie":
                {
                    if (oko(sim, p)) break;
                    if (sim.tick - p.od >= Zapasy.T_SZARPIE) { p.faza = "wraca"; p.od = sim.tick; }
                    break;
                }
                case "wraca":
                {
                    if (oko(sim, p)) break;
                    var jx = TarasKregu.jaskiniaX(sim);
                    // do wylotu, potem w głąb jaskini
                    if (p.g < TarasKregu.GLEB - 0.2) { idzDo(sim, p, jx, TarasKregu.GLEB - 0.1, Zapasy.V_IDZIE); break; }
                    if (idzDo(sim, p, jx, W_JASKINI_G, Zapasy.V_IDZIE))
                    {
                        p.faza = "jaskinia"; p.od = sim.tick;
                        p.polowanieDo = sim.tick + T_W_JASKINI_OD + (T_W_JASKINI_DO - T_W_JASKINI_OD) * hasz(sim, p.k * 3 + 1);
                    }
                    break;
                }
                case "goni":
                    walka(sim, p);
                    break;
                case "zre":
                    p.czujnosc = 1;
                    if (sim.tick - p.od >= T_ZRE_WALKA) { p.faza = "goni"; p.od = sim.tick; p.ofiara = null; }
                    break;
                case "odstraszony":
                {
                    p.czujnosc = 1;
                    p.zamachOd = null;
                    // odskakuje od tego, kto sypnął mu pyłem (najwyżej ODSKOK kafli), potem stoi, kicha i trze pysk —
                    // wtedy nie atakuje i najłatwiej go ciąć
                    if (sim.tick - p.od < T_ODSKOK)
                    {
                        double dx = p.x - p.odX, dg = p.g - p.odG, d = Math.Max(0.01, JS.Hypot(dx, dg));
                        idzDo(sim, p, p.x + dx / d * 3, p.g + dg / d * 3, ODSKOK / T_ODSKOK, false);
                    }
                    if (sim.tick >= p.odstraszonyDo) { p.faza = "goni"; p.od = sim.tick; }
                    break;
                }
                default:
                    // starszy zapis (dawne fazy obchodu) — wraca do jaskini
                    p.faza = "wraca"; p.od = sim.tick;
                    break;
            }
        }

        static void zrasta(PowierzchniaKregu p)
        {
            var n = p.sciete?.Count ?? 0;
            var sufit = n == 0 ? HP : PROGI[Math.Min(n, PROGI.Length) - 1];
            if (p.hp is double hp && hp < sufit) p.hp = Math.Min(sufit, hp + ZRASTA);
        }

        /// <summary>Krok w stronę (x, g) — w obrębie tarasu i jaskini. True — doszedł.</summary>
        static bool idzDo(Sim sim, PowierzchniaKregu p, double x, double g, double v, bool zwracaSie = true)
        {
            var w = sim.world;
            x = Math.Max(8, Math.Min(w.w - 14, x));
            // poza wylotem jaskini — najwyżej pod tylną ścianą
            var wJaskini = Math.Abs(x - TarasKregu.jaskiniaX(sim)) < TarasKregu.SZER_JASKINI * 0.4 && Math.Abs(p.x - TarasKregu.jaskiniaX(sim)) < TarasKregu.SZER_JASKINI * 0.4;
            g = Math.Max(0.3, Math.Min(wJaskini ? W_JASKINI_G : TarasKregu.GLEB - 0.3, g));
            v *= TarasKregu.mnoznikTerenu(sim, p.x, p.g, true);
            double dx = x - p.x, dg = g - p.g, d = JS.Hypot(dx, dg);
            if (zwracaSie && Math.Abs(dx) > 0.3) p.zwrot = dx > 0 ? 1 : -1;
            if (d <= v) { p.x = x; p.g = g; return true; }
            p.x += dx / d * v; p.g += dg / d * v;
            return false;
        }

        /// <summary>
        /// Wychodzi z jaskini do potępionego obok niej: potępieni leżą głównie obok jaskini, po obu stronach wylotu i przed
        /// nim — częściej (KU_LINIE) po stronie liny, nie dalej od jaskini niż LOWY_DO (dalej, przy linie i za nią, prawie nikogo).
        /// </summary>
        static void naLowy(Sim sim, PowierzchniaKregu p)
        {
            p.k++;
            var jx = TarasKregu.jaskiniaX(sim);
            double r = hasz(sim, p.k), q = hasz(sim, p.k * 5 + 2);
            var kuLinie = TarasKregu.wyjscieX(sim) >= jx ? 1 : -1;
            var strona = hasz(sim, p.k * 11 + 4) < KU_LINIE ? kuLinie : -kuLinie;
            var x = jx + strona * (LOWY_OD + r * (LOWY_DO - LOWY_OD));
            p.cel = Math.Max(14, Math.Min(sim.world.w - 24, x));
            p.celG = 1.2 + q * (TarasKregu.GLEB - 3.6);
            p.faza = "idzie"; p.od = sim.tick; p.ofiara = null;
        }

        static void zacznijSzarpac(Sim sim, PowierzchniaKregu p)
        {
            p.faza = "szarpie"; p.od = sim.tick;
            var wariant = Krag.wariantZabicia(sim, p.k);
            var w = sim.world;
            var x = Math.Max(2, Math.Min(w.w - 3, p.x + p.zwrot * (GLOWA_DX + 1.4)));
            // (20.12) trup nie leży nad otworem szybu w posadzce — za jego krawędzią
            var g = p.g;
            foreach (var o in TarasKregu.otwory(sim))
                if (x > o.x0 - 0.6 && x < o.x1 + 0.6 && g < o.g1 + 0.5) g = o.g1 + 0.55;
            p.trupy.Add(new TrupPotepionego
            {
                id = ++p.nr, k = p.k, wariant = wariant, x = x, g = g, zwrot = p.zwrot, porcje = Zapasy.porcjiTrupa(wariant),
                od = sim.tick, zabite = sim.tick + Zapasy.T_SZARPIE * 0.45, lezyOd = sim.tick + Zapasy.T_SZARPIE, @do = sim.tick + Zapasy.TRUP_LEZY,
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

        // ───────────────────────────── oko

        /// <summary>Gdzie Cerber patrzy: w jaskini — z wylotu.</summary>
        public static (double x, double g) skadPatrzy(Sim sim, PowierzchniaKregu p) => p.faza == "jaskinia" || p.g > TarasKregu.GLEB ? (TarasKregu.jaskiniaX(sim), TarasKregu.GLEB) : (p.x, p.g);

        /// <summary>Czujność rośnie od ludu w zasięgu, opada bez niego. True — oko pełne: Cerber ruszył w pościg.</summary>
        static bool oko(Sim sim, PowierzchniaKregu p)
        {
            var (ox, og) = skadPatrzy(sim, p);
            double przyrost = 0;
            Creature? najblizszy = null; var nd = double.PositiveInfinity;
            foreach (var c in ludNaTarasie(sim))
            {
                var d = TarasKregu.odl(c.x, c.gl ?? 0, ox, og);
                if (d < OKO_ZASIEG) przyrost += OKO_PRZYROST * Math.Pow(1 - d / OKO_ZASIEG, 1.5) * (c.poTrupa == "bierze" ? 2 : 1);
                if (d < nd) { nd = d; najblizszy = c; }
            }
            if (sim.tick < p.spokojDo) przyrost = 0;
            p.czujnosc = przyrost > 0 ? Math.Min(1, p.czujnosc + przyrost) : Math.Max(0, p.czujnosc - OKO_SPADEK);
            if (p.czujnosc < 1 || najblizszy == null) return false;
            zacznijPogon(sim, p, najblizszy);
            return true;
        }

        static string nazwa(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            return r == "robotnik" ? "grabarza" : r == "rycerz" ? "rycerza" : "mnicha";
        }

        static void zacznijPogon(Sim sim, PowierzchniaKregu p, Creature c)
        {
            if (p.faza == "szarpie") przerwijSzarpanie(sim, p);
            var zJaskini = p.faza == "jaskinia";
            if (zJaskini) { p.x = TarasKregu.jaskiniaX(sim); p.g = TarasKregu.GLEB + 0.4; }
            p.faza = "goni"; p.od = sim.tick; p.ofiara = c.id; p.poscigow++; p.czujnosc = 1; p.bezLuduOd = null;
            p.zwrot = c.x >= p.x ? 1 : -1;
            sim.gdzie(c.x, c.y).log(zJaskini ? $"Oko Cerbera zapłonęło czerwienią — wypada z jaskini na {nazwa(c)}!" : $"Oko Cerbera zapłonęło czerwienią — rusza na {nazwa(c)}!",
                "krew", "cerber-goni", n => $"Cerber rzuca się na twoich na tarasie ({JS.S(n)}).");
        }

        // ───────────────────────────── walka

        /// <summary>Punkt (x, g) jest w zasięgu smyczy (od wylotu jaskini).</summary>
        public static bool naSmyczy(Sim sim, double x, double g) => TarasKregu.odl(x, g, TarasKregu.jaskiniaX(sim), TarasKregu.GLEB) <= SMYCZ;

        /// <summary>Najbliższy łba z ludu na tarasie (w zasięgu smyczy).</summary>
        static Creature? najblizszyLba(Sim sim, PowierzchniaKregu p)
        {
            Creature? best = null; var bd = double.PositiveInfinity;
            foreach (var c in ludNaTarasie(sim))
            {
                if (!naSmyczy(sim, c.x, c.gl ?? 0)) continue;
                var d = TarasKregu.odl(c.x, c.gl ?? 0, p.x, p.g);
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        static void walka(Sim sim, PowierzchniaKregu p)
        {
            p.czujnosc = 1;
            var o = p.ofiara is double id ? sim.creatureById(id) : null;
            if (o == null || !TarasKregu.naTarasie(o) || !naSmyczy(sim, o.x, o.gl ?? 0) || (p.zamachOd == null && sim.tick % 30 == 0))
            {
                o = najblizszyLba(sim, p);
                p.ofiara = o?.id;
            }
            if (o == null)
            {
                p.zamachOd = null;
                p.bezLuduOd ??= sim.tick;
                // nikogo na smyczy — warczy i cofa się pod wylot jaskini
                var jx = TarasKregu.jaskiniaX(sim);
                if (!naSmyczy(sim, p.x, p.g) || TarasKregu.odl(p.x, p.g, jx, TarasKregu.GLEB) > SMYCZ * 0.6) idzDo(sim, p, jx, TarasKregu.GLEB - 2, Zapasy.V_IDZIE);
                if (sim.tick - p.bezLuduOd.Value > ZAPOMINA)
                {
                    p.faza = "wraca"; p.od = sim.tick; p.czujnosc = 0.6; p.bezLuduOd = null;
                    sim.gdzie(p.x, TarasKregu.yNaTarasie(sim, p.x, p.g)).log("Na tarasie nie ma już nikogo. Cerber warczy i wraca do jaskini.", "otchlan", "cerber-wraca");
                }
                return;
            }
            p.bezLuduOd = null;
            // atak łba w toku: trafia na końcu „czasu” broni
            if (p.zamachOd is double od && p.zamachGlowa is double nr)
            {
                var b = bronLba((int)nr);
                if (sim.tick - od < b.CzasT) return;
                p.zamachOd = null;
                trafLbem(sim, p, (int)nr, o);
                var n = p.sciete?.Count ?? 0;
                p.przerwaDo = sim.tick + Math.Round(b.PrzerwaT * Math.Max(0.2, 1 - GlowyCerbera.PRZYSPIESZA * n));
                return;
            }
            var (hx, hg) = glowa(p);
            var dGlowy = TarasKregu.odl(o.x, o.gl ?? 0, hx, hg);
            if (dGlowy <= ZASIEG_GLOWY && sim.tick >= p.przerwaDo)
            {
                var nrLba = wybierzLeb(sim, p);
                if (nrLba != null) { p.zamachOd = sim.tick; p.zamachGlowa = nrLba; p.zamachCel = o.id; return; }
            }
            // podbiega tak, żeby łeb był przy ofierze
            var strona = Math.Abs(o.x - p.x) > 1 ? (o.x >= p.x ? 1 : -1) : p.zwrot;
            idzDo(sim, p, o.x - strona * GLOWA_DX, o.gl ?? 0, Zapasy.V_GONI);
        }

        public static WalkaWzor.Bron bronLba(int nr) => nr == GlowyCerbera.PITBULL ? GlowyCerbera.GRYZIE : nr == GlowyCerbera.WILK ? GlowyCerbera.WYJE : GlowyCerbera.OGIEN;

        static double? wybierzLeb(Sim sim, PowierzchniaKregu p)
        {
            var lista = new List<(int nr, double waga)>();
            foreach (var nr in KOLEJNOSC)
            {
                if (p.sciete?.Contains(nr) == true) continue;
                lista.Add((nr, nr == GlowyCerbera.PITBULL ? 1 : nr == GlowyCerbera.WILK ? 0.6 : 0.8));
            }
            if (lista.Count == 0) return null;
            var suma = lista.Sum(q => q.waga);
            var r = sim.rng.next() * suma;
            foreach (var (nr, waga) in lista) { if (r < waga) return nr; r -= waga; }
            return lista[lista.Count - 1].nr;
        }

        /// <summary>Łeb trafia: pitbull — ofiarę, wilk — każdego w promieniu (i ogłusza), doberman — wszystkich przed sobą.</summary>
        static void trafLbem(Sim sim, PowierzchniaKregu p, int nr, Creature o)
        {
            var b = bronLba(nr);
            var (hx, hg) = glowa(p);
            var trafieni = new List<Creature>();
            foreach (var c in ludNaTarasie(sim))
            {
                var g = c.gl ?? 0;
                if (nr == GlowyCerbera.PITBULL) { if (c == o && TarasKregu.odl(c.x, g, hx, hg) <= ZASIEG_GLOWY + 0.6) trafieni.Add(c); }
                else if (nr == GlowyCerbera.WILK) { if (TarasKregu.odl(c.x, g, hx, hg) <= GlowyCerbera.WYCIE_PROMIEN) trafieni.Add(c); }
                else { var przed = (c.x - hx) * p.zwrot; if (przed >= -0.6 && przed <= OGIEN_DL && Math.Abs(g - hg) <= OGIEN_G) trafieni.Add(c); }
            }
            if (nr == GlowyCerbera.DOBERMAN) for (var i = 0; i < 6; i++) sim.spark(hx + p.zwrot * (0.6 + i * 0.8), TarasKregu.yNaTarasie(sim, hx, hg) - 0.3, "hit");
            foreach (var c in trafieni)
            {
                var rana = WalkaWzor.O(WalkaWzor.Atak(sim, b, ATAK), WalkaWzor.Pancerz(c));
                if (Lud.rolaPostaci(c) == "rycerz") rana = Walka.przyjmijCios(sim, c, rana, new OpcjeCiosu { kier = p.x >= c.x ? 1 : -1, ogien = nr == GlowyCerbera.DOBERMAN ? true : (bool?)null });
                if (rana <= 0) continue;
                c.hp -= rana; c.rana = "cerber";
                c.zamachTarasOd = null;
                if (nr == GlowyCerbera.WILK) c.ogluszonyDo = Math.Max(c.ogluszonyDo ?? 0, sim.tick + GlowyCerbera.WYCIE_OGLUSZA);
                for (var i = 0; i < 3; i++) sim.spark(c.x + sim.rng.range(-0.4, 0.4), c.y + 0.3, "hit");
                if (c.hp <= 0) { pozryj(sim, p, c); return; }
            }
        }

        /// <summary>Komu skończyło się życie, tego Cerber połyka w całości (jak dawniej na tarasie).</summary>
        static void pozryj(Sim sim, PowierzchniaKregu p, Creature c)
        {
            if (c.niesmiertelny == true)
            {
                c.hp = Lud.maxHp(sim, c);
                sim.gdzie(c.x, c.y).log($"Cerber chwycił na tarasie {nazwa(c)}, ale nie zdołał go połknąć (nieśmiertelny — panel dewelopera).", "krew");
                return;
            }
            c.niesieTrup = null; c.trupWariant = null; c.poTrupa = null; c.trupCel = null;
            var kto = nazwa(c);
            sim.kill(c, "pożarty przez Cerbera na tarasie kręgu", "zjedzony");
            p.zjedzonych++;
            Obled.Pozarty(sim);
            p.faza = "zre"; p.od = sim.tick; p.ofiara = c.id; p.zamachOd = null;
            p.zwrot = c.x >= p.x ? 1 : -1;
            for (var i = 0; i < 8; i++) sim.spark(c.x + sim.rng.range(-0.6, 0.6), c.y + 0.5, "hit");
            sim.gdzie(c.x, c.y).log($"Cerber dopadł na tarasie {kto} i połknął go w całości. Zostały krew i błoto.", "krew", "cerber-zjadl",
                n => $"Cerber pożarł na tarasie już {JS.S(n)} twoich.");
        }

        /// <summary>Cios ludu w Cerbera: rana (już po pancerzu). Przy progach spada łeb, bez trzeciego — kona.</summary>
        public static void zran(Sim sim, Creature kto, double rana)
        {
            var p = stan(sim);
            if (!mozeOberwac(sim) || rana <= 0) return;
            var przed = zycie(p);
            p.hp = Math.Max(0, przed - rana);
            p.ktoCial = kto.id;
            sim.spark(p.x + sim.rng.range(-1, 1), TarasKregu.yNaTarasie(sim, p.x, p.g) - sim.rng.range(0.5, 2), "hit");
            // kto go zranił, ten ściągnął jego uwagę (gdy nie ma pod paszczą nikogo innego)
            if (p.faza == "jaskinia" || p.faza == "idzie" || p.faza == "szarpie" || p.faza == "wraca") zacznijPogon(sim, p, kto);
            p.sciete ??= new List<double>();
            while (p.sciete.Count < KOLEJNOSC.Length && p.hp <= PROGI[p.sciete.Count])
            {
                var nr = KOLEJNOSC[p.sciete.Count];
                p.sciete.Add(nr);
                (p.scieteTik ??= new List<double>()).Add(sim.tick);
                var (hx, hg) = glowa(p);
                // (20.12) łeb spada na posadzkę tarasu najwyżej 5 m od cielska (LbyNaLinach)
                LbyNaLinach.spadl(sim, nr, hx, hg, p.x, p.g, p.zwrot);
                for (var i = 0; i < 10; i++) sim.spark(hx + sim.rng.range(-0.8, 0.8), TarasKregu.yNaTarasie(sim, hx, hg) - sim.rng.range(0.4, 2), "hit");
                var imie = nr == GlowyCerbera.PITBULL ? "łeb pitbulla" : nr == GlowyCerbera.WILK ? "wilczy łeb" : "łeb dobermana";
                var ktoTnie = Lud.rolaPostaci(kto) == "rycerz" ? "Rycerz" : Lud.rolaPostaci(kto) == "robotnik" ? "Grabarz" : "Mnich";
                sim.gdzie(hx, TarasKregu.yNaTarasie(sim, hx, hg)).log($"{ktoTnie} ścina Cerberowi {imie} ({p.sciete.Count} z 3)!", "koniec", $"cerber-leb-{p.sciete.Count}");
                Dziennik.zapisz(sim, "walka", $"{Dziennik.kto(sim, kto)} ściął Cerberowi {imie}", hx, World.SURFACE_Y - 1);
            }
            if (p.sciete.Count >= KOLEJNOSC.Length)
            {
                p.faza = "kona"; p.od = sim.tick; p.zamachOd = null; p.czujnosc = 0; p.hp = 0;
                sim.gdzie(p.x, TarasKregu.yNaTarasie(sim, p.x, p.g)).log("Bezgłowe cielsko Cerbera wali się w błoto tarasu.", "koniec", "cerber-kona");
            }
        }

        // ───────────────────────────── lud w walce

        /// <summary>Pył w pysk: Cerber goni i jest blisko — postać (każda, bez udziału gracza) sypie mu pyłem w pysk.</summary>
        public static void rzucPyl(Sim sim, Creature c)
        {
            var p = sim.lud.krag?.powierzchnia;
            if (p == null || (p.faza != "goni" && p.faza != "zre") || sim.tick < (c.pylDo ?? 0)) return;
            var (hx, hg) = glowa(p);
            var g = c.gl ?? 0;
            if (Math.Min(TarasKregu.odl(c.x, g, hx, hg), odCielska(sim, c.x, g) + 1) > PYL_ZASIEG) return;
            c.pylDo = sim.tick + PYL_CO;
            p.faza = "odstraszony"; p.od = sim.tick; p.odstraszonyDo = sim.tick + PYL_ODSTRASZA; p.odX = c.x; p.odG = g; p.zamachOd = null;
            for (var i = 0; i < 7; i++) sim.spark(hx + sim.rng.range(-0.6, 0.6), TarasKregu.yNaTarasie(sim, hx, hg) - sim.rng.range(0.6, 1.6), "dust");
            sim.efekt(c.x, c.y - 1, "mysl", "pył w pysk!");
            sim.gdzie(c.x, c.y).log($"{(Lud.rolaPostaci(c) == "rycerz" ? "Rycerz" : Lud.rolaPostaci(c) == "robotnik" ? "Grabarz" : "Mnich")} sypie Cerberowi pyłem w pysk — bestia cofa się, kichając.", "walka", "cerber-pyl",
                n => $"Pył w pysk Cerbera ({JS.S(n)}).");
        }

        /// <summary>
        /// Gdzie stanąć do walki (null — zostaje): rycerz i grabarz przy cielsku po swojej stronie, mnich na dystans z księgą.
        /// </summary>
        public static (double x, double g)? miejsceDoBicia(Sim sim, Creature c, string? rola)
        {
            var p = stan(sim);
            if (!mozeOberwac(sim)) return null;
            var strona = c.x >= p.x ? 1 : -1;
            if (rola == "pobozny")
            {
                var d = odCielska(sim, c.x, c.gl ?? 0);
                if (d > 3.5 && d <= TarasKregu.zasieg(rola) - 0.4) return null;
                return (p.x + strona * (CIALO_X + 4.5), p.g + (c.id % 2 == 0 ? 1.2 : -1.2));
            }
            // przy cielsku po swojej stronie, każdy trochę inaczej w głąb (nie stoją jeden w drugim)
            var bok = (c.id % 3) - 1;
            return (p.x + strona * (CIALO_X + 0.6), p.g + bok * 0.9);
        }
    }
}
