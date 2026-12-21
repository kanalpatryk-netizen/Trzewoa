// Port: alpha-1/src/render/przyciski.ts — nacięcia przy dolnej krawędzi płyty (pauza, zapiski, atlas, klucz, kamera,
// zapis; tempo w trybie deweloperskim) i układ dołu ekranu na komputerze (Alpha 1): księga pod płytą, atlas z jej lewej
// strony, „Budowa” i „odwołaj” z prawej, rząd okrągłych przycisków przy prawej krawędzi. Bez układów telefonu.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using static Trzewia.Nastawy.NastawyBarwy;

namespace Trzewia.Rysunek
{
    /// <summary>'pauza' | 'wolniej' | 'szybciej' | 'zapiski' | 'atlas' | 'legenda' | 'kamera' | 'zapis'</summary>
    public sealed class Przycisk
    {
        public string akcja = "";
        public double x, y, r;

    }

    /// <summary>Dół ekranu na komputerze (Alpha 1): księga pod płytą i wszystko wokół niej.</summary>
    public sealed class UkladDolu
    {
        public Obszar ksiega;
        /// <summary>Grubość okładki wokół kart.</summary>
        public double oprawa;
        /// <summary>Okrągły przycisk atlasu z lewej strony księgi.</summary>
        public (double x, double y, double r) atlas;
        /// <summary>Płyta „Budowa” i pod nią „odwołaj rozkaz”, z prawej strony księgi.</summary>
        public Obszar buduj, odwolaj;
        /// <summary>Rząd okrągłych przycisków przy prawej krawędzi.</summary>
        public (double x, double y, double r, double odstep) przyciski;
    }

    /// <summary>Miejsce na zasób w księdze: ikona (środek x, linia pisma y), rozmiar ikony, pismo i szerokość wiersza.</summary>
    public struct MiejsceZasobu
    {
        public double x, y, s, pismo, szer;
        /// <summary>(21.12) Nazwa i liczba z lewej strony ikony, dosunięte do niej (prawa kolumna zasobów).</summary>
        public bool tekstZLewej;
        /// <summary>Ikona z tekstem obok — do dymków i podświetleń.</summary>
        public Obszar obszar => tekstZLewej ? new Obszar(x - s / 2 - Math.Max(6, s * 0.3) - szer, y - s / 2, szer + Math.Max(6, s * 0.3) + s, s) : new Obszar(x - s / 2, y - s / 2, s + Math.Max(6, s * 0.3) + szer, s);
    }

    /// <summary>Rozkład kart księgi: lewa — „Twój lud” (trzy medaliony), prawa — „Zasoby”.</summary>
    public sealed class UkladKsiegi
    {
        public Obszar lewa, prawa;
        public double naglowek;
        public (string rola, double x, double y, double rx, double ry)[] medaliony = null!;
        /// <summary>'wiara' | 'krew' | 'jedzenie' | 'zelazo' | 'zloto' | 'oddanie'</summary>
        public Dictionary<string, MiejsceZasobu> zasoby = null!;
    }

    public static class Przyciski
    {
        /// <summary>Mnożnik czasu do podpisu: ¼, ½, 2, 10…</summary>
        public static string mnoznikNapis(double m) => m == 0.25 ? "¼" : m == 0.5 ? "½" : Js.Js.S(m);

        /// <summary>
        /// Pas pod płytą: rząd przycisków przy prawej krawędzi, przed nim „Budowa” i „odwołaj”, księga pośrodku
        /// (szeroka najwyżej na 680 px i nie wchodzi na sąsiadów), atlas z jej lewej strony.
        /// </summary>
        /// <summary>
        /// Oprawa (etap 2, flaga VisualConfig.ZwinietaKsiega, domyślnie wyłączona): w walce z bossem księga zwinięta do
        /// wąskiego paska z najważniejszymi zasobami — pas pod płytą niski, płyta wyższa. Ustawia ekran gry (i woła rozmiar).
        /// </summary>
        public static bool KsiegaZwinieta;
        /// <summary>Wysokość pasa pod płytą przy zwiniętej księdze (px).</summary>
        public const double DOL_ZWINIETEJ = 104;

        public static UkladDolu ukladDolu(Plate p, double vh, int ilePrzyciskow = 3)
        {
            var zw = KsiegaZwinieta;
            // (2.12: płyta sięga do dołu ekranu — księga leży w pasie u dołu, tam gdzie dawniej był pas pod płytą)
            double prawa = p.x + p.w + p.right, dolPlyty = vh - Plyta.pasDolu(vh), oprawa = 12;
            double gora = dolPlyty + 14 + oprawa, wys = Math.Max(zw ? 44 : 90, vh - 10 - oprawa - gora);
            double r = zw ? Math.Max(16, Math.Min(21, wys * 0.36)) : Math.Max(19, Math.Min(25, wys * 0.13)), odstep = r * 2.35, margR = Math.Max(8, r * 0.4);
            double szerRzedu = (ilePrzyciskow - 1) * odstep + r * 2 + margR * 2, xRzedu = prawa - 14 - szerRzedu, srodek = gora + wys / 2;
            double rAtlasu = r * 1.2, zajmujeAtlas = rAtlasu * 2 + 18 + oprawa;
            // zwinięta: „Budowa” i „odwołaj” obok siebie (nie jedno pod drugim) — szersze miejsce na oba
            double szerBudowy = Math.Max(118, Math.Min(168, prawa * 0.12)) * (zw ? 1.7 : 1), zajmujeBudowa = oprawa + 18 + szerBudowy;
            double lewo = 14, prawoKsiegi = xRzedu - 16;
            var szer = Math.Min(Math.Min(zw ? 620 : wys * 3.2, prawa * 0.46), 680);
            szer = Math.Max(200, Math.Min(szer, prawoKsiegi - lewo - zajmujeAtlas - zajmujeBudowa));
            var x = Math.Max(lewo + zajmujeAtlas, Math.Min(prawa / 2 - szer / 2, prawoKsiegi - zajmujeBudowa - szer));
            var xBudowy = x + szer + oprawa + 18;
            double hBudowy = Math.Min(wys * 0.56, 92), hOdwolaj = Math.Max(30, Math.Min(40, wys * 0.21)), przerwa = 10;
            var yBudowy = srodek - (hBudowy + przerwa + hOdwolaj) / 2;
            if (zw)
            {
                var hz = Math.Min(wys - 4, 44);
                return new UkladDolu
                {
                    ksiega = new Obszar(x, gora, szer, wys), oprawa = oprawa,
                    atlas = (x - oprawa - 16 - rAtlasu, srodek, rAtlasu),
                    buduj = new Obszar(xBudowy, srodek - hz / 2, szerBudowy * 0.55, hz),
                    odwolaj = new Obszar(xBudowy + szerBudowy * 0.58, srodek - hz / 2, szerBudowy * 0.42, hz),
                    przyciski = (xRzedu + margR + r, srodek, r, odstep),
                };
            }
            return new UkladDolu
            {
                ksiega = new Obszar(x, gora, szer, wys), oprawa = oprawa,
                atlas = (x - oprawa - 16 - rAtlasu, srodek, rAtlasu),
                buduj = new Obszar(xBudowy, yBudowy, szerBudowy, hBudowy),
                odwolaj = new Obszar(xBudowy, yBudowy + hBudowy + przerwa, szerBudowy, hOdwolaj),
                przyciski = (xRzedu + margR + r, srodek, r, odstep),
            };
        }

        /// <summary>Cała księga na ekranie — z oprawą (21.12: tu leży obrazek księgi, KsiegaObraz).</summary>
        public static Obszar obszarKsiegi(UkladDolu u) => new Obszar(u.ksiega.x - u.oprawa, u.ksiega.y - u.oprawa, u.ksiega.w + u.oprawa * 2, u.ksiega.h + u.oprawa * 2);

        /// <summary>
        /// Rozkład kart księgi. 21.12 (księga z obrazka użytkownika — KsiegaObraz): treść leży na kartach obrazka. Lewa
        /// karta — nagłówek i trzy godła ról po skosie, jak na obrazku: grabarze nisko z lewej, mnisi w środku, rycerze
        /// wysoko z prawej, pod każdym nazwa. Prawa — zasoby w trzech wierszach i dwóch kolumnach: w lewej ikona, obok
        /// nazwa i liczba; w prawej odwrotnie — nazwa i liczba dosunięte do ikony przy brzegu karty (x, y — środek ikony,
        /// s — rozmiar, pismo — rozmiar liczby, szer — miejsce na tekst obok ikony).
        /// </summary>
        public static UkladKsiegi ukladKsiegi(UkladDolu u)
        {
            var r = obszarKsiegi(u);
            var lewa = KsiegaObraz.Tresc(r, true);
            var prawa = KsiegaObraz.Tresc(r, false);
            var naglowek = Math.Max(13, Math.Min(22, lewa.h * 0.14));
            // lewa karta: godła po skosie (wysokość godła z proporcji obrazka: 192 × 253)
            double podpis = Math.Max(12, naglowek * 0.72) * 1.15;
            double wysG = Math.Max(30, Math.Min(lewa.h - podpis - 2, Math.Min(lewa.h * 0.52, lewa.w * 0.3 * 253 / 192)));
            double ry = wysG / 2, rx = ry * 192 / 253, calosc = wysG + podpis;
            double yNisko = lewa.y + lewa.h - calosc + ry, yWysoko = lewa.y + ry;
            var medaliony = new (string rola, double x, double y, double rx, double ry)[]
            {
                ("robotnik", lewa.x + lewa.w * 0.17, yNisko, rx, ry),
                ("pobozny", lewa.x + lewa.w * 0.5, (yNisko + yWysoko) / 2, rx, ry),
                ("rycerz", lewa.x + lewa.w * 0.84, yWysoko, rx, ry),
            };
            // prawa karta: wiara, krew, jedzenie w lewej kolumnie, żelazo, złoto, oddanie w prawej
            double y0 = prawa.y + naglowek * 1.45, wiersz = (prawa.y + prawa.h - y0) / 3;
            double s = Math.Max(18, Math.Min(40, wiersz * 0.8));
            double pismo = Math.Max(14, Math.Min(24, wiersz * 0.42));
            double yW(int i) => y0 + wiersz * (i + 0.5);
            double odstep = Math.Max(6, s * 0.3), polowa = prawa.w / 2;
            MiejsceZasobu lewy(int i) => new MiejsceZasobu { x = prawa.x + s / 2, y = yW(i), s = s, pismo = pismo, szer = polowa - s - odstep - 6 };
            MiejsceZasobu prawy(int i) => new MiejsceZasobu { x = prawa.x + prawa.w - s / 2, y = yW(i), s = s, pismo = pismo, szer = polowa - s - odstep - 6, tekstZLewej = true };
            var zasoby = new Dictionary<string, MiejsceZasobu>
            {
                ["wiara"] = lewy(0), ["krew"] = lewy(1), ["jedzenie"] = lewy(2),
                ["zelazo"] = prawy(0), ["zloto"] = prawy(1), ["oddanie"] = prawy(2),
            };
            return new UkladKsiegi { lewa = lewa, prawa = prawa, naglowek = naglowek, medaliony = medaliony, zasoby = zasoby };
        }

        public static Przycisk? przyciskPod(List<Przycisk> lista, double x, double y)
        {
            foreach (var b in lista)
            {
                double dx = b.x - x, dy = b.y - y;
                if (Math.Sqrt(dx * dx + dy * dy) <= Math.Max(22, b.r)) return b;
            }
            return null;
        }
    }
}
