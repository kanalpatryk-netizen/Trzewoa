// Ryciny tablic Dante's Inferno (11.12): sceny z ludem z arkuszy duszków, pieczęcią zejścia, ołtarzem i Cerberem —
// w miejsce rycin z pierwszych wersji gry (góra z otchłanią, szyb do rdzenia, kapturowe znaki ludu, powódź).
using System;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using static Trzewia.Nastawy.NastawyBarwy;
using static Trzewia.Nastawy.NastawyPomnik;
using static Trzewia.Rysunek.Ryciny;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Atlas
{
    public static partial class RycinyAtlasu
    {
        /// <summary>Złote drobiny wznoszące się z punktu (x, y) — modlitwa, cud, błogosławieństwo.</summary>
        static void drobiny(IPlotno ctx, double x, double y, double wys, double rozrzut, double t, int ile, double ziarno = 0)
        {
            for (int n = 0; n < ile; n++)
            {
                var f = (t * 0.0006 + n / (double)ile + ziarno) % 1;
                ctx.fillStyle = Barwa.Rgba(255, 228, 160, 0.75 * (1 - f));
                ctx.beginPath(); ctx.arc(x + JsM.Sin(f * 8 + n * 2.3) * rozrzut, y - f * wys, Math.Max(1.2, wys * 0.012), 0, PI * 2); ctx.fill();
            }
        }

        /// <summary>Pieczęć zejścia na rycinie: ta sama co w krypcie (Pomnik), w stanie pękania `stan` 0…3.</summary>
        static void pieczec(IPlotno ctx, double x, double y, double H, double stan, double t) =>
            RysPomnik.rysujPosag(ctx, x, y, H, H / POMNIK.wysokosc, stan, t, 0);

        /// <summary>Zasób z księgi (krew, wiara) — duża ikona w łunie nad kamienną misą.</summary>
        public static Action<PlotnoRyciny> zasobRycina(string rodzaj, (int r, int g, int b) luna, string misa, double? poziom = null) => P =>
        {
            var ctx = P.ctx; double w = P.w, h = P.h;
            var s = Math.Min(h * 0.6, w * 0.42);
            double cx = w / 2, cy = h * 0.44;
            ctx.save();
            ctx.fillStyle = "#0d0a09"; ctx.fillRect(0, 0, w, h);
            var g = ctx.createRadialGradient(cx, cy, 4, cx, cy, s * 1.2);
            g.addColorStop(0, Barwa.Rgba(luna.r, luna.g, luna.b, 0.34));
            g.addColorStop(1, Barwa.Rgba(luna.r, luna.g, luna.b, 0));
            ctx.fillStyle = g;
            ctx.fillRect(0, 0, w, h);
            double my = cy + s * 0.62;
            ctx.beginPath(); ctx.ellipse(cx, my, s * 0.62, s * 0.13, 0, 0, PI * 2);
            ctx.fillStyle = "rgba(34,26,22,0.96)"; ctx.fill();
            ctx.strokeStyle = "rgba(206,192,166,0.4)"; ctx.lineWidth = 1; ctx.stroke();
            ctx.beginPath(); ctx.ellipse(cx, my - s * 0.02, s * 0.48, s * 0.07, 0, 0, PI * 2);
            ctx.fillStyle = misa; ctx.fill();
            Ksiega.ikonaZasobu(ctx, rodzaj, cx, cy, s, P.t, poziom is { } p ? (p, false, false) : null);
            ctx.restore();
        };

        /// <summary>Obłęd: grabarz staje w pół kroku, wokół głowy krążą szepty — rysy jak pazurem po tynku, w zimnej łunie.</summary>
        public static void obledRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 41);
            double y = h * 0.82, ph = h * 0.44, x = w * 0.5 + JsM.Sin(t * 0.03) * h * 0.003;
            double hx = x, hy = y - ph * 0.9;
            var g = ctx.createRadialGradient(hx, hy, 2, hx, hy, h * 0.4);
            g.addColorStop(0, "rgba(96,80,130,0.32)"); g.addColorStop(1, "rgba(40,30,60,0)");
            ctx.fillStyle = g; ctx.fillRect(0, 0, w, h);
            robotnikNaRycinie(ctx, x, y, ph, t, "stoi", 1, "robotnik");
            ctx.save();
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            for (int i = 0; i < 7; i++)
            {
                var a = t * 0.0011 * (i % 2 == 0 ? 1 : -1.3) + i * 0.9;
                var r = h * (0.13 + 0.035 * JsM.Sin(t * 0.0023 + i * 1.9));
                double sx = hx + Math.Cos(a) * r * 1.4, sy = hy + Math.Sin(a) * r * 0.7;
                ctx.strokeStyle = Barwa.Rgba(176, 160, 214, 0.35 + 0.25 * JsM.Sin(t * 0.004 + i));
                ctx.lineWidth = Math.Max(1, h * 0.006);
                ctx.beginPath();
                for (int k = 0; k < 6; k++)
                {
                    double u = k / 5.0, kx = sx + (u - 0.5) * h * 0.09, ky = sy + (k % 2 == 0 ? -1 : 1) * h * 0.012 * (1 + JsM.Sin(i + k));
                    if (k == 0) ctx.moveTo(kx, ky); else ctx.lineTo(kx, ky);
                }
                ctx.stroke();
            }
            ctx.restore();
        }

        /// <summary>Cud: mnich w słupie światła z góry, promienie wokół niego i złoty krąg zasięgu; grabarze patrzą z boków.</summary>
        public static void cudRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 43);
            double y = h * 0.82, cx = w * 0.5;
            var puls = 0.5 + 0.5 * JsM.Sin(t * 0.003);
            ctx.save();
            // krąg zasięgu na posadzce
            ctx.save(); ctx.translate(cx, y); ctx.scale(1, 0.14);
            var kg = ctx.createRadialGradient(0, 0, w * 0.05, 0, 0, w * 0.4);
            kg.addColorStop(0, Barwa.Rgba(255, 226, 150, 0.32 + 0.1 * puls)); kg.addColorStop(1, "rgba(255,214,130,0)");
            ctx.fillStyle = kg; ctx.beginPath(); ctx.arc(0, 0, w * 0.4, 0, PI * 2); ctx.fill();
            ctx.restore();
            ctx.setLineDash(5, 5); ctx.lineDashOffset = -t * 0.01;
            ctx.strokeStyle = "rgba(240,200,110,0.6)"; ctx.lineWidth = 1.2;
            ctx.beginPath(); ctx.ellipse(cx, y, w * 0.36, h * 0.045, 0, 0, PI * 2); ctx.stroke();
            ctx.setLineDash();
            // słup światła z góry
            var sg = ctx.createLinearGradient(0, 0, 0, y);
            sg.addColorStop(0, Barwa.Rgba(255, 240, 200, 0.5 + 0.15 * puls)); sg.addColorStop(1, "rgba(255,230,170,0.06)");
            ctx.fillStyle = sg;
            ctx.beginPath(); ctx.moveTo(cx - w * 0.04, 0); ctx.lineTo(cx + w * 0.04, 0); ctx.lineTo(cx + w * 0.13, y); ctx.lineTo(cx - w * 0.13, y); ctx.closePath(); ctx.fill();
            // promienie wokół mnicha
            double ox = cx, oy = y - h * 0.24;
            ctx.strokeStyle = Barwa.Rgba(255, 232, 170, 0.45 + 0.2 * puls); ctx.lineWidth = 1.4;
            for (int i = 0; i < 14; i++)
            {
                var a = i / 14.0 * PI * 2 + t * 0.0002;
                double r0 = h * 0.16, r1 = h * (0.24 + 0.05 * JsM.Sin(t * 0.004 + i * 1.3));
                ctx.beginPath(); ctx.moveTo(ox + Math.Cos(a) * r0, oy + Math.Sin(a) * r0); ctx.lineTo(ox + Math.Cos(a) * r1, oy + Math.Sin(a) * r1); ctx.stroke();
            }
            ctx.restore();
            robotnikNaRycinie(ctx, cx, y, h * 0.42, t, "modli", 1, "pobozny");
            robotnikNaRycinie(ctx, w * 0.15, y, h * 0.36, t, "stoi", 1, "robotnik");
            robotnikNaRycinie(ctx, w * 0.85, y, h * 0.36, t + 700, "stoi", -1, "robotnik");
            drobiny(ctx, cx, y - h * 0.1, h * 0.6, w * 0.08, t, 9);
        }

        /// <summary>„Módl się”: mnich klęczy w krypcie przed pieczęcią zejścia, modlitwa wznosi się ku niej złotem.</summary>
        public static void modlSieRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 45);
            pieczec(ctx, w * 0.6, h * 0.86, h * 0.72, 1, t);
            double mx = w * 0.27, y = h * 0.84;
            var g = ctx.createRadialGradient(mx, y - h * 0.2, 2, mx, y - h * 0.2, h * 0.3);
            g.addColorStop(0, "rgba(255,220,150,0.22)"); g.addColorStop(1, "rgba(255,220,150,0)");
            ctx.fillStyle = g; ctx.fillRect(0, 0, w, h);
            robotnikNaRycinie(ctx, mx, y, h * 0.4, t, "modli", 1, "pobozny");
            // nić modlitwy od mnicha do pieczęci
            for (int n = 0; n < 6; n++)
            {
                var f = (t * 0.0005 + n / 6.0) % 1;
                double x0 = mx + h * 0.06, y0 = y - h * 0.28, x1 = w * 0.6, y1 = h * 0.86 - h * 0.4;
                ctx.fillStyle = Barwa.Rgba(255, 228, 160, 0.8 * JsM.Sin(f * PI));
                ctx.beginPath(); ctx.arc(x0 + (x1 - x0) * f, y0 + (y1 - y0) * f - JsM.Sin(f * PI) * h * 0.12, Math.Max(1.4, h * 0.01), 0, PI * 2); ctx.fill();
            }
        }

        /// <summary>Warta w krypcie: dwaj mnisi klęczą po bokach pieczęci zejścia, rycerz stoi na straży.</summary>
        public static void wartaRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 47);
            pieczec(ctx, w * 0.5, h * 0.86, h * 0.78, 2, t);
            double y = h * 0.84;
            robotnikNaRycinie(ctx, w * 0.27, y, h * 0.38, t, "modli", 1, "pobozny");
            robotnikNaRycinie(ctx, w * 0.73, y, h * 0.38, t + 900, "modli", -1, "pobozny");
            robotnikNaRycinie(ctx, w * 0.9, y, h * 0.44, t, "stoi", -1, "rycerz");
            drobiny(ctx, w * 0.27, y - h * 0.25, h * 0.4, w * 0.03, t, 4);
            drobiny(ctx, w * 0.73, y - h * 0.25, h * 0.4, w * 0.03, t, 4, 0.5);
        }

        /// <summary>Modlitwa za innych: mnich modli się w kręgu światła, nici błogosławieństwa biegną do rycerza i grabarzy.</summary>
        public static void modlitwaZaInnychRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 37);
            double y = h * 0.84, cx = w / 2, R = w * 0.42;
            var puls = 0.5 + 0.5 * JsM.Sin(t * 0.002);
            ctx.save(); ctx.translate(cx, y); ctx.scale(1, 0.18);
            var g = ctx.createRadialGradient(0, 0, R * 0.2, 0, 0, R);
            g.addColorStop(0, Barwa.Rgba(255, 226, 150, 0.28 + 0.08 * puls)); g.addColorStop(1, "rgba(255,214,130,0)");
            ctx.fillStyle = g; ctx.beginPath(); ctx.arc(0, 0, R, 0, PI * 2); ctx.fill();
            ctx.restore();
            var sg = ctx.createLinearGradient(0, y - h * 0.6, 0, y);
            sg.addColorStop(0, "rgba(255,230,170,0)"); sg.addColorStop(0.5, Barwa.Rgba(255, 230, 170, 0.18 + 0.08 * puls)); sg.addColorStop(1, "rgba(255,230,170,0.04)");
            ctx.fillStyle = sg; ctx.fillRect(cx - w * 0.05, y - h * 0.6, w * 0.1, h * 0.6);
            var inni = new (double dx, string rola, string cz, double kier)[] { (-0.3, "rycerz", "stoi", 1), (0.24, "robotnik", "kopie", 1), (0.36, "robotnik", "stoi", -1) };
            foreach (var (dx, _, _, _) in inni)
            {
                var x = cx + w * dx;
                ctx.strokeStyle = Barwa.Rgba(255, 236, 180, 0.35 + 0.2 * puls); ctx.lineWidth = 1.3;
                ctx.beginPath(); ctx.moveTo(cx, y - h * 0.3); ctx.quadraticCurveTo((cx + x) / 2, y - h * 0.52, x, y - h * 0.3); ctx.stroke();
            }
            robotnikNaRycinie(ctx, cx, y, h * 0.4, t, "modli", 1, "pobozny");
            foreach (var (dx, rola, cz, kier) in inni)
            {
                var x = cx + w * dx;
                robotnikNaRycinie(ctx, x, y, h * (rola == "rycerz" ? 0.42 : 0.36), t + dx * 1000, cz, kier, rola);
                drobiny(ctx, x, y - h * 0.08, h * 0.28, h * 0.03, t, 3, dx);
            }
        }

        /// <summary>Oddanie: lud klęczy przed ołtarzem — mnisi i grabarz, a nad mensą złoci się światło.</summary>
        public static void oddanieRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 49);
            double z = h * 0.12, ax = w * 0.24, y = h * 0.82;
            RysOltarz.oltarzNaRycinie(ctx, ax, y, z, t, "modlitwa", 0.7);
            robotnikNaRycinie(ctx, w * 0.5, y, h * 0.38, t, "modli", -1, "pobozny");
            robotnikNaRycinie(ctx, w * 0.68, y, h * 0.38, t + 600, "modli", -1, "pobozny");
            robotnikNaRycinie(ctx, w * 0.86, y, h * 0.38, t + 1200, "stoi", -1, "robotnik");
            drobiny(ctx, ax, y - z * 1.6, h * 0.5, w * 0.04, t, 7);
        }

        /// <summary>Wydarzenie: karta na stole — nagłówek czerwienią, kilka linijek i wybory z ceną; obok klepsydra, bo czas staje.</summary>
        public static void wydarzeniaRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 51);
            double kw = Math.Min(w * 0.4, h * 0.56), kh = kw * 1.3, kx = w * 0.5 - kw / 2, ky = h * 0.82 - kh - h * 0.02;
            ctx.save();
            ctx.translate(w * 0.5, ky + kh / 2); ctx.rotate(-0.04); ctx.translate(-w * 0.5, -(ky + kh / 2));
            ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = 12;
            ctx.fillStyle = "rgb(214,190,146)"; ctx.fillRect(kx, ky, kw, kh);
            ctx.shadowBlur = 0;
            var pg = ctx.createRadialGradient(kx + kw / 2, ky + kh / 2, kw * 0.2, kx + kw / 2, ky + kh / 2, kw * 0.9);
            pg.addColorStop(0, "rgba(120,80,40,0)"); pg.addColorStop(1, "rgba(90,50,20,0.45)");
            ctx.fillStyle = pg; ctx.fillRect(kx, ky, kw, kh);
            ctx.strokeStyle = "rgba(86,54,28,0.8)"; ctx.lineWidth = 1; ctx.strokeRect(kx + 4, ky + 4, kw - 8, kh - 8);
            // nagłówek i tekst
            double m = kw * 0.12;
            ctx.fillStyle = "rgba(118,20,10,0.9)"; ctx.fillRect(kx + m, ky + kh * 0.1, kw - 2 * m, Math.Max(2, kh * 0.035));
            ctx.strokeStyle = "rgba(40,22,10,0.55)"; ctx.lineWidth = Math.Max(1, kh * 0.012);
            for (int i = 0; i < 4; i++)
            {
                double ly = ky + kh * (0.24 + i * 0.075), dl = i == 3 ? 0.55 : 0.92 - 0.06 * (i % 2);
                ctx.beginPath(); ctx.moveTo(kx + m, ly); ctx.lineTo(kx + m + (kw - 2 * m) * dl, ly); ctx.stroke();
            }
            // wybory
            for (int i = 0; i < 3; i++)
            {
                double by = ky + kh * (0.58 + i * 0.12), bh = kh * 0.085;
                var pod = (int)(t / 1400) % 3 == i;
                ctx.fillStyle = pod ? "rgba(118,20,10,0.16)" : "rgba(86,54,28,0.08)";
                ctx.fillRect(kx + m * 0.7, by, kw - m * 1.4, bh);
                ctx.strokeStyle = pod ? "rgba(118,20,10,0.7)" : "rgba(86,54,28,0.45)"; ctx.lineWidth = 1;
                ctx.strokeRect(kx + m * 0.7, by, kw - m * 1.4, bh);
                ctx.fillStyle = "rgba(118,20,10,0.85)";
                ctx.beginPath(); ctx.moveTo(kx + m, by + bh * 0.25); ctx.lineTo(kx + m + bh * 0.4, by + bh * 0.5); ctx.lineTo(kx + m, by + bh * 0.75); ctx.closePath(); ctx.fill();
                ctx.strokeStyle = "rgba(40,22,10,0.5)";
                ctx.beginPath(); ctx.moveTo(kx + m + bh * 0.7, by + bh * 0.5); ctx.lineTo(kx + kw - m * 1.2, by + bh * 0.5); ctx.stroke();
            }
            ctx.restore();
            // klepsydra obok karty
            double hx = w * 0.82, hy = h * 0.82, hs = h * 0.2;
            ctx.save();
            ctx.strokeStyle = "rgba(232,196,130,0.85)"; ctx.lineWidth = 1.4;
            ctx.beginPath(); ctx.moveTo(hx - hs * 0.3, hy - hs); ctx.lineTo(hx + hs * 0.3, hy - hs); ctx.lineTo(hx - hs * 0.3, hy); ctx.lineTo(hx + hs * 0.3, hy); ctx.closePath(); ctx.stroke();
            ctx.fillStyle = "rgba(232,196,130,0.5)";
            ctx.beginPath(); ctx.moveTo(hx - hs * 0.18, hy - hs * 0.08); ctx.lineTo(hx + hs * 0.18, hy - hs * 0.08); ctx.lineTo(hx, hy - hs * 0.5); ctx.closePath(); ctx.fill();
            ctx.restore();
        }

        /// <summary>
        /// Droga do wolności — przekrój: z sali z ołtarzem szyb ze schodami do starej komnaty z dźwignią, komnatą w bok,
        /// drugim szybem na przedproże, przez stalową bramę do lochu z pieczęcią; złota kreska drogi i schodzący grabarz.
        /// </summary>
        public static void drogaRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            var atr = rgba(BARWA.atrament, 0.3);
            ctx.save();
            var skala = new Path2D(); skala.rect(0, 0, w, h);
            ctx.fillStyle = "rgba(52,42,35,0.98)"; ctx.fill(skala);
            kreskuj(ctx, skala, 0.7, 5, atr, 1);
            const string pustka = "rgba(92,70,50,0.98)";
            // punkty drogi
            double sx = w * 0.2, salaY = h * 0.16, komY = h * 0.48, kx1 = w * 0.6, przY = h * 0.78, lochX = w * 0.78;
            ctx.fillStyle = pustka;
            ctx.beginPath(); ctx.ellipse(sx, salaY, w * 0.14, h * 0.07, 0, 0, PI * 2); ctx.fill();
            ctx.fillRect(sx - w * 0.03, salaY, w * 0.06, komY - salaY);
            ctx.fillRect(sx - w * 0.03, komY - h * 0.07, kx1 - sx + w * 0.03, h * 0.1);
            ctx.fillRect(kx1 - w * 0.03, komY, w * 0.06, przY - komY);
            ctx.fillRect(kx1 - w * 0.03, przY - h * 0.1, lochX + w * 0.12 - kx1, h * 0.12);
            // schody w szybach
            ctx.strokeStyle = "rgba(200,170,130,0.45)"; ctx.lineWidth = 1;
            foreach (var (x0, y0, y1) in new[] { (sx, salaY + h * 0.06, komY - h * 0.07), (kx1, komY + h * 0.03, przY - h * 0.1) })
                for (var yy = y0; yy < y1; yy += h * 0.045) { ctx.beginPath(); ctx.moveTo(x0 - w * 0.025, yy); ctx.lineTo(x0 + w * 0.025, yy); ctx.stroke(); }
            // krzyż w sali
            ctx.fillStyle = "rgba(232,196,130,0.9)"; ctx.fillRect(sx - 1, salaY - h * 0.05, 2, h * 0.07); ctx.fillRect(sx - 4, salaY - h * 0.035, 8, 2);
            // dźwignia w komnacie
            double dx = w * 0.42, dy = komY + h * 0.03;
            ctx.strokeStyle = "rgb(110,80,50)"; ctx.lineWidth = 2.5; ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(dx, dy); ctx.lineTo(dx + h * 0.04, dy - h * 0.07); ctx.stroke();
            ctx.fillStyle = "rgb(70,62,54)"; ctx.fillRect(dx - h * 0.025, dy - h * 0.01, h * 0.05, h * 0.02);
            // brama i loch z pieczęcią
            double bx = lochX - w * 0.07;
            ctx.strokeStyle = "rgba(150,158,168,0.9)"; ctx.lineWidth = 1.2;
            for (int i = 0; i < 4; i++) { var x = bx - w * 0.012 + i * w * 0.008; ctx.beginPath(); ctx.moveTo(x, przY - h * 0.1); ctx.lineTo(x, przY + h * 0.02); ctx.stroke(); }
            var puls = 0.75 + 0.25 * JsM.Sin(t * 0.003);
            var g = ctx.createRadialGradient(lochX + w * 0.04, przY - h * 0.03, 0, lochX + w * 0.04, przY - h * 0.03, h * 0.1 * puls);
            g.addColorStop(0, "rgba(255,200,120,0.5)"); g.addColorStop(1, "rgba(160,60,20,0)");
            ctx.fillStyle = g; ctx.fillRect(lochX - w * 0.06, przY - h * 0.15, w * 0.2, h * 0.2);
            ctx.strokeStyle = "rgba(232,196,130,0.9)"; ctx.lineWidth = 1.4;
            ctx.beginPath(); ctx.arc(lochX + w * 0.04, przY - h * 0.04, h * 0.045, 0, PI * 2); ctx.stroke();
            ctx.beginPath(); ctx.moveTo(lochX + w * 0.04, przY - h * 0.075); ctx.lineTo(lochX + w * 0.04, przY - h * 0.005); ctx.moveTo(lochX + w * 0.04 - h * 0.025, przY - h * 0.045); ctx.lineTo(lochX + w * 0.04 + h * 0.025, przY - h * 0.045); ctx.stroke();
            // złota kreska drogi
            var droga = new (double x, double y)[] { (sx, salaY + h * 0.05), (sx, komY - h * 0.02), (kx1, komY - h * 0.02), (kx1, przY - h * 0.03), (lochX - w * 0.02, przY - h * 0.03) };
            ctx.setLineDash(6, 4); ctx.lineDashOffset = -t * 0.012;
            ctx.strokeStyle = "rgba(240,200,110,0.95)"; ctx.lineWidth = 2;
            ctx.beginPath(); ctx.moveTo(droga[0].x, droga[0].y); for (int i = 1; i < droga.Length; i++) ctx.lineTo(droga[i].x, droga[i].y); ctx.stroke();
            ctx.setLineDash();
            // grabarz idzie drogą
            double dl = 0; var odc = new double[droga.Length - 1];
            for (int i = 0; i < odc.Length; i++) { odc[i] = Math.Abs(droga[i + 1].x - droga[i].x) + Math.Abs(droga[i + 1].y - droga[i].y); dl += odc[i]; }
            var s = (t * 0.00008 % 1) * dl; int j = 0;
            while (j < odc.Length - 1 && s > odc[j]) { s -= odc[j]; j++; }
            var u = Math.Min(1, s / odc[j]);
            double px = droga[j].x + (droga[j + 1].x - droga[j].x) * u, py = droga[j].y + (droga[j + 1].y - droga[j].y) * u;
            var pion = Math.Abs(droga[j + 1].x - droga[j].x) < 1;
            robotnikNaRycinie(ctx, px, py + h * 0.03, h * 0.13, t, pion ? "wspina" : "idzie", 1, "robotnik");
            // podpisy
            ctx.font = $"italic {Js.Js.S(Math.Floor(h * 0.05 + 0.5))}px Georgia, serif";
            ctx.fillStyle = "rgba(232,214,180,0.9)";
            ctx.textAlign = "left";
            ctx.fillText("sala", sx + w * 0.15, salaY + h * 0.015);
            ctx.fillText("komnata z dźwignią", sx + w * 0.05, komY - h * 0.09);
            ctx.textAlign = "center";
            ctx.fillText("brama", bx - w * 0.04, przY + h * 0.09);
            ctx.fillText("pieczęć", lochX + w * 0.07, przY + h * 0.09);
            ctx.restore();
        }

        /// <summary>Przegrana: ostatni mnich leży przy zgaszonej świecy, księga upadła mu z rąk; z knota idzie dym.</summary>
        public static void przegranaRycina(PlotnoRyciny P)
        {
            var ctx = P.ctx; double w = P.w, h = P.h, t = P.t;
            sklepienie(ctx, w, h, 53);
            double y = h * 0.82;
            ctx.save();
            ctx.globalAlpha = 0.55;
            pieczec(ctx, w * 0.78, h * 0.86, h * 0.62, 0, t);
            ctx.restore();
            // (leżący rysuje się tułowiem od kotwicy — zwrócony w lewo leży w prawo od niej)
            robotnikNaRycinie(ctx, w * 0.28, y, h * 0.4, t, "spi", -1, "pobozny");
            // księga na posadzce
            ctx.save();
            ctx.translate(w * 0.66, y - h * 0.01); ctx.rotate(0.2);
            ctx.fillStyle = "rgb(70,36,24)"; ctx.fillRect(-h * 0.05, -h * 0.025, h * 0.1, h * 0.03);
            ctx.fillStyle = "rgb(214,190,146)"; ctx.fillRect(-h * 0.045, -h * 0.032, h * 0.09, h * 0.01);
            ctx.restore();
            // zgaszona świeca i dym
            double sx = w * 0.12;
            ctx.fillStyle = "rgb(214,204,180)"; ctx.fillRect(sx - h * 0.012, y - h * 0.09, h * 0.024, h * 0.09);
            ctx.strokeStyle = "rgba(20,14,10,0.9)"; ctx.lineWidth = 1; ctx.beginPath(); ctx.moveTo(sx, y - h * 0.09); ctx.lineTo(sx, y - h * 0.105); ctx.stroke();
            ctx.strokeStyle = "rgba(170,160,150,0.35)"; ctx.lineWidth = 1.4;
            ctx.beginPath(); ctx.moveTo(sx, y - h * 0.105);
            for (int i = 1; i <= 12; i++) { var f = i / 12.0; ctx.lineTo(sx + JsM.Sin(f * 6 + t * 0.002) * h * 0.02 * f, y - h * 0.105 - f * h * 0.35); }
            ctx.stroke();
            var g = ctx.createRadialGradient(w / 2, h / 2, h * 0.2, w / 2, h / 2, w * 0.7);
            g.addColorStop(0, "rgba(0,0,0,0)"); g.addColorStop(1, "rgba(30,4,4,0.55)");
            ctx.fillStyle = g; ctx.fillRect(0, 0, w, h);
        }
    }
}
