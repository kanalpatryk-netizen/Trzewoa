// (20.12, prośba użytkownika: „postacie ma się dać wysłać gdziekolwiek w tę głębię”; decyzje z 20.12: „Też rozgrywka”,
// „Światło i mrok”) CHODZENIE W GŁĄB POD ZIEMIĄ. Każda wykuta pustka ma Glebia.GLEBIA kafli w głąb (rysunek:
// Rysunek/Swiat/Glebia3D.cs), a lud chodzi po całej jej posadzce, nie tylko po przednim skraju.
//
// 1. GŁĘBIA POSTACI (Creature.gd): 0 — przedni skraj (przekrój), GLEBIA — tylna ściana. Ruch w bok, w górę i w dół zostaje
//    taki jak był (kafle, drogi, liny); głębia to trzecia współrzędna, po której postać idzie tą samą szybkością co w bok.
// 2. DOKĄD W GŁĄB (cel): na linie, schodach i w drodze na nie — do przodu (lina wisi przy przekroju); z rozkazem gracza
//    z miejscem w głębi (Polecenie.gd: kliknięta posadzka) — tam; przy rzeczy, której używa — tam, gdzie się przy niej staje
//    (zapas przed kubłem, posłanie w sypialni, kowadło, stół, ołtarz, pieczęć, dźwignia, trup w rzeźni); grabarz kuje
//    przodek ze swojego pasa w głębi, pochodnię na skale za plecami wiesza pod tylną ścianą, a po pochodnię idzie tam,
//    gdzie wisi; w walce — na głębokość przeciwnika; bez zajęcia — co jakiś czas inne miejsce, najchętniej w świetle.
// 3. CZAS: idąc w bok, w głąb idzie po drodze; stojąc albo tuż przy celu zajęcia — najpierw dochodzi w głąb (zajęcie
//    czeka), więc droga w głąb kosztuje trochę czasu. Walka nie czeka.
// 4. ŚWIATŁO I MROK: pod ziemią nie ma światła (8.12: tylko taras i sala startowa z dziurą w stropie) poza tym, co
//    powiesili i rozpalili ludzie: pochodnią grabarza na ścianie (świeci kulą KopanieZiemi.ZASIEG_POCHODNI kafli z tej
//    głębokości, na której wisi; zostawiona przygasa), ogniem kuźni i świecą warsztatu przy pracy oraz żarem pieczęci.
//    Kto stoi w mroku, ten kuje, ćwiartuje i modli się wolniej (MROK_PRACA), a obłęd rośnie mu dwa razy szybciej
//    (MROK_OBLED; śpiący mroku nie czuje). Własna pochodnia w ręku (rysunek) tylko oświetla drogę — nie liczy się.
//
// Wszystko liczy się z zapisanego stanu i z ziaren (bez losowania z symulacji). Działa poza łąką samouczka.
using System;
using System.Collections.Generic;
using static Trzewia.Symulacja.Lud;
using static Trzewia.Symulacja.Droga;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class ChodWGlab
    {
        // ───────────────────────────── liczby

        /// <summary>Najbliżej przekroju i najdalej (pod tylną ścianą), gdzie staje postać.</summary>
        public const double OD = 0.3, DO = Glebia.GLEBIA - 0.75;
        /// <summary>Ile kroków drogi naprzód patrzy, czy wchodzi na linę albo schody (wtedy idzie do przodu zawczasu).</summary>
        const int PATRZ_NAPRZOD = 10;
        /// <summary>Wisząc na linie albo stojąc na schodach, do liny dociąga tyle razy szybciej, niż chodzi.</summary>
        const double NA_LINIE_SZYBCIEJ = 3;
        /// <summary>Tak blisko celu w głębi — dość (dalej nie czeka).</summary>
        const double DOSC = 0.12;
        /// <summary>„Przy celu zajęcia”: najwyżej tyle kafli od niego (wtedy najpierw dochodzi w głąb).</summary>
        const double PRZY_CELU = 2.6;
        /// <summary>Bez zajęcia: co tyle tików (z ziarnem postaci) nowe miejsce w głębi.</summary>
        public const double SPACER_CO = 120 * 24;
        /// <summary>Przed rzeczą staje się tyle kafli bliżej przekroju niż ona.</summary>
        const double PRZED = 0.75;
        /// <summary>Postacie dalej od siebie w głąb niż tyle kafli stoją obok siebie — nie rozsuwają się w bok (symulacja i rysunek).</summary>
        public const double ODSTEP_W_GLAB = 0.9;
        /// <summary>Pasy grabarzy przy przodku (kolejny grabarz — następny pas).</summary>
        static readonly double[] PASY = { 1.3, 3.0, 4.6 };

        /// <summary>Mrok: kucie, ćwiartowanie i modlitwa idą tyle razy szybciej, obłęd rośnie tyle razy szybciej.</summary>
        public const double MROK_PRACA = 0.7, MROK_OBLED = 2;
        /// <summary>Zasięg światła (kafle, kulą): pochodnia na ścianie (tyle, ile według grabarza sięga jej światło), żar pieczęci.</summary>
        public const double SWIATLO_POCHODNI = KopanieZiemi.ZASIEG_POCHODNI, SWIATLO_PIECZECI = 7;
        /// <summary>Pochodnia dogasająca (KopanieZiemi.moc) świeci jeszcze co najmniej taką częścią zasięgu, póki nie zgaśnie.</summary>
        const double PRZYGASA_DO = 0.35;

        /// <summary>
        /// Jak cel w głębi wiąże zajęcie. PoDrodze — w głąb idzie się, idąc w bok, a stojąc najpierw dochodzi; PrzyCelu — także
        /// tuż przy celu zajęcia najpierw dochodzi (rzecz w głębi); BezCzekania — w głąb idzie, ale zajęcie nie czeka (walka).
        /// </summary>
        public enum Wiaze { PoDrodze, PrzyCelu, BezCzekania }

        /// <summary>Wyłącznik (testy: porównanie z grą bez chodzenia w głąb).</summary>
        public static bool Wlaczone = true;

        /// <summary>Chodzenie w głąb działa wszędzie poza łąką samouczka (tam pod ziemią rysunek nie ma głębi).</summary>
        public static bool Aktywne(Sim sim) => Wlaczone && !sim.laka;

        /// <summary>Głębia postaci (0 — przedni skraj).</summary>
        public static double glebia(Creature c) => c.gd ?? 0;

        static double clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;
        public static double wPosadzce(double d) => clamp(d, OD, DO);

        /// <summary>Pod ziemią — tam, gdzie wykuta pustka ma głębię (jak Glebia3D.podZiemia).</summary>
        public static bool podZiemia(double y) => y > World.SURFACE_Y + 0.5;

        /// <summary>Czy ta postać chodzi teraz w głąb: żywa, z ludu, pod ziemią, nie na tarasie.</summary>
        public static bool dotyczy(Sim sim, Creature c) =>
            Aktywne(sim) && !c.dead && c.straznik != true && c.gl == null && rolaPostaci(c) != null && podZiemia(c.y);

        /// <summary>Głębia, na której grabarz wiesza pochodnię: na bocznej ścianie — tam, gdzie stoi; na skale za plecami — tylna ściana.</summary>
        public static double glebiaPochodni(Creature c, double strona) =>
            strona == 0 ? Glebia.GLEBIA - 0.15 : clamp(c.gd ?? Glebia.POCHODNIA, OD, Glebia.GLEBIA - 0.3);

        /// <summary>Głębia, na której wisi pochodnia (zapis sprzed głębi — jak dawniej rysunek: blisko przodu albo pod tylną ścianą).</summary>
        public static double glebia(PochodniaScienna p) => p.d ?? (p.strona == 0 ? Glebia.GLEBIA - 0.15 : Glebia.POCHODNIA);

        // ───────────────────────────── krok

        /// <summary>
        /// Na początku kroku postaci (przed stanami, które kończą krok same: lina wiadra, wyprawa po trupa, taras, naprawa
        /// liny, lot): kto wyszedł na taras albo nad ziemię, nie ma głębi; kto idzie na linę albo na niej wisi — dociąga do
        /// przodu (lina wisi przy przekroju).
        /// </summary>
        public static void przed(Sim sim, Creature c)
        {
            if (!Aktywne(sim)) return;
            if (!dotyczy(sim, c))
            {
                if (c.gd != null || c.gdCel != null) { c.gd = null; c.gdCel = null; c.gdX = null; }
                return;
            }
            var wisi = wisiNaLinie(sim, c);
            if (wisi || c.naLinie != null || c.naWiadrze == true || c.taras != null || c.poTrupa != null || c.naprawia != null)
            {
                c.gdCel = Glebia.LINA;
                idzWGlab(sim, c, Glebia.LINA, wisi || c.naLinie != null ? NA_LINIE_SZYBCIEJ : 1);
            }
        }

        /// <summary>
        /// Krok w głąb (przed zajęciem): ustala cel w głębi i idzie ku niemu. True — ten tik postać stoi i idzie w głąb
        /// (zajęcie czeka, aż dojdzie); false — zajęcie toczy się dalej (w drodze w głąb idzie się po drodze).
        /// </summary>
        public static bool krok(Sim sim, Creature c)
        {
            if (!dotyczy(sim, c)) return false;
            var (cel, wiaze) = celWGlebi(sim, c);
            if (cel is double t) c.gdCel = t;
            var szla = c.gdX is double px && Math.Abs(c.x - px) > 0.004;
            c.gdX = c.x;
            var g = c.gd ?? 0;
            var dd = (c.gdCel ?? g) - g;
            if (Math.Abs(dd) < 1e-9) return false;
            var w = sim.world;
            double tx = Math.Floor(c.x), ty = Math.Floor(c.y);
            // w powietrzu (skok, zsuwanie się po ścianie) w głąb się nie chodzi
            if (!w.inb(tx, ty) || !stoi(sim, tx, ty)) return false;
            idzWGlab(sim, c, c.gdCel ?? g, wisiNaLinie(sim, c) ? NA_LINIE_SZYBCIEJ : 1);
            if (Math.Abs(dd) <= DOSC || wiaze == Wiaze.BezCzekania) return false;
            // idzie w bok (i nie jest jeszcze przy celu zajęcia) — w głąb po drodze
            if (szla && !(wiaze == Wiaze.PrzyCelu && przyCeluZajecia(c))) return false;
            return true;
        }

        /// <summary>Jeden krok w głąb ku `cel` (szybkość chodu razy `razy`).</summary>
        static void idzWGlab(Sim sim, Creature c, double cel, double razy)
        {
            var g = c.gd ?? 0;
            var dd = cel - g;
            if (Math.Abs(dd) < 1e-9) return;
            var v = CzasDoJedzenia.szybkosc(sim, c) * razy;
            c.gd = Math.Abs(dd) <= v ? cel : g + Math.Sign(dd) * v;
            if (c.gd == 0 && cel == 0) c.gd = 0;
            c.gdRuchT = sim.tick;
        }

        /// <summary>Wisi na linie albo stoi na schodach drogi wiernych (bez posadzki pod stopami).</summary>
        static bool wisiNaLinie(Sim sim, Creature c)
        {
            var w = sim.world;
            double tx = Math.Floor(c.x), ty = Math.Floor(c.y);
            if (!w.inb(tx, ty)) return false;
            var i = w.idx(tx, ty);
            return (w.lina[i] == 1 || w.schody[i] == 1) && !w.solid(tx, ty + 1);
        }

        /// <summary>Gdzie jest cel zajęcia (rozkaz gracza albo cel pracy).</summary>
        static (double x, double y) celZajecia(Creature c) =>
            c.polecenie is { } p && p.typ != "taras" ? (p.x, p.y) : (c.jx, c.jy);

        static bool przyCeluZajecia(Creature c)
        {
            var (x, y) = celZajecia(c);
            return Math.Abs(c.x - (x + 0.5)) < PRZY_CELU && Math.Abs(c.y - (y + 0.5)) < PRZY_CELU;
        }

        // ───────────────────────────── dokąd w głąb

        /// <summary>
        /// Cel w głębi i jak wiąże zajęcie (Wiaze). Null — zostaje, gdzie jest. Lina i schody wiszą na samym przekroju
        /// (Glebia.LINA); każde inne miejsce — na posadzce (wPosadzce).
        /// </summary>
        public static (double? d, Wiaze wiaze) celWGlebi(Sim sim, Creature c)
        {
            // 1. lina, schody — przy przekroju (także gdy droga zaraz na nie wchodzi)
            if (wisiNaLinie(sim, c) || idzieNaLine(sim, c) || c.job == Job.LINA) return (Glebia.LINA, Wiaze.PrzyCelu);
            // 2. walka: na głębokości przeciwnika (strażnicy, Cerber i zwierzęta stoją przy przekroju); ucieczka — byle dalej
            if (c.job == Job.FIGHT)
                return (wPosadzce(sim.creatureById(sim.target.getOr(c.id, -1)) is { } wrog && !wrog.dead ? wrog.gd ?? 0 : glebia(c)), Wiaze.BezCzekania);
            if (c.job == Job.FLEE) return (null, Wiaze.BezCzekania);
            // 3. grabarz i jego pochodnia: na skale za plecami wiesza ją pod tylną ścianą, po zostawioną idzie tam, gdzie wisi
            if (rolaPostaci(c) == "robotnik" && c.kopFaza != null)
            {
                if (c.kopFaza == "wiesza" && Stworzenia.miejscePochodni(sim.world, c).strona == 0) return (DO, Wiaze.PrzyCelu);
                if (c.kopFaza is "po-pochodnie" or "zdejmuje" && KopanieZiemi.pochodnia(sim, c.pochodnia) is { } p)
                    return (wPosadzce(glebia(p)), Wiaze.PrzyCelu);
            }
            // 4. rozkaz gracza z miejscem w głębi (kliknięta posadzka, przodek kuty z tej głębi)
            if (c.polecenie is { } pol && pol.gd is double pg) return (wPosadzce(pg), Wiaze.PrzyCelu);
            // 5. przy rzeczy, której używa (kubeł na linie — przy przekroju, jak lina)
            if (przyRzeczy(sim, c) is double r) return (r == Glebia.LINA ? r : wPosadzce(r), Wiaze.PrzyCelu);
            // 6. grabarz przy robocie (kuje, ładuje, nosi urobek): swój pas
            if (kuje(c)) return (wPosadzce(pasGrabarza(sim, c)), Wiaze.PoDrodze);
            // 7. bez zajęcia w głębi — spacer
            return (wPosadzce(spacer(sim, c)), Wiaze.PoDrodze);
        }

        /// <summary>Droga przed postacią wchodzi (w pionie) na linę albo schody w najbliższych krokach.</summary>
        static bool idzieNaLine(Sim sim, Creature c)
        {
            var d = c.droga;
            if (d == null || d.Count == 0) return false;
            var w = sim.world;
            var i0 = (int)Math.Max(0, Math.Min(d.Count - 1, c.drogaI ?? 0));
            var prev = w.idx(Math.Floor(c.x), Math.Floor(c.y));
            for (int k = i0; k < d.Count && k < i0 + PATRZ_NAPRZOD; k++)
            {
                var n = d[k];
                if (n < 0 || n >= w.lina.length) break;
                var pion = Math.Floor(n / w.w) != Math.Floor(prev / w.w);
                if (pion && (w.lina[(int)n] == 1 || w.schody[(int)n] == 1 || w.lina[(int)prev] == 1 || w.schody[(int)prev] == 1)) return true;
                prev = n;
            }
            return false;
        }

        /// <summary>Grabarz przy robocie: kuje (rozkaz „kop” albo kopie w pracy) albo jest w fazie kopania (narzędzia, urobek).</summary>
        static bool kuje(Creature c) =>
            rolaPostaci(c) == "robotnik" && (c.kopFaza != null || c.job == Job.DIG || c.polecenie?.typ == "kop");

        /// <summary>Pas grabarza w głębi: kolejny grabarz z ludu — kolejny pas (dwóch kuje ten sam przodek obok siebie).</summary>
        static double pasGrabarza(Sim sim, Creature c)
        {
            var n = 0;
            foreach (var q in sim.creatures)
            {
                if (q == c) break;
                if (!q.dead && rolaPostaci(q) == "robotnik") n++;
            }
            return PASY[n % PASY.Length];
        }

        /// <summary>Przy rzeczy w głębi, której postać teraz używa (albo do której idzie): gdzie przy niej staje. Null — żadnej.</summary>
        static double? przyRzeczy(Sim sim, Creature c)
        {
            var w = sim.world;
            var (cx, cy) = celZajecia(c);
            var rozrzut = (Glebia.los(c.id * 29 + 11) - 0.5) * 1.2;
            // pomieszczenie z rozkazu (praca, sen) albo to, w którym jest cel
            var pom = Pomieszczenia.pomieszczenieId(sim, c.polecenie?.pom) ?? (c.polecenie != null ? Pomieszczenia.pomieszczenieW(sim, cx, cy) : null);
            if (pom != null && pom.gotowe)
            {
                switch (pom.rodzaj)
                {
                    case "sypialnia":
                        {
                            // posłania: kolejni śpiący — kolejne posłanie; reszta na ziemi między nimi
                            var k = 0;
                            foreach (var q in sim.creatures) { if (q == c) break; if (!q.dead && q.polecenie?.pom == pom.id) k++; }
                            return k < Glebia.POSLANIA.Length ? Glebia.POSLANIA[k] : 2.9 + (k % 2 == 0 ? -0.4 : 0.4);
                        }
                    case "kuznia": return Glebia.KOWADLO - PRZED + rozrzut * 0.5;
                    case "warsztat": return Glebia.STOL - PRZED + rozrzut * 0.5;
                }
            }
            // zapas (kubeł, kosz, wór w krypcie albo kubeł na linie): przed nim
            if (c.job == Job.ZAPAS || c.job == Job.EAT || c.tobolekStan != null)
            {
                foreach (var wd in Wiadro.wiadra(sim))
                {
                    if (Math.Abs(wd.x - cx) > 1 || Math.Abs(wd.cel - cy) > 1) continue;
                    return wd.zapas == null ? Glebia.LINA : Glebia.zapasu(wd.id) - PRZED;
                }
            }
            // rzeźnia: przy trupie, którego ćwiartuje
            if (c.rzezniaTrup is double tid)
                foreach (var t in Mieso.trupyWKrypcie(sim)) if (t.id == tid) return Glebia.trupa(t.id) - PRZED;
            // dźwignia bramy w starej komnacie
            if (c.polecenie?.dzwignia == true || c.czynnosc == "ciagnie") return Glebia.DZWIGNIA + rozrzut * 0.6;
            // schody drogi wiernych i kołowrót — przy przekroju, jak lina
            if (c.job == Job.SCHODY || c.budowa != null) return OD;
            // ołtarz w sali: przed nim (rozkaz „do ołtarza”, rytuał)
            var o = w.oltarz;
            if (w.salaOltarza.x1 >= w.salaOltarza.x0 && Math.Abs(cx - o.x) <= 5 && Math.Abs(cy - o.y) <= 1
                && (c.czynnosc is "modli" or "czyta" || (c.polecenie?.typ == "idz" && Math.Abs(c.polecenie.x - o.x) <= 5)))
                return Glebia.OLTARZ - 1.1 + rozrzut;
            // modlitwa w przedsionku nad rdzeniem (i warta przy modlących się): w półkolu, jak przed pieczęcią
            if ((c.job == Job.PIELGRZYM || c.job == Job.WARTA) && Math.Abs(c.x - w.coreX) < 8 && Math.Abs(c.y - w.przedsionekY) < 6)
                return Glebia.PIECZEC - 1.4 + rozrzut;
            // jedzenie niesione komuś (dostawa): tam, gdzie stoi ten głodny
            if (c.job == Job.DOSTAWA && c.dostawaDla is double kto && sim.creatureById(kto) is { } q2 && !q2.dead)
                return q2.gd ?? 0;
            return null;
        }

        /// <summary>
        /// Bez zajęcia w głębi: co SPACER_CO tików inne miejsce (z ziarna postaci). Najchętniej w świetle (ŚWIATŁO I MROK):
        /// jeśli w tym miejscu jest jasno na innej głębokości — idzie tam.
        /// </summary>
        static double spacer(Sim sim, Creature c)
        {
            var okres = Math.Floor((sim.tick + c.id * 977) / SPACER_CO);
            var chce = Glebia.rzecz(c.id * 13 + okres * 7 + 1, 0.6, 4.6);
            if (!wMrokuNa(sim, c, chce)) return chce;
            double? naj = null;
            for (var d = OD; d <= DO + 1e-9; d += 0.5)
                if (!wMrokuNa(sim, c, d) && (naj == null || Math.Abs(d - chce) < Math.Abs(naj.Value - chce))) naj = d;
            return naj ?? chce;
        }

        // ───────────────────────────── światło i mrok

        /// <summary>Czy postać stoi w mroku (liczone raz na tik).</summary>
        public static bool wMroku(Sim sim, Creature c)
        {
            if (!dotyczy(sim, c)) return false;
            if (c.mrokT == sim.tick) return c.mrok;
            c.mrokT = sim.tick;
            c.mrok = wMrokuNa(sim, c, c.gd ?? 0);
            return c.mrok;
        }

        /// <summary>Mnożnik pracy (kopanie, modlitwa, kuźnia, warsztat, budowa schodów): w mroku wolniej.</summary>
        public static double mnoznikPracy(Sim sim, Creature c) => wMroku(sim, c) ? MROK_PRACA : 1;

        /// <summary>Mnożnik narastania obłędu: w mroku szybciej (śpiący mroku nie czuje).</summary>
        public static double mnoznikObledu(Sim sim, Creature c) => wMroku(sim, c) && c.czynnosc != "spi" ? MROK_OBLED : 1;

        /// <summary>Stojący w mroku co tyle tików (z ziarnem postaci) mamrocze „ciemno… ciemno…”.</summary>
        const double MAMROCZE_CO = 120 * 20;
        /// <summary>Co mamrocze postać w mroku (myśl nad głową).</summary>
        public const string MAMROTANIE = "ciemno… ciemno…";

        /// <summary>Krok obłędu (Obled.Krok): kto stoi w mroku, ten co jakiś czas mamrocze (śpiący nie).</summary>
        public static void mamrocze(Sim sim, Creature c)
        {
            if ((sim.tick + c.id * 977) % MAMROCZE_CO != 0 || c.czynnosc == "spi" || !wMroku(sim, c)) return;
            sim.efekt(c.x, c.y - 0.6, "mysl", MAMROTANIE);
        }

        /// <summary>Czy głowa postaci stojącej w tym miejscu na głębokości d byłaby w mroku.</summary>
        static bool wMrokuNa(Sim sim, Creature c, double d) => !jasno(sim, c.x, c.y - 0.7, d);

        /// <summary>
        /// Czy punkt pod ziemią (x, y — kafle, d — głębia) leży w świetle: w sali startowej albo w kuli któregoś ze świateł.
        /// </summary>
        public static bool jasno(Sim sim, double x, double y, double d)
        {
            if (!podZiemia(y + 0.7)) return true;
            var w = sim.world;
            // sala startowa: cała w świetle (dzień z szybu, świece ołtarza, lampy)
            var so = w.salaOltarza;
            if (so.x1 >= so.x0 && x >= so.x0 - 0.5 && x <= so.x1 + 1.5 && y >= so.y0 - 1.5 && y <= so.y1 + 1.5) return true;
            foreach (var s in swiatla(sim))
            {
                double dx = x - s.x, dy = y - s.y, dz = d - s.d;
                if (dx * dx + dy * dy + dz * dz <= s.r * s.r) return true;
            }
            return false;
        }

        /// <summary>Światło pod ziemią: gdzie (kafle), na jakiej głębokości i jak daleko sięga (kulą).</summary>
        public readonly struct Swiatlo
        {
            public readonly double x, y, d, r;
            public Swiatlo(double x, double y, double d, double r) { this.x = x; this.y = y; this.d = d; this.r = r; }
        }

        /// <summary>
        /// Wszystkie światła pod ziemią (poza salą startową, która jest jasna cała): to samo, co widać w mroku na rysunku
        /// (Rysunek/Swiat/Ciemnosc.cs) — bez pochodni w rękach.
        /// </summary>
        public static IEnumerable<Swiatlo> swiatla(Sim sim)
        {
            var w = sim.world;
            // pochodnie grabarzy na ścianach (zostawiona przygasa, dopalając się)
            var st = sim.lud.kopanie;
            if (st != null)
                foreach (var p in st.pochodnie)
                {
                    var moc = Math.Max(PRZYGASA_DO, KopanieZiemi.moc(sim, p));
                    yield return new Swiatlo(p.px, p.py, glebia(p), SWIATLO_POCHODNI * moc);
                }
            // (21.12) pochodnie na słupach zbudowanych schodów — palą się zawsze, na schodach jest jasno
            foreach (var (x, y, _, _) in BudowaSchodow.pochodnieSchodow(sim))
                yield return new Swiatlo(x, y - 0.3, Glebia.LINA, SWIATLO_POCHODNI);
            // pieczęć zejścia żarzy się sama — w komorze rdzenia
            var pm = Pomnik.miejscePomnika(sim);
            yield return new Swiatlo(pm.x, pm.y - 0.5, Glebia.PIECZEC, SWIATLO_PIECZECI);
            // ogień kuźni i świeca warsztatu palą się, póki ktoś przy nich pracuje
            foreach (var pom in sim.pomieszczenia)
            {
                if (!pom.gotowe || (pom.rodzaj != "kuznia" && pom.rodzaj != "warsztat") || !ktosPracuje(sim, pom)) continue;
                var r = Math.Max(pom.w, pom.h) / 2 + (pom.rodzaj == "kuznia" ? 5.5 : 3.6);
                yield return new Swiatlo(pom.x + pom.w / 2, pom.y + pom.h / 2, pom.rodzaj == "kuznia" ? Glebia.POD_SCIANA : Glebia.STOL, r);
            }
        }

        /// <summary>Ktoś pracuje w tym pomieszczeniu (stoi przy stole albo kowadle).</summary>
        public static bool ktosPracuje(Sim sim, Pomieszczenie pom)
        {
            foreach (var c in sim.creatures)
                if (!c.dead && c.czynnosc == "buduje" && c.polecenie?.typ == "praca" && c.polecenie.pom == pom.id) return true;
            return false;
        }
    }
}
