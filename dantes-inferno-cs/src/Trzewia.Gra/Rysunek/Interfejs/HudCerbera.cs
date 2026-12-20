// (17.12, prośba użytkownika) Znaki walki z Cerberem na tarasie — nad płytą, po świecie:
//  - OKO CZUJNOŚCI (u góry pośrodku): gdy ktoś z ludu stoi na tarasie (albo Cerber jeszcze pamięta zapach), z jaskini
//    patrzy oko — powieka otwiera się tym bardziej, im dłużej lud kręci się w zasięgu; otwarte do końca czerwienieje
//    i pulsuje: Cerber wypada z jaskini i atakuje (CerberTarasu.oko).
//  - GŁOWY (lewy górny róg): każdy ścięty łeb przelatuje z karku Cerbera w swój medalion — najpierw pitbull, potem wilk,
//    na końcu doberman; pod nimi cienki pasek życia bestii z progami łbów, póki walka trwa.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class HudCerbera
    {
        /// <summary>Lot łba z karku do medalionu (ms).</summary>
        const double LOT_MS = 1400;

        static double clamp(double v, double a, double b) => v < a ? a : v > b ? b : v;

        /// <summary>Medalion `i` (0…2) w lewym górnym rogu płyty: środek i promień.</summary>
        public static (double x, double y, double r) medalion(Plate plate, int i)
        {
            var r = Math.Max(22, Math.Min(36, plate.h * 0.034));
            return (plate.x + 18 + r + i * (r * 2.35), plate.y + 16 + r, r);
        }

        public static void rysuj(IPlotno ctx, Sim sim, Camera cam, Plate plate, double teraz)
        {
            // (20.12) w scenie wejścia taras jest już w 3D, ale oko i łby jeszcze nie — sterowanie przyjdzie po scenie
            if (!RysTaras.jest(sim) || KragSwiat.WIDOK_tik != null) return;
            var c = Krag.cerberNaPowierzchni(sim);
            rysujGlowy(ctx, sim, cam, plate, c, teraz);
            rysujOko(ctx, sim, plate, c, teraz);
        }

        // ---------------------------------------------------------------- głowy

        static void rysujGlowy(IPlotno ctx, Sim sim, Camera cam, Plate plate, CerberNaKregu c, double teraz)
        {
            var sciete = c.sciete?.Length ?? 0;
            var walka = c.jest && c.faza != null && c.faza != "jaskinia" && (CerberTarasu.walczy(sim) || c.zycie < CerberTarasu.HP);
            if (sciete == 0 && !walka) return;
            ctx.save();
            for (int i = 0; i < 3; i++)
            {
                var (mx, my, r) = medalion(plate, i);
                // medalion: ciemna tarcza w kościanym obrębie
                ctx.beginPath(); ctx.arc(mx, my, r, 0, Math.PI * 2);
                var tl = ctx.createRadialGradient(mx, my - r * 0.3, 1, mx, my, r);
                tl.addColorStop(0, "rgba(46,20,16,0.92)"); tl.addColorStop(1, "rgba(12,8,8,0.92)");
                ctx.fillStyle = tl; ctx.fill();
                ctx.lineWidth = Math.Max(2, r * 0.09); ctx.strokeStyle = i < sciete ? "rgba(214,188,140,0.95)" : "rgba(150,130,104,0.45)"; ctx.stroke();
                if (i >= sciete)
                {
                    // puste: zarys łba
                    ctx.strokeStyle = "rgba(150,130,104,0.3)"; ctx.lineWidth = Math.Max(1, r * 0.05);
                    ctx.beginPath(); ctx.arc(mx - r * 0.1, my, r * 0.36, 0, Math.PI * 2); ctx.moveTo(mx + r * 0.22, my - r * 0.1); ctx.lineTo(mx + r * 0.55, my + r * 0.05); ctx.lineTo(mx + r * 0.22, my + r * 0.2); ctx.stroke();
                    continue;
                }
                var nr = (int)c.sciete![i];
                var ms = c.scieteTik != null && i < c.scieteTik.Length ? (sim.tick - c.scieteTik[i]) * (1000.0 / 120) : 1e6;
                var u = clamp(ms / LOT_MS, 0, 1);
                // z karku Cerbera (na ekranie) do medalionu, łukiem w górę, koziołkując
                double x = mx, y = my, obrot = 0, skala = 1;
                if (u < 1)
                {
                    var hx = c.x + c.zwrot * CerberTarasu.GLOWA_DX;
                    var sk = TarasKregu.skala(c.g);
                    double sx = plate.x + cam.toScreenX(hx), sy = plate.y + cam.toScreenY(RysTaras.stopa(sim, hx, c.g) - 4.4 * Zapasy.SKALA_CERBERA * sk * 0.75);
                    var e = u * u * (3 - 2 * u);
                    x = sx + (mx - sx) * e; y = sy + (my - sy) * e - Math.Sin(Math.PI * u) * plate.h * 0.12;
                    obrot = (1 - e) * 6 * c.zwrot; skala = 1.6 - 0.6 * e;
                }
                ctx.save();
                if (u >= 1) { ctx.beginPath(); ctx.arc(mx, my, r * 0.92, 0, Math.PI * 2); ctx.clip(); }
                ctx.translate(x - r * 0.1 * skala, y + r * 0.62 * skala); ctx.rotate(obrot); ctx.scale(-skala, skala);
                RysCerber.rysujScietaGlowe(ctx, nr, r * 4.6, ms, false);
                ctx.restore();
                // przyjście do medalionu: błysk
                if (u >= 1 && ms < LOT_MS + 500)
                {
                    var f = (ms - LOT_MS) / 500;
                    ctx.strokeStyle = Barwa.Rgba(255, 210, 150, 0.8 * (1 - f)); ctx.lineWidth = Math.Max(2, r * 0.12);
                    ctx.beginPath(); ctx.arc(mx, my, r * (1 + 0.5 * f), 0, Math.PI * 2); ctx.stroke();
                }
            }
            // pasek życia bestii z progami łbów — póki żyje i walczy
            if (walka && c.zycie > 0)
            {
                var (x0, y0, r) = medalion(plate, 0); var (x2, _, _) = medalion(plate, 2);
                double bx = x0 - r, by = y0 + r + 7, bw = x2 + r - bx, bh = Math.Max(4, r * 0.18);
                ctx.fillStyle = "rgba(0,0,0,0.65)"; ctx.fillRect(bx, by, bw, bh);
                var v = clamp(c.zycie / CerberTarasu.HP, 0, 1);
                var gr = ctx.createLinearGradient(0, by, 0, by + bh);
                gr.addColorStop(0, "rgb(214,60,40)"); gr.addColorStop(1, "rgb(110,16,12)");
                ctx.fillStyle = gr; ctx.fillRect(bx, by, bw * v, bh);
                ctx.strokeStyle = "rgba(214,188,140,0.7)"; ctx.lineWidth = 1; ctx.strokeRect(bx, by, bw, bh);
                ctx.strokeStyle = "rgba(244,220,170,0.85)";
                ctx.beginPath();
                foreach (var prog in CerberTarasu.PROGI) { if (prog <= 0) continue; var px = bx + bw * prog / CerberTarasu.HP; ctx.moveTo(px, by - 2); ctx.lineTo(px, by + bh + 2); }
                ctx.stroke();
            }
            ctx.restore();
        }

        // ---------------------------------------------------------------- oko

        /// <summary>Oko widać, gdy ktoś z ludu stoi na tarasie, czujność nie opadła albo Cerber goni.</summary>
        static bool okoWidac(Sim sim, CerberNaKregu c)
        {
            if (!c.jest || c.kona > 0 || !CerberTarasu.zywy(sim)) return false;
            if (c.czujnosc > 0.01 || c.goni) return true;
            foreach (var q in sim.creatures) if (!q.dead && q.gl != null && Symulacja.Lud.rolaPostaci(q) != null) return true;
            return false;
        }

        static double okoAlfa;

        static void rysujOko(IPlotno ctx, Sim sim, Plate plate, CerberNaKregu c, double teraz)
        {
            var cel = okoWidac(sim, c) ? 1 : 0;
            okoAlfa += (cel - okoAlfa) * 0.12;
            if (okoAlfa < 0.02) return;
            // otwarcie powieki: czujność; w pogoni — szeroko otwarte i czerwone
            var otw = c.goni || c.faza == "zre" ? 1 : clamp(c.czujnosc, 0, 1);
            var czerwone = otw >= 0.999;
            var ruch = Nastroj.wolnoRuszac();
            var puls = czerwone && ruch ? 0.5 + 0.5 * Math.Sin(teraz * 0.012) : 0;
            double W = Math.Max(64, Math.Min(110, plate.w * 0.06)), H = W * 0.56;
            double cx = plate.x + plate.w / 2, cy = plate.y + 18 + H / 2;
            ctx.save();
            ctx.globalAlpha = okoAlfa;
            if (czerwone) { ctx.shadowColor = Barwa.Rgba(255, 40, 20, 0.6 + 0.4 * puls); ctx.shadowBlur = W * (0.25 + 0.2 * puls); }
            // migdał oka: kontur stały, powieki zamykają się do środka
            void migdal(double k)
            {
                ctx.beginPath();
                ctx.moveTo(cx - W / 2, cy);
                ctx.quadraticCurveTo(cx, cy - H * k, cx + W / 2, cy);
                ctx.quadraticCurveTo(cx, cy + H * k, cx - W / 2, cy);
                ctx.closePath();
            }
            migdal(1);
            ctx.fillStyle = "rgba(12,8,8,0.85)"; ctx.fill(); ctx.shadowBlur = 0;
            ctx.lineWidth = Math.Max(2, W * 0.035);
            ctx.strokeStyle = czerwone ? Barwa.Rgba(255, 70 + 60 * puls, 50, 1) : Barwa.Rgba(214, 188, 140, 0.9);
            ctx.stroke();
            if (otw > 0.03)
            {
                ctx.save();
                migdal(otw);
                ctx.clip();
                // białko przechodzi w krwiste, tęczówka ze żółtej w czerwoną
                var bialko = ctx.createRadialGradient(cx, cy, 1, cx, cy, W * 0.5);
                bialko.addColorStop(0, Barwa.Rgba(236, 210 - 150 * otw, 170 - 130 * otw, 1)); bialko.addColorStop(1, Barwa.Rgba(150, 50 - 30 * otw, 30, 1));
                ctx.fillStyle = bialko; ctx.fillRect(cx - W / 2, cy - H / 2, W, H);
                // tęczówka i pionowa źrenica psa — patrzy w stronę ludu na tarasie
                var patrz = 0.0;
                foreach (var q in sim.creatures) if (!q.dead && q.gl != null) { patrz = Math.Sign(q.x - TarasKregu.jaskiniaX(sim)); break; }
                double ix = cx + patrz * W * 0.12, ir = H * 0.36;
                var tecz = ctx.createRadialGradient(ix, cy, 1, ix, cy, ir);
                tecz.addColorStop(0, czerwone ? "rgb(255,120,60)" : Barwa.Rgba(250, 200 - 80 * otw, 60, 1));
                tecz.addColorStop(1, czerwone ? "rgb(150,10,6)" : Barwa.Rgba(170, 90 - 50 * otw, 20, 1));
                ctx.fillStyle = tecz; ctx.beginPath(); ctx.arc(ix, cy, ir, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "rgba(6,2,2,0.95)";
                ctx.beginPath(); ctx.ellipse(ix, cy, ir * (0.18 + 0.12 * (1 - otw)), ir * 0.85, 0, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "rgba(255,240,220,0.7)"; ctx.beginPath(); ctx.arc(ix - ir * 0.3, cy - ir * 0.35, ir * 0.12, 0, Math.PI * 2); ctx.fill();
                ctx.restore();
                // brzegi powiek
                migdal(otw);
                ctx.strokeStyle = "rgba(10,6,6,0.9)"; ctx.lineWidth = Math.Max(2, W * 0.05); ctx.stroke();
            }
            else
            {
                // zamknięte: kreska z rzęsami
                ctx.strokeStyle = Barwa.Rgba(214, 188, 140, 0.9); ctx.lineWidth = Math.Max(2, W * 0.03);
                ctx.beginPath();
                for (int i = -2; i <= 2; i++) { var px = cx + i * W * 0.14; ctx.moveTo(px, cy + H * 0.04); ctx.lineTo(px + i * W * 0.02, cy + H * 0.2); }
                ctx.stroke();
            }
            // napis pod okiem
            ctx.font = $"italic {Js.Js.S(Math.Max(11, W * 0.15))}px {Ink.SERIF}"; ctx.textAlign = "center"; ctx.textBaseline = "top";
            ctx.fillStyle = czerwone ? Barwa.Rgba(255, 110, 80, 0.95) : "rgba(214,196,160,0.85)";
            var napis = c.faza == "odstraszony" ? "pył w pysk — cofa się" : c.goni ? "Cerber atakuje!" : czerwone ? "Cerber wypada z jaskini!" : otw > 0.03 ? "oko Cerbera się otwiera…" : "Cerber śpi w jaskini";
            ctx.fillText(napis, cx, cy + H / 2 + 6);
            ctx.restore();
        }
    }
}
