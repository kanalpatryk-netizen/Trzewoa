// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”; potem: „ikonka książki ma być okrągła
// i rzeczywiście wyglądać jak książka”): okrągły medalion z otwartą księgą — karty z pismem i czerwonym inicjałem,
// czerwona okładka, grzbiet i czerwona wstążka jak w dużej księdze pod płytą. Na dolnej krawędzi płyty, nad środkiem
// księgi; przy schowanym panelu — sam na dole ekranu, nad płytą. Rysuje go ekran gry (EkranGry.PanelDolny.cs).
using System;
using Trzewia.Plotna;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class ZakladkaKsiegi
    {
        /// <summary>Promień medalionu (px logiczne).</summary>
        public const double R = 23;

        /// <summary>Kwadrat opisany na medalionie o środku (cx, cy).</summary>
        public static Obszar pole(double cx, double cy) => new Obszar(cx - R, cy - R, R * 2, R * 2);

        /// <summary>Czy punkt (x, y) leży na medalionie o środku (cx, cy).</summary>
        public static bool trafia(double cx, double cy, double x, double y) => (x - cx) * (x - cx) + (y - cy) * (y - cy) <= (R + 2) * (R + 2);

        /// <summary>
        /// Medalion o środku (cx, cy). `schowany` — panel schowany (podpis „pokaż księgę”); `nad` — kursor nad nim
        /// (jaśniejszy brzeg, księga lekko się unosi, podpis obok).
        /// </summary>
        public static void rysuj(IPlotno ctx, double cx, double cy, bool schowany, bool nad, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            // --- medalion: ciemny brąz, złoty brzeg (pod kursorem świeci)
            ctx.shadowColor = nad ? "rgba(255,200,110,0.75)" : "rgba(0,0,0,0.75)"; ctx.shadowBlur = nad ? 12 : 7; ctx.shadowOffsetY = nad ? 0 : 2;
            ctx.beginPath(); ctx.arc(0, 0, R, 0, Math.PI * 2);
            var tlo = ctx.createRadialGradient(-R * 0.3, -R * 0.35, 1, 0, 0, R);
            tlo.addColorStop(0, nad ? "rgba(92,48,26,1)" : "rgba(72,36,20,1)"); tlo.addColorStop(1, "rgba(22,10,5,1)");
            ctx.fillStyle = tlo; ctx.fill();
            ctx.shadowBlur = 0; ctx.shadowOffsetY = 0;
            ctx.lineWidth = 2; ctx.strokeStyle = nad ? "rgba(255,222,150,1)" : "rgba(214,170,98,0.9)"; ctx.stroke();
            ctx.beginPath(); ctx.arc(0, 0, R - 4, 0, Math.PI * 2);
            ctx.lineWidth = 0.8; ctx.strokeStyle = "rgba(214,170,98,0.35)"; ctx.stroke();

            // --- otwarta księga (lekko z góry), pod kursorem uniesiona
            var u = R;
            var unies = nad ? (Nastroj.wolnoRuszac() ? -1.5 - 0.6 * JsM.Sin(czas * 0.008) : -1.5) : 0;
            ctx.translate(0, u * 0.06 + unies);
            foreach (var s in new double[] { -1, 1 })
            {
                // okładka pod kartami — czerwona skóra ze złotym brzegiem
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.27); ctx.quadraticCurveTo(s * u * 0.34, -u * 0.47, s * u * 0.74, -u * 0.38);
                ctx.lineTo(s * u * 0.74, u * 0.33); ctx.quadraticCurveTo(s * u * 0.34, u * 0.31, 0, u * 0.43); ctx.closePath();
                ctx.fillStyle = nad ? "rgba(150,40,26,1)" : "rgba(122,32,20,1)"; ctx.fill();
                ctx.lineWidth = 0.9; ctx.strokeStyle = "rgba(226,184,110,0.85)"; ctx.stroke();
                // brzegi kart pod spodem (grubość bloku)
                for (int k = 2; k >= 1; k--)
                {
                    var d = k * u * 0.035;
                    ctx.beginPath();
                    ctx.moveTo(0, -u * 0.3 + d); ctx.quadraticCurveTo(s * u * 0.32, -u * 0.44 + d, s * u * 0.66, -u * 0.36 + d);
                    ctx.lineTo(s * u * 0.66, u * 0.25 + d); ctx.quadraticCurveTo(s * u * 0.32, u * 0.23 + d, 0, u * 0.33 + d); ctx.closePath();
                    ctx.fillStyle = k == 2 ? "rgba(176,150,108,1)" : "rgba(206,184,140,1)"; ctx.fill();
                }
                // karta: pergamin, przy grzbiecie cień
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.3); ctx.quadraticCurveTo(s * u * 0.32, -u * 0.44, s * u * 0.66, -u * 0.36);
                ctx.lineTo(s * u * 0.66, u * 0.25); ctx.quadraticCurveTo(s * u * 0.32, u * 0.23, 0, u * 0.33); ctx.closePath();
                var karta = ctx.createLinearGradient(s * u * 0.66, 0, 0, 0);
                karta.addColorStop(0, "rgba(246,236,206,1)"); karta.addColorStop(0.75, "rgba(232,216,180,1)"); karta.addColorStop(1, "rgba(176,150,108,1)");
                ctx.fillStyle = karta; ctx.fill();
                ctx.lineWidth = 0.6; ctx.strokeStyle = "rgba(90,60,30,0.6)"; ctx.stroke();
                // pismo: kilka wierszy, na lewej karcie czerwony inicjał
                ctx.lineWidth = 0.75; ctx.strokeStyle = "rgba(70,44,24,0.55)";
                for (int w = 0; w < 5; w++)
                {
                    var y = -u * 0.22 + w * u * 0.1;
                    var x0 = s < 0 && w < 2 ? s * u * 0.4 : s * u * 0.56;
                    var x1 = s * u * 0.1;
                    ctx.beginPath(); ctx.moveTo(x0, y - Math.Abs(x0) * 0.05); ctx.lineTo(x1, y - Math.Abs(x1) * 0.12); ctx.stroke();
                }
                if (s < 0) { ctx.fillStyle = "rgba(170,34,22,0.95)"; ctx.fillRect(-u * 0.57, -u * 0.27, u * 0.13, u * 0.16); }
            }
            // grzbiet
            ctx.beginPath(); ctx.moveTo(0, -u * 0.3); ctx.lineTo(0, u * 0.33);
            ctx.lineWidth = 1.1; ctx.strokeStyle = "rgba(70,40,20,0.8)"; ctx.stroke();
            // czerwona wstążka z grzbietu, z wcięciem na końcu
            ctx.beginPath();
            ctx.moveTo(u * 0.01, -u * 0.12); ctx.lineTo(u * 0.07, -u * 0.12);
            ctx.quadraticCurveTo(u * 0.08, u * 0.25, u * 0.14, u * 0.56); ctx.lineTo(u * 0.1, u * 0.5); ctx.lineTo(u * 0.06, u * 0.58);
            ctx.quadraticCurveTo(u * 0.03, u * 0.25, u * 0.01, -u * 0.12); ctx.closePath();
            ctx.fillStyle = "rgba(176,26,20,1)"; ctx.fill();
            ctx.restore();

            if (nad)
            {
                // podpis obok medalionu (nad nim stoi komunikat przy kursorze)
                var t = schowany ? "pokaż księgę" : "schowaj księgę";
                ctx.save();
                ctx.font = $"italic 15px {Ink.SERIF}"; ctx.textAlign = "left"; ctx.textBaseline = "middle";
                ctx.lineWidth = 3; ctx.strokeStyle = "rgba(10,7,6,0.85)"; ctx.strokeText(t, cx + R + 9, cy);
                ctx.fillStyle = "rgba(240,226,198,0.97)"; ctx.fillText(t, cx + R + 9, cy);
                ctx.restore();
            }
        }
    }
}
