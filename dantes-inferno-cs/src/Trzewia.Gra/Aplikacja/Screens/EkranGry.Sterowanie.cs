// 1.12 (prośba użytkownika: „po kliknięciu w jakąś postać domyślnie ma być włączony tryb kontrolowania jej i używania
// wtedy każdej z perek danej postaci; można przełączać widok okna postaci i samodzielnego kontrolowania klikając Q”):
// samodzielne sterowanie jedną postacią ludu. Kliknięcie postaci na mapie zaznacza ją i od razu oddaje ci ją w ręce:
// WASD albo strzałki — idzie (lina, schody, stopień w górę i w dół; robotnik wskazaną stroną w skałę — kuje), cyfry
// 1–9 — jej możliwości („perki” z okna postaci) z paska sterowania na dole płyty, kamera idzie za nią. Q przełącza na
// jej okno (dawne okno postaci: rozkazy myszą) i z powrotem. Ramka, medaliony ról i Shift+klik zaznaczają jak dawniej
// (okno postaci, bez sterowania).
//
// Sterowanie nie zmienia symulacji: ruch to zwykłe rozkazy „idź tam” / „kop tam” (Symulacja/Polecenia.cs) wydawane co
// kilka kafli w stronę, w którą trzymasz klawisz — postać chodzi tymi samymi drogami co na rozkaz myszą, je, gdy jest
// głodna, i sama walczy z Cerberem. Puszczony klawisz — staje tam, gdzie jest, i czeka.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranGry
    {
        /// <summary>Id postaci pod bezpośrednim sterowaniem gracza (null — sterowanie wyłączone: okno postaci albo nikt nie zaznaczony).</summary>
        double? sterowany;
        /// <summary>Trzymane kierunki ruchu (klawisze WASD i strzałki): "lewo", "prawo", "gora", "dol".</summary>
        readonly HashSet<string> trzymaneKierunki = new HashSet<string>();
        /// <summary>Ostatni rozkaz ruchu wydany przez sterowanie i kierunek, w którym go wydano (płynny marsz bez szarpania).</summary>
        Polecenie? rozkazSterowania;
        (int dx, int dy) kierunekRozkazu;
        /// <summary>W poprzedniej klatce trzymano kierunek — po puszczeniu postać staje.</summary>
        bool ruchTrwal;
        /// <summary>Kiedy (czas ekranu) ostatnio mówiliśmy o zablokowanym ruchu — odmowa nie piszczy co klatkę.</summary>
        double odmowaRuchuT = -1e9;
        /// <summary>Cel, którego postać nie przyjęła, i kiedy — szukanie drogi do niego nie powtarza się co klatkę.</summary>
        (double x, double y, double t)? odrzuconyCel;
        /// <summary>
        /// Rozkaz ze sterowania, na który postać nie odpowiada głosem (dalsze kroki marszu i „stój” po puszczeniu klawisza) —
        /// potwierdza tylko pierwszy rozkaz po wciśnięciu kierunku (EkranGry.Krok.cs: glosyLudu).
        /// </summary>
        Polecenie? cichyRozkaz;
        /// <summary>Ile kafli przed siebie sięga jeden rozkaz ruchu (postać staje kafel przed celem — musi być dalej).</summary>
        const int ZASIEG_KROKU = 4;
        /// <summary>Gdy do celu zostało mniej niż tyle kafli, sterowanie wyznacza następny (marsz się nie urywa).</summary>
        const double PONOW_PRZED = 1.6;

        /// <summary>Czy gracz steruje teraz postacią (dla samouczka i testów).</summary>
        public bool sterujesz => sterowanaPostac() != null;

        /// <summary>(12.12) Postać pod sterowaniem (samouczek śledzi, czy ruszyła) — null, gdy nikim nie sterujesz.</summary>
        public Creature? postacSterowana => sterowanaPostac();

        /// <summary>(12.12) Odznacza wszystkich i gasi sterowanie (samouczek na początku rozdziału).</summary>
        public void odznaczWszystkich() => odznacz();

        /// <summary>Postać pod sterowaniem — żywa, z ludu i wciąż zaznaczona (inaczej sterowanie gaśnie).</summary>
        Creature? sterowanaPostac()
        {
            if (sterowany == null) return null;
            var c = sim.creatureById(sterowany.Value);
            if (c == null || c.dead || SLud.rolaPostaci(c) == null || !zaznaczeni.Contains(c.id) || zaznaczeni.Count != 1)
            {
                wylaczSterowanie();
                return null;
            }
            return c;
        }

        /// <summary>Przejmuje postać: kamera idzie za nią, klawisze ruchu i cyfry są jej.</summary>
        void wlaczSterowanie(Creature c)
        {
            sterowany = c.id;
            trzymaneKierunki.Clear();
            rozkazSterowania = null; ruchTrwal = false;
            recznaKamera = false;
            nasluch?.Invoke(new ZdarzenieGry { typ = "sterowanie", stoi = true });
            dirty = true;
        }

        /// <summary>Koniec sterowania (zaznaczenie zostaje — wtedy widać okno postaci).</summary>
        void wylaczSterowanie()
        {
            if (sterowany == null) return;
            sterowany = null;
            trzymaneKierunki.Clear();
            rozkazSterowania = null; ruchTrwal = false;
            nasluch?.Invoke(new ZdarzenieGry { typ = "sterowanie", stoi = false });
            dirty = true;
        }

        /// <summary>
        /// Q: sterowanie ↔ okno postaci; z grupą przejmuje pierwszą zaznaczoną postać, bez zaznaczenia — tylko dźwięk odmowy.
        /// (2.12: bez napisów pomocniczych „WASD albo strzałki…” — usunięte na prośbę użytkownika.)
        /// </summary>
        public void przelaczSterowanie()
        {
            if (sim.ending != null) return;
            if (sterowanaPostac() is { } c)
            {
                wylaczSterowanie();
                app.gesty.klik();
                return;
            }
            var lud = zaznaczeniZywi();
            if (lud.Count == 0) { app.gesty.odmowa(); return; }
            var kto = lud[0];
            if (lud.Count > 1) zaznacz(new List<double> { kto.id });
            wlaczSterowanie(kto);
            app.gesty.klik();
        }

        // ------------------------------------------------------------------ klawisze

        /// <summary>Klawisz → kierunek ruchu (WASD — po fizycznym położeniu klawisza; strzałki) albo null.</summary>
        static string? kierunekKlawisza(Klawisz e)
        {
            switch (e.code)
            {
                case "KeyW": case "ArrowUp": return "gora";
                case "KeyS": case "ArrowDown": return "dol";
                case "KeyA": case "ArrowLeft": return "lewo";
                case "KeyD": case "ArrowRight": return "prawo";
            }
            switch (e.key)
            {
                case "w": case "W": case "ArrowUp": return "gora";
                case "s": case "S": case "ArrowDown": return "dol";
                case "a": case "A": case "ArrowLeft": return "lewo";
                case "d": case "D": case "ArrowRight": return "prawo";
            }
            return null;
        }

        /// <summary>
        /// Klawisze sterowania — przed przypisaniami (WASD to tu ruch, nie medaliony ról; cyfry — możliwości postaci, nie
        /// ryty). Zwraca true, gdy klawisz poszedł do sterowania.
        /// </summary>
        bool klawiszSterowania(Klawisz e)
        {
            // (także przy otwartym oknie ołtarza i zapiskach: WASD nie może wtedy nagle zaznaczyć ról i zgasić sterowania)
            if (e.ctrlKey || e.altKey || e.metaKey || sim.ending != null) return false;
            if (sterowanaPostac() == null) return false;
            var k = kierunekKlawisza(e);
            if (k != null)
            {
                trzymaneKierunki.Add(k);
                // ruch wraca kamerę do postaci, nawet jeśli ją przesunąłeś
                recznaKamera = false;
                return true;
            }
            if (e.key.Length == 1 && e.key[0] >= '1' && e.key[0] <= '9')
            {
                if (!e.repeat) uzyjMozliwosci(e.key[0] - '1');
                return true;
            }
            return false;
        }

        /// <summary>Puszczony klawisz kierunku — kierunek przestaje działać (puszczać wolno zawsze, także w filmie i pauzie).</summary>
        public override void klawiszPuszczony(Klawisz e)
        {
            var k = kierunekKlawisza(e);
            if (k != null) trzymaneKierunki.Remove(k);
            klawiszPuszczony(e.key);
        }

        /// <summary>Cyfra na pasku sterowania: n-ta możliwość postaci (ta sama lista i te same skutki co w oknie postaci).</summary>
        void uzyjMozliwosci(int n)
        {
            var c = sterowanaPostac();
            if (c == null) return;
            var lista = OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { c });
            if (n < 0 || n >= lista.Count)
            {
                ui.say(lista.Count == 0 ? "Teraz nie ma nic do wyboru — idź tam, gdzie trzeba." : $"Ma tylko {Js.Js.S(lista.Count)} {(lista.Count == 1 ? "możliwość" : "możliwości")}.", sim.tick);
                app.gesty.odmowa();
                return;
            }
            // rozkaz z możliwości zastępuje marsz — trzymany kierunek go nie nadpisze, póki go nie puścisz i nie wciśniesz znów
            trzymaneKierunki.Clear(); ruchTrwal = false; rozkazSterowania = null;
            wykonajMozliwosc(lista[n].akcja);
        }

        // ------------------------------------------------------------------ ruch

        /// <summary>Kierunek z trzymanych klawiszy (przeciwne się znoszą).</summary>
        (int dx, int dy) kierunekRuchu()
        {
            int dx = (trzymaneKierunki.Contains("prawo") ? 1 : 0) - (trzymaneKierunki.Contains("lewo") ? 1 : 0);
            int dy = (trzymaneKierunki.Contains("dol") ? 1 : 0) - (trzymaneKierunki.Contains("gora") ? 1 : 0);
            return (dx, dy);
        }

        /// <summary>Cel jednego kroku sterowania: kafel, do którego postać ma iść (albo lity kafel, który robotnik ma kuć).</summary>
        sealed class CelRuchu { public double x, y; public bool kuj; }

        /// <summary>
        /// Dokąd iść, trzymając kierunek (dx, dy): po podłodze do {ZASIEG_KROKU} kafli (stopień w górę i do dwóch w dół),
        /// po linie i schodach w górę i w dół, w dół z krawędzi; robotnik w skałę przed sobą (pod sobą, nad sobą) — kuje.
        /// Null — tędy nie przejdzie (`powod` mówi dlaczego).
        /// </summary>
        CelRuchu? celRuchu(Creature c, int dx, int dy, out string powodOdmowy)
        {
            var cel = celRuchuIPowod(c, dx, dy);
            powodOdmowy = cel.powod;
            return cel.cel;
        }

        (CelRuchu? cel, string powod) celRuchuIPowod(Creature c, int dx, int dy)
        {
            var w = sim.world;
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            var kuje = SLud.rolaPostaci(c) == "robotnik";
            bool wolne(double x, double y) => w.inb(x, y) && w.passable(x, y) && w.magma[w.idx(x, y)] == 0;
            bool stoiTu(double x, double y) => wolne(x, y) && Droga.stoi(sim, x, y);
            bool doKucia(double x, double y) => kuje && w.inb(x, y) && w.solid(x, y) && w.hardness(x, y) > 0 && w.get(x, y) != T.CORE;
            var powod = "";

            // w bok (z ukosem: najpierw ukos, a gdy się nie da — prosto w bok)
            CelRuchu? wBok(int kx)
            {
                double x = cx, y = cy; var krokow = 0;
                for (var k = 0; k < ZASIEG_KROKU; k++)
                {
                    var nx = x + kx;
                    if (stoiTu(nx, y)) { x = nx; krokow++; continue; }
                    // stopień w górę: nad głową wolno, a obok kafel wyżej, na którym się stoi
                    if (!wolne(nx, y) && wolne(x, y - 1) && stoiTu(nx, y - 1)) { x = nx; y--; krokow++; continue; }
                    // w dół: obok pusto, podłoga najwyżej dwa kafle niżej
                    if (wolne(nx, y))
                    {
                        var zszedl = false;
                        for (var d = 1; d <= 2 && wolne(nx, y + d - 1); d++)
                            if (stoiTu(nx, y + d)) { x = nx; y += d; krokow++; zszedl = true; break; }
                        if (zszedl) continue;
                    }
                    break;
                }
                if (krokow > 0) return new CelRuchu { x = x, y = y };
                var bx = cx + kx;
                if (doKucia(bx, cy)) return new CelRuchu { x = bx, y = cy, kuj = true };
                powod = wolne(bx, cy) ? "dalej przepaść" : kuje ? "tej skały nie ruszy" : "dalej lita skała — kuć umie tylko " + "grabarz";
                return null;
            }

            // w górę: po linie i schodach, na półkę obok (w stronę ukosu albo twarzy); robotnik kuje nad sobą i stopień
            CelRuchu? wGore(int kx)
            {
                // (kafel nad głową, na którym się stoi, to lina albo schody — pod nim jest przecież pustka, w której stoi postać)
                double y = cy; var n = 0;
                while (n < ZASIEG_KROKU && stoiTu(cx, y - 1)) { y--; n++; }
                if (n > 0) return new CelRuchu { x = cx, y = y };
                var strona = kx != 0 ? kx : (c.face < 0 ? -1 : 1);
                if (wolne(cx, cy - 1) && stoiTu(cx + strona, cy - 1)) return new CelRuchu { x = cx + strona, y = cy - 1 };
                if (doKucia(cx, cy - 1)) return new CelRuchu { x = cx, y = cy - 1, kuj = true };
                if (wolne(cx, cy - 1) && doKucia(cx + strona, cy - 1)) return new CelRuchu { x = cx + strona, y = cy - 1, kuj = true };
                powod = kuje ? "tu w górę nie wejdzie — przy ścianie kuje stopień, gdy trzymasz też bok" : "w górę tylko po linie, schodach albo na stopień";
                return null;
            }

            // w dół: po linie i schodach, z krawędzi na podłogę niżej; robotnik kuje pod sobą (z ukosem — przed sobą w dół)
            CelRuchu? wDol(int kx)
            {
                if (kx != 0)
                {
                    var nx = cx + kx;
                    for (var d = 1; d <= 2; d++) if (wolne(nx, cy) && wolne(nx, cy + d - 1) && stoiTu(nx, cy + d)) return new CelRuchu { x = nx, y = cy + d };
                    if (doKucia(nx, cy)) return new CelRuchu { x = nx, y = cy, kuj = true };
                    if (wolne(nx, cy) && doKucia(nx, cy + 1)) return new CelRuchu { x = nx, y = cy + 1, kuj = true };
                }
                if (wolne(cx, cy + 1))
                {
                    double y = cy; var n = 0;
                    while (n < ZASIEG_KROKU && wolne(cx, y + 1)) { y++; n++; if (stoiTu(cx, y) && w.lina[w.idx(cx, y)] == 0 && w.schody[w.idx(cx, y)] == 0) break; }
                    var p = Polecenia.podlogaPod(sim, cx, y);
                    if (p != null) return new CelRuchu { x = p.Value.x, y = p.Value.y };
                    powod = "w dół za głęboko — spadłby";
                    return null;
                }
                if (doKucia(cx, cy + 1)) return new CelRuchu { x = cx, y = cy + 1, kuj = true };
                powod = kuje ? "tej skały nie ruszy" : "pod nim lita skała — kuć umie tylko " + "grabarz";
                return null;
            }

            var wynik = dy < 0 ? wGore(dx) ?? (dx != 0 ? wBok(dx) : null)
                : dy > 0 ? wDol(dx) ?? (dx != 0 ? wBok(dx) : null)
                : dx != 0 ? wBok(dx) : null;
            return (wynik, powod);
        }

        /// <summary>
        /// (17.12) Sterowanie na tarasie w trzech wymiarach. True — obsłużone (postać na tarasie, na linie do niego albo pod
        /// liną z kierunkiem w górę): rozkaz „taras” kilka kafli dalej w bok i w głąb, przy linie w dół — „zejdź”.
        /// </summary>
        bool krokSterowaniaNaTarasie(Creature c, int dx, int dy)
        {
            if (!RysTaras.jest(sim)) return false;
            if (c.taras is "w_gore" or "w_dol") { kierunekRozkazu = (dx, dy); ruchTrwal = true; return true; }
            if (c.taras == null)
            {
                // pod liną w szybie kosza, strzałka w górę — wspina się na taras
                var (lx, ly) = Zapasy.stopaLiny(sim);
                if (dy >= 0 || Math.Abs(c.x - (lx + 0.5)) > 1.5 || Math.Abs(Math.Floor(c.y) - ly) > 1) return false;
                if (ruchTrwal && kierunekRozkazu == (dx, dy)) return true;
                var blad = TarasKregu.wydaj(sim, c, TarasKregu.wyjscieX(sim), 1.5);
                if (blad != null) { ui.say($"{SLud.NAZWA_ROLI[SLud.rolaPostaci(c)!]}: {blad}.", sim.tick); app.gesty.odmowa(); }
                ruchTrwal = true; kierunekRozkazu = (dx, dy);
                return true;
            }
            var g = c.gl ?? 0;
            var nowy = !ruchTrwal || (dx, dy) != kierunekRozkazu;
            ruchTrwal = true; kierunekRozkazu = (dx, dy);
            // przy linie, w dół — schodzi do krypty
            if (dy > 0 && dx == 0 && g < 0.8 && Math.Abs(c.x - TarasKregu.wyjscieX(sim)) < 2.5)
            {
                if (c.polecenie?.typ != "zejdz") TarasKregu.zejdz(sim, c);
                return true;
            }
            var p = c.polecenie;
            // marsz trwa: cel jeszcze daleko — nie przerywa
            if (!nowy && p?.typ == "taras" && p.na != true && TarasKregu.odl(p.x, p.g ?? 0, c.x, g) > 1.2) return true;
            TarasKregu.wydaj(sim, c, c.x + dx * 3, g - dy * 2.5, cicho: true);
            return true;
        }

        /// <summary>
        /// Co klatkę, gdy świat płynie: trzymany kierunek → rozkaz „idź tam” kilka kafli dalej albo „kop tam” w skałę obok.
        /// Nowy rozkaz tylko wtedy, gdy cel się zmienił, a postać zbliża się do poprzedniego (marsz bez szarpania).
        /// </summary>
        void krokSterowania(double teraz)
        {
            var c = sterowanaPostac();
            if (c == null) { ruchTrwal = false; return; }
            var (dx, dy) = kierunekRuchu();
            if (dx == 0 && dy == 0)
            {
                // (17.12) na tarasie: puszczony kierunek — staje tam, gdzie jest
                if (ruchTrwal && c.taras == "chodzi" && c.polecenie?.typ == "taras" && c.polecenie.na != true)
                    TarasKregu.wydaj(sim, c, c.x, c.gl ?? 0, cicho: true);
                // puszczony kierunek: staje tam, gdzie jest (wykuwany kafel kończy)
                if (ruchTrwal && c.polecenie != null && c.polecenie == rozkazSterowania && rozkazSterowania.typ == "idz")
                {
                    var stoj = Polecenia.wydajPolecenie(sim, c, "idz", Math.Floor(c.x), Math.Floor(c.y), dokladnie: true);
                    rozkazSterowania = stoj == null ? c.polecenie : null;
                    if (stoj == null) cichyRozkaz = c.polecenie;
                }
                ruchTrwal = false;
                return;
            }
            // (17.12) na tarasie w trzech wymiarach: w bok — x, w górę ekranu — w głąb tarasu, w dół — do przodu (przy linie: zejście)
            if (krokSterowaniaNaTarasie(c, dx, dy)) return;
            var nowy = !ruchTrwal || (dx, dy) != kierunekRozkazu;
            ruchTrwal = true;
            var p = c.polecenie;
            // marsz w tę samą stronę trwa: cel jeszcze daleko — nie przerywa
            if (!nowy && p != null && p == rozkazSterowania && p.typ == "idz" && p.na != true
                && (Math.Abs(p.x + 0.5 - c.x) > PONOW_PRZED || Math.Abs(p.y - Math.Floor(c.y)) >= 2)) return;
            // kuje wskazany kafel — czeka, aż skała pęknie
            if (!nowy && p != null && p == rozkazSterowania && p.typ == "kop" && sim.world.solid(p.x, p.y)) return;
            var cel = celRuchu(c, dx, dy, out var powod);
            if (cel == null)
            {
                if (nowy || teraz - odmowaRuchuT > 1400)
                {
                    odmowaRuchuT = teraz;
                    ui.say($"{SLud.NAZWA_ROLI[SLud.rolaPostaci(c)!]}: {powod}.", sim.tick);
                    if (nowy) app.gesty.odmowa();
                    falaRozkazu = new FalaRozkazu { x = Math.Floor(c.x) + 0.5 + dx, y = Math.Floor(c.y) + 0.5 + dy, t = Wydajnosc.Teraz(), ok = false };
                }
                kierunekRozkazu = (dx, dy);
                return;
            }
            if (p != null && p.x == cel.x && p.y == cel.y && (cel.kuj ? p.typ == "kop" : p.typ == "idz" && p.dokladnie == true)) { rozkazSterowania = p; kierunekRozkazu = (dx, dy); return; }
            // ten sam cel przed chwilą odmówił — szukanie drogi (u robotnika: z kuciem) jest drogie, nie co klatkę
            if (!nowy && odrzuconyCel is { } od && od.x == cel.x && od.y == cel.y && teraz - od.t < 700) return;
            // „idź” dokładnie na ten kafel (krok o jeden kafel pod ścianę albo pod linę też dochodzi); skała — „kop tam”
            var odmowa = Polecenia.wydajPolecenie(sim, c, "idz", cel.x, cel.y, dokladnie: !cel.kuj);
            kierunekRozkazu = (dx, dy);
            if (odmowa != null)
            {
                rozkazSterowania = null;
                odrzuconyCel = (cel.x, cel.y, teraz);
                if (nowy || teraz - odmowaRuchuT > 1400)
                {
                    odmowaRuchuT = teraz;
                    ui.say($"{SLud.NAZWA_ROLI[SLud.rolaPostaci(c)!]}: {odmowa}.", sim.tick);
                    if (nowy) app.gesty.odmowa();
                    falaRozkazu = new FalaRozkazu { x = cel.x + 0.5, y = cel.y + 0.5, t = Wydajnosc.Teraz(), ok = false };
                }
                return;
            }
            rozkazSterowania = c.polecenie;
            if (!nowy) cichyRozkaz = c.polecenie;
            dirty = true;
        }
    }
}
