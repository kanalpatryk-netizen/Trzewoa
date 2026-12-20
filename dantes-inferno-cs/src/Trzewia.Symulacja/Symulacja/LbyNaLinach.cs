// (20.12, prośba użytkownika) ŁBY CERBERA NA LINACH — opadanie, wiązanie, zniesienie i zrzucenie do ostatniej krypty:
//   „głowy cerbera mają opadać w obrębie max 5 metrów od niego, gdy każda opadnie, 2 najsilniejsze postacie związują je
//    wszystkie linami (ma być tego pełna animacja) i muszą je wrzucić do ostatniej krypty z odpowiednią animacją
//    upuszczania ich tam”
//
// 1. OPADANIE: ścięty łeb (CerberTarasu.zran) leci łukiem z karku i ląduje na posadzce tarasu najwyżej PROMIEN kafli
//    (1 kafel = 1 metr) od środka cielska — po stronie, w którą patrzył pies. Leży tam (rysunek: Taras3D, LbyNaTarasie).
// 2. ZBIERANIE: gdy leżą wszystkie trzy, dwie najsilniejsze postacie (Sila.Poziom, przy remisie więcej życia) same
//    wychodzą na taras. Łeb najbliżej liny to „stos”; każda postać idzie do jednego z dwóch pozostałych, klęka i obwiązuje
//    go liną („wiaze-leb”), potem wlecze go na linie przez ramię do stosu („wlecze”).
// 3. WIĄZANIE: obie klękają po dwóch stronach stosu i oplatają trzy łby liną w jeden tobół („wiaze”, ok. 7 s), potem
//    dźwigają go („dzwiga”).
// 4. NIESIENIE: niosą tobół między sobą (jedna przodem, druga z tyłu — lina w dłoniach) do liny w szybie kosza; tam
//    pierwsza spuszcza tobół po linie na dno szybu („spuszcza”), obie schodzą, dźwigają go znowu i niosą przez trzewia na
//    półkę nad ostatnią kryptą (OfiaraZGlow.miejsceOfiary).
// 5. ZRZUCENIE: gdy pieczęć jest skruszona, stają naprzeciw siebie nad otworem w półce, rozhuśtują tobół dwa razy
//    i puszczają — tobół spada w ostatnią kryptę (OfiaraZGlow: faza pomnika „ofiara”, animacja „upuszcza”).
// Kto zginie po drodze, puszcza swój łeb albo róg tobołu; jego miejsce zajmuje następny najsilniejszy z żywych.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Jedna postać przy łbach: co robi i od kiedy, którym łbem się zajmuje (−1 — żadnym).</summary>
    public sealed class NiosacyLbow
    {
        public double id;
        /// <summary>„do_lba” | „wiaze_leb” | „wlecze” | „czeka” | „do_stosu” | „wiaze” | „dzwiga” | „niesie” | „spuszcza” | „schodzi” | „do_tobolu” | „stoi” | „upuszcza”</summary>
        public string co = "czeka";
        public double od, leb = -1;
        /// <summary>Wleczenie: dokąd idzie (taras: x, głębia), żeby łeb na linie za nim trafił na stos.</summary>
        public double celX, celG;
    }

    /// <summary>Łby Cerbera na tarasie i ich droga do ostatniej krypty (PowierzchniaKregu.lby).</summary>
    public sealed class LbyCerbera
    {
        /// <summary>Każdy łeb (w kolejności spadania): numer (GlowyCerbera), skąd leciał, gdzie leży (taras: x, głębia), kiedy spadł.</summary>
        public List<double> nr = new List<double>(), x0 = new List<double>(), g0 = new List<double>(), x = new List<double>(), g = new List<double>(), tik = new List<double>();
        /// <summary>Stan łba: 0 — leży, 1 — obwiązywany, 2 — wleczony, 3 — na stosie.</summary>
        public List<double> stan = new List<double>();
        /// <summary>„leza” | „zbieraja” | „wiaza” | „dzwigaja” | „niosa” | „spuszcza” | „schodza” | „dzwigaja_dol” | „niosa_dol” | „na_miejscu” | „wrzucone”</summary>
        public string faza = "leza";
        public double od;
        public double stos = -1;
        public List<NiosacyLbow> kto = new List<NiosacyLbow>();
        /// <summary>Tobół na tarasie (x, głębia); na dole (x, y świata — stopy w y + 1); spuszczany po linie (y).</summary>
        public double tx, tg, wx, wy;
        public bool naDole;
        /// <summary>Na dole: ślad pierwszego niosącego (x, y co krok) — drugi idzie po nim w odstępie, jak na linie.</summary>
        public List<double> sladX = new List<double>(), sladY = new List<double>();
        /// <summary>Kto nie dojdzie teraz do liny (odcięty) — pomijany przy doborze do tylu tików.</summary>
        public List<double> pominiety = new List<double>(), pominietyDo = new List<double>();
    }

    public static class LbyNaLinach
    {
        // ───────────────────────────── liczby

        /// <summary>Łeb ląduje najdalej tyle kafli (metrów) od środka cielska Cerbera, najbliżej tyle.</summary>
        public const double PROMIEN = 5, PROMIEN_OD = 3.0;
        /// <summary>Lot łba z karku na posadzkę (tiki) i jak wysoko nad posadzką jest kark (kafle).</summary>
        public const double T_LOT = 84, WYS_KARKU = 2.2;
        /// <summary>Po ostatnim łbie na posadzce tyle tików, zanim dwaj najsilniejsi ruszą (cielsko się wali).</summary>
        public const double ZWLOKA = 240;
        /// <summary>Obwiązanie jednego łba, związanie trzech w tobół, dźwignięcie tobołu (tiki).</summary>
        public const double T_WIAZE_LEB = 300, T_WIAZE = 840, T_DZWIGA = 110;
        /// <summary>Lina od dłoni do wleczonego łba (kafle); odstęp niosących tobół; tempo wleczenia i niesienia (część chodu).</summary>
        public const double LINA = 1.35, ODSTEP = 1.6, WOLNIEJ_WLECZE = 0.62, WOLNIEJ_NIESIE = 0.55;
        /// <summary>Głód niosących nie rośnie ponad tyle (0…1), dopóki łby nie spadną do krypty.</summary>
        public const double GLOD = 0.35;
        /// <summary>Tobół zjeżdża po linie w szybie tyle kafli na tik.</summary>
        public const double SPUSZCZA_V = 0.05;
        /// <summary>Przy stosie (wiązanie) i nad otworem w półce (zrzucenie) stoją tyle kafli od środka.</summary>
        public const double PRZY_STOSIE = 1.0, NAD_OTWOREM = 1.15;
        /// <summary>
        /// Zrzucenie (tiki od początku ofiary — OfiaraZGlow): dźwigają i rozhuśtują tobół, puszczają w chwili PUSZCZA
        /// (ułamek T_RZUT), tobół spada w kryptę i dotyka dna w chwili pierwszego łba ofiary (OfiaraZGlow.KLADZIE[0]).
        /// </summary>
        public const double T_RZUT = 420, PUSZCZA = 0.7;

        static double clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;
        static double hasz(Sim sim, double n) { var s = Math.Sin((n * 7919 + JS.ToInt32(sim.seed) * 31) * 12.9898) * 43758.5453; return s - Math.Floor(s); }

        public static LbyCerbera stan(Sim sim) => Zapasy.powierzchnia(sim).lby ??= new LbyCerbera();

        // ───────────────────────────── 1. opadanie

        /// <summary>
        /// Łeb spadł z karku Cerbera (CerberTarasu.zran): leci z (hx, hg) i ląduje najwyżej PROMIEN od środka cielska (cx, cg),
        /// po stronie, w którą pies patrzy (zwrot), na posadzce, po której lud chodzi.
        /// </summary>
        public static void spadl(Sim sim, double nr, double hx, double hg, double cx, double cg, double zwrot)
        {
            var L = stan(sim);
            var i = L.nr.Count;
            // kąt: przed pyskiem, rozrzut ±70° (każdy łeb gdzie indziej), odległość PROMIEN_OD…PROMIEN − 0,3
            var kat = (zwrot >= 0 ? 0 : Math.PI) + (hasz(sim, 41 + i * 13 + nr) - 0.5) * 2.4;
            var r = PROMIEN_OD + hasz(sim, 77 + i * 7) * (PROMIEN - 0.3 - PROMIEN_OD);
            double x = cx + Math.Cos(kat) * r, g = cg + Math.Sin(kat) * r * 0.8;
            x = clamp(x, TarasKregu.xa(sim) + 0.5, TarasKregu.xb(sim) - 0.5);
            g = clamp(g, 0.35, TarasKregu.G_MAX - 0.4);
            // przycięte do tarasu — wciąż najwyżej PROMIEN od cielska
            var d = TarasKregu.odl(x, g, cx, cg);
            if (d > PROMIEN) { x = cx + (x - cx) * PROMIEN / d * 0.98; g = clamp(cg + (g - cg) * PROMIEN / d * 0.98, 0.35, TarasKregu.G_MAX - 0.4); }
            // (20.12) nad otworem szybu posadzki nie ma — łeb toczy się za jego krawędź
            foreach (var o in TarasKregu.otwory(sim))
                if (x > o.x0 - 0.4 && x < o.x1 + 0.4 && g < o.g1 + 0.4) g = o.g1 + 0.45;
            L.nr.Add(nr); L.x0.Add(hx); L.g0.Add(hg); L.x.Add(x); L.g.Add(g); L.tik.Add(sim.tick); L.stan.Add(0);
        }

        /// <summary>Łeb `i` w tej chwili (tF — tik z ułamkiem): gdzie na tarasie i jak wysoko nad posadzką (w locie), obrót.</summary>
        public static (double x, double g, double wys, double obrot, bool leci) gdzieLeb(LbyCerbera L, int i, double tF)
        {
            var u = (tF - L.tik[i]) / T_LOT;
            if (u >= 1) return (L.x[i], L.g[i], 0, 0, false);
            u = Math.Max(0, u);
            double x = L.x0[i] + (L.x[i] - L.x0[i]) * u, g = L.g0[i] + (L.g[i] - L.g0[i]) * u;
            // łuk: w górę i w dół na posadzkę (z karku), koziołkuje
            var wys = WYS_KARKU * (1 - u) + 1.6 * Math.Sin(Math.PI * u);
            return (x, g, wys, u * 7.5 * (L.x[i] >= L.x0[i] ? 1 : -1), true);
        }

        // ───────────────────────────── kto niesie

        public static bool niesie(Creature c) => c.glowyNiesie == true;

        public static NiosacyLbow? wpis(Sim sim, Creature c)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null) return null;
            foreach (var n in L.kto) if (n.id == c.id) return n;
            return null;
        }

        static bool pominiety(Sim sim, Creature c)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null) return false;
            var i = L.pominiety.IndexOf(c.id);
            return i >= 0 && sim.tick < L.pominietyDo[i];
        }

        static IEnumerable<Creature> kandydaci(Sim sim) => sim.creatures
            .Where(c => !c.dead && c.race == Race.GOBLIN && c.straznik != true && Lud.rolaPostaci(c) != null && c.glowyNiesie != true && !pominiety(sim, c))
            .OrderByDescending(c => Sila.Poziom(c)).ThenByDescending(c => Lud.rolaPostaci(c) == "rycerz" ? 1 : 0).ThenByDescending(c => c.hp).ThenBy(c => c.id);

        /// <summary>Wszystkie trzy łby leżą na posadzce (już nie lecą).</summary>
        public static bool wszystkieLeza(Sim sim)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            return L != null && L.nr.Count >= 3 && sim.tick >= L.tik.Max() + T_LOT;
        }

        /// <summary>Łby ruszyły w drogę do krypty (ktoś przy nich jest albo leżą już w krypcie).</summary>
        public static bool wDrodze(Sim sim) => Zapasy.powierzchnia(sim).lby is { faza: not "leza" };

        static Creature? kto(Sim sim, NiosacyLbow n) => sim.creatureById(n.id) is { dead: false } c ? c : null;

        /// <summary>Dokłada postać do niosących i posyła ją tam, gdzie są łby.</summary>
        static void dobierz(Sim sim, LbyCerbera L, Creature c)
        {
            Polecenia.przerwij(sim, c);
            c.niesieTrup = null; c.poTrupa = null; c.trupCel = null;
            // porcję, którą komuś niósł, zostawia (do łbów trzeba obu rąk)
            c.carry = 0; c.dostawaDla = null;
            c.glowyNiesie = true;
            var n = new NiosacyLbow { id = c.id, co = "czeka", od = sim.tick };
            L.kto.Add(n);
            if (L.naDole) { n.co = "do_tobolu"; return; }
            // tobół już związany albo w drodze po tarasie — wiążą (chwytają) go od nowa razem z nowym
            if (L.faza is "wiaza" or "dzwigaja" or "niosa" or "spuszcza")
            {
                L.faza = "wiaza"; L.od = -1;
                foreach (var m in L.kto) { m.co = "do_stosu"; m.od = sim.tick; m.leb = -1; }
            }
            // (w krypcie stoi się z c.taras == null — c.gl bywa po wyprawie nieskasowane)
            if (c.taras == null) naTaras(sim, L, n, c);
        }

        /// <summary>Niosący w krypcie, a łby na tarasie — idzie do liny i wspina się. Nie dojdzie — puszcza łby (inny go zastąpi).</summary>
        static void naTaras(Sim sim, LbyCerbera L, NiosacyLbow n, Creature c)
        {
            c.gl = null;
            var blad = TarasKregu.wydaj(sim, c, L.faza == "zbieraja" && L.stos >= 0 ? L.x[(int)L.stos] : L.tx, L.faza == "zbieraja" && L.stos >= 0 ? L.g[(int)L.stos] : L.tg, true);
            if (blad == null) return;
            L.kto.Remove(n);
            c.glowyNiesie = null;
            var i = L.pominiety.IndexOf(c.id);
            if (i < 0) { L.pominiety.Add(c.id); L.pominietyDo.Add(sim.tick + 7200); }
            else L.pominietyDo[i] = sim.tick + 7200;
        }

        /// <summary>Wszystkie trzy łby leżą — dwaj najsilniejsi idą je zebrać.</summary>
        static void zacznij(Sim sim, LbyCerbera L)
        {
            var wy = TarasKregu.wyjscieX(sim);
            // stos: łeb najbliżej liny w szybie kosza (mniej niesienia)
            var stos = 0;
            for (var i = 1; i < L.nr.Count; i++) if (TarasKregu.odl(L.x[i], L.g[i], wy, 0) < TarasKregu.odl(L.x[stos], L.g[stos], wy, 0)) stos = i;
            L.stos = stos; L.stan[stos] = 3;
            L.faza = "zbieraja"; L.od = sim.tick;
            var dwaj = kandydaci(sim).Take(2).ToList();
            foreach (var c in dwaj) dobierz(sim, L, c);
            // kto nie dojdzie do liny, ustępuje następnemu
            uzupelnij(sim, L);
            dwaj = L.kto.Select(n => kto(sim, n)).Where(c => c != null).Select(c => c!).ToList();
            if (dwaj.Count > 0)
            {
                var imiona = string.Join(" i ", dwaj.Select(c => Dziennik.kto(sim, c)));
                sim.gdzie(L.x[stos], TarasKregu.yNaTarasie(sim, L.x[stos], L.g[stos])).log(
                    dwaj.Count == 2 ? "Dwaj najsilniejsi idą po łby Cerbera — zwiążą je linami i zrzucą do ostatniej krypty."
                                    : "Został tylko jeden, kto udźwignie łby Cerbera — sam zwiąże je liną i zrzuci do ostatniej krypty.",
                    "koniec", "lby-wiazanie");
                Dziennik.zapisz(sim, "rytual", $"{imiona}: po łby Cerbera — związać i zrzucić do ostatniej krypty", L.x[stos], World.SURFACE_Y - 1);
            }
        }

        // ───────────────────────────── krok (raz na tik, z Zapasy.tikPowierzchni)

        public static void tik(Sim sim)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null)
            {
                if (CerberTarasu.scietych(sim) == 0) return;
                L = stan(sim);
            }
            // łby ścięte bez miejsca na posadzce (starszy zapis) — leżą przy cielsku, już po locie
            var p = Zapasy.powierzchnia(sim);
            while (p.sciete != null && L.nr.Count < p.sciete.Count)
            {
                var (hx, hg) = CerberTarasu.glowa(p);
                spadl(sim, p.sciete[L.nr.Count], hx, Math.Min(hg, TarasKregu.G_MAX), p.x, Math.Min(p.g, TarasKregu.G_MAX - 0.5), p.zwrot);
                L.tik[L.tik.Count - 1] = sim.tick - T_LOT;
            }
            if (L.faza == "leza")
            {
                if (L.nr.Count >= 3 && sim.tick >= L.tik.Max() + T_LOT + ZWLOKA && sim.lud.pomnik?.faza is not ("ofiara" or "zapada")) zacznij(sim, L);
                return;
            }
            if (L.faza == "wrzucone") return;
            uzupelnij(sim, L);
            if (L.kto.Count == 0) return;
            // w krypcie bez rozkazu „taras”, a łby na górze — znowu do liny (rozkaz mógł przepaść)
            if (!L.naDole && sim.tick % 30 == 0)
                foreach (var n in L.kto.ToList())
                    if (kto(sim, n) is { } c && c.taras == null && c.polecenie?.typ != "taras") naTaras(sim, L, n, c);
            if (L.kto.Count == 0) return;
            // przy łbach Cerbera nie myślą o jedzeniu: głód nie rośnie ponad GLOD (inaczej padaliby w drodze z głodu)
            foreach (var n in L.kto) if (kto(sim, n) is { } c && c.hunger > GLOD) c.hunger = GLOD;
            switch (L.faza)
            {
                case "zbieraja":
                    if (L.stan.All(s => s == 3))
                    {
                        L.faza = "wiaza"; L.od = -1;
                        L.tx = L.x[(int)L.stos]; L.tg = L.g[(int)L.stos];
                        for (var k = 0; k < L.kto.Count; k++) { L.kto[k].co = "do_stosu"; L.kto[k].od = sim.tick; L.kto[k].leb = -1; }
                    }
                    break;
                case "wiaza":
                    if (L.od < 0 && L.kto.All(n => n.co == "wiaze"))
                    {
                        L.od = sim.tick;
                        sim.gdzie(L.tx, TarasKregu.yNaTarasie(sim, L.tx, L.tg)).log("Oplatają trzy łby Cerbera liną w jeden tobół.", "koniec", "lby-tobol");
                    }
                    if (L.od >= 0 && sim.tick - L.od >= T_WIAZE) { L.faza = "dzwigaja"; L.od = sim.tick; foreach (var n in L.kto) { n.co = "dzwiga"; n.od = sim.tick; } }
                    break;
                case "dzwigaja":
                    if (sim.tick - L.od >= T_DZWIGA) { L.faza = "niosa"; L.od = sim.tick; foreach (var n in L.kto) { n.co = "niesie"; n.od = sim.tick; } }
                    break;
                case "schodza":
                    if (L.kto.All(n => kto(sim, n) is { } c && c.taras == null && c.gl == null))
                    {
                        L.faza = "dzwigaja_dol"; L.od = sim.tick;
                        var (lx, ly) = Zapasy.stopaLiny(sim);
                        foreach (var n in L.kto) { n.co = "dzwiga"; n.od = sim.tick; if (kto(sim, n) is { } c) { Polecenia.odwolajPolecenie(sim, c); c.face = n == L.kto[0] ? -1 : 1; } }
                    }
                    break;
                case "dzwigaja_dol":
                    foreach (var n in L.kto) if (kto(sim, n) is { } c) c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + 2);
                    if (sim.tick - L.od >= T_DZWIGA) { L.faza = "niosa_dol"; L.od = sim.tick; foreach (var n in L.kto) { n.co = "niesie"; n.od = sim.tick; } }
                    break;
                case "niosa_dol":
                    niosaDol(sim, L);
                    break;
                case "na_miejscu":
                    naMiejscu(sim, L);
                    break;
            }
            // na dole tobół idzie z niosącymi (na tarasie — krokNaTarasie)
            if (L.naDole && L.faza is "niosa_dol" or "na_miejscu") toboldNaDole(sim, L);
        }

        /// <summary>Zmarli puszczają swój łeb (albo róg tobołu); na ich miejsce — następny najsilniejszy.</summary>
        static void uzupelnij(Sim sim, LbyCerbera L)
        {
            for (var k = L.kto.Count - 1; k >= 0; k--)
            {
                var n = L.kto[k];
                if (kto(sim, n) != null) continue;
                if (n.leb >= 0 && L.stan[(int)n.leb] is 1 or 2) L.stan[(int)n.leb] = 0;
                L.kto.RemoveAt(k);
                // tobół jeszcze się nie zrobił — wiązanie od nowa; spuszczany po linie — zjeżdża sam na dno
                if (L.faza is "wiaza" or "dzwigaja" or "niosa") { L.faza = "wiaza"; L.od = -1; foreach (var m in L.kto) { m.co = "do_stosu"; m.od = sim.tick; } }
                if (L.faza == "spuszcza") { L.naDole = true; var (lx, ly) = Zapasy.stopaLiny(sim); L.wx = lx + 0.5; L.wy = ly; L.faza = "schodza"; }
            }
            if (L.faza is "na_miejscu" or "wrzucone") return;
            var ile = Math.Min(2, L.kto.Count + kandydaci(sim).Count());
            foreach (var c in kandydaci(sim).ToList())
            {
                if (L.kto.Count >= ile) break;
                dobierz(sim, L, c);
                Dziennik.zapisz(sim, "rytual", $"{Dziennik.kto(sim, c)} przejmuje łby Cerbera", c.x, c.y);
            }
            // dobrany na dole, gdy tobół jest jeszcze na tarasie — wróci do wiązania (powyżej wydaj); tobół na dole, a niosący
            // jeszcze na górze — schodzą
            if (L.naDole && L.faza is "niosa" or "dzwigaja" or "wiaza") L.faza = "schodza";
        }

        // ───────────────────────────── na tarasie (z TarasKregu.chodzi)

        /// <summary>
        /// Niosący łby na tarasie: zbiera, wlecze, wiąże, niesie, spuszcza po linie, schodzi. True — ten tik zajęty (false —
        /// nie jest niosącym, chodzi jak zwykle).
        /// </summary>
        public static bool krokNaTarasie(Sim sim, Creature c, double sx, double v)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            var n = wpis(sim, c);
            if (L == null || n == null || L.faza == "leza") return false;
            c.polecenie = null; c.zamachTarasOd = null;
            var g = c.gl ?? 0;
            switch (L.faza)
            {
                case "zbieraja":
                    zbiera(sim, L, n, c, v);
                    break;
                case "wiaza":
                case "dzwigaja":
                {
                    var i = L.kto.IndexOf(n);
                    var strona = L.kto.Count == 1 ? (c.x >= L.tx ? 1 : -1) : (i == 0 ? 1 : -1);
                    if (n.co == "do_stosu")
                    {
                        if (TarasKregu.idz(sim, c, L.tx + strona * PRZY_STOSIE, L.tg, v)) { n.co = "wiaze"; n.od = sim.tick; }
                        c.zamiar = "idzie do łbów Cerbera — związać je"; c.zamiarDo = sim.tick + 60;
                    }
                    else { c.face = L.tx >= c.x ? 1 : -1; c.y = TarasKregu.yNaTarasie(sim, c.x, g); c.zamiar = n.co == "wiaze" ? "oplata łby Cerbera liną" : "dźwiga tobół z łbami Cerbera"; c.zamiarDo = sim.tick + 60; }
                    break;
                }
                case "niosa":
                    niosa(sim, L, n, c, sx, v);
                    break;
                case "spuszcza":
                    c.y = TarasKregu.yNaTarasie(sim, c.x, g);
                    if (n == L.kto[0])
                    {
                        c.face = sx >= c.x ? 1 : -1;
                        L.wy += SPUSZCZA_V;
                        var (lx, ly) = Zapasy.stopaLiny(sim);
                        if (L.wy >= ly)
                        {
                            L.wy = ly; L.wx = lx + 0.5; L.naDole = true;
                            L.faza = "schodza"; L.od = sim.tick;
                            foreach (var m in L.kto) { m.co = "schodzi"; m.od = sim.tick; }
                        }
                        c.zamiar = "spuszcza tobół z łbami po linie w szyb"; c.zamiarDo = sim.tick + 60;
                    }
                    else { c.face = sx >= c.x ? 1 : -1; c.zamiar = "patrzy, jak tobół zjeżdża w szyb"; c.zamiarDo = sim.tick + 60; }
                    break;
                case "schodza":
                {
                    // po kolei: pierwszy od razu, drugi, gdy pierwszy zszedł już kawałek
                    var i = L.kto.IndexOf(n);
                    var moze = i == 0 || sim.tick - L.od > 110 + i * 30;
                    if (!moze) { c.y = TarasKregu.yNaTarasie(sim, c.x, g); break; }
                    var (lx, lg) = TarasKregu.przyLinie(sim, c.x);
                    if (TarasKregu.idz(sim, c, lx, lg, v))
                    {
                        c.taras = "w_dol";
                        c.zamiar = "schodzi po linie za tobołem z łbami Cerbera"; c.zamiarDo = sim.tick + 600;
                    }
                    break;
                }
                default:
                {
                    // tobół już na dole — schodzi (na linę z boku jej otworu)
                    var (lx, lg) = TarasKregu.przyLinie(sim, c.x);
                    if (TarasKregu.idz(sim, c, lx, lg, v)) c.taras = "w_dol";
                    break;
                }
            }
            return true;
        }

        /// <summary>Zbieranie: do łba, obwiązanie, wleczenie na stos; potem następny wolny łeb albo czeka przy stosie.</summary>
        static void zbiera(Sim sim, LbyCerbera L, NiosacyLbow n, Creature c, double v)
        {
            var g = c.gl ?? 0;
            var sX = L.x[(int)L.stos]; var sG = L.g[(int)L.stos];
            if (n.leb < 0 || L.stan[(int)n.leb] == 3 || (n.co == "do_lba" && L.stan[(int)n.leb] != 0))
            {
                // wolny łeb (nikt go nie bierze) — najbliższy
                n.leb = -1;
                var zajete = L.kto.Where(m => m != n && m.leb >= 0).Select(m => m.leb).ToList();
                double best = double.MaxValue;
                for (var i = 0; i < L.nr.Count; i++)
                {
                    if (L.stan[i] != 0 || zajete.Contains(i)) continue;
                    var d = TarasKregu.odl(c.x, g, L.x[i], L.g[i]);
                    if (d < best) { best = d; n.leb = i; }
                }
                n.co = n.leb >= 0 ? "do_lba" : "czeka"; n.od = sim.tick;
            }
            if (n.leb < 0)
            {
                // czeka przy stosie
                var st = L.kto.IndexOf(n) == 0 ? 1 : -1;
                if (TarasKregu.odl(c.x, g, sX + st * PRZY_STOSIE, sG) > 0.3) TarasKregu.idz(sim, c, sX + st * PRZY_STOSIE, sG, v);
                else { c.face = sX >= c.x ? 1 : -1; c.y = TarasKregu.yNaTarasie(sim, c.x, g); }
                c.zamiar = "czeka przy łbach Cerbera na resztę"; c.zamiarDo = sim.tick + 60;
                return;
            }
            var li = (int)n.leb;
            switch (n.co)
            {
                case "do_lba":
                {
                    // staje przy łbie od strony stosu (potem wlecze go za sobą w tamtą stronę)
                    double dx = sX - L.x[li], dg = sG - L.g[li], d = Math.Max(0.01, JS.Hypot(dx, dg));
                    var bok = dx >= 0 ? 1 : -1;
                    if (TarasKregu.idz(sim, c, L.x[li] + bok * 0.85, L.g[li], v))
                    {
                        n.co = "wiaze_leb"; n.od = sim.tick; L.stan[li] = 1;
                        c.face = L.x[li] >= c.x ? 1 : -1;
                    }
                    c.zamiar = "idzie do ściętego łba Cerbera"; c.zamiarDo = sim.tick + 60;
                    break;
                }
                case "wiaze_leb":
                    c.face = L.x[li] >= c.x ? 1 : -1;
                    c.y = TarasKregu.yNaTarasie(sim, c.x, g);
                    c.zamiar = "obwiązuje łeb Cerbera liną"; c.zamiarDo = sim.tick + 60;
                    if (sim.tick - n.od >= T_WIAZE_LEB)
                    {
                        n.co = "wlecze"; n.od = sim.tick; L.stan[li] = 2;
                        // dokąd: za stos o długość liny, w kierunku wleczenia — łeb na linie za nim staje przy stosie
                        double dx = sX - L.x[li], dg = sG - L.g[li], d = Math.Max(0.01, JS.Hypot(dx, dg));
                        var slot = L.nr.Count > 1 ? (li < L.stos ? -0.55 : 0.55) : 0;
                        n.celX = clamp(sX + slot + dx / d * LINA, TarasKregu.xa(sim), TarasKregu.xb(sim));
                        n.celG = clamp(sG + dg / d * LINA, 0, TarasKregu.G_MAX);
                    }
                    break;
                case "wlecze":
                {
                    var doszedl = TarasKregu.idz(sim, c, n.celX, n.celG, v * WOLNIEJ_WLECZE);
                    // łeb na linie: sunie po błocie za nim, najwyżej LINA od dłoni
                    g = c.gl ?? 0;
                    double dx = c.x - L.x[li], dg = g - L.g[li], d = JS.Hypot(dx, dg);
                    if (d > LINA) { L.x[li] += dx / d * (d - LINA); L.g[li] += dg / d * (d - LINA); }
                    c.zamiar = "wlecze łeb Cerbera na linie do pozostałych"; c.zamiarDo = sim.tick + 60;
                    if (doszedl)
                    {
                        L.stan[li] = 3;
                        n.leb = -1; n.co = "czeka"; n.od = sim.tick;
                        c.face = sX >= c.x ? 1 : -1;
                    }
                    break;
                }
            }
        }

        /// <summary>Niosą tobół do liny w szybie kosza: pierwszy przodem, drugi z tyłu w odstępie; tobół wisi między nimi.</summary>
        static void niosa(Sim sim, LbyCerbera L, NiosacyLbow n, Creature c, double sx, double v)
        {
            var A = kto(sim, L.kto[0]);
            var B = L.kto.Count > 1 ? kto(sim, L.kto[1]) : null;
            if (A == null) return;
            // przy linie: pierwszy staje przy krawędzi szybu, drugi za nim
            double ex = sx + 0.9, eg = 0.25;
            var vv = v * WOLNIEJ_NIESIE;
            if (c == A)
            {
                if (B != null && TarasKregu.odl(A.x, A.gl ?? 0, B.x, B.gl ?? 0) > ODSTEP + 1.2) { c.y = TarasKregu.yNaTarasie(sim, c.x, c.gl ?? 0); return; }   // czeka na drugiego
                if (TarasKregu.idz(sim, c, ex, eg, vv))
                {
                    L.faza = "spuszcza"; L.od = sim.tick;
                    L.wx = sx; L.wy = World.SURFACE_Y - 1;
                    n.co = "spuszcza"; n.od = sim.tick; c.face = -1;
                    if (L.kto.Count > 1) { L.kto[1].co = "stoi"; L.kto[1].od = sim.tick; }
                    sim.gdzie(sx, World.SURFACE_Y - 1).log("Spuszczają tobół z łbami Cerbera po linie w szyb kosza.", "koniec", "lby-szyb");
                }
                c.zamiar = "niesie tobół z łbami Cerbera do liny"; c.zamiarDo = sim.tick + 60;
            }
            else
            {
                // z tyłu: w odstępie ODSTEP za pierwszym, na linii od niego do siebie
                double ag = A.gl ?? 0, g = c.gl ?? 0;
                double dx = c.x - A.x, dg = g - ag, d = Math.Max(0.01, JS.Hypot(dx, dg));
                double tx = A.x + dx / d * ODSTEP, tg = ag + dg / d * ODSTEP;
                if (TarasKregu.odl(c.x, g, tx, tg) > 0.05) TarasKregu.idz(sim, c, tx, tg, vv * 1.3);
                else c.y = TarasKregu.yNaTarasie(sim, c.x, g);
                c.face = A.x >= c.x ? 1 : -1;
                c.zamiar = "niesie tobół z łbami Cerbera z tyłu"; c.zamiarDo = sim.tick + 60;
            }
            // tobół między nimi (sam — przed sobą)
            if (B != null) { L.tx = (A.x + B.x) / 2; L.tg = ((A.gl ?? 0) + (B.gl ?? 0)) / 2; }
            else { L.tx = A.x + A.face * 0.5; L.tg = A.gl ?? 0; }
        }

        // ───────────────────────────── na dole

        /// <summary>Gdzie stają do zrzucenia: nad otworem w półce (nad zejściem do ostatniej krypty), po obu stronach.</summary>
        public static double xOtworu(Sim sim) => Pomnik.miejscePomnika(sim).x;

        static void niosaDol(Sim sim, LbyCerbera L)
        {
            var A = kto(sim, L.kto[0]);
            if (A == null) return;
            var (ox, oy) = OfiaraZGlow.miejsceOfiary(sim);
            // nowy (dobrany na dole) — najpierw do tobołu
            foreach (var n in L.kto)
            {
                if (n.co != "do_tobolu" || kto(sim, n) is not { } c) continue;
                if (Math.Abs(c.x - L.wx) < 1.6 && Math.Abs(c.y - L.wy) < 1.5) { n.co = "niesie"; n.od = sim.tick; Polecenia.odwolajPolecenie(sim, c); L.sladX.Clear(); L.sladY.Clear(); }
                else if (c.polecenie == null || sim.tick % 120 == 0 && c.droga == null) Polecenia.wydajPolecenie(sim, c, "idz", Math.Floor(L.wx), Math.Floor(L.wy));
            }
            if (L.kto[0].co == "do_tobolu") return;
            // pierwszy prowadzi na półkę nad ostatnią kryptą; drugi idzie jego śladem (niżej)
            var xo = xOtworu(sim);
            var przy = Math.Abs(A.x - xo) < 3.2 && Math.Abs(A.y - oy) <= 2.5;
            if (!przy)
            {
                if (A.polecenie?.typ != "idz" || (A.droga == null && sim.tick % 120 == 0)) Polecenia.wydajPolecenie(sim, A, "idz", ox, oy);
                A.zamiar = "niesie tobół z łbami Cerbera na półkę nad ostatnią kryptą"; A.zamiarDo = sim.tick + 60;
            }
            // ślad pierwszego
            var k = L.sladX.Count;
            if (k == 0 || Math.Abs(L.sladX[k - 1] - A.x) + Math.Abs(L.sladY[k - 1] - A.y) > 0.02)
            {
                L.sladX.Add(A.x); L.sladY.Add(A.y);
                if (L.sladX.Count > 400) { L.sladX.RemoveAt(0); L.sladY.RemoveAt(0); }
            }
            for (var i = 1; i < L.kto.Count; i++)
            {
                if (L.kto[i].co == "do_tobolu" || kto(sim, L.kto[i]) is not { } B) continue;
                idzSladem(sim, L, B, ODSTEP * i);
                B.zamiar = "niesie tobół z łbami Cerbera z tyłu"; B.zamiarDo = sim.tick + 60;
            }
            if (przy)
            {
                L.faza = "na_miejscu"; L.od = sim.tick;
                foreach (var n in L.kto) { n.co = "stoi"; n.od = sim.tick; if (kto(sim, n) is { } c) Polecenia.odwolajPolecenie(sim, c); }
                sim.gdzie(xo, oy).log("Tobół z łbami Cerbera na półce nad ostatnią kryptą.", "koniec", "lby-polka");
            }
        }

        /// <summary>
        /// Drugi niosący idzie śladem pierwszego, `odstep` kafli za nim (po drabinach, linach i schodach tak samo jak on) —
        /// bez własnego szukania drogi, więc tobół między nimi się nie rozrywa.
        /// </summary>
        static void idzSladem(Sim sim, LbyCerbera L, Creature B, double odstep)
        {
            B.przystanDo = Math.Max(B.przystanDo ?? 0, sim.tick + 2);
            if (B.polecenie != null) Polecenia.odwolajPolecenie(sim, B);
            var n = L.sladX.Count;
            if (n < 2) return;
            double d = 0, x = L.sladX[n - 1], y = L.sladY[n - 1];
            var i = n - 1;
            for (; i > 0; i--)
            {
                var s = JS.Hypot(L.sladX[i] - L.sladX[i - 1], L.sladY[i] - L.sladY[i - 1]);
                if (d + s >= odstep) { var f = (odstep - d) / Math.Max(1e-6, s); x = L.sladX[i] + (L.sladX[i - 1] - L.sladX[i]) * f; y = L.sladY[i] + (L.sladY[i - 1] - L.sladY[i]) * f; break; }
                d += s;
            }
            if (i == 0) { x = L.sladX[0]; y = L.sladY[0]; }
            // wiszący za pierwszym nie stoi w miejscu, gdzie już był (tylko naprzód po śladzie)
            double dx = x - B.x, dy = y - B.y;
            if (Math.Abs(dx) + Math.Abs(dy) < 1e-4) return;
            if (Math.Abs(dx) > 0.01) B.face = dx > 0 ? 1 : -1;
            if (Math.Abs(dy) > Math.Abs(dx)) B.wspina = sim.tick;
            B.x = x; B.y = y; B.vy = 0;
            // ślad starszy niż drugi niosący — niepotrzebny
            if (i > 2) { L.sladX.RemoveRange(0, i - 2); L.sladY.RemoveRange(0, i - 2); }
        }

        /// <summary>Na półce: stają po obu stronach otworu, kładą tobół między sobą; ofiarę zaczyna OfiaraZGlow (gdy pieczęć skruszona).</summary>
        static void naMiejscu(Sim sim, LbyCerbera L)
        {
            var (ox, oy) = OfiaraZGlow.miejsceOfiary(sim);
            var xo = xOtworu(sim);
            var w = sim.world;
            for (var k = 0; k < L.kto.Count; k++)
            {
                if (kto(sim, L.kto[k]) is not { } c) continue;
                var strona = L.kto.Count == 1 ? 1 : (k == 0 ? 1 : -1);
                var tx = xo + strona * NAD_OTWOREM;
                // dochodzi bokiem po półce (krótko — bez szukania drogi), potem stoi twarzą do otworu
                if (Math.Abs(c.x - tx) > 0.06 && w.passable(Math.Floor(tx), oy)) c.x += Math.Sign(tx - c.x) * Math.Min(0.04, Math.Abs(tx - c.x));
                if (Math.Abs(c.y - oy) < 1.5) c.y = oy;
                c.face = xo >= c.x ? 1 : -1;
                c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + 2);
                c.zamiar = OfiaraZGlow.oltarzOtwarty(sim) ? "staje nad otworem do ostatniej krypty" : "czeka z łbami Cerbera, aż mnisi skruszą pieczęć";
                c.zamiarDo = sim.tick + 60;
            }
            L.wx = xo; L.wy = oy;
        }

        /// <summary>Gotowi do zrzucenia: na półce, po obu stronach otworu (OfiaraZGlow zaczyna wtedy ofiarę).</summary>
        public static bool gotowi(Sim sim)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null || L.faza != "na_miejscu" || L.kto.Count == 0) return false;
            var xo = xOtworu(sim);
            return L.kto.All(n => kto(sim, n) is { } c && Math.Abs(Math.Abs(c.x - xo) - NAD_OTWOREM) < 0.12) || sim.tick - L.od > 600;
        }

        /// <summary>Ofiara się zaczęła — niosący stają dokładnie nad otworem i rozhuśtują tobół.</summary>
        public static void zrzucaja(Sim sim)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null) return;
            var (ox, oy) = OfiaraZGlow.miejsceOfiary(sim);
            var xo = xOtworu(sim);
            for (var k = 0; k < L.kto.Count; k++)
            {
                if (kto(sim, L.kto[k]) is not { } c) continue;
                var strona = L.kto.Count == 1 ? 1 : (k == 0 ? 1 : -1);
                c.x = xo + strona * NAD_OTWOREM; c.y = oy; c.vy = 0; c.droga = null;
                c.face = -strona;
                L.kto[k].co = "upuszcza"; L.kto[k].od = sim.tick;
            }
            L.faza = "wrzucone"; L.od = sim.tick;
            L.wx = xo; L.wy = oy;
        }

        /// <summary>Tobół na dole: między niosącymi, gdy idą razem; inaczej u pierwszego.</summary>
        static void toboldNaDole(Sim sim, LbyCerbera L)
        {
            if (L.faza == "na_miejscu") return;
            var A = kto(sim, L.kto[0]);
            if (A == null || L.kto[0].co == "do_tobolu") return;
            var B = L.kto.Count > 1 && L.kto[1].co != "do_tobolu" ? kto(sim, L.kto[1]) : null;
            var wspinaja = wspina(sim, A) || (B != null && wspina(sim, B));
            if (B != null && !wspinaja && Math.Abs(A.x - B.x) < ODSTEP + 1.2 && Math.Abs(A.y - B.y) < 1.2) { L.wx = (A.x + B.x) / 2; L.wy = Math.Max(A.y, B.y); }
            else { L.wx = A.x - A.face * 0.4; L.wy = A.y; }
        }

        // ───────────────────────────── do rysunku

        /// <summary>Wspina się teraz (drabina, lina, szyb) — tobół na plecach, rysunek wspinaczki.</summary>
        public static bool wspina(Sim sim, Creature c) => sim.tick - (c.wspina ?? -99) < 4;

        /// <summary>
        /// Co pokazuje postać przy łbach (animacja arkusza) i postęp 0…1 dla przebiegów (NaN — pętla na zegarze/chodzie).
        /// null — zwykła czynność.
        /// </summary>
        public static (string nazwa, double postep)? animacja(Sim sim, Creature c, double tF)
        {
            if (c.glowyNiesie != true) return null;
            var L = Zapasy.powierzchnia(sim).lby;
            var n = wpis(sim, c);
            if (L == null || n == null) return null;
            if (c.taras is "w_gore" or "w_dol") return null;
            if (L.naDole && wspina(sim, c)) return null;
            var t = tF - n.od;
            var pierwszy = L.kto.Count > 0 && L.kto[0] == n;
            switch (n.co)
            {
                case "wiaze_leb": return ("wiaze", double.NaN);
                case "wiaze": return L.od >= 0 ? ("wiaze", double.NaN) : ("stoi", double.NaN);
                case "wlecze": return ("wlecze", double.NaN);
                case "dzwiga": return ("dzwiga", clamp(t / T_DZWIGA, 0, 1));
                case "niesie":
                    if (L.kto.Count == 1) return ("tobol-sam", double.NaN);
                    return (pierwszy ? "tobol-przod" : "tobol-tyl", double.NaN);
                case "spuszcza": return ("spuszcza", double.NaN);
                case "upuszcza": return ("upuszcza", clamp(t / T_RZUT, 0, 1));
                case "stoi" when L.faza == "na_miejscu": return ("dzwiga", 1);
                default: return null;
            }
        }
    }
}
