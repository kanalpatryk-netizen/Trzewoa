// (17.12, prośba użytkownika) TARAS KRĘGU W TRZECH WYMIARACH — rysunek (symulacja: Symulacja/TarasKregu.cs,
// Symulacja/CerberTarasu.cs). Jedyne miejsce na planszy z głębią:
//  - POSADZKA: od przedniego skraju (linia gruntu nad przekrojem) w górę ekranu ku tylnej ścianie; rzut ukośny jak
//    w symulacji (x zostaje, głębia skraca się ku tyłowi — TarasKregu.rzut), w głąb ciemniej i mgliście. Kałuże z łuną,
//    koleiny błota, kości i czaszki — wszystko maleje z głębią (TarasKregu.skala).
//  - TYLNA ŚCIANA: skała półki trzeciego kręgu, u dołu rozgrzana łuną; w niej, na lewo od środka, JASKINIA Cerbera —
//    czarna paszcza w skale. Raz na jakiś czas wychyla się z niej łeb (a gdy oko czujności się otwiera — patrzy na lud).
//  - CERBER na tarasie rysuje się w kolejności głębi razem z ludem (Figury.rysujStworzenia woła rysujDo): kto stoi
//    dalej, ten za nim. Wchodząc do jaskini, znika w jej paszczy (przycięty do wylotu).
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Rysunek
{
    public static class RysTaras
    {
        static double los(double n) => Pieklo.los(n);
        static double SURFACE_Y => World.SURFACE_Y;
        const double GLEB = TarasKregu.GLEB;
        /// <summary>Wysokość tylnej ściany nad tylną krawędzią posadzki (kafle) i wylotu jaskini.</summary>
        const double SCIANA = 7.5, JASKINIA_WYS = 7;

        /// <summary>
        /// Taras rysuje się w trzech wymiarach (nie na łące). (20.12) Także w scenie wejścia (WstepKregu): dawniej wstęp
        /// pokazywał jeszcze stary, płaski taras — a to pierwsze, co gracz widzi („przecież nie ma tarasu nowego”).
        /// </summary>
        public static bool jest(Sim sim) => Zapasy.Taras(sim);

        static double clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;
        static double grz(Sim sim, double x) => Grzbiet.wysokoscGrzbietu(sim.world, clamp(Math.Floor(x), 0, sim.world.w - 1));

        /// <summary>Uniesienie stóp nad rzutem (kafle): grzbiet przy przednim skraju (w głąb zanika) i teren w pasie przy nim.</summary>
        public static double uniesienie(Sim sim, double x, double g)
        {
            var u = clamp(g / GLEB, 0, 1);
            var l = grz(sim, x) * (1 - u);
            if (g < TarasKregu.PAS_TERENU) l += RysTeren.uniesienie(sim, x) * (1 - Math.Max(0, g) / TarasKregu.PAS_TERENU);
            return l;
        }

        /// <summary>Posadzka w (x, g) — y świata (bez głazów i grzęzawisk, sam grzbiet).</summary>
        public static double posadzka(Sim sim, double x, double g) => TarasKregu.yNaTarasie(sim, x, g) + 1 - grz(sim, x) * (1 - clamp(g / GLEB, 0, 1));

        /// <summary>Stopy w (x, g) — y świata z terenem.</summary>
        public static double stopa(Sim sim, double x, double g) => TarasKregu.yNaTarasie(sim, x, g) + 1 - uniesienie(sim, x, g);

        static double kraniec(Sim sim) => sim.world.w - 9;

        /// <summary>Góra tylnej ściany (y świata) w kolumnie x.</summary>
        static double gornaSciany(Sim sim, double x) =>
            posadzka(sim, x, GLEB) - SCIANA - (Pieklo.szum1(x * 0.21, 41) - 0.5) * 2.6 - (Pieklo.szum1(x * 0.9, 43) - 0.5) * 0.8;

        // ---------------------------------------------------------------- wylot jaskini

        /// <summary>Wylot jaskini na ekranie: środek u dołu, pół szerokości, wysokość (px).</summary>
        static (double cx, double dol, double rw, double hh) wylot(Sim sim, Camera cam)
        {
            var jx = TarasKregu.jaskiniaX(sim);
            return (cam.toScreenX(jx), cam.toScreenY(posadzka(sim, jx, GLEB)) + cam.zoom * 0.15, TarasKregu.SZER_JASKINI / 2 * cam.zoom, JASKINIA_WYS * cam.zoom);
        }

        /// <summary>Ścieżka wylotu: poszarpany łuk (z dołem na tylnej krawędzi posadzki), zgodnie ze wskazówkami zegara.</summary>
        static void sciezkaWylotu(IPlotno ctx, Sim sim, Camera cam, double powieksz = 0)
        {
            var (cx, dol, rw, hh) = wylot(sim, cam);
            rw += powieksz; hh += powieksz;
            const int N = 22;
            ctx.moveTo(cx - rw, dol);
            for (int i = 0; i <= N; i++)
            {
                var a = Math.PI + Math.PI * i / N;
                var n = 1 + (los(i * 7 + 3) - 0.5) * 0.12;
                // łuk spłaszczony u góry, szerszy u dołu (jaskinia w skale, nie brama)
                var ux = Math.Cos(a) * (1 + 0.06 * Math.Sin(a * 2));
                var uy = Math.Sin(a);
                ctx.lineTo(cx + ux * rw * n, dol + uy * hh * n * (i == 0 || i == N ? 0 : 1));
            }
            ctx.lineTo(cx + rw, dol);
            ctx.closePath();
        }

        // ---------------------------------------------------------------- tło: ściana, jaskinia, posadzka

        /// <summary>Tylna ściana z jaskinią i posadzka tarasu (po leju i przepaści, przed gruntem przedniego skraju).</summary>
        public static void rysujTlo(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            if (!jest(sim)) return;
            var w = sim.world; double z = cam.zoom, W = cam.vw;
            if (cam.toScreenY(SURFACE_Y + 1) < 0 || cam.toScreenY(SURFACE_Y - TarasKregu.WYS_LEWA - SCIANA - 3) > cam.vh) return;
            var t = Nastroj.wolnoRuszac() ? teraz / 1000 : 0;
            var u = Pieklo.wygladzUlewe(Krag.ulewa(sim), teraz);
            var L = Pieklo.luna(teraz);
            var b = Pieklo.blyskawica(teraz, u);
            var krok = Math.Max(3, z * 0.4);
            var xMax = Math.Min(W + krok, cam.toScreenX(kraniec(sim) + 0.5));
            if (xMax < -krok) return;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            rysujSciane(ctx, sim, cam, t, L, b.a, krok, xMax);
            rysujJaskinie(ctx, sim, cam, teraz, t, L);
            rysujPosadzke(ctx, sim, cam, t, u, L, b.a, krok, xMax);
            ctx.restore();
        }

        static void rysujSciane(IPlotno ctx, Sim sim, Camera cam, double t, double L, double blysk, double krok, double xMax)
        {
            double z = cam.zoom;
            double ySc(double sx) => cam.toScreenY(gornaSciany(sim, cam.toWorldX(sx)));
            double yTyl(double sx) => cam.toScreenY(posadzka(sim, cam.toWorldX(sx), GLEB)) + z * 0.3;
            // bryła ściany
            ctx.beginPath();
            ctx.moveTo(-krok, ySc(-krok));
            for (var x = -krok; x <= xMax; x += krok) ctx.lineTo(x, ySc(x));
            ctx.lineTo(xMax, yTyl(xMax));
            for (var x = xMax; x >= -krok; x -= krok) ctx.lineTo(x, yTyl(x));
            ctx.closePath();
            double yG = cam.toScreenY(SURFACE_Y - TarasKregu.WYS_LEWA - SCIANA - 1.5), yD = cam.toScreenY(SURFACE_Y - TarasKregu.WYS_PRAWA);
            var gr = ctx.createLinearGradient(0, yG, 0, yD);
            gr.addColorStop(0, Barwa.Rgba(38 + 60 * blysk, 30 + 60 * blysk, 32 + 80 * blysk, 1));
            gr.addColorStop(0.55, "rgb(30,22,22)");
            gr.addColorStop(1, Barwa.Rgba(70 * L + 20, 26 * L + 14, 18, 1));
            ctx.fillStyle = gr; ctx.fill();
            // warstwy skały: poziome spękania z jasnym brzegiem nad nimi
            ctx.save(); ctx.clip();
            var xa = cam.toWorldX(-krok); var xb = cam.toWorldX(xMax);
            for (int k = 1; k <= 4; k++)
            {
                var f = k / 5.0;
                ctx.beginPath();
                for (var x = -krok; x <= xMax; x += krok)
                {
                    var wx = cam.toWorldX(x);
                    var y = cam.toScreenY(posadzka(sim, wx, GLEB) - SCIANA * f - (Pieklo.szum1(wx * 0.33, 50 + k) - 0.5) * 1.4);
                    if (x <= -krok) ctx.moveTo(x, y); else ctx.lineTo(x, y);
                }
                ctx.strokeStyle = "rgba(8,6,6,0.7)"; ctx.lineWidth = Math.Max(1, z * 0.08); ctx.stroke();
                ctx.save(); ctx.translate(0, -Math.Max(1, z * 0.07));
                ctx.strokeStyle = Barwa.Rgba(130 * L + 40, 64 * L + 30, 40, 0.16); ctx.lineWidth = Math.Max(1, z * 0.04); ctx.stroke();
                ctx.restore();
            }
            // pionowe szczeliny
            ctx.strokeStyle = "rgba(6,4,4,0.75)"; ctx.lineWidth = Math.Max(1, z * 0.06);
            ctx.beginPath();
            for (var k = Math.Floor(xa / 2.3); k <= Math.Ceiling(xb / 2.3); k++)
            {
                if (los(k * 17 + 5) < 0.45) continue;
                var wx = k * 2.3 + los(k * 3) * 1.5;
                double y0 = posadzka(sim, wx, GLEB) - SCIANA * (0.15 + los(k * 5) * 0.5), dl = 1 + los(k * 7) * 3;
                ctx.moveTo(cam.toScreenX(wx), cam.toScreenY(y0));
                ctx.lineTo(cam.toScreenX(wx + (los(k * 11) - 0.5) * 0.8), cam.toScreenY(y0 - dl * 0.5));
                ctx.lineTo(cam.toScreenX(wx + (los(k * 13) - 0.5) * 1.2), cam.toScreenY(y0 - dl));
            }
            ctx.stroke();
            ctx.restore();
            // brzeg półki u góry łapie łunę
            ctx.beginPath();
            for (var x = -krok; x <= xMax; x += krok) { if (x <= -krok) ctx.moveTo(x, ySc(x)); else ctx.lineTo(x, ySc(x)); }
            ctx.strokeStyle = Barwa.Rgba(170 * L + 60 * blysk, 74 * L + 60 * blysk, 44 + 90 * blysk, 0.55); ctx.lineWidth = Math.Max(1.5, z * 0.1); ctx.stroke();
            ctx.strokeStyle = "rgba(10,7,6,0.9)"; ctx.lineWidth = Math.Max(1, z * 0.05); ctx.stroke();
        }

        /// <summary>Jaskinia: czarna paszcza w skale, kamienny okap, kły nacieków, w głębi żar oczu albo wychylony łeb.</summary>
        static void rysujJaskinie(IPlotno ctx, Sim sim, Camera cam, double teraz, double t, double L)
        {
            var (cx, dol, rw, hh) = wylot(sim, cam);
            if (cx + rw * 1.4 < 0 || cx - rw * 1.4 > cam.vw || dol < -10 || dol - hh * 1.5 > cam.vh) return;
            var z = cam.zoom;
            // okap: grubszy, jaśniejszy pierścień skały wokół wylotu
            ctx.beginPath(); sciezkaWylotu(ctx, sim, cam, z * 0.9);
            ctx.fillStyle = "rgb(44,32,30)"; ctx.fill();
            ctx.strokeStyle = Barwa.Rgba(120 * L + 30, 60 * L + 26, 40, 0.35); ctx.lineWidth = Math.Max(1, z * 0.12); ctx.stroke();
            // wnętrze
            ctx.save();
            ctx.beginPath(); sciezkaWylotu(ctx, sim, cam);
            ctx.clip();
            var g = ctx.createRadialGradient(cx, dol, z, cx, dol - hh * 0.4, hh * 1.1);
            g.addColorStop(0, Barwa.Rgba(70 * L + 10, 16, 10, 1)); g.addColorStop(0.45, "rgb(14,7,7)"); g.addColorStop(1, "rgb(3,2,2)");
            ctx.fillStyle = g; ctx.fillRect(cx - rw * 1.2, dol - hh * 1.2, rw * 2.4, hh * 1.3);
            var cer = Krag.cerberNaPowierzchni(sim);
            var wyl = cer.jest && cer.faza == "jaskinia" ? wychylenie(sim, cer) : 0;
            // żar oczu w ciemności (gdy łeb nie wychylony): trzy pary, jaśniej, gdy oko czujności się otwiera
            if (cer.jest && cer.faza == "jaskinia" && wyl < 0.6)
            {
                var a = (0.25 + 0.75 * Math.Min(1, cer.czujnosc * 1.4)) * (1 - wyl / 0.6);
                for (int i = 0; i < 3; i++)
                {
                    var mrug = Nastroj.wolnoRuszac() && ((teraz / 1000 + i * 1.7) % 4.3) < 0.13 ? 0.1 : 1;
                    double ex = cx + (i - 1) * rw * 0.28 + Math.Sin(t * 0.6 + i) * z * 0.15, ey = dol - hh * (0.32 + 0.06 * (i % 2));
                    ctx.fillStyle = Barwa.Rgba(255, 90 + 60 * cer.czujnosc, 30, a * mrug);
                    ctx.shadowColor = "rgba(255,60,20,0.9)"; ctx.shadowBlur = z * 0.6;
                    ctx.beginPath(); ctx.ellipse(ex - z * 0.18, ey, z * 0.09, z * 0.05, 0.2, 0, Math.PI * 2); ctx.ellipse(ex + z * 0.18, ey, z * 0.09, z * 0.05, -0.2, 0, Math.PI * 2); ctx.fill();
                }
                ctx.shadowBlur = 0;
            }
            if (wyl > 0.01) rysujWychylonyLeb(ctx, sim, cam, cer, wyl, teraz, cx, dol);
            // cień okapu: górna część wylotu zawsze w czerni (łeb wyłania się z mroku)
            var cien = ctx.createLinearGradient(0, dol - hh, 0, dol);
            cien.addColorStop(0, "rgba(3,2,2,0.95)"); cien.addColorStop(0.5, "rgba(3,2,2,0.35)"); cien.addColorStop(1, "rgba(3,2,2,0)");
            ctx.fillStyle = cien; ctx.fillRect(cx - rw * 1.2, dol - hh * 1.2, rw * 2.4, hh * 1.2);
            ctx.restore();
            // kły nacieków z okapu
            ctx.fillStyle = "rgb(36,26,24)"; ctx.strokeStyle = "rgba(8,6,6,0.9)"; ctx.lineWidth = Math.Max(1, z * 0.04);
            for (int i = 0; i < 9; i++)
            {
                var f = (i + 0.5) / 9;
                var a = Math.PI + Math.PI * (0.12 + 0.76 * f);
                double px = cx + Math.Cos(a) * rw * 0.97, py = dol + Math.Sin(a) * hh * 0.97;
                var dl = z * (0.4 + los(i * 13) * 0.9) * (0.5 + Math.Sin(Math.PI * f));
                ctx.beginPath(); ctx.moveTo(px - z * 0.22, py - z * 0.05); ctx.lineTo(px + (los(i) - 0.5) * z * 0.2, py + dl); ctx.lineTo(px + z * 0.22, py - z * 0.05); ctx.closePath(); ctx.fill(); ctx.stroke();
            }
            // obrys wylotu
            ctx.beginPath(); sciezkaWylotu(ctx, sim, cam);
            ctx.strokeStyle = "rgba(6,4,4,0.95)"; ctx.lineWidth = Math.Max(1.5, z * 0.16); ctx.stroke();
        }

        /// <summary>
        /// Jak bardzo łeb wychyla się z jaskini (0…1): raz na jakiś czas sam z siebie, a gdy oko czujności się otwiera —
        /// tym dalej, im bardziej.
        /// </summary>
        public static double wychylenie(Sim sim, CerberNaKregu c)
        {
            const double OKRES = 2700, WYCHYLA = 0.24;
            var f = ((sim.tick + 900) % OKRES) / OKRES;
            var sam = f < WYCHYLA ? Math.Pow(Math.Sin(Math.PI * f / WYCHYLA), 0.6) : 0;
            return Math.Max(sam, Math.Min(1, c.czujnosc * 1.6));
        }

        static readonly PozaCerbera pozaLba = new PozaCerbera();

        /// <summary>Łeb wychylony z jaskini — Cerber w głębi, widać łby i szyje nad progiem; patrzy na lud albo w bok.</summary>
        static void rysujWychylonyLeb(IPlotno ctx, Sim sim, Camera cam, CerberNaKregu c, double wyl, double teraz, double cx, double dol)
        {
            var z = cam.zoom;
            // (tuż za progiem — łeb większy, niż wypadałoby z głębi: ma być widać, że patrzy)
            var h = z * 4.4 * Zapasy.SKALA_CERBERA * TarasKregu.skala(GLEB) * 1.3;
            // patrzy na najbliższego z ludu na tarasie, a bez nikogo — raz w jedną, raz w drugą stronę
            double zwrot = ((sim.tick + 900) / 2700) % 2 < 1 ? 1 : -1, najblizej = double.MaxValue;
            foreach (var q in sim.creatures)
                if (!q.dead && q.gl != null && Math.Abs(q.x - TarasKregu.jaskiniaX(sim)) < najblizej) { najblizej = Math.Abs(q.x - TarasKregu.jaskiniaX(sim)); zwrot = q.x >= TarasKregu.jaskiniaX(sim) ? 1 : -1; }
            var t = teraz / 1000;
            var p = pozaLba.Zeruj();
            p.czas = teraz;
            p.oddech = 0.5 + 0.5 * Math.Sin(t * 2.5);
            for (int i = 0; i < 3; i++)
            {
                var g = p.glowy[i];
                g.pochyl = -0.05 + 0.12 * Math.Sin(t * 0.9 + i * 2) - 0.15 * c.czujnosc;
                g.paszcza = 0.1 + 0.25 * c.czujnosc + 0.08 * Math.Max(0, Math.Sin(t * 3 + i));
                g.oczy = 0.6 + 0.4 * c.czujnosc;
            }
            if (c.sciete != null) foreach (var nr in c.sciete) p.DodajOdcieta((int)nr, 1e6);
            p.rany = (1 - c.zycie / CerberTarasu.HP) * 0.95;
            ctx.save();
            ctx.translate(cx - zwrot * h * 0.42, dol + h * (1.05 - 0.7 * wyl));
            ctx.scale(zwrot, 1);
            ctx.globalAlpha = 0.6 + 0.4 * wyl;
            RysCerber.rysujCerbera(ctx, h, p);
            ctx.restore();
        }

        static void rysujPosadzke(IPlotno ctx, Sim sim, Camera cam, double t, double u, double L, double blysk, double krok, double xMax)
        {
            double z = cam.zoom, W = cam.vw;
            // pasy głębi: z przodu tłuste błoto, w głąb ciemniej i w mgle łuny
            const int PASY = 12;
            for (int k = 0; k < PASY; k++)
            {
                double g0 = GLEB * k / PASY, g1 = GLEB * (k + 1) / PASY + 0.05;
                var f = (k + 0.5) / PASY;
                ctx.beginPath();
                for (var x = -krok; x <= xMax; x += krok) { var wx = cam.toWorldX(x); var y = cam.toScreenY(posadzka(sim, wx, g1)); if (x <= -krok) ctx.moveTo(x, y); else ctx.lineTo(x, y); }
                for (var x = xMax; x >= -krok; x -= krok) ctx.lineTo(x, cam.toScreenY(posadzka(sim, cam.toWorldX(x), g0)) + 1);
                ctx.closePath();
                double r = 78 - 34 * f + 30 * L * f * f + 50 * blysk, gg = 60 - 28 * f + 6 * L * f * f + 50 * blysk, bb = 45 - 14 * f + 70 * blysk;
                ctx.fillStyle = Barwa.Rgba(r, gg, bb, 1); ctx.fill();
            }
            double xa = Math.Max(1, Math.Floor(cam.toWorldX(0)) - 2), xb = Math.Min(kraniec(sim) - 1, Math.Ceiling(cam.toWorldX(W)) + 2);
            // koleiny i zmarszczki błota — linie stałej głębi, gęstniejące ku tyłowi (perspektywa)
            ctx.lineWidth = Math.Max(1, z * 0.05);
            for (int k = 1; k < 18; k++)
            {
                var g = GLEB * TarasKregu.odrzut(k / 18.0) * 0.98;
                if (g < TarasKregu.PAS_TERENU * 0.8) continue;
                ctx.beginPath();
                var rys = false;
                for (var x = -krok; x <= xMax; x += krok)
                {
                    var wx = cam.toWorldX(x);
                    if (Pieklo.szum1(wx * 0.5 + k * 7, 70 + k) < 0.5) { rys = false; continue; }
                    var y = cam.toScreenY(posadzka(sim, wx, g + (Pieklo.szum1(wx * 1.3, 80 + k) - 0.5) * 0.4));
                    if (!rys) { ctx.moveTo(x, y); rys = true; } else ctx.lineTo(x, y);
                }
                ctx.strokeStyle = Barwa.Rgba(12, 9, 8, 0.32 * (1 - 0.5 * g / GLEB)); ctx.stroke();
            }
            // tłusty połysk wzdłuż kolein (łuna z dna leja)
            ctx.strokeStyle = Barwa.Rgba(160 * L + 120 * blysk, 66 * L + 140 * blysk, 40 + 160 * blysk, 0.18 + 0.3 * blysk);
            ctx.lineWidth = Math.Max(1, z * 0.04);
            ctx.beginPath();
            for (var k = Math.Floor(xa / 1.7); k <= Math.Ceiling(xb / 1.7); k++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (los(k * 31 + j * 7) > 0.35) continue;
                    double wx = k * 1.7 + los(k * 3 + j) * 1.7, g = TarasKregu.PAS_TERENU + los(k * 5 + j * 11) * (GLEB - TarasKregu.PAS_TERENU - 0.3);
                    var dl = (0.6 + los(k * 9 + j) * 1.4) * TarasKregu.skala(g);
                    var y = cam.toScreenY(posadzka(sim, wx, g));
                    ctx.moveTo(cam.toScreenX(wx), y); ctx.lineTo(cam.toScreenX(wx + dl), cam.toScreenY(posadzka(sim, wx + dl, g)));
                }
            }
            ctx.stroke();
            var jx = TarasKregu.jaskiniaX(sim);
            // kałuże: czarna woda z łuną, w głąb płaskie; deszcz bije kręgi
            for (var kx = Math.Floor(xa / 3.2); kx <= Math.Ceiling(xb / 3.2); kx++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (los(kx * 71 + j * 13) > 0.3) continue;
                    double x = kx * 3.2 + los(kx + j * 5) * 2.4, g = TarasKregu.PAS_TERENU + 0.3 + los(kx * 7 + j * 3) * (GLEB - TarasKregu.PAS_TERENU - 1);
                    if (Math.Abs(x - jx) < TarasKregu.SZER_JASKINI / 2 && g > GLEB - 2) continue;
                    var sk = TarasKregu.skala(g);
                    double sx = cam.toScreenX(x), sy = cam.toScreenY(posadzka(sim, x, g));
                    double rx = (0.6 + los(kx * 3 + j) * 1.5) * z * sk, ry = rx * 0.2 * sk;
                    if (sx + rx < 0 || sx - rx > W) continue;
                    var gk = ctx.createLinearGradient(0, sy - ry, 0, sy + ry);
                    gk.addColorStop(0, Barwa.Rgba(150 * L + 150 * blysk, 48 * L + 160 * blysk, 28 + 190 * blysk, 0.8));
                    gk.addColorStop(0.5, "rgba(26,12,10,0.95)"); gk.addColorStop(1, "rgba(14,9,8,0.95)");
                    ctx.fillStyle = gk;
                    ctx.beginPath(); ctx.ellipse(sx, sy, rx, ry, 0, 0, Math.PI * 2); ctx.fill();
                    if (z >= 8)
                    {
                        for (int r = 0; r < 2; r++)
                        {
                            var okr = 0.9 + los(kx * 7 + r + j) * 0.6;
                            var f = ((t + los(kx * 11 + r * 3 + j) * okr) % okr) / okr;
                            ctx.strokeStyle = Barwa.Rgba(210, 170, 160, 0.4 * (1 - f)); ctx.lineWidth = 1;
                            var rr = (z * 0.05 + f * z * 0.32) * sk;
                            ctx.beginPath(); ctx.ellipse(sx + (los(kx * 13 + r + j) - 0.5) * rx, sy, rr, rr * 0.22 * sk, 0, 0, Math.PI * 2); ctx.stroke();
                        }
                    }
                }
            }
            // kości, czaszki i resztki — dopiero z bliska; gęściej przy jaskini (tam Cerber żre)
            if (z >= 8)
            {
                var hs = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
                for (var kx = Math.Floor(xa / 1.6); kx <= Math.Ceiling(xb / 1.6); kx++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        double x = kx * 1.6 + los(kx * 3 + j * 17) * 1.6;
                        var blisko = Math.Exp(-Math.Pow((x - jx) / 14, 2));
                        if (los(kx * 911 + j * 7) > 0.12 + 0.35 * blisko) continue;
                        var g = TarasKregu.PAS_TERENU + los(kx * 19 + j * 5) * (GLEB - TarasKregu.PAS_TERENU - 0.2);
                        var sk = TarasKregu.skala(g);
                        double sx = cam.toScreenX(x), sy = cam.toScreenY(posadzka(sim, x, g));
                        if (sx < -hs || sx > W + hs) continue;
                        var r = los(kx * 23 + j * 3);
                        ctx.save(); ctx.translate(sx, sy); ctx.scale(sk, sk);
                        if (r < 0.22) RysKrag.czaszka(ctx, hs, los(kx * 5 + j));
                        else if (r < 0.55) RysKrag.kosci(ctx, hs, x * 7 + j);
                        else if (r < 0.66) RysKrag.zebra(ctx, hs, los(kx * 7 + j));
                        else if (r < 0.8) RysKrag.zgnilizna(ctx, hs, x + j, t);
                        else if (r < 0.9) RysKrag.skorupy(ctx, hs, x + j);
                        else RysKrag.czaszkaWieprza(ctx, hs, los(kx * 9 + j));
                        ctx.restore();
                    }
                }
            }
            // mgła w głębi: ku tylnej ścianie posadzka tonie w czerwonawym oparze
            ctx.beginPath();
            for (var x = -krok; x <= xMax; x += krok) { var y = cam.toScreenY(posadzka(sim, cam.toWorldX(x), GLEB)); if (x <= -krok) ctx.moveTo(x, y); else ctx.lineTo(x, y); }
            for (var x = xMax; x >= -krok; x -= krok) ctx.lineTo(x, cam.toScreenY(posadzka(sim, cam.toWorldX(x), GLEB * 0.45)));
            ctx.closePath();
            double yT = cam.toScreenY(SURFACE_Y - (TarasKregu.WYS_LEWA + TarasKregu.WYS_PRAWA) / 2), yP = cam.toScreenY(SURFACE_Y - (TarasKregu.WYS_LEWA + TarasKregu.WYS_PRAWA) / 2 * 0.5);
            var mg = ctx.createLinearGradient(0, yT, 0, yP);
            mg.addColorStop(0, Barwa.Rgba(70 * L + 30, 34 * L + 24, 30, 0.42 + 0.1 * u)); mg.addColorStop(1, "rgba(50,40,36,0)");
            ctx.fillStyle = mg; ctx.fill();
            // tylna krawędź posadzki: pod ścianą cień
            ctx.beginPath();
            for (var x = -krok; x <= xMax; x += krok) { var y = cam.toScreenY(posadzka(sim, cam.toWorldX(x), GLEB)); if (x <= -krok) ctx.moveTo(x, y); else ctx.lineTo(x, y); }
            ctx.strokeStyle = "rgba(8,5,5,0.55)"; ctx.lineWidth = Math.Max(2, z * 0.3); ctx.stroke();
            // pasy głębi łączą się z przodu z gruntem przekroju — tam dorysowuje RysKrag.rysujGruntKregu
        }

        // ---------------------------------------------------------------- scena w głębi: Cerber razem z ludem

        static bool cerberJuz;
        static double cerberY;
        static double ostX = double.NaN, ostG, droga;

        /// <summary>Początek kolejki głębi (Figury.rysujStworzenia): gdzie w niej stoi Cerber (y stóp − 1, jak c.y ludu).</summary>
        public static void scenaPoczatek(Sim sim)
        {
            cerberJuz = true;
            if (!jest(sim)) return;
            var c = Krag.cerberNaPowierzchni(sim);
            if (!c.jest || c.faza == "jaskinia") return;
            cerberJuz = false;
            cerberY = stopa(sim, c.x, c.g) - 1;
        }

        /// <summary>Przed postacią stojącą w y (c.y): jeśli Cerber stoi dalej — teraz jego kolej.</summary>
        public static void rysujDo(IPlotno ctx, Sim sim, Camera cam, double czas, double y)
        {
            if (cerberJuz || y < cerberY) return;
            cerberJuz = true;
            rysujCerbera(ctx, sim, cam, czas);
        }

        /// <summary>Koniec kolejki: Cerber, jeśli stoi bliżej niż wszyscy.</summary>
        public static void scenaKoniec(IPlotno ctx, Sim sim, Camera cam, double czas)
        {
            if (cerberJuz) return;
            cerberJuz = true;
            rysujCerbera(ctx, sim, cam, czas);
        }

        static readonly PozaCerbera poza = new PozaCerbera();

        /// <summary>Cerber na tarasie: w głębi mniejszy; goni, kąsa, wyje, zieje, kicha pyłem, kona bez łbów.</summary>
        static void rysujCerbera(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var c = Krag.cerberNaPowierzchni(sim);
            if (!c.jest || c.faza == "jaskinia") return;
            double z = cam.zoom, g = c.g;
            var sk = TarasKregu.skala(g);
            var h = z * 4.4 * Zapasy.SKALA_CERBERA * sk;
            double sx = cam.toScreenX(c.x), sy = cam.toScreenY(stopa(sim, c.x, g)) + z * 0.1 * sk;
            if (g < TarasKregu.PAS_TERENU) sy += TarasKregu.skala(g) * TerenTarasu.zanurzenie(sim, c.x) * 0.3 * z;
            if (sx < -h * 2 || sx > cam.vw + h * 2 || sy < -h || sy > cam.vh + h) return;
            // droga do kroku łap (w obie strony i w głąb)
            if (double.IsNaN(ostX)) { ostX = c.x; ostG = g; }
            droga += Math.Min(3, Math.Abs(c.x - ostX) + Math.Abs(g - ostG) * 0.8);
            ostX = c.x; ostG = g;
            var t = teraz / 1000;
            var p = poza.Zeruj();
            p.czas = teraz;
            p.krok = c.idzie; p.faza = droga * 2.2 / (Zapasy.SKALA_CERBERA * sk);
            p.oddech = 0.5 + 0.5 * Math.Sin(t * 4);
            p.ogon = Math.Sin(t * 1.4) * 0.7;
            p.rany = (1 - c.zycie / CerberTarasu.HP) * 0.95;
            p.szal = c.goni && c.zycie < CerberTarasu.HP * 0.34 ? 1 : 0;
            for (int i = 0; i < 3; i++)
            {
                var gl = p.glowy[i];
                gl.pochyl = 0.1 * Math.Sin(t * 1.6 + i * 2);
                gl.paszcza = c.goni ? 0.35 + 0.2 * Math.Max(0, Math.Sin(t * 7 + i)) : 0.15 + 0.1 * Math.Max(0, Math.Sin(t * 5 + i));
            }
            if (c.sciete != null)
                for (int k = 0; k < c.sciete.Length; k++)
                    p.DodajOdcieta((int)c.sciete[k], c.scieteTik != null && k < c.scieteTik.Length ? Math.Max(0, (sim.tick - c.scieteTik[k]) * (1000.0 / 120)) : 1e6);
            // atak łba: pitbull przysiada i kłapie, wilk zadziera łeb i wyje (fala), doberman zieje ogniem
            if (c.atakLeb >= 0 && c.atak > 0 && p.Odcieta((int)c.atakLeb) < 0)
            {
                var nr = (int)c.atakLeb; var gl = p.glowy[nr]; var u = c.atak;
                if (nr == GlowyCerbera.PITBULL)
                {
                    if (u < 0.65) { var f = u / 0.65; gl.pochyl = -0.25 * f; gl.paszcza = 0.2 + 0.7 * f; p.przysiad = 0.4 * f; }
                    else { var f = (u - 0.65) / 0.35; gl.wysun = f; gl.smuga = f; gl.paszcza = 0.9 * (1 - f) + 0.1; p.skok = 0.35 * f; p.przysiad = 0.4 * (1 - f); p.lapa = f; }
                }
                else if (nr == GlowyCerbera.WILK) { gl.pochyl = -0.75 * u; gl.paszcza = 0.3 + 0.65 * u; p.deba = 0.22 * u; p.fala = u > 0.7 ? (u - 0.7) / 0.3 : 0; }
                else { gl.paszcza = 0.4 + 0.55 * u; gl.wysun = 0.3 * u; p.przysiad = 0.2 * u; p.ogienGlowa = nr; p.ogien = u > 0.45 ? (u - 0.45) / 0.55 : 0; }
            }
            // pył w pysk: cofa się, łby trzęsą się i kichają, ogon pod siebie
            if (c.odstraszony > 0)
            {
                p.odrzut = 0.6 * c.odstraszony; p.ogon = -0.8;
                for (int i = 0; i < 3; i++) { var gl = p.glowy[i]; gl.pochyl = 0.3 + 0.25 * Math.Sin(t * 18 + i); gl.paszcza = 0.5 * Math.Abs(Math.Sin(t * 9 + i)); gl.oczy = 0.3; }
            }
            // konanie: bez łbów wali się w błoto
            if (c.kona > 0) { var f = Math.Min(1, c.kona * 1.6); p.lezy = f * f * (3 - 2 * f); p.rany = 0.95; p.krok = 0; p.oddech = 0.5 * (1 - c.kona); p.ogon = 0; }
            ctx.save();
            // w jaskini (za tylną krawędzią posadzki) widać go tylko w paszczy wylotu
            if (g > GLEB + 0.05)
            {
                ctx.beginPath();
                var krok = Math.Max(4, z * 0.5);
                ctx.moveTo(-10, cam.toScreenY(posadzka(sim, cam.toWorldX(-10), GLEB)));
                for (var x = -10.0; x <= cam.vw + 10; x += krok) ctx.lineTo(x, cam.toScreenY(posadzka(sim, cam.toWorldX(x), GLEB)) + z * 0.2);
                ctx.lineTo(cam.vw + 10, cam.vh + 10); ctx.lineTo(-10, cam.vh + 10); ctx.closePath();
                sciezkaWylotu(ctx, sim, cam);
                ctx.clip();
            }
            // cień pod cielskiem
            ctx.fillStyle = "rgba(8,5,4,0.5)";
            ctx.beginPath(); ctx.ellipse(sx, sy, h * 0.62, h * 0.07, 0, 0, Math.PI * 2); ctx.fill();
            ctx.translate(sx, sy);
            ctx.scale(c.zwrot, 1);
            if (c.szarpie > 0)
            {
                // szarpie potępionego albo połyka kogoś z ludu — jeden z pięciu sposobów (Zabijanie)
                Zabijanie.scenaZabijania(ctx, h, Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek) * sk, z * Zapasy.ODSUNIECIE_OFIARY * sk, c.wariant, c.szarpie, teraz);
            }
            else RysCerber.rysujCerbera(ctx, h, p);
            ctx.restore();
        }
    }
}
