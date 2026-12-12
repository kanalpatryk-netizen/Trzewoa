// (11.12, prośba użytkownika) DOMY NA ZIEMI — „jeśli budowla jest na ziemi, a nie pod powierzchnią, to ma mieć inną
// teksturę”. Pokój postawiony na łące (Symulacja/BudowaNaZiemi.cs) to drewniany dom w przekroju: przednia ściana zdjęta,
// widać wnętrze z wyposażeniem pokoju (Pokoje dorysowuje je jak pod ziemią).
//
// Sypialnia — chata z bali: na węgłach czoła bali ściany bocznej (słoje) na przemian z wystającymi końcami tylnej;
// warsztat — z desek z listwami i ryglami, na narożnych słupach; kuźnia — bale na kamiennej podmurówce, okopcone, z kominem,
// z którego przy pracy bije dym. Dach dwuspadowy z gontu jak na kapliczce, w szczycie pionowe deski z wywietrznikiem,
// na kalenicy skrzyżowane wiatrownice. Okno w tylnej ścianie (dzień za szybką).
//
// W trakcie budowy: kamienie i podwalina, ściana rośnie bal po balu (deska po desce), rusztowanie przy ścianie, oczep,
// krokwie, gont od okapu do kalenicy; obok stos bali, który maleje, gdy drewno idzie w ściany, i kozioł z piłą.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class RysDomy
    {
        const string TUSZ = "rgba(26,18,12,0.9)";
        static double los(int n) => RysLaka.los(n);
        static bool ruch => Nastroj.wolnoRuszac();

        /// <summary>Bryła domu na ekranie: ściany (x0..x1, y0..yp), środek, okap i kalenica dachu, podwalina.</summary>
        readonly struct Bryla
        {
            public readonly double x0, x1, y0, yp, z, W, H, sx, okap, kalenica, podwalina;
            public Bryla(Camera cam, double px, double py, double pw, double ph)
            {
                z = cam.zoom;
                x0 = cam.toScreenX(px); x1 = cam.toScreenX(px + pw);
                y0 = cam.toScreenY(py); yp = cam.toScreenY(py + ph);
                W = x1 - x0; H = yp - y0; sx = (x0 + x1) / 2;
                okap = z * 0.6;
                kalenica = y0 - (W / 2 + okap) * 0.8;
                podwalina = z * 0.2;
            }
            public double dol => yp - podwalina;
        }

        // ------------------------------------------------------------------ gotowy dom

        /// <summary>Gotowy dom na ziemi: ściany, okno, węgły, dach (wyposażenie dorysowuje Pokoje). `przyPracy` — dym z komina.</summary>
        public static void dom(IPlotno ctx, Camera cam, Pomieszczenie pom, double teraz, bool przyPracy)
        {
            var b = new Bryla(cam, pom.x, pom.y, pom.w, pom.h);
            int ziarno = (int)pom.x * 7 + (int)pom.y;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, b.z * 0.045);
            dach(ctx, b, 1, pom.rodzaj == "kuznia", teraz, przyPracy, true);
            sciana(ctx, b, pom.rodzaj, b.y0, ziarno);
            cienWnetrza(ctx, b, b.y0);
            okno(ctx, b, pom.rodzaj, b.y0);
            wegly(ctx, b, pom.rodzaj, b.y0);
            podwalina(ctx, b, 1);
            oczep(ctx, b);
            dach(ctx, b, 1, pom.rodzaj == "kuznia", teraz, przyPracy, false);
            ctx.restore();
        }

        // ------------------------------------------------------------------ budowa

        /// <summary>Dom w budowie: tyle, ile już stoi (BudowaNaZiemi.postep), z rusztowaniem, stosem bali i kozłem.</summary>
        public static void budowa(IPlotno ctx, Sim sim, Camera cam, Pomieszczenie pom, double teraz)
        {
            var b = new Bryla(cam, pom.x, pom.y, pom.w, pom.h);
            var f = BudowaNaZiemi.postep(pom);
            int ziarno = (int)pom.x * 7 + (int)pom.y;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, b.z * 0.045);
            stosBali(ctx, b, f);
            koziol(ctx, b);
            if (f > 0.66) dach(ctx, b, Math.Min(1, (f - 0.7) / 0.3), false, teraz, false, true);
            podwalina(ctx, b, Math.Min(1, f / 0.12));
            if (f > 0.12)
            {
                var fs = Math.Min(1, (f - 0.12) / 0.5);
                var gora = b.dol - (b.dol - b.y0) * fs;
                sciana(ctx, b, pom.rodzaj, gora, ziarno);
                cienWnetrza(ctx, b, gora);
                okno(ctx, b, pom.rodzaj, gora);
                wegly(ctx, b, pom.rodzaj, gora);
                if (f < 0.97) rusztowanie(ctx, b, gora);
            }
            if (f > 0.62) oczep(ctx, b);
            if (f > 0.66) dach(ctx, b, Math.Min(1, (f - 0.7) / 0.3), pom.rodzaj == "kuznia" && f > 0.95, teraz, false, false);
            ctx.restore();
        }

        /// <summary>Podgląd planu domu pod kursorem: zarys dachu nad obrysem (barwa planu).</summary>
        public static void zarysDachu(IPlotno ctx, Camera cam, ProbaPlanu p, Styl barwa)
        {
            var b = new Bryla(cam, p.x, p.y, p.w, p.h);
            ctx.save();
            ctx.strokeStyle = barwa; ctx.lineWidth = Math.Max(1.4, b.z * 0.08);
            ctx.setLineDash(Math.Max(3, b.z * 0.35), Math.Max(2, b.z * 0.2));
            ctx.beginPath(); ctx.moveTo(b.x0 - b.okap, b.y0 + b.z * 0.1); ctx.lineTo(b.sx, b.kalenica); ctx.lineTo(b.x1 + b.okap, b.y0 + b.z * 0.1); ctx.stroke();
            ctx.setLineDash();
            ctx.restore();
        }

        // ------------------------------------------------------------------ części domu

        /// <summary>Tylna ściana od podwaliny w górę do `gora`: bale, deski albo podmurówka z balami.</summary>
        static void sciana(IPlotno ctx, Bryla b, string rodzaj, double gora, int ziarno)
        {
            var dol = b.dol;
            if (gora >= dol) return;
            ctx.save();
            ctx.beginPath(); ctx.rect(b.x0, gora, b.W, dol - gora); ctx.clip();
            if (rodzaj == "warsztat") deski(ctx, b, gora, dol, ziarno);
            else
            {
                var odBali = rodzaj == "kuznia" ? dol - b.z * 0.95 : dol;
                if (rodzaj == "kuznia") podmurowka(ctx, b, Math.Max(gora, odBali), dol, ziarno);
                if (gora < odBali) bale(ctx, b, gora, odBali, ziarno);
                if (rodzaj == "kuznia")
                {
                    // sadza: od paleniska (lewa ściana) w górę
                    var sadza = ctx.createRadialGradient(b.x0 + b.z * 0.5, gora, 0, b.x0 + b.z * 0.5, gora, b.W * 0.9);
                    sadza.addColorStop(0, "rgba(20,12,8,0.55)"); sadza.addColorStop(1, "rgba(20,12,8,0)");
                    ctx.fillStyle = sadza; ctx.fillRect(b.x0, gora, b.W, dol - gora);
                }
            }
            ctx.restore();
        }

        const double BAL = 0.42;

        static void bale(IPlotno ctx, Bryla b, double gora, double dol, int ziarno)
        {
            var z = b.z; var lh = z * BAL;
            int r = 0;
            for (var y = dol - lh; y + lh > gora; y -= lh, r++)
            {
                ctx.fillStyle = (r + ziarno) % 3 == 0 ? "rgb(146,100,60)" : (r & 1) == 0 ? "rgb(158,110,66)" : "rgb(141,97,58)";
                ctx.fillRect(b.x0, y, b.W, lh);
                ctx.fillStyle = "rgba(255,228,176,0.2)"; ctx.fillRect(b.x0, y + lh * 0.08, b.W, lh * 0.2);
                ctx.fillStyle = "rgba(46,26,12,0.3)"; ctx.fillRect(b.x0, y + lh * 0.7, b.W, lh * 0.3);
                // słoje i sęki
                ctx.strokeStyle = "rgba(70,42,20,0.35)"; ctx.lineWidth = Math.Max(0.6, z * 0.025);
                ctx.beginPath();
                for (int k = 0; k < 2; k++)
                {
                    var gx = b.x0 + b.W * los(ziarno * 31 + r * 7 + k * 3);
                    var dl = b.W * (0.15 + 0.2 * los(ziarno * 17 + r * 5 + k));
                    ctx.moveTo(gx, y + lh * (0.38 + 0.18 * k)); ctx.lineTo(Math.Min(b.x1, gx + dl), y + lh * (0.42 + 0.18 * k));
                }
                ctx.stroke();
                if (los(ziarno * 13 + r * 11) < 0.55)
                {
                    ctx.fillStyle = "rgba(74,42,18,0.6)";
                    ctx.beginPath(); ctx.ellipse(b.x0 + b.W * los(ziarno * 3 + r * 19 + 1), y + lh * 0.48, z * 0.065, z * 0.045, 0, 0, Math.PI * 2); ctx.fill();
                }
            }
            // spoiny: glina z mchem między balami
            ctx.strokeStyle = "rgba(56,38,20,0.85)"; ctx.lineWidth = Math.Max(1, z * 0.05);
            ctx.beginPath();
            for (var y = dol - lh; y > gora; y -= lh) { ctx.moveTo(b.x0, y); ctx.lineTo(b.x1, y); }
            ctx.stroke();
            ctx.strokeStyle = "rgba(112,124,62,0.5)"; ctx.lineWidth = Math.Max(0.6, z * 0.025);
            ctx.beginPath();
            for (var y = dol - lh; y > gora; y -= lh) { ctx.moveTo(b.x0, y + z * 0.035); ctx.lineTo(b.x1, y + z * 0.035); }
            ctx.stroke();
        }

        static void deski(IPlotno ctx, Bryla b, double gora, double dol, int ziarno)
        {
            var z = b.z; var dw = z * 0.36;
            int i = 0;
            for (var x = b.x0; x < b.x1; x += dw, i++)
            {
                ctx.fillStyle = (i + ziarno) % 4 == 0 ? "rgb(158,114,70)" : (i & 1) == 0 ? "rgb(174,128,80)" : "rgb(165,121,75)";
                ctx.fillRect(x, gora, dw + 0.5, dol - gora);
                ctx.fillStyle = "rgba(255,230,180,0.13)"; ctx.fillRect(x + dw * 0.12, gora, dw * 0.18, dol - gora);
                ctx.strokeStyle = "rgba(80,50,24,0.3)"; ctx.lineWidth = Math.Max(0.6, z * 0.02);
                var gx = x + dw * (0.4 + 0.3 * los(ziarno + i * 7));
                ctx.beginPath(); ctx.moveTo(gx, gora); ctx.bezierCurveTo(gx + dw * 0.1, gora + (dol - gora) * 0.3, gx - dw * 0.1, gora + (dol - gora) * 0.7, gx, dol); ctx.stroke();
            }
            // szpary, na co drugiej listwa
            ctx.strokeStyle = "rgba(50,30,14,0.8)"; ctx.lineWidth = Math.Max(1, z * 0.04);
            ctx.beginPath(); for (var x = b.x0 + dw; x < b.x1 - 1; x += dw) { ctx.moveTo(x, gora); ctx.lineTo(x, dol); } ctx.stroke();
            int j = 0;
            ctx.fillStyle = "rgb(120,84,50)";
            for (var x = b.x0 + dw; x < b.x1 - 1; x += dw, j++) if ((j & 1) == 0) ctx.fillRect(x - z * 0.05, gora, z * 0.1, dol - gora);
            // rygle: dwie poziome belki
            ctx.fillStyle = "rgb(112,76,44)";
            foreach (var f in new[] { 0.36, 0.72 })
            {
                var ry = dol - (dol - b.y0) * f;
                if (ry - z * 0.08 > gora) { ctx.fillRect(b.x0, ry - z * 0.08, b.W, z * 0.16); ctx.strokeStyle = "rgba(50,30,14,0.7)"; ctx.strokeRect(b.x0, ry - z * 0.08, b.W, z * 0.16); }
            }
        }

        static void podmurowka(IPlotno ctx, Bryla b, double gora, double dol, int ziarno)
        {
            var z = b.z;
            ctx.fillStyle = "rgb(96,92,86)"; ctx.fillRect(b.x0, gora, b.W, dol - gora);
            var rh = z * 0.32; int r = 0;
            ctx.lineWidth = Math.Max(0.6, z * 0.03);
            for (var y = dol - rh; y + rh > gora; y -= rh, r++)
            {
                double x = b.x0 - (r & 1) * z * 0.22; int k = 0;
                while (x < b.x1)
                {
                    var sw = z * (0.36 + 0.3 * los(ziarno * 7 + r * 13 + k));
                    var v = 122 + (int)(40 * los(ziarno * 3 + r * 5 + k * 11));
                    ctx.fillStyle = Barwa.Rgba(v, v - 5, v - 12);
                    ctx.beginPath(); ctx.ellipse(x + sw / 2, y + rh / 2, Math.Max(1, sw / 2 - z * 0.025), Math.Max(1, rh / 2 - z * 0.025), 0, 0, Math.PI * 2); ctx.fill();
                    ctx.strokeStyle = "rgba(40,36,30,0.6)"; ctx.stroke();
                    x += sw; k++;
                }
            }
            ctx.strokeStyle = TUSZ;
        }

        /// <summary>Wnętrze pod dachem w cieniu (dom w przekroju: na zewnątrz dzień).</summary>
        static void cienWnetrza(IPlotno ctx, Bryla b, double gora)
        {
            var dol = b.dol;
            if (gora >= dol) return;
            var g = ctx.createLinearGradient(0, b.y0, 0, dol);
            g.addColorStop(0, "rgba(24,14,6,0.42)"); g.addColorStop(0.45, "rgba(24,14,6,0.16)"); g.addColorStop(1, "rgba(24,14,6,0.05)");
            ctx.fillStyle = g; ctx.fillRect(b.x0, gora, b.W, dol - gora);
        }

        /// <summary>Okno w tylnej ścianie (sypialnia: nad świecą między posłaniami, warsztat: nad stołem; kuźnia — bez okna).</summary>
        static void okno(IPlotno ctx, Bryla b, string rodzaj, double gora)
        {
            if (rodzaj == "kuznia") return;
            var z = b.z;
            double cx = rodzaj == "sypialnia" ? b.x0 + z * 2.5 : b.x0 + z * 3.0, cy = b.yp - z * (rodzaj == "sypialnia" ? 2.42 : 2.3);
            double w = z * 0.6, h = z * 0.6, ram = z * 0.08;
            if (cy - h / 2 - ram < gora) return;                // ściana jeszcze nie sięga
            ctx.fillStyle = "rgb(96,64,38)";
            ctx.beginPath(); ctx.rect(cx - w / 2 - ram, cy - h / 2 - ram, w + ram * 2, h + ram * 2); ctx.fill(); ctx.stroke();
            var g = ctx.createLinearGradient(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2);
            g.addColorStop(0, "rgb(214,230,236)"); g.addColorStop(1, "rgb(150,184,204)");
            ctx.fillStyle = g; ctx.fillRect(cx - w / 2, cy - h / 2, w, h);
            ctx.fillStyle = "rgba(255,255,255,0.45)";
            ctx.beginPath(); ctx.moveTo(cx - w / 2, cy - h * 0.1); ctx.lineTo(cx - w * 0.1, cy - h / 2); ctx.lineTo(cx + w * 0.05, cy - h / 2); ctx.lineTo(cx - w / 2, cy + h * 0.05); ctx.closePath(); ctx.fill();
            ctx.fillStyle = "rgb(96,64,38)";
            ctx.fillRect(cx - z * 0.035, cy - h / 2, z * 0.07, h); ctx.fillRect(cx - w / 2, cy - z * 0.035, w, z * 0.07);
            ctx.fillStyle = "rgb(124,86,52)";
            ctx.beginPath(); ctx.rect(cx - w / 2 - z * 0.14, cy + h / 2 + ram, w + z * 0.28, z * 0.08); ctx.fill(); ctx.stroke();
        }

        /// <summary>Węgły: chata z bali — czoła bali ściany bocznej (słoje) na przemian z wystającymi końcami tylnej; warsztat — słupy.</summary>
        static void wegly(IPlotno ctx, Bryla b, string rodzaj, double gora)
        {
            var z = b.z; var dol = b.dol;
            if (gora >= dol) return;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            if (rodzaj == "warsztat")
            {
                foreach (var x in new[] { b.x0, b.x1 })
                {
                    ctx.fillStyle = "rgb(110,74,42)";
                    ctx.beginPath(); ctx.rect(x - z * 0.13, gora, z * 0.26, dol - gora); ctx.fill(); ctx.stroke();
                    ctx.fillStyle = "rgba(255,226,170,0.15)"; ctx.fillRect(x - z * 0.1, gora, z * 0.06, dol - gora);
                }
                return;
            }
            var odBali = rodzaj == "kuznia" ? dol - z * 0.95 : dol;
            if (rodzaj == "kuznia")
            {
                // podmurówka wystaje pod węgłami jak cokół
                foreach (var x in new[] { b.x0, b.x1 })
                {
                    double g0 = Math.Max(gora, odBali);
                    if (g0 >= dol) continue;
                    ctx.fillStyle = "rgb(118,112,104)";
                    ctx.beginPath(); ctx.rect(x - z * 0.18, g0, z * 0.36, dol - g0); ctx.fill(); ctx.stroke();
                }
            }
            var lh = z * BAL; int r = 0;
            for (var y = odBali - lh; y + lh > gora + 0.5; y -= lh, r++)
            {
                if (y < gora - lh * 0.5) break;
                foreach (var (x, s) in new[] { (b.x0, -1.0), (b.x1, 1.0) })
                {
                    if ((r & 1) == 0)
                    {
                        double cx = x + s * z * 0.04, cy = y + lh / 2, R = lh * 0.56;
                        ctx.fillStyle = "rgb(190,148,98)";
                        ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
                        ctx.strokeStyle = "rgba(112,72,38,0.6)"; ctx.lineWidth = Math.Max(0.6, z * 0.02);
                        ctx.beginPath(); ctx.arc(cx, cy, R * 0.62, 0, Math.PI * 2); ctx.moveTo(cx + R * 0.28, cy); ctx.arc(cx, cy, R * 0.28, 0, Math.PI * 2); ctx.stroke();
                        ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
                    }
                    else
                    {
                        double lx = s < 0 ? x - z * 0.34 : x;
                        ctx.fillStyle = "rgb(146,100,60)";
                        ctx.beginPath(); ctx.rect(lx, y + lh * 0.06, z * 0.34, lh * 0.88); ctx.fill(); ctx.stroke();
                    }
                }
            }
        }

        /// <summary>Kamienie pod węgłami i podwalina na nich (`ile` — jaka część już leży, od lewej).</summary>
        static void podwalina(IPlotno ctx, Bryla b, double ile)
        {
            var z = b.z;
            if (ile <= 0) return;
            foreach (var f in new[] { 0.0, 0.5, 1.0 })
            {
                if (f > ile + 0.01) continue;
                var x = b.x0 + b.W * f;
                ctx.fillStyle = "rgb(134,130,122)";
                ctx.beginPath(); ctx.ellipse(x, b.yp, z * 0.26, z * 0.15, 0, Math.PI, Math.PI * 2); ctx.closePath(); ctx.fill(); ctx.stroke();
            }
            var dl = (b.W + z * 0.3) * Math.Min(1, ile);
            ctx.fillStyle = "rgb(100,66,38)";
            ctx.beginPath(); ctx.rect(b.x0 - z * 0.15, b.dol, dl, b.podwalina - z * 0.06); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "rgba(255,226,170,0.16)"; ctx.fillRect(b.x0 - z * 0.15, b.dol + z * 0.02, dl, z * 0.04);
        }

        /// <summary>Oczep: belka na szczycie ścian, pod dachem.</summary>
        static void oczep(IPlotno ctx, Bryla b)
        {
            var z = b.z;
            ctx.fillStyle = "rgb(104,70,40)";
            ctx.beginPath(); ctx.rect(b.x0 - z * 0.3, b.y0 - z * 0.06, b.W + z * 0.6, z * 0.2); ctx.fill(); ctx.stroke();
        }

        /// <summary>
        /// Dach: `szczytem` — tylko szczyt (deski pod dachem, rysowane przed ścianą), inaczej krokwie, gont (`ile` — jaka
        /// część połaci od okapu już pokryta), kalenica z wiatrownicami i komin kuźni z dymem.
        /// </summary>
        static void dach(IPlotno ctx, Bryla b, double ile, bool komin, double teraz, bool dym, bool szczytem)
        {
            var z = b.z;
            double L = b.x0 - b.okap, R = b.x1 + b.okap, yo = b.y0 + z * 0.1, yk = b.kalenica, sx = b.sx;
            var gr = z * 0.36;
            if (szczytem)
            {
                if (ile <= 0) return;
                ctx.save();
                ctx.beginPath(); ctx.moveTo(b.x0 - z * 0.1, b.y0 + 0.5); ctx.lineTo(sx, yk + gr * 0.6); ctx.lineTo(b.x1 + z * 0.1, b.y0 + 0.5); ctx.closePath();
                ctx.clip();
                var gora = b.y0 - (b.y0 - yk) * Math.Min(1, ile * 1.3);
                ctx.fillStyle = "rgb(150,108,66)"; ctx.fillRect(b.x0 - z * 0.1, gora, b.W + z * 0.2, b.y0 - gora + 1);
                ctx.strokeStyle = "rgba(60,38,18,0.75)"; ctx.lineWidth = Math.Max(1, z * 0.04);
                ctx.beginPath(); for (var x = b.x0 + z * 0.3; x < b.x1; x += z * 0.3) { ctx.moveTo(x, gora); ctx.lineTo(x, b.y0); } ctx.stroke();
                var g = ctx.createLinearGradient(0, yk, 0, b.y0);
                g.addColorStop(0, "rgba(30,18,8,0.4)"); g.addColorStop(1, "rgba(30,18,8,0.08)");
                ctx.fillStyle = g; ctx.fillRect(b.x0 - z * 0.1, gora, b.W + z * 0.2, b.y0 - gora + 1);
                ctx.restore();
                if (ile >= 1)
                {
                    // wywietrznik: romb w szczycie
                    var vy = (b.y0 + yk) / 2 + z * 0.2;
                    ctx.fillStyle = "rgba(30,20,12,0.9)";
                    ctx.beginPath(); ctx.moveTo(sx, vy - z * 0.2); ctx.lineTo(sx + z * 0.14, vy); ctx.lineTo(sx, vy + z * 0.2); ctx.lineTo(sx - z * 0.14, vy); ctx.closePath(); ctx.fill();
                }
                return;
            }
            // komin kuźni nad paleniskiem — za połacią (gont go przykryje u dołu)
            if (komin)
            {
                double kx = b.x0 + z * 0.55, kw = z * 0.56;
                double ys = yo + (yk - yo) * ((kx - L) / (sx - L));
                double top = yk - z * 0.35;
                ctx.fillStyle = "rgb(120,114,106)";
                ctx.beginPath(); ctx.rect(kx - kw / 2, top, kw, ys - top + gr); ctx.fill(); ctx.stroke();
                ctx.strokeStyle = "rgba(40,36,30,0.55)"; ctx.lineWidth = Math.Max(0.6, z * 0.03);
                ctx.beginPath();
                int r = 0;
                for (var y = top + z * 0.2; y < ys + gr; y += z * 0.2, r++) { ctx.moveTo(kx - kw / 2, y); ctx.lineTo(kx + kw / 2, y); var off = (r & 1) * kw * 0.5; ctx.moveTo(kx - kw / 2 + kw * 0.5 - off + kw * 0.25, y); ctx.lineTo(kx - kw / 2 + kw * 0.5 - off + kw * 0.25, y - z * 0.2); }
                ctx.stroke();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
                ctx.fillStyle = "rgb(96,90,84)";
                ctx.beginPath(); ctx.rect(kx - kw / 2 - z * 0.06, top - z * 0.1, kw + z * 0.12, z * 0.14); ctx.fill(); ctx.stroke();
                // dym: przy pracy gęsty, bez pracy — cienka smużka z żaru
                var t = ruch ? teraz : 0;
                int ile2 = 7;
                for (int i = 0; i < ile2; i++)
                {
                    var faza = (t * 0.00045 + i / (double)ile2) % 1;
                    var a = (dym ? 0.5 : 0.16) * (1 - faza) * Math.Min(1, faza * 6);
                    if (a <= 0.01) continue;
                    double px = kx + faza * z * 1.6 + Math.Sin(t * 0.002 + i * 1.7) * z * 0.12, py = top - z * 0.1 - faza * z * 2.6;
                    var rr = z * (dym ? 0.18 + faza * 0.45 : 0.1 + faza * 0.25);
                    ctx.fillStyle = Barwa.Rgba(132, 128, 122, a);
                    ctx.beginPath(); ctx.arc(px, py, rr, 0, Math.PI * 2); ctx.fill();
                }
            }
            // krokwie
            ctx.strokeStyle = "rgb(96,62,34)"; ctx.lineWidth = Math.Max(1.5, z * 0.14);
            ctx.beginPath(); ctx.moveTo(L + z * 0.1, yo); ctx.lineTo(sx, yk); ctx.lineTo(R - z * 0.1, yo); ctx.stroke();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            if (ile <= 0) return;
            // gont: połacie od okapu w górę
            foreach (var s in new[] { -1.0, 1.0 })
            {
                var ex = s < 0 ? L : R;
                var t1 = Math.Min(1, ile);
                double bx = ex + (sx - ex) * t1, by = yo + (yk - yo) * t1;
                ctx.fillStyle = "rgb(86,62,44)";
                ctx.beginPath();
                ctx.moveTo(ex, yo - gr * 0.5); ctx.lineTo(bx, by - gr * 0.5); ctx.lineTo(bx, by + gr * 0.5); ctx.lineTo(ex - s * z * 0.04, yo + gr * 0.55);
                ctx.closePath(); ctx.fill(); ctx.stroke();
                ctx.fillStyle = "rgba(190,150,110,0.18)";
                ctx.beginPath(); ctx.moveTo(ex, yo - gr * 0.5); ctx.lineTo(bx, by - gr * 0.5); ctx.lineTo(bx, by - gr * 0.25); ctx.lineTo(ex, yo - gr * 0.25); ctx.closePath(); ctx.fill();
                ctx.strokeStyle = "rgba(140,108,76,0.8)"; ctx.lineWidth = Math.Max(0.8, z * 0.035);
                ctx.beginPath();
                var n = (int)Math.Max(3, Math.Round(Math.Abs(sx - ex) / (z * 0.3)));
                for (int i = 1; i < n; i++)
                {
                    var f = i / (double)n;
                    if (f > t1) break;
                    double px = ex + (sx - ex) * f, py = yo + (yk - yo) * f;
                    ctx.moveTo(px, py - gr * 0.45); ctx.lineTo(px - s * z * 0.05, py + gr * 0.45);
                }
                ctx.stroke();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            }
            if (ile >= 1)
            {
                // kalenica i skrzyżowane wiatrownice nad szczytem
                ctx.strokeStyle = "rgb(76,50,30)"; ctx.lineWidth = Math.Max(1.4, z * 0.11);
                ctx.beginPath();
                ctx.moveTo(sx - z * 0.42, yk - gr * 0.5 - z * 0.34); ctx.lineTo(sx + z * 0.06, yk - gr * 0.5 + z * 0.04);
                ctx.moveTo(sx + z * 0.42, yk - gr * 0.5 - z * 0.34); ctx.lineTo(sx - z * 0.06, yk - gr * 0.5 + z * 0.04);
                ctx.stroke();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            }
        }

        /// <summary>Rusztowanie przy prawej ścianie: dwa słupy, zastrzał i pomost tuż pod tym, co już stoi.</summary>
        static void rusztowanie(IPlotno ctx, Bryla b, double gora)
        {
            var z = b.z;
            double xa = b.x1 + z * 0.45, xb = b.x1 + z * 1.05, gorne = Math.Min(b.dol - z * 0.6, gora + z * 0.5);
            ctx.strokeStyle = "rgb(120,90,58)"; ctx.lineWidth = Math.Max(1, z * 0.09);
            ctx.beginPath();
            ctx.moveTo(xa, b.yp); ctx.lineTo(xa, gorne - z * 0.9);
            ctx.moveTo(xb, b.yp); ctx.lineTo(xb, gorne - z * 0.9);
            ctx.moveTo(xa, b.yp - z * 0.1); ctx.lineTo(xb, gorne + z * 0.1);
            ctx.stroke();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            ctx.fillStyle = "rgb(150,112,70)";
            ctx.beginPath(); ctx.rect(b.x1 + z * 0.1, gorne, z * 1.1, z * 0.12); ctx.fill(); ctx.stroke();
        }

        /// <summary>Stos bali obok domu (czołami do widza): maleje, gdy drewno idzie w ściany.</summary>
        static void stosBali(IPlotno ctx, Bryla b, double f)
        {
            var z = b.z;
            var n = (int)Math.Round(6 * (1 - f));
            if (n <= 0) return;
            var R = z * 0.2;
            double x0 = b.x0 - z * 1.75;
            (double, double)[] miejsca = { (0, 0), (1, 0), (2, 0), (0.5, 1), (1.5, 1), (1, 2) };
            for (int i = 0; i < Math.Min(n, miejsca.Length); i++)
            {
                var (mx, my) = miejsca[i];
                double cx = x0 + R + mx * R * 2.05, cy = b.yp - R - my * R * 1.78;
                ctx.fillStyle = "rgb(188,146,96)";
                ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
                ctx.strokeStyle = "rgba(112,72,38,0.6)"; ctx.lineWidth = Math.Max(0.6, z * 0.02);
                ctx.beginPath(); ctx.arc(cx, cy, R * 0.55, 0, Math.PI * 2); ctx.stroke();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            }
        }

        /// <summary>Kozioł z balem i wbitą w niego piłą, po prawej, za rusztowaniem.</summary>
        static void koziol(IPlotno ctx, Bryla b)
        {
            var z = b.z;
            double cx = b.x1 + z * 1.9, y = b.yp - z * 0.55;
            ctx.strokeStyle = "rgb(110,80,50)"; ctx.lineWidth = Math.Max(1, z * 0.08);
            ctx.beginPath();
            ctx.moveTo(cx - z * 0.5, b.yp); ctx.lineTo(cx - z * 0.2, y - z * 0.15);
            ctx.moveTo(cx - z * 0.2, b.yp); ctx.lineTo(cx - z * 0.5, y - z * 0.15);
            ctx.moveTo(cx + z * 0.5, b.yp); ctx.lineTo(cx + z * 0.2, y - z * 0.15);
            ctx.moveTo(cx + z * 0.2, b.yp); ctx.lineTo(cx + z * 0.5, y - z * 0.15);
            ctx.stroke();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045);
            ctx.fillStyle = "rgb(156,110,66)";
            ctx.beginPath(); ctx.rect(cx - z * 0.8, y - z * 0.32, z * 1.6, z * 0.26); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "rgb(190,148,98)";
            ctx.beginPath(); ctx.ellipse(cx + z * 0.8, y - z * 0.19, z * 0.06, z * 0.13, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            // piła: ostrze wbite w bal i rękojeść
            ctx.fillStyle = "rgb(176,180,186)";
            ctx.beginPath(); ctx.moveTo(cx + z * 0.1, y - z * 0.2); ctx.lineTo(cx + z * 0.32, y - z * 0.95); ctx.lineTo(cx + z * 0.5, y - z * 0.9); ctx.lineTo(cx + z * 0.24, y - z * 0.2); ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "rgb(120,82,48)";
            ctx.beginPath(); ctx.rect(cx + z * 0.28, y - z * 1.12, z * 0.28, z * 0.18); ctx.fill(); ctx.stroke();
        }
    }
}
