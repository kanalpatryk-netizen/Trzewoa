// Port: alpha-1/src/render/ksiega.ts — księga pod płytą (Alpha 1): lewa karta — lud (trzy role), prawa — zasoby, przy
// jedzeniu pieczęć „+” (Nakarm). Zwraca pola do kliknięcia.
//
// 2.12 (prośba użytkownika: „zmień i ulepsz dużo bardziej w klimacie gry wygląd tej głównej książki i informacji na niej,
// wszystko łącznie z ikonkami zmodernizuj”): księga to teraz piekielny grymuar.
// - Oprawa z poczerniałej, krwawej skóry (ziarno, spękania), żelazne okucia-szpony na rogach z nitami, żarzący się brzeg
//   i poświata żaru od dołu, jakby księga leżała nad ogniem; z grzbietu zwisają dwie wstążki — krwawa i czarna.
// - Karty z ciemnego welinu: zwęglone, tlące się brzegi, plamy i krople krwi, w tle kręgi leja piekła (lewa) i ślady rytu
//   (prawa), szwy w grzbiecie.
// - „Twoi potępieni”: trzy gotyckie nisze — postać roli na tle piekielnego ognia, iskry lecą w górę; pusta rola — zimny
//   popiół i pęknięcia. Lakowa pieczęć z liczbą, pod niszą kropka na każdego (zaznaczony — złota, ranny — czerwona), nazwa
//   kapitalikami; zaznaczona rola i nisza pod kursorem świecą.
// - „Zasoby”: każdy zasób w żelaznym gnieździe z poświatą swojej barwy, nowe ikony (krzyż w aureoli, kropla krwi
//   napełniona do poziomu, udziec, sztabka, samorodek, złożone dłonie napełnione oddaniem), podpis kapitalikami i duża
//   liczba; pod krwią pasek do pełna z kreską progu rytuału. Pieczęć „Nakarm” — lak przy gnieździe jedzenia.
// - Dymki: ciemne tabliczki z brązową obwódką i żarem u góry.
// Oprawa i karty rysują się raz na rozmiar i leżą w pamięci; co klatkę — tylko nisze, gniazda, liczby i drobny żar.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyGora;
using static Trzewia.Nastawy.NastawyOltarz;
using static Trzewia.Nastawy.NastawyRytual;
using static Trzewia.Nastawy.NastawyKruszce;
using static Trzewia.Nastawy.NastawyWygladNastroj;
using SLud = Trzewia.Symulacja.Lud;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Pole księgi do kliknięcia: 'rola' (nisza) albo 'nakarm' (pieczęć).</summary>
    public sealed class PoleKsiegi { public string akcja = ""; public string? rola; public double x, y, w, h; }

    public static class Ksiega
    {
        // ------------------------------------------------------------------ paleta piekielnego grymuaru

        /// <summary>Atrament (sepia) — pismo odręczne (`pismo`).</summary>
        public static readonly (double r, double g, double b) ATRAMENT = (44, 28, 16);
        /// <summary>Kość — jasne pismo na ciemnych kartach.</summary>
        static readonly (double r, double g, double b) KOSC = (236, 222, 192);
        /// <summary>Popiół — przygaszone podpisy i puste role.</summary>
        static readonly (double r, double g, double b) POPIOL = (166, 146, 120);
        /// <summary>Żar — poświaty, iskry, tlące się brzegi.</summary>
        static readonly (double r, double g, double b) ZAR = (255, 128, 52);
        /// <summary>Złoto zaznaczenia.</summary>
        static readonly (double r, double g, double b) ZLOCIEN = (244, 200, 110);
        /// <summary>Krew — inicjały i pieczęcie; jasna — ostrzeżenia na ciemnym tle.</summary>
        static readonly (double r, double g, double b) CZERWIEN = (150, 26, 16);
        static readonly (double r, double g, double b) CZERWIEN_JASNA = (255, 108, 86);
        /// <summary>Barwy liczb zasobów (jasne — na ciemnej karcie).</summary>
        static readonly Dictionary<string, (double r, double g, double b)> BARWA_ZASOBU = new Dictionary<string, (double, double, double)>
        {
            ["wiara"] = (252, 214, 122), ["krew"] = (255, 98, 76), ["jedzenie"] = (238, 172, 102), ["zelazo"] = (200, 212, 230), ["zloto"] = (255, 214, 98), ["oddanie"] = (248, 224, 166),
        };
        /// <summary>Poświata w gnieździe zasobu (nasycona, ciemniejsza).</summary>
        static readonly Dictionary<string, (double r, double g, double b)> POSWIATA_ZASOBU = new Dictionary<string, (double, double, double)>
        {
            ["wiara"] = (255, 190, 80), ["krew"] = (214, 26, 16), ["jedzenie"] = (214, 104, 36), ["zelazo"] = (110, 146, 200), ["zloto"] = (255, 184, 50), ["oddanie"] = (255, 210, 130),
        };
        public static Styl rgbA((double r, double g, double b) k, double a) => Barwa.Rgba(k.r, k.g, k.b, a);
        static string S(double v) => Js.Js.S(v);

        /// <summary>Powtarzalny „los” 0..1 z liczby.</summary>
        public static double los(double n)
        {
            unchecked
            {
                int x = (Js.Js.ToInt32(n) ^ (int)0x9e3779b9) * (int)0x85ebca6b;
                x = (x ^ (int)((uint)x >> 13)) * (int)0xc2b2ae35;
                return (uint)(x ^ (int)((uint)x >> 16)) / 4294967296.0;
            }
        }
        static int hashTekstu(string t)
        {
            int h = 7;
            unchecked { for (int i = 0; i < t.Length; i++) h = h * 31 + t[i]; }
            return h;
        }

        // ------------------------------------------------------------------ pismo

        /// <summary>
        /// Napis odręcznym pismem: lekko przechylony (każdy napis po swojemu, ale zawsze tak samo), z rozlanym
        /// atramentem i cieniem. Zwraca szerokość napisu. (Do pisma na jasnym pergaminie — księga pisze już krojem `napis`.)
        /// </summary>
        public static double pismo(IPlotno ctx, string tekst, double x, double y, double rozmiar, (double r, double g, double b)? barwa = null,
            string? align = null, double? maxW = null, double? alfa = null, Styl? blask = null, double? blaskR = null)
        {
            var b = barwa ?? ATRAMENT;
            ctx.save();
            ctx.font = $"{S(rozmiar)}px {Ink.SERIF_PISMO}";
            ctx.textAlign = align ?? "left";
            ctx.textBaseline = "alphabetic";
            var t = tekst;
            if (maxW is { } mw && mw != 0) while (ctx.measureText(t).width > mw && t.Length > 3) t = t.Substring(0, t.Length - 1);
            double szer = ctx.measureText(t).width, a = alfa ?? 1, przechyl = (los(hashTekstu(t)) - 0.5) * 0.018;
            ctx.translate(x, y);
            ctx.rotate(przechyl);
            if (blask != null)
            {
                ctx.shadowColor = blask.Value; ctx.shadowBlur = blaskR ?? 8;
                ctx.fillStyle = rgbA(b, 0.9 * a); ctx.fillText(t, 0, 0);
            }
            ctx.shadowColor = rgbA(b, 0.35 * a); ctx.shadowBlur = Math.Max(0.6, rozmiar * 0.05);
            ctx.fillStyle = rgbA(b, 0.88 * a); ctx.fillText(t, 0, 0);
            ctx.shadowBlur = 0;
            ctx.fillStyle = rgbA(b, 0.22 * a); ctx.fillText(t, rozmiar * 0.025, rozmiar * 0.02);
            ctx.restore();
            return szer;
        }

        /// <summary>Szerokość napisu krojem `kroj` z odstępem `rozstrzel` (część rozmiaru) między literami.</summary>
        static double szerokosc(IPlotno ctx, string t, double rozmiar, string kroj, double rozstrzel = 0, string waga = "")
        {
            ctx.save();
            ctx.font = $"{waga}{(waga != "" ? " " : "")}{S(rozmiar)}px {kroj}";
            double w;
            if (rozstrzel == 0) w = ctx.measureText(t).width;
            else { w = 0; foreach (var ch in t) w += ctx.measureText(ch.ToString()).width; w += rozmiar * rozstrzel * Math.Max(0, t.Length - 1); }
            ctx.restore();
            return w;
        }

        /// <summary>
        /// Napis krojem `kroj` (Tekst albo Tytuł, bez odręcznego przechyłu): `rozstrzel` — odstęp między literami (część
        /// rozmiaru, do kapitalików), `maxW` — za szeroki ściska się w poziomie, `cien` — poświata (żar przy zmianie liczby).
        /// Zwraca szerokość.
        /// </summary>
        static double napis(IPlotno ctx, string t, double x, double y, double rozmiar, Styl barwa, string kroj, string align = "left",
            double rozstrzel = 0, double? maxW = null, Styl? cien = null, double cienR = 0, string waga = "")
        {
            var szer = szerokosc(ctx, t, rozmiar, kroj, rozstrzel, waga);
            var skala = maxW is { } mw && mw > 0 && szer > mw ? mw / szer : 1;
            var x0 = align == "center" ? x - szer * skala / 2 : align == "right" ? x - szer * skala : x;
            ctx.save();
            ctx.font = $"{waga}{(waga != "" ? " " : "")}{S(rozmiar)}px {kroj}";
            ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            ctx.translate(x0, y);
            if (skala < 1) ctx.scale(skala, 1);
            if (cien is { } c && cienR > 0) { ctx.shadowColor = c; ctx.shadowBlur = cienR; }
            ctx.fillStyle = barwa;
            if (rozstrzel == 0) ctx.fillText(t, 0, 0);
            else
            {
                double xx = 0, odstep = rozmiar * rozstrzel;
                foreach (var ch in t) { var z = ch.ToString(); ctx.fillText(z, xx, 0); xx += ctx.measureText(z).width + odstep; }
            }
            ctx.restore();
            return szer * skala;
        }

        /// <summary>Płomyczek: kropla ognia czubkiem w górę (ozdoba nagłówka, pieczęci, okuć).</summary>
        static void plomyczek(IPlotno ctx, double x, double y, double s, double alfa = 1)
        {
            ctx.save();
            ctx.beginPath();
            ctx.moveTo(x, y - s);
            ctx.bezierCurveTo(x + s * 0.62, y - s * 0.3, x + s * 0.5, y + s * 0.5, x, y + s * 0.52);
            ctx.bezierCurveTo(x - s * 0.5, y + s * 0.5, x - s * 0.62, y - s * 0.3, x, y - s);
            var g = ctx.createRadialGradient(x, y + s * 0.25, s * 0.05, x, y, s);
            g.addColorStop(0, Barwa.Rgba(255, 240, 180, alfa)); g.addColorStop(0.45, Barwa.Rgba(255, 150, 50, alfa)); g.addColorStop(1, Barwa.Rgba(180, 30, 10, alfa));
            ctx.fillStyle = g; ctx.fill();
            ctx.restore();
        }

        /// <summary>
        /// Nagłówek karty: kapitaliki rozstrzelone barwą kości, pierwsza litera krwią z poświatą, pod spodem kreska żaru
        /// gasnąca ku końcom z płomyczkiem pośrodku.
        /// </summary>
        public static void naglowekKarty(IPlotno ctx, string tekst, double x, double y, double rozmiar, double szerKarty)
        {
            var t = tekst.ToUpperInvariant();
            double r = rozmiar * 0.8, rI = r * 1.34;
            string ini = t.Substring(0, 1), reszta = t.Substring(1);
            double wI = szerokosc(ctx, ini, rI, Ink.SERIF_TYTUL, 0, "600"), wR = szerokosc(ctx, reszta, r, Ink.SERIF_TYTUL, 0.2, "600");
            double odstep = r * 0.16, cala = wI + odstep + wR, x0 = x - cala / 2;
            napis(ctx, ini, x0, y, rI, rgbA(CZERWIEN_JASNA, 1), Ink.SERIF_TYTUL, waga: "600", cien: Barwa.Rgba(255, 50, 24, 0.75), cienR: 7);
            napis(ctx, reszta, x0 + wI + odstep, y, r, rgbA(KOSC, 0.96), Ink.SERIF_TYTUL, rozstrzel: 0.2, waga: "600", cien: "rgba(0,0,0,0.85)", cienR: 3);
            // kreska żaru z płomyczkiem
            double ly = y + r * 0.62, d = Math.Min(szerKarty * 0.4, cala * 0.62 + r * 1.2);
            ctx.save();
            foreach (var s in new double[] { -1, 1 })
            {
                var g = ctx.createLinearGradient(x + s * r * 0.5, 0, x + s * d, 0);
                g.addColorStop(0, rgbA(ZAR, 0.75)); g.addColorStop(0.6, Barwa.Rgba(176, 112, 64, 0.45)); g.addColorStop(1, Barwa.Rgba(176, 112, 64, 0));
                ctx.strokeStyle = g; ctx.lineWidth = 1;
                ctx.beginPath(); ctx.moveTo(x + s * r * 0.5, ly); ctx.lineTo(x + s * d, ly); ctx.stroke();
                // dwa kolce przy płomyczku
                ctx.fillStyle = rgbA(ZAR, 0.8);
                ctx.beginPath(); ctx.moveTo(x + s * r * 0.55, ly - 1.6); ctx.lineTo(x + s * r * 1.05, ly); ctx.lineTo(x + s * r * 0.55, ly + 1.6); ctx.closePath(); ctx.fill();
            }
            ctx.restore();
            plomyczek(ctx, x, ly - r * 0.06, r * 0.36);
        }

        static void zaokraglony(IPlotno ctx, double x, double y, double w, double h, double r)
        {
            ctx.beginPath();
            ctx.moveTo(x + r, y);
            ctx.arcTo(x + w, y, x + w, y + h, r); ctx.arcTo(x + w, y + h, x, y + h, r);
            ctx.arcTo(x, y + h, x, y, r); ctx.arcTo(x, y, x + w, y, r);
            ctx.closePath();
        }

        // ------------------------------------------------------------------ oprawa i karty (raz na rozmiar)

        static readonly Dictionary<string, IPlotno> okladki = new Dictionary<string, IPlotno>();
        static double round(double v) => Math.Floor(v + 0.5);

        /// <summary>Żelazne okucie rogu: dwa ramiona wzdłuż brzegów, szpon w głąb okładki, trzy nity. (x, y) — róg, (sx, sy) — w głąb.</summary>
        static void okucie(IPlotno g, double x, double y, double sx, double sy, double d)
        {
            g.save(); g.translate(x, y); g.scale(sx, sy);
            var p = new Path2D();
            p.moveTo(0.5, 0.5); p.lineTo(d, 0.5); p.lineTo(d * 0.84, d * 0.17);
            p.quadraticCurveTo(d * 0.46, d * 0.2, d * 0.36, d * 0.31);
            p.lineTo(d * 0.6, d * 0.6);                                   // szpon
            p.lineTo(d * 0.31, d * 0.36);
            p.quadraticCurveTo(d * 0.2, d * 0.46, d * 0.17, d * 0.84);
            p.lineTo(0.5, d); p.closePath();
            g.shadowColor = "rgba(0,0,0,0.7)"; g.shadowBlur = 4; g.shadowOffsetX = 1; g.shadowOffsetY = 1.5;
            var zel = g.createLinearGradient(0, 0, d * 0.7, d * 0.7);
            zel.addColorStop(0, "#6e6762"); zel.addColorStop(0.45, "#36312e"); zel.addColorStop(1, "#141110");
            g.fillStyle = zel; g.fill(p);
            g.shadowBlur = 0; g.shadowOffsetX = 0; g.shadowOffsetY = 0;
            g.strokeStyle = "rgba(8,6,5,0.95)"; g.lineWidth = 0.9; g.stroke(p);
            // jasna krawędź od światła i żar odbity na szponie
            g.strokeStyle = "rgba(214,204,194,0.35)"; g.lineWidth = 0.8;
            g.beginPath(); g.moveTo(2, 1.6); g.lineTo(d * 0.92, 1.6); g.moveTo(1.6, 2); g.lineTo(1.6, d * 0.92); g.stroke();
            g.strokeStyle = "rgba(255,130,60,0.35)";
            g.beginPath(); g.moveTo(d * 0.37, d * 0.33); g.lineTo(d * 0.58, d * 0.58); g.stroke();
            foreach (var (nx, ny) in new[] { (d * 0.66, d * 0.09), (d * 0.09, d * 0.66), (d * 0.2, d * 0.2) })
            {
                g.fillStyle = "rgba(0,0,0,0.6)"; g.beginPath(); g.arc(nx + 0.5, ny + 0.6, 1.7, 0, Math.PI * 2); g.fill();
                var n = g.createRadialGradient(nx - 0.5, ny - 0.5, 0.2, nx, ny, 1.7);
                n.addColorStop(0, "#d8cfc6"); n.addColorStop(1, "#4a4440");
                g.fillStyle = n; g.beginPath(); g.arc(nx, ny, 1.5, 0, Math.PI * 2); g.fill();
            }
            g.restore();
        }

        /// <summary>
        /// Zwęglony brzeg karty: pas od samej krawędzi (`brzeg`) do poszarpanej linii w głąb (`wglab`) — czerń zwęglenia,
        /// smuga i cienka linia żaru tam, gdzie papier jeszcze się tli.
        /// </summary>
        static void przypalenie(IPlotno g, List<(double x, double y)> brzeg, List<(double x, double y)> wglab)
        {
            if (brzeg.Count < 2) return;
            g.beginPath();
            g.moveTo(brzeg[0].x, brzeg[0].y);
            for (int i = 1; i < brzeg.Count; i++) g.lineTo(brzeg[i].x, brzeg[i].y);
            for (int i = wglab.Count - 1; i >= 0; i--) g.lineTo(wglab[i].x, wglab[i].y);
            g.closePath();
            g.fillStyle = "rgba(14,6,3,0.93)"; g.fill();
            g.beginPath();
            g.moveTo(wglab[0].x, wglab[0].y);
            for (int i = 1; i < wglab.Count; i++) g.lineTo(wglab[i].x, wglab[i].y);
            g.lineJoin = "round";
            g.lineWidth = 6; g.strokeStyle = "rgba(24,10,5,0.32)"; g.stroke();
            g.lineWidth = 2.6; g.strokeStyle = "rgba(255,96,30,0.12)"; g.stroke();
            g.lineWidth = 0.9; g.strokeStyle = "rgba(255,136,58,0.55)"; g.stroke();
        }

        /// <summary>Punkt na krzywej kwadratowej (p0, p1, p2) w t.</summary>
        static (double x, double y) kw((double x, double y) p0, (double x, double y) p1, (double x, double y) p2, double t)
        {
            double u = 1 - t;
            return (u * u * p0.x + 2 * u * t * p1.x + t * t * p2.x, u * u * p0.y + 2 * u * t * p1.y + t * t * p2.y);
        }

        /// <summary>
        /// Oprawa z kartami (w × h — same karty, `oprawa` — grubość okładki wokół), rysowana raz na rozmiar i trzymana
        /// w pamięci: krwawo-czarna skóra z ziarnem i spękaniami, poświata żaru od dołu, tłoczenia i żarzący się brzeg,
        /// stos przypalonych kart, dwie karty z ciemnego welinu (włókna, plamy, krople krwi, kręgi piekła i ryt w tle,
        /// zwęglone brzegi), szwy grzbietu, żelazne okucia i dwie wstążki.
        /// </summary>
        static IPlotno okladka(double w, double h, double oprawa)
        {
            var klucz = $"{S(round(w))}x{S(round(h))}x{S(oprawa)}";
            if (okladki.TryGetValue(klucz, out var gotowa)) return gotowa;
            if (okladki.Count > 6) { foreach (var p in okladki.Values) p.Dispose(); okladki.Clear(); }
            double sk = 2, W = w + oprawa * 2, H = h + oprawa * 2;
            var c = Plotno.Nowe((int)Math.Ceiling(W * sk), (int)Math.Ceiling((H + 14) * sk));
            var g = c.getContext("2d");
            g.scale(sk, sk);

            // --- skóra: czerń z krwawym odcieniem
            zaokraglony(g, 0, 0, W, H, 8);
            var skora = g.createLinearGradient(0, 0, 0, H);
            skora.addColorStop(0, "#2e120c"); skora.addColorStop(0.55, "#1e0a07"); skora.addColorStop(1, "#130605");
            g.fillStyle = skora; g.fill();
            g.save(); g.clip();
            for (int i = 0; i < (W * H) / 34; i++)
            {
                double x = los(i * 3 + 1) * W, y = los(i * 5 + 2) * H;
                g.fillStyle = los(i * 7) > 0.55 ? "rgba(255,170,130,0.035)" : "rgba(0,0,0,0.16)";
                g.fillRect(x, y, 1 + los(i) * 1.6, 1);
            }
            // spękania starej skóry
            g.strokeStyle = "rgba(0,0,0,0.38)"; g.lineWidth = 0.6;
            for (int i = 0; i < 22; i++)
            {
                double x = los(i * 41 + 3) * W, y = los(i * 43 + 9) * H;
                g.beginPath(); g.moveTo(x, y);
                for (int j = 0; j < 4; j++) { x += (los(i * 91 + j) - 0.5) * 14; y += (los(i * 97 + j) - 0.5) * 8; g.lineTo(x, y); }
                g.stroke();
            }
            // żar spod księgi i chłodny blask z góry
            var zar = g.createLinearGradient(0, H, 0, H * 0.4);
            zar.addColorStop(0, "rgba(255,92,30,0.3)"); zar.addColorStop(1, "rgba(255,92,30,0)");
            g.fillStyle = zar; g.fillRect(0, 0, W, H);
            var blask = g.createRadialGradient(W * 0.28, H * 0.12, 4, W * 0.28, H * 0.12, W * 0.55);
            blask.addColorStop(0, "rgba(255,190,150,0.07)"); blask.addColorStop(1, "rgba(255,190,150,0)");
            g.fillStyle = blask; g.fillRect(0, 0, W, H);
            g.restore();
            // tłoczenia i żarzący się brzeg
            zaokraglony(g, 3.5, 3.5, W - 7, H - 7, 6); g.strokeStyle = "rgba(0,0,0,0.6)"; g.lineWidth = 1.2; g.stroke();
            zaokraglony(g, 5.5, 5.5, W - 11, H - 11, 5); g.strokeStyle = "rgba(170,104,58,0.34)"; g.lineWidth = 0.9; g.stroke();
            zaokraglony(g, 0.5, 0.5, W - 1, H - 1, 8); g.strokeStyle = "rgba(255,120,56,0.32)"; g.lineWidth = 1; g.stroke();
            // grzbiet na okładce: głęboki cień
            var gx = W / 2; var cg = g.createLinearGradient(gx - 12, 0, gx + 12, 0);
            cg.addColorStop(0, "rgba(0,0,0,0)"); cg.addColorStop(0.5, "rgba(0,0,0,0.6)"); cg.addColorStop(1, "rgba(0,0,0,0)");
            g.fillStyle = cg; g.fillRect(gx - 12, 0, 24, H);

            // --- stos przypalonych kart pod wierzchnią
            for (int i = 4; i >= 1; i--)
            {
                var d = i * 1.3;
                g.fillStyle = i % 2 != 0 ? "#2f2117" : "#22170f";
                g.beginPath(); g.moveTo(oprawa - d, oprawa + 3); g.lineTo(gx - 2, oprawa + 4); g.lineTo(gx - 2, oprawa + h + d);
                g.quadraticCurveTo(oprawa + w * 0.25, oprawa + h + d + 2, oprawa - d, oprawa + h + d - 1); g.closePath(); g.fill();
                g.beginPath(); g.moveTo(W - oprawa + d, oprawa + 3); g.lineTo(gx + 2, oprawa + 4); g.lineTo(gx + 2, oprawa + h + d);
                g.quadraticCurveTo(W - oprawa - w * 0.25, oprawa + h + d + 2, W - oprawa + d, oprawa + h + d - 1); g.closePath(); g.fill();
            }
            g.strokeStyle = "rgba(255,110,40,0.16)"; g.lineWidth = 0.7;
            g.beginPath(); g.moveTo(oprawa - 4, oprawa + h + 4); g.quadraticCurveTo(oprawa + w * 0.25, oprawa + h + 6.5, gx - 2, oprawa + h + 5); g.stroke();
            g.beginPath(); g.moveTo(W - oprawa + 4, oprawa + h + 4); g.quadraticCurveTo(W - oprawa - w * 0.25, oprawa + h + 6.5, gx + 2, oprawa + h + 5); g.stroke();

            // --- dwie karty z ciemnego welinu
            var pol = w / 2;
            foreach (var strona in new double[] { -1, 1 })
            {
                var xb = strona < 0 ? oprawa : oprawa + w; var karta = new Path2D();
                (double, double) gora0 = (xb, oprawa + 1), gora1 = ((xb + gx) / 2, oprawa - 4), gora2 = (gx, oprawa + 3);
                (double, double) dol0 = (gx, oprawa + h - 1), dol1 = ((xb + gx) / 2, oprawa + h + 3), dol2 = (xb, oprawa + h);
                karta.moveTo(xb, oprawa + 1); karta.quadraticCurveTo(gora1.Item1, gora1.Item2, gx, oprawa + 3);
                karta.lineTo(gx, oprawa + h - 1); karta.quadraticCurveTo(dol1.Item1, dol1.Item2, xb, oprawa + h); karta.closePath();
                var welin = g.createLinearGradient(xb, 0, gx, 0);
                welin.addColorStop(0, "#33241a"); welin.addColorStop(0.12, "#45321f"); welin.addColorStop(0.55, "#4d3825");
                welin.addColorStop(0.88, "#3e2d1e"); welin.addColorStop(1, "#1f150d");
                g.fillStyle = welin; g.fill(karta);
                g.save(); g.clip(karta);
                var x0 = Math.Min(xb, gx);
                double sx = strona < 0 ? 0 : 7777;
                g.lineWidth = 0.6;
                for (int i = 0; i < (pol * h) / 110; i++)            // włókna welinu
                {
                    double n = i * 13 + sx, x = x0 + los(n) * pol, y = oprawa + los(n + 1) * h;
                    double kat = los(n + 2) * Math.PI, dl = 3 + los(n + 3) * 9;
                    g.strokeStyle = los(n + 4) > 0.5 ? "rgba(0,0,0,0.12)" : "rgba(255,226,180,0.05)";
                    g.beginPath(); g.moveTo(x, y); g.lineTo(x + JsM.Cos(kat) * dl, y + JsM.Sin(kat) * dl * 0.3); g.stroke();
                }
                for (int i = 0; i < 14; i++)                         // plamy (dwie duże)
                {
                    double n = i * 29 + sx + 31, x = x0 + los(n) * pol, y = oprawa + los(n + 1) * h;
                    var r = 2 + los(n + 2) * (i < 2 ? 30 : 9); var pl = g.createRadialGradient(x, y, 0, x, y, r);
                    pl.addColorStop(0, Barwa.Rgba(10, 4, 2, i < 2 ? 0.16 : 0.2)); pl.addColorStop(1, "rgba(10,4,2,0)");
                    g.fillStyle = pl; g.fillRect(x - r, y - r, r * 2, r * 2);
                }
                // krople zaschniętej krwi — rozprysk przy dolnym rogu karty
                {
                    double bx = strona < 0 ? x0 + pol * 0.16 : x0 + pol * 0.86, by = oprawa + h * 0.82;
                    for (int i = 0; i < 9; i++)
                    {
                        double n = i * 53 + sx + 3, r = (i == 0 ? 3.2 : 0.6 + los(n) * 1.6), kat = los(n + 1) * Math.PI * 2, odl = i == 0 ? 0 : 3 + los(n + 2) * 13;
                        g.fillStyle = Barwa.Rgba(118, 14, 8, i == 0 ? 0.42 : 0.5);
                        g.beginPath(); g.arc(bx + JsM.Cos(kat) * odl, by + JsM.Sin(kat) * odl * 0.7, r, 0, Math.PI * 2); g.fill();
                    }
                    g.strokeStyle = "rgba(118,14,8,0.4)"; g.lineWidth = 1.4; g.lineCap = "round";
                    g.beginPath(); g.moveTo(bx, by + 2); g.lineTo(bx + 0.6, by + 9); g.stroke();
                }
                if (strona < 0)
                {
                    // kręgi leja piekła — za niszami
                    double kx = x0 + pol / 2, ky = oprawa + h * 0.56, rx = pol * 0.47;
                    for (int i = 0; i < 8; i++)
                    {
                        g.strokeStyle = i == 2 ? "rgba(255,120,50,0.09)" : "rgba(255,196,140,0.05)"; g.lineWidth = i == 2 ? 1.2 : 0.8;
                        g.beginPath(); g.ellipse(kx, ky + i * h * 0.03, rx, rx * 0.36, 0, 0, Math.PI * 2); g.stroke();
                        rx *= 0.84;
                    }
                }
                else
                {
                    // ślady rytu: skośne kreski jak u Doré, gęstsze w rogach
                    g.strokeStyle = "rgba(0,0,0,0.11)"; g.lineWidth = 0.6;
                    for (double d = -h; d < pol; d += 4.2)
                    {
                        g.beginPath(); g.moveTo(x0 + d, oprawa + h); g.lineTo(x0 + d + h, oprawa); g.stroke();
                    }
                    var srodek = g.createRadialGradient(x0 + pol * 0.5, oprawa + h * 0.5, Math.Min(pol, h) * 0.2, x0 + pol * 0.5, oprawa + h * 0.5, Math.Max(pol, h) * 0.6);
                    srodek.addColorStop(0, "rgba(77,56,37,0.9)"); srodek.addColorStop(1, "rgba(77,56,37,0)");
                    g.fillStyle = srodek; g.fillRect(x0, oprawa - 6, pol, h + 12);
                }
                var winieta = g.createRadialGradient(x0 + pol / 2, oprawa + h / 2, Math.Min(pol, h) * 0.3, x0 + pol / 2, oprawa + h / 2, Math.Max(pol, h) * 0.75);
                winieta.addColorStop(0, "rgba(10,4,2,0)"); winieta.addColorStop(1, "rgba(10,4,2,0.38)");
                g.fillStyle = winieta; g.fillRect(x0, oprawa - 6, pol, h + 12);
                // żar od dołu na karcie
                var zarK = g.createLinearGradient(0, oprawa + h, 0, oprawa + h * 0.55);
                zarK.addColorStop(0, "rgba(255,100,40,0.12)"); zarK.addColorStop(1, "rgba(255,100,40,0)");
                g.fillStyle = zarK; g.fillRect(x0, oprawa, pol, h + 4);
                var przyGrzbiecie = g.createLinearGradient(gx, 0, gx - strona * 38, 0);
                przyGrzbiecie.addColorStop(0, "rgba(6,2,1,0.75)"); przyGrzbiecie.addColorStop(0.35, "rgba(6,2,1,0.28)"); przyGrzbiecie.addColorStop(1, "rgba(6,2,1,0)");
                g.fillStyle = przyGrzbiecie; g.fillRect(Math.Min(gx, gx - strona * 38), oprawa - 6, 38, h + 12);
                // zwęglone brzegi: góra (od grzbietu do rogu), bok, dół (od rogu do grzbietu)
                var brzeg = new List<(double x, double y)>(); var wglab = new List<(double x, double y)>();
                int nG = Math.Max(8, (int)(pol / 3.5)), nB = Math.Max(8, (int)(h / 3.5));
                for (int i = nG; i >= 0; i--)
                {
                    double t = (double)i / nG; var p = kw(gora0, gora1, gora2, t);
                    var gl = (1.2 + 5.5 * (1 - t) * (1 - t)) * (0.55 + 0.9 * los(i * 7 + sx + 1));
                    brzeg.Add((p.x, p.y - 2)); wglab.Add((p.x, p.y + gl));
                }
                for (int i = 1; i < nB; i++)
                {
                    double y = oprawa + 1 + (h - 1) * i / nB, kraniec = Math.Min(i, nB - i) < 3 ? 1.5 : 1;
                    var gl = (2.2 + 4.8 * los(i * 11 + sx + 2)) * kraniec;
                    brzeg.Add((xb + strona * 2, y)); wglab.Add((xb - strona * gl, y));
                }
                for (int i = 0; i <= nG; i++)
                {
                    double t = (double)i / nG; var p = kw(dol2, dol1, dol0, t);
                    var gl = (1.2 + 6 * (1 - t) * (1 - t)) * (0.55 + 0.9 * los(i * 13 + sx + 3));
                    brzeg.Add((p.x, p.y + 2)); wglab.Add((p.x, p.y - gl));
                }
                przypalenie(g, brzeg, wglab);
                g.restore();
                g.strokeStyle = "rgba(8,3,2,0.8)"; g.lineWidth = 0.8; g.stroke(karta);
            }
            // grzbiet: zagłębienie i szwy
            g.strokeStyle = "rgba(4,2,1,0.9)"; g.lineWidth = 1.2;
            g.beginPath(); g.moveTo(gx, oprawa + 3); g.lineTo(gx, oprawa + h - 1); g.stroke();
            g.strokeStyle = "rgba(214,160,104,0.32)"; g.lineWidth = 1; g.lineCap = "round";
            for (double y = oprawa + 10; y < oprawa + h - 8; y += 11) { g.beginPath(); g.moveTo(gx - 1.8, y); g.lineTo(gx + 1.8, y + 3); g.stroke(); }

            // --- żelazne okucia
            var dO = Math.Min(28, oprawa * 2.3);
            okucie(g, 0, 0, 1, 1, dO); okucie(g, W, 0, -1, 1, dO); okucie(g, 0, H, 1, -1, dO); okucie(g, W, H, -1, -1, dO);

            // --- wstążki: krwawa i czarna, z wyciętymi końcami
            void wstazka(double zx, double zw, double dl, string a, string b)
            {
                var wst = g.createLinearGradient(zx, 0, zx + zw, 0);
                wst.addColorStop(0, a); wst.addColorStop(0.5, b); wst.addColorStop(1, a);
                g.fillStyle = wst;
                g.beginPath(); g.moveTo(zx, oprawa - 3); g.lineTo(zx + zw, oprawa - 3);
                g.quadraticCurveTo(zx + zw + 3, oprawa + h * 0.6, zx + zw + 5, H + dl); g.lineTo(zx + zw / 2 + 5, H + dl - 4); g.lineTo(zx + 5, H + dl);
                g.quadraticCurveTo(zx + 3, oprawa + h * 0.6, zx, oprawa - 3); g.closePath(); g.fill();
                g.strokeStyle = "rgba(0,0,0,0.6)"; g.lineWidth = 0.6; g.stroke();
            }
            wstazka(gx + 9, 4, 6, "#161210", "#3a3330");
            wstazka(gx + 3, 6, 11, "#4e0a06", "#a51c12");
            okladki[klucz] = c;
            return c;
        }

        // ------------------------------------------------------------------ ikony zasobów

        /// <summary>Kropla: czubek u góry, pękaty dół (s — wysokość ikony).</summary>
        static void sciezkaKropli(IPlotno ctx, double s)
        {
            ctx.beginPath();
            ctx.moveTo(0, -s * 0.46);
            ctx.bezierCurveTo(s * 0.1, -s * 0.28, s * 0.34, -s * 0.06, s * 0.34, s * 0.16);
            ctx.bezierCurveTo(s * 0.34, s * 0.36, s * 0.18, s * 0.47, 0, s * 0.47);
            ctx.bezierCurveTo(-s * 0.18, s * 0.47, -s * 0.34, s * 0.36, -s * 0.34, s * 0.16);
            ctx.bezierCurveTo(-s * 0.34, -s * 0.06, -s * 0.1, -s * 0.28, 0, -s * 0.46);
            ctx.closePath();
        }

        /// <summary>
        /// Ikony zasobów (też w locie do księgi — Visual/LotyZasobow.cs): wiara — złoty krzyż w aureoli, krew — kropla
        /// napełniona do poziomu krwi (pulsuje czerwienią, gdy za mało na rytuał, żarzy się, gdy pełna), jedzenie — udziec,
        /// żelazo — sztabka, złoto — samorodek z iskrą.
        /// </summary>
        public static void ikonaZasobu(IPlotno ctx, string rodzaj, double x, double y, double s, double teraz, (double poziom, bool malo, bool pelna)? krew = null)
        {
            ctx.save();
            ctx.translate(x, y);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            var obrys = Math.Max(0.9, s * 0.045);
            const string tusz = "rgba(18,8,4,0.95)";
            switch (rodzaj)
            {
                case "wiara":
                {
                    // aureola: miękki blask, pierścień i krótkie promienie
                    var bl = ctx.createRadialGradient(0, -s * 0.08, 0, 0, -s * 0.08, s * 0.5);
                    bl.addColorStop(0, "rgba(255,226,150,0.5)"); bl.addColorStop(1, "rgba(255,226,150,0)");
                    ctx.fillStyle = bl; ctx.fillRect(-s * 0.5, -s * 0.58, s, s);
                    ctx.strokeStyle = "rgba(255,222,140,0.7)"; ctx.lineWidth = Math.Max(0.8, s * 0.035);
                    ctx.beginPath(); ctx.arc(0, -s * 0.15, s * 0.27, 0, Math.PI * 2); ctx.stroke();
                    for (int i = 0; i < 8; i++)
                    {
                        var a = i * Math.PI / 4 + Math.PI / 8;
                        ctx.beginPath(); ctx.moveTo(JsM.Cos(a) * s * 0.32, -s * 0.15 + JsM.Sin(a) * s * 0.32); ctx.lineTo(JsM.Cos(a) * s * 0.4, -s * 0.15 + JsM.Sin(a) * s * 0.4); ctx.stroke();
                    }
                    // krzyż z rozszerzonymi końcami ramion
                    double b = s * 0.065;
                    ctx.beginPath();
                    ctx.moveTo(-b, -s * 0.38); ctx.lineTo(-b * 1.5, -s * 0.46); ctx.lineTo(b * 1.5, -s * 0.46); ctx.lineTo(b, -s * 0.38);
                    ctx.lineTo(b, -s * 0.22); ctx.lineTo(s * 0.21, -s * 0.22); ctx.lineTo(s * 0.29, -s * 0.27); ctx.lineTo(s * 0.29, -s * 0.07); ctx.lineTo(s * 0.21, -s * 0.12);
                    ctx.lineTo(b, -s * 0.12); ctx.lineTo(b, s * 0.36); ctx.lineTo(b * 1.6, s * 0.46); ctx.lineTo(-b * 1.6, s * 0.46); ctx.lineTo(-b, s * 0.36);
                    ctx.lineTo(-b, -s * 0.12); ctx.lineTo(-s * 0.21, -s * 0.12); ctx.lineTo(-s * 0.29, -s * 0.07); ctx.lineTo(-s * 0.29, -s * 0.27); ctx.lineTo(-s * 0.21, -s * 0.22);
                    ctx.lineTo(-b, -s * 0.22); ctx.closePath();
                    var zl = ctx.createLinearGradient(-s * 0.2, -s * 0.46, s * 0.2, s * 0.46);
                    zl.addColorStop(0, "#fff3c6"); zl.addColorStop(0.45, "#f0c058"); zl.addColorStop(1, "#9c6416");
                    ctx.fillStyle = zl; ctx.fill();
                    ctx.strokeStyle = tusz; ctx.lineWidth = obrys; ctx.stroke();
                    ctx.strokeStyle = "rgba(255,255,236,0.65)"; ctx.lineWidth = Math.Max(0.7, s * 0.025);
                    ctx.beginPath(); ctx.moveTo(-b * 0.4, -s * 0.36); ctx.lineTo(-b * 0.4, s * 0.32); ctx.stroke();
                    break;
                }
                case "krew":
                {
                    var puls = 0.5 + 0.5 * JsM.Sin(teraz * 0.006);
                    var k = krew ?? (1, false, false);
                    if (k.pelna || k.malo)
                    {
                        ctx.shadowColor = k.pelna ? Barwa.Rgba(255, 90, 60, 0.55 + 0.35 * puls) : Barwa.Rgba(230, 30, 20, 0.35 + 0.5 * puls);
                        ctx.shadowBlur = s * 0.5;
                    }
                    sciezkaKropli(ctx, s);
                    var szklo = ctx.createLinearGradient(0, -s * 0.46, 0, s * 0.47);
                    szklo.addColorStop(0, "rgba(120,34,26,0.75)"); szklo.addColorStop(1, "rgba(52,10,8,0.9)");
                    ctx.fillStyle = szklo; ctx.fill();
                    ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                    ctx.save(); sciezkaKropli(ctx, s); ctx.clip();
                    var top = s * 0.47 - s * 0.93 * Math.Max(0, Math.Min(1, k.poziom));
                    var gr = ctx.createLinearGradient(0, top, 0, s * 0.47);
                    gr.addColorStop(0, "#ff5a44"); gr.addColorStop(0.5, "#c3180f"); gr.addColorStop(1, "#5e0604");
                    ctx.fillStyle = gr; ctx.fillRect(-s * 0.4, top, s * 0.8, s);
                    // lustro krwi
                    ctx.strokeStyle = "rgba(255,170,150,0.55)"; ctx.lineWidth = Math.Max(0.7, s * 0.03);
                    if (k.poziom < 0.98) { ctx.beginPath(); ctx.moveTo(-s * 0.4, top + 0.5); ctx.lineTo(s * 0.4, top + 0.5); ctx.stroke(); }
                    ctx.restore();
                    sciezkaKropli(ctx, s);
                    ctx.strokeStyle = tusz; ctx.lineWidth = obrys * 1.6; ctx.stroke();
                    ctx.strokeStyle = "rgba(255,150,128,0.55)"; ctx.lineWidth = Math.Max(0.7, obrys * 0.7); ctx.stroke();
                    // połysk
                    ctx.strokeStyle = "rgba(255,236,226,0.7)"; ctx.lineWidth = Math.Max(0.9, s * 0.05);
                    ctx.beginPath(); ctx.moveTo(-s * 0.2, s * 0.05); ctx.quadraticCurveTo(-s * 0.22, s * 0.24, -s * 0.1, s * 0.34); ctx.stroke();
                    ctx.fillStyle = "rgba(255,240,232,0.8)"; ctx.beginPath(); ctx.arc(-s * 0.13, -s * 0.07, s * 0.035, 0, Math.PI * 2); ctx.fill();
                    break;
                }
                case "jedzenie":
                {
                    // udziec pod skosem: mięso jak kropla zwężająca się ku kości, kość z dwoma guzami na końcu
                    ctx.save(); ctx.rotate(-0.78); ctx.translate(0, -s * 0.04);
                    ctx.strokeStyle = tusz; ctx.lineWidth = obrys;
                    ctx.fillStyle = "#efe0bf";
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.34, s * 0.04); ctx.fill(); ctx.stroke();
                    foreach (var d in new double[] { -1, 1 }) { ctx.beginPath(); ctx.arc(d * s * 0.07, s * 0.42, s * 0.075, 0, Math.PI * 2); ctx.fill(); ctx.stroke(); }
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.3, s * 0.04); ctx.fill();
                    ctx.beginPath();
                    ctx.moveTo(-s * 0.07, s * 0.14);
                    ctx.bezierCurveTo(-s * 0.3, s * 0.02, -s * 0.36, -s * 0.18, -s * 0.28, -s * 0.33);
                    ctx.bezierCurveTo(-s * 0.18, -s * 0.5, s * 0.18, -s * 0.5, s * 0.28, -s * 0.33);
                    ctx.bezierCurveTo(s * 0.36, -s * 0.18, s * 0.3, s * 0.02, s * 0.07, s * 0.14);
                    ctx.closePath();
                    var mieso = ctx.createRadialGradient(-s * 0.1, -s * 0.28, s * 0.02, 0, -s * 0.16, s * 0.36);
                    mieso.addColorStop(0, "#f0975a"); mieso.addColorStop(0.5, "#b04a20"); mieso.addColorStop(1, "#5c1a08");
                    ctx.fillStyle = mieso; ctx.fill(); ctx.stroke();
                    // przypieczone pręgi i połysk tłuszczu
                    ctx.strokeStyle = "rgba(50,12,2,0.6)"; ctx.lineWidth = Math.Max(0.8, s * 0.035);
                    foreach (var dy in new[] { -0.3, -0.17, -0.04 }) { ctx.beginPath(); ctx.moveTo(-s * 0.18, s * (dy - 0.02)); ctx.lineTo(s * 0.16, s * (dy + 0.03)); ctx.stroke(); }
                    ctx.strokeStyle = "rgba(255,230,196,0.75)"; ctx.lineWidth = Math.Max(0.8, s * 0.04);
                    ctx.beginPath(); ctx.arc(-s * 0.04, -s * 0.24, s * 0.17, Math.PI * 1.08, Math.PI * 1.5); ctx.stroke();
                    ctx.restore();
                    break;
                }
                case "zelazo":
                {
                    // sztabka w rzucie z ukosa: górna ściana jasna, przód i bok w cieniu
                    var gora = new Path2D(); gora.moveTo(-s * 0.4, -s * 0.04); gora.lineTo(s * 0.06, -s * 0.22); gora.lineTo(s * 0.42, -s * 0.08); gora.lineTo(-s * 0.04, s * 0.1); gora.closePath();
                    var przod = new Path2D(); przod.moveTo(-s * 0.4, -s * 0.04); przod.lineTo(-s * 0.04, s * 0.1); przod.lineTo(-s * 0.04, s * 0.3); przod.lineTo(-s * 0.4, s * 0.16); przod.closePath();
                    var bok = new Path2D(); bok.moveTo(-s * 0.04, s * 0.1); bok.lineTo(s * 0.42, -s * 0.08); bok.lineTo(s * 0.42, s * 0.12); bok.lineTo(-s * 0.04, s * 0.3); bok.closePath();
                    var gg = ctx.createLinearGradient(0, -s * 0.22, 0, s * 0.1);
                    gg.addColorStop(0, "#eef2f8"); gg.addColorStop(1, "#97a2b2");
                    ctx.fillStyle = gg; ctx.fill(gora);
                    ctx.fillStyle = "#6a7484"; ctx.fill(przod);
                    ctx.fillStyle = "#454d5b"; ctx.fill(bok);
                    ctx.strokeStyle = tusz; ctx.lineWidth = obrys; ctx.stroke(gora); ctx.stroke(przod); ctx.stroke(bok);
                    ctx.strokeStyle = "rgba(255,255,255,0.75)"; ctx.lineWidth = Math.Max(0.7, s * 0.03);
                    ctx.beginPath(); ctx.moveTo(-s * 0.32, -s * 0.04); ctx.lineTo(s * 0.04, -s * 0.18); ctx.stroke();
                    // żar odbity od spodu
                    ctx.strokeStyle = "rgba(255,130,60,0.5)";
                    ctx.beginPath(); ctx.moveTo(-s * 0.38, s * 0.17); ctx.lineTo(-s * 0.05, s * 0.31); ctx.stroke();
                    break;
                }
                case "zloto":
                {
                    // samorodek o ściankach i iskra
                    double[] px = { -0.38, -0.22, 0.02, 0.27, 0.4, 0.3, 0.02, -0.27 }, py = { 0.08, -0.2, -0.3, -0.21, -0.02, 0.22, 0.3, 0.25 };
                    ctx.beginPath();
                    for (int i = 0; i < px.Length; i++) { if (i == 0) ctx.moveTo(px[i] * s, py[i] * s); else ctx.lineTo(px[i] * s, py[i] * s); }
                    ctx.closePath();
                    var zl = ctx.createRadialGradient(-s * 0.14, -s * 0.16, s * 0.02, 0, 0, s * 0.42);
                    zl.addColorStop(0, "#fff4b4"); zl.addColorStop(0.5, "#f0b836"); zl.addColorStop(1, "#8a5608");
                    ctx.fillStyle = zl; ctx.fill();
                    ctx.strokeStyle = tusz; ctx.lineWidth = obrys; ctx.stroke();
                    ctx.strokeStyle = "rgba(120,70,8,0.55)"; ctx.lineWidth = Math.Max(0.7, s * 0.03);
                    ctx.beginPath();
                    foreach (var i in new[] { 1, 3, 5, 7 }) { ctx.moveTo(s * 0.02, -s * 0.02); ctx.lineTo(px[i] * s * 0.92, py[i] * s * 0.92); }
                    ctx.stroke();
                    ctx.fillStyle = "rgba(255,252,220,0.45)";
                    ctx.beginPath(); ctx.moveTo(s * 0.02, -s * 0.02); ctx.lineTo(px[1] * s * 0.92, py[1] * s * 0.92); ctx.lineTo(px[2] * s * 0.92, py[2] * s * 0.92); ctx.closePath(); ctx.fill();
                    // iskra
                    double ix = s * 0.24, iy = -s * 0.24, r = s * 0.15;
                    ctx.fillStyle = "rgba(255,255,240,0.95)";
                    ctx.beginPath(); ctx.moveTo(ix, iy - r); ctx.lineTo(ix + r * 0.2, iy - r * 0.2); ctx.lineTo(ix + r, iy); ctx.lineTo(ix + r * 0.2, iy + r * 0.2);
                    ctx.lineTo(ix, iy + r); ctx.lineTo(ix - r * 0.2, iy + r * 0.2); ctx.lineTo(ix - r, iy); ctx.lineTo(ix - r * 0.2, iy - r * 0.2); ctx.closePath(); ctx.fill();
                    break;
                }
            }
            ctx.restore();
        }

        /// <summary>Oddanie: złożone dłonie napełnione złotem do poziomu oddania; gdy wystarcza na pielgrzymkę — świecą.</summary>
        static void ikonaOddania(IPlotno ctx, double x, double y, double s, double oddanie, bool dosc, double teraz)
        {
            var (obrys, rysy) = Plyta.zlozoneDlonie();
            var k = s / 100 * 0.92;
            ctx.save();
            ctx.translate(x, y);
            if (dosc)
            {
                var tetno = Nastroj.wolnoRuszac() ? 0.5 + 0.5 * JsM.Sin(teraz * 0.0021) : 0.7;
                var bl = ctx.createRadialGradient(0, -s * 0.1, 0, 0, -s * 0.1, s * 0.6);
                bl.addColorStop(0, Barwa.Rgba(255, 214, 130, 0.35 + 0.2 * tetno)); bl.addColorStop(1, "rgba(255,214,130,0)");
                ctx.fillStyle = bl; ctx.fillRect(-s * 0.6, -s * 0.7, s * 1.2, s * 1.2);
            }
            ctx.scale(k, k); ctx.translate(-50, -50);
            ctx.fillStyle = "rgba(28,16,10,0.96)"; ctx.fill(obrys);
            var poziom = 100 * (1 - Math.Max(0, Math.Min(1, oddanie)));
            ctx.save(); ctx.clip(obrys);
            var zl = ctx.createLinearGradient(0, poziom, 0, 100);
            zl.addColorStop(0, "#ffeeb0"); zl.addColorStop(1, "#c08a2c");
            ctx.fillStyle = zl; ctx.fillRect(0, poziom, 100, 100 - poziom);
            ctx.strokeStyle = "rgba(255,250,220,0.8)"; ctx.lineWidth = 1.6 / k;
            if (oddanie > 0.01 && oddanie < 0.99) { ctx.beginPath(); ctx.moveTo(0, poziom); ctx.lineTo(100, poziom); ctx.stroke(); }
            // próg pielgrzymki: krótka czerwona kreska w poprzek
            var prog = 100 * (1 - PIELGRZYMKA.oddanieNacji);
            ctx.strokeStyle = "rgba(255,90,60,0.7)"; ctx.lineWidth = 1.4 / k;
            ctx.beginPath(); ctx.moveTo(30, prog); ctx.lineTo(70, prog); ctx.stroke();
            ctx.restore();
            ctx.strokeStyle = "rgba(70,40,20,0.55)"; ctx.lineWidth = 1 / k; ctx.stroke(rysy);
            ctx.strokeStyle = dosc ? "rgba(255,236,186,0.95)" : "rgba(236,218,184,0.85)"; ctx.lineWidth = 1.3 / k; ctx.stroke(obrys);
            ctx.restore();
        }

        /// <summary>
        /// Żelazne gniazdo zasobu: wgłębienie z poświatą barwy zasobu (`moc` — 0 zwykle, do 1 przy błysku), obręcz z brązu.
        /// </summary>
        static void gniazdo(IPlotno ctx, double x, double y, double r, (double r, double g, double b) barwa, double moc)
        {
            ctx.save();
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2);
            var g = ctx.createRadialGradient(x, y - r * 0.15, r * 0.05, x, y, r);
            g.addColorStop(0, rgbA(barwa, 0.3 + 0.45 * moc)); g.addColorStop(0.62, "rgba(30,16,10,0.94)"); g.addColorStop(1, "rgba(9,5,3,0.98)");
            ctx.fillStyle = g; ctx.fill();
            ctx.lineWidth = 2; ctx.strokeStyle = "rgba(6,3,2,0.9)"; ctx.stroke();
            ctx.beginPath(); ctx.arc(x, y, r - 1.6, 0, Math.PI * 2);
            ctx.lineWidth = 1; ctx.strokeStyle = moc > 0.05 ? rgbA(barwa, 0.5 + 0.5 * moc) : "rgba(176,124,70,0.55)"; ctx.stroke();
            // odblask obręczy u góry
            ctx.beginPath(); ctx.arc(x, y, r - 0.4, Math.PI * 1.15, Math.PI * 1.85);
            ctx.lineWidth = 0.8; ctx.strokeStyle = "rgba(255,226,186,0.28)"; ctx.stroke();
            ctx.restore();
        }

        // ------------------------------------------------------------------ dymek

        /// <summary>Dymek nad księgą: ciemna tabliczka z brązową obwódką, żarem u góry i ząbkiem w stronę rzeczy, o której mówi.</summary>
        public static void dymek(IPlotno ctx, double x, double yDol, IList<(string t, (double r, double g, double b)? barwa)> linie, double rozmiar)
        {
            ctx.save();
            double pad = rozmiar * 0.75, lh = rozmiar * 1.35;
            double w = linie.Max(l => szerokosc(ctx, l.t, rozmiar, Ink.SERIF)) + pad * 2, h = linie.Count * lh + pad * 0.9;
            var t = ctx.getTransform();
            var szerEkranu = ctx.width / (t.a != 0 ? t.a : 1);
            double x0 = Math.Max(6, Math.Min(szerEkranu - w - 6, x - w / 2)), y0 = yDol - h - 6;
            ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = 12; ctx.shadowOffsetY = 3;
            ctx.beginPath(); ctx.roundRect(x0, y0, w, h, 6);
            var tlo = ctx.createLinearGradient(0, y0, 0, y0 + h);
            tlo.addColorStop(0, "rgba(34,20,14,0.97)"); tlo.addColorStop(1, "rgba(16,9,6,0.97)");
            ctx.fillStyle = tlo; ctx.fill();
            ctx.shadowColor = "transparent";
            ctx.strokeStyle = "rgba(184,132,76,0.6)"; ctx.lineWidth = 1; ctx.stroke();
            // ząbek w dół, ku rzeczy
            var zx = Math.Max(x0 + 10, Math.Min(x0 + w - 10, x));
            ctx.beginPath(); ctx.moveTo(zx - 6, y0 + h - 0.5); ctx.lineTo(zx, y0 + h + 6); ctx.lineTo(zx + 6, y0 + h - 0.5); ctx.closePath();
            ctx.fillStyle = "rgba(16,9,6,0.97)"; ctx.fill();
            ctx.strokeStyle = "rgba(184,132,76,0.6)";
            ctx.beginPath(); ctx.moveTo(zx - 6, y0 + h); ctx.lineTo(zx, y0 + h + 6); ctx.lineTo(zx + 6, y0 + h); ctx.stroke();
            // żar u góry tabliczki
            var zar = ctx.createLinearGradient(x0, 0, x0 + w, 0);
            zar.addColorStop(0, "rgba(255,120,50,0)"); zar.addColorStop(0.5, "rgba(255,130,56,0.8)"); zar.addColorStop(1, "rgba(255,120,50,0)");
            ctx.fillStyle = zar; ctx.fillRect(x0 + 6, y0, w - 12, 1.2);
            for (int i = 0; i < linie.Count; i++)
            {
                var b = linie[i].barwa;
                Styl kolor = b == null || b.Value == ATRAMENT ? rgbA(KOSC, i == 0 ? 1 : 0.82) : b.Value == CZERWIEN ? rgbA(CZERWIEN_JASNA, 1) : rgbA(b.Value, 1);
                napis(ctx, linie[i].t, x0 + pad, y0 + pad * 0.55 + rozmiar + i * lh, i == 0 ? rozmiar : rozmiar * 0.92, kolor, i == 0 ? Ink.SERIF : Ink.SERIF);
            }
            ctx.restore();
        }

        static readonly Dictionary<string, string> NAPIS_ZASOBU = new Dictionary<string, string>
        {
            ["wiara"] = "WIARA", ["krew"] = "KREW", ["jedzenie"] = "JEDZENIE", ["zelazo"] = "ŻELAZO", ["zloto"] = "ZŁOTO", ["oddanie"] = "ODDANIE",
        };
        /// <summary>Ostatnio pokazana liczba każdego zasobu — żeby przy zmianie liczba na chwilę rozjarzyła się (więcej złotem, mniej czerwienią).</summary>
        sealed class Ostatnia { public double n, t, roznica; public bool wiecej; }
        /// <summary>Oprawa (etap 3): napisy „+N” / „–N” w pamięci (bez składania w każdej klatce).</summary>
        static readonly Dictionary<double, string> NAPISY_ZMIAN = new Dictionary<double, string>();
        static string napisZmiany(double d)
        {
            if (!NAPISY_ZMIAN.TryGetValue(d, out var t)) { t = (d > 0 ? "+" : "–") + S(Math.Abs(d)); if (NAPISY_ZMIAN.Count < 512) NAPISY_ZMIAN[d] = t; }
            return t;
        }
        static readonly Dictionary<string, Ostatnia> ostatnie = new Dictionary<string, Ostatnia>();

        // ------------------------------------------------------------------ pamięć podręczna (8.11: wydajność)

        /// <summary>Prostokąt logiczny w pikselach urządzenia przy transformacji `t` (tylko skala i przesunięcie), z zapasem.</summary>
        static (double X, double Y, double W, double H) wPikselach(DOMMatrix t, double x, double y, double w, double h, double zapas)
        {
            double X = Math.Floor(x * t.a + t.e) - zapas, Y = Math.Floor(y * t.d + t.f) - zapas;
            double X1 = Math.Ceiling((x + w) * t.a + t.e) + zapas, Y1 = Math.Ceiling((y + h) * t.d + t.f) + zapas;
            return (X, Y, Math.Max(1, X1 - X), Math.Max(1, Y1 - Y));
        }

        /// <summary>Odbitka w pikselach urządzenia: płótno i jego lewy górny róg na ekranie.</summary>
        sealed class Odbitka { public IPlotno c = null!; public string klucz = ""; public double X, Y; }
        static Odbitka? okladkaCien;

        /// <summary>
        /// Okładka z cieniem pod księgą. Cień (rozmycie 18 px) liczył się w każdej klatce na całej księdze — teraz raz na
        /// układ: okładka z cieniem leży w pamięci w pikselach ekranu, a klatka tylko ją kopiuje.
        /// </summary>
        static Odbitka? okladkaZCieniem(IPlotno ctx, Obszar k, double oprawa)
        {
            double x = k.x - oprawa, y = k.y - oprawa, w = k.w + oprawa * 2, h = k.h + oprawa * 2 + 14;
            var t = ctx.getTransform();
            if (t.b != 0 || t.c != 0)
            {
                ctx.save();
                ctx.shadowColor = "rgba(0,0,0,0.75)"; ctx.shadowBlur = 20; ctx.shadowOffsetY = 6;
                ctx.drawImage(okladka(k.w, k.h, oprawa), x, y, w, h);
                ctx.restore();
                return null;
            }
            var r = wPikselach(t, x, y, w, h, 48);
            var klucz = $"{S(x)},{S(y)},{S(w)},{S(h)},{S(t.a)},{S(t.d)},{S(t.e)},{S(t.f)}";
            if (okladkaCien == null || okladkaCien.klucz != klucz)
            {
                var c = okladkaCien?.c ?? Plotno.Nowe((int)r.W, (int)r.H);
                c.width = (int)r.W; c.height = (int)r.H;
                var g = c.getContext("2d");
                g.setTransform(t.a, 0, 0, t.d, t.e - r.X, t.f - r.Y);
                g.shadowColor = "rgba(0,0,0,0.75)"; g.shadowBlur = 20; g.shadowOffsetY = 6;
                g.drawImage(okladka(k.w, k.h, oprawa), x, y, w, h);
                okladkaCien = new Odbitka { c = c, klucz = klucz, X = r.X, Y = r.Y };
            }
            ctx.save();
            ctx.setTransform(1, 0, 0, 1, 0, 0);
            ctx.drawImage(okladkaCien.c, okladkaCien.X, okladkaCien.Y);
            ctx.restore();
            return okladkaCien;
        }

        /// <summary>Czyści pamięć księgi (testy obrazu: następna klatka liczy wszystko od nowa).</summary>
        public static void wyczyscPamiecKsiegi() { okladkaCien = null; }

        // ------------------------------------------------------------------ nisze ról

        /// <summary>Gotycki łuk niszy: pionowe boki, ostry szczyt.</summary>
        static Path2D lukNiszy(double x, double y0, double y1, double a)
        {
            var p = new Path2D();
            p.moveTo(x - a, y1);
            p.lineTo(x - a, y0 + a * 0.95);
            p.quadraticCurveTo(x - a, y0 + a * 0.16, x, y0);
            p.quadraticCurveTo(x + a, y0 + a * 0.16, x + a, y0 + a * 0.95);
            p.lineTo(x + a, y1);
            p.closePath();
            return p;
        }

        /// <summary>Lakowa pieczęć o nierównym brzegu (środek i promień), barwy krwi albo szarego popiołu.</summary>
        static void pieczec(IPlotno ctx, double x, double y, double r, bool zywa, int ziarno)
        {
            ctx.save();
            ctx.shadowColor = "rgba(0,0,0,0.6)"; ctx.shadowBlur = 4; ctx.shadowOffsetY = 1.5;
            ctx.beginPath();
            for (int i = 0; i <= 14; i++)
            {
                double kat = (i / 14.0) * Math.PI * 2, rr = r * (0.9 + 0.1 * los(i * 17 + ziarno));
                if (i == 0) ctx.moveTo(x + JsM.Cos(kat) * rr, y + JsM.Sin(kat) * rr); else ctx.lineTo(x + JsM.Cos(kat) * rr, y + JsM.Sin(kat) * rr);
            }
            ctx.closePath();
            var lak = ctx.createRadialGradient(x - r * 0.3, y - r * 0.3, 1, x, y, r * 1.2);
            lak.addColorStop(0, zywa ? "#e0442c" : "#8a7c72"); lak.addColorStop(1, zywa ? "#5e0a06" : "#3e3530");
            ctx.fillStyle = lak; ctx.fill();
            ctx.shadowColor = "transparent";
            ctx.strokeStyle = zywa ? "rgba(255,190,160,0.45)" : "rgba(220,210,200,0.3)"; ctx.lineWidth = 0.8;
            ctx.beginPath(); ctx.arc(x, y, r * 0.7, 0, Math.PI * 2); ctx.stroke();
            ctx.restore();
        }

        /// <summary>Nisza roli: ogień albo popiół, iskry, błoto, postać; żelazna rama, pieczęć z liczbą, kropki ludzi, nazwa.</summary>
        static void nisza(IPlotno ctx, Sim sim, (string rola, double x, double y, double rx, double ry) m, int i, List<Creature> lud, int zazn,
            IReadOnlyCollection<double> zaznaczeni, bool pod, double naglowek, double czas)
        {
            var ile = lud.Count;
            double a = m.rx, y0 = m.y - m.ry, y1 = m.y + m.ry, wys = y1 - y0;
            var luk = lukNiszy(m.x, y0, y1, a);
            var ruch = Nastroj.wolnoRuszac();
            var plomien = ile > 0;
            var f = ruch ? 0.86 + 0.14 * JsM.Sin(czas * 0.0041 + i * 1.7) * JsM.Sin(czas * 0.0013 + i) : 0.92;
            // tło: piekielny ogień od dołu albo zimny popiół
            var g = ctx.createRadialGradient(m.x, y1 + a * 0.2, a * 0.1, m.x, y1, wys * 1.05);
            if (plomien)
            {
                g.addColorStop(0, Barwa.Rgba(255, 168, 76, (pod ? 1 : 0.92) * f)); g.addColorStop(0.3, Barwa.Rgba(220, 78, 24, 0.82 * f));
                g.addColorStop(0.64, "rgba(72,18,8,0.95)"); g.addColorStop(1, "rgba(16,6,4,1)");
            }
            else { g.addColorStop(0, "rgba(96,90,86,0.75)"); g.addColorStop(0.5, "rgba(36,32,30,0.95)"); g.addColorStop(1, "rgba(12,10,9,1)"); }
            ctx.save();
            ctx.fillStyle = g; ctx.fill(luk);
            ctx.save(); ctx.clip(luk);
            if (plomien && ruch)
            {
                // iskry lecą w górę
                for (int j = 0; j < 6; j++)
                {
                    var faza = (czas * 0.00032 + los(i * 31 + j)) % 1;
                    double ex = m.x + (los(i * 17 + j * 5) - 0.5) * a * 1.5 + JsM.Sin(czas * 0.003 + j) * a * 0.08, ey = y1 - faza * wys * 0.95;
                    ctx.fillStyle = Barwa.Rgba(255, 196, 110, 0.85 * (1 - faza));
                    ctx.beginPath(); ctx.arc(ex, ey, Math.Max(0.7, a * 0.035), 0, Math.PI * 2); ctx.fill();
                }
            }
            // błoto pod stopami
            ctx.fillStyle = "rgba(18,7,3,0.8)";
            ctx.beginPath(); ctx.ellipse(m.x, y1 - wys * 0.02, a * 0.86, wys * 0.07, 0, 0, Math.PI * 2); ctx.fill();
            var wzor = lud.FirstOrDefault(c => zaznaczeni.Contains(c.id)) ?? lud.FirstOrDefault();
            if (wzor != null)
            {
                ctx.save();
                ctx.translate(m.x, y1 - wys * 0.05);
                Figury.rysujPostac(ctx, sim, Druzyna.zastepca(m.rola, wzor), wys * 0.72, czas, "stoi");
                ctx.restore();
            }
            else
            {
                // pusta rola: pęknięcia w popiele
                ctx.strokeStyle = "rgba(10,8,7,0.85)"; ctx.lineWidth = 1.4;
                ctx.beginPath();
                ctx.moveTo(m.x - a * 0.2, y0 + wys * 0.25); ctx.lineTo(m.x + a * 0.05, y0 + wys * 0.45); ctx.lineTo(m.x - a * 0.12, y0 + wys * 0.62); ctx.lineTo(m.x + a * 0.18, y0 + wys * 0.86);
                ctx.moveTo(m.x + a * 0.05, y0 + wys * 0.45); ctx.lineTo(m.x + a * 0.45, y0 + wys * 0.5);
                ctx.stroke();
            }
            ctx.restore();
            // rama z żelaza; zaznaczona rola świeci złotem, nisza pod kursorem — żarem
            ctx.lineJoin = "round";
            if (zazn > 0 || pod)
            {
                var t = ruch ? 0.5 + 0.5 * JsM.Sin(czas * 5e-3) : 1;
                ctx.shadowColor = zazn > 0 ? Barwa.Rgba(255, 200, 96, 0.6 + 0.3 * t) : "rgba(255,120,48,0.75)"; ctx.shadowBlur = zazn > 0 ? 9 + 5 * t : 10;
            }
            ctx.strokeStyle = "#0b0706"; ctx.lineWidth = 3.4; ctx.stroke(luk);
            ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
            if (zazn > 0)
            {
                var zl = ctx.createLinearGradient(m.x - a, y0, m.x + a, y1);
                zl.addColorStop(0, "#fbe39c"); zl.addColorStop(0.5, "#c08a32"); zl.addColorStop(1, "#f4d27c");
                ctx.strokeStyle = zl; ctx.lineWidth = 1.8;
            }
            else { ctx.strokeStyle = pod ? "rgba(255,170,100,0.95)" : "rgba(156,138,122,0.8)"; ctx.lineWidth = 1.3; }
            ctx.stroke(luk);
            // zwornik łuku
            ctx.fillStyle = zazn > 0 ? "#f4d27c" : "#8a7262";
            ctx.beginPath(); ctx.moveTo(m.x, y0 - 3.5); ctx.lineTo(m.x + 3, y0); ctx.lineTo(m.x, y0 + 3.5); ctx.lineTo(m.x - 3, y0); ctx.closePath(); ctx.fill();
            // pieczęć z liczbą
            double lr = Math.Max(8.5, naglowek * 0.6), lx = m.x + a * 0.92, ly = y0 + a * 0.95;
            pieczec(ctx, lx, ly, lr, ile > 0, i * 101);
            napis(ctx, S(ile), lx, ly + lr * 0.42, lr * 1.2, rgbA(KOSC, ile > 0 ? 1 : 0.7), Ink.SERIF, "center", waga: "600");
            // kropki — po jednej na każdego: zaznaczony złoty, ranny czerwony
            var py = y1 + Math.Max(5, naglowek * 0.34);
            if (ile > 0 && ile <= 12)
            {
                double odst = Math.Min(8, a * 1.8 / Math.Max(1, ile)), rp = Math.Max(1.6, Math.Min(2.6, odst * 0.32));
                var px0 = m.x - (ile - 1) * odst / 2;
                for (int j = 0; j < ile; j++)
                {
                    var c = lud[j];
                    var ranny = c.hp < SLud.maxHp(sim, c) * 0.4;
                    var wyb = zaznaczeni.Contains(c.id);
                    ctx.beginPath(); ctx.arc(px0 + j * odst, py, rp, 0, Math.PI * 2);
                    ctx.fillStyle = wyb ? rgbA(ZLOCIEN, 1) : ranny ? rgbA(CZERWIEN_JASNA, 0.95) : rgbA(KOSC, 0.45);
                    if (wyb) { ctx.shadowColor = "rgba(255,200,96,0.9)"; ctx.shadowBlur = 5; }
                    ctx.fill();
                    ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                }
            }
            // nazwa kapitalikami
            var nazwa = SLud.NAZWA_ROLI_MNOGA[m.rola].ToUpperInvariant();
            Styl kolor = zazn > 0 ? rgbA(ZLOCIEN, 1) : ile == 0 ? rgbA(POPIOL, 0.55) : pod ? rgbA(KOSC, 1) : rgbA(KOSC, 0.85);
            napis(ctx, nazwa, m.x, py + naglowek * 0.95, naglowek * 0.62, kolor, Ink.SERIF_TYTUL, "center", 0.14, maxW: a * 2.6, waga: "600");
            ctx.restore();
        }

        // ------------------------------------------------------------------ księga zwinięta (walka z bossem)

        static readonly string[] ROLE_PASKA = { "robotnik", "pobozny", "rycerz" };
        static readonly string[] ZASOBY_PASKA = { "wiara", "krew", "jedzenie" };

        /// <summary>
        /// Oprawa (etap 2, za flagą VisualConfig.ZwinietaKsiega, domyślnie wyłączone): księga zwinięta do wąskiego paska —
        /// ilu jest z każdej roli (kliknięcie wybiera rolę, jak nisza) i trzy najważniejsze zasoby: wiara, krew, jedzenie.
        /// Żelazo, złoto, oddanie i pieczęć „Nakarm” czekają na koniec walki. (2.12: ten sam grymuar — skóra, żelazo, żar.)
        /// </summary>
        static List<PoleKsiegi> rysujZwinietaKsiege(IPlotno ctx, Sim sim, Plate p, double vh, IReadOnlyCollection<double> zaznaczeni, (double x, double y) kursor, double czas, Urobki urobki)
        {
            var ud = Przyciski.ukladDolu(p, vh); var k = ud.ksiega;
            var pola = new List<PoleKsiegi>();
            ctx.save();
            // grzbiet zamkniętej księgi: skóra, żelazne końce, ciemny welin
            ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = 12; ctx.shadowOffsetY = 3;
            ctx.fillStyle = "#1e0a07";
            zaokraglony(ctx, k.x - 8, k.y - 5, k.w + 16, k.h + 10, 7); ctx.fill();
            ctx.shadowBlur = 0; ctx.shadowColor = "transparent"; ctx.shadowOffsetY = 0;
            ctx.strokeStyle = "rgba(255,120,56,0.3)"; ctx.lineWidth = 1; ctx.stroke();
            var welin = ctx.createLinearGradient(0, k.y, 0, k.y + k.h);
            welin.addColorStop(0, "#45321f"); welin.addColorStop(1, "#2c1f14");
            ctx.fillStyle = welin;
            zaokraglony(ctx, k.x, k.y + 2, k.w, k.h - 4, 4); ctx.fill();
            foreach (var kx in new[] { k.x - 8, k.x + k.w - 6 })
            {
                var zel = ctx.createLinearGradient(kx, 0, kx + 14, 0);
                zel.addColorStop(0, "#5c5652"); zel.addColorStop(1, "#1a1615");
                ctx.fillStyle = zel; ctx.fillRect(kx, k.y - 5, 14, k.h + 10);
            }
            var komorka = k.w / 6;
            var rozm = Math.Max(13, Math.Min(20, k.h * 0.36));
            var yT = k.y + k.h / 2 + rozm * 0.36;
            for (int i = 0; i < ROLE_PASKA.Length; i++)
            {
                var rola = ROLE_PASKA[i];
                var lud = Druzyna.ludRoli(sim, rola); var ile = lud.Count; var zazn = 0;
                foreach (var c in lud) if (zaznaczeni.Contains(c.id)) zazn++;
                var cx = k.x + komorka * (i + 0.5);
                var w1 = napis(ctx, S(ile), cx - komorka * 0.42, yT, rozm, rgbA(ile > 0 ? CZERWIEN_JASNA : POPIOL, 1), Ink.SERIF, waga: "600");
                napis(ctx, SLud.NAZWA_ROLI_MNOGA[rola].ToUpperInvariant(), cx - komorka * 0.42 + w1 + rozm * 0.3, yT - rozm * 0.08, rozm * 0.56,
                    zazn > 0 ? rgbA(ZLOCIEN, 1) : rgbA(KOSC, ile > 0 ? 0.85 : 0.45), Ink.SERIF_TYTUL, rozstrzel: 0.12, maxW: komorka * 0.84 - w1 - rozm * 0.3, waga: "600");
                if (zazn > 0)
                {
                    ctx.strokeStyle = rgbA(ZLOCIEN, 0.95); ctx.lineWidth = 2;
                    ctx.beginPath(); ctx.moveTo(cx - komorka * 0.42, k.y + k.h - 7); ctx.lineTo(cx + komorka * 0.42, k.y + k.h - 7); ctx.stroke();
                }
                pola.Add(new PoleKsiegi { akcja = "rola", rola = rola, x = cx - komorka / 2, y = k.y, w = komorka, h = k.h });
            }
            // kreska żaru między ludem a zasobami
            ctx.strokeStyle = rgbA(ZAR, 0.45); ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(k.x + komorka * 3, k.y + 8); ctx.lineTo(k.x + komorka * 3, k.y + k.h - 8); ctx.stroke();
            double krewMax = GORA.krewMax;
            for (int i = 0; i < ZASOBY_PASKA.Length; i++)
            {
                var z = ZASOBY_PASKA[i];
                var cx = k.x + komorka * (3 + i + 0.5);
                var s = rozm * 1.3;
                var n = z == "wiara" ? Math.Max(0, Math.Floor(sim.wiara - urobki.wLocie("wiara")))
                    : z == "krew" ? Math.Max(0, Math.Floor(sim.krew - urobki.wLocie("krew"))) : Wiadro.porcjiWWiadrach(sim);
                gniazdo(ctx, cx - komorka * 0.3, k.y + k.h / 2, s * 0.56, POSWIATA_ZASOBU[z], 0);
                ikonaZasobu(ctx, z, cx - komorka * 0.3, k.y + k.h / 2, s * 0.8, czas, z == "krew"
                    ? (Math.Min(1, Math.Max(0, sim.krew) / krewMax), false, sim.krew >= krewMax - 0.5) : null);
                if (z == "wiara" || z == "krew") urobki.cele[z] = (cx - komorka * 0.3, k.y + k.h / 2);
                napis(ctx, S(n), cx - komorka * 0.3 + s * 0.68, yT, rozm, rgbA(BARWA_ZASOBU[z], 1), Ink.SERIF, waga: "600");
            }
            ctx.restore();
            return pola;
        }

        // ------------------------------------------------------------------ księga

        /// <summary>Rysuje księgę i zwraca pola do kliknięcia (nisze ról, pieczęć Nakarm).</summary>
        public static List<PoleKsiegi> rysujKsiege(IPlotno ctx, Sim sim, Plate p, double vh, IReadOnlyCollection<double> zaznaczeni, (double x, double y) kursor, double czas, Urobki urobki)
        {
            // oprawa (etap 2, flaga ZwinietaKsiega): w walce z bossem księga zwinięta do wąskiego paska
            if (Przyciski.KsiegaZwinieta) return rysujZwinietaKsiege(ctx, sim, p, vh, zaznaczeni, kursor, czas, urobki);
            var ud = Przyciski.ukladDolu(p, vh); var k = ud.ksiega; var oprawa = ud.oprawa; var u = Przyciski.ukladKsiegi(ud);
            var pola = new List<PoleKsiegi>();
            okladkaZCieniem(ctx, k, oprawa);
            var ruch = Nastroj.wolnoRuszac();
            {
                // żar spod księgi oddycha (na skórze, pod kartami)
                var f = ruch ? 0.5 + 0.5 * JsM.Sin(czas * 0.0017) * JsM.Sin(czas * 0.0029 + 1) : 0.5;
                var zar = ctx.createLinearGradient(0, k.y + k.h + oprawa, 0, k.y + k.h - k.h * 0.35);
                zar.addColorStop(0, Barwa.Rgba(255, 110, 40, 0.06 + 0.08 * f)); zar.addColorStop(1, "rgba(255,110,40,0)");
                ctx.fillStyle = zar; ctx.fillRect(k.x - oprawa + 6, k.y + k.h * 0.6, k.w + oprawa * 2 - 12, k.h * 0.4 + oprawa - 2);
            }

            // ---- lewa karta: Twoi potępieni
            naglowekKarty(ctx, Krag.T("Twój lud", "Twoi potępieni"), u.lewa.x + u.lewa.w / 2, u.lewa.y + u.naglowek * 0.95, u.naglowek, u.lewa.w);
            for (int i = 0; i < u.medaliony.Length; i++)
            {
                var m = u.medaliony[i];
                var lud = Druzyna.ludRoli(sim, m.rola); var zazn = lud.Count(c => zaznaczeni.Contains(c.id));
                var pod = kursor.x >= m.x - m.rx - 4 && kursor.x <= m.x + m.rx + 4 && kursor.y >= m.y - m.ry - 4 && kursor.y <= m.y + m.ry + u.naglowek * 1.4;
                nisza(ctx, sim, m, i, lud, zazn, zaznaczeni, pod, u.naglowek, czas);
                pola.Add(new PoleKsiegi { akcja = "rola", rola = m.rola, x = m.x - m.rx - 6, y = m.y - m.ry - 6, w = m.rx * 2 + 12, h = m.ry * 2 + 12 + u.naglowek * 1.4 });
            }

            // ---- prawa karta: Zasoby
            naglowekKarty(ctx, "Zasoby", u.prawa.x + u.prawa.w / 2, u.prawa.y + u.naglowek * 0.95, u.naglowek, u.prawa.w);
            var R = OLTARZ.rytualy;
            double krewMax = GORA.krewMax, naRytual = new[] { R.modlitwa.krew, R.szal.krew, R.wskrzeszenie.krew, R.ofiaraKrwi.krew, R.ofiaraZycia.krew }.Where(x => x > 0).Min();
            var liczby = new Dictionary<string, double>
            {
                // (oprawa, etap 3: to, co leci do księgi — Visual.LotyZasobow — licznik doliczy, gdy doleci)
                ["wiara"] = Math.Max(0, Math.Floor(sim.wiara - urobki.wLocie("wiara") - Visual.LotyZasobow.WLocie("wiara"))),
                ["krew"] = Math.Max(0, Math.Floor(sim.krew - urobki.wLocie("krew") - Visual.LotyZasobow.WLocie("krew"))),
                ["jedzenie"] = Math.Max(0, Wiadro.porcjiWWiadrach(sim) - Visual.LotyZasobow.WLocie("jedzenie")),
                ["zelazo"] = Math.Max(0, sim.zelazo - urobki.wLocie("zelazo")),
                ["zloto"] = Math.Max(0, sim.zloto - urobki.wLocie("zloto")),
            };
            Obszar? obszarKrwi = null, obszarOddania = null;
            var klan = Pielgrzymka.najwierniejsza(sim); var oddanie = klan != null ? klan.devotion : 0; var dosc = oddanie > PIELGRZYMKA.oddanieNacji;
            foreach (var z in new[] { "wiara", "krew", "jedzenie", "zelazo", "zloto", "oddanie" })
            {
                var m = u.zasoby[z];
                var lot = z == "jedzenie" || z == "oddanie" ? null : z; var blysk = lot != null ? urobki.blysk(lot, czas) : 0;
                double rs = m.s / 2, tx = m.x + rs + Math.Max(6, rs * 0.42);
                // gniazdo i ikona (okruchy i loty zasobów lecą do gniazda)
                gniazdo(ctx, m.x, m.y, rs, POSWIATA_ZASOBU[z], z == "oddanie" ? (dosc ? 0.5 : 0) : blysk);
                if (z == "oddanie") ikonaOddania(ctx, m.x, m.y + rs * 0.04, m.s * 0.74, oddanie, dosc, czas);
                else
                {
                    ikonaZasobu(ctx, z, m.x, m.y + (z == "krew" ? rs * 0.02 : 0), m.s * 0.74, czas, z == "krew"
                        ? (Math.Min(1, Math.Max(0, sim.krew) / krewMax), sim.krew < naRytual, sim.krew >= krewMax - 0.5) : null);
                    urobki.cele[z] = (m.x, m.y);
                }
                // podpis kapitalikami i liczba
                var szerTekstu = m.szer;
                // (podpis i liczba trochę nad środkiem gniazda — pod liczbą krwi mieści się pasek)
                napis(ctx, NAPIS_ZASOBU[z], tx, m.y - m.pismo * 0.6, Math.Max(9.5, m.pismo * 0.47), rgbA(POPIOL, 1), Ink.SERIF_TYTUL, rozstrzel: 0.15, maxW: szerTekstu, waga: "600");
                var yL = m.y + m.pismo * 0.38;
                if (z == "oddanie")
                {
                    var ile = $"{S(Math.Floor(oddanie * 100))}%";
                    var wO = napis(ctx, ile, tx, yL, m.pismo, rgbA(BARWA_ZASOBU[z], 1), Ink.SERIF, waga: "600", cien: dosc ? (Styl?)"rgba(255,200,90,0.85)" : "rgba(0,0,0,0.85)", cienR: dosc ? 9 : 3);
                    // dopisek (kto wierzy, od ilu pielgrzymka) — w dymku po najechaniu
                    obszarOddania = new Obszar(m.x - rs, m.y - rs, rs * 2 + Math.Max(6, rs * 0.42) + Math.Max(wO, szerTekstu * 0.6), rs * 2);
                    continue;
                }
                var n = liczby[z];
                ostatnie.TryGetValue(z, out var byla);
                if (byla == null || byla.n != n) ostatnie[z] = new Ostatnia { n = n, t = byla != null ? czas : -1e9, wiecej = byla == null || n > byla.n, roznica = byla != null ? n - byla.n : 0 };
                var st = ostatnie[z];
                // oprawa (etap 3): licznik pulsuje przy zmianie (1,0 → 1,2 → 1,0 w 200 ms)
                var uderzenie = Visual.Uderzenie.Aktywne;
                var kPuls = uderzenie ? (czas - st.t) / Visual.VisualConfig.Uderzenia.PulsMs : 1;
                var zar = ruch ? Math.Max(0, 1 - (czas - st.t) / NASTROJ.liczbaZar) : 0;
                Styl? blaskLiczby = blysk > 0 ? (z == "krew" ? Barwa.Rgba(255, 70, 50, blysk) : Barwa.Rgba(255, 214, 110, blysk))
                    : zar > 0 ? (st.wiecej ? Barwa.Rgba(255, 200, 100, 0.95 * zar) : Barwa.Rgba(255, 50, 32, 0.95 * zar)) : null;
                var podbicie = blysk > 0 ? 1 + (OKRUCH.podbicie - 1) * blysk * blysk : 1;
                if (kPuls >= 0 && kPuls < 1) podbicie *= 1 + (Visual.VisualConfig.Uderzenia.PulsSkala - 1) * Math.Sin(kPuls * Math.PI);
                var wLiczby = napis(ctx, S(n), tx, yL, m.pismo * podbicie, rgbA(BARWA_ZASOBU[z], 1), Ink.SERIF, waga: "600", cien: blaskLiczby ?? (Styl?)"rgba(0,0,0,0.85)", cienR: blaskLiczby != null ? 11 : 3);
                // oprawa (etap 3): „+N” / „–N” przy liczbie — unosi się i gaśnie (drobne zmiany modlitwy bez napisu)
                var progZ = z == "wiara" ? Visual.VisualConfig.Uderzenia.ProgWiary : z == "krew" ? Visual.VisualConfig.Uderzenia.ProgKrwi : Visual.VisualConfig.Uderzenia.ProgJedzenia;
                var kZm = (czas - st.t) / Visual.VisualConfig.Uderzenia.ZmianaMs;
                if (uderzenie && kZm >= 0 && kZm < 1 && Math.Abs(st.roznica) >= progZ)
                {
                    var a = Math.Min(1, kZm * 10) * (1 - kZm * kZm);
                    napis(ctx, napisZmiany(st.roznica), tx + wLiczby + m.pismo * 0.25, yL - m.pismo * (0.08 + 0.45 * kZm), m.pismo * 0.62,
                        st.roznica > 0 ? rgbA(BARWA_ZASOBU[z], a) : rgbA(CZERWIEN_JASNA, a), Ink.SERIF, waga: "600");
                }
                if (z == "krew")
                {
                    // pasek krwi do pełna pod liczbą; kreska — tyle trzeba na najtańszy rytuał
                    double bh = Math.Max(3, m.pismo * 0.16), bx = tx, bw = Math.Max(16, szerTekstu), by = Math.Min(yL + Math.Max(3.5, m.pismo * 0.22), m.y + rs - bh);
                    if (bw >= 16)
                    {
                        var poz = Math.Min(1, Math.Max(0, sim.krew) / krewMax);
                        bool pelna = sim.krew >= krewMax - 0.5, malo = sim.krew < naRytual;
                        var puls = ruch ? 0.5 + 0.5 * JsM.Sin(czas * 0.006) : 0.7;
                        ctx.save();
                        ctx.beginPath(); ctx.roundRect(bx, by, bw, bh, bh / 2);
                        ctx.fillStyle = "rgba(8,3,2,0.85)"; ctx.fill();
                        ctx.strokeStyle = malo ? Barwa.Rgba(255, 60, 40, 0.35 + 0.5 * puls) : "rgba(176,124,70,0.45)"; ctx.lineWidth = 0.8; ctx.stroke();
                        if (poz > 0)
                        {
                            if (pelna) { ctx.shadowColor = Barwa.Rgba(255, 80, 56, 0.6 + 0.3 * puls); ctx.shadowBlur = 7; }
                            ctx.beginPath(); ctx.roundRect(bx, by, Math.Max(bh, bw * poz), bh, bh / 2);
                            var gk = ctx.createLinearGradient(bx, 0, bx + bw, 0);
                            gk.addColorStop(0, "#6e0a06"); gk.addColorStop(1, "#ff4a32");
                            ctx.fillStyle = gk; ctx.fill();
                            ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                        }
                        var xp = bx + bw * Math.Min(1, naRytual / krewMax);
                        ctx.strokeStyle = rgbA(KOSC, 0.85); ctx.lineWidth = 1;
                        ctx.beginPath(); ctx.moveTo(xp, by - 2); ctx.lineTo(xp, by + bh + 2); ctx.stroke();
                        ctx.restore();
                    }
                    obszarKrwi = new Obszar(m.x - rs, m.y - rs, Math.Max(rs * 2, bx + bw - (m.x - rs)), rs * 2);
                }
            }
            {
                // pieczęć „+” przy gnieździe jedzenia — Nakarm
                var n = u.nakarm; var stac = Moce.affordable(sim, "zasiej", "grzyb"); var pod = Math.Sqrt(Math.Pow(kursor.x - n.x, 2) + Math.Pow(kursor.y - n.y, 2)) <= n.r + 4;
                var r = n.r * (pod ? 1.14 : 1);
                if (pod && stac) { ctx.save(); ctx.shadowColor = "rgba(255,90,50,0.9)"; ctx.shadowBlur = 10; ctx.fillStyle = "rgba(0,0,0,0.01)"; ctx.beginPath(); ctx.arc(n.x, n.y, r, 0, Math.PI * 2); ctx.fill(); ctx.restore(); }
                pieczec(ctx, n.x, n.y, r, stac, 7);
                ctx.save();
                ctx.strokeStyle = stac ? "#fde4cc" : "rgba(230,214,200,0.7)"; ctx.lineWidth = Math.Max(1.8, r * 0.22); ctx.lineCap = "round";
                ctx.beginPath(); ctx.moveTo(n.x - r * 0.42, n.y); ctx.lineTo(n.x + r * 0.42, n.y); ctx.moveTo(n.x, n.y - r * 0.42); ctx.lineTo(n.x, n.y + r * 0.42); ctx.stroke();
                ctx.restore();
                pola.Add(new PoleKsiegi { akcja = "nakarm", x = n.x - n.r - 5, y = n.y - n.r - 5, w = n.r * 2 + 10, h = n.r * 2 + 10 });
                if (pod)
                {
                    var c = Moce.cost("zasiej", "grzyb");
                    dymek(ctx, n.x, k.y - oprawa - 34, new List<(string, (double, double, double)?)>
                    {
                        ("Nakarm — dosyp jedzenia do wiadra", null),
                        (stac ? $"kosztuje {S(c.krew)} krwi" : $"nie stać cię — trzeba {S(c.krew)} krwi", stac ? ATRAMENT : CZERWIEN),
                    }, Math.Max(13, u.naglowek * 0.78));
                }
            }
            // dymek nad oddaniem: ile wierzy najwierniejsza nacja i od ilu rusza pielgrzymka
            if (obszarOddania is { } oo && kursor.x >= oo.x && kursor.x <= oo.x + oo.w && kursor.y >= oo.y && kursor.y <= oo.y + oo.h)
            {
                var prog = S(Math.Floor(PIELGRZYMKA.oddanieNacji * 100 + 0.5));
                dymek(ctx, oo.x + oo.w / 2, k.y - oprawa - 34, new List<(string, (double, double, double)?)>
                {
                    ($"oddanie: {S(Math.Floor(oddanie * 100))}%", null),
                    (klan == null ? "nikt nie wierzy" : dosc ? "wierni idą do krypty" : $"pielgrzymka rusza od {prog}%", dosc ? ZLOCIEN : ATRAMENT),
                }, Math.Max(13, u.naglowek * 0.78));
            }
            // dymek nad krwią
            if (obszarKrwi is { } ok && kursor.x >= ok.x && kursor.x <= ok.x + ok.w && kursor.y >= ok.y && kursor.y <= ok.y + ok.h)
            {
                double krew = Math.Floor(Math.Max(0, sim.krew)); bool pelna = sim.krew >= krewMax - 0.5, malo = sim.krew < naRytual;
                dymek(ctx, ok.x + ok.w / 2, k.y - oprawa - 34, new List<(string, (double, double, double)?)>
                {
                    ($"krew: {S(krew)} z {S(krewMax)}", null),
                    (pelna ? "pełna — nadmiar przepada" : malo ? $"za mało na rytuał ({S(naRytual)})" : "płynie z każdej śmierci", pelna || malo ? CZERWIEN : ATRAMENT),
                }, Math.Max(13, u.naglowek * 0.78));
            }
            return pola;
        }
    }
}
