// (20.12, prośba użytkownika) ROZKAZY KLIKNIĘCIEM W CEL: „dodaj możliwość kliknięcia we wszystko” — co leży pod myszą
// na mapie (postać, Cerber, trup albo żywy potępiony na tarasie, ołtarz, dźwignia, pomieszczenie, posadzka tarasu,
// skała, podłoga) i jaki rozkaz da zaznaczonym klik w to miejsce. To samo rozpoznanie wybiera kursor (KursorGry), żeby
// kursor zawsze mówił prawdę o kliknięciu.
//  - grabarz + żywy potępiony — zabija go i znosi na mięso; + trup — bierze go (TarasKregu.wydajNaPotepionego/wydajPoTrupa),
//  - każdy + Cerber (albo wylot jaskini, gdy Cerber w niej siedzi) — rusza na niego (TarasKregu.wydajNaCerbera),
//  - każdy + dźwignia — idzie ciągnąć (ta sama możliwość, co w oknie postaci),
//  - pomieszczenia, ołtarz, taras, skała i podłoga — jak dawniej (klikNaMapie).
using System;
using System.Linq;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranGry
    {
        /// <summary>Co leży pod myszą na mapie.</summary>
        sealed class CelMapy
        {
            /// <summary>postac | cerber | trup | potepiony | oltarz | dzwignia | pomieszczenie | taras | kop | idz | brak</summary>
            public string rodzaj = "brak";
            public Creature? postac;
            public Pomieszczenie? pom;
            /// <summary>Numer trupa albo potępionego i jego miejsce na tarasie (x, głębia).</summary>
            public double id, x, g;
        }

        /// <summary>
        /// Postać ludu pod punktem płyty (sylwetka stoi na c.y + 1 i sięga ok. półtora kafla w górę). (20.12) Postać w głębi
        /// pod ziemią (ChodWGlab) — punkt liczony na jej głębokości; z dwóch prawie tak samo blisko — ta bliższa przekroju.
        /// </summary>
        Creature? postacPod(double sx, double sy)
        {
            var tol = Math.Max(0.9, 16 / cam.zoom);
            Creature? kto = null; var bd = double.PositiveInfinity;
            foreach (var c in sim.creatures)
            {
                if (c.dead || SLud.rolaPostaci(c) == null) continue;
                var (fx, fy) = Glebia3D.naSwiat(sim, cam, sx, sy, ChodWGlab.glebia(c));
                double dx = Math.Abs(c.x - fx), dy = fy - (c.y + 0.25);
                if (dx > tol || dy < -1.2 - tol * 0.3 || dy > 0.75 + tol * 0.3) continue;
                var d = Math.Sqrt(dx * dx + dy * dy) + ChodWGlab.glebia(c) * 0.08;
                if (d < bd) { bd = d; kto = c; }
            }
            return kto;
        }

        /// <summary>Cerber (cielsko) albo — gdy siedzi w jaskini — wylot jaskini pod punktem świata.</summary>
        bool cerberPod(double fx, double fy)
        {
            if (!RysTaras.jest(sim) || !Zapasy.Taras(sim) || !CerberTarasu.zywy(sim)) return false;
            var p = CerberTarasu.stan(sim);
            if (CerberTarasu.mozeOberwac(sim))
            {
                var s = TarasKregu.skala(p.g) * Zapasy.SKALA_CERBERA;
                var ys = RysTaras.stopa(sim, p.x, p.g);
                return Math.Abs(fx - p.x) <= (CerberTarasu.CIALO_X + 0.8) * TarasKregu.skala(p.g) + 0.4 && fy <= ys + 0.5 && fy >= ys - 3.2 * s;
            }
            // w jaskini: wylot w tylnej ścianie
            var jx = TarasKregu.jaskiniaX(sim);
            var yj = RysTaras.stopa(sim, jx, TarasKregu.GLEB);
            return Math.Abs(fx - jx) <= TarasKregu.SZER_JASKINI / 2 && fy <= yj + 0.6 && fy >= yj - 4;
        }

        /// <summary>Trup potępionego leżący na tarasie (da się go zabrać) pod punktem świata.</summary>
        TrupPotepionego? trupPod(double fx, double fy)
        {
            if (!RysTaras.jest(sim) || !Zapasy.Taras(sim)) return null;
            var pw = sim.lud.krag?.powierzchnia;
            if (pw == null) return null;
            TrupPotepionego? best = null; var bd = double.PositiveInfinity;
            foreach (var t in pw.trupy)
            {
                if (t.porcje <= 0 || sim.tick < t.lezyOd) continue;
                var s = TarasKregu.skala(t.g);
                var ys = RysTaras.stopa(sim, t.x, t.g);
                double dx = Math.Abs(fx - t.x), dy = ys - fy;
                if (dx > 1.3 * s + 0.3 || dy < -0.5 || dy > 1.1 * s + 0.3) continue;
                var d = dx + Math.Abs(dy - 0.3);
                if (d < bd) { bd = d; best = t; }
            }
            return best;
        }

        /// <summary>Dźwignia w starej komnacie pod punktem świata (gdy jest i pomnik stoi).</summary>
        bool dzwigniaPod(double fx, double fy)
        {
            var w = sim.world;
            if (w.komnata.x1 < w.komnata.x0 || Pomnik.pomnikRozbity(sim)) return false;
            var k = w.kociol;
            return Math.Abs(fx - (k.x + 0.5)) <= 2.2 && fy >= k.y - 2.5 && fy <= k.y + 1.5;
        }

        /// <summary>Rozpoznanie: co leży pod punktem ekranu (piksele płyty liczone od rogu okna).</summary>
        CelMapy celNaMapie(double sx, double sy)
        {
            double fx = cam.toWorldX(sx - plate.x), fy = cam.toWorldY(sy - plate.y);
            var cel = new CelMapy();
            if (postacPod(sx - plate.x, sy - plate.y) is { } kto) { cel.rodzaj = "postac"; cel.postac = kto; return cel; }
            if (cerberPod(fx, fy)) { cel.rodzaj = "cerber"; return cel; }
            if (trupPod(fx, fy) is { } t) { cel.rodzaj = "trup"; cel.id = t.id; cel.x = t.x; cel.g = t.g; return cel; }
            if (Potepieni.pod(sim, cam, fx, fy) is { } pot) { cel.rodzaj = "potepiony"; cel.id = pot.id; cel.x = pot.x; cel.g = pot.g; return cel; }
            if (RysOltarz.oltarzPod(sim, cam, sx - plate.x, sy - plate.y)) { cel.rodzaj = "oltarz"; return cel; }
            // (20.12) dźwignia stoi w głębi komnaty (Glebia.DZWIGNIA) — klik liczony na tej głębokości
            var (dx, dy) = Glebia3D.naSwiat(sim, cam, sx - plate.x, sy - plate.y, Glebia.DZWIGNIA);
            if (dzwigniaPod(dx, dy)) { cel.rodzaj = "dzwignia"; return cel; }
            var pom = Pomieszczenia.pomieszczenieW(sim, Math.Floor(fx), Math.Floor(fy));
            if (pom != null) { cel.rodzaj = "pomieszczenie"; cel.pom = pom; return cel; }
            if (RysTaras.jest(sim) && TarasKregu.glebiaKlikniecia(sim, fx, fy) != null) { cel.rodzaj = "taras"; return cel; }
            var w = sim.world;
            double tx = Math.Floor(fx), ty = Math.Floor(fy);
            if (tx < 0 || ty < 0 || tx >= w.w || ty >= w.h) return cel;
            cel.rodzaj = w.passable(tx, ty) ? "idz" : "kop";
            return cel;
        }

        /// <summary>Kursor rozkazu dla miejsca pod myszą (KursorGry.RODZAJE).</summary>
        string kursorRozkazu()
        {
            var (px, py) = ui.pointer;
            if (sim.ending == null && ui.verb == null && naPlycie(px, py) && !nadOknem(px, py))
            {
                var cel = celNaMapie(px, py);
                var zazn = zaznaczeniZywi();
                if (cel.rodzaj == "postac") return "zaznacz";
                if (zazn.Count == 0) return KursorGry.ZWYKLY;
                var grabarz = zazn.Any(c => SLud.rolaPostaci(c) == "robotnik");
                switch (cel.rodzaj)
                {
                    case "cerber": return "atak";
                    case "trup": return grabarz ? "bierz" : "nie";
                    case "potepiony": return grabarz ? "zabij" : "nie";
                    case "oltarz": return "oltarz";
                    case "dzwignia": return "dzwignia";
                    case "pomieszczenie":
                        if (!cel.pom!.gotowe) return grabarz ? "pracuj" : "nie";
                        return cel.pom.rodzaj == "sypialnia" ? "sen" : cel.pom.rodzaj == "dol" ? "nie" : "pracuj";
                    case "taras": return "taras";
                    case "kop": return grabarz ? "kop" : "idz";
                    case "idz": return "idz";
                }
            }
            return KursorGry.ZWYKLY;
        }

        /// <summary>Mysz nad oknem postaci, księgą albo kółkami budowy (tam klik nie trafia w mapę).</summary>
        bool nadOknem(double x, double y)
        {
            bool wp(double px, double py, double pw, double ph) => x >= px && x <= px + pw && y >= py && y <= py + ph;
            return polaOkna.Any(p => wp(p.x, p.y, p.w, p.h)) || polaKsiegi.Any(p => wp(p.x, p.y, p.w, p.h)) || polaBudowy.Any(p => wp(p.x, p.y, p.w, p.h));
        }

        /// <summary>
        /// Klik zaznaczonymi w Cerbera, trupa, żywego potępionego albo dźwignię. True — to był taki cel (rozkaz wydany albo
        /// odmówiony); false — klikNaMapie robi resztę jak dawniej.
        /// </summary>
        bool klikWCel(CelMapy cel, double sx, double sy)
        {
            var ids = zaznaczeniZywi().Select(c => c.id).ToList();
            double fx = cam.toWorldX(sx - plate.x), fy = cam.toWorldY(sy - plate.y);
            if (ids.Count == 0)
            {
                var podpowiedz = cel.rodzaj switch
                {
                    "cerber" => "Cerber — zaznacz rycerza (albo kogokolwiek) i wskaż go, a ruszy na niego.",
                    "trup" => "Trup potępionego — zaznacz grabarza i wskaż go, a zniesie go na mięso.",
                    "potepiony" => "Potępiony żarłok — zaznacz grabarza i wskaż go, a zabije go i zniesie na mięso.",
                    "dzwignia" => "Dźwignia — zaznacz kogoś silnego i wskaż ją, a pójdzie ciągnąć.",
                    _ => null,
                };
                if (podpowiedz == null) return false;
                ui.say(podpowiedz, sim.tick);
                return true;
            }
            WynikRozkazu r;
            string rodzaj, tak;
            switch (cel.rodzaj)
            {
                case "cerber":
                    r = TarasKregu.wydajNaCerbera(sim, ids); rodzaj = "cerber";
                    tak = r.przyjeli == 1 ? "Rusza na Cerbera." : $"Ruszają na Cerbera: {Js.Js.S(r.przyjeli)}.";
                    break;
                case "trup":
                    r = TarasKregu.wydajPoTrupa(sim, ids, cel.id); rodzaj = "trup";
                    tak = "Grabarz idzie po trupa — zniesie go do rzeźni.";
                    break;
                case "potepiony":
                    r = TarasKregu.wydajNaPotepionego(sim, ids, cel.id, cel.x, cel.g); rodzaj = "potepiony";
                    tak = "Grabarz idzie zabić potępionego — będzie mięso.";
                    break;
                case "dzwignia":
                    wykonajMozliwosc("dzwignia");
                    return true;
                default:
                    return false;
            }
            falaRozkazu = new FalaRozkazu { x = fx, y = fy, t = Wydajnosc.Teraz(), ok = r.przyjeli > 0 };
            if (r.przyjeli == 0) { app.gesty.odmowa(); ui.say($"Teraz nie: {(r.odmowy.Count > 0 ? r.odmowy[0] : "nie może")}.", sim.tick); }
            else { ui.say(tak + (r.odmowy.Count > 0 && cel.rodzaj == "cerber" ? $" Odmawia: {r.odmowy.Count}." : ""), sim.tick); app.gesty.klik(); }
            nasluch?.Invoke(new ZdarzenieGry { typ = "polecenie", rodzaj = rodzaj, przyjeli = r.przyjeli });
            dirty = true;
            return true;
        }
    }
}
