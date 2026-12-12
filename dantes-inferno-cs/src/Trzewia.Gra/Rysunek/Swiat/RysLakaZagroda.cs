// (11.12, samouczek na łące) Obozowisko pielgrzymów i zagroda owiec: namioty, ognisko z dymem (siedziba ludu), stojak
// rzeźni nad miejscem, gdzie kładzie się owce, dźwignia, rama bramy z bloczkiem, łańcuch od dźwigni, brama z desek
// okutych żelazem (podnosi się z otwarciem — Brama.stanBramy), płot z żerdzi w głębi zagrody i palisada po jej drugiej
// stronie, koryto i siano w środku. Wszystko z drewna i płótna — w dzień, nad ryciną, przed mrokiem i przed zwierzętami.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static partial class RysLaka
    {
        const string TUSZ = "rgba(28,18,10,0.92)";
        static readonly Barwa DREWNO = Barwa.Rgba(112, 80, 50), DREWNO_JASNE = Barwa.Rgba(156, 118, 76), DREWNO_CIEMNE = Barwa.Rgba(74, 52, 34);

        /// <summary>Obóz i zagroda (patrz nagłówek pliku) — po kapliczce, przed mrokiem.</summary>
        public static void oboz(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world; var z = cam.zoom;
            double yG = cam.toScreenY(SY);
            if (yG < -z * 2 || cam.toScreenY(SY - 9) > cam.vh) return;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            double cx = w.salaStart.x;
            namiot(ctx, cam, cx - 27.5, 1.0, 3);
            namiot(ctx, cam, cx - 23, 1.25, 1);
            namiot(ctx, cam, cx - 18.2, 1.1, 2);
            var klan = Symulacja.Lud.klanLudu(sim);
            if (klan != null) ognisko(ctx, cam, klan.hx + 0.5, klan.hy + 1, teraz);
            rzeznia(ctx, cam, cx);
            zagroda(ctx, sim, cam, teraz);
            ctx.restore();
        }

        static bool widac(Camera cam, double x0, double x1, double y0, double y1)
        {
            double a = cam.toScreenX(x0), b = cam.toScreenX(x1), c = cam.toScreenY(y0), d = cam.toScreenY(y1);
            return b > -4 && a < cam.vw + 4 && d > -4 && c < cam.vh + 4;
        }

        // ---- namioty i ognisko

        /// <summary>Namiot z płótna: trójkąt na żerdzi, wejście uchylone, odciągi do kołków, proporczyk na szczycie.</summary>
        static void namiot(IPlotno ctx, Camera cam, double x, double skala, int ziarno)
        {
            var z = cam.zoom;
            double h = 2.6 * skala, szer = 2.2 * skala;
            if (!widac(cam, x - szer - 1, x + szer + 1, SY - h - 1, SY)) return;
            double sx = cam.toScreenX(x), yp = cam.toScreenY(SY), sh = h * z, ss = szer * z;
            double odcien = 0.92 + 0.12 * los(ziarno * 7);
            // odciągi
            ctx.strokeStyle = Barwa.Rgba(150, 128, 96, 0.9); ctx.lineWidth = Math.Max(0.8, z * 0.03);
            ctx.beginPath();
            ctx.moveTo(sx, yp - sh); ctx.lineTo(sx - ss * 1.35, yp);
            ctx.moveTo(sx, yp - sh); ctx.lineTo(sx + ss * 1.35, yp);
            ctx.stroke();
            ctx.fillStyle = DREWNO_CIEMNE;
            ctx.fillRect(sx - ss * 1.35 - z * 0.05, yp - z * 0.18, z * 0.1, z * 0.2);
            ctx.fillRect(sx + ss * 1.35 - z * 0.05, yp - z * 0.18, z * 0.1, z * 0.2);
            // płótno: strona cienia i strona słońca
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.fillStyle = Barwa.Rgba(196 * odcien, 180 * odcien, 146 * odcien);
            ctx.beginPath(); ctx.moveTo(sx - ss, yp); ctx.quadraticCurveTo(sx - ss * 0.45, yp - sh * 0.45, sx, yp - sh); ctx.lineTo(sx, yp); ctx.closePath(); ctx.fill();
            ctx.fillStyle = Barwa.Rgba(232 * odcien, 218 * odcien, 182 * odcien);
            ctx.beginPath(); ctx.moveTo(sx + ss, yp); ctx.quadraticCurveTo(sx + ss * 0.45, yp - sh * 0.45, sx, yp - sh); ctx.lineTo(sx, yp); ctx.closePath(); ctx.fill();
            ctx.beginPath(); ctx.moveTo(sx - ss, yp); ctx.quadraticCurveTo(sx - ss * 0.45, yp - sh * 0.45, sx, yp - sh); ctx.quadraticCurveTo(sx + ss * 0.45, yp - sh * 0.45, sx + ss, yp); ctx.stroke();
            // szwy
            ctx.strokeStyle = Barwa.Rgba(150, 132, 100, 0.7); ctx.lineWidth = Math.Max(0.8, z * 0.03);
            ctx.beginPath();
            for (int i = 1; i < 3; i++)
            {
                double f = i / 3.0;
                ctx.moveTo(sx, yp - sh); ctx.lineTo(sx - ss * f, yp);
                ctx.moveTo(sx, yp - sh); ctx.lineTo(sx + ss * f, yp);
            }
            ctx.stroke();
            // wejście: ciemny trójkąt, poła odchylona
            ctx.fillStyle = Barwa.Rgba(46, 34, 26);
            ctx.beginPath(); ctx.moveTo(sx - ss * 0.32, yp); ctx.lineTo(sx, yp - sh * 0.55); ctx.lineTo(sx + ss * 0.22, yp); ctx.closePath(); ctx.fill();
            ctx.fillStyle = Barwa.Rgba(216 * odcien, 200 * odcien, 164 * odcien);
            ctx.beginPath(); ctx.moveTo(sx + ss * 0.22, yp); ctx.lineTo(sx, yp - sh * 0.55); ctx.lineTo(sx + ss * 0.48, yp - z * 0.05); ctx.closePath(); ctx.fill(); ctx.stroke();
            // żerdź i proporczyk
            ctx.strokeStyle = DREWNO_CIEMNE; ctx.lineWidth = Math.Max(1, z * 0.07);
            ctx.beginPath(); ctx.moveTo(sx, yp - sh); ctx.lineTo(sx, yp - sh - z * 0.45); ctx.stroke();
            ctx.fillStyle = ziarno == 1 ? Barwa.Rgba(170, 52, 40) : ziarno == 2 ? Barwa.Rgba(60, 92, 150) : Barwa.Rgba(210, 170, 60);
            ctx.beginPath(); ctx.moveTo(sx, yp - sh - z * 0.45); ctx.lineTo(sx + z * 0.5, yp - sh - z * 0.36); ctx.lineTo(sx, yp - sh - z * 0.25); ctx.closePath(); ctx.fill();
        }

        /// <summary>Ognisko: krąg kamieni, skrzyżowane polana, płomienie i dym — siedziba ludu na łące.</summary>
        static void ognisko(IPlotno ctx, Camera cam, double x, double yDno, double teraz)
        {
            var z = cam.zoom;
            if (!widac(cam, x - 2, x + 2, yDno - 5, yDno)) return;
            double sx = cam.toScreenX(x), yp = cam.toScreenY(yDno);
            double t = ruch ? teraz : 0;
            // dym: kilka kłębów unosi się i rozwiewa
            for (int i = 0; i < 5; i++)
            {
                double f = ((t * 0.00018 + i / 5.0) % 1 + 1) % 1;
                double dx = Math.Sin(f * 4 + i) * z * 0.3 + f * z * 0.9, dy = f * z * 3.4;
                double r = z * (0.22 + f * 0.55);
                ctx.fillStyle = Barwa.Rgba(206, 202, 196, 0.32 * (1 - f));
                ctx.beginPath(); ctx.arc(sx + dx, yp - z * 0.7 - dy, r, 0, Math.PI * 2); ctx.fill();
            }
            // poświata (w dzień słaba)
            var g = ctx.createRadialGradient(sx, yp - z * 0.35, 0, sx, yp - z * 0.35, z * 1.6);
            g.addColorStop(0, Barwa.Rgba(255, 196, 110, 0.35)); g.addColorStop(1, Barwa.Rgba(255, 170, 90, 0));
            ctx.fillStyle = g; ctx.fillRect(sx - z * 1.6, yp - z * 1.95, z * 3.2, z * 3.2);
            // polana
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.04);
            ctx.fillStyle = DREWNO_CIEMNE;
            for (int i = -1; i <= 1; i += 2)
            {
                ctx.save(); ctx.translate(sx, yp - z * 0.14); ctx.rotate(i * 0.42);
                ctx.beginPath(); ctx.rect(-z * 0.55, -z * 0.08, z * 1.1, z * 0.16); ctx.fill(); ctx.stroke();
                ctx.restore();
            }
            // płomienie: trzy języki, migoczą
            for (int i = 0; i < 3; i++)
            {
                double mg = ruch ? 0.8 + 0.3 * Fresk.migotLampy(teraz + i * 911) : 1;
                double fx = sx + (i - 1) * z * 0.18, fh = z * (0.62 + 0.25 * (i == 1 ? 1 : 0.4)) * mg;
                ctx.fillStyle = Barwa.Rgba(236, 120, 40, 0.92);
                ctx.beginPath(); ctx.moveTo(fx - z * 0.17, yp - z * 0.12); ctx.quadraticCurveTo(fx - z * 0.14, yp - fh * 0.6, fx + Math.Sin(t * 0.01 + i) * z * 0.05, yp - fh); ctx.quadraticCurveTo(fx + z * 0.14, yp - fh * 0.6, fx + z * 0.17, yp - z * 0.12); ctx.closePath(); ctx.fill();
                ctx.fillStyle = Barwa.Rgba(255, 214, 120, 0.95);
                ctx.beginPath(); ctx.moveTo(fx - z * 0.08, yp - z * 0.12); ctx.quadraticCurveTo(fx - z * 0.06, yp - fh * 0.4, fx, yp - fh * 0.62); ctx.quadraticCurveTo(fx + z * 0.06, yp - fh * 0.4, fx + z * 0.08, yp - z * 0.12); ctx.closePath(); ctx.fill();
            }
            // kamienie wokół
            for (int i = 0; i < 6; i++)
            {
                double kx = sx + (i - 2.5) * z * 0.24, r = z * (0.11 + 0.05 * los(i * 3 + 11));
                ctx.fillStyle = Barwa.Rgba(120 + 20 * los(i), 112 + 18 * los(i), 102 + 14 * los(i));
                ctx.beginPath(); ctx.ellipse(kx, yp - r * 0.6, r * 1.2, r * 0.8, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            }
        }

        /// <summary>Rzeźnia obozu: rama z żerdzi z hakami nad miejscem, gdzie kładzie się owce, i pieniek z toporkiem.</summary>
        static void rzeznia(IPlotno ctx, Camera cam, double cx)
        {
            var z = cam.zoom;
            double x0 = cx + Zapasy.NA_TRUPY[0] - 0.3, x1 = cx + Zapasy.NA_TRUPY[Zapasy.NA_TRUPY.Length - 1] + 1.3;
            if (!widac(cam, x0 - 1, x1 + 1, SY - 3, SY)) return;
            double yp = cam.toScreenY(SY), a = cam.toScreenX(x0), b = cam.toScreenX(x1), h = z * 2.5;
            ctx.strokeStyle = DREWNO_CIEMNE; ctx.lineWidth = Math.Max(1.2, z * 0.13);
            ctx.beginPath();
            // dwa kozły (litera A) i żerdź
            foreach (var px in new[] { a, b })
            {
                ctx.moveTo(px - z * 0.4, yp); ctx.lineTo(px, yp - h);
                ctx.moveTo(px + z * 0.4, yp); ctx.lineTo(px, yp - h);
            }
            ctx.stroke();
            ctx.strokeStyle = DREWNO; ctx.lineWidth = Math.Max(1.2, z * 0.11);
            ctx.beginPath(); ctx.moveTo(a - z * 0.2, yp - h + z * 0.08); ctx.lineTo(b + z * 0.2, yp - h + z * 0.08); ctx.stroke();
            // haki
            ctx.strokeStyle = Barwa.Rgba(60, 58, 56, 0.95); ctx.lineWidth = Math.Max(0.8, z * 0.04);
            ctx.beginPath();
            for (int i = 1; i < 4; i++)
            {
                double hx = a + (b - a) * i / 4.0;
                ctx.moveTo(hx, yp - h + z * 0.1); ctx.lineTo(hx, yp - h + z * 0.45);
                ctx.arc(hx + z * 0.07, yp - h + z * 0.45, z * 0.07, Math.PI, Math.PI * 0.2, true);
            }
            ctx.stroke();
            // pieniek z toporkiem przed rzeźnią (od strony obozu)
            double px0 = a - z * 1.1;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.fillStyle = DREWNO;
            ctx.beginPath(); ctx.rect(px0 - z * 0.32, yp - z * 0.55, z * 0.64, z * 0.55); ctx.fill(); ctx.stroke();
            ctx.fillStyle = DREWNO_JASNE;
            ctx.beginPath(); ctx.ellipse(px0, yp - z * 0.55, z * 0.32, z * 0.09, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.save(); ctx.translate(px0 + z * 0.05, yp - z * 0.6); ctx.rotate(-0.5);
            ctx.fillStyle = DREWNO_CIEMNE; ctx.fillRect(-z * 0.04, -z * 0.62, z * 0.08, z * 0.62);
            ctx.fillStyle = Barwa.Rgba(150, 150, 150); ctx.beginPath(); ctx.moveTo(-z * 0.04, -z * 0.62); ctx.lineTo(z * 0.26, -z * 0.7); ctx.lineTo(z * 0.26, -z * 0.42); ctx.lineTo(-z * 0.04, -z * 0.48); ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.restore();
        }

        // ---- zagroda

        /// <summary>Płot z żerdzi (w głębi), palisada, rama bramy z bloczkiem, łańcuch, dźwignia i brama.</summary>
        static void zagroda(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world; var z = cam.zoom;
            var br = w.brama; var pl = w.plot;
            if (br.x1 < br.x0 || pl.x1 < pl.x0) return;
            double gx = br.x0 + 0.5, px = pl.x0 + 0.5;
            if (!widac(cam, w.kociol.x - 3, px + 2, SY - 9, SY)) return;
            double yp = cam.toScreenY(SY);
            var st = Brama.stanBramy(sim);
            double otw = Math.Max(0, Math.Min(1, st.otwarcie));
            // płot z żerdzi w głębi zagrody: słupki co ~3 kafle, dwie żerdzie
            double a = cam.toScreenX(gx + 0.45), b = cam.toScreenX(px - 0.45);
            int odcinkow = Math.Max(1, (int)Math.Round((px - gx) / 3.2));
            ctx.strokeStyle = Barwa.Rgba(124, 94, 62); ctx.lineWidth = Math.Max(1, z * 0.12);
            ctx.beginPath();
            foreach (var hy in new[] { 0.75, 1.55 })
            {
                ctx.moveTo(a, yp - hy * z); ctx.lineTo(b, yp - hy * z + z * 0.05);
            }
            ctx.stroke();
            ctx.fillStyle = Barwa.Rgba(104, 76, 50);
            for (int i = 1; i < odcinkow; i++)
            {
                double sx = a + (b - a) * i / odcinkow;
                ctx.fillRect(sx - z * 0.09, yp - z * 1.95, z * 0.18, z * 1.95);
            }
            // koryto z wodą i kopka siana w zagrodzie
            double kx = cam.toScreenX(gx + (px - gx) * 0.55);
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.fillStyle = DREWNO;
            ctx.beginPath(); ctx.moveTo(kx - z * 0.9, yp - z * 0.5); ctx.lineTo(kx + z * 0.9, yp - z * 0.5); ctx.lineTo(kx + z * 0.75, yp - z * 0.12); ctx.lineTo(kx - z * 0.75, yp - z * 0.12); ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.fillStyle = Barwa.Rgba(120, 160, 190, 0.9);
            ctx.fillRect(kx - z * 0.82, yp - z * 0.47, z * 1.64, z * 0.08);
            ctx.fillStyle = DREWNO_CIEMNE;
            ctx.fillRect(kx - z * 0.7, yp - z * 0.14, z * 0.1, z * 0.14); ctx.fillRect(kx + z * 0.6, yp - z * 0.14, z * 0.1, z * 0.14);
            double hx = cam.toScreenX(px - 1.6);
            ctx.fillStyle = Barwa.Rgba(206, 178, 96);
            ctx.beginPath(); ctx.moveTo(hx - z * 0.95, yp); ctx.quadraticCurveTo(hx - z * 0.8, yp - z * 1.05, hx, yp - z * 1.1); ctx.quadraticCurveTo(hx + z * 0.8, yp - z * 1.05, hx + z * 0.95, yp); ctx.closePath(); ctx.fill();
            ctx.strokeStyle = Barwa.Rgba(160, 130, 60, 0.9); ctx.lineWidth = Math.Max(0.8, z * 0.03);
            ctx.beginPath();
            for (int i = 0; i < 9; i++)
            {
                double f = (i + 0.5) / 9 - 0.5;
                ctx.moveTo(hx + f * z * 1.6, yp - z * 0.05); ctx.lineTo(hx + f * z * 1.2 + (los(i * 5) - 0.5) * z * 0.3, yp - z * (0.5 + 0.45 * (1 - Math.Abs(f) * 1.6)));
            }
            ctx.stroke();
            // palisada po drugiej stronie: zaostrzone pale na całą wysokość płotu
            palisada(ctx, cam, pl.x0, pl.y0, pl.y1);
            // dźwignia i łańcuch, rama bramy, brama
            double gora = SY - 7.2;
            double ramieX, ramieY;
            dzwignia(ctx, sim, cam, st, out ramieX, out ramieY);
            rama(ctx, cam, br.x0, gora);
            // łańcuch: od krótkiego ramienia dźwigni do bloczka na ramie, z bloczka w dół do bramy
            double bloczekX = cam.toScreenX(gx), bloczekY = cam.toScreenY(gora) + z * 0.35;
            double gornaBramy = cam.toScreenY(br.y0 - otw * 3.2);
            lancuch(ctx, ramieX, ramieY, bloczekX - z * 0.18, bloczekY, z, 0.55 * (1 - otw * 0.6));
            lancuch(ctx, bloczekX + z * 0.18, bloczekY, bloczekX, gornaBramy, z, 0);
            brama(ctx, cam, br.x0, br.y0, br.y1, otw);
        }

        static void palisada(IPlotno ctx, Camera cam, double x, double y0, double y1)
        {
            var z = cam.zoom;
            double yp = cam.toScreenY(y1 + 1), gora = cam.toScreenY(y0) - z * 0.25;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            for (int i = 0; i < 3; i++)
            {
                double sx = cam.toScreenX(x + 0.18 + i * 0.32), szer = z * 0.15, g = gora + (i == 1 ? -z * 0.2 : 0);
                ctx.fillStyle = i == 1 ? DREWNO_JASNE : DREWNO;
                ctx.beginPath(); ctx.moveTo(sx - szer, yp); ctx.lineTo(sx - szer, g + z * 0.3); ctx.lineTo(sx, g); ctx.lineTo(sx + szer, g + z * 0.3); ctx.lineTo(sx + szer, yp); ctx.closePath();
                ctx.fill(); ctx.stroke();
            }
            ctx.fillStyle = DREWNO_CIEMNE;
            foreach (var hy in new[] { 0.7, 2.2 }) ctx.fillRect(cam.toScreenX(x) + z * 0.02, yp - hy * z, z * 0.96, z * 0.16);
        }

        /// <summary>Rama bramy: dwa słupy po bokach przejścia i belka z bloczkiem na górze.</summary>
        static void rama(IPlotno ctx, Camera cam, double x, double gora)
        {
            var z = cam.zoom;
            double yp = cam.toScreenY(SY), gy = cam.toScreenY(gora);
            double lx = cam.toScreenX(x) - z * 0.12, px = cam.toScreenX(x + 1) + z * 0.12;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.fillStyle = DREWNO;
            ctx.beginPath(); ctx.rect(lx - z * 0.16, gy, z * 0.32, yp - gy); ctx.fill(); ctx.stroke();
            ctx.beginPath(); ctx.rect(px - z * 0.16, gy, z * 0.32, yp - gy); ctx.fill(); ctx.stroke();
            ctx.fillStyle = DREWNO_CIEMNE;
            ctx.beginPath(); ctx.rect(lx - z * 0.4, gy - z * 0.1, px - lx + z * 0.8, z * 0.3); ctx.fill(); ctx.stroke();
            // zastrzały
            ctx.strokeStyle = DREWNO_CIEMNE; ctx.lineWidth = Math.Max(1, z * 0.1);
            ctx.beginPath();
            ctx.moveTo(lx, gy + z * 0.9); ctx.lineTo(lx + z * 0.35, gy + z * 0.2);
            ctx.moveTo(px, gy + z * 0.9); ctx.lineTo(px - z * 0.35, gy + z * 0.2);
            ctx.stroke();
            // bloczek
            double bx = (lx + px) / 2, by = gy + z * 0.35;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.fillStyle = Barwa.Rgba(90, 86, 82);
            ctx.beginPath(); ctx.arc(bx, by, z * 0.2, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.fillStyle = Barwa.Rgba(40, 36, 32);
            ctx.beginPath(); ctx.arc(bx, by, z * 0.06, 0, Math.PI * 2); ctx.fill();
        }

        /// <summary>Brama zagrody: deski okute dwiema żelaznymi taśmami; podnosi się o trzy kafle z otwarciem.</summary>
        static void brama(IPlotno ctx, Camera cam, double x, double y0, double y1, double otw)
        {
            var z = cam.zoom;
            double unies = otw * 3.2;
            double sx0 = cam.toScreenX(x) - z * 0.04, sx1 = cam.toScreenX(x + 1) + z * 0.04;
            double gy = cam.toScreenY(y0 - unies), dy = cam.toScreenY(y1 + 1 - unies);
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            int desek = 3;
            for (int i = 0; i < desek; i++)
            {
                double a = sx0 + (sx1 - sx0) * i / desek, b = sx0 + (sx1 - sx0) * (i + 1) / desek;
                ctx.fillStyle = i == 1 ? DREWNO_JASNE : DREWNO;
                ctx.beginPath(); ctx.rect(a, gy, b - a, dy - gy); ctx.fill(); ctx.stroke();
            }
            // dolne końce desek zaostrzone (zęby bramy)
            ctx.fillStyle = DREWNO;
            ctx.beginPath();
            for (int i = 0; i < desek; i++)
            {
                double a = sx0 + (sx1 - sx0) * i / desek, b = sx0 + (sx1 - sx0) * (i + 1) / desek;
                ctx.moveTo(a, dy); ctx.lineTo((a + b) / 2, dy + z * 0.22); ctx.lineTo(b, dy);
            }
            ctx.fill(); ctx.stroke();
            ctx.fillStyle = Barwa.Rgba(70, 68, 66);
            foreach (var f in new[] { 0.22, 0.72 })
            {
                double ty = gy + (dy - gy) * f;
                ctx.beginPath(); ctx.rect(sx0 - z * 0.03, ty, sx1 - sx0 + z * 0.06, z * 0.16); ctx.fill(); ctx.stroke();
                ctx.fillStyle = Barwa.Rgba(150, 146, 140);
                for (int i = 0; i < 3; i++) ctx.fillRect(sx0 + (sx1 - sx0) * (i + 0.5) / 3 - 1, ty + z * 0.05, 2, 2);
                ctx.fillStyle = Barwa.Rgba(70, 68, 66);
            }
            // ucho na górze (tu wisi łańcuch)
            ctx.strokeStyle = Barwa.Rgba(60, 58, 56); ctx.lineWidth = Math.Max(1, z * 0.06);
            ctx.beginPath(); ctx.arc((sx0 + sx1) / 2, gy, z * 0.12, Math.PI, Math.PI * 2); ctx.stroke();
        }

        /// <summary>Łańcuch z ogniw między dwoma punktami ekranu; `zwis` — ugięcie (ułamek długości).</summary>
        static void lancuch(IPlotno ctx, double x0, double y0, double x1, double y1, double z, double zwis)
        {
            double dx = x1 - x0, dy = y1 - y0, dl = Math.Sqrt(dx * dx + dy * dy);
            if (dl < 1) return;
            double mx = (x0 + x1) / 2, my = (y0 + y1) / 2 + dl * zwis * 0.25;
            int n = Math.Max(2, (int)(dl / Math.Max(3, z * 0.22)));
            ctx.strokeStyle = Barwa.Rgba(70, 66, 62, 0.95);
            ctx.lineWidth = Math.Max(1, z * 0.07);
            ctx.beginPath();
            for (int i = 0; i < n; i++)
            {
                double t0 = (i + 0.15) / n, t1 = (i + 0.85) / n;
                double ax = (1 - t0) * (1 - t0) * x0 + 2 * t0 * (1 - t0) * mx + t0 * t0 * x1, ay = (1 - t0) * (1 - t0) * y0 + 2 * t0 * (1 - t0) * my + t0 * t0 * y1;
                double bx = (1 - t1) * (1 - t1) * x0 + 2 * t1 * (1 - t1) * mx + t1 * t1 * x1, by = (1 - t1) * (1 - t1) * y0 + 2 * t1 * (1 - t1) * my + t1 * t1 * y1;
                ctx.moveTo(ax, ay); ctx.lineTo(bx, by);
            }
            ctx.stroke();
        }

        /// <summary>
        /// Dźwignia przy zagrodzie: słup z osią, długie ramię ku ciągnącym (w spoczynku w górze, ściągnięte w dół),
        /// krótkie ramię z drugiej strony — tam zaczepiony łańcuch (zwraca jego koniec na ekranie).
        /// </summary>
        static void dzwignia(IPlotno ctx, Sim sim, Camera cam, StanBramy st, out double ramieX, out double ramieY)
        {
            var w = sim.world; var z = cam.zoom;
            double ox = cam.toScreenX(w.kociol.x + 0.5), oy = cam.toScreenY(SY - 2.1), yp = cam.toScreenY(SY);
            double d = Math.Max(0, Math.Min(1, st.dzwignia ?? 0));
            double kat = -0.75 + d * 1.15;               // rad: w spoczynku w górę ku ciągnącym, ściągnięta — w dół
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05);
            // podstawa i słup
            ctx.fillStyle = DREWNO_CIEMNE;
            ctx.beginPath(); ctx.rect(ox - z * 0.5, yp - z * 0.3, z * 1.0, z * 0.3); ctx.fill(); ctx.stroke();
            ctx.fillStyle = DREWNO;
            ctx.beginPath(); ctx.rect(ox - z * 0.14, oy, z * 0.28, yp - oy - z * 0.3); ctx.fill(); ctx.stroke();
            // ramiona: długie w prawo (ku ciągnącym), krótkie w lewo
            double dl = z * 2.0, kr = z * 0.7;
            double ex = ox + Math.Cos(kat) * dl, ey = oy + Math.Sin(kat) * dl;
            ramieX = ox - Math.Cos(kat) * kr; ramieY = oy - Math.Sin(kat) * kr;
            ctx.strokeStyle = DREWNO_CIEMNE; ctx.lineWidth = Math.Max(2, z * 0.2);
            ctx.beginPath(); ctx.moveTo(ramieX, ramieY); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.strokeStyle = DREWNO_JASNE; ctx.lineWidth = Math.Max(1, z * 0.07);
            ctx.beginPath(); ctx.moveTo(ramieX, ramieY - z * 0.04); ctx.lineTo(ex, ey - z * 0.04); ctx.stroke();
            // uchwyt na końcu
            ctx.strokeStyle = DREWNO_CIEMNE; ctx.lineWidth = Math.Max(1.5, z * 0.12);
            ctx.beginPath(); ctx.moveTo(ex - Math.Sin(kat) * z * 0.3, ey + Math.Cos(kat) * z * 0.3); ctx.lineTo(ex + Math.Sin(kat) * z * 0.3, ey - Math.Cos(kat) * z * 0.3); ctx.stroke();
            // oś
            ctx.fillStyle = Barwa.Rgba(70, 68, 66);
            ctx.beginPath(); ctx.arc(ox, oy, z * 0.12, 0, Math.PI * 2); ctx.fill();
        }
    }
}
