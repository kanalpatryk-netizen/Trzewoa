// (17.12, prośba użytkownika) TARAS KRĘGU W TRZECH WYMIARACH:
//   „ten taras ma sprawiać wrażenie 3D, czyli ma być długi i szeroki, a postacie chodzą po nim w każdą stronę, to jedyne
//    takie miejsce na planszy, gdzie rzeczy są w jakby 3 wymiarach” (rysunek użytkownika: tylna krawędź lekko opada
//    w prawo, boki pionowe, przód to dół ekranu, jaskinia Cerbera w tylnej ścianie na lewo od środka, zejście do kopalni
//    — lina w szybie kosza — po prawej, daleko od jaskini).
//
// 1. GŁĘBIA: na tarasie każdy ma oprócz x głębię g (0 — przedni skraj nad przekrojem, GLEB — tylna ściana z jaskinią).
//    Rzut jest ukośny: x zostaje, stopy wędrują w górę ekranu o g/GLEB wysokości tarasu (z lewej taras głębszy niż
//    z prawej), a sylwetka maleje w głąb (skala). y postaci na tarasie to y rzutu (yNaTarasie) — pierścień zaznaczenia,
//    dymek, iskry i wpis w dzienniku trafiają tam, gdzie postać stoi na rysunku.
// 2. WEJŚCIE: rozkaz „taras” (klik w posadzkę tarasu albo strzałki w sterowaniu) — postać idzie do liny w szybie kosza,
//    wspina się, wychodzi na przedni skraj tarasu i idzie, dokąd kazano (poza zwykłą fizyką, w obie strony i w głąb).
//    Każdy inny rozkaz (albo „w dół” przy linie) — wraca do liny i schodzi do krypty, potem robi, co kazano.
// 3. WALKA (Cerber: Symulacja/CerberTarasu.cs): kto stoi na tarasie w zasięgu broni Cerbera, bije go sam (rycerz mieczem,
//    grabarz pięścią i łopatą, mnich z księgą — z daleka); rycerz bez innego rozkazu podchodzi do niego, mnich trzyma się
//    z dala. Gdy Cerber jest blisko, każdy (bez udziału gracza) rzuca mu pył w pysk — co PYL_CO tików — i na chwilę go
//    odstrasza.
//    (20.12, decyzja użytkownika: „Trzymają się z dala”) grabarze nie umieją walczyć: sami nie ruszają na Cerbera i go nie
//    biją, odsuwają się od cielska; bić go mogą tylko na rozkaz „na Cerbera”.
// 4. ROZKAZY KLIKNIĘCIEM W CEL (20.12, prośba użytkownika: „zaznaczając rycerza i klikając w cerbera ma on go zaatakować”,
//    „jeśli robotnikiem klikniemy w jakiegoś konkretnego człowieka na górze, to jest to wydanie rozkazu zjedzenia go, jeśli
//    jest martwy, to go bierze normalnie, jeśli żywy, to pierwsze go zabija”): „taras” z celem — na Cerbera (idzie za nim
//    i bije), po trupa (bierze go i znosi do rzeźni w krypcie, dalej jak z wyprawy) i na żywego potępionego z tłumu (zabija
//    go, potem bierze trupa).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyStworzenia;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class TarasKregu
    {
        // ───────────────────────────── geometria

        /// <summary>Głębia tarasu (kafle): od przedniego skraju do tylnej ściany z jaskinią.</summary>
        public const double GLEB = 16;
        /// <summary>Wysokość rzutu pełnej głębi (kafle ekranu) przy lewym i prawym końcu świata — z lewej taras głębszy.</summary>
        public const double WYS_LEWA = 15, WYS_PRAWA = 11.5;
        /// <summary>O tyle maleje sylwetka przy tylnej ścianie (0,42 — przy ścianie 58% wzrostu).</summary>
        public const double SKALA_TYLU = 0.42;
        /// <summary>Lud nie podchodzi bliżej tylnej ściany niż na tyle (u wylotu jaskini — tam już tylko Cerber).</summary>
        public const double G_MAX = GLEB - 0.7;
        /// <summary>Szerokość wylotu jaskini (kafle).</summary>
        public const double SZER_JASKINI = 10;
        /// <summary>Pas terenu (grzęzawiska, głazy, ciała — TerenTarasu) leży przy przednim skraju: do tej głębi.</summary>
        public const double PAS_TERENU = 1.8;

        static double clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;

        /// <summary>Wysokość rzutu pełnej głębi tarasu w kolumnie x (kafle ekranu).</summary>
        public static double wysokosc(Sim sim, double x) => WYS_LEWA + (WYS_PRAWA - WYS_LEWA) * clamp(x / sim.world.w, 0, 1);

        /// <summary>
        /// Rzut głębi u = g/GLEB na ułamek wysokości tarasu: w głąb kroki maleją jak sylwetki (pochodna ∝ skala), więc
        /// posadzka skraca się ku tylnej ścianie jak w perspektywie. rzut(0) = 0, rzut(1) = 1.
        /// </summary>
        public static double rzut(double u) => (u - SKALA_TYLU / 2 * u * u) / (1 - SKALA_TYLU / 2);

        /// <summary>Odwrotność rzut: ułamek wysokości → u.</summary>
        public static double odrzut(double r)
        {
            var d = 1 - 2 * SKALA_TYLU * (1 - SKALA_TYLU / 2) * r;
            return (1 - Math.Sqrt(Math.Max(0, d))) / SKALA_TYLU;
        }

        /// <summary>y postaci (stopy w y + 1) stojącej na tarasie w (x, g) — bez grzbietu i terenu (te dokłada rysunek).</summary>
        public static double yNaTarasie(Sim sim, double x, double g) => World.SURFACE_Y - 1 - rzut(g / GLEB) * wysokosc(sim, x);

        /// <summary>Głębia z y rzutu (odwrotność yNaTarasie): y stóp na ekranie → g.</summary>
        public static double gZY(Sim sim, double x, double yStop) => odrzut((World.SURFACE_Y - yStop) / wysokosc(sim, x)) * GLEB;

        /// <summary>Sylwetka w głębi g: 1 na przednim skraju, mniej w głąb.</summary>
        public static double skala(double g) => 1 - SKALA_TYLU * clamp(g / GLEB, 0, 1.25);

        /// <summary>Środek wylotu jaskini Cerbera (x) — na lewo od środka świata, daleko od liny.</summary>
        public static double jaskiniaX(Sim sim) => Math.Floor(sim.world.w * 0.33) + 0.5;

        /// <summary>Gdzie wychodzi się z szybu kosza na taras (x; głębia 0 — przedni skraj nad przekrojem).</summary>
        public static double wyjscieX(Sim sim) => Zapasy.stopaLiny(sim).x + 0.5;

        /// <summary>Granice chodu ludu po tarasie (dalej skraj przepaści i ściany leja).</summary>
        public static double xa(Sim sim) => 12;
        public static double xb(Sim sim) => sim.world.w - 20;

        public static double odl(double x1, double g1, double x2, double g2) => JS.Hypot(x1 - x2, g1 - g2);

        /// <summary>Postać stoi na tarasie (z głębią) — nie na linie i nie w trzewiach.</summary>
        public static bool naTarasie(Creature c) => !c.dead && c.gl != null;

        /// <summary>Teren tarasu spowalnia tylko w pasie przy przednim skraju.</summary>
        public static double mnoznikTerenu(Sim sim, double x, double g, bool cerber = false) => g < PAS_TERENU ? TerenTarasu.mnoznik(sim, x, cerber) : 1;

        /// <summary>
        /// Krok po tarasie w stronę (tx, tg) z szybkością v (kafle na tik) — y idzie za głębią. True — doszedł. (20.12) Otworów
        /// szybów w posadzce nie przechodzi się na wprost: cel nad otworem przesuwa się na jego krawędź (pozaOtworem), a droga
        /// przez otwór prowadzi dookoła, za nim (omijaj).
        /// </summary>
        public static bool idz(Sim sim, Creature c, double tx, double tg, double v)
        {
            tx = clamp(tx, xa(sim), xb(sim)); tg = clamp(tg, 0, G_MAX);
            var g = c.gl ?? 0;
            (tx, tg) = pozaOtworem(sim, tx, tg, c.x, g);
            var (wx, wg) = omijaj(sim, c.x, g, tx, tg);
            v *= mnoznikTerenu(sim, c.x, g);
            double dx = wx - c.x, dg = wg - g, d = JS.Hypot(dx, dg);
            if (Math.Abs(dx) > 0.02) c.face = dx > 0 ? 1 : -1;
            bool doszedl;
            if (d <= v) { c.x = wx; g = wg; doszedl = wx == tx && wg == tg; }
            else { c.x += dx / d * v; g += dg / d * v; doszedl = false; }
            c.gl = g;
            c.y = yNaTarasie(sim, c.x, g);
            return doszedl;
        }

        /// <summary>Stawia postać na tarasie w (x, g) — y z rzutu.</summary>
        public static void postaw(Sim sim, Creature c, double x, double g)
        {
            c.x = x; c.gl = g; c.y = yNaTarasie(sim, x, g);
        }

        // ───────────────────────────── otwory w posadzce (20.12)
        // Użytkownik: „postacie przechodzą nad dziurami (ta od światła i ta od liny), jakby tam było podłoże, w efekcie czego
        // lewitują”. Przy przednim skraju tarasu zieją wyloty dwóch szybów: ze światłem do sali i kosza z liną do krypty
        // (Rysunek/Krag/OtworyTarasu.cs). Lud obchodzi je za nimi, w głębi; na linę wchodzi z boku jej otworu (przyLinie).

        /// <summary>Wylot szybu w posadzce: od x0 do x1, od przedniego skraju w głąb do g1; `lina` — szyb kosza z liną.</summary>
        public readonly struct Otwor
        {
            public readonly double x0, x1, g1;
            public readonly bool lina;
            public Otwor(double x0, double x1, double g1, bool lina) { this.x0 = x0; this.x1 = x1; this.g1 = g1; this.lina = lina; }
        }

        /// <summary>Jak daleko w głąb posadzki sięga wylot szybu ze światłem i wylot szybu kosza (kafle od przedniego skraju).</summary>
        public const double G_OTWORU_SWIATLA = 1.4, G_OTWORU_LINY = 0.55;
        /// <summary>Stopy nie bliżej krawędzi otworu niż tyle (kafle) — pół stopy z zapasem.</summary>
        public const double PRZY_OTWORZE = 0.25;
        /// <summary>O tyle dalej od krawędzi (z zapasem) idzie się, obchodząc otwór.</summary>
        const double ZAPAS_OTWORU = 0.06;

        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<World, Otwor[]> otworySwiata = new();

        /// <summary>Otwory w posadzce tarasu (stałe dla świata): szyb ze światłem do sali (jeśli jest sala) i szyb kosza.</summary>
        public static Otwor[] otwory(Sim sim) => otworySwiata.GetValue(sim.world, w =>
        {
            var S = Nastawy.NastawySwiat.SWIAT.warstwy;
            var lista = new List<Otwor>();
            if (w.salaOltarza.x1 >= 0)
            {
                double pol = (int)S.szyb >> 1;
                lista.Add(new Otwor(w.szybX - pol, w.szybX + pol + 1, G_OTWORU_SWIATLA, false));
            }
            lista.Add(new Otwor(w.szybWiadraX, w.szybWiadraX + S.szybWiadra.szer, G_OTWORU_LINY, true));
            return lista.ToArray();
        });

        /// <summary>Czy stopy w (x, g) stoją nad otworem — bliżej jego krawędzi niż `m`.</summary>
        public static bool nadOtworem(Sim sim, double x, double g, double m = PRZY_OTWORZE)
        {
            foreach (var o in otwory(sim)) if (x > o.x0 - m && x < o.x1 + m && g < o.g1 + m) return true;
            return false;
        }

        /// <summary>
        /// Miejsce, z którego wchodzi się na linę (i na które się z niej wychodzi): przy krawędzi otworu szybu kosza, przy
        /// przednim skraju, od strony `odX`.
        /// </summary>
        public static (double x, double g) przyLinie(Sim sim, double odX)
        {
            var sx = wyjscieX(sim);
            foreach (var o in otwory(sim))
                if (o.lina) return (odX >= sx ? o.x1 + PRZY_OTWORZE + ZAPAS_OTWORU : o.x0 - PRZY_OTWORZE - ZAPAS_OTWORU, 0.12);
            return (sx, 0);
        }

        /// <summary>
        /// Głębia drogi wzdłuż przedniego skraju (`skraj` — zwykle Zapasy.KORYTARZ) w miejscu x: przy otworze szybu droga
        /// biegnie za nim, a obok schodzi ku skrajowi pod kątem 45° — droga skrajem nigdy nie prowadzi nad otworem.
        /// </summary>
        public static double glebiaSkraju(Sim sim, double x, double skraj)
        {
            var g = skraj;
            foreach (var o in otwory(sim))
            {
                double X0 = o.x0 - PRZY_OTWORZE - ZAPAS_OTWORU, X1 = o.x1 + PRZY_OTWORZE + ZAPAS_OTWORU, G = o.g1 + PRZY_OTWORZE + ZAPAS_OTWORU;
                var obok = x < X0 ? X0 - x : x > X1 ? x - X1 : 0;
                g = Math.Max(g, G - obok);
            }
            return g;
        }

        /// <summary>Cel nad otworem — najbliższe miejsce przy jego krawędzi (z boku albo za nim; przy remisie bliżej idącego).</summary>
        static (double x, double g) pozaOtworem(Sim sim, double tx, double tg, double px, double pg)
        {
            foreach (var o in otwory(sim))
            {
                double X0 = o.x0 - PRZY_OTWORZE, X1 = o.x1 + PRZY_OTWORZE, G1 = o.g1 + PRZY_OTWORZE, e = ZAPAS_OTWORU;
                if (!(tx > X0 && tx < X1 && tg < G1)) continue;
                return najlepszyBrzeg(tx, tg, X0 - e, X1 + e, G1 + e, (q) => odl(q.x, q.g, tx, tg) + 0.001 * odl(q.x, q.g, px, pg));
            }
            return (tx, tg);
        }

        /// <summary>Z trzech miejsc przy krawędzi (z lewej, z prawej — na wysokości g, i za otworem) to, które ocena ma najniższe.</summary>
        static (double x, double g) najlepszyBrzeg(double x, double g, double xL, double xP, double gZa, Func<(double x, double g), double> ocena)
        {
            (double x, double g) a = (xL, g), b = (xP, g), z = (x, gZa);
            double oa = ocena(a), ob = ocena(b), oz = ocena(z);
            return oa <= ob && oa <= oz ? a : ob <= oz ? b : z;
        }

        /// <summary>
        /// Następny punkt drogi z (px, pg) do (tx, tg) z ominięciem otworów: cel, jeśli odcinek do niego nie przecina żadnego;
        /// inaczej narożnik za otworem (otwory zaczynają się przy przednim skraju, więc obchodzi się je w głębi) — najpierw po
        /// swojej stronie, zza otworu po stronie celu. Kto stoi nad otworem, schodzi z niego najkrótszą drogą ku celowi.
        /// </summary>
        static (double x, double g) omijaj(Sim sim, double px, double pg, double tx, double tg)
        {
            var otw = otwory(sim);
            foreach (var o in otw)
            {
                double X0 = o.x0 - PRZY_OTWORZE, X1 = o.x1 + PRZY_OTWORZE, G1 = o.g1 + PRZY_OTWORZE, e = ZAPAS_OTWORU;
                if (px > X0 && px < X1 && pg < G1)
                    return najlepszyBrzeg(px, pg, X0 - e, X1 + e, G1 + e, (q) => odl(px, pg, q.x, q.g) + odl(q.x, q.g, tx, tg));
            }
            // cel przybliża się do narożników, póki odcinek do niego przecina któryś otwór (najwyżej kilka razy)
            for (var proba = 0; proba < 4; proba++)
            {
                var zmiana = false;
                foreach (var o in otw)
                {
                    double X0 = o.x0 - PRZY_OTWORZE, X1 = o.x1 + PRZY_OTWORZE, G1 = o.g1 + PRZY_OTWORZE, e = ZAPAS_OTWORU;
                    if (!przecina(px, pg, tx, tg, X0, X1, G1)) continue;
                    double nx;
                    if (pg < G1) nx = px <= X0 ? X0 - e : X1 + e;
                    else nx = tx <= X0 ? X0 - e : tx >= X1 ? X1 + e : px <= (X0 + X1) / 2 ? X0 - e : X1 + e;
                    tx = nx; tg = G1 + e; zmiana = true;
                    break;
                }
                if (!zmiana) break;
            }
            return (tx, tg);
        }

        /// <summary>Czy odcinek (px, pg)–(tx, tg) wchodzi w prostokąt X0 &lt; x &lt; X1, g &lt; G1 (Liang–Barsky).</summary>
        static bool przecina(double px, double pg, double tx, double tg, double X0, double X1, double G1)
        {
            double t0 = 0, t1 = 1, dx = tx - px, dg = tg - pg;
            bool tnij(double p, double q)
            {
                if (p == 0) return q > 0;
                var r = q / p;
                if (p < 0) { if (r > t1) return false; if (r > t0) t0 = r; }
                else { if (r < t0) return false; if (r < t1) t1 = r; }
                return true;
            }
            return tnij(-dx, px - X0) && tnij(dx, X1 - px) && tnij(dg, G1 - pg) && t1 - t0 > 1e-6;
        }

        // ───────────────────────────── rozkaz „taras”

        /// <summary>Głębia z miejsca kliknięcia (x i y świata, gdzie stoją stopy): null — to nie posadzka tarasu.</summary>
        public static double? glebiaKlikniecia(Sim sim, double x, double y)
        {
            if (!Zapasy.Taras(sim) || x < 2 || x > sim.world.w - 3) return null;
            if (y > World.SURFACE_Y + 0.3) return null;
            var g = gZY(sim, x, y);
            if (g < -0.6 || g > GLEB + 4) return null;
            return clamp(g, 0, G_MAX);
        }

        /// <summary>Rozkaz „wyjdź na taras i idź do (x, g)”. Powód odmowy albo null.</summary>
        public static string? wydaj(Sim sim, Creature c, double x, double g, bool cicho = false)
        {
            var rola = Lud.rolaPostaci(c);
            if (c.dead || rola == null) return "To nie twój lud.";
            if (!Zapasy.Taras(sim)) return Polecenia.odmow(sim, c, "tu nie ma tarasu");
            if (c.poTrupa != null) return Polecenia.odmow(sim, c, "jest na wyprawie po trupa");
            x = clamp(x, xa(sim), xb(sim)); g = clamp(g, 0, G_MAX);
            if (!naTarasie(c) && c.taras == null)
            {
                var (lx, ly) = Zapasy.stopaLiny(sim);
                if (!szybWolny(sim)) return Polecenia.odmow(sim, c, "szyb kosza zasypany — nie wyjdę na taras");
                if (Polecenia.drogaTeraz(sim, c, (xx, yy) => xx == lx && yy == ly, Nastawy.NastawyPolecenia.POLECENIA.szukanieDrogi) == null
                    && !(Math.Abs(c.x - (lx + 0.5)) < 0.7 && Math.Floor(c.y) == ly))
                    return Polecenia.odmow(sim, c, "nie dojdę do liny w szybie kosza");
            }
            Polecenia.przerwij(sim, c);
            c.polecenie = new Polecenie { typ = "taras", x = x, y = World.SURFACE_Y - 1, g = g, od = sim.tick };
            c.odmowa = null;
            if (!cicho) Dziennik.zapisz(sim, "praca", $"{Dziennik.kto(sim, c)}: rozkaz — na taras ({JS.S(Math.Round(x))}, głębia {JS.S(Math.Round(g))})", x, World.SURFACE_Y - 1);
            return null;
        }

        /// <summary>
        /// Rozkaz „zejdź”: kto stoi na tarasie (albo wspina się na niego), wraca do liny i schodzi do krypty — własny rozkaz,
        /// a nie „idź”, żeby nic innego go nie odwołało (głodny rycerz puszcza „idź”, a z tarasu musi zejść, żeby zjeść).
        /// Powód odmowy albo null.
        /// </summary>
        public static string? zejdz(Sim sim, Creature c)
        {
            if (c.dead || Lud.rolaPostaci(c) == null) return "To nie twój lud.";
            if (c.taras == null) return Polecenia.odmow(sim, c, "nie jest na tarasie");
            if (c.polecenie?.typ == "zejdz") return null;
            Polecenia.przerwij(sim, c);
            c.polecenie = new Polecenie { typ = "zejdz", x = wyjscieX(sim), y = World.SURFACE_Y - 1, g = 0, od = sim.tick };
            c.odmowa = null;
            Dziennik.zapisz(sim, "praca", $"{Dziennik.kto(sim, c)}: rozkaz — zejdź z tarasu do krypty", c.x, c.y);
            return null;
        }

        /// <summary>Rozkaz „taras” dla grupy: każdy obok wskazanego miejsca (rozstawieni w półkolu).</summary>
        public static WynikRozkazu wydajGrupie(Sim sim, IReadOnlyList<double> ids, double x, double g)
        {
            var r = new WynikRozkazu();
            for (var i = 0; i < ids.Count; i++)
            {
                var c = sim.creatureById(ids[i]);
                if (c == null) continue;
                double kat = i * 2.4, rr = i == 0 ? 0 : 1.2 + 0.35 * i;
                var blad = wydaj(sim, c, x + Math.Cos(kat) * rr, g + Math.Sin(kat) * rr * 0.6);
                if (blad == null) r.przyjeli++; else r.odmowy.Add(blad);
            }
            return r;
        }

        /// <summary>Szyb kosza wolny od tarasu do dna (nikt go nie zasypał).</summary>
        public static bool szybWolny(Sim sim)
        {
            var w = sim.world;
            var (x, y) = Zapasy.stopaLiny(sim);
            for (var yy = World.SURFACE_Y - 1; yy <= y; yy++) if (!w.passable(x, yy)) return false;
            return true;
        }

        /// <summary>Planer (Stworzenia.planPolecenia): rozkaz „taras” — do liny, a pod nią zaczyna się wspinać.</summary>
        internal static bool planuj(Sim sim, Creature c, Polecenie p, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga, PodrozF podroz)
        {
            if (naTarasie(c) || c.taras != null) return true;
            var (lx, ly) = Zapasy.stopaLiny(sim);
            if (Math.Abs(c.x - (lx + 0.5)) < 0.6 && Math.Floor(c.y) == ly)
            {
                c.taras = "w_gore"; c.poTrupaOd = sim.tick;
                c.x = lx + 0.5; c.droga = null; c.vy = 0;
                zamiar("wspina się po linie na taras kręgu — tak kazałeś", Job.STOI, 600);
                return true;
            }
            if (Droga.budzetDrog() <= 0) { zamiar("zastanawia się, którędy iść", Job.STOI, 30); return true; }
            var d = droga((x, y) => x == lx && y == ly, Nastawy.NastawyPolecenia.POLECENIA.szukanieDrogi);
            if (d == null) { c.polecenie = null; Polecenia.odmow(sim, c, "nie dojdę do liny w szybie kosza"); return false; }
            naDroge(d, lx, ly);
            zamiar("idzie do liny w szybie kosza — na taras, tak kazałeś", Job.WANDER, podroz(d) + 60);
            return true;
        }

        // ───────────────────────────── krok na tarasie (poza zwykłą fizyką)

        /// <summary>
        /// Ruch na tarasie i po linie (z Stworzenia.krokStworzenia, jak Zapasy.krokWyprawy). True — ten tik zajął taras;
        /// false — zszedł do krypty i chodzi już jak zwykle.
        /// </summary>
        public static bool krok(Sim sim, Creature c)
        {
            var f = c.taras;
            if (f == null) return false;
            if (!Zapasy.Taras(sim)) { c.taras = null; c.gl = null; return false; }
            var (lx, ly) = Zapasy.stopaLiny(sim);
            var sx = lx + 0.5;
            var v = CzasDoJedzenia.szybkosc(sim, c);
            c.vy = 0; c.droga = null;
            switch (f)
            {
                case "w_gore":
                {
                    c.gl = null;
                    // (20.12) pod samym wylotem przechyla się ku krawędzi otworu, na którą wyjdzie
                    var celX = c.y < World.SURFACE_Y - 0.3 ? przyLinie(sim, c.polecenie?.x ?? sx).x : sx;
                    c.x += Math.Max(-0.06, Math.Min(0.06, celX - c.x));
                    c.wspina = sim.tick;
                    // rozkaz cofnięty albo inny — schodzi z powrotem
                    if (c.polecenie?.typ != "taras" && c.glowyNiesie != true) { c.taras = "w_dol"; return true; }
                    c.y -= v * STWORZENIA.wspinanie;
                    if (c.y <= World.SURFACE_Y - 1)
                    {
                        // (20.12) wychodzi z szybu na krawędź otworu — od strony, w którą idzie
                        var (ex, eg) = przyLinie(sim, c.polecenie?.x ?? sx);
                        postaw(sim, c, ex, eg);
                        c.taras = "chodzi";
                        c.zamiar = "wyszedł na taras kręgu"; c.zamiarDo = sim.tick + 240;
                    }
                    return true;
                }
                case "chodzi":
                    return chodzi(sim, c, sx, v);
                default: // w_dol
                {
                    c.gl = null;
                    c.x += Math.Max(-0.06, Math.Min(0.06, sx - c.x));
                    c.wspina = sim.tick;
                    c.y += v * STWORZENIA.schodzenie;
                    if (c.y >= ly)
                    {
                        c.y = ly; c.x = sx;
                        c.taras = null; c.zamachTarasOd = null;
                        c.jt = 0; c.zamiarDo = sim.tick;
                        if (c.polecenie?.typ == "taras" || c.polecenie?.typ == "zejdz") c.polecenie = null;
                        return false;
                    }
                    return true;
                }
            }
        }

        /// <summary>Na tarasie: rozkaz, walka, pył, powrót do liny.</summary>
        static bool chodzi(Sim sim, Creature c, double sx, double v)
        {
            var g = c.gl ?? 0;
            var p = c.polecenie;
            var cer = CerberTarasu.stan(sim);
            var walka = CerberTarasu.walczy(sim);
            var rola = Lud.rolaPostaci(c);
            // ogłuszony (wycie wilczego łba), przewrócony — stoi
            if (c.ogluszonyDo is double og && sim.tick < og) { c.y = yNaTarasie(sim, c.x, g); return true; }
            // (20.12) łby Cerbera: dwaj najsilniejsi zbierają je, wiążą, niosą i spuszczają w szyb (LbyNaLinach)
            if (c.glowyNiesie == true && LbyNaLinach.krokNaTarasie(sim, c, sx, v)) return true;
            // pył w pysk: bez udziału gracza, gdy Cerber blisko
            CerberTarasu.rzucPyl(sim, c);
            // (20.12) rozkaz „na Cerbera” — póki Cerber żyje
            var naCerbera = p?.typ == "taras" && p.naCerbera == true && CerberTarasu.zywy(sim);
            // bije Cerbera, jeśli sięga — grabarz tylko na rozkaz (nie umie walczyć)
            var bije = (walka || naCerbera) && (rola != "robotnik" || naCerbera) && bij(sim, c, rola);
            // dokąd iść: inny rozkaz niż „taras” (albo niesie głowy) — do liny i w dół
            var wDol = (p != null && p.typ != "taras") || c.glowyNiesie == true;
            // głodny bez rozkazu i bez walki — schodzi coś zjeść
            if (!wDol && p == null && !walka && c.hunger > LUD.glodSam) wDol = true;
            if (wDol)
            {
                if (bije && c.glowyNiesie != true && p?.typ != "idz" && p?.typ != "zejdz") return true;
                var (lx, lg) = przyLinie(sim, c.x);
                if (idz(sim, c, lx, lg, v))
                {
                    c.taras = "w_dol";
                    c.zamiar = "schodzi po linie do krypty";
                    c.zamiarDo = sim.tick + 600;
                }
                return true;
            }
            // (20.12) na Cerbera: idzie za nim — do cielska (mnich na dystans z księgą), a gdy siedzi w jaskini, pod jej wylot
            if (naCerbera && !bije && c.zamachTarasOd == null)
            {
                var (tx, tg) = CerberTarasu.miejsceDoBicia(sim, c, rola) ?? (cer.x, Math.Min(cer.g, G_MAX));
                idz(sim, c, tx, tg, v);
                c.zamiar = "rusza na Cerbera — na twój rozkaz"; c.zamiarDo = sim.tick + 60;
                return true;
            }
            if (p?.typ == "taras" && p.naCerbera == true && !naCerbera) { p.naCerbera = null; p.na = true; }
            // (20.12) po trupa albo na żywego potępionego
            if (p?.typ == "taras" && (p.trupCel != null || p.potepiony != null) && c.zamachTarasOd == null) return poCel(sim, c, p, v);
            // walka: grabarz sam nie walczy — odsuwa się od cielska (decyzja użytkownika 20.12)
            if (walka && rola == "robotnik" && (p == null || p.na == true) && c.zamachTarasOd == null
                && CerberTarasu.odCielska(sim, c.x, g) < ODSUWA_SIE)
            {
                var strona = c.x >= cer.x ? 1 : -1;
                idz(sim, c, cer.x + strona * (CerberTarasu.CIALO_X + ODSUWA_SIE + 0.5), g, v);
                c.zamiar = "odsuwa się od Cerbera — nie umie walczyć"; c.zamiarDo = sim.tick + 60;
                return true;
            }
            // walka: rycerz podchodzi do Cerbera (gdy doszedł tam, gdzie kazano), mnich trzyma się z dala
            if (walka && rola != "robotnik" && (p == null || p.na == true) && !bije && c.zamachTarasOd == null)
            {
                var cel = CerberTarasu.miejsceDoBicia(sim, c, rola);
                if (cel is (double tx, double tg)) { idz(sim, c, tx, tg, v); c.zamiar = rola == "pobozny" ? "staje z księgą na dystans od Cerbera" : "rusza na Cerbera"; c.zamiarDo = sim.tick + 60; return true; }
            }
            if (c.zamachTarasOd != null) { c.y = yNaTarasie(sim, c.x, g); return true; }
            if (p?.typ == "taras" && p.na != true)
            {
                if (idz(sim, c, p.x, p.g ?? 0, v))
                {
                    p.na = true;
                    c.zamiar = "stoi na tarasie, gdzie kazałeś"; c.zamiarDo = sim.tick + 240;
                }
                else { c.zamiar = "idzie po tarasie, gdzie kazałeś"; c.zamiarDo = sim.tick + 60; }
                return true;
            }
            c.y = yNaTarasie(sim, c.x, g);
            return true;
        }

        // ───────────────────────────── rozkazy kliknięciem w cel (20.12)

        /// <summary>Grabarz bez rozkazu odsuwa się na tyle od cielska Cerbera (kafle).</summary>
        public const double ODSUWA_SIE = 4.5;
        /// <summary>Tyle tików zabija się potępionego (ciosy łopatą i pięścią).</summary>
        public const double T_ZABIJA = 180;
        /// <summary>Staje tyle obok celu (kafle) — nie na nim.</summary>
        const double OBOK = 0.9;

        /// <summary>Zaznaczeni na Cerbera: idą za nim po tarasie i biją go (każdy swoją bronią).</summary>
        public static WynikRozkazu wydajNaCerbera(Sim sim, IReadOnlyList<double> ids)
        {
            var r = new WynikRozkazu();
            if (!Zapasy.Taras(sim) || !CerberTarasu.zywy(sim)) { r.odmowy.Add("Cerber już nie żyje"); return r; }
            var cer = CerberTarasu.stan(sim);
            foreach (var id in ids)
            {
                var c = sim.creatureById(id);
                if (c == null) continue;
                var blad = wydaj(sim, c, cer.x, Math.Min(cer.g, G_MAX), true);
                if (blad != null) { r.odmowy.Add(blad); continue; }
                c.polecenie!.naCerbera = true;
                Dziennik.zapisz(sim, "walka", $"{Dziennik.kto(sim, c)}: rozkaz — na Cerbera", cer.x, World.SURFACE_Y - 1);
                r.przyjeli++;
            }
            return r;
        }

        /// <summary>Po trupa potępionego leżącego na tarasie: idzie jeden grabarz (pierwszy, który może).</summary>
        public static WynikRozkazu wydajPoTrupa(Sim sim, IReadOnlyList<double> ids, double trupId)
        {
            var r = new WynikRozkazu();
            var t = Zapasy.trup(sim, trupId);
            if (t == null || t.porcje <= 0) { r.odmowy.Add("z tego trupa nic już nie zostało"); return r; }
            foreach (var c in grabarze(sim, ids, r))
            {
                var blad = wydaj(sim, c, t.x, t.g, true);
                if (blad != null) { r.odmowy.Add(blad); continue; }
                c.polecenie!.trupCel = t.id;
                Dziennik.zapisz(sim, "praca", $"{Dziennik.kto(sim, c)}: rozkaz — po trupa potępionego na tarasie", t.x, World.SURFACE_Y - 1);
                r.przyjeli++;
                break;
            }
            return r;
        }

        /// <summary>
        /// Na żywego potępionego z tłumu (numer i miejsce z rysunku — Rysunek/Krag/Potepieni.cs): jeden grabarz idzie, zabija
        /// go i znosi trupa jak każdego innego.
        /// </summary>
        public static WynikRozkazu wydajNaPotepionego(Sim sim, IReadOnlyList<double> ids, double potepiony, double x, double g)
        {
            var r = new WynikRozkazu();
            if (zabity(sim, potepiony)) { r.odmowy.Add("ten już nie żyje"); return r; }
            foreach (var c in grabarze(sim, ids, r))
            {
                var blad = wydaj(sim, c, x, g, true);
                if (blad != null) { r.odmowy.Add(blad); continue; }
                // stoi dokładnie tam, gdzie go kliknięto (wydaj trzyma rozkaz w granicach tarasu)
                c.polecenie!.x = clamp(x, xa(sim) + OBOK, xb(sim) - OBOK); c.polecenie.g = clamp(g, 0, G_MAX);
                c.polecenie.potepiony = potepiony;
                Dziennik.zapisz(sim, "praca", $"{Dziennik.kto(sim, c)}: rozkaz — zabić potępionego na tarasie i znieść go na mięso", x, World.SURFACE_Y - 1);
                r.przyjeli++;
                break;
            }
            return r;
        }

        /// <summary>Grabarze spośród zaznaczonych (reszta dostaje odmowę: po ludzi z tarasu chodzą grabarze).</summary>
        static List<Creature> grabarze(Sim sim, IReadOnlyList<double> ids, WynikRozkazu r)
        {
            var wynik = new List<Creature>();
            foreach (var id in ids)
            {
                var c = sim.creatureById(id);
                if (c == null || c.dead) continue;
                if (Lud.rolaPostaci(c) != "robotnik") { r.odmowy.Add(Polecenia.odmow(sim, c, "po ludzi z tarasu chodzą grabarze")); continue; }
                if (c.niesieTrup != null || c.glowyNiesie == true) { r.odmowy.Add(Polecenia.odmow(sim, c, "już coś niesie")); continue; }
                wynik.Add(c);
            }
            return wynik;
        }

        /// <summary>Potępiony z tłumu (numer z rysunku) zabity na rozkaz.</summary>
        public static bool zabity(Sim sim, double potepiony) => sim.lud.krag?.powierzchnia?.zabiciPotepieni?.Contains(potepiony) == true;

        /// <summary>Kogo z tłumu ktoś z ludu idzie teraz zabić (numer → miejsce): rysunek trzyma go wtedy w miejscu.</summary>
        public static (double x, double g)? celZabicia(Sim sim, double potepiony)
        {
            foreach (var c in sim.creatures)
                if (!c.dead && c.polecenie is { typ: "taras" } p && p.potepiony == potepiony) return (p.x, p.g ?? 0);
            return null;
        }

        /// <summary>Krok rozkazu z celem: do trupa (bierze go) albo do żywego potępionego (zabija go, potem bierze).</summary>
        static bool poCel(Sim sim, Creature c, Polecenie p, double v)
        {
            var pw = Zapasy.powierzchnia(sim);
            var tx = p.x; var tg = p.g ?? 0;
            var t = p.trupCel is double tid ? Zapasy.trup(sim, tid) : null;
            if (t != null) { tx = t.x; tg = t.g; }
            p.strona ??= c.x >= tx ? 1 : -1;
            var sx = clamp(tx + p.strona.Value * OBOK, xa(sim), xb(sim));
            if (p.trupCel != null)
            {
                if (t == null || t.porcje <= 0)
                {
                    p.trupCel = null; p.na = true;
                    c.zamiar = "trupa już nie ma — stoi na tarasie"; c.zamiarDo = sim.tick + 240;
                    c.y = yNaTarasie(sim, c.x, c.gl ?? 0);
                    return true;
                }
                // trup jeszcze w paszczach (Cerber kończy szarpać) — czeka z dala
                if (sim.tick < t.lezyOd) { idz(sim, c, tx + p.strona.Value * 4, tg, v); c.zamiar = "czeka, aż Cerber puści trupa"; c.zamiarDo = sim.tick + 60; return true; }
                if (p.bierzeOd == null)
                {
                    if (!idz(sim, c, sx, tg, v)) { c.zamiar = "idzie po tarasie po trupa potępionego"; c.zamiarDo = sim.tick + 60; return true; }
                    p.bierzeOd = sim.tick;
                }
                c.face = tx >= c.x ? 1 : -1;
                c.y = yNaTarasie(sim, c.x, c.gl ?? 0);
                if (sim.tick - p.bierzeOd < Zapasy.BIERZE_TIKOW) { c.zamiar = "zarzuca na plecy trupa potępionego"; c.zamiarDo = sim.tick + 60; return true; }
                pw.trupy.Remove(t);
                c.niesieTrup = t.porcje; c.trupWariant = t.wariant;
                // z trupem do liny i w dół; na dole planer zniesie go do rzeźni (Stworzenia.planujZniesienieTrupa)
                c.polecenie = new Polecenie { typ = "zejdz", x = wyjscieX(sim), y = World.SURFACE_Y - 1, g = 0, od = sim.tick };
                c.zamiar = "niesie na plecach trupa potępionego do szybu"; c.zamiarDo = sim.tick + 600;
                return true;
            }
            // na żywego potępionego
            var pid = p.potepiony!.Value;
            if (zabity(sim, pid)) { p.potepiony = null; p.na = true; return true; }
            if (p.zabijaOd == null)
            {
                if (!idz(sim, c, sx, tg, v)) { c.zamiar = "idzie po tarasie zabić potępionego — na mięso"; c.zamiarDo = sim.tick + 60; return true; }
                p.zabijaOd = sim.tick;
                sim.efekt(c.x, c.y - 1, "mysl", "wybacz, bracie");
            }
            c.face = tx >= c.x ? 1 : -1;
            c.y = yNaTarasie(sim, c.x, c.gl ?? 0);
            var od = sim.tick - p.zabijaOd.Value;
            if (od < T_ZABIJA)
            {
                c.zamiar = "zabija potępionego łopatą"; c.zamiarDo = sim.tick + 60;
                if ((sim.tick + c.id) % 30 == 0) sim.spark(tx, yNaTarasie(sim, tx, tg) - 0.6, "blood");
                return true;
            }
            (pw.zabiciPotepieni ??= new List<double>()).Add(pid);
            var nowy = new TrupPotepionego
            {
                id = ++pw.nr, k = pw.k * 1000 + pw.nr, wariant = 0, x = tx, g = tg, zwrot = -p.strona.Value, porcje = Zapasy.porcjiTrupa(0),
                od = sim.tick, zabite = sim.tick, lezyOd = sim.tick, @do = sim.tick + Zapasy.TRUP_LEZY,
            };
            pw.trupy.Add(nowy);
            p.potepiony = null; p.zabijaOd = null;
            p.trupCel = nowy.id; p.bierzeOd = sim.tick;
            sim.gdzie(c.x, c.y).log($"{Dziennik.kto(sim, c)} zabija potępionego na tarasie — będzie mięso.", "praca");
            return true;
        }

        // ───────────────────────────── ciosy ludu

        /// <summary>Broń postaci na tarasie: rycerz — miecz, mnich — księga z dystansu, reszta — pięść i łopata.</summary>
        public static WalkaWzor.Bron bron(string? rola) => rola == "rycerz" ? WalkaWzor.RYCERZ : rola == "pobozny" ? WalkaWzor.KSIEGA : WalkaWzor.LUD;

        /// <summary>
        /// Mnożnik ciosu względem punktu odniesienia broni (jak w dawnej walce): siła postaci przez siłę roli w punkcie
        /// odniesienia — z weteranem, szałem, zbroją i drzewem ulepszeń (Lud.mnoznik); mnich — modlitwa razy drzewo.
        /// </summary>
        public static double silaCiosu(Sim sim, Creature c, string? rola) => rola switch
        {
            "rycerz" => Lud.mnoznik(sim, c, "sila") / WalkaWzor.SILA_RYCERZA,
            "pobozny" => Lud.mnoznik(sim, c, "modlitwa") * DrzewoUlepszen.obrazenia(sim),
            _ => Lud.mnoznik(sim, c, "sila") / WalkaWzor.SILA_LUDU,
        };

        /// <summary>Zasięg broni (kafle od cielska Cerbera).</summary>
        public static double zasieg(string? rola) => rola == "rycerz" ? 1.4 : rola == "pobozny" ? 6 : 0.9;

        /// <summary>
        /// Zamach w rytmie wzoru (czas → trafienie → przerwa): zaczyna, gdy Cerber w zasięgu i minęła przerwa; trafia na
        /// końcu „czasu”, jeśli Cerber dalej w zasięgu. True — jest w walce (zamach albo cios w tym tiku).
        /// </summary>
        static bool bij(Sim sim, Creature c, string? rola)
        {
            var b = bron(rola);
            var d = CerberTarasu.odCielska(sim, c.x, c.gl ?? 0);
            var siega = d <= zasieg(rola) && CerberTarasu.mozeOberwac(sim);
            if (c.zamachTarasOd is double od)
            {
                if (sim.tick - od < b.CzasT) { c.face = CerberTarasu.stan(sim).x >= c.x ? 1 : -1; return true; }
                c.zamachTarasOd = null;
                c.ciosTarasDo = sim.tick + b.PrzerwaT;
                if (d <= zasieg(rola) + 0.6 && CerberTarasu.mozeOberwac(sim))
                {
                    var l = WalkaWzor.Atak(sim, b, silaCiosu(sim, c, rola));
                    CerberTarasu.zran(sim, c, WalkaWzor.O(l, WalkaWzor.P_CERBER));
                }
                return true;
            }
            if (!siega || sim.tick < (c.ciosTarasDo ?? 0)) return false;
            c.zamachTarasOd = sim.tick;
            c.face = CerberTarasu.stan(sim).x >= c.x ? 1 : -1;
            if (rola == "rycerz") Walka.ciecieNaTarasie(sim, c, c.face);
            c.zamiar = rola == "rycerz" ? "tnie Cerbera mieczem" : rola == "pobozny" ? "ciska w Cerbera słowa z księgi" : "tłucze Cerbera łopatą";
            c.zamiarDo = sim.tick + 60;
            return true;
        }
    }
}
