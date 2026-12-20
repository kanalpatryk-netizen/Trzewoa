// (20.12, użytkownik: „postacie przechodzą nad dziurami (ta od światła i ta od liny), jakby tam było podłoże, w efekcie
// czego lewitują”) OTWORY W POSADZCE TARASU W 3D. Przy przednim skraju zieją wyloty dwóch szybów (Symulacja/TarasKregu.cs:
// otwory): szyb ze światłem do sali — w głębi jasno, dzień wpada w dół i bije od niego blask — i szyb kosza z liną: czarna
// studnia pod kozłem. Z trzech stron obramowanie z belek wbitych w błoto; z przodu otwór przechodzi w szyb na przekroju
// (pas błota przy skraju nad nim się urywa). Lud obchodzi otwory za nimi, w głębi, a na linę wchodzi z boku jej otworu.
// Rysunek po terenie tarasu (RysTeren), przed postaciami.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class OtworyTarasu
    {
        const string TUSZ = "rgba(28,18,12,0.92)";
        /// <summary>Pas błota przy przednim skraju sięga tyle kafli pod linię gruntu (RysKrag.rysujGruntKregu) — tu go przerywa szyb.</summary>
        const double PAS_BLOTA = 0.95;

        static double los(double n) => Pieklo.los(n);

        /// <summary>Otwory szybów w posadzce tarasu (po terenie, przed postaciami).</summary>
        public static void rysuj(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            if (!RysTaras.jest(sim)) return;
            var z = cam.zoom;
            if (cam.toScreenY(World.SURFACE_Y - 4) > cam.vh || cam.toScreenY(World.SURFACE_Y + 2) < 0) return;
            var t = Nastroj.wolnoRuszac() ? teraz / 1000 : 0;
            foreach (var o in TarasKregu.otwory(sim))
            {
                if (cam.toScreenX(o.x1 + 1) < 0 || cam.toScreenX(o.x0 - 1) > cam.vw) continue;
                ctx.save();
                ctx.lineJoin = "round"; ctx.lineCap = "round";
                otwor(ctx, sim, cam, o, z, t);
                ctx.restore();
            }
        }

        static (double x, double y) P(Sim sim, Camera cam, double x, double g) => (cam.toScreenX(x), cam.toScreenY(RysTaras.posadzka(sim, x, g)));

        static void otwor(IPlotno ctx, Sim sim, Camera cam, TarasKregu.Otwor o, double z, double t)
        {
            var p00 = P(sim, cam, o.x0, 0); var p10 = P(sim, cam, o.x1, 0);
            var p01 = P(sim, cam, o.x0, o.g1); var p11 = P(sim, cam, o.x1, o.g1);
            var dol = Math.Max(p00.y, p10.y) + z * PAS_BLOTA;
            // wnętrze: tylna ściana szybu widziana z góry — pod obramowaniem w cieniu, niżej (światło: jasno; lina: czerń)
            ctx.beginPath();
            ctx.moveTo(p01.x, p01.y); ctx.lineTo(p11.x, p11.y); ctx.lineTo(p10.x, dol); ctx.lineTo(p00.x, dol); ctx.closePath();
            var g = ctx.createLinearGradient(0, Math.Min(p01.y, p11.y), 0, dol);
            if (o.lina)
            {
                g.addColorStop(0, "rgb(16,11,9)"); g.addColorStop(0.45, "rgb(9,6,5)"); g.addColorStop(1, "rgb(14,9,7)");
            }
            else
            {
                g.addColorStop(0, "rgb(34,25,20)"); g.addColorStop(0.3, "rgb(92,72,56)"); g.addColorStop(0.75, "rgb(170,146,116)"); g.addColorStop(1, "rgb(196,176,148)");
            }
            ctx.fillStyle = g; ctx.fill();
            // faktura ściany szybu: pionowe rysy i warstwy ziemi (w świetle widać je wyraźniej)
            if (z >= 6)
            {
                ctx.save();
                ctx.clip();
                ctx.strokeStyle = o.lina ? "rgba(40,28,20,0.5)" : "rgba(60,42,30,0.42)";
                ctx.lineWidth = Math.Max(1, z * 0.04);
                var szer = o.x1 - o.x0;
                var n = (int)Math.Ceiling(szer * 3);
                for (int i = 0; i < n; i++)
                {
                    var x = o.x0 + (i + 0.3 + los(o.x0 * 13 + i) * 0.4) / n * szer;
                    double sx = cam.toScreenX(x), y0 = cam.toScreenY(RysTaras.posadzka(sim, x, o.g1)) + z * 0.1;
                    var dl = (0.35 + los(o.x0 * 7 + i * 3) * 0.6) * (dol - y0);
                    ctx.beginPath(); ctx.moveTo(sx, y0 + (dol - y0) * los(o.x0 + i * 5) * 0.2); ctx.lineTo(sx + (los(i * 11 + o.x0) - 0.5) * z * 0.15, y0 + dl); ctx.stroke();
                }
                ctx.restore();
            }
            // światło: dzień wpada w szyb i bije od niego blask; w smudze pył
            if (!o.lina)
            {
                ctx.save();
                ctx.globalCompositeOperation = "lighter";
                double cx = (p00.x + p10.x) / 2, cy = (Math.Min(p01.y, p11.y) + dol) / 2 + z * 0.2, r = Math.Max(z, (p10.x - p00.x) * 0.75);
                var bl = ctx.createRadialGradient(cx, cy, 0, cx, cy, r);
                var puls = 0.85 + 0.15 * Math.Sin(t * 0.9);
                bl.addColorStop(0, Barwa.Rgba(255, 228, 186, 0.32 * puls)); bl.addColorStop(1, "rgba(255,220,170,0)");
                ctx.fillStyle = bl; ctx.fillRect(cx - r, cy - r, r * 2, r * 2);
                if (z >= 8)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        var f = ((t * 0.12 + los(i * 7 + 3)) % 1 + 1) % 1;
                        double px = p00.x + (p10.x - p00.x) * (0.15 + 0.7 * los(i * 13 + 1)) + Math.Sin(t + i) * z * 0.08;
                        var py = Math.Min(p01.y, p11.y) + (dol - Math.Min(p01.y, p11.y)) * f;
                        ctx.fillStyle = Barwa.Rgba(255, 240, 210, 0.5 * Math.Sin(f * Math.PI));
                        ctx.beginPath(); ctx.arc(px, py, Math.Max(0.8, z * 0.025), 0, Math.PI * 2); ctx.fill();
                    }
                }
                ctx.restore();
            }
            // krawędź otworu: błoto zwisa nad brzegiem (ciemny pas pod obramowaniem)
            ctx.fillStyle = "rgba(10,7,6,0.55)";
            ctx.beginPath();
            ctx.moveTo(p01.x, p01.y); ctx.lineTo(p11.x, p11.y); ctx.lineTo(p11.x, p11.y + z * 0.22); ctx.lineTo(p01.x, p01.y + z * 0.22); ctx.closePath();
            ctx.fill();
            // obramowanie z belek: z lewej, z tyłu i z prawej (z przodu otwór przechodzi w szyb na przekroju)
            var gr = z * 0.16 * TarasKregu.skala(o.g1);
            belka(ctx, (p00.x, p00.y), (p01.x, p01.y), gr, z, 0.9);
            belka(ctx, (p10.x, p10.y), (p11.x, p11.y), gr, z, 0.9);
            belka(ctx, (p01.x - gr * 0.4, p01.y), (p11.x + gr * 0.4, p11.y), gr, z, 1);
            // przecięte końce belek przy przednim skraju i kołki w narożnikach
            ctx.fillStyle = "rgba(70,48,30,1)"; ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, z * 0.03);
            foreach (var p in new[] { p00, p10 })
            {
                ctx.beginPath(); ctx.rect(p.x - gr * 0.5, p.y - gr * 0.5, gr, gr * 0.9); ctx.fill(); ctx.stroke();
            }
            if (z >= 7)
            {
                ctx.fillStyle = "rgba(40,30,24,1)";
                foreach (var p in new[] { p01, p11 })
                {
                    ctx.beginPath(); ctx.arc(p.x, p.y - gr * 0.1, Math.Max(1, gr * 0.28), 0, Math.PI * 2); ctx.fill();
                }
            }
        }

        /// <summary>Belka obramowania: ciemny obrys, drewno i jaśniejsza krawędź od łuny.</summary>
        static void belka(IPlotno ctx, (double x, double y) a, (double x, double y) b, double grubosc, double z, double jasnosc)
        {
            var g = Math.Max(1.5, grubosc);
            ctx.strokeStyle = TUSZ; ctx.lineWidth = g + Math.Max(1, z * 0.05);
            ctx.beginPath(); ctx.moveTo(a.x, a.y); ctx.lineTo(b.x, b.y); ctx.stroke();
            ctx.strokeStyle = Barwa.Rgba(Math.Min(255, 104 * jasnosc), Math.Min(255, 74 * jasnosc), Math.Min(255, 46 * jasnosc), 1); ctx.lineWidth = g;
            ctx.stroke();
            if (z >= 8)
            {
                ctx.strokeStyle = Barwa.Rgba(Math.Min(255, 150 * jasnosc), Math.Min(255, 112 * jasnosc), Math.Min(255, 74 * jasnosc), 0.6); ctx.lineWidth = Math.Max(0.6, g * 0.3);
                ctx.beginPath(); ctx.moveTo(a.x, a.y - g * 0.22); ctx.lineTo(b.x, b.y - g * 0.22); ctx.stroke();
            }
        }
    }
}
