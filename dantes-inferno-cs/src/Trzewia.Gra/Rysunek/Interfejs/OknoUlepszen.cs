// (17.12, prośba użytkownika: „usuń system ekwipunku — to był błąd, dodaj na dole ekranu drzewo ulepszeń; ma być spore,
// ale jedno, nie osobne dla każdej postaci”) OKNO DRZEWA ULEPSZEŃ. Otwiera je medalion z drzewem obok młotka (albo
// klawisz U); stoi na dole ekranu, nad księgą. Z lewej korzeń — szóstka — i pień, z niego trzy gałęzie po osiem węzłów:
// obrażenia (płaci się krwią), chód (jedzeniem z worów i wiader), kopanie (żelazem). Kupione węzły świecą barwą gałęzi,
// następny do kupienia ma cenę i złotą obwódkę, dalsze są ciemne. Dotknięcie następnego węzła kupuje go (gdy starczy
// zasobu); pod drzewem opis węzła pod kursorem. Liczby: Symulacja/DrzewoUlepszen.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Symulacja;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Pole okna drzewa: 'kup' (z gałęzią), 'zamknij' albo 'tlo'.</summary>
    public sealed class PoleUlepszen { public string akcja = "", galaz = ""; public double x, y, w, h; }

    public static class OknoUlepszen
    {
        /// <summary>Klawisz okna drzewa (domyślnie U).</summary>
        public static string klawisz() => Keybinds.nazwaKlawisza(Keybinds.klawisze[Akcja.ulepszenia]);

        /// <summary>Barwa gałęzi (r, g, b).</summary>
        public static (int r, int g, int b) barwa(string galaz) => galaz switch
        {
            "obrazenia" => (200, 56, 42),
            "chod" => (146, 172, 74),
            _ => (170, 176, 188),
        };

        static Styl rgba((int r, int g, int b) c, double a) => Barwa.Rgba(c.r, c.g, c.b, a);
        static string procent(double v) => "+" + Math.Round(v * 100).ToString("0", CultureInfo.InvariantCulture) + "%";

        /// <summary>Prostokąt okna: wyśrodkowany nad medalionami księgi, przy dolnej krawędzi płyty.</summary>
        public static Obszar miejsce(Plate plate, double gornaPasa)
        {
            var w = Math.Floor(Math.Min(1060, Math.Max(760, plate.w * 0.62)));
            var h = Math.Floor(Math.Min(340, Math.Max(290, plate.h * 0.34)));
            var x = Math.Floor(plate.x + (plate.w - w) / 2);
            var y = Math.Floor(gornaPasa - 54 - h);
            return new Obszar(x, Math.Max(plate.y + 10, y), w, h);
        }

        /// <summary>Rysuje okno drzewa; zwraca pola do kliknięcia.</summary>
        public static List<PoleUlepszen> rysuj(IPlotno ctx, Sim sim, Obszar o, (double x, double y) kursor, double czas, string? wiadomosc)
        {
            var pola = new List<PoleUlepszen> { new PoleUlepszen { akcja = "tlo", x = o.x, y = o.y, w = o.w, h = o.h } };
            bool nad(double x, double y, double w, double h) => kursor.x >= x && kursor.x <= x + w && kursor.y >= y && kursor.y <= y + h;
            Panele.panelKamien(ctx, o.x, o.y, o.w, o.h, 10);
            ctx.save();
            double pad = 16, rozmiar = Math.Max(13, Math.Min(16, o.w * 0.015));
            // tytuł
            ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            ctx.font = $"600 {Js.Js.S(rozmiar * 1.55)}px {Ink.SERIF_TYTUL}"; ctx.fillStyle = "rgba(250,228,174,1)";
            ctx.shadowColor = "rgba(0,0,0,0.8)"; ctx.shadowBlur = 3;
            ctx.fillText("Drzewo ulepszeń", o.x + pad, o.y + pad + rozmiar * 1.2);
            ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
            var szer = ctx.measureText("Drzewo ulepszeń").width;
            ctx.font = $"italic {Js.Js.S(rozmiar * 0.88)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(214,190,150,0.85)";
            ctx.fillText($"wspólne dla całej szóstki · kupione: {Js.Js.S(DrzewoUlepszen.kupionych(sim))} z {Js.Js.S(DrzewoUlepszen.GALEZIE.Sum(g => g.wezly.Length))} · {klawisz().ToUpperInvariant()} zamyka",
                o.x + pad + szer + 14, o.y + pad + rozmiar * 1.2);
            // ×
            double qx = o.x + o.w - pad - 6, qy = o.y + pad + 4;
            var naX = Math.Abs(kursor.x - qx) < 12 && Math.Abs(kursor.y - qy) < 12;
            ctx.strokeStyle = naX ? "rgba(255,220,160,1)" : "rgba(204,170,120,0.7)"; ctx.lineWidth = 1.6; ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(qx - 5, qy - 5); ctx.lineTo(qx + 5, qy + 5); ctx.moveTo(qx + 5, qy - 5); ctx.lineTo(qx - 5, qy + 5); ctx.stroke();
            pola.Add(new PoleUlepszen { akcja = "zamknij", x = qx - 12, y = qy - 12, w = 24, h = 24 });

            // układ: korzeń z lewej, trzy gałęzie rzędami
            double gora = o.y + pad + rozmiar * 2.4, dol = o.y + o.h - pad - rozmiar * 2.6;
            double wiersz = (dol - gora) / 3;
            double korzenX = o.x + pad + 34, korzenY = gora + wiersz * 1.5;
            double opisX = korzenX + 56, opisW = Math.Min(190, o.w * 0.2);
            double wezlyX0 = opisX + opisW + 18, wezlyX1 = o.x + o.w - pad - 26;
            var galezie = DrzewoUlepszen.GALEZIE;
            WezelUlepszenia? podKursorem = null; GalazUlepszen? galazPod = null; int nrPod = -1;

            // pień i korzeń
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.strokeStyle = "rgba(20,10,4,0.9)"; ctx.lineWidth = 9;
            ctx.beginPath(); ctx.moveTo(korzenX, gora + wiersz * 0.5); ctx.lineTo(korzenX, gora + wiersz * 2.5); ctx.stroke();
            ctx.strokeStyle = "rgba(128,88,52,1)"; ctx.lineWidth = 5;
            ctx.beginPath(); ctx.moveTo(korzenX, gora + wiersz * 0.5); ctx.lineTo(korzenX, gora + wiersz * 2.5); ctx.stroke();
            ctx.beginPath(); ctx.arc(korzenX, korzenY, 22, 0, Math.PI * 2);
            var gk = ctx.createRadialGradient(korzenX - 6, korzenY - 8, 2, korzenX, korzenY, 24);
            gk.addColorStop(0, "#6a4a2a"); gk.addColorStop(1, "#2a1a0c"); ctx.fillStyle = gk; ctx.fill();
            ctx.lineWidth = 2; ctx.strokeStyle = "rgba(224,180,110,0.9)"; ctx.stroke();
            ctx.font = $"600 {Js.Js.S(rozmiar * 1.25)}px {Ink.SERIF_TYTUL}"; ctx.textAlign = "center"; ctx.fillStyle = "rgba(250,228,174,1)";
            ctx.fillText("6", korzenX, korzenY + rozmiar * 0.45);

            for (int gi = 0; gi < galezie.Length; gi++)
            {
                var g = galezie[gi];
                var b = barwa(g.id);
                double cy = gora + wiersz * (gi + 0.5);
                var poz = (int)DrzewoUlepszen.poziom(sim, g.id);
                var nast = DrzewoUlepszen.nastepny(sim, g.id);
                var czemu = DrzewoUlepszen.czemuNie(sim, g.id);
                // gałąź od pnia
                ctx.strokeStyle = "rgba(128,88,52,1)"; ctx.lineWidth = 4;
                ctx.beginPath(); ctx.moveTo(korzenX, cy); ctx.lineTo(opisX - 8, cy); ctx.stroke();
                // nagłówek gałęzi: ikona zasobu, nazwa, premia
                Ksiega.ikonaZasobu(ctx, g.zasob, opisX + 13, cy - 2, 24, czas);
                ctx.textAlign = "left";
                ctx.font = $"600 {Js.Js.S(rozmiar * 1.15)}px {Ink.SERIF_TYTUL}"; ctx.fillStyle = rgba(b, 1);
                ctx.fillText(g.nazwa, opisX + 32, cy - 3);
                ctx.font = $"italic {Js.Js.S(rozmiar * 0.8)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(220,200,164,0.9)";
                var premia = poz > 0 ? $"{procent(g.zaWezel * poz)} · {poz}/{g.wezly.Length}" : $"0/{g.wezly.Length} · płaci się: {DrzewoUlepszen.nazwaZasobu(g.zasob)}";
                ctx.fillText(premia, opisX + 32, cy + rozmiar * 0.95, opisW - 30);
                // łańcuch węzłów
                var n = g.wezly.Length;
                double krok = (wezlyX1 - wezlyX0) / Math.Max(1, n - 1), r = Math.Max(13, Math.Min(19, krok * 0.27));
                for (int i = 0; i < n - 1; i++)
                {
                    double x0 = wezlyX0 + i * krok, x1 = x0 + krok;
                    ctx.strokeStyle = i < poz - 1 ? rgba(b, 0.95) : i < poz ? rgba(b, 0.55) : "rgba(90,70,50,0.7)";
                    ctx.lineWidth = i < poz ? 3.5 : 2;
                    ctx.beginPath(); ctx.moveTo(x0 + r, cy); ctx.lineTo(x1 - r, cy); ctx.stroke();
                }
                ctx.strokeStyle = poz > 0 ? rgba(b, 0.9) : "rgba(128,88,52,1)"; ctx.lineWidth = poz > 0 ? 3.5 : 2.5;
                ctx.beginPath(); ctx.moveTo(opisX + opisW - 4, cy); ctx.lineTo(wezlyX0 - r, cy); ctx.stroke();
                for (int i = 0; i < n; i++)
                {
                    double x = wezlyX0 + i * krok;
                    var kupiony = i < poz;
                    var nastepny = i == poz;
                    var pod = nad(x - r - 2, cy - r - 2, r * 2 + 4, r * 2 + 4);
                    if (pod) { podKursorem = g.wezly[i]; galazPod = g; nrPod = i; }
                    ctx.save();
                    if (kupiony) { ctx.shadowColor = rgba(b, 0.8); ctx.shadowBlur = 8; }
                    else if (nastepny && czemu == null) { ctx.shadowColor = "rgba(255,206,120,0.9)"; ctx.shadowBlur = 6 + (Nastroj.wolnoRuszac() ? 6 * (0.5 + 0.5 * JsM.Sin(czas * 0.005)) : 4); }
                    ctx.beginPath(); ctx.arc(x, cy, r, 0, Math.PI * 2);
                    var gw = ctx.createRadialGradient(x - r * 0.3, cy - r * 0.4, 1, x, cy, r);
                    if (kupiony) { gw.addColorStop(0, rgba((Math.Min(255, b.r + 60), Math.Min(255, b.g + 60), Math.Min(255, b.b + 60)), 1)); gw.addColorStop(1, rgba((b.r / 2, b.g / 2, b.b / 2), 1)); }
                    else { gw.addColorStop(0, pod && nastepny ? "#3a2a1c" : "#22180f"); gw.addColorStop(1, "#0c0806"); }
                    ctx.fillStyle = gw; ctx.fill(); ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                    ctx.lineWidth = nastepny ? 2.2 : 1.4;
                    ctx.strokeStyle = kupiony ? "rgba(255,236,196,0.85)" : nastepny ? (czemu == null ? "rgba(236,196,110,1)" : "rgba(180,140,90,0.8)") : "rgba(110,86,60,0.7)";
                    ctx.stroke();
                    // numer węzła
                    ctx.font = $"600 {Js.Js.S(r * 0.78)}px {Ink.SERIF_TYTUL}"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                    ctx.fillStyle = kupiony ? "rgba(255,246,226,1)" : nastepny ? "rgba(240,214,160,1)" : "rgba(140,118,90,0.8)";
                    ctx.fillText(rzymska(i + 1), x, cy + 1);
                    ctx.textBaseline = "alphabetic";
                    ctx.restore();
                    // pod węzłem: nazwa (kupione i następny) i cena następnego
                    if (kupiony || nastepny)
                    {
                        ctx.font = $"{Js.Js.S(rozmiar * 0.7)}px {Ink.SERIF}"; ctx.textAlign = "center";
                        ctx.fillStyle = kupiony ? rgba(b, 0.95) : "rgba(230,206,160,0.95)";
                        ctx.fillText(g.wezly[i].nazwa, x, cy - r - 5, krok - 4);
                    }
                    if (nastepny)
                    {
                        // cena na łączniku, w prawo od węzła (przy ostatnim — w lewo): nazwa nad węzłem i cena nie wchodzą
                        // na wiersz niżej
                        ctx.font = $"600 {Js.Js.S(rozmiar * 0.82)}px {Ink.SERIF}"; ctx.textAlign = "left"; ctx.textBaseline = "middle";
                        var cena = Js.Js.S(g.wezly[i].koszt);
                        double cw = ctx.measureText(cena).width, ph = rozmiar * 1.25, pw = ph + cw + 8;
                        var px = i < n - 1 ? x + r + 5 : x - r - 5 - pw;
                        ctx.beginPath(); ctx.roundRect(px, cy - ph / 2, pw, ph, ph / 2);
                        ctx.fillStyle = "rgba(14,10,8,0.95)"; ctx.fill();
                        ctx.lineWidth = 1; ctx.strokeStyle = czemu == null ? "rgba(236,196,110,0.8)" : "rgba(160,90,70,0.7)"; ctx.stroke();
                        Ksiega.ikonaZasobu(ctx, g.zasob, px + ph * 0.55, cy, ph * 0.72, czas);
                        ctx.fillStyle = czemu == null ? "rgba(250,230,180,1)" : "rgba(236,128,100,0.95)";
                        ctx.fillText(cena, px + ph + 2, cy + 1);
                        ctx.textBaseline = "alphabetic";
                        pola.Add(new PoleUlepszen { akcja = "kup", galaz = g.id, x = x - r - 2, y = cy - r - 2, w = r * 2 + 4, h = r * 2 + 4 });
                    }
                }
                if (nast == null)
                {
                    ctx.font = $"italic {Js.Js.S(rozmiar * 0.75)}px {Ink.SERIF}"; ctx.textAlign = "right"; ctx.fillStyle = rgba(b, 0.9);
                    ctx.fillText("gałąź pełna", wezlyX1 + r, cy - r - 5);
                }
            }

            // opis pod drzewem
            ctx.textAlign = "left"; ctx.font = $"italic {Js.Js.S(rozmiar * 0.9)}px {Ink.SERIF}";
            string linia; Styl kolor;
            if (wiadomosc != null) { linia = wiadomosc; kolor = "rgba(250,226,160,0.98)"; }
            else if (podKursorem != null && galazPod != null)
            {
                var poz = (int)DrzewoUlepszen.poziom(sim, galazPod.id);
                var stan = nrPod < poz ? "kupione" : nrPod == poz ? (DrzewoUlepszen.czemuNie(sim, galazPod.id) is { } cz ? $"teraz nie: {cz}" : $"dotknij, żeby kupić za {Js.Js.S(podKursorem.koszt)} {DrzewoUlepszen.nazwaZasobu(galazPod.zasob, true)}")
                    : $"najpierw poprzednie węzły · cena {Js.Js.S(podKursorem.koszt)} {DrzewoUlepszen.nazwaZasobu(galazPod.zasob, true)}";
                linia = $"„{podKursorem.nazwa}” — {podKursorem.opis} {procent(galazPod.zaWezel)}: {galazPod.skutek}. ({stan})";
                kolor = nrPod == poz && DrzewoUlepszen.czemuNie(sim, galazPod.id) != null ? "rgba(236,140,110,0.98)" : "rgba(240,222,180,0.95)";
            }
            else { linia = "Każdy węzeł działa od razu na całą szóstkę. Obrażenia płaci się krwią, chód — jedzeniem z worów i wiader, kopanie — srebrem."; kolor = "rgba(196,176,140,0.85)"; }
            ctx.fillStyle = kolor;
            var linie = OknoPostaci.lamLinie(ctx, linia, o.w - pad * 2, 2);
            for (int i = 0; i < linie.Count; i++) ctx.fillText(linie[i], o.x + pad, o.y + o.h - pad - (linie.Count - 1 - i) * rozmiar * 1.15);
            ctx.restore();
            return pola;
        }

        static string rzymska(int n) => n switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", 5 => "V", 6 => "VI", 7 => "VII", 8 => "VIII", 9 => "IX", _ => n.ToString(CultureInfo.InvariantCulture) };
    }
}
