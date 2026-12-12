// (11.12, samouczek na łące) RYSUNEK ŁĄKI — świat samouczka w dzień. Rycina rysuje tu tylko ziemię i skałę: kafle nieba
// zostawia przezroczyste, a pod nią leży niebo dnia (`niebo`: barwa nieba, słońce, chmury, dalekie wzgórza z lasem).
// Nad ryciną (`grunt`): las na pagórkach przy brzegach świata, samotne drzewa na łące, trawa z kwiatami na linii gruntu.
// Zagroda, dźwignia, kapliczka, obozowisko i zwierzęta — w RysLakaZagroda.cs i RysZwierzeta.cs.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static partial class RysLaka
    {
        /// <summary>Stały skrót liczby (0..1) — rysunek nie sięga po los gry.</summary>
        internal static double los(int n)
        {
            unchecked
            {
                int h = (n ^ (int)0x9e3779b9) * (int)0x85ebca6b;
                h = (h ^ (int)((uint)h >> 13)) * (int)0xc2b2ae35;
                return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0;
            }
        }

        static double SY => World.SURFACE_Y;
        static bool ruch => Nastroj.wolnoRuszac();

        // ------------------------------------------------------------------ niebo (pod ryciną)

        /// <summary>
        /// Niebo dnia nad łąką: błękit gęstnieje ku górze, przy horyzoncie ciepła mgiełka; słońce, wolno płynące chmury
        /// i dwa pasma dalekich wzgórz (dalsze sine, bliższe z lasem) — przesuwają się wolniej niż świat (głębia).
        /// </summary>
        public static void niebo(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            double yH = cam.toScreenY(SY);
            if (yH <= 0) return;                                        // kamera cała pod ziemią
            double dol = Math.Min(cam.vh, yH + 2);
            double yZ = cam.toScreenY(SY - 50);
            var g = ctx.createLinearGradient(0, yZ, 0, yH);
            g.addColorStop(0, Barwa.Rgba(62, 104, 152));
            g.addColorStop(0.5, Barwa.Rgba(112, 154, 192));
            g.addColorStop(0.82, Barwa.Rgba(176, 202, 214));
            g.addColorStop(1, Barwa.Rgba(232, 226, 200));
            ctx.save();
            ctx.fillStyle = g;
            ctx.fillRect(0, 0, cam.vw, dol);
            ctx.beginPath(); ctx.rect(0, 0, cam.vw, dol); ctx.clip();
            slonce(ctx, sim, cam);
            chmury(ctx, sim, cam, teraz);
            wzgorza(ctx, sim, cam, yH, 0.22, 5.2, 3.0, Barwa.Rgba(156, 178, 186), Barwa.Rgba(140, 164, 174), 11);
            wzgorza(ctx, sim, cam, yH, 0.45, 3.0, 1.8, Barwa.Rgba(124, 152, 120), Barwa.Rgba(98, 128, 96), 47);
            ctx.restore();
        }

        static void slonce(IPlotno ctx, Sim sim, Camera cam)
        {
            var z = cam.zoom;
            double sx = cam.vw * 0.74 + (sim.world.w / 2 - cam.x) * z * 0.05, sy = cam.toScreenY(SY - 31);
            double r = Math.Max(9, z * 1.9);
            if (sy < -r * 8 || sy > cam.vh + r * 8) return;
            var g = ctx.createRadialGradient(sx, sy, r * 0.6, sx, sy, r * 7);
            g.addColorStop(0, Barwa.Rgba(255, 246, 214, 0.55));
            g.addColorStop(0.35, Barwa.Rgba(255, 238, 200, 0.16));
            g.addColorStop(1, Barwa.Rgba(255, 236, 200, 0));
            ctx.fillStyle = g;
            ctx.fillRect(sx - r * 7, sy - r * 7, r * 14, r * 14);
            ctx.fillStyle = Barwa.Rgba(255, 248, 226);
            ctx.beginPath(); ctx.arc(sx, sy, r, 0, Math.PI * 2); ctx.fill();
        }

        /// <summary>Chmury: kłęby z jaśniejszym wierzchem i sinym spodem; płyną wolno w prawo (bez ruchu — stoją).</summary>
        static void chmury(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            const double P = 0.35;                          // paralaksa
            const int N = 11;
            var z = cam.zoom;
            double rozpietosc = sim.world.w * 1.7;
            double dryf = ruch ? teraz * 0.00035 : 0;      // kafle na ms
            for (int i = 0; i < N; i++)
            {
                double u0 = los(i * 31 + 7) * rozpietosc + dryf * (0.7 + 0.6 * los(i * 13 + 2));
                double u = ((u0 % rozpietosc) + rozpietosc) % rozpietosc - rozpietosc * 0.35;
                double sx = cam.vw / 2 + (u - cam.x) * z * P;
                double wyr = SY - 13 - los(i * 17 + 5) * 24;
                double sy = cam.toScreenY(wyr);
                double szer = (3.5 + los(i * 7 + 1) * 5.5) * z * 0.75, wys = szer * (0.3 + 0.12 * los(i * 5 + 9));
                if (sx + szer < 0 || sx - szer > cam.vw || sy + wys < 0 || sy - wys * 2 > cam.vh) continue;
                chmura(ctx, sx, sy, szer, wys, i);
            }
        }

        static void chmura(IPlotno ctx, double x, double y, double szer, double wys, int ziarno)
        {
            int n = 4 + (int)(los(ziarno * 3 + 1) * 3);
            // cień spodu, potem jasne kłęby nieco wyżej
            for (int warstwa = 0; warstwa < 2; warstwa++)
            {
                ctx.fillStyle = warstwa == 0 ? Barwa.Rgba(196, 206, 218, 0.95) : Barwa.Rgba(250, 249, 244, 0.97);
                ctx.beginPath();
                double dy = warstwa == 0 ? 0 : -wys * 0.16;
                double sk = warstwa == 0 ? 1 : 0.9;
                ctx.ellipse(x, y + dy, szer * 0.5 * sk, wys * 0.42 * sk, 0, 0, Math.PI * 2);
                for (int k = 0; k < n; k++)
                {
                    double f = (k + 0.5) / n - 0.5;
                    double r = wys * (0.42 + 0.34 * los(ziarno * 11 + k) ) * (1 - Math.Abs(f) * 0.9) * sk;
                    double kx = x + f * szer * 0.8, ky = y + dy - wys * 0.18 - r * 0.45;
                    ctx.moveTo(kx + r, ky);
                    ctx.arc(kx, ky, r, 0, Math.PI * 2);
                }
                ctx.fill();
            }
        }

        /// <summary>Pasmo dalekich wzgórz: profil z kilku fal, na grzbiecie (bliższe pasmo) kępy drzew.</summary>
        static void wzgorza(IPlotno ctx, Sim sim, Camera cam, double yH, double P, double wys, double fala, Barwa barwa, Barwa las, int ziarno)
        {
            var z = cam.zoom;
            double krok = Math.Max(4, z * 0.5);
            double profil(double u)
            {
                double f1 = los(ziarno) * 6.28, f2 = los(ziarno + 1) * 6.28, f3 = los(ziarno + 2) * 6.28;
                return wys + fala * (0.55 * Math.Sin(u * 0.043 + f1) + 0.3 * Math.Sin(u * 0.11 + f2) + 0.15 * Math.Sin(u * 0.29 + f3));
            }
            double uDla(double sx) => cam.x + (sx - cam.vw / 2) / (z * P);
            ctx.fillStyle = barwa;
            ctx.beginPath();
            ctx.moveTo(-krok, yH + z);
            for (double sx = -krok; sx <= cam.vw + krok; sx += krok)
                ctx.lineTo(sx, yH - profil(uDla(sx)) * z * 0.8);
            ctx.lineTo(cam.vw + krok, yH + z);
            ctx.closePath();
            ctx.fill();
            // las na grzbiecie: zaokrąglone korony, gęściej w dolinach
            double odstep = 0.9;
            double u0 = Math.Floor(uDla(-z * 2) / odstep), u1 = Math.Ceiling(uDla(cam.vw + z * 2) / odstep);
            ctx.fillStyle = las;
            ctx.beginPath();
            for (double k = u0; k <= u1; k++)
            {
                int kk = (int)k;
                double gest = 0.5 + 0.5 * Math.Sin(k * odstep * 0.07 + ziarno);
                if (los(kk * 7 + ziarno) > gest * 0.9) continue;
                double u = (k + los(kk * 3 + ziarno) * 0.6) * odstep;
                double sx = cam.vw / 2 + (u - cam.x) * z * P;
                double sy = yH - profil(u) * z * 0.8;
                double r = z * P * (0.7 + 0.6 * los(kk * 5 + ziarno + 1));
                ctx.moveTo(sx + r, sy);
                ctx.arc(sx, sy - r * 0.35, r, 0, Math.PI * 2);
            }
            ctx.fill();
        }

        // ------------------------------------------------------------------ grunt (nad ryciną, pod mrokiem)

        /// <summary>
        /// Wierzch łąki: kolumna po kolumnie pierwszy lity kafel od góry, o ile to darń (rozkopana trawa nie rośnie,
        /// pod budowlą też nie). Rząd gruntu albo -1.
        /// </summary>
        internal static double gruntKolumny(World w, double x)
        {
            if (x < 0 || x >= w.w) return -1;
            for (double y = 0; y <= SY; y++)
            {
                var t = w.get(x, y);
                if (Tiles.PASSABLE[t] == 1 || w.wPlocie(x, y)) continue;
                return t == T.SOIL ? y : -1;
            }
            return -1;
        }

        /// <summary>Las i drzewa, potem trawa z kwiatami — nad ryciną, przed mrokiem (w dzień i tak jasno).</summary>
        public static void grunt(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world;
            double yH = cam.toScreenY(SY + 1);
            if (cam.toScreenY(SY - 14) > cam.vh || yH < -cam.zoom * 12) return;
            ctx.save();
            drzewa(ctx, sim, cam, teraz);
            trawa(ctx, sim, cam, teraz);
            ctx.restore();
        }

        // ---- drzewa

        sealed class Drzewo { public double x, wys, r; public int rodzaj, id; public bool tyl; }
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<World, List<Drzewo>> lasy = new System.Runtime.CompilerServices.ConditionalWeakTable<World, List<Drzewo>>();

        /// <summary>Drzewa świata (raz na świat): las na pagórkach przy brzegach i kilka samotnych drzew na łące.</summary>
        static List<Drzewo> drzewaSwiata(World w)
        {
            if (lasy.TryGetValue(w, out var l)) return l;
            l = new List<Drzewo>();
            int id = 0;
            void dodaj(double x, bool tyl, int rodzaj = -1)
            {
                var r = los(id * 13 + 5);
                l.Add(new Drzewo
                {
                    x = x, tyl = tyl, id = id,
                    rodzaj = rodzaj >= 0 ? rodzaj : r < 0.62 ? 0 : 1,      // 0 — świerk, 1 — liściaste, 2 — brzoza
                    wys = (tyl ? 4.2 : 5) + los(id * 7 + 3) * 3,
                    r = 1.5 + los(id * 11 + 1) * 1.2,
                });
                id++;
            }
            // las: dwa rzędy (tylny niższy i ciemniejszy), gęsto przy brzegu, rzadziej ku łące
            for (int strona = 0; strona < 2; strona++)
            {
                for (double x = 1; x < w.w - 1; x += 1.4 + los((int)(x * 10) + strona) * 1.6)
                {
                    double wglab = strona == 0 ? w.lasL - x : x - w.lasP;
                    if (wglab < 0) continue;
                    if (los((int)(x * 37) + 3) > 0.35 + wglab * 0.12) continue;
                    dodaj(x, los((int)(x * 53) + 1) < 0.45);
                }
            }
            // samotne drzewa na łące: dąb na zachód od obozu, brzozy za zagrodą na pastwisku, grusza nad grotą
            double cx = w.salaStart.x;
            dodaj(cx - 33.5, false, 1);
            dodaj(cx - 46.2, true, 0);
            dodaj(cx + 47.5, false, 2);
            dodaj(cx + 49.3, true, 2);
            dodaj(cx + 63.8, false, 1);
            l.Sort((a, b) => a.tyl == b.tyl ? a.x.CompareTo(b.x) : a.tyl ? -1 : 1);
            lasy.Add(w, l);
            return l;
        }

        static void drzewa(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world; var z = cam.zoom;
            double x0 = cam.toWorldX(-z * 4) - 4, x1 = cam.toWorldX(cam.vw + z * 4) + 4;
            foreach (var d in drzewaSwiata(w))
            {
                if (d.x < x0 || d.x > x1) continue;
                var gy = gruntKolumny(w, Math.Floor(d.x));
                if (gy < 0) continue;
                double sx = cam.toScreenX(d.x), sy = cam.toScreenY(gy) + z * 0.08;
                if (sy - (d.wys + d.r) * z > cam.vh || sy < -z) continue;
                double kolys = ruch ? Math.Sin(teraz * 0.0011 + d.id * 1.7) * 0.02 : 0;
                drzewo(ctx, d, sx, sy, z, kolys);
            }
        }

        static void drzewo(IPlotno ctx, Drzewo d, double sx, double sy, double z, double kolys)
        {
            double ciemniej = d.tyl ? 0.78 : 1;
            Barwa B(double r, double g, double b) => Barwa.Rgba(r * ciemniej, g * ciemniej, b * ciemniej);
            double h = d.wys * z, r = d.r * z;
            double wx = sx + kolys * h;                               // wierzchołek odchyla się na wietrze
            if (d.rodzaj == 0)
            {
                // świerk: pień i warstwy gałęzi — trójkąty od dołu, coraz węższe
                ctx.fillStyle = B(74, 52, 36);
                ctx.fillRect(sx - z * 0.16, sy - h * 0.3, z * 0.32, h * 0.3);
                int warstw = 4;
                for (int k = 0; k < warstw; k++)
                {
                    double f0 = 0.18 + k * 0.2, f1 = f0 + 0.42;
                    double szer = r * (1.15 - k * 0.22);
                    double yb = sy - h * f0, yt = sy - h * Math.Min(1, f1);
                    double xs = sx + (wx - sx) * f0, xt = sx + (wx - sx) * Math.Min(1, f1);
                    ctx.fillStyle = k % 2 == 0 ? B(46, 78, 52) : B(54, 88, 58);
                    ctx.beginPath();
                    ctx.moveTo(xs - szer, yb);
                    ctx.quadraticCurveTo(xs - szer * 0.4, yb - (yb - yt) * 0.15, xt, yt);
                    ctx.quadraticCurveTo(xs + szer * 0.4, yb - (yb - yt) * 0.15, xs + szer, yb);
                    ctx.closePath();
                    ctx.fill();
                    // światło z prawej
                    ctx.fillStyle = B(86, 124, 74);
                    ctx.beginPath();
                    ctx.moveTo(xt, yt);
                    ctx.quadraticCurveTo(xs + szer * 0.4, yb - (yb - yt) * 0.15, xs + szer, yb);
                    ctx.lineTo(xs + szer * 0.45, yb);
                    ctx.closePath();
                    ctx.fill();
                }
                return;
            }
            // liściaste i brzoza: pień z rozwidleniem, korona z kilku kłębów (cień, liście, światło)
            bool brzoza = d.rodzaj == 2;
            double pien = brzoza ? z * 0.22 : z * 0.36;
            ctx.fillStyle = brzoza ? B(226, 222, 208) : B(84, 62, 44);
            ctx.beginPath();
            ctx.moveTo(sx - pien, sy);
            ctx.lineTo(sx - pien * 0.45, sy - h * 0.62);
            ctx.lineTo(wx + pien * 0.45, sy - h * 0.62);
            ctx.lineTo(sx + pien, sy);
            ctx.closePath();
            ctx.fill();
            if (brzoza)
            {
                ctx.fillStyle = B(40, 36, 32);
                for (int k = 0; k < 5; k++)
                {
                    double yy = sy - h * (0.08 + k * 0.11);
                    ctx.fillRect(sx - pien * 0.6 + los(d.id * 19 + k) * pien * 0.6, yy, pien * 0.7, Math.Max(1, z * 0.07));
                }
            }
            double cyK = sy - h * 0.72, rK = brzoza ? r * 0.8 : r;
            var kleby = brzoza ? 6 : 7;
            for (int warstwa = 0; warstwa < 3; warstwa++)
            {
                ctx.fillStyle = warstwa == 0 ? (brzoza ? B(76, 112, 58) : B(50, 84, 46))
                    : warstwa == 1 ? (brzoza ? B(104, 146, 70) : B(70, 110, 56))
                    : (brzoza ? B(150, 182, 92) : B(108, 146, 74));
                ctx.beginPath();
                for (int k = 0; k < kleby; k++)
                {
                    double a = k / (double)kleby * Math.PI * 2 + d.id;
                    double rr = rK * (0.52 + 0.2 * los(d.id * 23 + k)) * (warstwa == 2 ? 0.55 : warstwa == 1 ? 0.85 : 1);
                    double kx = (sx + (wx - sx) * 0.75) + Math.Cos(a) * rK * 0.55 + (warstwa == 2 ? rK * 0.22 : warstwa == 1 ? rK * 0.06 : 0);
                    double ky = cyK + Math.Sin(a) * rK * 0.42 * (brzoza ? 1.4 : 1) - (warstwa == 2 ? rK * 0.25 : warstwa == 1 ? rK * 0.1 : 0);
                    ctx.moveTo(kx + rr, ky);
                    ctx.arc(kx, ky, rr, 0, Math.PI * 2);
                }
                ctx.fill();
            }
        }

        // ---- trawa

        static readonly Barwa[] ZIELEN =
        {
            Barwa.Rgba(58, 92, 40), Barwa.Rgba(84, 124, 54), Barwa.Rgba(118, 156, 70),
        };

        /// <summary>Trawa: darń na wierzchu kafla i źdźbła kołysane wiatrem; tu i ówdzie kwiaty.</summary>
        static void trawa(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world; var z = cam.zoom;
            int x0 = (int)Math.Max(0, Math.Floor(cam.toWorldX(0)) - 1), x1 = (int)Math.Min(w.w - 1, Math.Ceiling(cam.toWorldX(cam.vw)) + 1);
            var grunt = new double[x1 - x0 + 1];
            for (int x = x0; x <= x1; x++) grunt[x - x0] = gruntKolumny(w, x);
            // darń: zielony pas na wierzchu ziemi, schodzi też po bokach stopni
            ctx.fillStyle = Barwa.Rgba(64, 98, 44);
            ctx.beginPath();
            for (int x = x0; x <= x1; x++)
            {
                var gy = grunt[x - x0];
                if (gy < 0) continue;
                double sx = cam.toScreenX(x), sy = cam.toScreenY(gy);
                ctx.rect(sx - 0.5, sy - 0.5, z + 1, z * 0.34);
                // stopień w dół obok: darń zawija się na krawędzi
                var lewy = x > x0 ? grunt[x - x0 - 1] : gy;
                var prawy = x < x1 ? grunt[x - x0 + 1] : gy;
                if (lewy > gy) ctx.rect(sx - 0.5, sy, z * 0.18, z * 0.55);
                if (prawy > gy) ctx.rect(sx + z * 0.82, sy, z * 0.18 + 0.5, z * 0.55);
            }
            ctx.fill();
            ctx.fillStyle = Barwa.Rgba(104, 146, 62);
            ctx.beginPath();
            for (int x = x0; x <= x1; x++)
            {
                var gy = grunt[x - x0];
                if (gy < 0) continue;
                ctx.rect(cam.toScreenX(x) - 0.5, cam.toScreenY(gy) - 0.5, z + 1, Math.Max(1, z * 0.07));
            }
            ctx.fill();
            if (z < 4) return;
            // źdźbła: trzy odcienie, każdy jedną ścieżką
            int naKafel = z < 8 ? 4 : z < 16 ? 7 : 10;
            double czas = ruch ? teraz : 0;
            for (int odcien = 0; odcien < 3; odcien++)
            {
                ctx.fillStyle = ZIELEN[odcien];
                ctx.beginPath();
                for (int x = x0; x <= x1; x++)
                {
                    var gy = grunt[x - x0];
                    if (gy < 0) continue;
                    double sx = cam.toScreenX(x), sy = cam.toScreenY(gy) + z * 0.06;
                    for (int k = 0; k < naKafel; k++)
                    {
                        int n = x * 16 + k;
                        if ((int)(los(n * 5 + 1) * 3) != odcien) continue;
                        double bx = sx + (k + 0.2 + los(n * 7) * 0.6) / naKafel * z;
                        double h = z * (0.3 + 0.5 * los(n * 3 + 2)) * (odcien == 2 ? 0.8 : 1);
                        double wiatr = Math.Sin(czas * 0.0016 + x * 0.45 + k * 0.7) * 0.5 + Math.Sin(czas * 0.0007 + x * 0.13) * 0.5;
                        double tx = bx + (wiatr * 0.28 + (los(n * 9) - 0.5) * 0.4) * h;
                        double sz = Math.Max(0.6, z * 0.045);
                        ctx.moveTo(bx - sz, sy);
                        ctx.quadraticCurveTo(bx - sz * 0.5 + (tx - bx) * 0.3, sy - h * 0.6, tx, sy - h);
                        ctx.quadraticCurveTo(bx + sz * 0.5 + (tx - bx) * 0.3, sy - h * 0.6, bx + sz, sy);
                        ctx.closePath();
                    }
                }
                ctx.fill();
            }
            if (z < 7) return;
            // kwiaty: stokrotki, jaskry, chabry i maki — co kilka kafli, nie w obozie przy kapliczce
            for (int x = x0; x <= x1; x++)
            {
                var gy = grunt[x - x0];
                if (gy < 0) continue;
                double l = los(x * 29 + 17);
                if (l > 0.3) continue;
                int rodzaj = (int)(los(x * 41 + 3) * 4);
                double sx = cam.toScreenX(x + 0.2 + los(x * 43) * 0.6), sy = cam.toScreenY(gy);
                double wiatr = Math.Sin(czas * 0.0016 + x * 0.45) * z * 0.05;
                kwiat(ctx, sx, sy, z, rodzaj, wiatr, los(x * 47 + 5));
            }
        }

        static void kwiat(IPlotno ctx, double x, double y, double z, int rodzaj, double wiatr, double wys)
        {
            double h = z * (0.32 + 0.25 * wys);
            double kx = x + wiatr, ky = y - h;
            ctx.strokeStyle = Barwa.Rgba(70, 108, 48);
            ctx.lineWidth = Math.Max(0.8, z * 0.04);
            ctx.beginPath(); ctx.moveTo(x, y); ctx.quadraticCurveTo(x, y - h * 0.5, kx, ky); ctx.stroke();
            double r = z * 0.075;
            Barwa platki, srodek;
            switch (rodzaj)
            {
                case 0: platki = Barwa.Rgba(246, 244, 236); srodek = Barwa.Rgba(232, 190, 60); break;   // stokrotka
                case 1: platki = Barwa.Rgba(240, 206, 58); srodek = Barwa.Rgba(206, 160, 40); break;    // jaskier
                case 2: platki = Barwa.Rgba(92, 128, 214); srodek = Barwa.Rgba(60, 80, 160); break;     // chaber
                default: platki = Barwa.Rgba(204, 54, 40); srodek = Barwa.Rgba(40, 24, 20); r *= 1.25; break;  // mak
            }
            ctx.fillStyle = platki;
            ctx.beginPath();
            for (int k = 0; k < 5; k++)
            {
                double a = k * Math.PI * 2 / 5;
                double px = kx + Math.Cos(a) * r, py = ky + Math.Sin(a) * r;
                ctx.moveTo(px + r * 0.75, py);
                ctx.arc(px, py, r * 0.75, 0, Math.PI * 2);
            }
            ctx.fill();
            ctx.fillStyle = srodek;
            ctx.beginPath(); ctx.arc(kx, ky, r * 0.6, 0, Math.PI * 2); ctx.fill();
        }
    }
}
