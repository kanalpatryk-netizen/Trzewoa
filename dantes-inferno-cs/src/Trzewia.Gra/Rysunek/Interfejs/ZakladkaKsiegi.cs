// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”; potem: „ikonka książki ma być okrągła
// i rzeczywiście wyglądać jak książka”): okrągły medalion z otwartą księgą — dwie jasne karty z wierszami pisma na
// czerwonej okładce. Obok młotek (menu budowy) i mały „odwołaj rozkaz”. Wszystkie trzy płaskie jak księga pod nimi
// („książka ma być łatwa w odczycie, prosta, bez dużej ilości specjalnych efektów”): gładkie ciemne kółko z cienką
// ramką, ikona z ciemnym obrysem, bez poświat i żaru. Na górnej krawędzi księgi, nad jej środkiem; przy schowanym panelu
// medalion z księgą — sam na dole ekranu. Rysuje je ekran gry (EkranGry.PanelDolny.cs).
using System;
using Trzewia.Plotna;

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

        /// <summary>Ciemny obrys płaskich ikon (jak u młotka).</summary>
        const string OBRYS = "#2a2023";

        /// <summary>
        /// Tarcza medalionu w (0, 0) po przesunięciu: płaskie ciemne kółko z cienką ramką — jak ramki ról w księdze.
        /// `nad` — pod kursorem jaśniejsze tło i ramka; `wybrany` — złota ramka (otwarte menu budowy).
        /// </summary>
        static void tarcza(IPlotno ctx, double r, bool nad, bool wybrany = false)
        {
            ctx.shadowColor = "rgba(0,0,0,0.55)"; ctx.shadowBlur = 4; ctx.shadowOffsetY = 1.5;
            ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2);
            ctx.fillStyle = nad ? "#4a3626" : "#35261a"; ctx.fill();
            ctx.shadowBlur = 0; ctx.shadowOffsetY = 0; ctx.shadowColor = "transparent";
            ctx.lineWidth = wybrany ? 2.2 : 1.6;
            ctx.strokeStyle = wybrany ? "#e6bc60" : nad ? "#c9a274" : "#7d6148";
            ctx.stroke();
        }

        static IObraz? mlotek;

        /// <summary>
        /// 2.12 (prośba użytkownika, z obrazkiem młotka: „daj tę ikonę obok tej ikony książki i ma to być menu budowy”):
        /// medalion z młotkiem — obrazek użytkownika z dane/grafika/ikony/mlotek.png (gdy go nie ma, młotek z kreski).
        /// `otwarte` — menu budowy otwarte (złota ramka).
        /// </summary>
        public static void rysujMlotek(IPlotno ctx, double cx, double cy, bool nad, bool otwarte, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, R, nad, otwarte);
            if (mlotek == null && Rdzen.Zasoby.Istnieje("grafika/ikony/mlotek.png")) mlotek = Plotno.Wczytaj("grafika/ikony/mlotek.png");
            if (mlotek != null && mlotek.complete)
            {
                var b = R * 1.5;
                ctx.imageSmoothingEnabled = true;
                ctx.drawImage(mlotek, -b / 2, -b / 2, b, b);
            }
            else
            {
                // zapas: trzonek i obuch z kreski
                ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.lineWidth = 2; ctx.strokeStyle = "rgba(43,45,54,1)";
                ctx.fillStyle = "rgba(225,150,109,1)"; ctx.beginPath(); ctx.roundRect(-R * 0.1, -R * 0.2, R * 0.2, R * 0.75, R * 0.08); ctx.fill(); ctx.stroke();
                ctx.fillStyle = "rgba(234,234,250,1)"; ctx.beginPath(); ctx.roundRect(-R * 0.45, -R * 0.55, R * 0.8, R * 0.35, R * 0.08); ctx.fill(); ctx.stroke();
            }
            ctx.restore();
        }

        /// <summary>
        /// (17.12, prośba użytkownika: „dodaj na dole ekranu drzewo ulepszeń”) medalion z drzewem — tuż za młotkiem: pień
        /// i trzy gałęzie z węzłami w barwach gałęzi (obrażenia — krew, chód — zieleń, kopanie — żelazo). `otwarte` — okno
        /// drzewa otwarte (złota ramka); `mozna` — jakiś węzeł da się teraz kupić (węzły na końcach gałęzi lekko się żarzą).
        /// </summary>
        public static void rysujDrzewo(IPlotno ctx, double cx, double cy, bool nad, bool otwarte, bool mozna, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, R, nad, otwarte);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            double k = Math.Max(1.6, R * 0.1);
            // pień z korzeniami
            ctx.strokeStyle = OBRYS; ctx.lineWidth = k * 2.6;
            ctx.beginPath(); ctx.moveTo(0, R * 0.62); ctx.lineTo(0, -R * 0.05); ctx.stroke();
            ctx.strokeStyle = "rgba(150,104,62,1)"; ctx.lineWidth = k * 1.5;
            ctx.beginPath(); ctx.moveTo(0, R * 0.62); ctx.lineTo(0, -R * 0.05);
            ctx.moveTo(0, R * 0.5); ctx.lineTo(-R * 0.24, R * 0.66); ctx.moveTo(0, R * 0.5); ctx.lineTo(R * 0.24, R * 0.66); ctx.stroke();
            // trzy gałęzie
            var galezie = new (double x, double y, string barwa)[] { (-R * 0.5, -R * 0.42, "rgba(206,52,40,1)"), (0, -R * 0.62, "rgba(150,176,70,1)"), (R * 0.5, -R * 0.42, "rgba(176,180,190,1)") };
            foreach (var (x, y, barwa) in galezie)
            {
                ctx.strokeStyle = "rgba(150,104,62,1)"; ctx.lineWidth = k * 1.1;
                ctx.beginPath(); ctx.moveTo(0, -R * 0.02); ctx.quadraticCurveTo(x * 0.35, y * 0.3, x, y); ctx.stroke();
            }
            var zar = mozna && !Nastroj.wolnoRuszac() ? 0.5 + 0.5 * Math.Sin(czas * 0.005) : mozna ? 0.7 : 0;
            foreach (var (x, y, barwa) in galezie)
            {
                if (zar > 0) { ctx.shadowColor = "rgba(255,210,120,0.9)"; ctx.shadowBlur = 4 + 6 * zar; }
                ctx.beginPath(); ctx.arc(x, y, R * 0.17, 0, Math.PI * 2);
                ctx.fillStyle = barwa; ctx.fill(); ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                ctx.lineWidth = k * 0.8; ctx.strokeStyle = OBRYS; ctx.stroke();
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
            ctx.globalAlpha = czynny ? 1 : 0.35;
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            var obrys = OBRYS;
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
        /// (6.12, prośba użytkownika: „daj też komendę — jako kółko na dole na lewo od książki — która nakazuje zdobyć mięso”)
        /// mały medalion „zdobądź mięso”: surowy płat mięsa z kością; w rogu — ile trupów zleconych (`zlecen`), a gdy ktoś jest
        /// na wyprawie po trupa (`wyprawa`), ramka pulsuje czerwienią.
        /// </summary>
        public static void rysujMieso(IPlotno ctx, double cx, double cy, bool nad, double zlecen, bool wyprawa, double czas)
        {
            var r = R_MALY;
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, r, nad);
            if (wyprawa)
            {
                var puls = 0.5 + 0.5 * Math.Sin(czas * 0.006);
                ctx.beginPath(); ctx.arc(0, 0, r + 1.5, 0, Math.PI * 2);
                ctx.strokeStyle = $"rgba(214,72,52,{(0.35 + 0.5 * puls).ToString(System.Globalization.CultureInfo.InvariantCulture)})"; ctx.lineWidth = 2; ctx.stroke();
            }
            Ksiega.ikonaZasobu(ctx, "mieso", 0, r * 0.04, r * 1.35, czas);
            if (zlecen > 0)
            {
                double bx = r * 0.72, by = -r * 0.72, br = Math.Max(6.5, r * 0.42);
                ctx.beginPath(); ctx.arc(bx, by, br, 0, Math.PI * 2);
                ctx.fillStyle = "#b8321f"; ctx.fill();
                ctx.lineWidth = 1.2; ctx.strokeStyle = OBRYS; ctx.stroke();
                ctx.fillStyle = "#f6efe2"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                ctx.font = $"600 {Js.Js.S(Math.Round(br * 1.35))}px {Ink.SERIF}";
                ctx.fillText(Js.Js.S(zlecen), bx, by + 0.5);
            }
            ctx.restore();
        }

        /// <summary>
        /// Medalion o środku (cx, cy) z płaską otwartą księgą: czerwona okładka, dwie jasne karty z trzema wierszami pisma,
        /// grzbiet i krótka wstążka — wszystko z ciemnym obrysem. `nad` — kursor nad nim (jaśniejsza tarcza); bez podpisu
        /// (napisy pomocnicze usunięte na prośbę użytkownika).
        /// </summary>
        public static void rysuj(IPlotno ctx, double cx, double cy, bool nad, double czas)
        {
            ctx.save();
            ctx.translate(cx, cy);
            tarcza(ctx, R, nad);
            var u = R;
            ctx.translate(0, u * 0.04);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            foreach (var s in new double[] { -1, 1 })
            {
                // okładka pod kartami
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.27); ctx.quadraticCurveTo(s * u * 0.34, -u * 0.45, s * u * 0.72, -u * 0.37);
                ctx.lineTo(s * u * 0.72, u * 0.34); ctx.quadraticCurveTo(s * u * 0.34, u * 0.3, 0, u * 0.42); ctx.closePath();
                ctx.fillStyle = "#a3352a"; ctx.fill();
                ctx.lineWidth = 1.4; ctx.strokeStyle = OBRYS; ctx.stroke();
                // karta
                ctx.beginPath();
                ctx.moveTo(0, -u * 0.32); ctx.quadraticCurveTo(s * u * 0.3, -u * 0.46, s * u * 0.62, -u * 0.38);
                ctx.lineTo(s * u * 0.62, u * 0.24); ctx.quadraticCurveTo(s * u * 0.3, u * 0.2, 0, u * 0.32); ctx.closePath();
                ctx.fillStyle = "#eadcbf"; ctx.fill();
                ctx.lineWidth = 1.2; ctx.strokeStyle = OBRYS; ctx.stroke();
                // trzy wiersze pisma
                ctx.lineWidth = 1; ctx.strokeStyle = "rgba(110,84,58,0.8)";
                for (int w = 0; w < 3; w++)
                {
                    var y = -u * 0.17 + w * u * 0.13;
                    ctx.beginPath(); ctx.moveTo(s * u * 0.5, y - u * 0.03); ctx.lineTo(s * u * 0.12, y); ctx.stroke();
                }
            }
            // grzbiet
            ctx.beginPath(); ctx.moveTo(0, -u * 0.32); ctx.lineTo(0, u * 0.34);
            ctx.lineWidth = 1.2; ctx.strokeStyle = OBRYS; ctx.stroke();
            // krótka czerwona wstążka spod grzbietu, z wcięciem na końcu
            ctx.beginPath();
            ctx.moveTo(u * 0.02, u * 0.3); ctx.lineTo(u * 0.12, u * 0.3); ctx.lineTo(u * 0.12, u * 0.6); ctx.lineTo(u * 0.07, u * 0.53); ctx.lineTo(u * 0.02, u * 0.6); ctx.closePath();
            ctx.fillStyle = "#c0392b"; ctx.fill();
            ctx.lineWidth = 1; ctx.strokeStyle = OBRYS; ctx.stroke();
            ctx.restore();
        }
    }
}
