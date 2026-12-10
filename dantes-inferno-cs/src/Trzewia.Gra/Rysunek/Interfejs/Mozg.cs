// (Krąg ze zmianami, 7.12 — prośba użytkownika: „dodaj do księgi też jakiś rysunek, najlepiej mózg, który będzie się stawał
// coraz bardziej zepsuty, im gorszy jest stan psychiczny”) MÓZG W KSIĘDZE — umysł ludu.
//
// Rysunek z boku (płat czołowy z lewej), od zera do pełnego obłędu (z: 0…1):
//   0     — różowy, gładko pofałdowany, ledwie pulsuje;
//   0,2+  — szarzeje, wychodzą czerwone żyłki, bruzdy ciemnieją i się wyginają;
//   0,3+  — pęknięcia od brzegu do środka (coraz więcej i coraz grubsze);
//   0,4+  — sine plamy z żółtozieloną obwódką;
//   0,55+ — obrys się marszczy i zapada, z dołu cieknie czarna posoka;
//   0,6+  — drga nierówno (napady);
//   0,75+ — w płacie wygniła dziura, kolor brunatnoczarny;
//   0,85+ — z dziury wychodzą białe robaki.
// Wszystko z ziarnem stałym — ten sam stan wygląda zawsze tak samo (poza ruchem w czasie).
using System;
using Trzewia.Plotna;

namespace Trzewia.Rysunek
{
    public static class Mozg
    {
        // obrys półkuli (z boku, jednostki: szerokość 2), potem móżdżek i pień
        static readonly (double x, double y)[] OBRYS =
        {
            (-0.95, 0.06), (-1.0, -0.22), (-0.86, -0.55), (-0.52, -0.76), (-0.06, -0.82), (0.40, -0.73), (0.78, -0.50),
            (0.98, -0.15), (0.93, 0.17), (0.70, 0.31), (0.36, 0.29), (0.10, 0.42), (-0.26, 0.46), (-0.58, 0.34), (-0.86, 0.25),
        };

        // bruzdy: łamane w środku półkuli (szczelina boczna, bruzda środkowa i zakręty)
        static readonly (double x, double y)[][] BRUZDY =
        {
            new[] { (-0.62, 0.16), (-0.35, 0.06), (-0.08, 0.02), (0.18, -0.06), (0.42, -0.04) },
            new[] { (-0.02, -0.80), (-0.08, -0.55), (0.02, -0.36), (-0.06, -0.14), (0.0, 0.0) },
            new[] { (-0.82, -0.42), (-0.62, -0.30), (-0.70, -0.12), (-0.50, -0.04) },
            new[] { (-0.58, -0.66), (-0.40, -0.48), (-0.48, -0.28), (-0.28, -0.20) },
            new[] { (-0.30, -0.74), (-0.22, -0.50), (-0.32, -0.36) },
            new[] { (0.24, -0.72), (0.16, -0.50), (0.28, -0.34), (0.18, -0.18) },
            new[] { (0.52, -0.58), (0.44, -0.40), (0.60, -0.26), (0.52, -0.12) },
            new[] { (0.82, -0.28), (0.66, -0.14), (0.78, 0.04), (0.62, 0.14) },
            new[] { (-0.40, 0.32), (-0.20, 0.22), (0.02, 0.26), (0.20, 0.18) },
            new[] { (-0.88, 0.0), (-0.74, 0.08), (-0.80, 0.18) },
            new[] { (0.40, 0.12), (0.30, 0.02), (0.46, -0.12) },
        };

        static double hash(double a, double b)
        {
            var s = Math.Sin(a * 127.1 + b * 311.7) * 43758.5453;
            return s - Math.Floor(s);
        }

        static double mix(double a, double b, double t) => a + (b - a) * t;
        static double gladko(double a, double b, double v) { var t = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return t * t * (3 - 2 * t); }

        static (double r, double g, double b) barwa((double r, double g, double b)[] klatki, double z)
        {
            var n = klatki.Length - 1;
            var f = Math.Max(0, Math.Min(1, z)) * n; var i = Math.Min(n - 1, (int)Math.Floor(f)); var t = f - i;
            var a = klatki[i]; var b = klatki[i + 1];
            return (mix(a.r, b.r, t), mix(a.g, b.g, t), mix(a.b, b.b, t));
        }

        static readonly (double r, double g, double b)[] TKANKA = { (234, 160, 162), (200, 150, 158), (146, 96, 110), (92, 60, 62), (62, 44, 38) };
        static readonly (double r, double g, double b)[] CIEN = { (192, 106, 114), (152, 104, 118), (102, 62, 76), (58, 34, 38), (36, 24, 20) };
        static readonly (double r, double g, double b)[] BRUZDA = { (152, 66, 80), (114, 64, 80), (74, 34, 48), (36, 16, 18), (20, 10, 8) };

        static Barwa kol((double r, double g, double b) k, double a = 1) => Barwa.Rgba(k.r, k.g, k.b, a);

        /// <summary>Punkt obrysu `i` po zmarszczeniu (obłęd zapada brzegi nierówno).</summary>
        static (double x, double y) punkt(int i, double z)
        {
            var (x, y) = OBRYS[i];
            var zapad = gladko(0.45, 1, z) * (0.05 + 0.16 * hash(i, 3.1));
            var garb = gladko(0.25, 1, z) * 0.05 * (hash(i, 7.7) - 0.5);
            var d = Math.Sqrt(x * x + y * y) + 1e-9;
            var k = 1 - zapad + garb;
            return (x * k, y * k);
        }

        static void sciezkaObrysu(IPlotno ctx, double z)
        {
            var n = OBRYS.Length;
            (double x, double y) sr(int a, int b) { var p = punkt(a % n, z); var q = punkt(b % n, z); return ((p.x + q.x) / 2, (p.y + q.y) / 2); }
            ctx.beginPath();
            var s = sr(0, 1);
            ctx.moveTo(s.x, s.y);
            for (var i = 1; i <= n; i++)
            {
                var p = punkt(i % n, z); var m = sr(i, i + 1);
                ctx.quadraticCurveTo(p.x, p.y, m.x, m.y);
            }
            ctx.closePath();
        }

        /// <summary>
        /// Rysuje mózg o środku (cx, cy) i szerokości `szer` (px). `z` — obłęd 0…1, `czas` — ms (puls, drgawki, posoka).
        /// </summary>
        public static void rysuj(IPlotno ctx, double cx, double cy, double szer, double z, double czas)
        {
            z = Math.Max(0, Math.Min(1, z));
            var s = szer / 2;
            var tkanka = barwa(TKANKA, z); var cien = barwa(CIEN, z); var bruzda = barwa(BRUZDA, z);
            ctx.save();
            ctx.translate(cx, cy);
            // puls zdrowego; drgawki obłąkanego (skok co ~90 ms, coraz mocniejszy)
            var puls = 1 + 0.012 * Math.Sin(czas * 0.0035) * (1 - z);
            if (z > 0.6)
            {
                var krok = Math.Floor(czas / 90);
                var sila = (z - 0.6) / 0.4 * 0.045 * s;
                var drga = hash(krok, 1.3) < 0.35 + 0.4 * z;
                if (drga) ctx.translate((hash(krok, 2.9) - 0.5) * 2 * sila, (hash(krok, 4.1) - 0.5) * 2 * sila);
            }
            ctx.scale(s * puls, s * puls);
            var lw = 1 / s;

            // pień i móżdżek (pod półkulą)
            ctx.beginPath();
            ctx.moveTo(0.26, 0.36); ctx.quadraticCurveTo(0.30, 0.62, 0.36, 0.86); ctx.lineTo(0.50, 0.86); ctx.quadraticCurveTo(0.46, 0.58, 0.48, 0.34); ctx.closePath();
            ctx.fillStyle = kol(cien); ctx.fill();
            ctx.strokeStyle = kol(bruzda, 0.9); ctx.lineWidth = lw * 1.2; ctx.stroke();
            ctx.beginPath(); ctx.ellipse(0.64, 0.40, 0.31 * (1 - 0.08 * gladko(0.5, 1, z)), 0.18, -0.12, 0, Math.PI * 2);
            ctx.fillStyle = kol(cien); ctx.fill();
            ctx.strokeStyle = kol(bruzda, 0.9); ctx.lineWidth = lw * 1.2; ctx.stroke();
            ctx.save();
            ctx.beginPath(); ctx.ellipse(0.64, 0.40, 0.30, 0.17, -0.12, 0, Math.PI * 2); ctx.clip();
            ctx.strokeStyle = kol(bruzda, 0.65); ctx.lineWidth = lw * 0.9;
            for (var i = 0; i < 5; i++)
            {
                var yy = 0.29 + i * 0.055;
                ctx.beginPath(); ctx.moveTo(0.30, yy + 0.04); ctx.quadraticCurveTo(0.62, yy - 0.05, 0.98, yy + 0.02); ctx.stroke();
            }
            ctx.restore();

            // półkula: tkanka z cieniem
            sciezkaObrysu(ctx, z);
            ctx.fillStyle = kol(tkanka); ctx.fill();
            ctx.save();
            sciezkaObrysu(ctx, z); ctx.clip();
            var g = ctx.createRadialGradient(-0.35, -0.45, 0.05, 0.1, 0, 1.25);
            g.addColorStop(0, Barwa.Rgba(255, 240, 236, 0.32 * (1 - 0.7 * z)));
            g.addColorStop(0.5, Barwa.Rgba(255, 255, 255, 0));
            g.addColorStop(1, Barwa.Rgba(cien.r * 0.5, cien.g * 0.5, cien.b * 0.5, 0.55));
            ctx.fillStyle = g; ctx.fillRect(-1.2, -1, 2.4, 1.6);

            // bruzdy — z obłędem ciemniejsze, grubsze i rozedrgane
            var drzenie = 0.05 * gladko(0.15, 1, z);
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            for (var b = 0; b < BRUZDY.Length; b++)
            {
                var pts = BRUZDY[b];
                for (var warstwa = 0; warstwa < 2; warstwa++)
                {
                    ctx.beginPath();
                    for (var i = 0; i < pts.Length; i++)
                    {
                        var (x, y) = pts[i];
                        x += (hash(b * 13 + i, 5.5) - 0.5) * drzenie * 2; y += (hash(b * 7 + i, 9.9) - 0.5) * drzenie * 2;
                        if (warstwa == 1) { x += 0.025; y += 0.03; }
                        if (i == 0) ctx.moveTo(x, y);
                        else
                        {
                            var (px, py) = pts[i - 1];
                            var nx = -(y - py); var ny = x - px;   // wygięcie zakrętu w bok
                            var wyg = (i % 2 == 0 ? 1 : -1) * (0.22 + 0.25 * gladko(0.2, 1, z));
                            ctx.quadraticCurveTo((x + px) / 2 + nx * wyg, (y + py) / 2 + ny * wyg, x, y);
                        }
                    }
                    if (warstwa == 0) { ctx.strokeStyle = kol(bruzda, 0.95); ctx.lineWidth = lw * (1.5 + 1.6 * z); }
                    else { ctx.strokeStyle = Barwa.Rgba(255, 236, 230, 0.22 * (1 - z)); ctx.lineWidth = lw * 0.9; }
                    ctx.stroke();
                }
            }

            // żyłki — nabiegłe krwią (najmocniej w połowie drogi, potem czernieją)
            var zylki = gladko(0.18, 0.45, z);
            if (zylki > 0)
            {
                var zr = mix(190, 70, gladko(0.6, 1, z)); var zg = mix(36, 16, gladko(0.6, 1, z));
                ctx.strokeStyle = Barwa.Rgba(zr, zg, 34, 0.75 * zylki); ctx.lineWidth = lw * 0.9;
                for (var v = 0; v < 6; v++)
                {
                    double x = -0.8 + 1.5 * hash(v, 21.3), y = -0.6 + 0.9 * hash(v, 33.7);
                    ctx.beginPath(); ctx.moveTo(x, y);
                    for (var k = 0; k < 4; k++)
                    {
                        x += (hash(v * 5 + k, 2.2) - 0.45) * 0.28; y += (hash(v * 5 + k, 6.6) - 0.5) * 0.22;
                        ctx.lineTo(x, y);
                        if (k == 1) { ctx.moveTo(x, y); ctx.lineTo(x + 0.1, y - 0.09); ctx.moveTo(x, y); }
                    }
                    ctx.stroke();
                }
            }

            // sine plamy z żółtozieloną obwódką
            var plam = (int)Math.Floor(gladko(0.38, 1, z) * 8);
            for (var p = 0; p < plam; p++)
            {
                double x = -0.75 + 1.5 * hash(p, 41.1), y = -0.62 + 0.95 * hash(p, 57.3), r = 0.07 + 0.1 * hash(p, 63.9) * (0.6 + z);
                // obła plama: krzywe przez środki boków nieregularnego ośmiokąta
                (double x, double y) pk(int a) { var kat = a / 8.0 * Math.PI * 2; var rr = r * (0.75 + 0.45 * hash(p * 9 + (a % 8), 71.7)); return (x + Math.Cos(kat) * rr, y + Math.Sin(kat) * rr * 0.85); }
                ctx.beginPath();
                var p0 = pk(0); var p1 = pk(1);
                ctx.moveTo((p0.x + p1.x) / 2, (p0.y + p1.y) / 2);
                for (var a = 1; a <= 8; a++) { var q = pk(a); var q2 = pk(a + 1); ctx.quadraticCurveTo(q.x, q.y, (q.x + q2.x) / 2, (q.y + q2.y) / 2); }
                ctx.closePath();
                ctx.fillStyle = Barwa.Rgba(mix(70, 28, z), mix(38, 22, z), mix(66, 26, z), 0.85);
                ctx.fill();
                ctx.strokeStyle = Barwa.Rgba(168, 172, 70, 0.55); ctx.lineWidth = lw * 1.1; ctx.stroke();
            }

            // pęknięcia od brzegu do środka
            var pekniec = (int)Math.Floor(gladko(0.28, 1, z) * 7);
            for (var p = 0; p < pekniec; p++)
            {
                var i0 = (int)(hash(p, 81.3) * OBRYS.Length);
                var (x, y) = punkt(i0, z);
                ctx.beginPath(); ctx.moveTo(x * 1.05, y * 1.05);
                var dl = 0.3 + 0.35 * hash(p, 87.1) * (0.5 + z);
                for (var k = 1; k <= 4; k++)
                {
                    var t = k / 4.0 * dl;
                    var kx = x * (1 - t) + (hash(p * 4 + k, 91.7) - 0.5) * 0.16;
                    var ky = y * (1 - t) + (hash(p * 4 + k, 97.3) - 0.5) * 0.16;
                    ctx.lineTo(kx, ky);
                    if (k == 2 && hash(p, 99.1) > 0.4) { ctx.lineTo(kx + 0.12, ky + 0.08); ctx.moveTo(kx, ky); }
                }
                ctx.strokeStyle = Barwa.Rgba(26, 8, 8, 0.95); ctx.lineWidth = lw * (1.2 + 1.8 * z); ctx.stroke();
            }

            // wygniła dziura w płacie czołowym
            var dziura = gladko(0.72, 0.95, z);
            if (dziura > 0)
            {
                double hx = -0.42, hy = -0.32, hr = 0.24 * dziura;
                ctx.beginPath();
                for (var a = 0; a <= 10; a++)
                {
                    var kat = a / 10.0 * Math.PI * 2; var rr = hr * (0.7 + 0.5 * hash(a, 13.3));
                    if (a == 0) ctx.moveTo(hx + Math.Cos(kat) * rr, hy + Math.Sin(kat) * rr * 0.8); else ctx.lineTo(hx + Math.Cos(kat) * rr, hy + Math.Sin(kat) * rr * 0.8);
                }
                ctx.closePath();
                ctx.fillStyle = Barwa.Rgba(14, 8, 6, 1); ctx.fill();
                ctx.strokeStyle = Barwa.Rgba(120, 130, 50, 0.6); ctx.lineWidth = lw * 1.4; ctx.stroke();
                // robaki
                var robakow = (int)Math.Floor(gladko(0.84, 1, z) * 4);
                ctx.strokeStyle = Barwa.Rgba(236, 228, 204, 0.95); ctx.lineWidth = lw * 3.2;
                for (var r = 0; r < robakow; r++)
                {
                    var kat0 = r * 1.9 + 0.6; var fala = Math.Sin(czas * 0.006 + r * 2.1);
                    double x0 = hx + Math.Cos(kat0) * hr * 0.55, y0 = hy + Math.Sin(kat0) * hr * 0.45;
                    double x1 = hx + Math.Cos(kat0) * (hr + 0.05 + 0.03 * fala), y1 = hy + Math.Sin(kat0) * (hr * 0.8 + 0.05);
                    ctx.beginPath(); ctx.moveTo(x0, y0);
                    ctx.quadraticCurveTo((x0 + x1) / 2 + 0.06 * fala, (y0 + y1) / 2 - 0.06 * fala, x1, y1);
                    ctx.stroke();
                }
            }
            ctx.restore();   // koniec przycięcia do półkuli

            // obrys
            sciezkaObrysu(ctx, z);
            ctx.strokeStyle = Barwa.Rgba(mix(96, 20, z), mix(40, 12, z), mix(48, 10, z), 1); ctx.lineWidth = lw * (1.6 + 0.8 * z); ctx.stroke();

            // posoka cieknąca z dołu
            var posoka = gladko(0.55, 0.9, z);
            if (posoka > 0)
            {
                int[] skad = { 11, 12, 13 };
                for (var d = 0; d < skad.Length; d++)
                {
                    if (d >= 1 + (int)(posoka * 2.5)) break;
                    var (x, y) = punkt(skad[d], z);
                    var faza = (czas * 0.00045 + hash(d, 5.1)) % 1;
                    var dl = (0.04 + 0.16 * faza) * posoka;
                    var gr = 0.03 + 0.015 * hash(d, 3.3);
                    // strużka: wąska u brzegu, kropla na końcu
                    ctx.beginPath();
                    ctx.moveTo(x - gr * 1.3, y - 0.03);
                    ctx.quadraticCurveTo(x - gr * 0.3, y + dl * 0.4, x - gr, y + dl);
                    ctx.arc(x, y + dl, gr, Math.PI, 0, true);
                    ctx.quadraticCurveTo(x + gr * 0.3, y + dl * 0.4, x + gr * 1.3, y - 0.03);
                    ctx.closePath();
                    ctx.fillStyle = z > 0.85 ? Barwa.Rgba(30, 36, 18, 0.95) : Barwa.Rgba(70, 10, 14, 0.95);
                    ctx.fill();
                    // spadająca kropla
                    if (faza > 0.8)
                    {
                        var spad = (faza - 0.8) / 0.2;
                        ctx.beginPath(); ctx.arc(x, y + dl + 0.05 + spad * 0.25, gr * 0.6, 0, Math.PI * 2); ctx.fill();
                    }
                }
            }
            ctx.restore();
        }

        /// <summary>Stan umysłu ludu słowem (do podpisu i dymka).</summary>
        public static string stan(double z) => z < 0.15 ? "spokojny" : z < 0.3 ? "zmącony" : z < 0.6 ? "niespokojny" : z < 0.9 ? "obłąkany" : "w rozpadzie";
    }
}
