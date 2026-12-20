// (20.12, prośba użytkownika — próba) CAŁA GRA W TRZECH WYMIARACH, JAK TARAS: każde pomieszczenie i korytarz pod
// ziemią dostaje głębię. Przekrój zostaje przednią płaszczyzną, a w głąb ekranu (ku punktowi zbiegu nad środkiem
// widoku) odchodzą: posadzka, strop i boczne ściany wykutej pustki. Tylna ściana (dawny rysunek ryciny) leży dalej,
// przygaszona mgłą głębi. Postacie zostają płaskie, jak na tarasie.
//  - Każda krawędź między pustką a skałą to czworokąt: od krawędzi na przekroju do jej rzutu w głąb. Rzut zależy tylko
//    od punktu na ekranie, więc sąsiednie kafle i narożniki dzielą krawędzie (narożnik wychodzi na skos sam).
//  - Rysuje się tylko ściany zwrócone ku widzowi (te, które w głąb wchodzą w pustkę); reszta jest za skałą.
//  - Każda ściana w trzech pasach, coraz ciemniej w głąb; na posadzce spoiny płyt biegną ku punktowi zbiegu.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class Glebia3D
    {
        /// <summary>Włącznik próby (do porównań przed/po).</summary>
        public static bool Wlaczona = true;
        /// <summary>Jaka część drogi do punktu zbiegu to głębia pomieszczenia, i jej najwięcej (kafle).</summary>
        const double F = 0.34, DMAX = 3.2;
        const int PASY = 5;

        // ściany: posadzka, strop, lewa/prawa
        static readonly string[][] BARWY =
        {
            new[] { "rgb(150,104,70)", "rgb(132,90,62)", "rgb(112,76,54)", "rgb(94,63,46)", "rgb(76,51,39)" },   // posadzka (jak błoto tarasu, w głąb ciemniej)
            new[] { "rgb(40,30,27)", "rgb(36,27,24)", "rgb(32,24,22)", "rgb(28,21,19)", "rgb(24,18,17)" },      // strop
            new[] { "rgb(86,62,48)", "rgb(76,55,43)", "rgb(66,48,38)", "rgb(57,42,34)", "rgb(48,36,30)" },      // ściany boczne
        };

        /// <summary>Cała pustka w widoku (z mgłą na tylnej ścianie).</summary>
        public static void rysuj(IPlotno ctx, Sim sim, Camera cam, double teraz) =>
            rysujObszar(ctx, sim, cam, 0, sim.world.w - 1, 0, sim.world.h - 1, true, 1);

        /// <summary>
        /// Głębia jeszcze raz w prostokącie kafli — po tylnej ścianie gotowego pokoju albo lochu, które zakrywają pustkę
        /// (przed wyposażeniem). `krycie` &lt; 1 — gdy wyposażenie rysuje się razem ze ścianą i ma prześwitywać.
        /// </summary>
        public static void obszar(IPlotno ctx, Sim sim, Camera cam, double x0, double x1, double y0, double y1, double krycie = 1) =>
            rysujObszar(ctx, sim, cam, x0, x1, y0, y1, false, krycie);

        static void rysujObszar(IPlotno ctx, Sim sim, Camera cam, double bx0, double bx1, double by0, double by1, bool mgla, double krycie)
        {
            if (!Wlaczona || sim.laka) return;
            var w = sim.world;
            double z = cam.zoom;
            if (z < 3) return;
            int x0 = Math.Max((int)Math.Max(0, bx0), (int)Math.Floor(cam.toWorldX(-z))), x1 = Math.Min((int)Math.Min(w.w - 1, bx1), (int)Math.Ceiling(cam.toWorldX(cam.vw + z)));
            int y0 = Math.Max((int)Math.Max(World.SURFACE_Y + 1, by0), (int)Math.Floor(cam.toWorldY(-z))), y1 = Math.Min((int)Math.Min(w.h - 1, by1), (int)Math.Ceiling(cam.toWorldY(cam.vh + z)));
            if (y0 > y1 || x0 > x1) return;
            // punkt zbiegu: środek widoku, trochę nad nim — patrzymy lekko z góry, jak na taras
            double vx = cam.vw / 2, vy = cam.vh * 0.32;
            double dm = DMAX * z;
            // skrót w głąb liczony osobno w poziomie i w pionie: krawędzie poziome i pionowe zostają proste
            (double dx, double dy) glab(double sx, double sy)
            {
                double ox = vx - sx, oy = vy - sy;
                double kx = Math.Abs(ox) * F > dm * 1.6 ? dm * 1.6 / Math.Abs(ox) : F;
                double ky = Math.Abs(oy) * F > dm ? dm / Math.Abs(oy) : F;
                return (ox * kx, oy * ky);
            }
            bool pusto(int x, int y) => y > World.SURFACE_Y && w.passable(x, y);

            ctx.save();
            ctx.globalAlpha = krycie;
            // mgła głębi na tylnej ścianie pustki
            ctx.beginPath();
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (pusto(x, y)) ctx.rect(cam.toScreenX(x) - 0.5, cam.toScreenY(y) - 0.5, z + 1, z + 1);
            if (mgla) { ctx.fillStyle = "rgba(14,9,9,0.38)"; ctx.fill(); }
            // wszystko dalej tylko w pustce: ściana sięgająca głębiej niż korytarz chowa się za skałą
            ctx.clip();

            // trzy rodzaje ścian, każdy w PASY pasach (od krawędzi w głąb)
            for (int rodzaj = 2; rodzaj >= 0; rodzaj--)
            {
                // rodzaje rysujemy: boczne, strop, posadzka na wierzchu (posadzka zawsze z przodu przy narożnikach)
                int r = rodzaj == 2 ? 2 : rodzaj == 1 ? 1 : 0;
                for (int pas = 0; pas < PASY; pas++)
                {
                    double a = (double)pas / PASY, b = (double)(pas + 1) / PASY;
                    ctx.beginPath();
                    var cos = false;
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                        {
                            if (!pusto(x, y)) continue;
                            double sx = cam.toScreenX(x), sy = cam.toScreenY(y);
                            // krawędź (A→B) i kierunek do wnętrza kafla (nx, ny)
                            if (r == 0 && !pusto(x, y + 1)) cos |= sciana(ctx, sx, sy + z, sx + z, sy + z, 0, -1, a, b, glab);
                            if (r == 1 && !pusto(x, y - 1) && y - 1 > World.SURFACE_Y) cos |= sciana(ctx, sx, sy, sx + z, sy, 0, 1, a, b, glab);
                            if (r == 2)
                            {
                                if (!pusto(x - 1, y)) cos |= sciana(ctx, sx, sy, sx, sy + z, 1, 0, a, b, glab);
                                if (!pusto(x + 1, y)) cos |= sciana(ctx, sx + z, sy, sx + z, sy + z, -1, 0, a, b, glab);
                            }
                        }
                    if (!cos) break;
                    ctx.fillStyle = BARWY[r][pas];
                    ctx.fill();
                }
            }

            // spoiny posadzki ku punktowi zbiegu, kant przedni (światło na krawędzi) i linia styku z tylną ścianą
            ctx.lineCap = "round";
            ctx.beginPath();
            var kant = new System.Collections.Generic.List<(double, double, double, double)>();
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    if (!pusto(x, y) || pusto(x, y + 1)) continue;
                    double sx = cam.toScreenX(x), sy = cam.toScreenY(y + 1);
                    var (dx, dy) = glab(sx, sy);
                    if (dy >= 0) continue;
                    if ((x & 1) == 0) { ctx.moveTo(sx, sy); ctx.lineTo(sx + dx, sy + dy); }
                    // poprzeczna spoina w połowie głębi, co drugi kafel przesunięta (płyty)
                    var (ex, ey) = glab(sx + z, sy);
                    foreach (var f0 in new[] { 0.18, 0.42, 0.7 })
                    {
                        var f = f0 + ((x & 1) == 0 ? 0 : 0.08);
                        ctx.moveTo(sx + dx * f, sy + dy * f); ctx.lineTo(sx + z + ex * f, sy + ey * f);
                    }
                }
            ctx.strokeStyle = "rgba(20,12,10,0.55)";
            ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.stroke();

            // linia styku ścian z tylną ścianą (ciemna) i kant przekroju (jasny, łuna)
            ctx.beginPath();
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    if (!pusto(x, y)) continue;
                    double sx = cam.toScreenX(x), sy = cam.toScreenY(y);
                    if (!pusto(x, y + 1)) krawedzTylna(ctx, sx, sy + z, sx + z, sy + z, 0, -1, glab);
                    if (!pusto(x, y - 1) && y - 1 > World.SURFACE_Y) krawedzTylna(ctx, sx, sy, sx + z, sy, 0, 1, glab);
                    if (!pusto(x - 1, y)) krawedzTylna(ctx, sx, sy, sx, sy + z, 1, 0, glab);
                    if (!pusto(x + 1, y)) krawedzTylna(ctx, sx + z, sy, sx + z, sy + z, -1, 0, glab);
                }
            ctx.strokeStyle = "rgba(8,5,5,0.8)";
            ctx.lineWidth = Math.Max(1, z * 0.07);
            ctx.stroke();

            ctx.beginPath();
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    if (!pusto(x, y) || pusto(x, y + 1)) continue;
                    double sx = cam.toScreenX(x), sy = cam.toScreenY(y + 1);
                    ctx.moveTo(sx, sy); ctx.lineTo(sx + z, sy);
                }
            ctx.strokeStyle = "rgba(170,112,70,0.35)";
            ctx.lineWidth = Math.Max(1, z * 0.06);
            ctx.stroke();
            ctx.restore();
        }

        /// <summary>Pas ściany od krawędzi A–B w głąb (od a do b głębi). Tylko gdy głąb wchodzi w pustkę (nx, ny).</summary>
        static bool sciana(IPlotno ctx, double ax, double ay, double bx, double by, double nx, double ny, double a, double b,
            Func<double, double, (double, double)> glab)
        {
            var (dax, day) = glab(ax, ay);
            var (dbx, dby) = glab(bx, by);
            if ((dax + dbx) * nx + (day + dby) * ny <= 0.01) return false;
            ctx.moveTo(ax + dax * a, ay + day * a);
            ctx.lineTo(bx + dbx * a, by + dby * a);
            ctx.lineTo(bx + dbx * b, by + dby * b);
            ctx.lineTo(ax + dax * b, ay + day * b);
            ctx.closePath();
            return true;
        }

        static void krawedzTylna(IPlotno ctx, double ax, double ay, double bx, double by, double nx, double ny,
            Func<double, double, (double, double)> glab)
        {
            var (dax, day) = glab(ax, ay);
            var (dbx, dby) = glab(bx, by);
            if ((dax + dbx) * nx + (day + dby) * ny <= 0.01) return;
            ctx.moveTo(ax + dax, ay + day);
            ctx.lineTo(bx + dbx, by + dby);
        }
    }
}
