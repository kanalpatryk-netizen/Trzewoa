// Warstwa, która robi z płyty starą rycinę: rytowana ciemność na brzegach, oddychająca razem z kryptą, i patyna
// odbitki. Do tego glif — wspólny znak ołtarza, pieczęci i efektów — i losy (xorshift dla rysunków).
// (11.12: skala głębokości w nieznanym piśmie i znaki w nieodkrytej skale usunięte — relikty pierwszych wersji.)
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Prostokąt płyty (x, y, w, h) — jak Plate w TS (pełny Plate: etap 5).</summary>
    public struct ProstokatPlyty
    {
        public double x, y, w, h;
        public ProstokatPlyty(double x, double y, double w, double h) { this.x = x; this.y = y; this.w = w; this.h = h; }
    }

    public sealed class Tajemnica
    {
        // ------------------------------------------------------------------ nieznane pismo

        static readonly Dictionary<double, Path2D> glify = new Dictionary<double, Path2D>();

        /// <summary>Xorshift z ziarna (tajemnica.ts: losy).</summary>
        public static Func<double> losy(double ziarno)
        {
            uint s = Js.Js.ToUint32(ziarno * 2654435761.0);
            if (s == 0) s = 1;
            return () =>
            {
                s ^= s << 13; s ^= s >> 17; s ^= s << 5;
                return s / 4294967296.0;
            };
        }

        /// <summary>
        /// Glif na siatce 3×3 w polu [−1, 1]: pień, dwie–cztery kreski między węzłami, czasem oczko albo haczyk.
        /// `zawilosc` dokłada kresek — im głębiej, tym dziwniej.
        /// </summary>
        public static Path2D glif(double ziarno, double zawilosc = 0)
        {
            var klucz = ziarno * 8 + Math.Min(7, zawilosc);
            lock (glify) { if (glify.TryGetValue(klucz, out var gotowy)) return gotowy; }
            var r = losy(ziarno + 17);
            var p = new Path2D();
            double w(int i) => (i - 1) * 0.9;           // węzeł siatki
            if (r() < 0.7)
            {
                var x = w(new[] { 0, 1, 1, 2 }[(int)(r() * 4)]);
                p.moveTo(x, -0.95); p.lineTo(x, 0.95);
            }
            var kresek = 2 + (int)(r() * 2) + Math.Min(3, zawilosc);
            for (int k = 0; k < kresek; k++)
            {
                int a = (int)(r() * 9), b = (a + 1 + (int)(r() * 7)) % 9;
                double x1 = w(a % 3), y1 = w(a / 3), x2 = w(b % 3), y2 = w(b / 3);
                p.moveTo(x1, y1);
                if (r() < 0.3) p.quadraticCurveTo((x1 + x2) / 2 + (r() - 0.5) * 1.2, (y1 + y2) / 2 + (r() - 0.5) * 1.2, x2, y2);
                else p.lineTo(x2, y2);
            }
            if (r() < 0.35)
            {
                var a = (int)(r() * 9);
                double x = w(a % 3), y = w(a / 3);
                p.moveTo(x + 0.28, y); p.arc(x, y, 0.28, 0, Math.PI * 2);
            }
            if (r() < 0.3) { var x = w((int)(r() * 3)); p.moveTo(x - 0.15, 1.2); p.lineTo(x + 0.15, 1.2); }
            lock (glify) glify[klucz] = p;
            return p;
        }

        // ---------------------------------------------------------------- oddech rdzenia

        /// <summary>Oddech rdzenia 0..1 — ten sam rytm, którym dudni rezonans skały; bez dźwięku — z zegara.</summary>
        public static double oddechRdzenia(Sim sim, double teraz, double? zDzwieku)
        {
            var s = zDzwieku ?? JsM.Sin((teraz / 1000) * (0.5 + sim.sen * 2));
            return 0.5 + 0.5 * s;
        }

        // ------------------------------------------------------------ bufory pod płytę

        sealed class Bufor { public IPlotno c = null!; public double w, h, k; }

        static Bufor nowyBufor(double w, double h, double k) =>
            new Bufor { c = Plotno.Nowe((int)Math.Max(1, Math.Round(w * k, MidpointRounding.AwayFromZero)), (int)Math.Max(1, Math.Round(h * k, MidpointRounding.AwayFromZero))), w = w, h = h, k = k };

        static double skalaEkranu(IPlotno ctx)
        {
            var t = ctx.getTransform();
            return Math.Min(3, Math.Max(1, Math.Sqrt(t.a * t.a + t.b * t.b)));
        }

        /// <summary>Rytowana winieta: brzegi płyty gęstnieją kreską, jak cień na starym miedziorycie.</summary>
        static void rysujWiniete(Bufor b)
        {
            var g = b.c;
            double w = b.w, h = b.h, k = b.k;
            g.setTransform(k, 0, 0, k, 0, 0);
            double cx = w / 2, cy = h / 2;
            // miękki cień pod kreską
            g.save();
            g.translate(cx, cy);
            g.scale(w / 2, h / 2);
            var rg = g.createRadialGradient(0, 0, 0.55, 0, 0, 1.45);
            rg.addColorStop(0, "rgba(6,4,3,0)");
            rg.addColorStop(0.45, "rgba(6,4,3,0.1)");
            rg.addColorStop(1, "rgba(4,3,2,0.42)");
            g.fillStyle = rg;
            g.fillRect(-1, -1, 2, 2);
            g.restore();

            // siła kreski: 0 w środku, 1 w rogu — elipsa dopasowana do płyty
            double sila(double x, double y)
            {
                double dx = (x - cx) / (w / 2), dy = (y - cy) / (h / 2);
                var d = Math.Sqrt(dx * dx * 0.8 + dy * dy * 0.8 + Math.Max(dx * dx, dy * dy) * 0.35);
                return Math.Max(0, Math.Min(1, (d - 0.8) / 0.45));
            }
            const int POZIOMY = 7;
            var sciezki = new Path2D[POZIOMY];
            for (int i = 0; i < POZIOMY; i++) sciezki[i] = new Path2D();
            var r = losy(91);
            void kreskuj(double kier, double odstep, double prog)
            {
                for (double c = -h; c < w; c += odstep)
                {
                    var drg = (r() - 0.5) * 0.8;
                    double x = kier > 0 ? c : c + h, y = 0;
                    const double krok = 7;
                    while (y < h)
                    {
                        double nx = x + krok * 0.7 * kier, ny = y + krok * 0.7;
                        var s = sila((x + nx) / 2, (y + ny) / 2);
                        if (s > prog && x > -8 && x < w + 8)
                        {
                            var poz = (int)Math.Min(POZIOMY - 1, Math.Floor(((s - prog) / (1 - prog)) * POZIOMY));
                            // przerwy w kresce: rylec nie jest maszyną
                            if (r() > 0.08)
                            {
                                sciezki[poz].moveTo(x + drg, y);
                                sciezki[poz].lineTo(nx + drg, ny);
                            }
                        }
                        x = nx; y = ny;
                    }
                }
            }
            kreskuj(1, 3.2, 0.12);
            kreskuj(-1, 4.1, 0.55);
            g.lineCap = "round";
            for (int i = 0; i < POZIOMY; i++)
            {
                g.strokeStyle = Barwa.Rgba(3, 2, 2, 0.06 + (i / (double)(POZIOMY - 1)) * 0.34);
                g.lineWidth = 0.7 + i * 0.09;
                g.stroke(sciezki[i]);
            }
        }

        /// <summary>Patyna odbitki: odciśnięty brzeg płyty, plamki starego papieru, kilka rys, nierówno wytarta farba.</summary>
        static void rysujPatyne(Bufor b)
        {
            var g = b.c;
            double w = b.w, h = b.h, k = b.k;
            g.setTransform(k, 0, 0, k, 0, 0);
            var r = losy(7 + Js.Js.ToInt32(w * 31 + h));
            // nierówno wytarta farba: kilka wielkich, prawie niewidocznych plam
            for (int i = 0; i < 7; i++)
            {
                double x = r() * w, y = r() * h, rr = (0.12 + r() * 0.22) * Math.Max(w, h);
                var rg = g.createRadialGradient(x, y, 0, x, y, rr);
                var a = 0.03 + r() * 0.04;
                rg.addColorStop(0, Barwa.Rgba(10, 6, 4, a));
                rg.addColorStop(1, "rgba(10,6,4,0)");
                g.fillStyle = rg;
                g.fillRect(x - rr, y - rr, rr * 2, rr * 2);
            }
            // plamki: ciemne rdzawe i jasne wytarcia
            var plamek = Math.Round((w * h) / 16000, MidpointRounding.AwayFromZero);
            for (int i = 0; i < plamek; i++)
            {
                double x = r() * w, y = r() * h, rr = 0.5 + r() * r() * 2.4;
                var jasna = r() < 0.35;
                g.fillStyle = jasna ? Barwa.Rgba(226, 206, 170, 0.03 + r() * 0.05) : Barwa.Rgba(24, 12, 6, 0.06 + r() * 0.1);
                g.beginPath();
                g.ellipse(x, y, rr, rr * (0.6 + r() * 0.5), r() * Math.PI, 0, Math.PI * 2);
                g.fill();
            }
            // rysy: długie, cienkie, prawie proste
            g.lineCap = "round";
            for (int i = 0; i < 9; i++)
            {
                double x = r() * w, y = r() * h, a = r() * Math.PI, d = 30 + r() * Math.Min(w, h) * 0.3;
                g.strokeStyle = Barwa.Rgba(232, 216, 188, 0.025 + r() * 0.03);
                g.lineWidth = 0.5 + r() * 0.4;
                g.beginPath();
                g.moveTo(x, y);
                g.quadraticCurveTo(x + JsM.Cos(a) * d * 0.5 + (r() - 0.5) * 12, y + JsM.Sin(a) * d * 0.5 + (r() - 0.5) * 12,
                    x + JsM.Cos(a) * d, y + JsM.Sin(a) * d);
                g.stroke();
            }
            // odcisk płyty: jasna krawędź od góry i z lewej, ciemna od dołu i z prawej
            g.lineWidth = 1;
            g.strokeStyle = "rgba(236,220,190,0.09)";
            g.beginPath(); g.moveTo(2.5, h - 2.5); g.lineTo(2.5, 2.5); g.lineTo(w - 2.5, 2.5); g.stroke();
            g.strokeStyle = "rgba(0,0,0,0.35)";
            g.beginPath(); g.moveTo(w - 2.5, 2.5); g.lineTo(w - 2.5, h - 2.5); g.lineTo(2.5, h - 2.5); g.stroke();
        }

        Bufor? winieta, patyna;

        Bufor bufor(Bufor? stary, ProstokatPlyty p, double k, Action<Bufor> rysuj)
        {
            if (stary != null && stary.w == p.w && stary.h == p.h && stary.k == k) return stary;
            stary?.c.Dispose();
            var b = nowyBufor(p.w, p.h, k);
            rysuj(b);
            return b;
        }

        /// <summary>Winieta i patyna nad światem, pod ramą. `oddech` 0..1 zaciska i rozluźnia ciemność.</summary>
        public void brzegi(IPlotno ctx, ProstokatPlyty p, double oddech)
        {
            var k = skalaEkranu(ctx);
            winieta = bufor(winieta, p, k, rysujWiniete);
            patyna = bufor(patyna, p, k, rysujPatyne);
            ctx.save();
            ctx.globalAlpha = 0.78 + 0.22 * oddech;
            ctx.drawImage(winieta.c, p.x, p.y, p.w, p.h);
            ctx.globalAlpha = 1;
            ctx.drawImage(patyna.c, p.x, p.y, p.w, p.h);
            ctx.restore();
        }
    }
}
