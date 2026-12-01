// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”): zakładka z małą książką na dolnej krawędzi
// płyty, nad środkiem księgi. Skórzana jak okładka księgi, ze złotą książeczką i strzałką — w dół (schowaj), w górę
// (pokaż). Przy schowanym panelu leży na dole ekranu. Rysuje ją ekran gry (EkranGry.PanelDolny.cs).
using System;
using Trzewia.Plotna;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class ZakladkaKsiegi
    {
        /// <summary>Szerokość i wysokość zakładki (px logiczne).</summary>
        public const double SZER = 50, WYS = 26;

        /// <summary>Pole zakładki o środku (cx, cy).</summary>
        public static Obszar pole(double cx, double cy) => new Obszar(cx - SZER / 2, cy - WYS / 2, SZER, WYS);

        /// <summary>
        /// Zakładka o środku (cx, cy). `schowany` — panel schowany (strzałka w górę: „pokaż”); `nad` — kursor nad nią
        /// (jaśniej i podpis nad zakładką).
        /// </summary>
        public static void rysuj(IPlotno ctx, double cx, double cy, bool schowany, bool nad, double czas)
        {
            var o = pole(cx, cy);
            ctx.save();
            // cień i skóra okładki
            ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = 6; ctx.shadowOffsetY = 2;
            ctx.beginPath(); ctx.roundRect(o.x, o.y, o.w, o.h, 7);
            var g = ctx.createLinearGradient(0, o.y, 0, o.y + o.h);
            g.addColorStop(0, nad ? "rgba(104,46,28,1)" : "rgba(78,32,20,1)"); g.addColorStop(1, nad ? "rgba(62,24,14,1)" : "rgba(44,16,10,1)");
            ctx.fillStyle = g; ctx.fill();
            ctx.shadowBlur = 0; ctx.shadowOffsetY = 0;
            ctx.strokeStyle = nad ? "rgba(246,214,150,0.95)" : "rgba(204,160,92,0.7)"; ctx.lineWidth = 1.2; ctx.stroke();
            ctx.beginPath(); ctx.roundRect(o.x + 2.5, o.y + 2.5, o.w - 5, o.h - 5, 5);
            ctx.strokeStyle = "rgba(204,160,92,0.25)"; ctx.lineWidth = 0.8; ctx.stroke();

            // mała książka: okładka, grzbiet z lewej, brzeg kart z prawej, krzyżyk na okładce
            double bx = cx - 11, by = cy - 7.5, bw = 13, bh = 15;
            var zloto = nad ? "rgba(255,226,160,1)" : "rgba(226,184,110,0.95)";
            ctx.fillStyle = "rgba(234,219,182,0.9)"; ctx.fillRect(bx + bw - 1, by + 1.5, 2.2, bh - 3);
            ctx.beginPath(); ctx.roundRect(bx, by, bw, bh, 1.5);
            ctx.fillStyle = nad ? "rgba(150,52,34,1)" : "rgba(122,40,26,1)"; ctx.fill();
            ctx.strokeStyle = zloto; ctx.lineWidth = 1; ctx.stroke();
            ctx.beginPath(); ctx.moveTo(bx + 2.5, by); ctx.lineTo(bx + 2.5, by + bh); ctx.stroke();
            ctx.beginPath(); ctx.moveTo(bx + 7.6, by + 3.5); ctx.lineTo(bx + 7.6, by + 10.5); ctx.moveTo(bx + 5.2, by + 5.8); ctx.lineTo(bx + 10, by + 5.8); ctx.stroke();

            // strzałka: w dół — schowaj panel, w górę — pokaż (lekko pulsuje pod kursorem)
            var ruch = nad && Nastroj.wolnoRuszac() ? JsM.Sin(czas * 0.012) * 1.5 : 0;
            double ax = cx + 11, ay = cy + (schowany ? -ruch : ruch), s = 4.5;
            ctx.strokeStyle = zloto; ctx.lineWidth = 1.8; ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.beginPath();
            if (schowany) { ctx.moveTo(ax - s, ay + s * 0.5); ctx.lineTo(ax, ay - s * 0.5); ctx.lineTo(ax + s, ay + s * 0.5); }
            else { ctx.moveTo(ax - s, ay - s * 0.5); ctx.lineTo(ax, ay + s * 0.5); ctx.lineTo(ax + s, ay - s * 0.5); }
            ctx.stroke();

            if (nad)
            {
                // podpis nad zakładką
                var t = schowany ? "pokaż księgę" : "schowaj księgę";
                ctx.font = $"italic 15px {Ink.SERIF}"; ctx.textAlign = "center"; ctx.textBaseline = "alphabetic";
                ctx.lineWidth = 3; ctx.strokeStyle = "rgba(10,7,6,0.85)"; ctx.strokeText(t, cx, o.y - 7);
                ctx.fillStyle = "rgba(240,226,198,0.97)"; ctx.fillText(t, cx, o.y - 7);
            }
            ctx.restore();
        }
    }
}
