// Kopanie bez kostek: kafel napoczęty kilofem (world.kucie, 0..1) traci kawałki — wieloboczne bryły skały albo drobne
// grudy ziemi — od strony, z której się go kuje (od pustki), w głąb. Kawałek, którego kolej już minęła, jest pustką
// rysowaną jak jaskinia; na granicy z tym, co jeszcze stoi, rylec kładzie ciemny kontur świeżego przełomu, a bryły
// tuż przed odpadnięciem mają cienkie rysy. Wzór brył jest stały dla kafla — nie skacze między odbitkami.
// Tylko przy nowym kopaniu (KopanieZiemi.Aktywne): rycina z TS zostaje piksel w piksel taka sama.
using System;
using System.Collections.Generic;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    /// <summary>Bryły, na które pęka kuty kafel, i to, które z nich już odpadły.</summary>
    public static class Odlamki
    {
        /// <summary>Kafel w kuciu, policzony raz na odbitkę: postęp, kierunek ku pustce i siatka ziaren brył.</summary>
        public struct Kafel
        {
            public double p, nx, ny;
            public int tx, ty, G;
            public bool ziemia;
        }

        /// <summary>Stan kucia w chwili zamówienia odbitki — z wątku gry (słownik świata zmienia się co tik).</summary>
        public static Dictionary<int, float>? Zdjecie(World w)
        {
            if (!KopanieZiemi.Aktywne) return null;
            var d = new Dictionary<int, float>(w.kucie.size);
            foreach (var kv in w.kucie)
                if (kv.Value > 0) d[(int)kv.Key] = (float)kv.Value;
            return d;
        }

        static uint los(int a, int b, int c)
        {
            unchecked
            {
                uint h = (uint)(a * 73856093) ^ (uint)(b * 19349663) ^ (uint)(c * 83492791);
                h ^= h >> 13; h *= 0x85ebca6b; h ^= h >> 16; h *= 0xc2b2ae35; h ^= h >> 15;
                return h;
            }
        }
        static double los01(int a, int b, int c) => (los(a, b, c) & 0xffffff) / 16777216.0;

        /// <summary>
        /// Przygotowanie kafla k siatki odbitki (S: twardość kafli, 1 skała, 0 pustka; lw: szerokość siatki) —
        /// pustka obok mówi, skąd się go kuje.
        /// </summary>
        public static Kafel Przygotuj(int tx, int ty, double p, int mat, float[] S, int k, int lw)
        {
            double nx = 0, ny = 0;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if ((dx == 0 && dy == 0) || S[k + dy * lw + dx] >= 0.5) continue;
                    double wg = dx != 0 && dy != 0 ? 0.45 : 1;
                    nx += dx * wg; ny += dy * wg;
                }
            double n = Math.Sqrt(nx * nx + ny * ny);
            if (n > 1e-6) { nx /= n; ny /= n; }
            bool ziemia = KopanieZiemi.ziemia(mat);
            return new Kafel { p = p, nx = nx, ny = ny, tx = tx, ty = ty, G = ziemia ? 4 : 3, ziemia = ziemia };
        }

        /// <summary>Czy bryła pod punktem kafla (fx, fy) już odpadła — dla konturu pustki obok, który ma przy niej zniknąć.</summary>
        public static bool Wykuty(in Kafel k, double fx, double fy)
        {
            int G = k.G;
            int cx0 = (int)(fx * G), cy0 = (int)(fy * G);
            if (cx0 < 0) cx0 = 0; else if (cx0 >= G) cx0 = G - 1;
            if (cy0 < 0) cy0 = 0; else if (cy0 >= G) cy0 = G - 1;
            double d1 = 1e9, o1 = 1;
            for (int cy = cy0 - 1; cy <= cy0 + 1; cy++)
            {
                if (cy < 0 || cy >= G) continue;
                for (int cx = cx0 - 1; cx <= cx0 + 1; cx++)
                {
                    if (cx < 0 || cx >= G) continue;
                    ziarno(k, cx, cy, out var sx, out var sy, out var kol);
                    double ex = fx - sx, ey = fy - sy, d = ex * ex + ey * ey;
                    if (d < d1) { d1 = d; o1 = kol; }
                }
            }
            return o1 < k.p;
        }

        /// <summary>Kute kafle po czterech bokach kafla — kontur pustki przy nich znika tam, gdzie bryła już odpadła.</summary>
        public struct Sasiedzi
        {
            public Kafel l, p, g, d;
            public bool jest, mL, mP, mG, mD;
        }

        /// <summary>Sąsiedzi kafla k siatki odbitki (KU: postęp kucia, S: twardość, R: kafel); k nie leży na brzegu siatki.</summary>
        public static Sasiedzi Wokol(int tx, int ty, float[] KU, float[] S, byte[] R, int k, int lw)
        {
            var s = new Sasiedzi();
            int j = k - 1; if (KU[j] > 0 && S[j] >= 0.5) { s.l = Przygotuj(tx - 1, ty, KU[j], R[j], S, j, lw); s.mL = true; }
            j = k + 1; if (KU[j] > 0 && S[j] >= 0.5) { s.p = Przygotuj(tx + 1, ty, KU[j], R[j], S, j, lw); s.mP = true; }
            j = k - lw; if (KU[j] > 0 && S[j] >= 0.5) { s.g = Przygotuj(tx, ty - 1, KU[j], R[j], S, j, lw); s.mG = true; }
            j = k + lw; if (KU[j] > 0 && S[j] >= 0.5) { s.d = Przygotuj(tx, ty + 1, KU[j], R[j], S, j, lw); s.mD = true; }
            s.jest = s.mL || s.mP || s.mG || s.mD;
            return s;
        }

        /// <summary>Czy piksel (fx, fy) leży przy boku, za którym bryła sąsiada już odpadła (zasięg — w kaflach).</summary>
        public static bool Przerwany(in Sasiedzi s, double fx, double fy, double zasieg)
        {
            if (s.mL && fx < zasieg && Wykuty(s.l, 0.999, fy)) return true;
            if (s.mP && 1 - fx < zasieg && Wykuty(s.p, 0.001, fy)) return true;
            if (s.mG && fy < zasieg && Wykuty(s.g, fx, 0.999)) return true;
            if (s.mD && 1 - fy < zasieg && Wykuty(s.d, fx, 0.001)) return true;
            return false;
        }

        /// <summary>
        /// Skała przy boku, za którym bryła sąsiada już odpadła, dostaje kontur świeżego przełomu (0..1);
        /// hw — półszerokość kreski w pikselach.
        /// </summary>
        public static double Odsloniety(in Sasiedzi s, double fx, double fy, double zoom, double hw)
        {
            double m = hw + 0.5, best = 0, d;
            if (s.mL && (d = fx * zoom) < m && Wykuty(s.l, 0.999, fy) && m - d > best) best = m - d;
            if (s.mP && (d = (1 - fx) * zoom) < m && Wykuty(s.p, 0.001, fy) && m - d > best) best = m - d;
            if (s.mG && (d = fy * zoom) < m && Wykuty(s.g, fx, 0.999) && m - d > best) best = m - d;
            if (s.mD && (d = (1 - fy) * zoom) < m && Wykuty(s.d, fx, 0.001) && m - d > best) best = m - d;
            return best > 1 ? 0.95 : best * 0.95;
        }

        /// <summary>Półszerokość kreski przełomu w pikselach.</summary>
        public static double Kreska(double zoom) => Math.Max(0.8, zoom * 0.045);

        static void ziarno(in Kafel k, int cx, int cy, out double sx, out double sy, out double kolej)
        {
            double g = k.G;
            sx = (cx + 0.18 + 0.64 * los01(k.tx * 7 + cx, k.ty * 5 + cy, 1)) / g;
            sy = (cy + 0.18 + 0.64 * los01(k.tx * 7 + cx, k.ty * 5 + cy, 2)) / g;
            // kolej odpadania: najpierw to, co leży od strony pustki; trochę losu, żeby czoło było poszarpane
            double t = 0.5 - ((sx - 0.5) * k.nx + (sy - 0.5) * k.ny);
            t = t < 0 ? 0 : t > 1 ? 1 : t;
            kolej = t * 0.7 + los01(k.tx * 7 + cx, k.ty * 5 + cy, 3) * 0.3;
        }

        /// <summary>
        /// Piksel kafla (fx, fy w kaflu 0..1): czy jego bryła już odpadła i ile kreski konturu (0..1) dostaje to, co stoi.
        /// </summary>
        public static double Piksel(in Kafel k, double fx, double fy, double zoom, out bool wykuty)
        {
            int G = k.G;
            int cx0 = (int)(fx * G), cy0 = (int)(fy * G);
            if (cx0 < 0) cx0 = 0; else if (cx0 >= G) cx0 = G - 1;
            if (cy0 < 0) cy0 = 0; else if (cy0 >= G) cy0 = G - 1;
            double d1 = 1e9, d2 = 1e9, s1x = 0, s1y = 0, s2x = 0, s2y = 0, o1 = 0, o2 = 0;
            for (int cy = cy0 - 1; cy <= cy0 + 1; cy++)
            {
                if (cy < 0 || cy >= G) continue;
                for (int cx = cx0 - 1; cx <= cx0 + 1; cx++)
                {
                    if (cx < 0 || cx >= G) continue;
                    ziarno(k, cx, cy, out var sx, out var sy, out var kol);
                    double ex = fx - sx, ey = fy - sy, d = ex * ex + ey * ey;
                    if (d < d1) { d2 = d1; s2x = s1x; s2y = s1y; o2 = o1; d1 = d; s1x = sx; s1y = sy; o1 = kol; }
                    else if (d < d2) { d2 = d; s2x = sx; s2y = sy; o2 = kol; }
                }
            }
            double p = k.p;
            // odległość od krawędzi bryły (dwusieczna dwóch ziaren) w kaflach
            double ddx = s2x - s1x, ddy = s2y - s1y;
            double e = d2 < 1e8 ? (d2 - d1) / (2 * Math.Sqrt(ddx * ddx + ddy * ddy) + 1e-9) : 1;
            wykuty = o1 < p;
            if (wykuty) return 0;
            double ePx = e * zoom;
            if (o2 < p)
            {
                // ziemia kruszy się na brzegu w grudki — skała łamie się czysto
                if (k.ziemia)
                {
                    int gx = (int)(fx * 18), gy = (int)(fy * 18);
                    double gr = los01(k.tx * 31 + gx, k.ty * 17 + gy, 9);
                    if (e < 0.07 * gr) { wykuty = true; return 0; }
                }
                double l = Kreska(zoom) + 0.5 - ePx;
                return l <= 0 ? 0 : l > 1 ? 0.95 : l * 0.95;
            }
            // bryła tuż przed odpadnięciem: cienka rysa wzdłuż jej krawędzi
            if (o1 < p + 0.22 || o2 < p + 0.22)
            {
                double l = 0.9 - ePx;
                if (l > 0) return (l > 1 ? 1 : l) * (k.ziemia ? 0.35 : 0.6);
            }
            return 0;
        }
    }
}
