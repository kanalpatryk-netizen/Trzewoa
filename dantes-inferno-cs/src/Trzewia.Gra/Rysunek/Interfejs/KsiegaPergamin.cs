// (7.12) Prośba użytkownika: „ulepsz wygląd książki. Ma wyglądać realistycznie, na poniszczoną, lekko zwęgloną,
// z pergaminu. Jak najbardziej ma oddawać mroczny kontekst tej gry”. KSIĘGA Z PERGAMINU:
// - oprawa: ciemna, wołowa skóra z porami, przetarciami i osmalonymi brzegami, ślepe tłoczenie, ścieg wokół, żelazne
//   okucia z nitami i rdzą na rogach, głęboka rynna grzbietu;
// - karty: pergamin z plamami, włóknami, zbrązowieniami (foxing), zaciekiem, ledwie widocznym zeskrobanym pismem
//   (palimpsest), zagięciem i zaschniętą krwią; brzegi nadpalone — poszarpane, z ciemnym, nierównym osmaleniem i czarną
//   obwódką, z pęknięciami w głąb; przy grzbiecie brzeg prosty i cień;
// - pod wierzchnimi kartami — stos kart, też osmalonych (widać go tam, gdzie ogień wgryzł się głębiej).
// Pismo na kartach — atrament i czerwień rubryk (paleta niżej), żeby księga była dalej łatwa w odczycie.
// Wszystko z ziarnem stałym (ten sam rozmiar — ten sam obraz) i rysowane raz: okładka z cieniem leży w pamięci w pikselach
// ekranu (Ksiega.okladkaZCieniem), karty jako obrazy.
//
// Strony: wierzchnia prawa karta strony 0 (B) to ta sama kartka, którą widać po przewróceniu z lewej na stronie 1
// (odbita) — przewracana kartka ma więc przez cały obrót te same nadpalone brzegi.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;

namespace Trzewia.Rysunek
{
    public static partial class Ksiega
    {
        // ------------------------------------------------------------------ paleta na pergaminie

        /// <summary>Atrament — pismo na kartach.</summary>
        static readonly (double r, double g, double b) INK = (40, 22, 10);
        /// <summary>Wyblakły atrament — podpisy, pusta rola.</summary>
        static readonly (double r, double g, double b) INK_SLABY = (88, 58, 34);
        /// <summary>Czerwień rubryk — nagłówki kart.</summary>
        static readonly (double r, double g, double b) RUBRYKA = (118, 20, 10);
        /// <summary>Kreski na karcie.</summary>
        static readonly (double r, double g, double b) LINIA_K = (86, 54, 28);
        /// <summary>Złoto na pergaminie (zaznaczenie, „dosyć”) — ciemne, żeby było czytelne.</summary>
        static readonly (double r, double g, double b) ZLOTO_K = (122, 80, 4);
        /// <summary>Krew na pergaminie — ostrzeżenia.</summary>
        static readonly (double r, double g, double b) CZERWIEN_K = (150, 20, 12);
        /// <summary>Barwy liczb zasobów na pergaminie.</summary>
        static readonly Dictionary<string, (double r, double g, double b)> BARWA_NA_KARCIE = new Dictionary<string, (double, double, double)>
        {
            ["wiara"] = (112, 70, 0), ["krew"] = (142, 20, 12), ["jedzenie"] = (110, 48, 14), ["zelazo"] = (44, 52, 68), ["zloto"] = (128, 88, 0), ["oddanie"] = (50, 30, 14),
        };

        /// <summary>Ziarna wierzchnich kart: A — lewa strony 0, B — prawa strony 0 i (odbita) lewa strony 1, C — prawa strony 1.</summary>
        const int ZIARNO_A = 11, ZIARNO_B = 23, ZIARNO_C = 37;
        static (int l, int p) ziarnaStrony(int strona) => strona == 0 ? (ZIARNO_A, ZIARNO_B) : (ZIARNO_B, ZIARNO_C);

        /// <summary>Gładki szum 0…1 wzdłuż `s` (px): trzy oktawy, okres najgrubszej `okres`.</summary>
        static double szum(double s, int ziarno, double okres = 26)
        {
            double v = 0, suma = 0, amp = 1, f = 1 / okres;
            for (int o = 0; o < 3; o++)
            {
                var x = s * f; var i = Math.Floor(x); var t = x - i; t = t * t * (3 - 2 * t);
                double a = los(i * 7919 + ziarno * 104729 + o * 15485863), b = los((i + 1) * 7919 + ziarno * 104729 + o * 15485863);
                v += amp * (a + (b - a) * t); suma += amp; amp *= 0.5; f *= 2.3;
            }
            return Math.Max(0, Math.Min(1, (v / suma - 0.5) * 2 + 0.5));
        }

        // ------------------------------------------------------------------ obrys nadpalonej karty

        static readonly Dictionary<string, (double x, double y)[]> obrysy = new Dictionary<string, (double x, double y)[]>();

        /// <summary>
        /// Obrys karty w układzie prawej karty (grzbiet przy x = 0, karta w × h): górny, prawy i dolny brzeg nadpalony
        /// i poszarpany, przy grzbiecie prosty. `glebia` — jak głęboko wżarł się ogień (1 — wierzchnia karta, mniej — karty
        /// stosu pod spodem). Prawy dolny róg (zagięty róg kartki) prawie nietknięty, prawy górny — mocno zaokrąglony.
        /// </summary>
        static (double x, double y)[] obrysKarty(double w, double h, int ziarno, double glebia)
        {
            var klucz = $"{S(round(w * 4))}x{S(round(h * 4))}:{S(ziarno)}:{S(glebia)}";
            if (obrysy.TryGetValue(klucz, out var gotowy)) return gotowy;
            if (obrysy.Count > 24) obrysy.Clear();
            const double KROK = 2.5;
            double rG = 2 + 8 * glebia, rD = 2.5;
            var baza = new List<(double x, double y, double nx, double ny)>();
            for (double x = 0; x < w - rG; x += KROK) baza.Add((x, 0, 0, 1));
            for (int i = 0; i <= 8; i++) { var a = -Math.PI / 2 + Math.PI / 2 * i / 8; baza.Add((w - rG + rG * Math.Cos(a), rG + rG * Math.Sin(a), -Math.Cos(a), -Math.Sin(a))); }
            for (double y = rG + KROK; y < h - rD; y += KROK) baza.Add((w, y, -1, 0));
            for (int i = 0; i <= 4; i++) { var a = Math.PI / 2 * i / 4; baza.Add((w - rD + rD * Math.Cos(a), h - rD + rD * Math.Sin(a), -Math.Cos(a), -Math.Sin(a))); }
            for (double x = w - rD - KROK; x > 0; x -= KROK) baza.Add((x, h, 0, -1));
            baza.Add((0, h, 0, -1));
            // droga wzdłuż brzegu
            var s = new double[baza.Count];
            for (int i = 1; i < baza.Count; i++) s[i] = s[i - 1] + Math.Sqrt(Math.Pow(baza[i].x - baza[i - 1].x, 2) + Math.Pow(baza[i].y - baza[i - 1].y, 2));
            var obwod = s[s.Length - 1];
            // wyżarte zatoczki
            int ileUgryzien = (int)(obwod / 55);
            var ugryzienia = new (double s, double sz, double gl)[ileUgryzien];
            for (int i = 0; i < ileUgryzien; i++)
                ugryzienia[i] = (los(ziarno * 131 + i * 17 + 1) * obwod, 4 + los(ziarno * 131 + i * 17 + 2) * 12, (1.2 + los(ziarno * 131 + i * 17 + 3) * 3.2) * glebia);
            var wynik = new (double x, double y)[baza.Count];
            for (int i = 0; i < baza.Count; i++)
            {
                var p = baza[i];
                var d = (1.2 + 2.4 * Math.Pow(szum(s[i], ziarno), 1.6) + 0.9 * szum(s[i], ziarno + 5, 6)) * glebia;
                foreach (var u in ugryzienia) { var q = Math.Abs(s[i] - u.s) / u.sz; if (q < 1) d += u.gl * 0.5 * (1 + Math.Cos(Math.PI * q)); }
                // przy grzbiecie ogień słabnie (karty zszyte, brzeg osłonięty)
                var odG = Math.Min(1, p.x / 14); d *= 0.2 + 0.8 * odG * odG * (3 - 2 * odG);
                // zagięty róg kartki — prawie cały
                var odRogu = Math.Sqrt(Math.Pow(w - p.x, 2) + Math.Pow(h - p.y, 2));
                if (odRogu < 28) d *= 0.25 + 0.75 * odRogu / 28;
                d = Math.Min(d, 8.5);
                wynik[i] = (p.x + p.nx * d, p.y + p.ny * d);
            }
            obrysy[klucz] = wynik;
            return wynik;
        }

        /// <summary>Ścieżka obrysu karty postawionej w (x0, y0), szerokiej na w; `lustro` — lewa karta (grzbiet z prawej).</summary>
        static void sciezkaObrysu(IPlotno ctx, (double x, double y)[] o, double x0, double y0, double w, bool lustro)
        {
            ctx.beginPath();
            for (int i = 0; i < o.Length; i++)
            {
                var px = lustro ? x0 + w - o[i].x : x0 + o[i].x;
                if (i == 0) ctx.moveTo(px, y0 + o[i].y); else ctx.lineTo(px, y0 + o[i].y);
            }
            ctx.closePath();
        }

        // ------------------------------------------------------------------ karta pergaminu (obraz)

        static readonly Dictionary<string, IPlotno> kartyPergaminu = new Dictionary<string, IPlotno>();

        /// <summary>
        /// Wierzchnia karta pergaminu w × h (w układzie prawej karty — grzbiet z lewej), rysowana raz: przezroczysta poza
        /// nadpalonym obrysem.
        /// </summary>
        static IPlotno kartaObraz(double w, double h, int ziarno)
        {
            var klucz = $"{S(round(w * 4))}x{S(round(h * 4))}:{S(ziarno)}";
            if (kartyPergaminu.TryGetValue(klucz, out var gotowa)) return gotowa;
            if (kartyPergaminu.Count > 8) { foreach (var p in kartyPergaminu.Values) p.Dispose(); kartyPergaminu.Clear(); }
            const double sk = 2;
            var c = Plotno.Nowe((int)Math.Ceiling(w * sk), (int)Math.Ceiling(h * sk));
            var g = c.getContext("2d");
            g.scale(sk, sk);
            var o = obrysKarty(w, h, ziarno, 1);
            int n = ziarno * 10007;
            double L() => los(n++);
            g.save();
            sciezkaObrysu(g, o, 0, 0, w, false); g.clip();
            // podkład: jaśniejszy środek, ciemniejące, pożółkłe brzegi
            double cx = w * 0.56, cy = h * 0.5, R = Math.Max(w, h) * 0.78;
            var tlo = g.createRadialGradient(cx, cy, 4, cx, cy, R);
            tlo.addColorStop(0, Barwa.Rgba(214, 190, 144)); tlo.addColorStop(0.55, Barwa.Rgba(198, 168, 120)); tlo.addColorStop(1, Barwa.Rgba(154, 116, 70));
            g.fillStyle = tlo; g.fillRect(0, 0, w, h);
            // nierówny odcień skóry: ciemniejsze i jaśniejsze płaty
            for (int i = 0; i < 54; i++)
            {
                double x = L() * w, y = L() * h, r = 8 + L() * 38; var ciemna = L() < 0.62; var a = (ciemna ? 0.06 : 0.06) + L() * (ciemna ? 0.1 : 0.07);
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                if (ciemna) { gr.addColorStop(0, Barwa.Rgba(112, 72, 34, a)); gr.addColorStop(1, Barwa.Rgba(112, 72, 34, 0)); }
                else { gr.addColorStop(0, Barwa.Rgba(238, 220, 182, a)); gr.addColorStop(1, Barwa.Rgba(238, 220, 182, 0)); }
                g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            // palimpsest: ledwie widoczne wiersze zeskrobanego pisma
            g.lineCap = "round";
            for (double y = 14 + L() * 6; y < h - 10; y += 9 + L() * 2)
            {
                var x = 16 + L() * 10;
                while (x < w - 18)
                {
                    var dl = 6 + L() * 22;
                    g.strokeStyle = Barwa.Rgba(80, 50, 26, 0.035 + L() * 0.03); g.lineWidth = 0.7 + L() * 0.6;
                    g.beginPath(); g.moveTo(x, y);
                    for (double xx = x + 2; xx < Math.Min(x + dl, w - 18); xx += 2) g.lineTo(xx, y + (L() - 0.5) * 2.2);
                    g.stroke();
                    x += dl + 3 + L() * 6;
                }
            }
            // włókna
            for (int i = 0; i < 160; i++)
            {
                double x = L() * w, y = L() * h, dl = 3 + L() * 11, a = L() * Math.PI;
                g.strokeStyle = Barwa.Rgba(104, 70, 38, 0.05 + L() * 0.08); g.lineWidth = 0.3 + L() * 0.4;
                g.beginPath(); g.moveTo(x, y);
                g.quadraticCurveTo(x + Math.Cos(a) * dl * 0.5 + (L() - 0.5) * 2.5, y + Math.Sin(a) * dl * 0.5 + (L() - 0.5) * 2.5, x + Math.Cos(a) * dl, y + Math.Sin(a) * dl);
                g.stroke();
            }
            // pory i drobny brud
            for (int i = 0; i < (int)(w * h / 90); i++)
            {
                g.fillStyle = Barwa.Rgba(74, 46, 22, 0.1 + L() * 0.22);
                g.fillRect(L() * w, L() * h, 0.5 + L() * 0.5, 0.5 + L() * 0.5);
            }
            // zbrązowienia (foxing): rdzawe kropki, czasem w gromadkach
            for (int i = 0; i < 26; i++)
            {
                double x = L() * w, y = L() * h; var ile = L() < 0.3 ? 4 : 1;
                for (int j = 0; j < ile; j++)
                {
                    double xx = x + (j > 0 ? (L() - 0.5) * 9 : 0), yy = y + (j > 0 ? (L() - 0.5) * 9 : 0), r = 0.7 + L() * 2.6;
                    var gr = g.createRadialGradient(xx, yy, 0, xx, yy, r);
                    gr.addColorStop(0, Barwa.Rgba(128, 70, 26, 0.3 + L() * 0.2)); gr.addColorStop(1, Barwa.Rgba(128, 70, 26, 0));
                    g.fillStyle = gr; g.fillRect(xx - r, yy - r, r * 2, r * 2);
                }
            }
            // zagięcie: ciemna i jasna kreska obok siebie, przez część karty
            if (L() < 0.75)
            {
                double x1 = w * (0.3 + L() * 0.6), y1 = 0, x2 = w * (0.1 + L() * 0.8), y2 = h;
                var gz = g.createLinearGradient(x1, y1, x2, y2);
                gz.addColorStop(0, Barwa.Rgba(90, 58, 28, 0)); gz.addColorStop(0.3, Barwa.Rgba(90, 58, 28, 0.13)); gz.addColorStop(0.75, Barwa.Rgba(90, 58, 28, 0.08)); gz.addColorStop(1, Barwa.Rgba(90, 58, 28, 0));
                g.strokeStyle = gz; g.lineWidth = 0.8;
                g.beginPath(); g.moveTo(x1, y1); g.lineTo(x2, y2); g.stroke();
                var gj = g.createLinearGradient(x1, y1, x2, y2);
                gj.addColorStop(0, Barwa.Rgba(246, 230, 196, 0)); gj.addColorStop(0.3, Barwa.Rgba(246, 230, 196, 0.2)); gj.addColorStop(0.75, Barwa.Rgba(246, 230, 196, 0.12)); gj.addColorStop(1, Barwa.Rgba(246, 230, 196, 0));
                g.strokeStyle = gj; g.lineWidth = 0.9;
                g.beginPath(); g.moveTo(x1 + 0.9, y1); g.lineTo(x2 + 0.9, y2); g.stroke();
            }
            // zaciek: nierówny pierścień po wodzie (albo winie) przy zewnętrznym brzegu
            {
                double zx = w * (0.62 + L() * 0.34), zy = L() < 0.5 ? h * (0.08 + L() * 0.15) : h * (0.78 + L() * 0.15), zr = 13 + L() * 18;
                g.beginPath();
                for (int i = 0; i <= 48; i++)
                {
                    var a = Math.PI * 2 * i / 48; var r = zr * (0.86 + 0.28 * szum(i * 3.0, ziarno + 77, 22));
                    if (i == 0) g.moveTo(zx + Math.Cos(a) * r, zy + Math.Sin(a) * r); else g.lineTo(zx + Math.Cos(a) * r, zy + Math.Sin(a) * r);
                }
                g.closePath();
                g.fillStyle = Barwa.Rgba(150, 104, 54, 0.07); g.fill();
                g.strokeStyle = Barwa.Rgba(110, 68, 30, 0.24); g.lineWidth = 1.1; g.stroke();
            }
            // zaschnięta krew: krople z ciemniejszą obwódką i drobne bryzgi
            int krople = 1 + (int)(L() * 3);
            for (int i = 0; i < krople; i++)
            {
                double x = w * (0.55 + L() * 0.4), y = 10 + L() * (h - 20), r = 1.4 + L() * 2.2, kier = L() * Math.PI * 2;
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                gr.addColorStop(0, Barwa.Rgba(110, 14, 8, 0.5)); gr.addColorStop(0.75, Barwa.Rgba(84, 8, 4, 0.66)); gr.addColorStop(1, Barwa.Rgba(60, 6, 3, 0.75));
                g.fillStyle = gr; g.beginPath(); g.ellipse(x, y, r, r * (0.85 + L() * 0.2), kier, 0, Math.PI * 2); g.fill();
                int bryzgi = 2 + (int)(L() * 5);
                for (int j = 0; j < bryzgi; j++)
                {
                    var odl = r + 1.5 + L() * 7; var a = kier + (L() - 0.5) * 1.1;
                    g.fillStyle = Barwa.Rgba(76, 8, 4, 0.55 + L() * 0.25);
                    g.beginPath(); g.arc(x + Math.Cos(a) * odl, y + Math.Sin(a) * odl, 0.3 + L() * 0.7, 0, Math.PI * 2); g.fill();
                }
            }
            // na karcie B (prawa strony 0) — krwawy odcisk palca przy zewnętrznym brzegu
            if (ziarno == ZIARNO_B)
            {
                double fx = w - 22, fy = h * 0.3;
                g.save();
                g.translate(fx, fy); g.rotate(-0.5); g.scale(1, 1.35);
                g.lineWidth = 0.55;
                for (double r = 1; r < 7.5; r += 1.15)
                {
                    var a0 = L() * 0.8; var a1 = a0 + Math.PI * 2 - 0.6 - L() * 1.4;
                    g.strokeStyle = Barwa.Rgba(104, 14, 8, 0.32 - r * 0.025);
                    g.beginPath(); g.arc(0, 0, r, a0, a1); g.stroke();
                }
                g.restore();
            }
            // brud od palców przy zewnętrznym dolnym rogu (tu kartkę się chwyta)
            {
                var gb = g.createRadialGradient(w - 8, h - 6, 2, w - 8, h - 6, Math.Min(46, w * 0.25));
                gb.addColorStop(0, Barwa.Rgba(64, 36, 14, 0.3)); gb.addColorStop(0.5, Barwa.Rgba(80, 46, 20, 0.14)); gb.addColorStop(1, Barwa.Rgba(80, 46, 20, 0));
                g.fillStyle = gb; g.fillRect(0, 0, w, h);
            }
            // na karcie A (lewa strony 0) — zaciek krwi spływający z górnego brzegu przy zewnętrznym marginesie
            if (ziarno == ZIARNO_A)
            {
                double x = w - 9, y0 = 3, dl = Math.Min(h * 0.32, 44);
                g.beginPath();
                g.moveTo(x - 1.3, y0);
                g.bezierCurveTo(x - 1.1, y0 + dl * 0.4, x - 0.5, y0 + dl * 0.7, x - 0.6, y0 + dl);
                g.lineTo(x + 0.6, y0 + dl);
                g.bezierCurveTo(x + 0.4, y0 + dl * 0.7, x + 0.9, y0 + dl * 0.4, x + 1.6, y0);
                g.closePath();
                g.fillStyle = Barwa.Rgba(92, 12, 6, 0.62); g.fill();
                g.beginPath(); g.ellipse(x, y0 + dl + 1.2, 1.7, 2.1, 0, 0, Math.PI * 2);
                g.fillStyle = Barwa.Rgba(70, 8, 4, 0.75); g.fill();
                double x2 = x - 5, dl2 = dl * 0.45;
                g.beginPath(); g.moveTo(x2 - 0.8, y0); g.quadraticCurveTo(x2 - 0.3, y0 + dl2 * 0.6, x2, y0 + dl2); g.quadraticCurveTo(x2 + 0.4, y0 + dl2 * 0.6, x2 + 0.9, y0); g.closePath();
                g.fillStyle = Barwa.Rgba(92, 12, 6, 0.5); g.fill();
            }
            // przy grzbiecie cień (karta wpada w rynnę)
            var gu = g.createLinearGradient(0, 0, 30, 0);
            gu.addColorStop(0, Barwa.Rgba(40, 20, 6, 0.62)); gu.addColorStop(0.22, Barwa.Rgba(60, 32, 12, 0.26)); gu.addColorStop(1, Barwa.Rgba(60, 32, 12, 0));
            g.fillStyle = gu; g.fillRect(0, 0, 30, h);
            // osmalenie: nierówny, ciemniejący ku brzegowi pas wzdłuż nadpalonego obrysu
            for (int i = 0; i < o.Length; i += 2)
            {
                var (x, y) = o[i];
                var przyGrzbiecie = Math.Min(1, x / 16);
                if (przyGrzbiecie <= 0.02) continue;
                var k = szum(i * 2.5, ziarno + 9, 30);
                var r = 4 + 11 * k;
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                gr.addColorStop(0, Barwa.Rgba(30, 12, 3, (0.36 + 0.34 * k) * przyGrzbiecie));
                gr.addColorStop(0.35, Barwa.Rgba(80, 38, 10, (0.18 + 0.1 * k) * przyGrzbiecie));
                gr.addColorStop(0.7, Barwa.Rgba(136, 80, 30, 0.09 * przyGrzbiecie));
                gr.addColorStop(1, Barwa.Rgba(150, 100, 50, 0));
                g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            // języki ognia: kilka głębszych, brązowych przypaleń od brzegu (najwięcej przy zewnętrznym górnym rogu)
            for (int i = 0; i < 5; i++)
            {
                var j = i == 0 ? Array.FindIndex(o, q => q.x >= w * 0.93) : (int)(L() * o.Length);
                if (j < 0) continue;
                var (x, y) = o[j];
                if (x < w * 0.3) continue;
                var r = i == 0 ? 26 : 12 + L() * 12;
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                gr.addColorStop(0, Barwa.Rgba(52, 22, 6, 0.4)); gr.addColorStop(0.45, Barwa.Rgba(110, 60, 22, 0.16)); gr.addColorStop(1, Barwa.Rgba(140, 90, 40, 0));
                g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            // pęknięcia w głąb od brzegu
            g.lineJoin = "round";
            for (int i = 0; i < 7; i++)
            {
                var j = (int)(L() * o.Length);
                var (x, y) = o[j];
                if (x < 20) continue;
                double dx = w * 0.5 - x, dy = h * 0.5 - y, dl = Math.Sqrt(dx * dx + dy * dy); dx /= dl; dy /= dl;
                g.strokeStyle = Barwa.Rgba(26, 10, 2, 0.6); g.lineWidth = 0.7;
                g.beginPath(); g.moveTo(x, y);
                for (int k = 0; k < 3; k++)
                {
                    var krok = 1.6 + L() * 2.2;
                    x += dx * krok + (L() - 0.5) * 2.4; y += dy * krok + (L() - 0.5) * 2.4;
                    g.lineTo(x, y);
                }
                g.stroke();
            }
            // sadza przy brzegu
            for (int i = 0; i < o.Length / 2; i++)
            {
                var (x, y) = o[(int)(L() * o.Length)];
                if (x < 14) continue;
                double dx = w * 0.5 - x, dy = h * 0.5 - y, dl = Math.Sqrt(dx * dx + dy * dy), odl = L() * 9;
                g.fillStyle = Barwa.Rgba(20, 9, 3, 0.25 + L() * 0.4);
                g.beginPath(); g.arc(x + dx / dl * odl, y + dy / dl * odl, 0.3 + L() * 0.6, 0, Math.PI * 2); g.fill();
            }
            // zwęglona obwódka (bez brzegu przy grzbiecie)
            int od = 0, @do = o.Length - 1;
            while (od < o.Length - 1 && o[od].x < 10) od++;
            while (@do > 0 && o[@do].x < 10) @do--;
            foreach (var (szer, styl) in new[] { (24.0, Barwa.Rgba(120, 66, 24, 0.1)), (13.0, Barwa.Rgba(96, 48, 16, 0.14)), (6.0, Barwa.Rgba(48, 20, 6, 0.32)), (2.8, Barwa.Rgba(14, 6, 2, 0.92)) })
            {
                g.beginPath();
                for (int i = od; i <= @do; i++) { if (i == od) g.moveTo(o[i].x, o[i].y); else g.lineTo(o[i].x, o[i].y); }
                g.strokeStyle = styl; g.lineWidth = szer; g.stroke();
            }
            // stare światło: delikatna winieta
            var wi = g.createRadialGradient(cx, cy, Math.Min(w, h) * 0.35, cx, cy, R);
            wi.addColorStop(0, Barwa.Rgba(60, 32, 10, 0)); wi.addColorStop(1, Barwa.Rgba(60, 32, 10, 0.26));
            g.fillStyle = wi; g.fillRect(0, 0, w, h);
            g.restore();
            kartyPergaminu[klucz] = c;
            return c;
        }

        /// <summary>Wierzchnia karta `ziarno` na obszarze `r` (lewa — odbita, grzbiet z prawej).</summary>
        static void kartaNaKsiedze(IPlotno ctx, Obszar r, int ziarno, bool lewa)
        {
            var obraz = kartaObraz(r.w, r.h, ziarno);
            ctx.save();
            if (lewa) { ctx.translate(r.x + r.w, r.y); ctx.scale(-1, 1); ctx.drawImage(obraz, 0, 0, r.w, r.h); }
            else ctx.drawImage(obraz, r.x, r.y, r.w, r.h);
            ctx.restore();
        }

        /// <summary>Wierzchnie karty rozkładówki `strona` (bez treści).</summary>
        static void kartyStrony(IPlotno ctx, Obszar k, int strona)
        {
            var (l, p) = ziarnaStrony(strona);
            kartaNaKsiedze(ctx, kartaL(k), l, true);
            kartaNaKsiedze(ctx, kartaP(k), p, false);
        }

        // ------------------------------------------------------------------ oprawa (skóra, okucia, stos kart)

        static readonly Dictionary<string, IPlotno> okladki = new Dictionary<string, IPlotno>();
        static double round(double v) => Math.Floor(v + 0.5);

        /// <summary>
        /// Oprawa ze stosem kart (w × h — karty, `oprawa` — skóra wokół), bez wierzchnich kart (Ksiega.kartyStrony), rysowana
        /// raz na rozmiar.
        /// </summary>
        static IPlotno okladka(double w, double h, double oprawa)
        {
            var klucz = $"{S(round(w))}x{S(round(h))}x{S(oprawa)}";
            if (okladki.TryGetValue(klucz, out var gotowa)) return gotowa;
            if (okladki.Count > 6) { foreach (var p in okladki.Values) p.Dispose(); okladki.Clear(); }
            double sk = 2, W = w + oprawa * 2, H = h + oprawa * 2;
            var c = Plotno.Nowe((int)Math.Ceiling(W * sk), (int)Math.Ceiling(H * sk));
            var g = c.getContext("2d");
            g.scale(sk, sk);
            int n = 50021;
            double L() => los(n++);
            // skóra: ciemna, wołowa, w środku odrobinę jaśniejsza
            zaokraglony(g, 0.5, 0.5, W - 1, H - 1, 8);
            var sk1 = g.createRadialGradient(W / 2, H / 2, 10, W / 2, H / 2, W * 0.6);
            sk1.addColorStop(0, Barwa.Rgba(76, 34, 22)); sk1.addColorStop(0.6, Barwa.Rgba(52, 22, 14)); sk1.addColorStop(1, Barwa.Rgba(30, 12, 8));
            g.fillStyle = sk1; g.fill();
            g.save();
            zaokraglony(g, 0.5, 0.5, W - 1, H - 1, 8); g.clip();
            for (int i = 0; i < 70; i++)
            {
                double x = L() * W, y = L() * H, r = 5 + L() * 26; var ciemna = L() < 0.6; var a = ciemna ? 0.1 + L() * 0.14 : 0.05 + L() * 0.07;
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                if (ciemna) { gr.addColorStop(0, Barwa.Rgba(10, 4, 2, a)); gr.addColorStop(1, Barwa.Rgba(10, 4, 2, 0)); }
                else { gr.addColorStop(0, Barwa.Rgba(124, 66, 42, a)); gr.addColorStop(1, Barwa.Rgba(124, 66, 42, 0)); }
                g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            // pory skóry
            for (int i = 0; i < (int)(W * H / 45); i++)
            {
                var jasny = L() < 0.3;
                g.fillStyle = jasny ? Barwa.Rgba(150, 92, 64, 0.08 + L() * 0.08) : Barwa.Rgba(0, 0, 0, 0.18 + L() * 0.25);
                g.fillRect(L() * W, L() * H, 0.6 + L() * 0.5, 0.6 + L() * 0.5);
            }
            // rysy i przetarcia
            g.lineCap = "round";
            for (int i = 0; i < 46; i++)
            {
                var brzeg = L();
                double x = brzeg < 0.5 ? L() * W : (L() < 0.5 ? L() * 14 : W - L() * 14), y = brzeg < 0.5 ? (L() < 0.5 ? L() * 14 : H - L() * 14) : L() * H;
                double a = L() * Math.PI * 2, dl = 3 + L() * 12;
                g.strokeStyle = Barwa.Rgba(168, 108, 76, 0.08 + L() * 0.14); g.lineWidth = 0.4 + L() * 0.8;
                g.beginPath(); g.moveTo(x, y); g.quadraticCurveTo(x + Math.Cos(a) * dl * 0.5 + (L() - 0.5) * 4, y + Math.Sin(a) * dl * 0.5 + (L() - 0.5) * 4, x + Math.Cos(a) * dl, y + Math.Sin(a) * dl); g.stroke();
            }
            // osmalenia na brzegach okładki
            for (int i = 0; i < 12; i++)
            {
                var t = L(); double x, y;
                if (t < 0.25) { x = L() * W; y = 0; } else if (t < 0.5) { x = L() * W; y = H; } else if (t < 0.75) { x = 0; y = L() * H; } else { x = W; y = L() * H; }
                var r = 10 + L() * 22;
                var gr = g.createRadialGradient(x, y, 0, x, y, r);
                gr.addColorStop(0, Barwa.Rgba(6, 2, 1, 0.7)); gr.addColorStop(0.5, Barwa.Rgba(14, 5, 2, 0.35)); gr.addColorStop(1, Barwa.Rgba(14, 5, 2, 0));
                g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            // wytarte brzegi: jaśniejszy pas przy samym brzegu
            zaokraglony(g, 1.8, 1.8, W - 3.6, H - 3.6, 7);
            g.strokeStyle = Barwa.Rgba(132, 76, 50, 0.32); g.lineWidth = 2; g.stroke();
            // ślepe tłoczenie: wciśnięta linia z jasnym brzegiem
            zaokraglony(g, 4.2, 4.2, W - 8.4, H - 8.4, 6);
            g.strokeStyle = Barwa.Rgba(0, 0, 0, 0.6); g.lineWidth = 1.1; g.stroke();
            zaokraglony(g, 5, 5, W - 10, H - 10, 5.5);
            g.strokeStyle = Barwa.Rgba(140, 86, 58, 0.2); g.lineWidth = 0.7; g.stroke();
            // ścieg
            g.setLineDash(2.6, 2.3);
            zaokraglony(g, 7.6, 7.6, W - 15.2, H - 15.2, 4);
            g.strokeStyle = Barwa.Rgba(0, 0, 0, 0.5); g.lineWidth = 1.4; g.stroke();
            zaokraglony(g, 7.4, 7.4, W - 14.8, H - 14.8, 4);
            g.strokeStyle = Barwa.Rgba(170, 132, 88, 0.55); g.lineWidth = 0.9; g.stroke();
            g.setLineDash();
            g.restore();
            zaokraglony(g, 0.5, 0.5, W - 1, H - 1, 8);
            g.strokeStyle = Barwa.Rgba(6, 2, 1, 0.95); g.lineWidth = 1; g.stroke();
            // okucia na rogach
            foreach (var (sx, sy) in new[] { (1.0, 1.0), (-1.0, 1.0), (1.0, -1.0), (-1.0, -1.0) })
            {
                g.save();
                g.translate(sx > 0 ? 0 : W, sy > 0 ? 0 : H); g.scale(sx, sy);
                okucie(g, n += 97);
                g.restore();
            }
            // rynna grzbietu
            var gx = W / 2;
            var gr2 = g.createLinearGradient(gx - 12, 0, gx + 12, 0);
            gr2.addColorStop(0, Barwa.Rgba(0, 0, 0, 0)); gr2.addColorStop(0.5, Barwa.Rgba(0, 0, 0, 0.8)); gr2.addColorStop(1, Barwa.Rgba(0, 0, 0, 0));
            g.fillStyle = gr2; g.fillRect(gx - 12, oprawa - 3, 24, h + 6);
            // stos kart pod wierzchnimi: dwie warstwy, też nadpalone
            double pw = w / 2 - 1;
            foreach (var lewa in new[] { true, false })
            {
                var x0 = lewa ? oprawa : gx + 1;
                foreach (var (gl, zi, barwa) in new[] { (0.2, 91, Barwa.Rgba(52, 30, 16)), (0.5, 92, Barwa.Rgba(110, 78, 46)) })
                {
                    sciezkaObrysu(g, obrysKarty(pw, h, zi + (lewa ? 100 : 0), gl), x0, oprawa, pw, lewa);
                    g.fillStyle = barwa; g.fill();
                    g.strokeStyle = Barwa.Rgba(14, 6, 2, 0.9); g.lineWidth = 1; g.stroke();
                }
            }
            g.fillStyle = Barwa.Rgba(10, 4, 2); g.fillRect(gx - 1, oprawa, 2, h);
            okladki[klucz] = c;
            return c;
        }

        /// <summary>Żelazne okucie rogu okładki (róg w 0,0, okucie w stronę +x, +y): nity, rdza, wytarta krawędź.</summary>
        static void okucie(IPlotno g, int ziarno)
        {
            int n = ziarno;
            double L() => los(n++);
            const double D = 30;
            g.beginPath();
            g.moveTo(0, D); g.lineTo(0, 8); g.arcTo(0, 0, 8, 0, 8); g.lineTo(D, 0);
            g.quadraticCurveTo(D * 0.42, D * 0.42, 0, D);
            g.closePath();
            var gr = g.createLinearGradient(0, 0, D * 0.6, D * 0.6);
            gr.addColorStop(0, Barwa.Rgba(92, 88, 82)); gr.addColorStop(0.5, Barwa.Rgba(62, 58, 54)); gr.addColorStop(1, Barwa.Rgba(38, 34, 30));
            g.shadowColor = Barwa.Rgba(0, 0, 0, 0.6); g.shadowBlur = 2.5; g.shadowOffsetX = 0.8; g.shadowOffsetY = 0.8;
            g.fillStyle = gr; g.fill();
            g.shadowColor = Barwa.Rgba(0, 0, 0, 0); g.shadowBlur = 0; g.shadowOffsetX = 0; g.shadowOffsetY = 0;
            g.save(); g.clip();
            for (int i = 0; i < 9; i++)
            {
                double x = L() * D * 0.7, y = L() * D * 0.7, r = 1.5 + L() * 5;
                var rd = g.createRadialGradient(x, y, 0, x, y, r);
                rd.addColorStop(0, Barwa.Rgba(132, 58, 18, 0.5 + L() * 0.3)); rd.addColorStop(1, Barwa.Rgba(110, 48, 16, 0));
                g.fillStyle = rd; g.fillRect(x - r, y - r, r * 2, r * 2);
            }
            for (int i = 0; i < 40; i++)
            {
                g.fillStyle = L() < 0.5 ? Barwa.Rgba(20, 16, 14, 0.5) : Barwa.Rgba(150, 140, 128, 0.25);
                g.fillRect(L() * D * 0.7, L() * D * 0.7, 0.6, 0.6);
            }
            g.restore();
            g.strokeStyle = Barwa.Rgba(10, 8, 6, 0.9); g.lineWidth = 1; g.stroke();
            // wytarta, jaśniejsza krawędź okucia
            g.beginPath(); g.moveTo(D - 1, 0.8); g.quadraticCurveTo(D * 0.42 - 0.6, D * 0.42 - 0.6, 0.8, D - 1);
            g.strokeStyle = Barwa.Rgba(188, 178, 164, 0.28); g.lineWidth = 0.7; g.stroke();
            // nity
            foreach (var (x, y) in new[] { (5.5, 5.5), (16.0, 4.6), (4.6, 16.0) })
            {
                g.beginPath(); g.arc(x + 0.5, y + 0.6, 2.1, 0, Math.PI * 2); g.fillStyle = Barwa.Rgba(0, 0, 0, 0.55); g.fill();
                var nr = g.createRadialGradient(x - 0.6, y - 0.6, 0.2, x, y, 1.9);
                nr.addColorStop(0, Barwa.Rgba(190, 180, 166)); nr.addColorStop(0.5, Barwa.Rgba(110, 102, 94)); nr.addColorStop(1, Barwa.Rgba(46, 42, 38));
                g.beginPath(); g.arc(x, y, 1.8, 0, Math.PI * 2); g.fillStyle = nr; g.fill();
            }
        }
    }
}
