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
//    grabarz pięścią i łopatą, mnich z księgą — z daleka); rycerz i grabarze bez innego rozkazu podchodzą do niego, mnich
//    trzyma się z dala. Gdy Cerber jest blisko, każdy (bez udziału gracza) rzuca mu pył w pysk — co PYL_CO tików — i na
//    chwilę go odstrasza.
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
        /// Krok po tarasie w stronę (tx, tg) z szybkością v (kafle na tik) — y idzie za głębią. True — doszedł.
        /// </summary>
        public static bool idz(Sim sim, Creature c, double tx, double tg, double v)
        {
            tx = clamp(tx, xa(sim), xb(sim)); tg = clamp(tg, 0, G_MAX);
            var g = c.gl ?? 0;
            v *= mnoznikTerenu(sim, c.x, g);
            double dx = tx - c.x, dg = tg - g, d = JS.Hypot(dx, dg);
            if (Math.Abs(dx) > 0.02) c.face = dx > 0 ? 1 : -1;
            bool doszedl;
            if (d <= v) { c.x = tx; g = tg; doszedl = true; }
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
                    c.x += Math.Max(-0.06, Math.Min(0.06, sx - c.x));
                    c.wspina = sim.tick;
                    // rozkaz cofnięty albo inny — schodzi z powrotem
                    if (c.polecenie?.typ != "taras" && c.glowyNiesie != true) { c.taras = "w_dol"; return true; }
                    c.y -= v * STWORZENIA.wspinanie;
                    if (c.y <= World.SURFACE_Y - 1)
                    {
                        postaw(sim, c, sx, 0);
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
            // pył w pysk: bez udziału gracza, gdy Cerber blisko
            CerberTarasu.rzucPyl(sim, c);
            // bije Cerbera, jeśli sięga
            var bije = walka && bij(sim, c, rola);
            // dokąd iść: inny rozkaz niż „taras” (albo niesie głowy) — do liny i w dół
            var wDol = (p != null && p.typ != "taras") || c.glowyNiesie == true;
            // głodny bez rozkazu i bez walki — schodzi coś zjeść
            if (!wDol && p == null && !walka && c.hunger > LUD.glodSam) wDol = true;
            if (wDol)
            {
                if (bije && c.glowyNiesie != true && p?.typ != "idz" && p?.typ != "zejdz") return true;
                if (idz(sim, c, sx, 0, v))
                {
                    c.taras = "w_dol";
                    c.zamiar = c.glowyNiesie == true ? "schodzi po linie z głowami Cerbera — do ołtarza na dnie" : "schodzi po linie do krypty";
                    c.zamiarDo = sim.tick + 600;
                }
                return true;
            }
            // walka: rycerz i grabarze podchodzą do Cerbera (gdy doszli tam, gdzie kazano), mnich trzyma się z dala
            if (walka && (p == null || p.na == true) && !bije && c.zamachTarasOd == null)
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
                    // po łby Cerbera: bierze je przy cielsku i rusza do ołtarza (w tym tiku już niesie — za chwilę zejdzie)
                    if (p.poGlowy == true && OfiaraZGlow.przyLbach(sim, c) && OfiaraZGlow.wez(sim, c) == null)
                        c.zamiar = "podnosi z błota trzy łby Cerbera";
                }
                else { c.zamiar = p.poGlowy == true ? "idzie po tarasie po łby Cerbera" : "idzie po tarasie, gdzie kazałeś"; c.zamiarDo = sim.tick + 60; }
                return true;
            }
            c.y = yNaTarasie(sim, c.x, g);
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
