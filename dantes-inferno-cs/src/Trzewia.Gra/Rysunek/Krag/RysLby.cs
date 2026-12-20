// Łby Cerbera na linach (Symulacja/LbyNaLinach): rysunek łbów i tobołu. Łby lecą z karku po łuku i leżą w kałuży; ten,
// kto je zbiera, obwiązuje każdy liną i wlecze po błocie (krwawa smuga) na stos; obaj oplatają stos w jeden tobół, dźwigają
// go i niosą między sobą na linach (sam — na plecach), spuszczają w szyb, na dole niosą dalej i nad otworem w półce
// rozhuśtują go i puszczają — spadek do krypty i ołtarz rysuje RysPomnik.ofiaraNaOltarzu.
// Na tarasie łby i tobół stają w kolejce głębi razem z ludem (Figury.rysujStworzenia: scenaPoczatek / rysujDo / scenaKoniec);
// dłonie niosących — z pozy tej samej klatki, którą pokazał arkusz (Animacje.Klatka), w miejscu z ostatniego rysunku postaci.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class RysLby
    {
        /// <summary>Łeb na posadzce względem wysokości Cerbera (rysujScietaGlowe w pełnej skali to łeb olbrzyma przy ludziach).</summary>
        public const double SKALA_LBA = 0.55;

        // ───────────────────────────── gdzie stoją niosący (z Figury)

        struct Miejsce { public double sx, sy, h, kier; public double klatka; }
        static readonly Dictionary<double, Miejsce> miejsca = new Dictionary<double, Miejsce>();
        static double klatka;
        static Sim? ostatniSim;

        /// <summary>Figury: niosący łby narysował się w (sx, sy) — stopy, wysokość h, zwrot z szerokością (kier).</summary>
        public static void zapamietaj(Creature c, double sx, double sy, double h, double kier)
        {
            miejsca[c.id] = new Miejsce { sx = sx, sy = sy, h = h, kier = kier, klatka = klatka };
        }

        static readonly Dictionary<string, Ludzie.Stroj> stroje = new Dictionary<string, Ludzie.Stroj>();

        /// <summary>Dłonie niosącego (ekran): środek obu dłoni w pozie z arkusza; null — nie narysował się w tej ani poprzedniej klatce.</summary>
        static (double x, double y, double h, double kier)? dlonie(Sim sim, Creature c, double tF)
        {
            if (!miejsca.TryGetValue(c.id, out var m) || klatka - m.klatka > 1) return null;
            var la = LbyNaLinach.animacja(sim, c, tF);
            var rola = Symulacja.Lud.rolaPostaci(c) ?? "robotnik";
            if (!stroje.TryGetValue(rola, out var s)) stroje[rola] = s = new Ludzie.Stroj { rola = rola, wzor = 3 };
            string nazwa; double u;
            if (la is { } a && a.nazwa != "stoi") { nazwa = a.nazwa; u = double.IsNaN(a.postep) ? 0.3 : a.postep; }
            else if (la == null) { nazwa = "tobol-sam"; u = 0.3; }
            else { nazwa = "dzwiga"; u = 1; }
            var q = Ludzie.Postac.Punkty(Ludzie.Animacje.Klatka(s, nazwa, u).p, m.h);
            return (m.sx + m.kier * (q.dlonP.x + q.dlonL.x) / 2, m.sy + (q.dlonP.y + q.dlonL.y) / 2, m.h, m.kier);
        }

        /// <summary>Plecy niosącego (tobół na plecach — sam albo przy wspinaczce).</summary>
        static (double x, double y, double h)? plecy(Creature c)
        {
            if (!miejsca.TryGetValue(c.id, out var m) || klatka - m.klatka > 1) return null;
            return (m.sx - Math.Sign(m.kier) * m.h * 0.2, m.sy - m.h * 0.56, m.h);
        }

        // ───────────────────────────── kolejka głębi na tarasie

        sealed class Rzecz { public double y; public Action<IPlotno> rysuj = null!; }
        static readonly List<Rzecz> kolejka = new List<Rzecz>();
        static int nastepna;

        /// <summary>Smugi krwi po wleczonych łbach (taras: x, głębia) — od miejsca, gdzie łeb spadł.</summary>
        static readonly Dictionary<int, List<(double x, double g)>> smugi = new Dictionary<int, List<(double x, double g)>>();

        /// <summary>Tobół w chwili puszczenia nad otworem (ekran) — RysPomnik rysuje od niego spadek do krypty.</summary>
        public static (double x, double y, double r)? puszczony;

        /// <summary>Początek kolejki (Figury.rysujStworzenia): łby i tobół na tarasie z kluczem głębi jak c.y ludu.</summary>
        public static void scenaPoczatek(Sim sim, Camera cam, double czas)
        {
            klatka++;
            kolejka.Clear(); nastepna = 0;
            if (!ReferenceEquals(sim, ostatniSim)) { ostatniSim = sim; smugi.Clear(); miejsca.Clear(); puszczony = null; }
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null || L.nr.Count == 0) { smugi.Clear(); return; }
            var tF = ZegarGry.tikZUlamkiem(sim, czas);
            var z = cam.zoom;
            // łby osobno: do końca wiązania
            var osobno = L.faza is "leza" or "zbieraja" or "wiaza";
            if (osobno)
            {
                var wiazanie = L.faza == "wiaza" && L.od >= 0 ? Math.Min(1, (sim.tick - L.od) / LbyNaLinach.T_WIAZE) : 0;
                for (var i = 0; i < L.nr.Count; i++)
                {
                    var ii = i;
                    var (x, g, wys, obrot, leci) = LbyNaLinach.gdzieLeb(L, i, tF);
                    // wiązanie: łby zsuwają się ku środkowi stosu
                    if (wiazanie > 0) { var e = gladko(wiazanie * 1.6); x += (L.tx - x) * e * 0.7; g += (L.tg - g) * e * 0.7; }
                    if (!leci) smuga(i, x, g);
                    var xx = x; var gg = g;
                    kolejka.Add(new Rzecz { y = TarasKregu.yNaTarasie(sim, x, g), rysuj = ctx => lebNaTarasie(ctx, sim, cam, L, ii, xx, gg, wys, obrot, leci, tF, wiazanie) });
                }
                // smugi krwi pod wszystkim (najdalej)
                kolejka.Insert(0, new Rzecz { y = double.NegativeInfinity, rysuj = ctx => rysujSmugi(ctx, sim, cam, L, tF) });
            }
            else
            {
                kolejka.Add(new Rzecz { y = double.NegativeInfinity, rysuj = ctx => rysujSmugi(ctx, sim, cam, L, tF) });
                if (!L.naDole && L.faza is "dzwigaja" or "niosa")
                    kolejka.Add(new Rzecz { y = TarasKregu.yNaTarasie(sim, L.tx, L.tg) + 0.05, rysuj = ctx => tobolUNiosacych(ctx, sim, cam, L, tF) });
            }
            kolejka.Sort((a, b) => a.y.CompareTo(b.y));
        }

        /// <summary>Przed postacią stojącą w y (c.y): wszystko, co leży dalej.</summary>
        public static void rysujDo(IPlotno ctx, double y)
        {
            while (nastepna < kolejka.Count && kolejka[nastepna].y <= y) kolejka[nastepna++].rysuj(ctx);
        }

        /// <summary>Koniec kolejki: reszta tarasu, tobół w szybie i na dole (po wszystkich postaciach).</summary>
        public static void scenaKoniec(IPlotno ctx, Sim sim, Camera cam, double czas)
        {
            while (nastepna < kolejka.Count) kolejka[nastepna++].rysuj(ctx);
            var L = Zapasy.powierzchnia(sim).lby;
            if (L == null || L.nr.Count == 0) return;
            var tF = ZegarGry.tikZUlamkiem(sim, czas);
            var z = cam.zoom;
            var r = z * 0.62;
            switch (L.faza)
            {
                case "spuszcza":
                {
                    // tobół zjeżdża po linie w szybie; lina od dłoni spuszczających przez krawędź w dół
                    double bx = cam.toScreenX(L.wx), by = cam.toScreenY(L.wy + 0.55);
                    var wezel = tobol(ctx, L, bx, by, r, 0.08 * Math.Sin(czas * 0.004), czas);
                    foreach (var n in L.kto)
                        if (sim.creatureById(n.id) is { } c && dlonie(sim, c, tF) is { } d) lina(ctx, z, d.x, d.y, wezel.x, wezel.y, 0.01);
                    break;
                }
                case "schodza":
                    tobol(ctx, L, cam.toScreenX(L.wx), cam.toScreenY(L.wy + 1) - r * 0.85, r, 0.3, czas);
                    break;
                case "dzwigaja_dol": case "niosa_dol": case "na_miejscu":
                    tobolUNiosacych(ctx, sim, cam, L, tF);
                    break;
                case "wrzucone":
                    tobolUNiosacych(ctx, sim, cam, L, tF);
                    break;
                case "niosa" when L.naDole:
                    tobolUNiosacych(ctx, sim, cam, L, tF);
                    break;
            }
        }

        // ───────────────────────────── łby na tarasie

        static void smuga(int i, double x, double g)
        {
            if (!smugi.TryGetValue(i, out var s)) smugi[i] = s = new List<(double x, double g)>();
            if (s.Count == 0 || Math.Abs(s[s.Count - 1].x - x) + Math.Abs(s[s.Count - 1].g - g) > 0.12) s.Add((x, g));
        }

        static void rysujSmugi(IPlotno ctx, Sim sim, Camera cam, LbyCerbera L, double tF)
        {
            var z = cam.zoom;
            ctx.save();
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            foreach (var kv in smugi)
            {
                var s = kv.Value;
                if (s.Count == 0) continue;
                var (x0, g0) = s[0];
                var sk0 = TarasKregu.skala(g0);
                // kałuża tam, gdzie łeb spadł
                ctx.fillStyle = "rgba(70,3,2,0.85)";
                ctx.beginPath(); ctx.ellipse(cam.toScreenX(x0), cam.toScreenY(RysTaras.stopa(sim, x0, g0)), z * 0.75 * sk0, z * 0.16 * sk0, 0, 0, Math.PI * 2); ctx.fill();
                if (s.Count < 2) continue;
                ctx.beginPath();
                for (var k = 0; k < s.Count; k++)
                {
                    var (x, g) = s[k];
                    double px = cam.toScreenX(x), py = cam.toScreenY(RysTaras.stopa(sim, x, g));
                    if (k == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py);
                }
                ctx.strokeStyle = "rgba(80,6,4,0.7)"; ctx.lineWidth = Math.Max(1.5, z * 0.28 * sk0); ctx.stroke();
                ctx.strokeStyle = "rgba(130,20,14,0.35)"; ctx.lineWidth = Math.Max(1, z * 0.1 * sk0); ctx.stroke();
            }
            ctx.restore();
        }

        static void lebNaTarasie(IPlotno ctx, Sim sim, Camera cam, LbyCerbera L, int i, double x, double g, double wys, double obrot, bool leci, double tF, double wiazanie)
        {
            var z = cam.zoom;
            var sk = TarasKregu.skala(g);
            var hRys = z * 4.4 * Zapasy.SKALA_CERBERA * sk * SKALA_LBA;
            double px = cam.toScreenX(x), py = cam.toScreenY(RysTaras.stopa(sim, x, g)) - wys * z * sk;
            var ms = Math.Max(0, (tF - L.tik[i] - LbyNaLinach.T_LOT) * (1000.0 / 120));
            var stan = (int)L.stan[i];
            var zwrot = ((int)L.nr[i] % 2 == 0) ? 1 : -1;
            ctx.save();
            ctx.translate(px, py);
            // wleczony podskakuje na błocie
            if (stan == 2) ctx.translate(0, -Math.Abs(Math.Sin(tF * 0.21 + i)) * z * 0.08 * sk);
            ctx.save();
            ctx.scale(zwrot, 1);
            if (leci) ctx.rotate(obrot);
            RysCerber.rysujScietaGlowe(ctx, (int)L.nr[i], hRys, ms, false);
            ctx.restore();
            var R = hRys * 0.075;
            // lina: obwiązywany — oplot rośnie; wleczony i na stosie — oplot cały; przy wiązaniu stosu — więcej zwojów
            double oplot = 0;
            NiosacyLbow? kto = null;
            foreach (var n in L.kto) if (n.leb == i) kto = n;
            if (stan == 1 && kto != null && kto.co == "wiaze_leb") oplot = Math.Min(1, (tF - kto.od) / LbyNaLinach.T_WIAZE_LEB);
            else if (stan >= 2) oplot = 1;
            var wezel = (x: 0.0, y: -R * 1.2);
            if (oplot > 0) wezel = zwoje(ctx, z, R, oplot, i, 0);
            if (wiazanie > 0) zwoje(ctx, z, R * 1.25, wiazanie, i + 5, 0.6);
            ctx.restore();
            // lina od łba do dłoni tego, kto go obwiązuje albo wlecze
            if (kto != null && stan is 1 or 2 && sim.creatureById(kto.id) is { } c && dlonie(sim, c, tF) is { } d)
                lina(ctx, z * sk, px + wezel.x, py + wezel.y, d.x, d.y, stan == 2 ? 0.02 : 0.25);
        }

        /// <summary>Zwoje liny wokół łba (środek łba w (0, −R)), `ile` 0…1 — ile już owinięte. Zwraca węzeł (do liny).</summary>
        static (double x, double y) zwoje(IPlotno ctx, double z, double R, double ile, int ziarno, double kat0)
        {
            const int ZWOJE = 4;
            var n = ile * ZWOJE;
            ctx.save();
            ctx.lineCap = "round";
            for (var k = 0; k < ZWOJE && k < n; k++)
            {
                var f = Math.Min(1, n - k);
                var kat = kat0 * 0.3 + (hasz(ziarno * 7 + k) - 0.5) * 0.35;
                ctx.save();
                ctx.translate(0, -R + (k - 1.5) * R * 0.42);
                ctx.rotate(kat);
                ctx.beginPath();
                ctx.ellipse(0, 0, R * 1.02, R * 0.26, 0, Math.PI * 0.05, Math.PI * 0.05 + Math.PI * 2 * f);
                ctx.strokeStyle = "rgba(20,12,6,0.9)"; ctx.lineWidth = Math.Max(1.4, z * 0.09); ctx.stroke();
                ctx.strokeStyle = "rgb(168,132,84)"; ctx.lineWidth = Math.Max(0.8, z * 0.045); ctx.stroke();
                ctx.restore();
            }
            ctx.restore();
            return (0, -R * 2.05);
        }

        // ───────────────────────────── tobół

        /// <summary>Tobół: trzy łby ściśnięte liną, węzeł u góry. (bx, by) — środek, r — promień. Zwraca węzeł (ekran).</summary>
        public static (double x, double y) tobol(IPlotno ctx, LbyCerbera L, double bx, double by, double r, double obrot, double czas)
        {
            ctx.save();
            ctx.translate(bx, by);
            ctx.rotate(obrot);
            var hGl = r * 3.6;
            var miejscaLbow = new[] { (-0.42, 0.42, -1, -0.25), (0.45, 0.45, 1, 0.3), (0.0, -0.18, 1, 0.1) };
            for (var k = 0; k < 3; k++)
            {
                var nr = k < L.nr.Count ? (int)L.nr[k] : k;
                var (ox, oy, kier, kat) = miejscaLbow[k];
                ctx.save();
                ctx.translate(ox * r, oy * r);
                ctx.rotate(kat);
                ctx.scale(kier, 1);
                RysCerber.rysujScietaGlowe(ctx, nr, hGl, 3000, false);
                ctx.restore();
            }
            // oplot: pasy na krzyż i obwód
            ctx.lineCap = "round";
            void pas(Action sciezka)
            {
                ctx.beginPath(); sciezka();
                ctx.strokeStyle = "rgba(20,12,6,0.9)"; ctx.lineWidth = Math.Max(1.6, r * 0.13); ctx.stroke();
                ctx.strokeStyle = "rgb(168,132,84)"; ctx.lineWidth = Math.Max(0.9, r * 0.065); ctx.stroke();
            }
            pas(() => ctx.ellipse(0, -r * 0.3, r * 0.92, r * 0.22, 0.05, 0, Math.PI * 2));
            pas(() => ctx.ellipse(0, r * 0.3, r * 1.02, r * 0.26, -0.04, 0, Math.PI * 2));
            pas(() => { ctx.moveTo(-r * 0.15, -r * 0.95); ctx.quadraticCurveTo(-r * 0.75, -r * 0.1, -r * 0.45, r * 0.62); });
            pas(() => { ctx.moveTo(r * 0.15, -r * 0.95); ctx.quadraticCurveTo(r * 0.8, -r * 0.05, r * 0.5, r * 0.6); });
            // węzeł
            ctx.fillStyle = "rgb(120,92,56)";
            ctx.beginPath(); ctx.arc(0, -r * 0.95, Math.Max(1.5, r * 0.14), 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(20,12,6,0.9)"; ctx.lineWidth = Math.Max(1, r * 0.05); ctx.stroke();
            ctx.restore();
            double c = Math.Cos(obrot), s = Math.Sin(obrot);
            return (bx + r * 0.95 * s, by - r * 0.95 * c);
        }

        /// <summary>Tobół przy niosących: dźwigany z ziemi, niesiony między nimi na linach, na plecach jednego, zrzucany.</summary>
        static void tobolUNiosacych(IPlotno ctx, Sim sim, Camera cam, LbyCerbera L, double tF)
        {
            var z = cam.zoom;
            var naTarasie = !L.naDole;
            var sk = naTarasie ? TarasKregu.skala(L.tg) : 1;
            var r = z * 0.62 * sk;
            // ziemia pod tobołem (tam, gdzie go związali / postawili)
            double gx, gy;
            if (naTarasie) { gx = cam.toScreenX(L.tx); gy = cam.toScreenY(RysTaras.stopa(sim, L.tx, L.tg)) - r * 0.85; }
            else { gx = cam.toScreenX(L.wx); gy = cam.toScreenY(L.wy + 1) - r * 0.85; }
            var rece = new List<(double x, double y, double h, double kier)>();
            Creature? pierwszy = null;
            foreach (var n in L.kto)
                if (sim.creatureById(n.id) is { } c && n.co != "do_tobolu")
                {
                    pierwszy ??= c;
                    if (dlonie(sim, c, tF) is { } d && LbyNaLinach.animacja(sim, c, tF) != null) rece.Add(d);
                }
            if (pierwszy == null) { tobol(ctx, L, gx, gy, r, 0.3, tF * 8); return; }
            // niosący poza kadrem albo w nieodkrytym szybie — tobół z nim
            if (!miejsca.TryGetValue(pierwszy.id, out var mp) || klatka - mp.klatka > 1) { if (naTarasie) tobol(ctx, L, gx, gy, r, 0.3, tF * 8); return; }
            // jeden niosący albo wspinaczka: na plecach
            if (rece.Count == 0 || (L.kto.Count == 1 && L.faza is "niosa" or "niosa_dol"))
            {
                if (plecy(pierwszy) is { } p) tobol(ctx, L, p.x, p.y, r * 0.95, 0.15 * Math.Sign(p.x - gx), tF * 8);
                else tobol(ctx, L, gx, gy, r, 0.3, tF * 8);
                return;
            }
            double hx = 0, hy = 0;
            foreach (var d in rece) { hx += d.x; hy += d.y; }
            hx /= rece.Count; hy /= rece.Count;
            // zwis: między dwoma — tobół wisi pod liną; jeden dźwigający — tuż pod dłońmi
            var zwis = rece.Count > 1 ? r * 1.75 : r * 1.15;
            double bx = hx, by = hy + zwis;
            var obrot = 0.0;
            var faza = L.faza;
            if (faza is "dzwigaja" or "dzwigaja_dol")
            {
                var e = gladko(Math.Min(1, (tF - L.od) / LbyNaLinach.T_DZWIGA));
                bx = gx + (bx - gx) * e; by = gy + (by - gy) * e;
            }
            else if (faza == "wrzucone")
            {
                var u = (tF - L.od) / LbyNaLinach.T_RZUT;
                if (u >= LbyNaLinach.PUSZCZA) return;           // puszczony — leci w kryptę (RysPomnik)
                // rozhuśtany: wychyla się w stronę wymachu
                obrot = 0.35 * Math.Sin((u - 0.12) / 0.5 * Math.PI * 2) * (u > 0.12 ? 1 : 0);
                puszczony = (bx, by, r);
            }
            else if (faza is "niosa" or "niosa_dol")
                obrot = 0.12 * Math.Sin(tF * 0.09);
            var wezel = tobol(ctx, L, bx, by, r, obrot, tF * 8);
            foreach (var d in rece) lina(ctx, z * sk, d.x, d.y, wezel.x, wezel.y, 0.04);
        }

        // ───────────────────────────── pomocnicze

        /// <summary>Lina z (x0, y0) do (x1, y1), zwisa o `zwis` długości.</summary>
        static void lina(IPlotno ctx, double z, double x0, double y0, double x1, double y1, double zwis)
        {
            var d = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            double mx = (x0 + x1) / 2, my = (y0 + y1) / 2 + d * zwis;
            ctx.save();
            ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(x0, y0); ctx.quadraticCurveTo(mx, my, x1, y1);
            ctx.strokeStyle = "rgba(20,12,6,0.85)"; ctx.lineWidth = Math.Max(1.6, z * 0.11); ctx.stroke();
            ctx.strokeStyle = "rgb(168,132,84)"; ctx.lineWidth = Math.Max(0.9, z * 0.055); ctx.stroke();
            ctx.restore();
        }

        static double gladko(double t) { t = t < 0 ? 0 : t > 1 ? 1 : t; return t * t * (3 - 2 * t); }
        static double hasz(double n) { var s = Math.Sin(n * 12.9898) * 43758.5453; return s - Math.Floor(s); }
    }
}
