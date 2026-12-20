// (20.12, prośba użytkownika — PODGLĄD) WEJŚCIE NA TARAS W GŁĘBI: szyb ze światłem dnia i szyb z liną (kozioł)
// nie stoją na przednim skraju tarasu, tylko dalej w głąb posadzki. Na posadzce w głębi GLEB_WEJSCIA są dwa otwory
// (światło wpada w lewy, lina schodzi w prawy); kozioł, kładka i lina rysują się w rzucie tarasu (mniejsze i wyżej
// na ekranie). Przekrój pod ziemią zostaje, jak był. Symulacja (kto gdzie wchodzi na linę) jeszcze się nie zmienia.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawySwiat;

namespace Trzewia.Rysunek
{
    public static class RysWejscie
    {
        /// <summary>Głębia (kafle) wejścia na posadzce tarasu.</summary>
        public const double GLEB_WEJSCIA = 10.5;

        /// <summary>Wejście rysuje się w głębi tarasu (taras w 3D).</summary>
        public static bool wGlebi(Sim sim) => RysTaras.jest(sim);

        /// <summary>
        /// Przenosi rysunek stojący na linii gruntu przy kolumnie `x` na posadzkę w głębi wejścia: punkt (x, SURFACE_Y)
        /// trafia na posadzkę w głębi, a reszta maleje wokół niego jak postacie w głębi.
        /// </summary>
        public static void naWejscie(IPlotno ctx, Sim sim, Camera cam, double x)
        {
            double sx = cam.toScreenX(x), sy0 = cam.toScreenY(World.SURFACE_Y);
            var syG = cam.toScreenY(RysTaras.posadzka(sim, x, GLEB_WEJSCIA));
            var s = TarasKregu.skala(GLEB_WEJSCIA);
            ctx.translate(sx, syG); ctx.scale(s, s); ctx.translate(-sx, -sy0);
        }

        /// <summary>Otwory w posadzce i światło dnia wpadające w szyb — po posadzce, przed postaciami.</summary>
        public static void rysuj(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            if (!wGlebi(sim) || sim.world.salaOltarza.x1 < 0) return;
            var w = sim.world; var z = cam.zoom;
            var pol = (int)SWIAT.warstwy.szyb >> 1;
            var wiad = SWIAT.warstwy.szybWiadra.szer;
            var t = Nastroj.wolnoRuszac() ? teraz / 1000 : 0;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            otwor(ctx, sim, cam, w.szybX - pol - 0.15, w.szybX + pol + 1.15, true, t);
            otwor(ctx, sim, cam, w.szybWiadraX - 0.35, w.szybWiadraX + wiad + 0.35, false, t);
            // światło dnia z góry, w otwór
            var cx = w.szybX + 0.5;
            double sx = cam.toScreenX(cx), sy = cam.toScreenY(RysTaras.posadzka(sim, cx, GLEB_WEJSCIA));
            var hw = (pol + 0.6) * z * TarasKregu.skala(GLEB_WEJSCIA);
            ctx.globalCompositeOperation = "lighter";
            var g = ctx.createLinearGradient(0, 0, 0, sy);
            g.addColorStop(0, "rgba(244,232,200,0)");
            g.addColorStop(0.35, "rgba(244,232,200,0.07)");
            g.addColorStop(1, "rgba(250,238,206,0.2)");
            ctx.fillStyle = g;
            ctx.beginPath();
            ctx.moveTo(sx - hw * 1.6, 0); ctx.lineTo(sx + hw * 1.6, 0); ctx.lineTo(sx + hw, sy); ctx.lineTo(sx - hw, sy);
            ctx.closePath(); ctx.fill();
            var g2 = ctx.createLinearGradient(0, 0, 0, sy);
            g2.addColorStop(0, "rgba(255,244,214,0)"); g2.addColorStop(1, "rgba(255,244,214,0.14)");
            ctx.fillStyle = g2;
            ctx.beginPath();
            ctx.moveTo(sx - hw * 0.6, 0); ctx.lineTo(sx + hw * 0.6, 0); ctx.lineTo(sx + hw * 0.4, sy); ctx.lineTo(sx - hw * 0.4, sy);
            ctx.closePath(); ctx.fill();
            // plama światła na krawędzi otworu i pył w snopie
            var rg = ctx.createRadialGradient(sx, sy, 0, sx, sy, hw * 2.2);
            rg.addColorStop(0, "rgba(255,240,200,0.22)"); rg.addColorStop(1, "rgba(255,240,200,0)");
            ctx.fillStyle = rg;
            ctx.beginPath(); ctx.ellipse(sx, sy, hw * 2.2, hw * 0.8, 0, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "rgba(255,244,220,0.5)";
            for (int i = 0; i < 26; i++)
            {
                var f = (Pieklo.los(i * 13 + 5) + t * 0.05 * (0.5 + Pieklo.los(i * 7))) % 1;
                var px = sx + (Pieklo.los(i * 29 + 1) - 0.5) * hw * (1.6 - f * 0.8) * 1.6;
                ctx.beginPath(); ctx.arc(px, sy * f, Math.Max(0.6, z * 0.04), 0, Math.PI * 2); ctx.fill();
            }
            ctx.restore();
        }

        /// <summary>Otwór w posadzce od x0 do x1 w głębi wejścia: czarna gardziel, obmurowanie, a w szybie ze światłem — łuna z dołu.</summary>
        static void otwor(IPlotno ctx, Sim sim, Camera cam, double x0, double x1, bool swiatlo, double t)
        {
            var z = cam.zoom;
            const double G = GLEB_WEJSCIA, DG = 1.0;
            double P(double x, double g) => cam.toScreenY(RysTaras.posadzka(sim, x, g));
            double X(double x) => cam.toScreenX(x);
            var cx = (x0 + x1) / 2;
            double xl = X(x0), xr = X(x1), yt = P(cx, G + DG), yb = P(cx, G - DG), yc = P(cx, G);
            double rx = (xr - xl) / 2, ry = (yb - yt) / 2, mx = (xl + xr) / 2, my = (yt + yb) / 2;
            // obmurowanie: pierścień kamieni
            ctx.fillStyle = "rgba(58,44,34,1)";
            ctx.beginPath(); ctx.ellipse(mx, my, rx + z * 0.45, ry + z * 0.22, 0, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(14,10,8,0.95)"; ctx.lineWidth = Math.Max(0.8, z * 0.05); ctx.stroke();
            var n = (int)Math.Max(8, (x1 - x0) * 5);
            for (int i = 0; i < n; i++)
            {
                var a = i / (double)n * Math.PI * 2;
                double kx = mx + Math.Cos(a) * (rx + z * 0.25), ky = my + Math.Sin(a) * (ry + z * 0.12);
                ctx.fillStyle = i % 3 == 0 ? "rgba(92,74,58,1)" : i % 3 == 1 ? "rgba(76,60,46,1)" : "rgba(104,84,64,1)";
                ctx.beginPath(); ctx.ellipse(kx, ky, z * 0.22, z * 0.11, a, 0, Math.PI * 2); ctx.fill();
                ctx.strokeStyle = "rgba(14,10,8,0.8)"; ctx.lineWidth = Math.Max(0.6, z * 0.03); ctx.stroke();
            }
            // gardziel
            var gg = ctx.createLinearGradient(0, yt, 0, yb);
            gg.addColorStop(0, "rgba(4,3,3,1)"); gg.addColorStop(0.6, "rgba(10,7,6,1)"); gg.addColorStop(1, "rgba(26,18,14,1)");
            ctx.fillStyle = gg;
            ctx.beginPath(); ctx.ellipse(mx, my, rx, ry, 0, 0, Math.PI * 2); ctx.fill();
            // widoczna ściana szybu po przeciwnej stronie (tylna krawędź oświetlona)
            ctx.strokeStyle = swiatlo ? "rgba(214,190,150,0.55)" : "rgba(120,96,72,0.5)"; ctx.lineWidth = Math.Max(0.8, z * 0.06);
            ctx.beginPath(); ctx.ellipse(mx, my, rx * 0.96, ry * 0.9, 0, Math.PI * 1.05, Math.PI * 1.95); ctx.stroke();
            if (swiatlo)
            {
                ctx.save();
                ctx.globalCompositeOperation = "lighter";
                var rg = ctx.createRadialGradient(mx, my + ry * 0.2, 0, mx, my + ry * 0.2, rx);
                rg.addColorStop(0, "rgba(255,214,150,0.22)"); rg.addColorStop(1, "rgba(255,214,150,0)");
                ctx.fillStyle = rg;
                ctx.beginPath(); ctx.ellipse(mx, my, rx, ry, 0, 0, Math.PI * 2); ctx.fill();
                ctx.restore();
            }
        }

        /// <summary>Lina z bloczka kozła (już w rzucie wejścia) w otwór szybu.</summary>
        public static void linaWOtwor(IPlotno ctx, Sim sim, Camera cam, double bx, double by)
        {
            var z = cam.zoom;
            var x = sim.world.szybWiadraX + SWIAT.warstwy.szybWiadra.szer / 2.0;
            double sx = cam.toScreenX(x), sy0 = cam.toScreenY(World.SURFACE_Y);
            var syG = cam.toScreenY(RysTaras.posadzka(sim, x, GLEB_WEJSCIA));
            var s = TarasKregu.skala(GLEB_WEJSCIA);
            double X(double xx) => sx + (cam.toScreenX(xx) - sx) * s;
            double Y(double yy) => syG + (cam.toScreenY(yy) - sy0) * s;
            var gr = Math.Max(1, z * 0.08 * s);
            ctx.save();
            ctx.lineCap = "round";
            ctx.strokeStyle = "rgba(20,12,8,0.85)"; ctx.lineWidth = gr + 1.2;
            ctx.beginPath(); ctx.moveTo(X(bx), Y(by)); ctx.lineTo(X(bx), syG + z * 0.1); ctx.stroke();
            ctx.strokeStyle = "rgba(176,140,92,0.95)"; ctx.lineWidth = gr; ctx.stroke();
            ctx.restore();
        }
    }
}
