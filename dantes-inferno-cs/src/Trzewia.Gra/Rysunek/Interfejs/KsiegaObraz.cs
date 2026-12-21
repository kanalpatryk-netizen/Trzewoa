// 21.12 — prośba użytkownika, z obrazkiem otwartej księgi: „Zmień aktualny wygląd księgi na tą”. Księga pod płytą jest
// teraz rysunkiem użytkownika: otwarta księga w ciemnoczerwonej oprawie, gładkie beżowe karty z czarnym obrysem
// (dane/grafika/ksiega/ksiega.png — sama księga z pustymi kartami, wycięta z obrazka), na lewej karcie godła ról
// (czarne pierścienie ociekające smołą: kilof, krzyż, miecz — godlo-*.png), na prawej ikony zasobów (złoty krzyż, kropla
// krwi, jabłko, srebrne i złote monety, zielona pięść — *.png). Napisy, liczby i nagłówki rysuje gra.
//
// Obrazek księgi ma proporcje ok. 2 : 1, a miejsce na księgę pod płytą jest szersze (ok. 3 : 1). Księga rozciąga się więc
// tylko w kartach: brzegi okładki z blokiem kart i grzbiet zostają w proporcjach obrazka (pięć pasów).
using System;
using System.Collections.Generic;
using Trzewia.Plotna;

namespace Trzewia.Rysunek
{
    public static class KsiegaObraz
    {
        /// <summary>Rozmiar obrazka księgi (px).</summary>
        public const double W = 1881, H = 935;
        /// <summary>Pasy obrazka (x w px obrazka): do L — lewy brzeg okładki, S0…S1 — grzbiet, od P — prawy brzeg.</summary>
        const double L = 251, S0 = 879, S1 = 999, P = 1646;
        /// <summary>Miejsce na treść kart (px obrazka): lewa i prawa karta, z dala od wygiętych brzegów.</summary>
        const double LX0 = 232, LX1 = 868, PX0 = 1012, PX1 = 1648, KY0 = 84, KY1 = 806;
        /// <summary>Same karty (px obrazka) — do przewracanej kartki i zagiętego rogu.</summary>
        const double KL0 = 196, KP1 = 1684, KG = 46, KD = 848;

        /// <summary>Gdzie leży x obrazka na ekranie, gdy cała księga zajmuje `r`.</summary>
        public static double X(double ax, Obszar r)
        {
            double s = r.h / H, f = (r.w - (L + (S1 - S0) + (W - P)) * s) / ((S0 - L) + (P - S1));
            if (ax <= L) return r.x + ax * s;
            var x = r.x + L * s;
            if (ax <= S0) return x + (ax - L) * f;
            x += (S0 - L) * f;
            if (ax <= S1) return x + (ax - S0) * s;
            x += (S1 - S0) * s;
            if (ax <= P) return x + (ax - S1) * f;
            return x + (P - S1) * f + (ax - P) * s;
        }
        public static double Y(double ay, Obszar r) => r.y + ay * r.h / H;
        static Obszar prostokat(double x0, double y0, double x1, double y1, Obszar r) => new Obszar(X(x0, r), Y(y0, r), X(x1, r) - X(x0, r), Y(y1, r) - Y(y0, r));

        /// <summary>Miejsce na treść lewej / prawej karty.</summary>
        public static Obszar Tresc(Obszar r, bool lewa) => lewa ? prostokat(LX0, KY0, LX1, KY1, r) : prostokat(PX0, KY0, PX1, KY1, r);
        /// <summary>Cała karta (od zewnętrznego brzegu do grzbietu).</summary>
        public static Obszar Karta(Obszar r, bool lewa) => lewa ? prostokat(KL0, KG, (S0 + S1) / 2, KD, r) : prostokat((S0 + S1) / 2, KG, KP1, KD, r);

        static readonly Dictionary<string, IObraz?> obrazy = new Dictionary<string, IObraz?>();
        /// <summary>Obrazek z dane/grafika/ksiega (null — brak pliku albo jeszcze się wczytuje).</summary>
        public static IObraz? Obraz(string nazwa)
        {
            if (!obrazy.TryGetValue(nazwa, out var o))
            {
                var sciezka = $"grafika/ksiega/{nazwa}.png";
                o = Rdzen.Zasoby.Istnieje(sciezka) ? Plotno.Wczytaj(sciezka) : null;
                obrazy[nazwa] = o;
            }
            return o != null && o.complete ? o : null;
        }

        /// <summary>Księga na `r` (pięć pasów: brzegi i grzbiet w proporcjach obrazka, karty rozciągnięte).</summary>
        public static void Rysuj(IPlotno ctx, Obszar r)
        {
            var o = Obraz("ksiega");
            if (o == null) return;
            ctx.save();
            ctx.imageSmoothingEnabled = true; ctx.imageSmoothingQuality = "high";
            double[] granice = { 0, L, S0, S1, P, W };
            for (int i = 0; i < 5; i++)
            {
                double a0 = granice[i], a1 = granice[i + 1], x0 = X(a0, r), x1 = X(a1, r);
                // zakładka 0,6 px — bez jasnych szwów między pasami
                ctx.drawImage(o, a0, 0, a1 - a0, H, x0, r.y, x1 - x0 + (i < 4 ? 0.6 : 0), r.h);
            }
            ctx.restore();
        }

        /// <summary>
        /// Obrazek `nazwa` wyśrodkowany na (cx, cy), wysoki na `wys` (szerokość z proporcji); `alfa` — przezroczystość.
        /// Zwraca szerokość (0 — brak obrazka).
        /// </summary>
        public static double Ikona(IPlotno ctx, string nazwa, double cx, double cy, double wys, double alfa = 1)
        {
            var o = Obraz(nazwa);
            if (o == null) return 0;
            var szer = wys * o.width / o.height;
            ctx.save();
            ctx.imageSmoothingEnabled = true; ctx.imageSmoothingQuality = "high";
            if (alfa < 1) ctx.globalAlpha *= alfa;
            ctx.drawImage(o, cx - szer / 2, cy - wys / 2, szer, wys);
            ctx.restore();
            return szer;
        }
    }
}
