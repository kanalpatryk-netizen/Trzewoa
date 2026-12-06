// (Krąg ze zmianami, 6.12 — użytkownik: „znacznie dopracuj wygląd planszy, poruszanie się tam ma być wyzwaniem”)
// TEREN TARASU KRĘGU: taras nie jest już równą drogą do trupów. Na lewo i na prawo od szybów (przy szybach — ubity plac)
// leżą na przemian:
//   - GRZĘZAWISKA („bagno”) — tłuste błoto po pas; lud brnie w nim BAGNO_LUD razy wolniej, Cerber BAGNO_CERBER;
//   - RUMOWISKA GŁAZÓW („glazy”) — trzeba się po nich wspinać (GLAZY_LUD), Cerber przechodzi nieco wolniej;
//   - POKOTY CIAŁ („ciala”) — żarłocy leżą na sobie warstwami, trzeba po nich przełazić (CIALA_LUD).
// Teren wynika z ziarna partii (nie zużywa losu symulacji) — po wczytaniu jest ten sam. Wyprawa po trupa liczy czas
// drogi po prawdziwym terenie (czas, poCzasie), tak samo przewidywanie Cerbera. Tylko przy zapasach (Zapasy.Aktywne).
// Rysunek: Rysunek/Krag/TerenKregu.cs.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Odcinek terenu na tarasie: od x0 do x1 (kafle), rodzaj „bagno” | „glazy” | „ciala”, ziarno rysunku.</summary>
    public sealed class OdcinekTerenu
    {
        public double x0, x1, ziarno;
        public string rodzaj = "";
        /// <summary>Głębokość błota albo wysokość rumowiska / pokotu (kafle).</summary>
        public double wys;
    }

    public static class TerenTarasu
    {
        /// <summary>Wyłącznik (testy dawnej, płaskiej drogi).</summary>
        public static bool Wlaczony = true;
        public static bool Aktywny(Sim sim) => Wlaczony && Zapasy.Aktywne(sim);

        /// <summary>Ile razy wolniej idzie lud: w grzęzawisku, po głazach, po ciałach.</summary>
        public const double BAGNO_LUD = 0.38, GLAZY_LUD = 0.5, CIALA_LUD = 0.7;
        /// <summary>Ile razy wolniej idzie Cerber (wielki — brodzi i przestępuje łatwiej niż lud).</summary>
        public const double BAGNO_CERBER = 0.7, GLAZY_CERBER = 0.82, CIALA_CERBER = 0.9;
        /// <summary>Przy szybach (od szybu ze światłem do liny) ubity plac bez przeszkód — tyle kafli zapasu z każdej strony.</summary>
        public const double PLAC = 5;

        sealed class Dane
        {
            public readonly List<OdcinekTerenu> odcinki = new List<OdcinekTerenu>();
            /// <summary>Granice odcinków (rosnąco) i koszt drogi od lewej krawędzi (kafle × 1/mnożnik) — dla ludu i Cerbera.</summary>
            public double[] bx = Array.Empty<double>(), kLud = Array.Empty<double>(), kCer = Array.Empty<double>();
        }

        static readonly ConditionalWeakTable<World, Dane> pamiec = new ConditionalWeakTable<World, Dane>();

        static double hasz(double n)
        {
            var h = unchecked((int)(uint)(long)n * (int)0x9e3779b1);
            h = unchecked((h ^ (int)((uint)h >> 15)) * (int)0x85ebca77);
            h = unchecked((h ^ (int)((uint)h >> 13)) * (int)0xc2b2ae3d);
            return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0;
        }

        static Dane dane(Sim sim) => dane(sim.world);

        static Dane dane(World w)
        {
            if (pamiec.TryGetValue(w, out var d)) return d;
            d = new Dane();
            var z = JS.ToInt32(w.Ziarno) * 131 + 17;
            double placL = Math.Min(w.szybX, w.szybWiadraX) - 2 - PLAC, placP = Math.Max(w.szybX, w.szybWiadraX) + 3 + PLAC;
            double kraniecL = 12, kraniecP = w.w - 20;
            var n = 0;
            // od placu w obie strony: przerwa ubitego błota, przeszkoda, przerwa… — rodzaje na przemian, bez dwóch takich samych z rzędu
            foreach (var strona in new[] { 1, -1 })
            {
                var x = strona > 0 ? placP : placL;
                var poprz = -1;
                for (int i = 0; i < 40; i++)
                {
                    var r = hasz(z + n * 7 + 1);
                    var przerwa = 5 + Math.Floor(hasz(z + n * 7 + 2) * 7);
                    var rodzaj = (int)Math.Floor(r * 3);
                    if (rodzaj == poprz) rodzaj = (rodzaj + 1 + (int)Math.Floor(hasz(z + n * 7 + 3) * 2)) % 3;
                    var szer = rodzaj == 0 ? 4 + Math.Floor(hasz(z + n * 7 + 4) * 5) : rodzaj == 1 ? 3 + Math.Floor(hasz(z + n * 7 + 4) * 3) : 3 + Math.Floor(hasz(z + n * 7 + 4) * 4);
                    double a = strona > 0 ? x + przerwa : x - przerwa - szer, b = a + szer;
                    if (a < kraniecL + 2 || b > kraniecP - 2) break;
                    d.odcinki.Add(new OdcinekTerenu
                    {
                        x0 = a, x1 = b, rodzaj = rodzaj == 0 ? "bagno" : rodzaj == 1 ? "glazy" : "ciala", ziarno = z + n * 31,
                        wys = rodzaj == 0 ? 0.6 + hasz(z + n * 7 + 5) * 0.3 : rodzaj == 1 ? 1.1 + hasz(z + n * 7 + 5) * 0.8 : 0.55 + hasz(z + n * 7 + 5) * 0.3,
                    });
                    poprz = rodzaj; n++;
                    x = strona > 0 ? b : a;
                }
            }
            d.odcinki.Sort((p, q) => p.x0.CompareTo(q.x0));
            // koszt drogi: granice odcinków i skumulowany „czas na kafel” od 0
            var bx = new List<double> { 0 };
            foreach (var o in d.odcinki) { bx.Add(o.x0); bx.Add(o.x1); }
            bx.Add(w.w);
            d.bx = bx.ToArray();
            d.kLud = new double[d.bx.Length]; d.kCer = new double[d.bx.Length];
            for (int i = 1; i < d.bx.Length; i++)
            {
                double s = (d.bx[i - 1] + d.bx[i]) / 2, dl = d.bx[i] - d.bx[i - 1];
                var o = odcinekW(d, s);
                d.kLud[i] = d.kLud[i - 1] + dl / mnoznikOdcinka(o, false);
                d.kCer[i] = d.kCer[i - 1] + dl / mnoznikOdcinka(o, true);
            }
            pamiec.AddOrUpdate(w, d);
            return d;
        }

        static OdcinekTerenu? odcinekW(Dane d, double x)
        {
            foreach (var o in d.odcinki) if (x >= o.x0 && x < o.x1) return o;
            return null;
        }

        static double mnoznikOdcinka(OdcinekTerenu? o, bool cerber) => o == null ? 1
            : o.rodzaj == "bagno" ? (cerber ? BAGNO_CERBER : BAGNO_LUD)
            : o.rodzaj == "glazy" ? (cerber ? GLAZY_CERBER : GLAZY_LUD)
            : (cerber ? CIALA_CERBER : CIALA_LUD);

        /// <summary>
        /// Czy teren tarasu jest w tej grze w ogóle (bez partii — dla rysunku grzbietu: grzęzawiska leżą w nieckach).
        /// Samouczek (spokojny świat) tego nie wie — tam niecki zostają bez błota.
        /// </summary>
        public static bool WGrze => Wlaczony && Zapasy.Wlaczone && ZmianyKregu.Aktywne && Krag.Wlaczony;

        /// <summary>Odcinki terenu świata bez sprawdzania partii (rysunek grzbietu).</summary>
        public static IReadOnlyList<OdcinekTerenu> odcinkiSwiata(World w) => dane(w).odcinki;

        /// <summary>Odcinki terenu (puste, gdy teren nie działa).</summary>
        public static IReadOnlyList<OdcinekTerenu> odcinki(Sim sim) => Aktywny(sim) ? dane(sim).odcinki : (IReadOnlyList<OdcinekTerenu>)Array.Empty<OdcinekTerenu>();

        /// <summary>Odcinek terenu w kolumnie x (null — ubite błoto).</summary>
        public static OdcinekTerenu? gdzie(Sim sim, double x) => Aktywny(sim) ? odcinekW(dane(sim), x) : null;

        /// <summary>Mnożnik szybkości w x: lud albo Cerber (1 — ubite błoto albo teren nie działa).</summary>
        public static double mnoznik(Sim sim, double x, bool cerber = false) => Aktywny(sim) ? mnoznikOdcinka(odcinekW(dane(sim), x), cerber) : 1;

        /// <summary>Koszt drogi od 0 do x (kafle ważone 1/mnożnik).</summary>
        static double koszt(Dane d, double x, bool cerber)
        {
            var k = cerber ? d.kCer : d.kLud;
            var b = d.bx;
            if (x <= b[0]) return x - b[0];
            for (int i = 1; i < b.Length; i++)
            {
                if (x > b[i]) continue;
                return k[i - 1] + (k[i] - k[i - 1]) * (x - b[i - 1]) / Math.Max(1e-9, b[i] - b[i - 1]);
            }
            return k[k.Length - 1] + (x - b[b.Length - 1]);
        }

        /// <summary>Gdzie koszt drogi od 0 wynosi `kk` (odwrotność kosztu).</summary>
        static double zKosztu(Dane d, double kk, bool cerber)
        {
            var k = cerber ? d.kCer : d.kLud;
            var b = d.bx;
            if (kk <= k[0]) return b[0] + (kk - k[0]);
            for (int i = 1; i < k.Length; i++)
            {
                if (kk > k[i]) continue;
                return b[i - 1] + (b[i] - b[i - 1]) * (kk - k[i - 1]) / Math.Max(1e-9, k[i] - k[i - 1]);
            }
            return b[b.Length - 1] + (kk - k[k.Length - 1]);
        }

        /// <summary>Ile tików idzie się z x0 do x1 szybkością v (na ubitym błocie) po tym terenie.</summary>
        public static double czas(Sim sim, double x0, double x1, double v, bool cerber = false)
        {
            if (!Aktywny(sim)) return Math.Abs(x1 - x0) / Math.Max(1e-9, v);
            var d = dane(sim);
            return Math.Abs(koszt(d, x1, cerber) - koszt(d, x0, cerber)) / Math.Max(1e-9, v);
        }

        /// <summary>Gdzie będzie po `t` tikach marszu z x0 ku x1 szybkością v (dalej niż x1 nie zajdzie).</summary>
        public static double poCzasie(Sim sim, double x0, double x1, double v, double t, bool cerber = false)
        {
            var dx = x1 - x0;
            if (Math.Abs(dx) < 1e-9 || t <= 0) return x0;
            if (!Aktywny(sim)) return Math.Abs(dx) <= v * t ? x1 : x0 + Math.Sign(dx) * v * t;
            var d = dane(sim);
            double k0 = koszt(d, x0, cerber), k1 = koszt(d, x1, cerber), kk = Math.Sign(dx) * v * t;
            if (Math.Abs(kk) >= Math.Abs(k1 - k0)) return x1;
            return zKosztu(d, k0 + kk, cerber);
        }

        /// <summary>Profil odcinka od 0 (brzeg) do 1 (środek) — łagodne zbocza, płaski środek.</summary>
        public static double profil(OdcinekTerenu o, double x)
        {
            var szer = o.x1 - o.x0;
            if (x <= o.x0 || x >= o.x1 || szer <= 0) return 0;
            var brzeg = Math.Min(x - o.x0, o.x1 - x);
            var f = Math.Min(1, brzeg / Math.Min(1.4, szer / 2));
            return f * f * (3 - 2 * f);
        }

        /// <summary>O ile kafli w górę stoi tu stopa (głazy, pokot ciał); 0 poza nimi.</summary>
        public static double wysokosc(Sim sim, double x)
        {
            var o = gdzie(sim, x);
            if (o == null || o.rodzaj == "bagno") return 0;
            return o.wys * profil(o, x);
        }

        /// <summary>O ile kafli stopa grzęźnie w błocie (grzęzawisko); 0 poza nim.</summary>
        public static double zanurzenie(Sim sim, double x)
        {
            var o = gdzie(sim, x);
            if (o == null || o.rodzaj != "bagno") return 0;
            return o.wys * profil(o, x);
        }
    }
}
