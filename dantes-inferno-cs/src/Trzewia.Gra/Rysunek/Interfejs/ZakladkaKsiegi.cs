// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”; potem: „ikonka książki ma być okrągła
// i rzeczywiście wyglądać jak książka”): okrągły medalion z otwartą księgą — karty z pismem i czerwonym inicjałem,
// czerwona okładka, grzbiet i czerwona wstążka jak w dużej księdze pod płytą. Na dolnej krawędzi płyty, nad środkiem
// księgi; przy schowanym panelu — sam na dole ekranu, na płycie. Rysuje go ekran gry (EkranGry.PanelDolny.cs).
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

        /// <summary>Promień małego medalionu „odwołaj rozkaz” (px logiczne).</summary>
        public const double R_MALY = 16;

        /// <summary>Kwadrat opisany na medalionie o środku (cx, cy) i promieniu r.</summary>
        public static Obszar pole(double cx, double cy, double r) => new Obszar(cx - r, cy - r, r * 2, r * 2);

        /// <summary>Czy punkt (x, y) leży na medalionie o środku (cx, cy) (i promieniu r — domyślnie medalion księgi).</summary>
        public static bool trafia(double cx, double cy, double x, double y, double r = R) => (x - cx) * (x - cx) + (y - cy) * (y - cy) <= (r + 2) * (r + 2);

        /// <summary>
        /// Tarcza medalionu w (0, 0) po przesunięciu: ciemne wnętrze, żelazna obręcz z nitami i brązową linią — jak okucia
        /// księgi (2.12). `nad` — pod kursorem obręcz żarzy się; `wybrany` — stały żar (otwarte menu budowy).
        /// </summary>
        static void tarcza(IPlotno ctx, double r, bool nad, bool wybrany = false)
        {
            var swieci = nad || wybrany;
            ctx.shadowColor = swieci ? "rgba(255,120,48,0.85)" : "rgba(0,0,0,0.8)"; ctx.shadowBlur = swieci ? 13 : 7; ctx.shadowOffsetY = swieci ? 0 : 2;
            ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2);
            var tlo = ctx.createRadialGradient(-r * 0.3, -r * 0.35, 1, 0, 0, r);
            tlo.addColorStop(0, swieci ? "rgba(84,40,24,1)" : "rgba(62,30,20,1)"); tlo.addColorStop(1, "rgba(14,7,5,1)");
            ctx.fillStyle = tlo; ctx.fill();
            ctx.shadowBlur = 0; ctx.shadowOffsetY = 0; ctx.shadowColor = "transparent";
            // żelazna obręcz
            var zel = ctx.createLinearGradient(-r, -r, r, r);
            zel.addColorStop(0, swieci ? "#ffc070" : "#8c847e"); zel.addColorStop(0.5, swieci ? "#c0602a" : "#3c3633"); zel.addColorStop(1, swieci ? "#ffb060" : "#77706b");
            ctx.lineWidth = r > 20 ? 2.6 : 2.1; ctx.strokeStyle = zel; ctx.stroke();
            ctx.beginPath(); ctx.arc(0, 0, r - (r > 20 ? 3.6 : 3), 0, Math.PI * 2);
            ctx.lineWidth = 0.8; ctx.strokeStyle = swieci ? "rgba(255,170,96,0.7)" : "rgba(190,130,72,0.45)"; ctx.stroke();
            if (r > 20)
            {
                foreach (var a in new[] { -Math.PI / 2, 0.0, Math.PI / 2, Math.PI })
                {
                    double nx = JsM.Cos(a) * r, ny = JsM.Sin(a) * r;
                    ctx.fillStyle = swieci ? "#ffd8a0" : "#b4aba4"; ctx.beginPath(); ctx.arc(nx, ny, 1.4, 0, Math.PI * 2); ctx.fill();
                }
            }
        }

        /// <summary>Jasna poświata pod ikoną — płaskie ikony z ciemnym obrysem nie toną w ciemnym brązie tarczy.</summary>
        static void poswiata(IPlotno ctx, double r, double moc)
        {
            var g = ctx.createRadialGradient(0, 0, 1, 0, 0, r * 0.85);
            g.addColorStop(0, Barwa.Rgba(255, 236, 200, 0.34 * moc)); g.addColorStop(1, "rgba(255,236,200,0)");
            ctx.fillStyle = g; ctx.beginPath(); ctx.arc(0, 0, r * 0.85, 0, Math.PI * 2); ctx.fill();
        }

        static IObraz? mlotek;

        /// <summary>
        /// 2.12 (prośba użytkownika, z obrazkiem młotka: „daj tę ikonę obok tej ikony książki i ma to być menu budowy”):
        /// medalion z młotkiem — obrazek użytkownika z dane/grafika/ikony/mlotek.png (gdy go nie ma, młotek z kreski).
        /// `otwarte` — menu budowy otwarte (stały blask).
        /// </summary>
        public static void rysujMlotek(IPlotno ctx, double cx, double cy, bool nad, bool otwarte, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, R, nad, otwarte);
            poswiata(ctx, R, nad || otwarte ? 1 : 0.7);
            var unies = nad ? (Nastroj.wolnoRuszac() ? -1.5 - 0.6 * JsM.Sin(czas * 0.008) : -1.5) : 0;
            if (mlotek == null && Rdzen.Zasoby.Istnieje("grafika/ikony/mlotek.png")) mlotek = Plotno.Wczytaj("grafika/ikony/mlotek.png");
            if (mlotek != null && mlotek.complete)
            {
                var b = R * 1.5;
                ctx.imageSmoothingEnabled = true;
                ctx.drawImage(mlotek, -b / 2, -b / 2 + unies, b, b);
            }
            else
            {
                // zapas: trzonek i obuch z kreski
                ctx.translate(0, unies);
                ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.lineWidth = 2; ctx.strokeStyle = "rgba(43,45,54,1)";
                ctx.fillStyle = "rgba(225,150,109,1)"; ctx.beginPath(); ctx.roundRect(-R * 0.1, -R * 0.2, R * 0.2, R * 0.75, R * 0.08); ctx.fill(); ctx.stroke();
                ctx.fillStyle = "rgba(234,234,250,1)"; ctx.beginPath(); ctx.roundRect(-R * 0.45, -R * 0.55, R * 0.8, R * 0.35, R * 0.08); ctx.fill(); ctx.stroke();
            }
            ctx.restore();
        }

        /// <summary>
        /// 2.12 (prośba użytkownika: „dodaj jeszcze obok ikonkę małą z odwołaniem rozkazu”): mały medalion — chorągiewka
        /// rozkazu „idź tam” na kiju z czerwonym krzyżykiem w kółku, płaska jak młotek obok. `czynny` — ktoś z zaznaczonych
        /// ma rozkaz (inaczej przygaszony).
        /// </summary>
        public static void rysujOdwolaj(IPlotno ctx, double cx, double cy, bool nad, bool czynny)
        {
            var r = R_MALY;
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, r, nad && czynny);
            if (czynny) poswiata(ctx, r, nad ? 1 : 0.7);
            ctx.globalAlpha = czynny ? 1 : 0.35;
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            var obrys = "rgba(43,45,54,1)";
            double k = Math.Max(1.4, r * 0.09);
            // kij i chorągiewka
            ctx.lineWidth = k; ctx.strokeStyle = obrys;
            ctx.beginPath(); ctx.roundRect(-r * 0.42, -r * 0.6, r * 0.14, r * 1.2, r * 0.07);
            ctx.fillStyle = "rgba(225,150,109,1)"; ctx.fill(); ctx.stroke();
            ctx.beginPath(); ctx.moveTo(-r * 0.28, -r * 0.58); ctx.lineTo(r * 0.42, -r * 0.33); ctx.lineTo(-r * 0.28, -r * 0.08); ctx.closePath();
            ctx.fillStyle = "rgba(216,81,62,1)"; ctx.fill(); ctx.stroke();
            // kółko z krzyżykiem — „odwołaj”
            ctx.beginPath(); ctx.arc(r * 0.24, r * 0.28, r * 0.33, 0, Math.PI * 2);
            ctx.fillStyle = "rgba(246,239,226,1)"; ctx.fill(); ctx.stroke();
            ctx.strokeStyle = "rgba(200,64,46,1)"; ctx.lineWidth = k * 1.1;
            double x = r * 0.24, y = r * 0.28, d = r * 0.15;
            ctx.beginPath(); ctx.moveTo(x - d, y - d); ctx.lineTo(x + d, y + d); ctx.moveTo(x + d, y - d); ctx.lineTo(x - d, y + d); ctx.stroke();
            ctx.restore();
        }

        /// <summary>
        /// Medalion o środku (cx, cy). `nad` — kursor nad nim: brzeg świeci, księga lekko się unosi (bez podpisu — napisy
        /// pomocnicze usunięte na prośbę użytkownika).
        /// </summary>
        public static void rysuj(IPlotno ctx, double cx, double cy, bool nad, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            // --- medalion: ciemne wnętrze, żelazna obręcz (pod kursorem żarzy się)
            tarcza(ctx, R, nad);

            // --- otwarta księga (lekko z góry) jak grymuar pod płytą: krwawo-czarna okładka, przypalone karty, żar pod
            // spodem; pod kursorem uniesiona
            var u = R;
            var unies = nad ? (Nastroj.wolnoRuszac() ? -1.5 - 0.6 * JsM.Sin(czas * 0.008) : -1.5) : 0;
            ctx.translate(0, u * 0.06 + unies);
            var zar = ctx.createRadialGradient(0, u * 0.36, 0, 0, u * 0.36, u * 0.78);
            zar.addColorStop(0, nad ? "rgba(255,130,50,0.55)" : "rgba(255,110,40,0.36)"); zar.addColorStop(1, "rgba(255,110,40,0)");
            ctx.fillStyle = zar; ctx.fillRect(-u * 0.8, -u * 0.4, u * 1.6, u * 1.2);
            foreach (var s in new double[] { -1, 1 })
            {
                // okładka pod kartami — krwawo-czarna skóra z brązowym brzegiem
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.27); ctx.quadraticCurveTo(s * u * 0.34, -u * 0.47, s * u * 0.74, -u * 0.38);
                ctx.lineTo(s * u * 0.74, u * 0.33); ctx.quadraticCurveTo(s * u * 0.34, u * 0.31, 0, u * 0.43); ctx.closePath();
                ctx.fillStyle = nad ? "rgba(96,22,14,1)" : "rgba(66,14,9,1)"; ctx.fill();
                ctx.lineWidth = 0.9; ctx.strokeStyle = "rgba(196,134,74,0.85)"; ctx.stroke();
                // brzegi kart pod spodem (grubość bloku)
                for (int k = 2; k >= 1; k--)
                {
                    var d = k * u * 0.035;
                    ctx.beginPath();
                    ctx.moveTo(0, -u * 0.3 + d); ctx.quadraticCurveTo(s * u * 0.32, -u * 0.44 + d, s * u * 0.66, -u * 0.36 + d);
                    ctx.lineTo(s * u * 0.66, u * 0.25 + d); ctx.quadraticCurveTo(s * u * 0.32, u * 0.23 + d, 0, u * 0.33 + d); ctx.closePath();
                    ctx.fillStyle = k == 2 ? "rgba(112,90,64,1)" : "rgba(156,132,98,1)"; ctx.fill();
                }
                // karta: pergamin, przy grzbiecie cień
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.3); ctx.quadraticCurveTo(s * u * 0.32, -u * 0.44, s * u * 0.66, -u * 0.36);
                ctx.lineTo(s * u * 0.66, u * 0.25); ctx.quadraticCurveTo(s * u * 0.32, u * 0.23, 0, u * 0.33); ctx.closePath();
                var karta = ctx.createLinearGradient(s * u * 0.66, 0, 0, 0);
                karta.addColorStop(0, "rgba(222,202,164,1)"); karta.addColorStop(0.75, "rgba(206,184,142,1)"); karta.addColorStop(1, "rgba(128,102,70,1)");
                ctx.fillStyle = karta; ctx.fill();
                ctx.lineWidth = 0.6; ctx.strokeStyle = "rgba(60,30,14,0.75)"; ctx.stroke();
                // zwęglony, tlący się zewnętrzny brzeg karty
                ctx.lineWidth = Math.Max(1, u * 0.07); ctx.strokeStyle = "rgba(30,12,6,0.85)";
                ctx.beginPath(); ctx.moveTo(s * u * 0.66, -u * 0.34); ctx.lineTo(s * u * 0.66, u * 0.24); ctx.stroke();
                ctx.lineWidth = Math.Max(0.6, u * 0.025); ctx.strokeStyle = "rgba(255,130,56,0.75)";
                ctx.beginPath(); ctx.moveTo(s * u * 0.62, -u * 0.32); ctx.lineTo(s * u * 0.62, u * 0.23); ctx.stroke();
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
        }
    }
}
