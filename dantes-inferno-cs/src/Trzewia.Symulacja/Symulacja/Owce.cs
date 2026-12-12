// (11.12, prośba użytkownika) OWCE — na łące samouczka zamiast „ludu, który się je” (trupów potępionych z tarasu kręgu):
// „zamiast ludu który się je mają być owce (DOPRACUJ JE)”.
//
// Stado żyje w zagrodzie na prawo od obozu (World.zagroda). Ciężką bramę zagrody podnosi dźwignia (Dzwignia.cs — siła 4);
// póki brama stoi otworem, owce wychodzą paść się między obozem a zagrodą i wracają do środka, gdy się napasą. Przy
// zamkniętej bramie te, które zostały na zewnątrz, pasą się przy niej i beczą, żeby je wpuścić.
//
// Owca: pasie się (łeb w trawie, co chwilę krok dalej), chodzi za stadem, staje i rozgląda się, kładzie się odpocząć, beczy.
// Jagnię trzyma się matki, podskakuje i rośnie (po DOROSNIE jest dorosłą owcą). Gdy stado maleje, rodzą się jagnięta.
// Chodzi tylko po trawie (najwyżej rząd pod dawną linią łąki — w korytarze nie schodzi), wejdzie na stopień, zeskoczy
// o jeden; przed głębszą dziurą i ścianą zawraca. Wilk (Wilk.cs) płoszy stado: owce uciekają od niego z beczeniem.
//
// Mięso: grabarz idzie po owcę (WyprawaPoOwce.cs), łapie ją, zarzyna i niesie na plecach do rzeźni w obozie — dalej jak
// trup w kręgu (Mieso.cs: kładzie, ćwiartuje, niesie mięso do worka). Owcę zagryzioną przez wilka zostawia się na trawie —
// grabarz zabierze ją do rzeźni bez zarzynania (mniej mięsa — wilk zdążył zjeść część). Baranina nie szkodzi głowie
// (Obled.ZjadlTrupa na łące nic nie dokłada).
//
// Ruch owiec idzie z losu gry, ale tylko na łące — w kręgu tego kodu nie ma (Laka.tik).
using System;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Symulacja.Tiles;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Jedna owca (albo jagnię) na łące.</summary>
    public sealed class Owca
    {
        public double id;
        /// <summary>Środek owcy (w poziomie) i rząd kafla, w którym stoi (pod nim trawa); prędkość spadania; zwrot (−1 / 1).</summary>
        public double x, y, vy, face = 1;
        /// <summary>„pasie”, „idzie”, „stoi”, „lezy”, „ucieka”, „trzymana” (łapie ją grabarz), „martwa”.</summary>
        public string stan = "pasie";
        /// <summary>Od kiedy i do kiedy trwa stan; dokąd idzie (kolumna, środek).</summary>
        public double stanOd, stanDo, celX;
        /// <summary>Jagnię: tik narodzin (null — dorosła) i id matki.</summary>
        public double? jagnie, matka;
        /// <summary>Wygląd: 0 — biała, 1 — z czarnym pyskiem, 2 — łaciata, 3 — szara (rysunek).</summary>
        public double wariant;
        /// <summary>Beczy od tego tiku (rysunek: otwarty pysk i „bee”); null — cicho.</summary>
        public double? beczy;
        /// <summary>Zabita: ile mięsa jeszcze w niej jest. Złapana: kto ją trzyma (id z ludu).</summary>
        public double? mieso, kto;
        /// <summary>Przebyta droga (rysunek: krok nóg) i od kiedy pasie się poza zagrodą (wraca, gdy się napasie).</summary>
        public double krok;
        public double? wyszla;
        /// <summary>Jagnię w podskoku — tik początku (rysunek i lot w górę).</summary>
        public double? skok;
    }

    public static class Owce
    {
        /// <summary>Stado na start: tyle dorosłych i tyle jagniąt (w zagrodzie).</summary>
        public const int NA_START = 8, JAGNIAT_NA_START = 2;
        /// <summary>Najwięcej owiec na łące (więcej jagniąt się nie rodzi).</summary>
        public const int NAJWIECEJ = 12;
        /// <summary>Jagnię rodzi się co tyle tików (gdy są co najmniej dwie dorosłe i stado nie jest pełne); dorasta po tylu.</summary>
        public const double JAGNIE_CO = 18000, DOROSNIE = 28800;
        /// <summary>Porcje mięsa z dorosłej owcy i z jagnięcia (człowiek w kręgu: Mieso.Z_CZLOWIEKA = 16).</summary>
        public const double Z_OWCY = 12, Z_JAGNIECIA = 5;
        /// <summary>Kod wariantu trupa niesionego na plecach i leżącego w rzeźni: owca to WARIANT + jej wygląd (rysunek).</summary>
        public const double WARIANT = 10;
        /// <summary>Chód: pasie się, idzie, ucieka (ułamki chodu ludu — Race.GOBLIN 0,115 kafla na tik).</summary>
        public const double V_PASIE = 0.012, V_IDZIE = 0.04, V_UCIEKA = 0.1, V_JAGNIE = 1.15;
        /// <summary>Wilk bliżej niż tyle kafli (w poziomie) — stado ucieka.</summary>
        public const double STRACH = 15;
        /// <summary>Poza zagrodą pasie się co najmniej tyle tików, zanim zechce wracać (przy otwartej bramie).</summary>
        public const double NAPASIE_SIE = 4800;
        /// <summary>Grabarz łapie owcę, zarzyna ją, zarzuca zabitą na plecy (tiki).</summary>
        public const double T_LAPIE = 90, T_ZARZYNA = 420, T_PODNOSI = 150;
        /// <summary>Zabita owca, z której nic już nie zostało, leży jeszcze tyle tików (kości), potem znika.</summary>
        public const double KOSCI_LEZA = 7200;

        public static StanLaki stan(Sim sim) => sim.lud.laka ??= new StanLaki();

        public static List<Owca> wszystkie(Sim sim) => sim.lud.laka?.owce ?? new List<Owca>();

        public static Owca? owca(Sim sim, double? id)
        {
            if (id == null || sim.lud.laka == null) return null;
            foreach (var o in sim.lud.laka.owce) if (o.id == id) return o;
            return null;
        }

        public static bool zywa(Owca o) => o.stan != "martwa";
        public static bool dorosla(Owca o) => o.jagnie == null;

        /// <summary>Ile mięsa da owca (zabita — tyle, ile w niej zostało).</summary>
        public static double miesa(Owca o) => o.stan == "martwa" ? Math.Max(0, o.mieso ?? 0) : dorosla(o) ? Z_OWCY : Z_JAGNIECIA;

        /// <summary>Czy owca jest w zagrodzie.</summary>
        public static bool wZagrodzie(Sim sim, Owca o) => sim.world.wZagrodzie(o.x, o.y);

        /// <summary>Żywe owce (z jagniętami).</summary>
        public static int zywych(Sim sim)
        {
            var n = 0;
            foreach (var o in wszystkie(sim)) if (zywa(o)) n++;
            return n;
        }

        // ───────────────────────────── początek

        /// <summary>Stado w zagrodzie na start łąki (raz).</summary>
        public static void wypuscNaStart(Sim sim)
        {
            var st = stan(sim);
            if (st.owce.Count > 0 || st.stado == true) return;
            st.stado = true;
            var z = sim.world.zagroda;
            if (z.x1 < z.x0) return;
            var szer = z.x1 - z.x0 + 1;
            for (var i = 0; i < NA_START; i++)
            {
                var x = z.x0 + 0.5 + (i + 0.5) * szer / NA_START + sim.rng.range(-0.3, 0.3);
                var o = nowa(sim, x, z.y1, null);
                o.stan = i % 3 == 0 ? "lezy" : "pasie";
                o.stanDo = sim.tick + sim.rng.range(300, 1500);
            }
            for (var i = 0; i < JAGNIAT_NA_START; i++)
            {
                var m = st.owce[1 + i * 4];
                var j = nowa(sim, m.x + 0.8, m.y, m.id);
                j.jagnie = sim.tick - DOROSNIE * 0.3;
            }
        }

        static Owca nowa(Sim sim, double x, double y, double? matka)
        {
            var st = stan(sim);
            var o = new Owca
            {
                id = ++st.nr, x = x, y = y, face = sim.rng.chance(0.5) ? 1 : -1, stan = "pasie", stanOd = sim.tick, stanDo = sim.tick + 300,
                celX = x, wariant = sim.rng.@int(4), matka = matka, krok = sim.rng.range(0, 10),
            };
            if (matka != null) { o.jagnie = sim.tick; var m = owca(sim, matka); if (m != null) o.wariant = sim.rng.chance(0.7) ? m.wariant : o.wariant; }
            st.owce.Add(o);
            return o;
        }

        // ───────────────────────────── teren

        /// <summary>Czy w kolumnie `x` owca stoi w rzędzie `y` na czymś litym.</summary>
        static bool stoi(World w, double x, double y) => w.passable(x, y) && !w.passable(x, y + 1);

        /// <summary>
        /// Rząd, w którym owca stanie, wchodząc do kolumny `nx` z rzędu `y`: ten sam, stopień wyżej albo niżej. Null — ściana
        /// wyższa niż stopień, dziura głębsza niż o jeden (owca zawraca) albo zejście pod trawę (owce nie wchodzą w korytarze).
        /// `skok` (wilk) — wolno zeskoczyć głębiej.
        /// </summary>
        public static double? rzad(Sim sim, double nx, double y, double skok = 1)
        {
            var w = sim.world;
            if (nx < 2 || nx >= w.w - 2) return null;
            y = Math.Floor(y);
            double r;
            if (w.passable(nx, y))
            {
                r = y;
                var k = 0;
                while (w.passable(nx, r + 1)) { r++; if (++k > skok) return null; }
            }
            else if (w.passable(nx, y - 1)) r = y - 1;
            else return null;
            // pod trawę nie schodzą: najwyżej rząd niżej niż stało się na łące
            if (r > w.surface[(int)nx]) return null;
            return r;
        }

        /// <summary>Dokąd da się dojść od (x, y) w stronę `kier`: ostatnia kolumna (środek) przed przeszkodą, nie dalej niż `max`.</summary>
        public static double zasieg(Sim sim, double x, double y, double kier, double max, double skok = 1)
        {
            double cx = Math.Floor(x), cy = Math.Floor(y);
            for (var k = 1; k <= max; k++)
            {
                var r = rzad(sim, cx + kier, cy, skok);
                if (r == null) break;
                cx += kier; cy = r.Value;
            }
            return cx + 0.5;
        }

        // ───────────────────────────── krok stada

        /// <summary>Krok stada — co tik, z Laka.tik.</summary>
        public static void tik(Sim sim)
        {
            var st = stan(sim);
            if (st.stado != true) wypuscNaStart(sim);
            // kto porzucił wyprawę po owcę (głód, rozkaz) — puszcza ją
            Stworzenia.pilnujWypraw(sim);
            var lista = st.owce;
            if (lista.Count == 0) return;
            var wilk = Wilk.wilk(sim);
            var brama = Brama.stanBramy(sim);
            var otwarta = brama.wolne && brama.otwarcie >= Nastawy.NastawyLoch.BRAMA.czolgaOd;
            // środek stada: osobno w zagrodzie i na zewnątrz
            double sumW = 0, nW = 0, sumZ = 0, nZ = 0;
            foreach (var o in lista)
            {
                if (!zywa(o) || o.stan == "trzymana") continue;
                if (wZagrodzie(sim, o)) { sumW += o.x; nW++; } else { sumZ += o.x; nZ++; }
            }
            double srodekW = nW > 0 ? sumW / nW : (sim.world.zagroda.x0 + sim.world.zagroda.x1 + 1) / 2;
            double srodekZ = nZ > 0 ? sumZ / nZ : sim.world.brama.x0 - 6;
            for (var i = 0; i < lista.Count; i++)
            {
                var o = lista[i];
                if (o.stan == "martwa") { opadaj(sim, o); continue; }
                krok(sim, o, wilk, otwarta, wZagrodzie(sim, o) ? srodekW : srodekZ);
            }
            // jagnięta dorastają, rodzą się nowe
            foreach (var o in lista) if (o.jagnie is double j && zywa(o) && sim.tick - j >= DOROSNIE) { o.jagnie = null; o.matka = null; }
            if (sim.tick >= (st.jagnieT ?? 0) + JAGNIE_CO && sim.tick % 60 == 0) urodz(sim, st);
            // zjedzone do kości znikają
            lista.RemoveAll(o => o.stan == "martwa" && (o.mieso ?? 0) <= 0 && sim.tick - o.stanOd > KOSCI_LEZA && o.kto == null);
        }

        static void urodz(Sim sim, StanLaki st)
        {
            st.jagnieT = sim.tick;
            var dorosle = new List<Owca>();
            foreach (var o in st.owce) if (zywa(o) && dorosla(o) && o.stan != "trzymana" && o.stan != "ucieka") dorosle.Add(o);
            if (dorosle.Count < 2 || zywych(sim) >= NAJWIECEJ) return;
            var m = dorosle[sim.rng.@int(dorosle.Count)];
            var j = nowa(sim, m.x - m.face * 0.7, m.y, m.id);
            j.stan = "stoi"; j.stanDo = sim.tick + 600;
            m.stan = "lezy"; m.stanOd = sim.tick; m.stanDo = sim.tick + 1200; m.beczy = sim.tick;
            sim.gdzie(m.x, m.y).log(wZagrodzie(sim, m) ? "W zagrodzie urodziło się jagnię." : "Na łące urodziło się jagnię.", "swiat", "jagnie",
                n => $"Na łące urodziło się już {JS.S(n)} jagniąt.");
        }

        /// <summary>Zabita owca: spada na ziemię, gdy wykopano pod nią trawę.</summary>
        static void opadaj(Sim sim, Owca o)
        {
            if (o.kto != null) return;
            var w = sim.world;
            double x = Math.Floor(o.x);
            for (var k = 0; k < 40 && w.passable(x, Math.Floor(o.y) + 1); k++) o.y = Math.Floor(o.y) + 1;
        }

        static void zmien(Sim sim, Owca o, string stan, double ile)
        {
            o.stan = stan; o.stanOd = sim.tick; o.stanDo = sim.tick + ile;
        }

        static void krok(Sim sim, Owca o, Creature? wilk, bool otwarta, double srodek)
        {
            var w = sim.world;
            var rng = sim.rng;
            // spada (wykopano trawę spod nóg) — do najbliższej podłogi
            if (o.stan != "trzymana" && w.passable(Math.Floor(o.x), Math.Floor(o.y) + 1))
            {
                o.vy = Math.Min(0.5, o.vy + 0.03);
                o.y += o.vy;
                if (!w.passable(Math.Floor(o.x), Math.Floor(o.y) + 1)) { o.y = Math.Floor(o.y); o.vy = 0; o.beczy = sim.tick; }
                return;
            }
            // jagnię w podskoku
            if (o.skok is double sk && sim.tick - sk > 36) o.skok = null;
            if (o.stan == "trzymana")
            {
                var kto = o.kto is double k ? sim.creatureById(k) : null;
                if (kto == null || kto.dead || kto.owcaCel != o.id) { o.kto = null; zmien(sim, o, "stoi", 300); o.beczy = sim.tick; }
                else if ((sim.tick - o.stanOd) % 150 == 0) o.beczy = sim.tick;
                return;
            }
            var mlode = o.jagnie != null;
            // wilk blisko — ucieka od niego (w zagrodzie — na drugi koniec zagrody)
            if (wilk != null && Math.Abs(wilk.x - o.x) < STRACH && Math.Abs(wilk.y - o.y) < 7 && wilk.wilkStan != "ucieka")
            {
                if (o.stan != "ucieka" || sim.tick % 40 == o.id % 40)
                {
                    var kier = o.x >= wilk.x ? 1 : -1;
                    var dokad = zasieg(sim, o.x, o.y, kier, 30);
                    // przyparta do ściany — próbuje w drugą stronę, byle dalej od wilka
                    if (Math.Abs(dokad - o.x) < 1.5) { var inna = zasieg(sim, o.x, o.y, -kier, 30); if (Math.Abs(inna - wilk.x) > Math.Abs(dokad - wilk.x) + 2) dokad = inna; }
                    if (o.stan != "ucieka") o.beczy = sim.tick;
                    o.celX = dokad; zmien(sim, o, "ucieka", 240);
                }
                if (rng.chance(0.012)) o.beczy = sim.tick;
                idz(sim, o, V_UCIEKA * (mlode ? V_JAGNIE : 1));
                return;
            }
            if (o.stan == "ucieka" && sim.tick < o.stanDo) { idz(sim, o, V_UCIEKA * 0.7 * (mlode ? V_JAGNIE : 1)); return; }
            // beczenie z rzadka (jagnię z dala od matki — częściej)
            var matka = mlode ? owca(sim, o.matka) : null;
            var zgubione = matka != null && zywa(matka) && Math.Abs(matka.x - o.x) > 4;
            if (rng.chance(zgubione ? 0.004 : 0.0007)) o.beczy = sim.tick;
            if (o.stan == "idzie" || o.stan == "wraca")
            {
                if (idz(sim, o, V_IDZIE * (mlode ? V_JAGNIE : 1)) || sim.tick >= o.stanDo) zmien(sim, o, rng.chance(0.7) ? "pasie" : "stoi", rng.range(300, 900));
                return;
            }
            if (o.stan == "pasie")
            {
                // łeb w trawie: co chwilę drobny krok naprzód
                if ((sim.tick + o.id * 13) % 240 < 50) idz(sim, o, V_PASIE, false);
                if (sim.tick < o.stanDo) return;
            }
            else if (sim.tick < o.stanDo)
            {
                // jagnię baraszkuje: podskakuje w miejscu
                if (mlode && o.stan == "stoi" && o.skok == null && rng.chance(0.006)) o.skok = sim.tick;
                return;
            }
            nowyZamiar(sim, o, otwarta, srodek, matka);
        }

        /// <summary>Co dalej: pasie się, idzie za stadem (wychodzi z zagrody / wraca do niej), staje albo się kładzie.</summary>
        static void nowyZamiar(Sim sim, Owca o, bool otwarta, double srodek, Owca? matka)
        {
            var w = sim.world; var rng = sim.rng;
            var z = w.zagroda; var b = w.brama;
            var wSrodku = wZagrodzie(sim, o);
            // jagnię za matką
            if (matka != null && zywa(matka) && Math.Abs(matka.x - o.x) > 1.6)
            {
                o.celX = matka.x - matka.face * 0.8;
                zmien(sim, o, "idzie", 900);
                return;
            }
            var los = rng.next();
            if (!wSrodku && o.wyszla == null) o.wyszla = sim.tick;
            if (wSrodku) o.wyszla = null;
            // przy otwartej bramie: z zagrody wychodzą paść się na zewnątrz, a napasione wracają
            if (otwarta && wSrodku && dorosla(o) && los < 0.3)
            {
                o.celX = b.x0 - 2 - rng.range(0, 11);
                zmien(sim, o, "idzie", 2400);
                return;
            }
            if (otwarta && !wSrodku && o.wyszla is double wy && sim.tick - wy > NAPASIE_SIE && los < 0.35)
            {
                o.celX = rng.range(z.x0 + 0.5, z.x1 + 0.5);
                zmien(sim, o, "wraca", 2400);
                return;
            }
            if (los < 0.55)
            {
                zmien(sim, o, "pasie", rng.range(600, 1800));
                return;
            }
            if (los < 0.8)
            {
                // krok za stadem — w zagrodzie po zagrodzie, poza nią po pastwisku przy bramie
                double cel;
                if (wSrodku) cel = Math.Max(z.x0 + 0.6, Math.Min(z.x1 + 0.4, srodek + rng.range(-4, 4)));
                else
                {
                    cel = srodek + rng.range(-5, 5);
                    // zamknięta brama: czekają przy niej
                    if (!otwarta && rng.chance(0.35)) cel = b.x0 - 1.5 - rng.range(0, 3);
                    cel = Math.Min(b.x0 - 0.6, cel);
                }
                // nie w tę samą kępę, co sąsiadka
                foreach (var q in wszystkie(sim)) if (q != o && zywa(q) && Math.Abs(q.x - cel) < 0.7) cel += rng.chance(0.5) ? 0.9 : -0.9;
                o.celX = cel;
                zmien(sim, o, "idzie", 1800);
                return;
            }
            if (los < 0.92) { zmien(sim, o, "stoi", rng.range(240, 720)); if (rng.chance(0.3)) o.face = -o.face; return; }
            zmien(sim, o, "lezy", rng.range(1500, 3600));
        }

        /// <summary>Krok w stronę o.celX (true — doszła albo dalej się nie da).</summary>
        static bool idz(Sim sim, Owca o, double v, bool doCelu = true)
        {
            var dx = o.celX - o.x;
            if (doCelu && Math.Abs(dx) < 0.15) return true;
            var kier = doCelu ? (dx > 0 ? 1 : -1) : o.face;
            o.face = kier;
            var krok = doCelu ? Math.Min(v, Math.Abs(dx)) : v;
            var nx = o.x + kier * krok;
            double kol = Math.Floor(o.x), nkol = Math.Floor(nx + kier * 0.35);
            if (nkol != kol)
            {
                var r = rzad(sim, nkol, o.y);
                if (r == null) { o.celX = o.x; return true; }
                if (Math.Floor(nx) != kol) o.y = r.Value;
            }
            o.x = nx;
            o.krok += krok;
            return false;
        }

        // ───────────────────────────── ubój

        /// <summary>Owce, po które grabarz może teraz iść: żywe dorosłe (jagnięta, gdy innych nie ma) i zagryzione z mięsem.</summary>
        public static List<Owca> doUboju(Sim sim, Creature c)
        {
            var zajete = new HashSet<double>();
            foreach (var q in sim.creatures) if (!q.dead && q != c && q.owcaCel is double id) zajete.Add(id);
            var @out = new List<Owca>();
            var dorosle = false;
            foreach (var o in wszystkie(sim)) if (zywa(o) && dorosla(o) && o.stan != "trzymana") { dorosle = true; break; }
            foreach (var o in wszystkie(sim))
            {
                if (zajete.Contains(o.id) || o.stan == "trzymana") continue;
                if (o.stan == "martwa" ? (o.mieso ?? 0) <= 0 || o.kto != null : !dorosla(o) && dorosle) continue;
                // zagryzionej nie zabiera się wilkowi spod pyska
                if (o.stan == "martwa" && Wilk.wilk(sim) is { } wl && wl.wilkStan == "je" && wl.wilkOwca == o.id) continue;
                @out.Add(o);
            }
            // najpierw zagryzione (mięso się marnuje), potem żywe
            @out.Sort((a, b) => (a.stan == "martwa" ? 0 : 1).CompareTo(b.stan == "martwa" ? 0 : 1));
            return @out;
        }

        /// <summary>Grabarz doszedł do owcy — łapie ją (żywa stoi w miejscu, beczy).</summary>
        public static void zlap(Sim sim, Owca o, Creature c)
        {
            if (o.stan != "martwa") { o.stan = "trzymana"; o.stanOd = sim.tick; o.beczy = sim.tick; o.face = c.x < o.x ? -1 : 1; }
            o.kto = c.id;
        }

        /// <summary>Puszcza owcę (rozkaz, głód, napad) — żywa ucieka kawałek, zabita leży dalej.</summary>
        public static void pusc(Sim sim, Owca o)
        {
            o.kto = null;
            if (o.stan == "trzymana") { o.celX = zasieg(sim, o.x, o.y, o.face, 4); zmien(sim, o, "ucieka", 200); o.beczy = sim.tick; }
        }

        /// <summary>Zarżnięta (albo zagryziona) owca idzie na plecy grabarza: znika z łąki, grabarz niesie jej mięso.</summary>
        public static void naPlecy(Sim sim, Owca o, Creature c)
        {
            var ile = miesa(o);
            stan(sim).zabitych++;
            wszystkie(sim).Remove(o);
            c.niesieTrup = Math.Max(1, ile);
            c.trupWariant = WARIANT + o.wariant + (dorosla(o) ? 0 : 4);
        }

        /// <summary>Zarżnięta przez grabarza: krew na trawie, kronika.</summary>
        public static void zarznij(Sim sim, Owca o, Creature c)
        {
            var mlode = !dorosla(o);
            o.stan = "martwa"; o.stanOd = sim.tick; o.mieso = mlode ? Z_JAGNIECIA : Z_OWCY; o.beczy = null;
            for (var k = 0; k < 6; k++) sim.spark(o.x + sim.rng.range(-0.4, 0.4), o.y + 0.7, "hit");
            sim.gdzie(o.x, o.y).log(mlode ? "Grabarz zarżnął jagnię — zaniesie je do rzeźni." : "Grabarz zarżnął owcę — zaniesie ją do rzeźni.", "swiat", "owca-zarznieta",
                n => $"Zarżnięto już {JS.S(n)} owiec.");
        }

        /// <summary>Wilk zagryzł owcę (Wilk.cs): leży na trawie, wilk ją je.</summary>
        public static void zagryziona(Sim sim, Owca o)
        {
            if (o.kto is double k && sim.creatureById(k) is { } c && c.owcaCel == o.id) { c.owcaCel = null; c.owcaFaza = null; c.jt = 0; }
            o.kto = null;
            o.stan = "martwa"; o.stanOd = sim.tick; o.mieso = dorosla(o) ? Z_OWCY : Z_JAGNIECIA; o.beczy = null;
            for (var i = 0; i < 8; i++) sim.spark(o.x + sim.rng.range(-0.5, 0.5), o.y + 0.6, "hit");
            sim.gdzie(o.x, o.y).log(dorosla(o) ? "Wilk zagryzł owcę!" : "Wilk zagryzł jagnię!", "krew", "owca-zagryziona", n => $"Wilk zagryzł już {JS.S(n)} owiec.");
        }
    }
}
