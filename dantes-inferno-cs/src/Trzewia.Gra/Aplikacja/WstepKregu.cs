// Port: krag-3-beta/src/app/wstep-kregu.ts — WSTĘP KRĘGU TRZECIEGO (polecenie użytkownika TS, 15.11: „na początku gry
// zrób parę cutscenek, które dużo nam mówią, a po cutscence włącz chwilowy gameplay, w którym gracz nie może nic ruszyć,
// w którym postacie dostają się do miejsca początku gry, i dopiero gdy się tam dostaną, gracz przejmuje kontrolę”).
//  1. FILM (Aplikacja/FilmKregu.cs) — ok. 75 s na cały ekran; Esc pomija.
//  2. WEJŚCIE — scena w silniku gry bez sterowania: symulacja stoi, a szóstka wstaje z błota na tarasie kręgu, idzie
//     między leżącymi żarłokami do szybu kosza i po kolei schodzi po linie w trzewia, do sali, na swoje miejsca. Gdy
//     wszyscy dojdą — „Teraz ty.” — i gracz przejmuje kontrolę.
// Tylko w trybie Kręgu Trzeciego, w zwykłej nowej grze (nie w samouczku, nie w grze obserwowanej).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Symulacja;

namespace Trzewia.Aplikacja
{
    public sealed class WstepKregu
    {
        const string KROJ = "\"Trzewia Tekst\", Georgia, serif";

        sealed class Aktor
        {
            public Creature c = null!;
            public double x0, y0, f0, start, wstaje, zejscie = double.MaxValue, naDole = double.MaxValue, koniec = double.MaxValue;
            /// <summary>(20.12) Głębia na tarasie w 3D: gdzie leży w błocie.</summary>
            public double g0;
            /// <summary>Z której strony liny idą: 1 — z prawej (w lewo), −1 — z lewej (w prawo).</summary>
            public double strona = 1;
            /// <summary>
            /// (20.12) Gdzie teraz stoi na tarasie (x, głębia) i od kiedy stoi przy samej linie. Kolejka posuwa się krokiem, gdy
            /// ktoś zejdzie (dawniej każdy stał na swoim miejscu i przeskakiwał na linę, nawet kilka kafli w bok).
            /// </summary>
            public double ax, ag, przyLinieOd = -1;
        }

        const double V_IDZIE = 2.2, V_LINA = 4.2, V_SALA = 2.4;
        /// <summary>(20.12) Odstęp w kolejce do liny (kafle), ile stoi przy linie, zanim chwyci, co ile schodzi następny (s).</summary>
        const double ODSTEP_KOLEJKI = 0.9, CHWYTA_PO = 0.3, ZEJSCIE_CO = 1.5, NA_LINE = 0.35;
        /// <summary>(20.12) Krok, którym idzie czas kolejki do liny między klatkami (s).</summary>
        const double KROK_KOLEJKI = 1.0 / 60;
        /// <summary>(20.12) Środek kadru nad przednim skrajem tarasu w 3D (kafle) — posadzka i tylna ściana z jaskinią w kadrze.</summary>
        const double KADR_TARASU = 9;

        /// <summary>„brak” | „plansze” (film) | „wejscie” (scena w silniku).</summary>
        public string faza = "brak";
        double wejscieOd;
        List<Aktor> aktorzy = new List<Aktor>();
        double linaX, tikStart, koniecWejscia, filmOd = -1;
        /// <summary>(20.12) Miejsce przy linie (z boku otworu szybu kosza), z którego się na nią wchodzi, i chwila poprzedniej klatki.</summary>
        double przyX, przyG, ostT;

        public bool trwa() => faza != "brak";
        public bool plansze() => faza == "plansze";

        /// <summary>Nowa partia: najpierw film, potem scena wejścia.</summary>
        public void zacznij() { faza = "plansze"; filmOd = -1; }

        /// <summary>Przerwanie (np. nowa partia bez wstępu, wczytanie zapisu): gra od razu, bez sceny.</summary>
        public void przerwij()
        {
            if (faza == "wejscie" && wejscieOd >= 0) foreach (var a in aktorzy) ustawNaMiejscu(a);
            faza = "brak"; KragSwiat.WIDOK_tik = null;
        }

        /// <summary>Esc: pomija film (scena wejścia zostaje — gracz i tak nie ma jeszcze władzy).</summary>
        public void pomin()
        {
            if (faza == "plansze") { faza = "wejscie"; wejscieOd = -1; }
        }

        /// <summary>Film na cały ekran; po ostatniej klatce — scena wejścia.</summary>
        public void rysujPlansze(IPlotno ctx, Sim sim, double w, double h, double teraz)
        {
            if (filmOd < 0) filmOd = teraz;
            var t = (teraz - filmOd) / 1000;
            if (t >= FilmKregu.DLUGOSC_FILMU) { pomin(); ctx.fillStyle = "rgb(0,0,0)"; ctx.fillRect(0, 0, w, h); return; }
            FilmKregu.rysujFilm(ctx, sim, w, h, t, teraz);
        }

        static void ustawNaMiejscu(Aktor a) { a.c.x = a.x0; a.c.y = a.y0; a.c.face = a.f0; a.c.naLinie = null; a.c.ogluszonyDo = null; a.c.gl = null; }

        static double odl(double dx, double dg) => Math.Sqrt(dx * dx + dg * dg);

        /// <summary>(20.12) Taras w 3D: postać stoi na posadzce w (x, g); bez niego — na płaskim gruncie kręgu.</summary>
        static void stanNaTarasie(Sim sim, Creature c, double x, double g)
        {
            if (RysTaras.jest(sim)) TarasKregu.postaw(sim, c, x, g);
            else { c.x = x; c.y = KragSwiat.gruntKregu(sim, x) - 1; c.gl = null; }
        }

        /// <summary>
        /// Wejście: ustawia szóstkę i kamerę według czasu sceny (symulacja stoi). Zwraca true, gdy scena się skończyła —
        /// wtedy postacie są dokładnie tam, gdzie zaczyna się gra.
        /// </summary>
        public bool krok(Sim sim, Camera cam, double teraz)
        {
            if (faza != "wejscie") return false;
            if (wejscieOd < 0) przygotuj(sim, teraz);
            var t = (teraz - wejscieOd) / 1000;
            KragSwiat.WIDOK_tik = tikStart + Math.Floor(t * 120);
            Aktor? naLinie = null;
            var wszyscy = true;
            // (20.12) kolejka do liny ma stan (kto gdzie stoi, kto już chwycił linę), a ta metoda biegnie z rysowaniem, które
            // bywa rzadkie (wolny komputer, test bez rysunku) — czas od poprzedniej klatki idzie więc drobnymi krokami
            while (ostT < t)
            {
                var dt = Math.Min(KROK_KOLEJKI, t - ostT);
                ostT += dt;
                ruchKolejki(sim, ostT, dt);
            }
            for (var i = 0; i < aktorzy.Count; i++)
            {
                var a = aktorzy[i];
                var c = a.c;
                c.naLinie = null; c.ogluszonyDo = null;
                if (t < a.wstaje)
                {
                    c.ogluszonyDo = sim.tick + 1;   // leży w błocie
                    stanNaTarasie(sim, c, a.start, a.g0);
                }
                else if (t < a.zejscie)
                {
                    stanNaTarasie(sim, c, a.ax, a.ag);
                    c.face = -a.strona;
                }
                if (t >= a.zejscie && t < a.naDole)
                {
                    // z boku otworu na linę i w dół szybem kosza
                    var yg = KragSwiat.gruntKregu(sim, linaX) - 1;
                    var u = Math.Min(1, (t - a.zejscie) / NA_LINE);
                    c.gl = null;
                    c.x = a.ax + (linaX - a.ax) * u * u * (3 - 2 * u); c.y = yg + (t - a.zejscie) * V_LINA; c.naLinie = -1;
                    c.face = -a.strona;
                    naLinie = a;
                }
                else if (t >= a.naDole && t < a.koniec)
                {
                    double d = a.x0 - linaX, s = Math.Min(1, (t - a.naDole) * V_SALA / Math.Max(0.01, Math.Abs(d)));
                    c.x = linaX + d * s; c.y = a.y0; c.face = d >= 0 ? 1 : -1; c.gl = null;
                }
                else if (t >= a.koniec) { c.x = a.x0; c.y = a.y0; c.face = a.f0; c.gl = null; }
                if (t < a.koniec) wszyscy = false;
            }
            // kamera: na tarasie za grupą, potem za tym, kto schodzi, na końcu sala
            var naTarasie = aktorzy.Where(a => t < a.zejscie).ToList();
            (double x, double y) ognisko;
            if (naLinie != null) ognisko = (naLinie.c.x, naLinie.c.y);
            // (20.12) taras w 3D sięga w górę ekranu aż do tylnej ściany z jaskinią — kadr wyżej, żeby było go widać całego
            else if (naTarasie.Count > 0) ognisko = (naTarasie.Sum(a => a.c.x) / naTarasie.Count, World.SURFACE_Y - (RysTaras.jest(sim) ? KADR_TARASU : 4));
            else ognisko = (aktorzy.Sum(a => a.c.x) / Math.Max(1, aktorzy.Count), aktorzy.Count > 0 ? aktorzy[0].y0 : cam.y);
            var zoom = naTarasie.Count > 0 && naLinie == null ? 12 : 14;
            // (20.12) taras w 3D: kadr przesunięty ku jaskini Cerbera w tylnej ścianie, ile się da, by szóstka nie wypadła z kadru
            if (naLinie == null && naTarasie.Count > 0 && RysTaras.jest(sim))
            {
                var widac = cam.vw / zoom;
                double jx = TarasKregu.jaskiniaX(sim), gx = ognisko.x, brzeg = Math.Max(0, widac / 2 - 7);
                ognisko.x = Math.Max(gx - brzeg, Math.Min(gx + brzeg, (gx + jx) / 2));
            }
            var k = t < 0.05 ? 1 : 0.05;
            cam.x += (ognisko.x - cam.x) * k; cam.y += (ognisko.y - cam.y) * k; cam.zoom += (zoom - cam.zoom) * k;
            cam.clamp(sim.world.w, sim.world.h);
            if (wszyscy)
            {
                if (koniecWejscia == 0) koniecWejscia = teraz;
                if (teraz - koniecWejscia > 2600)
                {
                    faza = "brak"; KragSwiat.WIDOK_tik = null;
                    foreach (var a in aktorzy) ustawNaMiejscu(a);
                    return true;
                }
            }
            return false;
        }

        void przygotuj(Sim sim, double teraz)
        {
            wejscieOd = teraz; koniecWejscia = 0; ostT = 0;
            tikStart = sim.tick;
            var w = sim.world;
            var wd = Wiadro.wiadra(sim).FirstOrDefault(q => q.szyb == true);
            linaX = wd != null ? wd.x + 0.5 : w.szybWiadraX + 0.5;
            // kolejność: grabarze, mnisi, rycerz na końcu (osłania)
            double waga(Creature c) => c.rola == "robotnik" ? 0 : c.rola == "pobozny" ? 1 : 2;
            var lud = sim.creatures.Where(c => !c.dead && c.race == Race.GOBLIN).OrderBy(waga).ThenBy(c => c.id).ToList();
            // (oprawa, etap 7c: wstają i stają w kolejce po tej stronie liny, po której NIE ma szybu ze światłem do sali —
            // w ziemi nad nim jest dziura; dawniej szli zawsze od lewej i przechodzili nad nią, jakby lewitowali)
            var strona = w.szybX + 0.5 < linaX ? 1.0 : -1.0;
            // (20.12) na linę wchodzi się z boku jej otworu w posadzce (TarasKregu.przyLinie) — tam stoi pierwszy w kolejce
            (przyX, przyG) = RysTaras.jest(sim) ? TarasKregu.przyLinie(sim, linaX + strona) : (linaX + strona * 0.8, 0);
            aktorzy = lud.Select((c, i) =>
            {
                var start = Math.Max(6, Math.Min(w.w - 6, linaX + strona * (20 + i * 1.4)));
                // (20.12) taras w 3D: leżą w błocie w różnej głębi
                var g0 = 2.2 + (i % 3) * 2.1 + (i / 3) * 0.8;
                var wstaje = 1.2 + i * 0.45;
                return new Aktor { c = c, x0 = c.x, y0 = c.y, f0 = c.face, start = start, wstaje = wstaje, strona = strona, g0 = g0, ax = start, ag = g0 };
            }).ToList();
        }

        /// <summary>
        /// (20.12) Krok kolejki do liny w chwili `t` sceny, o `dt` sekund. Idą ku linie od tej strony, po której nie ma szybu
        /// ze światłem (oprawa, etap 7c: nad jego otworem dawniej przechodzili jak po ziemi), po posadzce tarasu do swojego
        /// miejsca w kolejce — a gdy ktoś zejdzie, krok naprzód. Pierwszy staje z boku otworu szybu kosza, chwilę stoi
        /// i chwyta linę, gdy poprzedni zszedł już kawałek (dawniej każdy stał na swoim miejscu i przeskakiwał na linę).
        /// </summary>
        void ruchKolejki(Sim sim, double t, double dt)
        {
            var zeszlo = 0; double ostZejscie = double.NegativeInfinity;
            foreach (var a in aktorzy) if (a.zejscie <= t) { zeszlo++; ostZejscie = Math.Max(ostZejscie, a.zejscie); }
            for (var i = 0; i < aktorzy.Count; i++)
            {
                var a = aktorzy[i];
                if (t < a.wstaje) { a.ax = a.start; a.ag = a.g0; continue; }
                if (a.zejscie <= t) continue;
                var (kx, kg) = miejsceWKolejce(i - zeszlo, a.strona);
                if (t - a.wstaje > 0.5)
                {
                    double dx = kx - a.ax, dg = kg - a.ag, d = odl(dx, dg), krok = V_IDZIE * dt;
                    if (d <= krok) { a.ax = kx; a.ag = kg; } else { a.ax += dx / d * krok; a.ag += dg / d * krok; }
                }
                var przy = i == zeszlo && odl(a.ax - kx, a.ag - kg) < 0.02;
                if (!przy) { a.przyLinieOd = -1; continue; }
                if (a.przyLinieOd < 0) a.przyLinieOd = t;
                if (t - a.przyLinieOd < CHWYTA_PO || t < ostZejscie + ZEJSCIE_CO) continue;
                // chwyta linę: z boku otworu na linę i w dół szybem kosza, potem po sali na swoje miejsce
                a.zejscie = t;
                var glebokosc = a.y0 - (KragSwiat.gruntKregu(sim, linaX) - 1);
                a.naDole = a.zejscie + Math.Max(0.5, glebokosc / V_LINA);
                a.koniec = a.naDole + Math.Abs(a.x0 - linaX) / V_SALA + 0.1;
                zeszlo++; ostZejscie = t;
            }
        }

        /// <summary>(20.12) Miejsce `k` w kolejce do liny: 0 — z boku otworu szybu kosza, dalsze — za nim, na przemian w głębi.</summary>
        (double x, double g) miejsceWKolejce(int k, double strona) =>
            k <= 0 ? (przyX, przyG) : (przyX + strona * (0.3 + k * ODSTEP_KOLEJKI), 0.3 + (k % 2) * 0.4);

        /// <summary>Napisy sceny wejścia (pasy kinowe u góry i u dołu płyty).</summary>
        public void rysujNapisy(IPlotno ctx, double px, double py, double pw, double ph, double teraz)
        {
            if (faza != "wejscie" || wejscieOd < 0) return;
            var t = (teraz - wejscieOd) / 1000;
            var pas = ph * 0.09;
            ctx.save();
            ctx.fillStyle = "rgba(0,0,0,0.85)";
            ctx.fillRect(px, py, pw, pas);
            ctx.fillRect(px, py + ph - pas, pw, pas);
            var ost = aktorzy.Count > 0 ? aktorzy.Max(a => a.koniec) : 0;
            var zejscie0 = aktorzy.Count > 0 ? aktorzy.Min(a => a.zejscie) : 99;
            var napis = koniecWejscia != 0 ? "Teraz ty."
                : t < 3.5 ? "Szóstka wstaje z błota trzeciego kręgu."
                : t < zejscie0 - 0.5 ? "Idą między tymi, którzy nigdy nie wstaną… do szybu, którym inni spuszczają im kosz resztek."
                : t < ost - 1 ? "Jeden po drugim schodzą po linie w trzewia kręgu."
                : "Na dole, w sali pod kręgiem, zaczyna się ich droga w dół.";
            var r = Math.Max(14, Math.Min(24, pw / 60));
            ctx.font = $"italic {Js.Js.S(koniecWejscia != 0 ? r * 1.4 : r)}px {KROJ}";
            ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillStyle = "rgba(222,214,186,0.95)";
            ctx.fillText(napis, px + pw / 2, py + ph - pas / 2);
            ctx.font = $"{Js.Js.S(r * 0.65)}px {KROJ}"; ctx.fillStyle = "rgba(170,160,140,0.8)";
            ctx.fillText("scena — sterowanie przejmiesz, gdy szóstka dojdzie na miejsce", px + pw / 2, py + pas / 2);
            ctx.restore();
        }
    }
}
