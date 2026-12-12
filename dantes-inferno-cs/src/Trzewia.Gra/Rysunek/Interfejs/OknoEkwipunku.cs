// (12.12, prośba użytkownika: „Dodaj po prawej stronie mały kwadracik z możliwością otwarcia ekwipunku postaci … Pod
// ekwipunkiem mają być statystyki postaci”) OKNO EKWIPUNKU. Mały kwadracik ze skrzynią po prawej stronie okna postaci
// (i paska sterowania) — albo klawisz I — otwiera obok kamienną tablicę: co postać ma na sobie (broń i strój: nazwa,
// poziom, obrażenia albo ochrona, waga) z przyciskiem „Ulepsz” (kuźnia, za żelazo), co leży w jej skrzyni (dotknięcie
// zakłada; skrzynia nic nie waży) i pod spodem statystyki postaci: życie, ciężar, obrażenia, szybkość, ochrona, jak
// szybko głodnieje, siła ciosu i kopanie, modlitwa albo poziom siły. Okno idzie za postacią — zaznaczysz inną, pokaże jej
// ekwipunek; dotknięcie mapy go nie zamyka (zamyka je ×, kwadracik, I albo Esc). Liczby: Symulacja/Ekwipunek.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawySterowanie;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Rysunek
{
    /// <summary>Pole okna ekwipunku: 'zaloz' / 'ulepsz' / 'odwolaj' (z numerem rzeczy), 'zamknij' albo 'tlo'.</summary>
    public sealed class PoleEkwipunku { public string akcja = ""; public double nr; public double x, y, w, h; }

    public static class OknoEkwipunku
    {
        const string ZLOTO = "rgba(224,168,96,0.85)", JASNY = "rgba(244,230,200,0.98)", PRZYGASZONY = "rgba(190,172,140,0.8)",
            LEPIEJ = "rgba(176,214,120,0.98)", GORZEJ = "rgba(238,128,100,0.98)", OPIS = "rgba(214,196,160,0.9)";

        static bool nad(Obszar o, (double x, double y) k) => k.x >= o.x && k.x <= o.x + o.w && k.y >= o.y && k.y <= o.y + o.h;

        /// <summary>Klawisz okna ekwipunku (domyślnie I).</summary>
        public static string klawisz() => Keybinds.nazwaKlawisza(Keybinds.klawisze[Akcja.ekwipunek]);

        /// <summary>Liczba po polsku: z przecinkiem, najwyżej jedno miejsce po nim.</summary>
        public static string liczba(double v) => Math.Round(v, 1).ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',');
        static string procent(double v) => Math.Round(v * 100).ToString("0", CultureInfo.InvariantCulture) + "%";

        // ── kwadracik ──────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Mały kwadracik ze skrzynią (okno postaci, pasek sterowania): otwiera i zamyka okno ekwipunku. Zwraca jego pole
        /// (akcja „ekwipunek”).
        /// </summary>
        public static PoleOkna przycisk(IPlotno ctx, double x, double y, double s, bool otwarte, (double x, double y) kursor, double czas)
        {
            var o = new Obszar(x, y, s, s);
            var pod = nad(o, kursor);
            ctx.save();
            ctx.beginPath(); ctx.roundRect(x, y, s, s, Math.Max(4, s * 0.16));
            var gr = ctx.createLinearGradient(0, y, 0, y + s);
            if (otwarte) { gr.addColorStop(0, "#5c3c1a"); gr.addColorStop(1, "#2c1a0b"); }
            else { gr.addColorStop(0, "#0b0907"); gr.addColorStop(1, "#1b150f"); }
            ctx.fillStyle = gr; ctx.fill();
            if (pod || otwarte)
            {
                ctx.save(); ctx.clip();
                var bl = ctx.createRadialGradient(x + s / 2, y + s * 1.05, 2, x + s / 2, y + s, s * 0.9);
                bl.addColorStop(0, otwarte ? "rgba(255,190,90,0.4)" : "rgba(255,160,70,0.34)"); bl.addColorStop(1, "rgba(255,160,70,0)");
                ctx.fillStyle = bl; ctx.fillRect(x, y, s, s); ctx.restore();
            }
            ctx.strokeStyle = otwarte ? "rgba(250,220,150,0.95)" : pod ? "rgba(246,214,150,0.85)" : "rgba(204,160,92,0.6)";
            ctx.lineWidth = otwarte || pod ? 1.5 : 1; ctx.stroke();
            skrzynia(ctx, x + s * 0.47, y + s * 0.5, s * 0.6, otwarte, pod || otwarte ? 1 : 0.85);
            // klawisz w rogu
            ctx.font = $"600 {Js.Js.S(Math.Max(8, Math.Round(s * 0.24)))}px {Ink.SERIF_TYTUL}";
            ctx.textAlign = "right"; ctx.textBaseline = "alphabetic";
            ctx.fillStyle = otwarte ? "rgba(255,236,190,1)" : "rgba(226,196,140,0.85)";
            ctx.fillText(klawisz().ToUpperInvariant(), x + s - s * 0.09, y + s - s * 0.08);
            ctx.restore();
            return new PoleOkna { akcja = "ekwipunek", x = x, y = y, w = s, h = s };
        }

        /// <summary>Skrzynia z okuciami (kwadracik); otwarta — wieko odchylone, ze środka bije złote światło.</summary>
        static void skrzynia(IPlotno ctx, double cx, double cy, double s, bool otwarta, double alfa)
        {
            ctx.save();
            ctx.globalAlpha *= alfa;
            double l = cx - s / 2, p = cx + s / 2, gora = cy - s * 0.06, dol = cy + s * 0.36;
            if (otwarta)
            {
                // wnętrze i blask
                var bl = ctx.createRadialGradient(cx, gora, 1, cx, gora, s * 0.6);
                bl.addColorStop(0, "rgba(255,220,140,0.9)"); bl.addColorStop(1, "rgba(255,200,110,0)");
                ctx.fillStyle = bl; ctx.beginPath(); ctx.ellipse(cx, gora - s * 0.05, s * 0.5, s * 0.32, 0, 0, Math.PI * 2); ctx.fill();
                // wieko odchylone do tyłu
                ctx.beginPath(); ctx.moveTo(l, gora); ctx.lineTo(l + s * 0.08, gora - s * 0.36); ctx.lineTo(p - s * 0.08, gora - s * 0.36); ctx.lineTo(p, gora); ctx.closePath();
                ctx.fillStyle = "#6e4422"; ctx.fill(); ctx.strokeStyle = "rgba(40,22,8,0.95)"; ctx.lineWidth = 1; ctx.stroke();
                ctx.strokeStyle = "rgba(220,178,100,0.95)"; ctx.lineWidth = Math.Max(1, s * 0.06);
                ctx.beginPath(); ctx.moveTo(l + s * 0.22, gora - s * 0.02); ctx.lineTo(l + s * 0.26, gora - s * 0.34); ctx.moveTo(p - s * 0.22, gora - s * 0.02); ctx.lineTo(p - s * 0.26, gora - s * 0.34); ctx.stroke();
            }
            else
            {
                // wieko zaokrąglone
                ctx.beginPath(); ctx.moveTo(l, gora); ctx.lineTo(l, gora - s * 0.12); ctx.quadraticCurveTo(cx, gora - s * 0.42, p, gora - s * 0.12); ctx.lineTo(p, gora); ctx.closePath();
                ctx.fillStyle = "#7e4f26"; ctx.fill(); ctx.strokeStyle = "rgba(40,22,8,0.95)"; ctx.lineWidth = 1; ctx.stroke();
            }
            // skrzynia
            ctx.beginPath(); ctx.rect(l, gora, s, dol - gora);
            var dr = ctx.createLinearGradient(0, gora, 0, dol);
            dr.addColorStop(0, "#94602e"); dr.addColorStop(1, "#5e3a18");
            ctx.fillStyle = dr; ctx.fill(); ctx.strokeStyle = "rgba(40,22,8,0.95)"; ctx.lineWidth = 1; ctx.stroke();
            // okucia i zamek
            ctx.strokeStyle = "rgba(220,178,100,0.95)"; ctx.lineWidth = Math.Max(1, s * 0.07);
            ctx.beginPath();
            ctx.moveTo(l + s * 0.22, gora); ctx.lineTo(l + s * 0.22, dol); ctx.moveTo(p - s * 0.22, gora); ctx.lineTo(p - s * 0.22, dol);
            if (!otwarta) { ctx.moveTo(l + s * 0.22, gora); ctx.lineTo(l + s * 0.22, gora - s * 0.2); ctx.moveTo(p - s * 0.22, gora); ctx.lineTo(p - s * 0.22, gora - s * 0.2); }
            ctx.stroke();
            ctx.fillStyle = "rgba(236,196,110,1)";
            ctx.fillRect(cx - s * 0.08, gora - s * 0.02, s * 0.16, s * 0.17);
            ctx.fillStyle = "rgba(40,22,8,0.9)";
            ctx.fillRect(cx - s * 0.02, gora + s * 0.05, s * 0.04, s * 0.06);
            ctx.restore();
        }

        // ── ikony przedmiotów ──────────────────────────────────────────────────────────────────────────────────────

        /// <summary>Ikona przedmiotu (miecz, kilof, laska, zbroja, szata) w kwadracie o boku `s`, ze środkiem w (cx, cy).</summary>
        public static void ikona(IPlotno ctx, WzorPrzedmiotu w, double cx, double cy, double s, double alfa = 1)
        {
            ctx.save();
            ctx.globalAlpha *= alfa;
            ctx.translate(cx, cy);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            switch (w.rodzaj)
            {
                case "miecz": miecz(ctx, s, w.id); break;
                case "kilof": kilof(ctx, s, w.id); break;
                case "laska": laska(ctx, s, w.id); break;
                case "szata": szata(ctx, s, w.id); break;
                default: zbroja(ctx, s, w.id); break;
            }
            ctx.restore();
        }

        const string KONTUR = "rgba(26,14,6,0.95)";

        static CanvasGradient stal(IPlotno ctx, double x0, double x1, bool ciemna = false)
        {
            var g = ctx.createLinearGradient(x0, 0, x1, 0);
            g.addColorStop(0, ciemna ? "#9a968c" : "#eeeae0"); g.addColorStop(0.5, ciemna ? "#77746c" : "#c4c0b6"); g.addColorStop(1, ciemna ? "#55524c" : "#8e8a82");
            return g;
        }

        static void miecz(IPlotno ctx, double s, string id)
        {
            var dl = id == "miecz_krotki" ? 0.7 : id == "miecz_poltora" ? 1.06 : 0.9;
            double gora = -s * 0.5 * dl, jelec = s * 0.16, rekojesc = id == "miecz_poltora" ? s * 0.22 : s * 0.13, r = s * 0.045, b = s * (id == "miecz_poltora" ? 0.085 : 0.075);
            var koniec = jelec + s * 0.025 + rekojesc + r * 2;
            ctx.rotate(Math.PI / 4);
            ctx.translate(0, -(gora + koniec) / 2);
            // głownia
            ctx.beginPath(); ctx.moveTo(-b / 2, jelec); ctx.lineTo(-b / 2, gora + b * 1.6); ctx.lineTo(0, gora); ctx.lineTo(b / 2, gora + b * 1.6); ctx.lineTo(b / 2, jelec); ctx.closePath();
            ctx.fillStyle = stal(ctx, -b / 2, b / 2); ctx.fill(); ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.02); ctx.stroke();
            ctx.strokeStyle = "rgba(255,255,255,0.55)"; ctx.lineWidth = Math.Max(0.6, s * 0.012);
            ctx.beginPath(); ctx.moveTo(0, jelec - s * 0.03); ctx.lineTo(0, gora + b * 3); ctx.stroke();
            // jelec, rękojeść, głowica
            ctx.fillStyle = "#d8a850"; ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.018);
            ctx.beginPath(); ctx.roundRect(-s * 0.17, jelec - s * 0.025, s * 0.34, s * 0.05, s * 0.02); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "#5a3418";
            ctx.beginPath(); ctx.rect(-s * 0.028, jelec + s * 0.025, s * 0.056, rekojesc); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "#d8a850";
            ctx.beginPath(); ctx.arc(0, jelec + s * 0.025 + rekojesc + r, r, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
        }

        static void kilof(IPlotno ctx, double s, string id)
        {
            double H = id == "kilof_lekki" ? s * 0.3 : id == "kilof_gorniczy" ? s * 0.44 : s * 0.37;
            double t = id == "kilof_lekki" ? s * 0.07 : id == "kilof_gorniczy" ? s * 0.12 : s * 0.095;
            ctx.rotate(Math.PI / 4);
            // trzonek
            ctx.fillStyle = "#8a5a2e"; ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.018);
            ctx.beginPath(); ctx.roundRect(-s * 0.035, -s * 0.36, s * 0.07, s * 0.86, s * 0.03); ctx.fill(); ctx.stroke();
            // grot: półksiężyc w poprzek końca trzonka
            double y0 = -s * 0.36;
            ctx.beginPath();
            ctx.moveTo(-H, y0 + t * 1.3);
            ctx.quadraticCurveTo(0, y0 - t * 1.6, H, y0 + t * 1.3);
            ctx.lineTo(H * 0.86, y0 + t * 1.5);
            ctx.quadraticCurveTo(0, y0 + t * 0.15, -H * 0.86, y0 + t * 1.5);
            ctx.closePath();
            ctx.fillStyle = stal(ctx, -H, H, id == "kilof_gorniczy"); ctx.fill(); ctx.stroke();
            // obsada
            ctx.fillStyle = "#5c5850"; ctx.beginPath(); ctx.rect(-s * 0.055, y0 - t * 0.2, s * 0.11, t * 1.2); ctx.fill(); ctx.stroke();
        }

        static void laska(IPlotno ctx, double s, string id)
        {
            ctx.rotate(Math.PI / 5);
            double gora = -s * 0.44, dol = s * 0.5, g = id == "kij" ? s * 0.045 : s * 0.06;
            ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.018);
            ctx.fillStyle = id == "kij" ? "#a8804e" : "#7a4e26";
            ctx.beginPath(); ctx.roundRect(-g / 2, gora, g, dol - gora, g / 2); ctx.fill(); ctx.stroke();
            if (id == "kij")
            {
                // zakrzywiony koniec kija pielgrzyma
                ctx.strokeStyle = "#a8804e"; ctx.lineWidth = g;
                ctx.beginPath(); ctx.arc(-s * 0.09, gora, s * 0.09, 0, -Math.PI, true); ctx.stroke();
                ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.6, s * 0.012);
                ctx.beginPath(); ctx.arc(-s * 0.09, gora, s * 0.09 + g / 2, 0, -Math.PI, true); ctx.stroke();
                return;
            }
            // gałka
            ctx.fillStyle = id == "laska_okuta" ? "#8e8a82" : "#6a4020";
            ctx.beginPath(); ctx.arc(0, gora - s * 0.02, s * 0.065, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            if (id == "laska_okuta")
            {
                ctx.fillStyle = stal(ctx, -g, g, true);
                ctx.beginPath(); ctx.rect(-g * 0.7, gora + s * 0.06, g * 1.4, s * 0.07); ctx.fill(); ctx.stroke();
                ctx.beginPath(); ctx.rect(-g * 0.7, dol - s * 0.1, g * 1.4, s * 0.1); ctx.fill(); ctx.stroke();
            }
        }

        /// <summary>Tułów zbroi albo stroju roboczego — kształt wspólny, barwa i wzór według przedmiotu.</summary>
        static void zbroja(IPlotno ctx, double s, string id)
        {
            double y0 = -s * 0.36, y1 = s * 0.1, y2 = s * 0.42;
            void ksztalt()
            {
                ctx.beginPath();
                ctx.moveTo(-s * 0.1, y0); ctx.quadraticCurveTo(0, y0 + s * 0.11, s * 0.1, y0);
                ctx.lineTo(s * 0.35, y0 + s * 0.05); ctx.lineTo(s * 0.41, y0 + s * 0.25); ctx.lineTo(s * 0.28, y0 + s * 0.27);
                ctx.lineTo(s * 0.25, y1); ctx.lineTo(s * 0.3, y2); ctx.lineTo(-s * 0.3, y2); ctx.lineTo(-s * 0.25, y1);
                ctx.lineTo(-s * 0.28, y0 + s * 0.27); ctx.lineTo(-s * 0.41, y0 + s * 0.25); ctx.lineTo(-s * 0.35, y0 + s * 0.05);
                ctx.closePath();
            }
            string barwa = id switch
            {
                "kolczuga" or "kaftan_kolczy" => "#8e8c86", "przeszywanica" => "#b89a6a", "brygantyna" => "#7a2a1e", "plytowa" => "#c9c6be",
                "fartuch" => "#7a4a26", "kaftan" => "#b8a07a", "kurta" => "#6a4020", _ => "#8e8c86",
            };
            ksztalt();
            if (id == "plytowa") ctx.fillStyle = stal(ctx, -s * 0.4, s * 0.4); else ctx.fillStyle = barwa;
            ctx.fill();
            ctx.save(); ksztalt(); ctx.clip();
            switch (id)
            {
                case "kolczuga": case "kaftan_kolczy":
                    ctx.fillStyle = "rgba(40,38,34,0.55)";
                    for (var yy = y0; yy < y2; yy += s * 0.06)
                        for (var xx = -s * 0.42 + ((int)Math.Round((yy - y0) / (s * 0.06)) % 2) * s * 0.03; xx < s * 0.42; xx += s * 0.06)
                        { ctx.beginPath(); ctx.arc(xx, yy, s * 0.014, 0, Math.PI * 2); ctx.fill(); }
                    break;
                case "przeszywanica":
                    ctx.strokeStyle = "rgba(90,60,30,0.6)"; ctx.lineWidth = Math.Max(0.6, s * 0.014);
                    ctx.beginPath();
                    for (var k = -6; k <= 6; k++) { ctx.moveTo(-s * 0.5, y0 + k * s * 0.09); ctx.lineTo(s * 0.5, y0 + k * s * 0.09 + s * 0.5); }
                    ctx.stroke();
                    break;
                case "brygantyna": case "kurta":
                    ctx.fillStyle = id == "brygantyna" ? "rgba(236,196,110,0.95)" : "rgba(170,166,156,0.95)";
                    for (var yy = y0 + s * 0.12; yy < y2 - s * 0.02; yy += s * 0.09)
                        for (var xx = -s * 0.2; xx <= s * 0.21; xx += s * 0.1)
                        { ctx.beginPath(); ctx.arc(xx, yy, s * 0.016, 0, Math.PI * 2); ctx.fill(); }
                    break;
                case "plytowa":
                    ctx.strokeStyle = "rgba(60,56,50,0.7)"; ctx.lineWidth = Math.Max(0.7, s * 0.016);
                    ctx.beginPath(); ctx.moveTo(0, y0 + s * 0.08); ctx.lineTo(0, y1);
                    for (var k = 0; k < 3; k++) { ctx.moveTo(-s * 0.3, y1 + k * s * 0.1); ctx.lineTo(s * 0.3, y1 + k * s * 0.1); }
                    ctx.stroke();
                    ctx.fillStyle = "rgba(255,255,255,0.35)"; ctx.beginPath(); ctx.ellipse(-s * 0.12, y0 + s * 0.2, s * 0.05, s * 0.12, 0.3, 0, Math.PI * 2); ctx.fill();
                    break;
                case "fartuch":
                    ctx.strokeStyle = "rgba(40,22,8,0.6)"; ctx.lineWidth = Math.Max(0.7, s * 0.016);
                    ctx.beginPath(); ctx.moveTo(-s * 0.26, y1); ctx.lineTo(s * 0.26, y1); ctx.stroke();
                    ctx.fillStyle = "rgba(40,22,8,0.35)"; ctx.fillRect(-s * 0.12, y1 + s * 0.06, s * 0.24, s * 0.14);
                    break;
                case "kaftan":
                    ctx.fillStyle = "rgba(90,64,36,0.8)";
                    for (var k = 0; k < 4; k++) { ctx.beginPath(); ctx.arc(0, y0 + s * 0.16 + k * s * 0.1, s * 0.018, 0, Math.PI * 2); ctx.fill(); }
                    break;
            }
            ctx.restore();
            ksztalt(); ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.02); ctx.stroke();
        }

        /// <summary>Szata mnicha: kaptur, szerokie rękawy, sznur w pasie.</summary>
        static void szata(IPlotno ctx, double s, string id)
        {
            void ksztalt()
            {
                ctx.beginPath();
                ctx.moveTo(0, -s * 0.47);
                ctx.quadraticCurveTo(s * 0.17, -s * 0.46, s * 0.16, -s * 0.27);
                ctx.lineTo(s * 0.3, -s * 0.21);
                ctx.quadraticCurveTo(s * 0.42, -s * 0.12, s * 0.46, s * 0.1);
                ctx.lineTo(s * 0.31, s * 0.12); ctx.lineTo(s * 0.26, -s * 0.01);
                ctx.lineTo(s * 0.34, s * 0.46); ctx.lineTo(-s * 0.34, s * 0.46);
                ctx.lineTo(-s * 0.26, -s * 0.01); ctx.lineTo(-s * 0.31, s * 0.12); ctx.lineTo(-s * 0.46, s * 0.1);
                ctx.quadraticCurveTo(-s * 0.42, -s * 0.12, -s * 0.3, -s * 0.21);
                ctx.lineTo(-s * 0.16, -s * 0.27);
                ctx.quadraticCurveTo(-s * 0.17, -s * 0.46, 0, -s * 0.47);
                ctx.closePath();
            }
            ctx.fillStyle = id switch { "szata_lniana" => "#d8ccb0", "szata_gruba" => "#5a4a3a", "szata_pikowana" => "#8a7050", _ => "#6a4a2e" };
            ksztalt(); ctx.fill();
            ctx.save(); ksztalt(); ctx.clip();
            if (id == "szata_pikowana")
            {
                ctx.strokeStyle = "rgba(60,40,20,0.55)"; ctx.lineWidth = Math.Max(0.6, s * 0.014);
                ctx.beginPath();
                for (var k = -6; k <= 6; k++) { ctx.moveTo(-s * 0.5, -s * 0.2 + k * s * 0.09); ctx.lineTo(s * 0.5, -s * 0.2 + k * s * 0.09 + s * 0.4); ctx.moveTo(s * 0.5, -s * 0.2 + k * s * 0.09); ctx.lineTo(-s * 0.5, -s * 0.2 + k * s * 0.09 + s * 0.4); }
                ctx.stroke();
            }
            // fałdy, rękawy
            ctx.strokeStyle = "rgba(20,10,4,0.38)"; ctx.lineWidth = Math.Max(0.6, s * 0.014);
            ctx.beginPath();
            ctx.moveTo(-s * 0.1, s * 0.08); ctx.lineTo(-s * 0.13, s * 0.45); ctx.moveTo(s * 0.1, s * 0.08); ctx.lineTo(s * 0.13, s * 0.45);
            ctx.moveTo(s * 0.26, -s * 0.01); ctx.lineTo(s * 0.3, -s * 0.18); ctx.moveTo(-s * 0.26, -s * 0.01); ctx.lineTo(-s * 0.3, -s * 0.18);
            ctx.stroke();
            ctx.restore();
            // twarz w kapturze, sznur
            ctx.fillStyle = "rgba(20,10,4,0.85)"; ctx.beginPath(); ctx.ellipse(0, -s * 0.32, s * 0.07, s * 0.095, 0, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "#d8b878"; ctx.lineWidth = Math.Max(0.9, s * 0.028);
            ctx.beginPath(); ctx.moveTo(-s * 0.27, s * 0.05); ctx.lineTo(s * 0.27, s * 0.05); ctx.moveTo(s * 0.06, s * 0.05); ctx.lineTo(s * 0.08, s * 0.24); ctx.stroke();
            ksztalt(); ctx.strokeStyle = KONTUR; ctx.lineWidth = Math.Max(0.8, s * 0.02); ctx.stroke();
        }

        // ── okno ───────────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>Wysokość okna przy jednostce `i` i tylu rzędach skrzyni.</summary>
        static double wysokosc(double i, int rzedy, double pad) => pad * 1.6 + i * (3.1 + 1.3 + 2 * 3.75 + 1.3 + rzedy * 3.05 + 1.3 + 4 * 1.3 + 3.7);

        /// <summary>
        /// Okno ekwipunku postaci `c` — obok okna postaci (`obok` — jego prostokąt), a gdy tam się nie zmieści, przy prawej
        /// krawędzi płyty albo nad oknem postaci. `miejsce` jak w oknie postaci: księga u dołu (`prawa`, `gora`). Zwraca
        /// pola do dotknięcia. `wiadomosc` — odpowiedź na ostatnie dotknięcie (np. „Kuźnia ulepszy…”), w miejscu podpowiedzi.
        /// </summary>
        public static List<PoleEkwipunku> rysuj(IPlotno ctx, Plate g, Sim sim, Creature c, Obszar? obok, (double prawa, double gora)? miejsce,
            (double x, double y) kursor, double czas, string? wiadomosc = null)
        {
            var pola = new List<PoleEkwipunku>();
            var rola = SLud.rolaPostaci(c);
            if (rola == null) return pola;
            Ekwipunek.ekwipunek(c);
            var skrzynia_ = Ekwipunek.wSkrzyni(c).OrderBy(p => Ekwipunek.wzor(p)?.slot == "bron" ? 0 : 1)
                .ThenBy(p => Ekwipunek.wzor(p) is { } w ? Ekwipunek.KATALOG.IndexOf(w) : 999).ThenBy(p => p.nr).ToList();
            var rzedy = Math.Max(1, (skrzynia_.Count + 1) / 2);
            const double Y = 14;
            double i = Math.Max(12, Math.Min(15, g.w * 0.0115));
            double W = Math.Floor(Math.Max(320, Math.Min(400, i * 26)));
            double x = obok is { } o1 ? o1.x + o1.w + 10 : g.x + g.w - W - 12;
            if (x + W > g.x + g.w - 12) x = Math.Max(g.x + 12, g.x + g.w - 12 - W);
            double dol = obok is { } o2 ? o2.y + o2.h : g.y + g.h - 12;
            if (miejsce is { } mi && x + W > mi.prawa) dol = Math.Min(dol, mi.gora);
            // nie mieści się obok okna postaci — stoi nad nim
            if (obok is { } o3 && x < o3.x + o3.w + 4) dol = o3.y - 10;
            while (i > 10 && wysokosc(i, rzedy, Y) > dol - (g.y + 12)) i -= 0.5;
            double H = Math.Floor(wysokosc(i, rzedy, Y));
            double S = Math.Max(g.y + 12, dol - H);

            Panele.panelKamien(ctx, x, S, W, H, 10);
            pola.Add(new PoleEkwipunku { akcja = "tlo", x = x, y = S, w = W, h = H });
            ctx.save(); ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            double lx = x + Y, wew = W - Y * 2, yy = S + Y;
            string? podpowiedz = null;

            // nagłówek: „E K W I P U N E K”, ×, imię i rola, ile waży to, co na sobie
            ctx.font = $"{Js.Js.S(i * 0.72)}px {Ink.SERIF}"; ctx.fillStyle = ZLOTO;
            ctx.fillText("E K W I P U N E K", lx, yy + i * 0.7);
            double qx = x + W - Y - 6, qy = yy + i * 0.45;
            var zam = new Obszar(qx - 12, qy - 12, 24, 24);
            ctx.strokeStyle = nad(zam, kursor) ? "rgba(255,220,160,1)" : "rgba(204,170,120,0.7)"; ctx.lineWidth = 1.6; ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(qx - 5, qy - 5); ctx.lineTo(qx + 5, qy + 5); ctx.moveTo(qx + 5, qy - 5); ctx.lineTo(qx - 5, qy + 5); ctx.stroke();
            pola.Add(new PoleEkwipunku { akcja = "zamknij", x = zam.x, y = zam.y, w = zam.w, h = zam.h });
            var imie = Overlay.creatureName(c);
            ctx.font = $"600 {Js.Js.S(i * 1.3)}px {Ink.SERIF_TYTUL}"; ctx.fillStyle = "rgba(250,228,174,1)";
            ctx.shadowColor = "rgba(0,0,0,0.8)"; ctx.shadowBlur = 3;
            ctx.fillText(imie, lx, yy + i * 2.3, wew * 0.5); ctx.shadowBlur = 0;
            var szImienia = Math.Min(ctx.measureText(imie).width, wew * 0.5);
            ctx.font = $"{Js.Js.S(i * 0.82)}px {Ink.SERIF}"; ctx.fillStyle = OknoPostaci.barwaRoli(rola, 0.95);
            ctx.fillText("  " + SLud.NAZWA_ROLI[rola].ToLowerInvariant(), lx + szImienia, yy + i * 2.3);
            double kg = Ekwipunek.ciezar(c), kg0 = Ekwipunek.ciezarStartowy(rola);
            ctx.textAlign = "right"; ctx.font = $"italic {Js.Js.S(i * 0.85)}px {Ink.SERIF}";
            ctx.fillStyle = kg > kg0 + 1e-9 ? GORZEJ : kg < kg0 - 1e-9 ? LEPIEJ : PRZYGASZONY;
            ctx.fillText($"na sobie {liczba(kg)} kg", lx + wew, yy + i * 2.3);
            ctx.textAlign = "left";
            yy += i * 3.1;

            // ── na sobie: broń i strój, z ulepszeniem w kuźni
            sekcja(ctx, "N A   S O B I E", lx, wew, yy + i * 0.75, i, null);
            yy += i * 1.3;
            double a = i * 3.4;
            foreach (var slot in Ekwipunek.SLOTY)
            {
                var p = Ekwipunek.zalozony(c, slot);
                var wz = p == null ? null : Ekwipunek.wzor(p);
                var karta = new Obszar(lx, yy, wew, a);
                var podKarta = nad(karta, kursor);
                tloKarty(ctx, karta, podKarta);
                double ik = a - 8;
                ramkaIkony(ctx, lx + 4, yy + 4, ik);
                if (p != null && wz != null)
                {
                    ikona(ctx, wz, lx + 4 + ik / 2, yy + 4 + ik / 2, ik * 0.82);
                    var zl = Ekwipunek.zlecenie(sim, c, p);
                    double bw = Math.Max(i * 5.2, 64), bh = a - i * 0.9, bx = lx + wew - bw - 6, by = yy + (a - bh) / 2;
                    double tx = lx + ik + 14, tw = bx - tx - 8;
                    ctx.font = $"{Js.Js.S(i * 0.98)}px {Ink.SERIF}"; ctx.fillStyle = JASNY;
                    ctx.fillText(wz.nazwa, tx, yy + i * 1.2, tw);
                    var r = i * 0.27;
                    pipki(ctx, tx, yy + i * 1.86, p.poziom, r);
                    ctx.font = $"italic {Js.Js.S(i * 0.78)}px {Ink.SERIF}"; ctx.fillStyle = OPIS;
                    ctx.fillText(liczbyPrzedmiotu(p, wz), tx + szerPipek(r) + 7, yy + i * 2.12, tw - szerPipek(r) - 7);
                    var stan = Ekwipunek.stanUlepszenia(sim, c, p);
                    if (stan != null)
                    {
                        ctx.font = $"italic {Js.Js.S(i * 0.76)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(240,200,120,0.98)";
                        ctx.fillText($"ulepszenie: {stan}", tx, yy + i * 3.0, tw);
                    }
                    var przyc = new Obszar(bx, by, bw, bh);
                    var (zelazo, tikow) = Ekwipunek.kosztUlepszenia(p);
                    bool podPrzyciskiem;
                    if (p.poziom >= Ekwipunek.MAKS_POZIOM)
                    {
                        podPrzyciskiem = przyciskKarty(ctx, przyc, $"Poziom {Js.Js.S(p.poziom)}", "najwyższy", false, kursor, i);
                        if (nad(przyc, kursor)) podpowiedz = $"{wz.nazwa} ma już najwyższy poziom.";
                    }
                    else if (zl != null)
                    {
                        podPrzyciskiem = przyciskKarty(ctx, przyc, "Odwołaj", "ulepszenie", true, kursor, i);
                        pola.Add(new PoleEkwipunku { akcja = "odwolaj", nr = p.nr, x = bx, y = by, w = bw, h = bh });
                        if (podPrzyciskiem) podpowiedz = zl.kuznia != null ? "Odwołaj ulepszenie — kuźnia odda wzięte żelazo." : "Odwołaj ulepszenie (jeszcze czeka w kolejce).";
                    }
                    else
                    {
                        podPrzyciskiem = przyciskKarty(ctx, przyc, "Ulepsz", $"{Js.Js.S(zelazo)} żelaza", true, kursor, i);
                        pola.Add(new PoleEkwipunku { akcja = "ulepsz", nr = p.nr, x = bx, y = by, w = bw, h = bh });
                        if (podPrzyciskiem)
                        {
                            var sek = Math.Ceiling(tikow / TEMPO.tikowNaSekunde);
                            var potem = new Przedmiot { wzor = p.wzor, poziom = p.poziom + 1 };
                            podpowiedz = $"Kuźnia ulepszy: {wz.nazwa.ToLowerInvariant()} na poziom {Js.Js.S(p.poziom + 1)} ({liczbyPrzedmiotu(potem, wz, false)})"
                                + $" — {Js.Js.S(zelazo)} żelaza (masz {Js.Js.S(Math.Floor(sim.zelazo))}), ok. {Js.Js.S(sek)} s pracy grabarza w kuźni.";
                        }
                    }
                    if (podKarta && !podPrzyciskiem && podpowiedz == null) podpowiedz = $"{wz.nazwa} (poziom {Js.Js.S(p.poziom)}): {wz.opis}";
                }
                else
                {
                    ctx.font = $"italic {Js.Js.S(i * 0.86)}px {Ink.SERIF}"; ctx.fillStyle = PRZYGASZONY;
                    ctx.fillText($"{Ekwipunek.nazwaSlotu(slot).ToLowerInvariant()}: nic", lx + ik + 14, yy + a / 2 + i * 0.3);
                }
                yy += a + i * 0.35;
            }

            // ── skrzynia: dotknięcie zakłada
            yy += i * 0.05;
            sekcja(ctx, "W   S K R Z Y N I", lx, wew, yy + i * 0.75, i, "nie waży · dotknij, by założyć");
            yy += i * 1.3;
            double kh = i * 2.7, odst = i * 0.35, kw = (wew - odst) / 2;
            for (int n = 0; n < skrzynia_.Count; n++)
            {
                var p = skrzynia_[n];
                var wz = Ekwipunek.wzor(p);
                if (wz == null) continue;
                var o = new Obszar(lx + (n % 2) * (kw + odst), yy + (n / 2) * (kh + odst), kw, kh);
                var pod = nad(o, kursor);
                var swoja = wz.rola == rola;
                tloKarty(ctx, o, pod && swoja);
                double ik = kh - 6;
                ramkaIkony(ctx, o.x + 3, o.y + 3, ik);
                ikona(ctx, wz, o.x + 3 + ik / 2, o.y + 3 + ik / 2, ik * 0.82, swoja ? 1 : 0.4);
                double tx = o.x + ik + 9, tw = o.x + o.w - tx - 5;
                ctx.font = $"{Js.Js.S(i * 0.86)}px {Ink.SERIF}"; ctx.fillStyle = swoja ? JASNY : PRZYGASZONY;
                ctx.fillText(wz.nazwa, tx, o.y + kh * 0.42, tw);
                ctx.font = $"italic {Js.Js.S(i * 0.72)}px {Ink.SERIF}"; ctx.fillStyle = OPIS;
                ctx.fillText(krotkieLiczby(p, wz), tx, o.y + kh * 0.8, tw);
                if (swoja) pola.Add(new PoleEkwipunku { akcja = "zaloz", nr = p.nr, x = o.x, y = o.y, w = o.w, h = o.h });
                if (pod) podpowiedz = swoja ? opisPrzymiarki(sim, c, rola, p, wz) : $"{wz.nazwa} — nie dla tej roli.";
            }
            if (skrzynia_.Count == 0)
            {
                ctx.font = $"italic {Js.Js.S(i * 0.82)}px {Ink.SERIF}"; ctx.fillStyle = PRZYGASZONY;
                ctx.fillText("pusto", lx, yy + kh * 0.55);
            }
            yy += rzedy * (kh + odst);

            // ── statystyki postaci
            sekcja(ctx, "S T A T Y S T Y K I", lx, wew, yy + i * 0.75, i, null);
            yy += i * 1.3;
            var staty = statystyki(sim, c, rola);
            double kol = (wew - i) / 2;
            for (int n = 0; n < staty.Count; n++)
            {
                var (et, wart, oc) = staty[n];
                double sx = lx + (n % 2) * (kol + i), sy = yy + (n / 2) * i * 1.3 + i * 0.95;
                ctx.font = $"{Js.Js.S(i * 0.82)}px {Ink.SERIF}"; ctx.textAlign = "left"; ctx.fillStyle = PRZYGASZONY;
                ctx.fillText(et, sx, sy, kol * 0.55);
                ctx.font = $"600 {Js.Js.S(i * 0.9)}px {Ink.SERIF}"; ctx.textAlign = "right";
                ctx.fillStyle = oc > 0 ? LEPIEJ : oc < 0 ? GORZEJ : JASNY;
                ctx.fillText(wart, sx + kol, sy, kol * 0.6);
                // kropki między nazwą a liczbą
                ctx.strokeStyle = "rgba(204,160,92,0.22)"; ctx.lineWidth = 1; ctx.setLineDash(1, 3);
                ctx.beginPath(); ctx.moveTo(sx + Math.Min(kol * 0.55, ctx.measureText(et).width) + 6, sy - i * 0.12); ctx.lineTo(sx + kol * 0.42, sy - i * 0.12); ctx.stroke();
                ctx.setLineDash();
            }
            ctx.textAlign = "left";
            yy += Math.Ceiling(staty.Count / 2.0) * i * 1.3;

            // ── podpowiedź: o rzeczy pod wskaźnikiem albo jak to działa
            var napis = wiadomosc ?? podpowiedz ?? "Im więcej waży to, co na sobie, tym wolniej chodzi, szybciej się męczy i szybciej głodnieje.";
            ctx.font = $"{(wiadomosc != null ? "600 " : "")}italic {Js.Js.S(i * 0.8)}px {Ink.SERIF}";
            ctx.fillStyle = wiadomosc != null ? "rgba(250,206,120,1)" : podpowiedz != null ? "rgba(240,222,180,0.95)" : PRZYGASZONY;
            var linie = OknoPostaci.lamLinie(ctx, napis, wew, 3);
            for (int z = 0; z < linie.Count; z++) ctx.fillText(linie[z], lx, yy + i * 0.95 + z * i * 1.1);
            ctx.restore();
            return pola;
        }

        static void sekcja(IPlotno ctx, string napis, double lx, double wew, double y, double i, string? zPrawej)
        {
            ctx.save();
            ctx.font = $"{Js.Js.S(i * 0.7)}px {Ink.SERIF}"; ctx.textAlign = "left";
            var tw = ctx.measureText(napis).width;
            ctx.fillStyle = ZLOTO; ctx.fillText(napis, lx, y);
            var koniec = lx + wew;
            if (zPrawej != null)
            {
                ctx.font = $"italic {Js.Js.S(i * 0.7)}px {Ink.SERIF}"; ctx.textAlign = "right"; ctx.fillStyle = PRZYGASZONY;
                ctx.fillText(zPrawej, lx + wew, y);
                koniec = lx + wew - ctx.measureText(zPrawej).width - 8;
            }
            if (koniec > lx + tw + 16)
            {
                ctx.strokeStyle = "rgba(204,160,92,0.4)"; ctx.lineWidth = 1;
                ctx.beginPath(); ctx.moveTo(lx + tw + 8, y - i * 0.25); ctx.lineTo(koniec, y - i * 0.25); ctx.stroke();
            }
            ctx.restore();
        }

        static void tloKarty(IPlotno ctx, Obszar d, bool pod)
        {
            ctx.save();
            ctx.beginPath(); ctx.roundRect(d.x, d.y, d.w, d.h, 5);
            var g = ctx.createLinearGradient(0, d.y, 0, d.y + d.h);
            g.addColorStop(0, "#090706"); g.addColorStop(1, "#17120e"); ctx.fillStyle = g; ctx.fill();
            if (pod)
            {
                ctx.save(); ctx.clip();
                var r = ctx.createRadialGradient(d.x + d.w * 0.3, d.y + d.h * 1.1, 2, d.x + d.w * 0.3, d.y + d.h, d.w * 0.7);
                r.addColorStop(0, "rgba(255,160,70,0.26)"); r.addColorStop(1, "rgba(255,160,70,0)");
                ctx.fillStyle = r; ctx.fillRect(d.x, d.y, d.w, d.h); ctx.restore();
            }
            ctx.strokeStyle = pod ? "rgba(222,206,172,0.6)" : "rgba(222,206,172,0.18)"; ctx.lineWidth = 1; ctx.stroke();
            ctx.restore();
        }

        static void ramkaIkony(IPlotno ctx, double x, double y, double s)
        {
            ctx.save();
            ctx.beginPath(); ctx.roundRect(x, y, s, s, 4);
            var g = ctx.createRadialGradient(x + s / 2, y + s * 0.45, 1, x + s / 2, y + s / 2, s * 0.7);
            g.addColorStop(0, "rgba(74,50,28,0.95)"); g.addColorStop(1, "rgba(20,14,9,0.95)");
            ctx.fillStyle = g; ctx.fill();
            ctx.strokeStyle = "rgba(204,160,92,0.45)"; ctx.lineWidth = 1; ctx.stroke();
            ctx.restore();
        }

        /// <summary>Przycisk na karcie: napis i pod nim drobniej (koszt, stan). Zwraca, czy wskaźnik jest nad nim.</summary>
        static bool przyciskKarty(IPlotno ctx, Obszar b, string gora, string dol, bool czynny, (double x, double y) kursor, double i)
        {
            var pod = nad(b, kursor);
            var swieci = czynny && pod;
            ctx.save();
            ctx.beginPath(); ctx.roundRect(b.x, b.y, b.w, b.h, 6);
            ctx.fillStyle = !czynny ? "rgba(30,24,18,0.7)" : swieci ? "rgba(96,60,26,0.98)" : "rgba(54,35,16,0.95)"; ctx.fill();
            ctx.strokeStyle = !czynny ? "rgba(150,130,100,0.3)" : swieci ? "rgba(250,220,150,0.95)" : "rgba(204,160,92,0.65)";
            ctx.lineWidth = swieci ? 1.4 : 1; ctx.stroke();
            ctx.textAlign = "center"; ctx.textBaseline = "alphabetic";
            ctx.font = $"600 {Js.Js.S(i * 0.9)}px {Ink.SERIF}";
            ctx.fillStyle = czynny ? (swieci ? "rgba(255,240,200,1)" : JASNY) : "rgba(170,156,134,0.7)";
            ctx.fillText(gora, b.x + b.w / 2, b.y + b.h * 0.47, b.w - 6);
            ctx.font = $"italic {Js.Js.S(i * 0.7)}px {Ink.SERIF}";
            ctx.fillStyle = czynny ? "rgba(214,180,120,0.95)" : "rgba(150,130,110,0.6)";
            ctx.fillText(dol, b.x + b.w / 2, b.y + b.h * 0.82, b.w - 6);
            ctx.restore();
            return pod;
        }

        /// <summary>Poziom: pięć rombów, zapalone do poziomu rzeczy.</summary>
        static void pipki(IPlotno ctx, double x, double y, double poziom, double r)
        {
            ctx.save();
            for (var k = 0; k < Ekwipunek.MAKS_POZIOM; k++)
            {
                var cx = x + r + k * r * 2.6;
                ctx.beginPath(); ctx.moveTo(cx, y - r); ctx.lineTo(cx + r, y); ctx.lineTo(cx, y + r); ctx.lineTo(cx - r, y); ctx.closePath();
                if (k < poziom) { ctx.fillStyle = "rgba(240,196,110,0.98)"; ctx.fill(); }
                ctx.strokeStyle = "rgba(204,160,92,0.75)"; ctx.lineWidth = 0.9; ctx.stroke();
            }
            ctx.restore();
        }

        static double szerPipek(double r) => r * 2 + (Ekwipunek.MAKS_POZIOM - 1) * r * 2.6;

        /// <summary>„obrażenia 11,5 · 1,5 kg”, „ochrona 25 · 12 kg”, kilof — z tempem kucia.</summary>
        static string liczbyPrzedmiotu(Przedmiot p, WzorPrzedmiotu w, bool zWaga = true)
        {
            var t = w.slot == "bron" ? $"obrażenia {liczba(Ekwipunek.obrazenia(p))}" : $"ochrona {liczba(Ekwipunek.ochrona(p))}";
            if (w.rodzaj == "kilof") t += $" · kucie {procent(Ekwipunek.kopanie(p))}";
            return zWaga ? t + $" · {liczba(w.waga)} kg" : t;
        }

        /// <summary>Krótko, do karty w skrzyni: „obr. 14 · 3 kg”, „ochr. 30 · 16 kg”.</summary>
        static string krotkieLiczby(Przedmiot p, WzorPrzedmiotu w)
        {
            var t = w.slot == "bron" ? $"obr. {liczba(Ekwipunek.obrazenia(p))}" : $"ochr. {liczba(Ekwipunek.ochrona(p))}";
            t += $" · {liczba(w.waga)} kg";
            return p.poziom > 1 ? t + $" · poz. {Js.Js.S(p.poziom)}" : t;
        }

        /// <summary>
        /// Podpowiedź do rzeczy w skrzyni: opis i co się zmieni po założeniu — tymi samymi liczbami co w statystykach
        /// („szybkość 103% zamiast 110%”).
        /// </summary>
        static string opisPrzymiarki(Sim sim, Creature c, string rola, Przedmiot p, WzorPrzedmiotu w)
        {
            var teraz = Ekwipunek.zalozony(c, w.slot);
            var (sz, gl) = Ekwipunek.poZalozeniu(c, p);
            double sz0 = wzgledem(sim, c, rola, "szybkosc"), gl0 = wzgledem(sim, c, rola, "glod");
            double sz1 = sz0 / Ekwipunek.mnoznikSzybkosci(c) * sz, gl1 = gl0 / Ekwipunek.mnoznikGlodu(c) * gl;
            var zmiany = new List<string>();
            double a = teraz == null ? 0 : w.slot == "bron" ? Ekwipunek.obrazenia(teraz) : Ekwipunek.ochrona(teraz);
            double b = w.slot == "bron" ? Ekwipunek.obrazenia(p) : Ekwipunek.ochrona(p);
            if (liczba(a) != liczba(b)) zmiany.Add($"{(w.slot == "bron" ? "obrażenia" : "ochrona")} {liczba(b)} zamiast {liczba(a)}");
            if (procent(sz0) != procent(sz1)) zmiany.Add($"szybkość {procent(sz1)} zamiast {procent(sz0)}");
            if (procent(gl0) != procent(gl1)) zmiany.Add($"głodnieje {procent(gl1)} zamiast {procent(gl0)}");
            var t = $"{w.nazwa}: {w.opis}";
            return zmiany.Count > 0 ? t + " Po założeniu: " + string.Join(", ", zmiany) + "." : t;
        }

        /// <summary>Mnożnik postaci (`co`: szybkosc, glod, sila…) względem podstawy jej roli — 1 to 100%.</summary>
        static double wzgledem(Sim sim, Creature c, string rola, string co)
        {
            var b = LUD.role[rola][co];
            return b == 0 ? 1 : SLud.mnoznik(sim, c, co) / b;
        }

        /// <summary>
        /// Statystyki postaci (nazwa, wartość, ocena: 1 — lepiej niż z zestawem startowym, −1 — gorzej, 0 — tak samo).
        /// Liczby to wszystko naraz (rola, siła, błogosławieństwo, głód, ekwipunek); barwa mówi tylko, co zmienił ekwipunek.
        /// </summary>
        static List<(string, string, int)> statystyki(Sim sim, Creature c, string rola)
        {
            double wzg(string co) => wzgledem(sim, c, rola, co);
            static int ocen(double v, double baza, bool wiecejLepiej) => Math.Abs(v - baza) < 1e-6 ? 0 : (v > baza) == wiecejLepiej ? 1 : -1;
            var bron = Ekwipunek.zalozony(c, "bron"); var stroj = Ekwipunek.zalozony(c, "stroj");
            var b0 = Ekwipunek.startowy(rola, "bron"); var s0 = Ekwipunek.startowy(rola, "stroj");
            double obr = bron != null ? Ekwipunek.obrazenia(bron) : 0, ochr = stroj != null ? Ekwipunek.ochrona(stroj) : 0;
            double kg = Ekwipunek.ciezar(c), kg0 = Ekwipunek.ciezarStartowy(rola);
            double sz = wzg("szybkosc"), gl = wzg("glod"), sila = wzg("sila") * Sila.Mnoznik(c);
            var l = new List<(string, string, int)>
            {
                ("Życie", $"{Js.Js.S(Math.Max(0, Math.Floor(c.hp)))} / {Js.Js.S(Math.Floor(SLud.maxHp(sim, c)))}", 0),
                ("Ciężar", $"{liczba(kg)} kg", ocen(kg, kg0, false)),
                ("Obrażenia", liczba(obr), ocen(obr, b0?.obrazenia ?? obr, true)),
                ("Szybkość", procent(sz), ocen(Ekwipunek.mnoznikSzybkosci(c), 1, true)),
                ("Ochrona", liczba(ochr) + (Zbroja.nosi(c, "tarcza") ? " + tarcza" : ""), ocen(ochr, s0?.ochrona ?? ochr, true)),
                ("Głodnieje", procent(gl), ocen(Ekwipunek.mnoznikGlodu(c), 1, false)),
                ("Siła ciosu", procent(sila), ocen(Ekwipunek.mnoznikBroni(c), 1, true)),
            };
            if (rola == "robotnik") { var k = wzg("kopanie") * Sila.Mnoznik(c) * Ekwipunek.mnoznikKopania(c); l.Add(("Kopanie", procent(k), ocen(Ekwipunek.mnoznikKopania(c), 1, true))); }
            else if (rola == "pobozny") l.Add(("Modlitwa", procent(wzg("modlitwa")), 0));
            else l.Add(("Poziom siły", Js.Js.S(Sila.Poziom(c)), 0));
            return l;
        }
    }
}
