// Port: alpha-1/src/render/ksiega.ts — księga pod płytą (Alpha 1): lewa karta — lud (trzy role), prawa — zasoby, przy
// jedzeniu plakietka racji. Zwraca pola do kliknięcia.
//
// 2.12 — wygląd księgi. Prośby użytkownika: „zmień i ulepsz dużo bardziej w klimacie gry wygląd tej głównej książki
// i informacji na niej, wszystko łącznie z ikonkami zmodernizuj”, a potem: „książka ma być łatwa w odczycie, prosta, bez
// dużej ilości specjalnych efektów”. Księga jest więc ciemna jak reszta gry, ale płaska i spokojna: oprawa z cienką
// ramką, dwie gładkie karty, wyraźne pismo (kroje Tekst i Tytuł, bez przechyłu), jeden akcent — czerwień odznak i krwi.
// - Lewa karta „Twoi potępieni”: trzy proste ramki z postacią roli, w rogu odznaka z liczbą, pod spodem nazwa;
//   zaznaczona rola ma złotą ramkę, ramka pod kursorem jaśnieje, pusta rola jest przygaszona.
// - Prawa „Zasoby”: ikona, nazwa i liczba w dwóch kolumnach; pod krwią cienki pasek do pełna z kreską progu rytuału.
//   Ikony płaskie, z ciemnym obrysem — w stylu młotka obok księgi.
// - Dymki: ciemne tabliczki z cienką ramką.
// Bez poświat i iskier. Oprawa i karty rysują się raz na rozmiar i leżą w pamięci.
//
// 7.12 — prośba użytkownika: „ulepsz wygląd książki. Ma wyglądać realistycznie, na poniszczoną, lekko zwęgloną,
// z pergaminu. Jak najbardziej ma oddawać mroczny kontekst tej gry”. Otwarta księga w skórzanej oprawie, karty
// z poniszczonego pergaminu z nadpalonymi brzegami i zaschniętą krwią (KsiegaPergamin.cs); pismo na kartach atramentem,
// nagłówki czerwienią rubryk, postacie ról narysowane wprost na karcie, odznaki i plakietka racji. Dymki
// i zwinięta księga zostały ciemne.
//
// 21.12 — prośba użytkownika, z obrazkiem: „Zmień aktualny wygląd księgi na tą”. Księga ludu jest rysunkiem użytkownika
// (KsiegaObraz.cs): ciemnoczerwona oprawa, gładkie beżowe karty z czarnym obrysem; na lewej karcie czerwony nagłówek
// i godła ról po skosie (pierścienie ociekające smołą), na prawej „zasoby” małą literą z ikonami z obrazka w dwóch
// kolumnach. Pergamin (KsiegaPergamin.cs) został w księdze atlasu.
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

namespace Trzewia.Rysunek
{
    /// <summary>Pole księgi do kliknięcia: 'rola' (ramka roli), 'racje' (7.12 — okno racji) albo 'kartka' (róg strony).</summary>
    public sealed class PoleKsiegi { public string akcja = ""; public string? rola; public double x, y, w, h; }

    public static partial class Ksiega
    {
        // ------------------------------------------------------------------ paleta: mało barw, dużo kontrastu

        /// <summary>Atrament (sepia) — pismo odręczne (`pismo`).</summary>
        public static readonly (double r, double g, double b) ATRAMENT = (44, 28, 16);
        /// <summary>Kość — pismo w dymkach i na zwiniętej księdze (na kartach z pergaminu — INK, KsiegaPergamin.cs).</summary>
        static readonly (double r, double g, double b) TEKST = (238, 226, 200);
        /// <summary>Przygaszone podpisy (nazwy zasobów, pusta rola).</summary>
        static readonly (double r, double g, double b) TEKST_SLABY = (196, 178, 148);
        /// <summary>Kreski i ramki.</summary>
        static readonly (double r, double g, double b) LINIA = (122, 96, 70);
        /// <summary>Złoto zaznaczenia.</summary>
        static readonly (double r, double g, double b) ZLOCIEN = (230, 188, 96);
        /// <summary>Krew — ostrzeżenia (w dymkach jaśniejsza, bo tło ciemne).</summary>
        static readonly (double r, double g, double b) CZERWIEN = (150, 26, 16);
        static readonly (double r, double g, double b) CZERWIEN_JASNA = (236, 104, 86);
        /// <summary>Ciemny obrys płaskich ikon (jak u młotka obok księgi).</summary>
        const string OBRYS = "#2a2023";
        /// <summary>Barwy liczb zasobów.</summary>
        static readonly Dictionary<string, (double r, double g, double b)> BARWA_ZASOBU = new Dictionary<string, (double, double, double)>
        {
            ["wiara"] = (240, 204, 112), ["krew"] = (236, 104, 86), ["jedzenie"] = (232, 178, 120), ["zelazo"] = (204, 214, 228), ["zloto"] = (244, 206, 98), ["oddanie"] = (238, 226, 200),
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

        /// <summary>
        /// Prosty napis krojem `kroj` (`waga` — np. "600"): bez przechyłu i cieni; za szeroki (`maxW`) ściska się
        /// w poziomie. Zwraca szerokość.
        /// </summary>
        internal static double napis(IPlotno ctx, string t, double x, double y, double rozmiar, Styl barwa, string kroj, string align = "left", double? maxW = null, string waga = "")
        {
            ctx.save();
            ctx.font = $"{waga}{(waga != "" ? " " : "")}{S(rozmiar)}px {kroj}";
            ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            var szer = ctx.measureText(t).width;
            var skala = maxW is { } mw && mw > 0 && szer > mw ? mw / szer : 1;
            var x0 = align == "center" ? x - szer * skala / 2 : align == "right" ? x - szer * skala : x;
            ctx.translate(x0, y);
            if (skala < 1) ctx.scale(skala, 1);
            ctx.fillStyle = barwa;
            ctx.fillText(t, 0, 0);
            ctx.restore();
            return szer * skala;
        }

        /// <summary>
        /// Nagłówek karty: krojem Tytuł, czerwienią rubryk (7.12 — karty z pergaminu), pod spodem cienka kreska atramentem
        /// z kropkami na końcach.
        /// </summary>
        public static void naglowekKarty(IPlotno ctx, string tekst, double x, double y, double rozmiar, double szerKarty)
        {
            var w = napis(ctx, tekst, x, y, rozmiar, rgbA(RUBRYKA, 0.95), Ink.SERIF_TYTUL, "center", szerKarty * 0.9);
            var d = Math.Min(szerKarty * 0.45, w / 2 + rozmiar * 0.8);
            double yl = y + rozmiar * 0.42;
            ctx.save();
            ctx.strokeStyle = rgbA(LINIA_K, 0.75); ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(x - d, yl); ctx.lineTo(x + d, yl); ctx.stroke();
            ctx.fillStyle = rgbA(LINIA_K, 0.85);
            foreach (var kx in new[] { x - d - 3, x + d + 3 }) { ctx.beginPath(); ctx.arc(kx, yl, 1.3, 0, Math.PI * 2); ctx.fill(); }
            ctx.restore();
        }

        /// <summary>Czerwień nagłówków na obrazku księgi (21.12).</summary>
        static readonly (double r, double g, double b) CZERWIEN_NAGLOWKA = (196, 8, 8);

        /// <summary>
        /// (21.12) Nagłówek karty jak na obrazku księgi: czerwony napis krojem Tytuł, pod nim czerwona kreska zagięta
        /// na końcach w dół.
        /// </summary>
        static void naglowekKsiegi(IPlotno ctx, string tekst, double x, double y, double rozmiar, double maxW)
        {
            var barwa = rgbA(CZERWIEN_NAGLOWKA, 1);
            var w = napis(ctx, tekst, x, y, rozmiar, barwa, Ink.SERIF_TYTUL, "center", maxW);
            double d = w / 2 + rozmiar * 0.2, yl = y + rozmiar * 0.32, hak = rozmiar * 0.28;
            ctx.save();
            ctx.strokeStyle = barwa; ctx.lineWidth = Math.Max(1.4, rozmiar * 0.1); ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.beginPath(); ctx.moveTo(x - d, yl); ctx.lineTo(x + d, yl); ctx.stroke();
            foreach (var kier in new double[] { -1, 1 })
            {
                double kx = x + kier * d;
                ctx.beginPath(); ctx.moveTo(kx, yl - hak * 0.55); ctx.quadraticCurveTo(kx + kier * hak * 0.15, yl, kx, yl + hak); ctx.stroke();
            }
            ctx.restore();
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

        // ------------------------------------------------------------------ ikony (płaskie, z ciemnym obrysem)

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
        /// Ikony zasobów (też w locie do księgi — Visual/LotyZasobow.cs), płaskie, z ciemnym obrysem: wiara — złoty krzyż,
        /// krew — kropla napełniona do poziomu krwi, jedzenie — udziec, żelazo — sztabka, złoto — samorodek.
        /// </summary>
        public static void ikonaZasobu(IPlotno ctx, string rodzaj, double x, double y, double s, double teraz, (double poziom, bool malo, bool pelna)? krew = null)
        {
            // (21.12) ikony z obrazka księgi użytkownika (dane/grafika/ksiega): złoty krzyż, kropla krwi, jabłko, srebrne
            // i złote monety; udziec i surowe mięso — dalej z kreski
            if (ikonaZObrazka(ctx, rodzaj, x, y, s)) return;
            ctx.save();
            ctx.translate(x, y);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.strokeStyle = OBRYS; ctx.lineWidth = Math.Max(1.2, s * 0.075);
            switch (rodzaj)
            {
                case "wiara":
                {
                    double b = s * 0.1;
                    ctx.beginPath();
                    ctx.moveTo(-b, -s * 0.46); ctx.lineTo(b, -s * 0.46); ctx.lineTo(b, -s * 0.24); ctx.lineTo(s * 0.3, -s * 0.24); ctx.lineTo(s * 0.3, -s * 0.05);
                    ctx.lineTo(b, -s * 0.05); ctx.lineTo(b, s * 0.46); ctx.lineTo(-b, s * 0.46); ctx.lineTo(-b, -s * 0.05); ctx.lineTo(-s * 0.3, -s * 0.05);
                    ctx.lineTo(-s * 0.3, -s * 0.24); ctx.lineTo(-b, -s * 0.24); ctx.closePath();
                    ctx.fillStyle = "#f0c24e"; ctx.fill(); ctx.stroke();
                    break;
                }
                case "krew":
                {
                    var k = krew ?? (1, false, false);
                    sciezkaKropli(ctx, s);
                    ctx.fillStyle = "#6e2219"; ctx.fill();
                    ctx.save(); sciezkaKropli(ctx, s); ctx.clip();
                    var top = s * 0.47 - s * 0.93 * Math.Max(0, Math.Min(1, k.poziom));
                    ctx.fillStyle = "#e0483a"; ctx.fillRect(-s * 0.4, top, s * 0.8, s);
                    ctx.restore();
                    sciezkaKropli(ctx, s); ctx.stroke();
                    break;
                }
                case "jedzenie":
                {
                    // udziec pod skosem: mięso zwężające się ku kości, kość z dwoma guzami
                    ctx.rotate(-0.78); ctx.translate(0, -s * 0.04);
                    ctx.fillStyle = "#f1e5cd";
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.34, s * 0.04); ctx.fill(); ctx.stroke();
                    foreach (var d in new double[] { -1, 1 }) { ctx.beginPath(); ctx.arc(d * s * 0.07, s * 0.42, s * 0.075, 0, Math.PI * 2); ctx.fill(); ctx.stroke(); }
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.3, s * 0.04); ctx.fill();
                    ctx.beginPath();
                    ctx.moveTo(-s * 0.07, s * 0.14);
                    ctx.bezierCurveTo(-s * 0.3, s * 0.02, -s * 0.36, -s * 0.18, -s * 0.28, -s * 0.33);
                    ctx.bezierCurveTo(-s * 0.18, -s * 0.5, s * 0.18, -s * 0.5, s * 0.28, -s * 0.33);
                    ctx.bezierCurveTo(s * 0.36, -s * 0.18, s * 0.3, s * 0.02, s * 0.07, s * 0.14);
                    ctx.closePath();
                    ctx.fillStyle = "#c8693a"; ctx.fill(); ctx.stroke();
                    break;
                }
                case "jablko":
                {
                    // (6.12) jabłko z zapasów w krypcie: czerwone, z ogonkiem i listkiem
                    ctx.beginPath();
                    ctx.moveTo(0, -s * 0.24);
                    ctx.bezierCurveTo(s * 0.22, -s * 0.42, s * 0.5, -s * 0.24, s * 0.4, s * 0.08);
                    ctx.bezierCurveTo(s * 0.32, s * 0.36, s * 0.14, s * 0.46, 0, s * 0.38);
                    ctx.bezierCurveTo(-s * 0.14, s * 0.46, -s * 0.32, s * 0.36, -s * 0.4, s * 0.08);
                    ctx.bezierCurveTo(-s * 0.5, -s * 0.24, -s * 0.22, -s * 0.42, 0, -s * 0.24);
                    ctx.closePath();
                    ctx.fillStyle = "#c8432f"; ctx.fill(); ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(-s * 0.18, -s * 0.08, s * 0.07, s * 0.12, -0.4, 0, Math.PI * 2);
                    ctx.fillStyle = "rgba(255,214,190,0.55)"; ctx.fill();
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.22); ctx.lineTo(s * 0.04, -s * 0.44); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(s * 0.04, -s * 0.38); ctx.quadraticCurveTo(s * 0.26, -s * 0.5, s * 0.3, -s * 0.34); ctx.quadraticCurveTo(s * 0.16, -s * 0.28, s * 0.04, -s * 0.38);
                    ctx.fillStyle = "#6f9a3c"; ctx.fill(); ctx.stroke();
                    break;
                }
                case "mieso":
                {
                    // (6.12) surowe mięso: udziec jak przy jedzeniu, ale krwisty — czerwień z jasnymi żyłkami tłuszczu, biała kość
                    // i kropla krwi pod spodem
                    ctx.save();
                    ctx.rotate(-0.78); ctx.translate(0, -s * 0.04);
                    ctx.fillStyle = "#f4ead6";
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.34, s * 0.04); ctx.fill(); ctx.stroke();
                    foreach (var d in new double[] { -1, 1 }) { ctx.beginPath(); ctx.arc(d * s * 0.07, s * 0.42, s * 0.075, 0, Math.PI * 2); ctx.fill(); ctx.stroke(); }
                    ctx.beginPath(); ctx.roundRect(-s * 0.055, s * 0.06, s * 0.11, s * 0.3, s * 0.04); ctx.fill();
                    ctx.beginPath();
                    ctx.moveTo(-s * 0.07, s * 0.14);
                    ctx.bezierCurveTo(-s * 0.32, s * 0.02, -s * 0.38, -s * 0.2, -s * 0.28, -s * 0.35);
                    ctx.bezierCurveTo(-s * 0.16, -s * 0.52, s * 0.16, -s * 0.52, s * 0.28, -s * 0.35);
                    ctx.bezierCurveTo(s * 0.38, -s * 0.2, s * 0.32, s * 0.02, s * 0.07, s * 0.14);
                    ctx.closePath();
                    ctx.fillStyle = "#b3241e"; ctx.fill(); ctx.stroke();
                    // żyłki tłuszczu
                    ctx.strokeStyle = "rgba(246,206,196,0.9)"; ctx.lineWidth = Math.Max(1, s * 0.05);
                    ctx.beginPath(); ctx.moveTo(-s * 0.2, -s * 0.28); ctx.quadraticCurveTo(-s * 0.02, -s * 0.18, s * 0.06, -s * 0.36); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-s * 0.14, -s * 0.04); ctx.quadraticCurveTo(s * 0.06, -s * 0.06, s * 0.2, -s * 0.18); ctx.stroke();
                    ctx.restore();
                    // kropla krwi
                    ctx.beginPath();
                    ctx.moveTo(s * 0.3, s * 0.12);
                    ctx.quadraticCurveTo(s * 0.4, s * 0.28, s * 0.3, s * 0.34);
                    ctx.quadraticCurveTo(s * 0.2, s * 0.28, s * 0.3, s * 0.12);
                    ctx.fillStyle = "#c2281e"; ctx.fill();
                    ctx.lineWidth = Math.Max(1, s * 0.05); ctx.strokeStyle = OBRYS; ctx.stroke();
                    break;
                }
                case "zelazo":
                {
                    // sztabka: jasna góra, ciemniejszy przód i bok
                    var gora = new Path2D(); gora.moveTo(-s * 0.42, -s * 0.04); gora.lineTo(s * 0.06, -s * 0.22); gora.lineTo(s * 0.44, -s * 0.08); gora.lineTo(-s * 0.04, s * 0.1); gora.closePath();
                    var przod = new Path2D(); przod.moveTo(-s * 0.42, -s * 0.04); przod.lineTo(-s * 0.04, s * 0.1); przod.lineTo(-s * 0.04, s * 0.3); przod.lineTo(-s * 0.42, s * 0.16); przod.closePath();
                    var bok = new Path2D(); bok.moveTo(-s * 0.04, s * 0.1); bok.lineTo(s * 0.44, -s * 0.08); bok.lineTo(s * 0.44, s * 0.12); bok.lineTo(-s * 0.04, s * 0.3); bok.closePath();
                    ctx.fillStyle = "#d3dae4"; ctx.fill(gora); ctx.stroke(gora);
                    ctx.fillStyle = "#95a0b0"; ctx.fill(przod); ctx.stroke(przod);
                    ctx.fillStyle = "#6f7a8a"; ctx.fill(bok); ctx.stroke(bok);
                    break;
                }
                case "zloto":
                {
                    // samorodek z jedną jaśniejszą ścianką
                    double[] px = { -0.4, -0.22, 0.04, 0.3, 0.42, 0.3, 0.02, -0.28 }, py = { 0.08, -0.22, -0.32, -0.22, 0, 0.24, 0.32, 0.26 };
                    ctx.beginPath();
                    for (int i = 0; i < px.Length; i++) { if (i == 0) ctx.moveTo(px[i] * s, py[i] * s); else ctx.lineTo(px[i] * s, py[i] * s); }
                    ctx.closePath();
                    ctx.fillStyle = "#f0c24e"; ctx.fill(); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-s * 0.2, -s * 0.18); ctx.lineTo(s * 0.04, -s * 0.27); ctx.lineTo(s * 0.02, -s * 0.04); ctx.closePath();
                    ctx.fillStyle = "#f8dd8a"; ctx.fill();
                    break;
                }
            }
            ctx.restore();
        }

        /// <summary>
        /// (6.12, prośba użytkownika: „gdy nie ma już jabłek, ikonka jedzenia w księdze też ma się zmienić na mięso”) ikona
        /// jedzenia w księdze: przy zapasach w krypcie — jabłko, póki jabłka są, potem surowe mięso; bez zapasów — udziec.
        /// </summary>
        public static string ikonaJedzenia(Sim sim) => !Zapasy.Aktywne(sim) ? "jedzenie" : Mieso.tylkoMieso(sim) ? "mieso" : "jablko";

        /// <summary>Ikona zasobu z obrazka księgi, wpisana w kwadrat `s` (kropla z zaciekami trochę wyższa). false — nie ma.</summary>
        static bool ikonaZObrazka(IPlotno ctx, string rodzaj, double x, double y, double s)
        {
            if (rodzaj is not ("wiara" or "krew" or "jablko" or "zelazo" or "zloto" or "oddanie")) return false;
            var o = KsiegaObraz.Obraz(rodzaj);
            if (o == null) return false;
            var bok = s * (rodzaj == "krew" ? 1.2 : rodzaj == "oddanie" ? 1.05 : 0.95);
            var wys = o.height >= o.width ? bok : bok * o.height / o.width;
            KsiegaObraz.Ikona(ctx, rodzaj, x, y, wys);
            return true;
        }

        /// <summary>Oddanie: zielona pięść z obrazka księgi (21.12); bez obrazka — złożone dłonie napełnione złotem do poziomu oddania.</summary>
        static void ikonaOddania(IPlotno ctx, double x, double y, double s, double oddanie)
        {
            if (ikonaZObrazka(ctx, "oddanie", x, y, s)) return;
            var (obrys, _) = Plyta.zlozoneDlonie();
            var k = s / 100;
            ctx.save();
            ctx.translate(x, y); ctx.scale(k, k); ctx.translate(-50, -50);
            ctx.fillStyle = "#e9dcc0"; ctx.fill(obrys);
            var poziom = 100 * (1 - Math.Max(0, Math.Min(1, oddanie)));
            ctx.save(); ctx.clip(obrys);
            ctx.fillStyle = "#f0c24e"; ctx.fillRect(0, poziom, 100, 100 - poziom);
            ctx.restore();
            ctx.lineJoin = "round"; ctx.strokeStyle = OBRYS; ctx.lineWidth = Math.Max(1.2, s * 0.07) / k; ctx.stroke(obrys);
            ctx.restore();
        }

        // ------------------------------------------------------------------ dymek

        /// <summary>Dymek nad księgą: ciemna tabliczka z cienką ramką.</summary>
        public static void dymek(IPlotno ctx, double x, double yDol, IList<(string t, (double r, double g, double b)? barwa)> linie, double rozmiar)
        {
            ctx.save();
            ctx.font = $"{S(rozmiar)}px {Ink.SERIF}";
            double pad = rozmiar * 0.7, lh = rozmiar * 1.35;
            double w = linie.Max(l => ctx.measureText(l.t).width) + pad * 2, h = linie.Count * lh + pad * 0.8;
            var t = ctx.getTransform();
            var szerEkranu = ctx.width / (t.a != 0 ? t.a : 1);
            double x0 = Math.Max(6, Math.Min(szerEkranu - w - 6, x - w / 2)), y0 = yDol - h;
            zaokraglony(ctx, x0, y0, w, h, 4);
            ctx.fillStyle = "rgba(28,18,12,0.97)"; ctx.fill();
            ctx.strokeStyle = rgbA(LINIA, 1); ctx.lineWidth = 1; ctx.stroke();
            for (int i = 0; i < linie.Count; i++)
            {
                var b = linie[i].barwa;
                Styl kolor = b == null || b.Value == ATRAMENT ? rgbA(TEKST, i == 0 ? 1 : 0.85) : b.Value == CZERWIEN ? rgbA(CZERWIEN_JASNA, 1) : rgbA(b.Value, 1);
                napis(ctx, linie[i].t, x0 + pad, y0 + pad * 0.5 + rozmiar + i * lh, rozmiar, kolor, Ink.SERIF);
            }
            ctx.restore();
        }

        static readonly Dictionary<string, string> NAPIS_ZASOBU = new Dictionary<string, string>
        {
            // (21.12) małą literą — jak na obrazku księgi
            ["wiara"] = "wiara", ["krew"] = "krew", ["jedzenie"] = "jedzenie", ["zelazo"] = "srebro", ["zloto"] = "złoto", ["oddanie"] = "oddanie",
        };
        /// <summary>Ostatnio pokazana liczba każdego zasobu — przy zmianie liczba na chwilę rośnie, obok wznosi się „+N”.</summary>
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
        /// Okładka z delikatnym cieniem pod księgą (oddziela ją od świata za nią) i wierzchnimi kartami rozkładówki `strona`
        /// (−1 — bez nich: kartka się przewraca). Liczona raz na układ i stronę: leży w pamięci w pikselach ekranu, a klatka
        /// tylko ją kopiuje.
        /// </summary>
        static void okladkaZCieniem(IPlotno ctx, Obszar k, double oprawa, int strona) => okladkaZCieniem(ctx, k, oprawa, strona, ref okladkaCien, ziarnaStrony(strona), true);

        static Odbitka? okladkaAtlasu;
        /// <summary>
        /// Otwarta księga atlasu: ta sama oprawa i ten sam pergamin, co księga ludu, ale inne karty (ziarna 53 i 71) i osobna
        /// pamięć — atlas otwarty nad grą nie przelicza okładki księgi ludu w każdej klatce.
        /// </summary>
        public static void ksiegaAtlasu(IPlotno ctx, Obszar k, double oprawa) => okladkaZCieniem(ctx, k, oprawa, 0, ref okladkaAtlasu, (53, 71));

        static void okladkaZCieniem(IPlotno ctx, Obszar k, double oprawa, int strona, ref Odbitka? pamiec, (int l, int p) ziarna, bool zObrazka = false)
        {
            // (21.12) księga ludu z obrazka użytkownika (KsiegaObraz): karty są w obrazku — przy każdej stronie te same
            if (zObrazka) strona = 0;
            double x = k.x - oprawa, y = k.y - oprawa, w = k.w + oprawa * 2, h = k.h + oprawa * 2;
            var t = ctx.getTransform();
            if (t.b != 0 || t.c != 0)
            {
                rysujOprawe(ctx, k, oprawa, strona, ziarna, zObrazka);
                return;
            }
            var r = wPikselach(t, x, y, w, h, 44);
            var klucz = $"{S(x)},{S(y)},{S(w)},{S(h)},{S(t.a)},{S(t.d)},{S(t.e)},{S(t.f)},{S(strona)},{zObrazka}";
            if (pamiec == null || pamiec.klucz != klucz)
            {
                var c = pamiec?.c ?? Plotno.Nowe((int)r.W, (int)r.H);
                c.width = (int)r.W; c.height = (int)r.H;
                var g = c.getContext("2d");
                g.setTransform(t.a, 0, 0, t.d, t.e - r.X, t.f - r.Y);
                g.clearRect(x - 44, y - 44, w + 88, h + 88);
                rysujOprawe(g, k, oprawa, strona, ziarna, zObrazka);
                pamiec = new Odbitka { c = c, klucz = klucz, X = r.X, Y = r.Y };
            }
            ctx.save();
            ctx.setTransform(1, 0, 0, 1, 0, 0);
            ctx.drawImage(pamiec.c, pamiec.X, pamiec.Y);
            ctx.restore();
        }

        /// <summary>Okładka z cieniem i karty: z obrazka użytkownika (21.12) albo dawna z pergaminu.</summary>
        static void rysujOprawe(IPlotno g, Obszar k, double oprawa, int strona, (int l, int p) ziarna, bool zObrazka)
        {
            double x = k.x - oprawa, y = k.y - oprawa, w = k.w + oprawa * 2, h = k.h + oprawa * 2;
            if (zObrazka)
            {
                // pasy obrazka najpierw na osobnym płótnie — cień pod całością, nie pod każdym pasem (ciemne szwy)
                var sk = Math.Max(1, Math.Abs(g.getTransform().a));
                using var c = Plotno.Nowe((int)Math.Ceiling(w * sk), (int)Math.Ceiling(h * sk));
                var gg = c.getContext("2d");
                gg.scale(sk, sk);
                KsiegaObraz.Rysuj(gg, new Obszar(0, 0, w, h));
                g.save();
                g.shadowColor = "rgba(0,0,0,0.75)"; g.shadowBlur = 16; g.shadowOffsetY = 6;
                g.drawImage(c, x, y, c.width / sk, c.height / sk);
                g.restore();
                return;
            }
            g.save();
            g.shadowColor = "rgba(0,0,0,0.75)"; g.shadowBlur = 16; g.shadowOffsetY = 6;
            g.drawImage(okladka(k.w, k.h, oprawa), x, y, w, h);
            g.restore();
            if (!zObrazka && strona >= 0) kartyStrony(g, k, ziarna);
        }

        // ------------------------------------------------------------------ ramki ról

        /// <summary>Odznaka z liczbą: pieczęć z czerwonego wosku (a gdy nikogo nie ma — z szarego).</summary>
        static void odznaka(IPlotno ctx, double x, double y, double r, double ile)
        {
            ctx.save();
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2);
            var g = ctx.createRadialGradient(x - r * 0.3, y - r * 0.35, r * 0.1, x, y, r);
            if (ile > 0) { g.addColorStop(0, Barwa.Rgba(200, 56, 40)); g.addColorStop(1, Barwa.Rgba(118, 16, 10)); }
            else { g.addColorStop(0, Barwa.Rgba(130, 118, 106)); g.addColorStop(1, Barwa.Rgba(72, 64, 58)); }
            ctx.shadowColor = "rgba(0,0,0,0.45)"; ctx.shadowBlur = 2; ctx.shadowOffsetY = 1;
            ctx.fillStyle = g; ctx.fill();
            ctx.shadowColor = "rgba(0,0,0,0)"; ctx.shadowBlur = 0; ctx.shadowOffsetY = 0;
            ctx.strokeStyle = ile > 0 ? "rgba(60,8,4,0.9)" : "rgba(40,34,30,0.9)"; ctx.lineWidth = 1.3; ctx.stroke();
            ctx.restore();
            napis(ctx, S(ile), x, y + r * 0.4, r * 1.15, "#fbeedd", Ink.SERIF, "center", waga: "600");
        }

        /// <summary>
        /// (21.12) Godło roli z obrazka użytkownika: czarny pierścień ociekający smołą z narzędziem roli (kilof, krzyż,
        /// miecz), odznaka z liczbą przy pierścieniu, nazwa pod spodem. Zaznaczona rola — złota obwódka w pierścieniu
        /// i złota nazwa; pod wskaźnikiem godło lekko rośnie; pusta rola — przygaszona.
        /// </summary>
        static void ramkaRoli(IPlotno ctx, Sim sim, (string rola, double x, double y, double rx, double ry) m, List<Creature> lud, int zazn,
            IReadOnlyCollection<double> zaznaczeni, bool pod, double naglowek, double czas)
        {
            var ile = lud.Count;
            double wys = m.ry * 2, szer = m.rx * 2;
            // środek pierścienia na obrazku godła: 48% szerokości, 36% wysokości; promień — 46% szerokości
            double kx = m.x - szer * 0.02, ky = m.y - wys * 0.14, kr = szer * 0.46;
            var powieksz = Nastroj.plynnie("ksiega-godlo-" + m.rola, pod && ile > 0 ? 1.06 : 1, 140);
            if (zazn > 0)
            {
                ctx.save();
                var g = ctx.createRadialGradient(kx, ky, kr * 0.5, kx, ky, kr * 1.35);
                g.addColorStop(0, Barwa.Rgba(236, 188, 80, 0.55)); g.addColorStop(1, Barwa.Rgba(236, 188, 80, 0));
                ctx.fillStyle = g; ctx.beginPath(); ctx.arc(kx, ky, kr * 1.35, 0, Math.PI * 2); ctx.fill();
                ctx.restore();
            }
            ctx.save();
            ctx.translate(m.x, m.y); ctx.scale(powieksz, powieksz); ctx.translate(-m.x, -m.y);
            KsiegaObraz.Ikona(ctx, "godlo-" + m.rola, m.x, m.y, wys, ile == 0 ? 0.32 : 1);
            if (zazn > 0)
            {
                ctx.strokeStyle = Barwa.Rgba(214, 160, 40); ctx.lineWidth = Math.Max(1.6, kr * 0.09);
                ctx.beginPath(); ctx.arc(kx, ky, kr * 0.78, 0, Math.PI * 2); ctx.stroke();
            }
            ctx.restore();
            odznaka(ctx, kx + kr * 0.78, ky - kr * 0.78, Math.Max(8, naglowek * 0.5), ile);
            var nazwa = SLud.NAZWA_ROLI_MNOGA[m.rola];
            nazwa = nazwa.Substring(0, 1).ToUpperInvariant() + nazwa.Substring(1);
            Styl kolor = zazn > 0 ? rgbA(ZLOTO_K, 1) : ile == 0 ? rgbA(INK_SLABY, 0.7) : Barwa.Rgba(14, 10, 8);
            napis(ctx, nazwa, m.x, m.y + m.ry + Math.Max(12, naglowek * 0.72) * 0.95, Math.Max(12, naglowek * 0.72), kolor, Ink.SERIF, "center", szer * 1.7, zazn > 0 ? "600" : "");
        }

        // ------------------------------------------------------------------ (7.12) umysł ludu i racje

        /// <summary>
        /// Obłęd ludu na skali gracza (Obled.Skala — niepokój od 30%, obłąkanie od 60%): `z` — do rysunku (średnia
        /// z najgorszym), średnia, najgorszy, ilu obłąkanych, ilu żywych.
        /// </summary>
        sealed class UmyslLudu { public double z, srednio, maks; public Creature? najgorszy; public int oblakanych, ilu; }

        static UmyslLudu umyslLudu(Sim sim)
        {
            var u = new UmyslLudu();
            Creature? naj = null; double suma = 0;
            foreach (var c in sim.creatures)
            {
                if (c.dead || c.straznik == true || SLud.rolaPostaci(c) == null) continue;
                var o = Obled.Skala(Obled.Poziom(c)); suma += o; u.ilu++;
                if (Obled.Stopien(c) >= 2) u.oblakanych++;
                if (naj == null || o > u.maks) { naj = c; u.maks = o; }
            }
            u.najgorszy = naj;
            u.srednio = u.ilu > 0 ? suma / u.ilu : 0;
            u.z = (u.srednio + u.maks) / 2;
            return u;
        }

        /// <summary>Barwa stanu umysłu: kość — spokojny, przez ochrę i pomarańcz do krwistej czerwieni.</summary>
        static (double r, double g, double b) barwaUmyslu(double z) =>
            z < 0.15 ? (206, 214, 176) : z < 0.3 ? (222, 198, 140) : z < 0.6 ? (232, 162, 92) : z < 0.9 ? CZERWIEN_JASNA : (214, 58, 44);

        /// <summary>
        /// (7.12) Nowa strona księgi: mały mózg ludu na środku lewej karty — bez ramki i bez napisów (użytkownik: „to ma
        /// być mała ikonka i bez napisów”). Psuje się z obłędem (średnia z najgorszym — jeden obłąkany też psuje obraz),
        /// płynnie — nie przeskakuje z obrazu na obraz. Pod wskaźnikiem lekko rośnie i pokazuje dymek.
        /// </summary>
        static void stronaUmyslu(IPlotno ctx, Karta K)
        {
            var L = K.u.lewa;
            var um = umyslLudu(K.sim);
            var szer = Math.Max(34, Math.Min(64, Math.Min(L.w * 0.3, L.h * 0.62 / 0.84)));
            double cx = L.x + L.w / 2, cy = L.y + L.h / 2;
            var pod = Math.Abs(K.kursor.x - cx) <= szer * 0.55 + 4 && Math.Abs(K.kursor.y - cy) <= szer * 0.45 + 4;
            var z = Nastroj.plynnie("ksiega-umysl", um.z, 900);
            ctx.save();
            // plama wsiąknięta w pergamin pod mózgiem: ledwie rdzawa, gdy zdrowy, brunatnozielona posoka, gdy gnije
            var g = ctx.createRadialGradient(cx, cy, 1, cx, cy, szer * 0.9);
            g.addColorStop(0, z < 0.5 ? Barwa.Rgba(130, 60, 36, 0.12 + 0.1 * z) : Barwa.Rgba(70, 76, 24, 0.16 + 0.5 * (z - 0.5)));
            g.addColorStop(1, Barwa.Rgba(0, 0, 0, 0));
            ctx.fillStyle = g; ctx.fillRect(cx - szer, cy - szer, szer * 2, szer * 2);
            ctx.restore();
            if (um.ilu > 0) Mozg.rysuj(ctx, cx, cy, szer * (pod ? 1.06 : 1), z, K.czas);
            if (pod) dymekUmyslu(ctx, K.sim, cx, K.k.y - K.oprawa - 40, um, Math.Max(13, K.u.naglowek * 0.78));
        }

        static string proc(double v) => $"{S(Math.Round(v * 100))}%";

        static void dymekUmyslu(IPlotno ctx, Sim sim, double x, double yDol, UmyslLudu um, double rozmiar)
        {
            var linie = new List<(string, (double, double, double)?)>();
            if (um.ilu == 0) linie.Add(("Umysł ludu — nie ma już nikogo", null));
            else
            {
                linie.Add(($"Umysł ludu: {Mozg.stan(um.z)}", barwaUmyslu(um.z)));
                linie.Add(($"obłęd średnio {proc(um.srednio)}, najgorzej {proc(um.maks)}" + (um.najgorszy != null && um.maks > 0.005 ? $" — {Obled.Kto(um.najgorszy)}" : ""), null));
                if (um.oblakanych > 0) linie.Add(($"obłąkanych: {S(um.oblakanych)} — obłędu nie da się uleczyć", CZERWIEN));
                else linie.Add(("rośnie z czasem, od jedzenia trupów i krzyku pożartych", ATRAMENT));
            }
            if (Racje.Aktywne(sim))
            {
                var r = Racje.racja(sim);
                if (r != 1) linie.Add(($"racja {Racje.napis(r)} ({Racje.nazwa(r)}): obłęd narasta ×{S(Racje.skutki(r).obled).Replace('.', ',')}", r < 1 ? CZERWIEN : ZLOCIEN));
                else linie.Add(("głodni tracą rozum szybciej — patrz racje przy jedzeniu", ATRAMENT));
            }
            dymek(ctx, x, yDol, linie, rozmiar);
        }

        /// <summary>
        /// Plakietka racji przy liczbie jedzenia: „racja 1,25” (za wąsko — sama liczba) na lewej krawędzi `x`, w pionie
        /// środkiem na `y`; dotknięcie — okno racji (PoleKsiegi „racje”), nad nią dymek ze skutkami.
        /// </summary>
        static void plakietkaRacji(IPlotno ctx, Sim sim, double x, double y, double pismo, double prawyBrzeg, (double x, double y) kursor, double yDymka, double naglowek, List<PoleKsiegi> pola)
        {
            var r = Racje.racja(sim);
            var rozm = Math.Max(11.5, pismo * 0.56);
            ctx.save();
            ctx.font = $"600 {S(rozm)}px {Ink.SERIF}";
            var tekst = $"racja {Racje.napis(r)}";
            var pad = rozm * 0.55;
            var wT = ctx.measureText(tekst).width;
            if (x + wT + pad * 2 > prawyBrzeg) { tekst = Racje.napis(r); wT = ctx.measureText(tekst).width; }
            ctx.restore();
            double w = Math.Max(rozm * 1.9, wT + pad * 2), h = rozm * 1.55, y0 = y - h / 2;
            var pod = kursor.x >= x - 3 && kursor.x <= x + w + 3 && kursor.y >= y0 - 3 && kursor.y <= y0 + h + 3;
            var barwa = r < 1 ? CZERWIEN_K : r > 1 ? ZLOTO_K : INK;
            ctx.save();
            zaokraglony(ctx, x, y0, w, h, h / 2);
            ctx.fillStyle = pod ? "rgba(70,40,16,0.22)" : r < 1 ? "rgba(150,20,12,0.1)" : "rgba(70,40,16,0.08)"; ctx.fill();
            ctx.strokeStyle = pod ? rgbA(INK, 0.95) : rgbA(barwa, 0.7); ctx.lineWidth = pod ? 1.6 : 1.1; ctx.stroke();
            ctx.restore();
            napis(ctx, tekst, x + w / 2, y + rozm * 0.36, rozm, rgbA(barwa, 1), Ink.SERIF, "center", w - pad, "600");
            pola.Add(new PoleKsiegi { akcja = "racje", x = x - 4, y = y0 - 4, w = w + 8, h = h + 8 });
            if (pod)
            {
                dymek(ctx, x + w / 2, yDymka, new List<(string, (double, double, double)?)>
                {
                    ($"Racja {Racje.napis(r)}: {Racje.naKes(r)} ({Racje.nazwa(r)})", null),
                    (Racje.opisSkutkow(r), r < 1 ? CZERWIEN : ATRAMENT),
                    ("dotknij, by zmienić", ATRAMENT),
                }, Math.Max(13, naglowek * 0.78));
            }
        }

        // ------------------------------------------------------------------ księga zwinięta (walka z bossem)

        static readonly string[] ROLE_PASKA = { "robotnik", "pobozny", "rycerz" };
        static readonly string[] ZASOBY_PASKA = { "wiara", "krew", "jedzenie" };

        /// <summary>
        /// Oprawa (etap 2, za flagą VisualConfig.ZwinietaKsiega, domyślnie wyłączone): księga zwinięta do wąskiego paska —
        /// ilu jest z każdej roli (kliknięcie wybiera rolę) i trzy najważniejsze zasoby: wiara, krew, jedzenie. Żelazo,
        /// złoto i oddanie czekają na koniec walki.
        /// </summary>
        static List<PoleKsiegi> rysujZwinietaKsiege(IPlotno ctx, Sim sim, Plate p, double vh, IReadOnlyCollection<double> zaznaczeni, (double x, double y) kursor, double czas, Urobki urobki)
        {
            var ud = Przyciski.ukladDolu(p, vh); var k = ud.ksiega;
            var pola = new List<PoleKsiegi>();
            ctx.save();
            zaokraglony(ctx, k.x - 6, k.y - 4, k.w + 12, k.h + 8, 6);
            ctx.fillStyle = "#23160f"; ctx.fill();
            ctx.strokeStyle = "#5e4430"; ctx.lineWidth = 1; ctx.stroke();
            zaokraglony(ctx, k.x, k.y + 2, k.w, k.h - 4, 3);
            ctx.fillStyle = "#35261a"; ctx.fill();
            var komorka = k.w / 6;
            var rozm = Math.Max(13, Math.Min(20, k.h * 0.36));
            var yT = k.y + k.h / 2 + rozm * 0.36;
            for (int i = 0; i < ROLE_PASKA.Length; i++)
            {
                var rola = ROLE_PASKA[i];
                var lud = Druzyna.ludRoli(sim, rola); var ile = lud.Count; var zazn = 0;
                foreach (var c in lud) if (zaznaczeni.Contains(c.id)) zazn++;
                var cx = k.x + komorka * (i + 0.5);
                var w1 = napis(ctx, S(ile), cx - komorka * 0.42, yT, rozm, rgbA(ile > 0 ? TEKST : TEKST_SLABY, 1), Ink.SERIF, waga: "600");
                napis(ctx, SLud.NAZWA_ROLI_MNOGA[rola], cx - komorka * 0.42 + w1 + rozm * 0.3, yT, rozm * 0.8,
                    zazn > 0 ? rgbA(ZLOCIEN, 1) : rgbA(ile > 0 ? TEKST : TEKST_SLABY, 0.9), Ink.SERIF, maxW: komorka * 0.84 - w1 - rozm * 0.3);
                if (zazn > 0)
                {
                    ctx.strokeStyle = rgbA(ZLOCIEN, 1); ctx.lineWidth = 2;
                    ctx.beginPath(); ctx.moveTo(cx - komorka * 0.42, k.y + k.h - 7); ctx.lineTo(cx + komorka * 0.42, k.y + k.h - 7); ctx.stroke();
                }
                pola.Add(new PoleKsiegi { akcja = "rola", rola = rola, x = cx - komorka / 2, y = k.y, w = komorka, h = k.h });
            }
            ctx.strokeStyle = rgbA(LINIA, 0.9); ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(k.x + komorka * 3, k.y + 8); ctx.lineTo(k.x + komorka * 3, k.y + k.h - 8); ctx.stroke();
            double krewMax = GORA.krewMax;
            for (int i = 0; i < ZASOBY_PASKA.Length; i++)
            {
                var z = ZASOBY_PASKA[i];
                var cx = k.x + komorka * (3 + i + 0.5);
                var s = rozm * 1.15;
                var n = z == "wiara" ? Math.Max(0, Math.Floor(sim.wiara - urobki.wLocie("wiara")))
                    : z == "krew" ? Math.Max(0, Math.Floor(sim.krew - urobki.wLocie("krew"))) : Math.Ceiling(Wiadro.porcjiWWiadrach(sim) - 1e-9);
                ikonaZasobu(ctx, z == "jedzenie" ? ikonaJedzenia(sim) : z, cx - komorka * 0.3, k.y + k.h / 2, s, czas, z == "krew"
                    ? (Math.Min(1, Math.Max(0, sim.krew) / krewMax), false, sim.krew >= krewMax - 0.5) : null);
                if (z == "wiara" || z == "krew") urobki.cele[z] = (cx - komorka * 0.3, k.y + k.h / 2);
                napis(ctx, S(n), cx - komorka * 0.3 + s * 0.7, yT, rozm, rgbA(BARWA_ZASOBU[z], 1), Ink.SERIF, waga: "600");
            }
            ctx.restore();
            return pola;
        }

        // ------------------------------------------------------------------ księga

        // ------------------------------------------------------------------ (7.12) strony księgi

        /// <summary>
        /// (7.12, prośba użytkownika: „dodaj możliwość otwarcia nowej strony w tej księdze i dodaj animacje tego, i tam daj
        /// ten mózg”) Rozkładówka: 0 — „Twoi potępieni” i „Zasoby”, 1 — nowa strona z mózgiem ludu. Zagięty róg kartki
        /// (na dole prawej karty, a na nowej stronie — lewej) przewraca kartkę: obraca się wokół grzbietu (KARTKA_MS),
        /// ciemnieje w pół obrotu i rzuca cień. Nowa strona jest tylko tam, gdzie jest obłęd (Obled.Aktywny).
        /// </summary>
        public static int Strona { get; private set; }
        static bool prosbaKartki;
        static double kartkaOd = double.NaN;
        static int kartkaZ;
        /// <summary>Tyle trwa przewrócenie kartki (ms).</summary>
        public const double KARTKA_MS = 620;
        /// <summary>Kartka jest w ruchu.</summary>
        public static bool Przewraca => !double.IsNaN(kartkaOd);
        /// <summary>Przewraca kartkę — animacja rusza przy najbliższym rysunku księgi.</summary>
        public static void przewroc() => prosbaKartki = true;
        /// <summary>Ustawia stronę od razu, bez animacji (nowa gra, testy).</summary>
        public static void ustawStrone(int s) { Strona = s; kartkaOd = double.NaN; prosbaKartki = false; }

        /// <summary>To, czego potrzebuje rysunek jednej karty.</summary>
        sealed class Karta
        {
            public Sim sim = null!; public UkladKsiegi u = null!; public Obszar k; public double oprawa, czas;
            public (double x, double y) kursor; public IReadOnlyCollection<double> zaznaczeni = null!; public Urobki urobki = null!;
            public List<PoleKsiegi> pola = null!;
            /// <summary>(21.12) Cała księga z oprawą — tu leży obrazek księgi.</summary>
            public Obszar r => new Obszar(k.x - oprawa, k.y - oprawa, k.w + oprawa * 2, k.h + oprawa * 2);
            /// <summary>Ta sama karta bez wskaźnika i pól — rysunek przewracanej kartki nie reaguje na mysz.</summary>
            public Karta bezDotyku() => new Karta { sim = sim, u = u, k = k, oprawa = oprawa, czas = czas, kursor = (-1e9, -1e9), zaznaczeni = zaznaczeni, urobki = urobki, pola = new List<PoleKsiegi>() };
        }

        static Obszar kartaL(Obszar k) => new Obszar(k.x, k.y, k.w / 2 - 1, k.h);
        static Obszar kartaP(Obszar k) => new Obszar(k.x + k.w / 2 + 1, k.y, k.w / 2 - 1, k.h);

        /// <summary>Treść jednej karty: strona 0 — lud (lewa) i zasoby (prawa), strona 1 — mózg (lewa), prawa pusta.</summary>
        static void rysujKarte(IPlotno ctx, Karta K, int strona, bool lewa)
        {
            if (strona == 0) { if (lewa) stronaLudu(ctx, K); else stronaZasobow(ctx, K); }
            else if (lewa) stronaUmyslu(ctx, K);
        }

        /// <summary>
        /// Przewracana kartka (t: 0…1, z — strona, z której się przewraca). Pod spodem lewa karta strony 0 i prawa strony 1
        /// (te kartka odkrywa i zakrywa); kartka ma z przodu prawą kartę strony 0, z tyłu lewą strony 1. Obraca się wokół
        /// grzbietu: z boku widać ją coraz węższą (cos kąta), w pół obrotu jest najciemniejsza i lekko „unosi się” (wyższa).
        /// </summary>
        static void przewracanaKartka(IPlotno ctx, Karta K, int z, double t)
        {
            var k = K.k;
            // (21.12) karty obrazka księgi; przewracana kartka — płaska, beżowa, z czarnym obrysem jak karty na obrazku
            Obszar L = KsiegaObraz.Karta(K.r, true), P = KsiegaObraz.Karta(K.r, false);
            var grzbiet = P.x; var cy = L.y + L.h / 2;
            var e = t * t * (3 - 2 * t);
            var kat = Math.PI * (z == 0 ? e : 1 - e);   // 0 — kartka leży na prawej, π — na lewej
            var c = Math.Cos(kat); var sn = Math.Sin(kat);
            var f = Math.Max(0.002, Math.Abs(c)); var naPrawej = c > 0;
            var R = naPrawej ? P : L;
            // pod kartką: lewa karta strony 0 (A) i prawa strony 1 (C); kartka to B — z przodu prawa strony 0, z tyłu
            // (odbita) lewa strony 1
            rysujKarte(ctx, K, 0, true);
            rysujKarte(ctx, K, 1, false);
            ctx.save();
            // cień kartki: po jej stronie — od krawędzi kartki w głąb karty pod spodem; po drugiej — przy grzbiecie
            var kraw = naPrawej ? grzbiet + R.w * f : grzbiet - R.w * f;
            var dl = Math.Max(10, R.w * 0.35 * sn);
            var g1 = ctx.createLinearGradient(kraw, 0, kraw + (naPrawej ? dl : -dl), 0);
            g1.addColorStop(0, Barwa.Rgba(0, 0, 0, 0.45 * sn)); g1.addColorStop(1, Barwa.Rgba(0, 0, 0, 0));
            ctx.fillStyle = g1;
            ctx.fillRect(naPrawej ? kraw : kraw - dl, L.y, dl, L.h);
            var druga = naPrawej ? L : P;
            var g2 = ctx.createLinearGradient(grzbiet, 0, naPrawej ? druga.x : druga.x + druga.w, 0);
            g2.addColorStop(0, Barwa.Rgba(0, 0, 0, 0.3 * sn)); g2.addColorStop(0.35, Barwa.Rgba(0, 0, 0, 0));
            ctx.fillStyle = g2; ctx.fillRect(druga.x, druga.y, druga.w, druga.h);
            // kartka
            ctx.translate(grzbiet, cy);
            ctx.scale(f, 1 + 0.05 * sn);
            ctx.translate(-grzbiet, -cy);
            ctx.fillStyle = Barwa.Rgba(234, 212, 171); ctx.fillRect(R.x, R.y, R.w, R.h);
            ctx.save(); ctx.strokeStyle = "#000"; ctx.lineWidth = 2.2 / f; ctx.strokeRect(R.x, R.y, R.w, R.h); ctx.restore();
            ctx.beginPath(); ctx.rect(R.x, R.y, R.w, R.h); ctx.clip();
            rysujKarte(ctx, K, naPrawej ? 0 : 1, !naPrawej);
            // światło: przy grzbiecie cień, w pół obrotu cała kartka ciemnieje (stoi bokiem do lampki)
            var g = ctx.createLinearGradient(grzbiet, 0, naPrawej ? R.x + R.w : R.x, 0);
            g.addColorStop(0, Barwa.Rgba(0, 0, 0, 0.5 * (1 - f) + 0.12 * sn));
            g.addColorStop(1, Barwa.Rgba(0, 0, 0, 0.3 * (1 - f)));
            ctx.fillStyle = g; ctx.fillRect(R.x, R.y, R.w, R.h);
            ctx.restore();
            // czarny brzeg kartki na zewnątrz (z boku widać jej grubość)
            if (f > 0.02)
            {
                ctx.save();
                ctx.strokeStyle = Barwa.Rgba(0, 0, 0, 0.6 + 0.4 * sn); ctx.lineWidth = 1.6 + 0.8 * sn;
                double hk = L.h * (1 + 0.05 * sn);
                ctx.beginPath(); ctx.moveTo(kraw, cy - hk / 2 + 2); ctx.lineTo(kraw, cy + hk / 2 - 2); ctx.stroke();
                ctx.restore();
            }
        }

        /// <summary>
        /// Zagięty róg kartki: na stronie 0 — prawy dolny róg prawej karty (dalej), na stronie 1 — lewy dolny róg lewej
        /// (z powrotem). Pod wskaźnikiem zagina się mocniej i lekko faluje. Bez napisu.
        /// </summary>
        static void rogKartki(IPlotno ctx, Karta K, bool dalej)
        {
            var R = KsiegaObraz.Karta(K.r, !dalej);
            double x = dalej ? R.x + R.w : R.x, y = R.y + R.h, kier = dalej ? -1 : 1;
            const double POLE = 34;
            double px = dalej ? x - POLE : x;
            var pod = K.kursor.x >= px && K.kursor.x <= px + POLE && K.kursor.y >= y - POLE && K.kursor.y <= y + 4;
            var s = Nastroj.plynnie(dalej ? "ksiega-rog-p" : "ksiega-rog-l", pod ? 21 : 13, 160) + (pod ? 1.2 * Math.Sin(K.czas * 0.009) : 0);
            ctx.save();
            // pod zagiętym rogiem — następna kartka w cieniu
            ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x + kier * s, y); ctx.lineTo(x, y - s); ctx.closePath();
            var gp = ctx.createLinearGradient(x, y, x + kier * s * 0.5, y - s * 0.5);
            gp.addColorStop(0, Barwa.Rgba(40, 20, 8)); gp.addColorStop(1, Barwa.Rgba(92, 62, 34));
            ctx.fillStyle = gp; ctx.fill();
            // zagięty róg: odwrotna strona pergaminu, z cieniem na karcie
            ctx.beginPath(); ctx.moveTo(x + kier * s, y); ctx.lineTo(x, y - s); ctx.lineTo(x + kier * s, y - s); ctx.closePath();
            ctx.shadowColor = "rgba(0,0,0,0.6)"; ctx.shadowBlur = 5; ctx.shadowOffsetX = kier * 1.5; ctx.shadowOffsetY = -1.5;
            var g = ctx.createLinearGradient(x, y, x + kier * s, y - s);
            // (21.12) beż kart z obrazka księgi
            if (pod) { g.addColorStop(0, Barwa.Rgba(246, 230, 196)); g.addColorStop(1, Barwa.Rgba(214, 188, 140)); }
            else { g.addColorStop(0, Barwa.Rgba(232, 210, 168)); g.addColorStop(1, Barwa.Rgba(196, 168, 120)); }
            ctx.fillStyle = g; ctx.fill();
            ctx.shadowColor = "rgba(0,0,0,0)"; ctx.shadowBlur = 0; ctx.shadowOffsetX = 0; ctx.shadowOffsetY = 0;
            // zgięcie — jasna kreska; dawne brzegi kartki (teraz na rogu) — zwęglone
            ctx.beginPath(); ctx.moveTo(x + kier * s, y); ctx.lineTo(x, y - s);
            ctx.strokeStyle = pod ? Barwa.Rgba(248, 232, 196, 0.8) : Barwa.Rgba(232, 212, 172, 0.55); ctx.lineWidth = 0.9; ctx.stroke();
            ctx.beginPath(); ctx.moveTo(x + kier * s, y); ctx.lineTo(x + kier * s, y - s); ctx.lineTo(x, y - s);
            ctx.strokeStyle = "#000"; ctx.lineWidth = pod ? 2 : 1.7; ctx.stroke();
            ctx.restore();
            K.pola.Add(new PoleKsiegi { akcja = "kartka", x = px, y = y - POLE, w = POLE, h = POLE + 4 });
        }

        // ------------------------------------------------------------------ księga

        /// <summary>Rysuje księgę i zwraca pola do kliknięcia (ramki ról, racje, róg kartki).</summary>
        public static List<PoleKsiegi> rysujKsiege(IPlotno ctx, Sim sim, Plate p, double vh, IReadOnlyCollection<double> zaznaczeni, (double x, double y) kursor, double czas, Urobki urobki)
        {
            // oprawa (etap 2, flaga ZwinietaKsiega): w walce z bossem księga zwinięta do wąskiego paska
            if (Przyciski.KsiegaZwinieta) return rysujZwinietaKsiege(ctx, sim, p, vh, zaznaczeni, kursor, czas, urobki);
            var ud = Przyciski.ukladDolu(p, vh);
            var K = new Karta { sim = sim, u = Przyciski.ukladKsiegi(ud), k = ud.ksiega, oprawa = ud.oprawa, czas = czas, kursor = kursor, zaznaczeni = zaznaczeni, urobki = urobki, pola = new List<PoleKsiegi>() };
            // (7.12) nowa strona — tylko przy obłędzie
            var druga = Obled.Aktywny(sim);
            if (!druga && (Strona != 0 || Przewraca || prosbaKartki)) ustawStrone(0);
            if (prosbaKartki) { prosbaKartki = false; if (!Przewraca) { kartkaZ = Strona; kartkaOd = czas; } }
            if (Przewraca)
            {
                var t = (czas - kartkaOd) / KARTKA_MS;
                if (t >= 0 && t < 1)
                {
                    okladkaZCieniem(ctx, K.k, K.oprawa, -1);
                    przewracanaKartka(ctx, K.bezDotyku(), kartkaZ, t);
                    return K.pola;
                }
                Strona = 1 - kartkaZ; kartkaOd = double.NaN;
            }
            okladkaZCieniem(ctx, K.k, K.oprawa, Strona);
            if (Strona == 0) { stronaLudu(ctx, K); stronaZasobow(ctx, K); }
            else
            {
                stronaUmyslu(ctx, K);
                // (7.12) zasobów nie widać — okruchy i loty zasobów wpadają pod zagięty róg (do strony z zasobami)
                var L = KsiegaObraz.Karta(K.r, true);
                foreach (var z in new[] { "wiara", "krew", "jedzenie", "zelazo", "zloto" }) urobki.cele[z] = (L.x + 9, L.y + L.h - 9);
            }
            if (druga) rogKartki(ctx, K, Strona == 0);
            return K.pola;
        }

        /// <summary>Lewa karta strony 0: „Twoi potępieni” — ramki ról.</summary>
        static void stronaLudu(IPlotno ctx, Karta K)
        {
            var sim = K.sim; var u = K.u; var kursor = K.kursor; var zaznaczeni = K.zaznaczeni; var czas = K.czas; var pola = K.pola;
            // (12.12) na łące samouczka to pielgrzymi, nie potępieni
            naglowekKsiegi(ctx, sim.laka ? "Twoi pielgrzymi" : "Twoi potępieni", u.lewa.x + u.lewa.w * 0.36, u.lewa.y + u.naglowek * 0.9, u.naglowek, u.lewa.w * 0.62);
            foreach (var m in u.medaliony)
            {
                var lud = Druzyna.ludRoli(sim, m.rola); var zazn = lud.Count(c => zaznaczeni.Contains(c.id));
                var pod = kursor.x >= m.x - m.rx - 4 && kursor.x <= m.x + m.rx + 4 && kursor.y >= m.y - m.ry - 4 && kursor.y <= m.y + m.ry + u.naglowek * 1.3;
                ramkaRoli(ctx, sim, m, lud, zazn, zaznaczeni, pod, u.naglowek, czas);
                pola.Add(new PoleKsiegi { akcja = "rola", rola = m.rola, x = m.x - m.rx - 6, y = m.y - m.ry - 6, w = m.rx * 2 + 12, h = m.ry * 2 + 12 + u.naglowek * 1.3 });
            }
        }

        /// <summary>Prawa karta strony 0: „Zasoby” — liczby, racje, dymki.</summary>
        static void stronaZasobow(IPlotno ctx, Karta K)
        {
            var sim = K.sim; var u = K.u; var kursor = K.kursor; var czas = K.czas; var pola = K.pola; var urobki = K.urobki; var k = K.k; var oprawa = K.oprawa;
            naglowekKsiegi(ctx, "zasoby", u.prawa.x + u.prawa.w * 0.48, u.prawa.y + u.naglowek * 0.9, u.naglowek * 1.1, u.prawa.w * 0.6);
            var R = OLTARZ.rytualy;
            double krewMax = GORA.krewMax, naRytual = new[] { R.modlitwa.krew, R.szal.krew, R.wskrzeszenie.krew, R.ofiaraKrwi.krew, R.ofiaraZycia.krew }.Where(x => x > 0).Min();
            var liczby = new Dictionary<string, double>
            {
                // (oprawa, etap 3: to, co leci do księgi — Visual.LotyZasobow — licznik doliczy, gdy doleci)
                ["wiara"] = Math.Max(0, Math.Floor(sim.wiara - urobki.wLocie("wiara") - Visual.LotyZasobow.WLocie("wiara"))),
                ["krew"] = Math.Max(0, Math.Floor(sim.krew - urobki.wLocie("krew") - Visual.LotyZasobow.WLocie("krew"))),
                // (7.12) przy racjach porcje bywają ułamkowe — w księdze w górę do całych (zostało coś — nie 0)
                ["jedzenie"] = Math.Max(0, Math.Ceiling(Wiadro.porcjiWWiadrach(sim) - Visual.LotyZasobow.WLocie("jedzenie") - 1e-9)),
                ["zelazo"] = Math.Max(0, sim.zelazo - urobki.wLocie("zelazo")),
                ["zloto"] = Math.Max(0, sim.zloto - urobki.wLocie("zloto")),
            };
            Obszar? obszarKrwi = null, obszarOddania = null;
            var klan = Pielgrzymka.najwierniejsza(sim); var oddanie = klan != null ? klan.devotion : 0; var dosc = oddanie > PIELGRZYMKA.oddanieNacji;
            var malo = sim.krew < naRytual;
            foreach (var z in new[] { "wiara", "krew", "jedzenie", "zelazo", "zloto", "oddanie" })
            {
                var m = u.zasoby[z];
                // (21.12) w prawej kolumnie nazwa i liczba z lewej strony ikony, dosunięte do niej (wyrównane do prawej)
                var odIkony = Math.Max(6, m.s * 0.3);
                double tx = m.tekstZLewej ? m.x - m.s * 0.5 - odIkony : m.x + m.s * 0.5 + odIkony, yN = m.y - m.pismo * 0.3, yL = m.y + m.pismo * 0.7;
                var wyr = m.tekstZLewej ? "right" : "left";
                // ikona (okruchy i loty zasobów lecą do niej), nazwa i liczba
                if (z == "oddanie") ikonaOddania(ctx, m.x, m.y, m.s, oddanie);
                else
                {
                    ikonaZasobu(ctx, z == "jedzenie" ? ikonaJedzenia(sim) : z, m.x, m.y, m.s, czas, z == "krew" ? (Math.Min(1, Math.Max(0, sim.krew) / krewMax), malo, sim.krew >= krewMax - 0.5) : null);
                    urobki.cele[z] = (m.x, m.y);
                }
                napis(ctx, NAPIS_ZASOBU[z], tx, yN, Math.Max(12.5, m.pismo * 0.78), Barwa.Rgba(14, 10, 8), Ink.SERIF, wyr, m.szer);
                if (z == "oddanie")
                {
                    napis(ctx, $"{S(Math.Floor(oddanie * 100))}%", tx, yL, m.pismo, rgbA(dosc ? ZLOTO_K : BARWA_NA_KARCIE[z], 1), Ink.SERIF, wyr, waga: "600");
                    obszarOddania = m.obszar;
                    continue;
                }
                var n = liczby[z];
                ostatnie.TryGetValue(z, out var byla);
                if (byla == null || byla.n != n) ostatnie[z] = new Ostatnia { n = n, t = byla != null ? czas : -1e9, wiecej = byla == null || n > byla.n, roznica = byla != null ? n - byla.n : 0 };
                var st = ostatnie[z];
                // oprawa (etap 3): licznik na chwilę rośnie przy zmianie (i gdy doleci okruch)
                var lot = z == "jedzenie" ? null : z; var blysk = lot != null ? urobki.blysk(lot, czas) : 0;
                var uderzenie = Visual.Uderzenie.Aktywne;
                var kPuls = uderzenie ? (czas - st.t) / Visual.VisualConfig.Uderzenia.PulsMs : 1;
                var podbicie = blysk > 0 ? 1 + (OKRUCH.podbicie - 1) * blysk * blysk : 1;
                if (kPuls >= 0 && kPuls < 1) podbicie *= 1 + (Visual.VisualConfig.Uderzenia.PulsSkala - 1) * Math.Sin(kPuls * Math.PI);
                var barwa = z == "krew" && malo ? CZERWIEN_K : BARWA_NA_KARCIE[z];
                var wLiczby = napis(ctx, S(n), tx, yL, m.pismo * podbicie, rgbA(barwa, 1), Ink.SERIF, wyr, waga: "600");
                // (7.12) racje: plakietka „racja 1” obok liczby jedzenia — dotknięcie otwiera okno racji
                if (z == "jedzenie" && Racje.Aktywne(sim))
                    plakietkaRacji(ctx, sim, tx + Math.Max(wLiczby, m.pismo * 0.6) + m.pismo * 0.4, yL - m.pismo * 0.34, m.pismo, tx + m.szer + 8, kursor, k.y - oprawa - 40, u.naglowek, pola);
                // oprawa (etap 3): „+N” / „–N” przy liczbie — unosi się i gaśnie (drobne zmiany modlitwy bez napisu)
                var progZ = z == "wiara" ? Visual.VisualConfig.Uderzenia.ProgWiary : z == "krew" ? Visual.VisualConfig.Uderzenia.ProgKrwi : Visual.VisualConfig.Uderzenia.ProgJedzenia;
                var kZm = (czas - st.t) / Visual.VisualConfig.Uderzenia.ZmianaMs;
                if (uderzenie && kZm >= 0 && kZm < 1 && Math.Abs(st.roznica) >= progZ)
                {
                    var a = Math.Min(1, kZm * 10) * (1 - kZm * kZm);
                    napis(ctx, napisZmiany(st.roznica), m.tekstZLewej ? tx - wLiczby - m.pismo * 0.3 : tx + wLiczby + m.pismo * 0.3, yL - m.pismo * 0.4 * kZm, m.pismo * 0.7,
                        st.roznica > 0 ? rgbA(BARWA_NA_KARCIE[z], a) : rgbA(CZERWIEN_K, a), Ink.SERIF, wyr, waga: "600");
                }
                if (z == "krew")
                {
                    // cienki pasek krwi do pełna pod liczbą; kreska — tyle trzeba na najtańszy rytuał
                    double bh = Math.Max(3, m.pismo * 0.16), bx = tx, bw = Math.Max(16, m.szer), by = yL + Math.Max(4, m.pismo * 0.25);
                    var poz = Math.Min(1, Math.Max(0, sim.krew) / krewMax);
                    ctx.save();
                    // (7.12) na pergaminie: rowek obwiedziony atramentem, w nim krew
                    ctx.fillStyle = "rgba(70,36,16,0.2)"; ctx.fillRect(bx, by, bw, bh);
                    if (poz > 0) { ctx.fillStyle = "#94160c"; ctx.fillRect(bx, by, bw * poz, bh); }
                    ctx.strokeStyle = rgbA(INK, 0.7); ctx.lineWidth = 0.8; ctx.strokeRect(bx - 0.4, by - 0.4, bw + 0.8, bh + 0.8);
                    ctx.fillStyle = rgbA(INK, 0.95); ctx.fillRect(bx + bw * Math.Min(1, naRytual / krewMax) - 0.6, by - 2.5, 1.2, bh + 5);
                    ctx.restore();
                    obszarKrwi = new Obszar(m.x - m.s / 2, m.y - m.s / 2, bx + bw - (m.x - m.s / 2), Math.Max(m.s, by + bh - (m.y - m.s / 2)));
                }
            }
            // dymek nad oddaniem: ile wierzy najwierniejsza nacja i od ilu rusza pielgrzymka
            if (obszarOddania is { } oo && kursor.x >= oo.x && kursor.x <= oo.x + oo.w && kursor.y >= oo.y && kursor.y <= oo.y + oo.h)
            {
                var prog = S(Math.Floor(PIELGRZYMKA.oddanieNacji * 100 + 0.5));
                dymek(ctx, oo.x + oo.w / 2, k.y - oprawa - 40, new List<(string, (double, double, double)?)>
                {
                    ($"oddanie: {S(Math.Floor(oddanie * 100))}%", null),
                    (klan == null ? "nikt nie wierzy" : dosc ? "wierni idą do krypty" : $"pielgrzymka rusza od {prog}%", dosc ? ZLOCIEN : ATRAMENT),
                }, Math.Max(13, u.naglowek * 0.78));
            }
            // dymek nad krwią
            if (obszarKrwi is { } ok && kursor.x >= ok.x && kursor.x <= ok.x + ok.w && kursor.y >= ok.y && kursor.y <= ok.y + ok.h)
            {
                double krew = Math.Floor(Math.Max(0, sim.krew)); bool pelna = sim.krew >= krewMax - 0.5;
                dymek(ctx, ok.x + ok.w / 2, k.y - oprawa - 40, new List<(string, (double, double, double)?)>
                {
                    ($"krew: {S(krew)} z {S(krewMax)}", null),
                    (pelna ? "pełna — nadmiar przepada" : malo ? $"za mało na rytuał ({S(naRytual)})" : "płynie z każdej śmierci", pelna || malo ? CZERWIEN : ATRAMENT),
                }, Math.Max(13, u.naglowek * 0.78));
            }
        }
    }
}
