// 1.12: pasek sterowania — to, co widać zamiast okna postaci, gdy gracz steruje postacią bezpośrednio (Aplikacja/Screens/
// EkranGry.Sterowanie.cs). W lewym dolnym rogu płyty kamienna tablica: portret w złotej niszy, imię, rola i siła, życie
// i sytość, zamiar, a pod spodem jej możliwości („perki” z okna postaci) jako pola z cyframi 1–9 — klik albo cyfra je
// wybiera, najechanie mówi, co robią (albo czemu teraz nie). Na dole róża kierunków (świeci ta strona, w którą idzie)
// i klawisze. Zwraca pola do kliknięcia jak okno postaci (te same nazwy możliwości, plus 'okno' i 'zamknij').
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Symulacja;
using SLud = Trzewia.Symulacja.Lud;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class PasekSterowania
    {
        /// <summary>Krótkie nazwy możliwości pod ikonami pola (pełna nazwa i opis — po najechaniu).</summary>
        static readonly Dictionary<string, string> KROTKO = new Dictionary<string, string>
        {
            ["naprawa"] = "Lina", ["cud"] = "Cud", ["modl"] = "Módl się", ["przerwij"] = "Przerwij", ["oltarz"] = "Ołtarz",
            ["kociol"] = "Kocioł", ["dzwignia"] = "Dźwignia", ["zaInnych"] = "Za innych", ["droga"] = "Droga",
            ["warsztat"] = "Warsztat", ["kuznia"] = "Kuźnia", ["zbroja"] = "Zbroja", ["sen"] = "Sen",
        };

        /// <summary>Klawisz przełączania (domyślnie Q) — do napisów.</summary>
        public static string klawiszQ() => Keybinds.nazwaKlawisza(Keybinds.klawisze[Akcja.sterowanie]);

        static bool w(Obszar p, (double x, double y) k) => k.x >= p.x && k.x <= p.x + p.w && k.y >= p.y && k.y <= p.y + p.h;

        /// <summary>
        /// Mały przycisk w nagłówku („Q · okno” na pasku, „Q · steruj” w oknie postaci) — prawym brzegiem przy `xPrawy`,
        /// środkiem na wysokości `ySrodek`. Zwraca jego pole.
        /// </summary>
        public static PoleOkna przyciskPrzelacz(IPlotno ctx, double xPrawy, double ySrodek, double i, string akcja, string napis, (double x, double y) kursor)
        {
            ctx.save();
            ctx.font = $"italic {Js.Js.S(i * 0.78)}px {Ink.SERIF}";
            var t = $"{klawiszQ()} · {napis}";
            double tw = ctx.measureText(t).width, h = Math.Max(18, i * 1.45), bw = tw + h * 0.9, x = xPrawy - bw, y = ySrodek - h / 2;
            var nad = w(new Obszar(x, y, bw, h), kursor);
            ctx.beginPath(); ctx.roundRect(x, y, bw, h, h / 2);
            ctx.fillStyle = nad ? "rgba(70,44,22,0.95)" : "rgba(24,16,10,0.85)"; ctx.fill();
            ctx.strokeStyle = nad ? "rgba(246,214,150,0.95)" : "rgba(204,160,92,0.6)"; ctx.lineWidth = 1; ctx.stroke();
            ctx.fillStyle = nad ? "rgba(255,236,190,1)" : "rgba(236,214,170,0.9)"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText(t, x + bw / 2, y + h / 2 + 0.5);
            ctx.restore();
            return new PoleOkna { akcja = akcja, x = x, y = y, w = bw, h = h };
        }

        /// <summary>Róża kierunków: cztery trójkąty, świecą te, w które trzymasz klawisz.</summary>
        static void roza(IPlotno ctx, double x, double y, double r, (int dx, int dy) kier, double czas)
        {
            ctx.save();
            ctx.strokeStyle = "rgba(204,160,92,0.45)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.stroke();
            var puls = Nastroj.wolnoRuszac() ? 0.75 + 0.25 * JsM.Sin(czas * 0.012) : 1;
            foreach (var (ax, ay) in new[] { (0, -1), (1, 0), (0, 1), (-1, 0) })
            {
                var swieci = (ax != 0 && ax == kier.dx) || (ay != 0 && ay == kier.dy);
                double cx = x + ax * r * 0.55, cy = y + ay * r * 0.55, t = r * 0.34;
                ctx.beginPath();
                // trójkąt wskazujący (ax, ay)
                ctx.moveTo(cx + ax * t, cy + ay * t);
                ctx.lineTo(cx - ax * t * 0.6 + ay * t * 0.8, cy - ay * t * 0.6 + ax * t * 0.8);
                ctx.lineTo(cx - ax * t * 0.6 - ay * t * 0.8, cy - ay * t * 0.6 - ax * t * 0.8);
                ctx.closePath();
                if (swieci) { ctx.shadowColor = "rgba(255,200,110,0.9)"; ctx.shadowBlur = 6; }
                ctx.fillStyle = swieci ? Barwa.Rgba(255, 222, 150, puls) : "rgba(150,124,90,0.45)";
                ctx.fill(); ctx.shadowBlur = 0;
            }
            ctx.restore();
        }

        /// <summary>Pasek sterowania postacią `c` — w lewym dolnym rogu płyty, tam gdzie okno postaci.</summary>
        public static List<PoleOkna> rysujPasekSterowania(IPlotno ctx, Sim sim, Plate g, Creature c, (double x, double y) kursor, double czas, (int dx, int dy) kierunek)
        {
            var pola = new List<PoleOkna>();
            var lista = OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { c }).Take(9).ToList();
            var rola = SLud.rolaPostaci(c) ?? "robotnik";
            double i = Math.Max(12, Math.Min(15, g.w * 0.0115)), Y = 12, s = Math.Max(46, Math.Min(60, g.h * 0.08)), odstep = 6;
            double szerPol = lista.Count * s + Math.Max(0, lista.Count - 1) * odstep;
            double wysInfo = i * 6.3, nW = Math.Floor(wysInfo * 0.7), info = Math.Max(s * 4.4, i * 17);
            double W = Math.Floor(Y * 2 + Math.Max(nW + 12 + info, Math.Max(szerPol, i * 24)) + 0.5);
            double wysPol = lista.Count > 0 ? s : i * 1.6;
            double H = Math.Floor(Y + wysInfo + i * 1.5 + wysPol + i * 2.2 + Y * 0.5 + 0.5);
            double K = g.x + 12, S = Math.Max(g.y + 12, g.y + g.h - H - 12);
            Panele.panelKamien(ctx, K, S, W, H, 10);
            pola.Add(new PoleOkna { akcja = "tlo", x = K, y = S, w = W, h = H });

            // --- portret w niszy
            double nx = K + Y, ny = S + Y, nH = wysInfo;
            var nisza = Freski.zlotaNisza(ctx, nx, ny, nW, nH, czas);
            ctx.save(); ctx.clip(nisza);
            ctx.fillStyle = "rgba(30,14,4,0.35)"; ctx.beginPath(); ctx.ellipse(nx + nW / 2, ny + nH - 6, nW * 0.3, 3.5, 0, 0, Math.PI * 2); ctx.fill();
            ctx.translate(nx + nW / 2, ny + nH - 6);
            Figury.rysujPostac(ctx, sim, OknoPostaci.kopiaDoOkna(c, 1), nH * 0.62, czas);
            ctx.restore();
            Freski.brzegNiszy(ctx, nisza, nx, ny, nW);

            // --- imię, rola, siła; przyciski w nagłówku
            double x0 = nx + nW + 12, xMax = K + W - Y;
            ctx.save(); ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            double qx = xMax - 6, qy = ny + 4;
            ctx.strokeStyle = w(new Obszar(qx - 12, qy - 12, 24, 24), kursor) ? "rgba(255,220,160,1)" : "rgba(204,170,120,0.7)";
            ctx.lineWidth = 1.6; ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(qx - 5, qy - 5); ctx.lineTo(qx + 5, qy + 5); ctx.moveTo(qx + 5, qy - 5); ctx.lineTo(qx - 5, qy + 5); ctx.stroke();
            pola.Add(new PoleOkna { akcja = "zamknij", x = qx - 12, y = qy - 12, w = 24, h = 24 });
            var przycisk = przyciskPrzelacz(ctx, qx - 18, qy, i, "okno", "okno postaci", kursor);
            pola.Add(przycisk);
            ctx.font = $"600 {Js.Js.S(i * 1.5)}px {Ink.SERIF_TYTUL}"; ctx.fillStyle = "rgba(250,228,174,1)";
            ctx.shadowColor = "rgba(0,0,0,0.8)"; ctx.shadowBlur = 3;
            ctx.fillText(Overlay.creatureName(c), x0, ny + i * 1.2, Math.Max(40, przycisk.x - x0 - 8)); ctx.shadowBlur = 0;
            ctx.font = $"{Js.Js.S(i * 0.85)}px {Ink.SERIF}";
            var rolaNapis = string.Join(" ", SLud.NAZWA_ROLI[rola].ToUpperInvariant().ToCharArray());
            ctx.fillStyle = OknoPostaci.barwaRoli(rola, 0.95); ctx.fillText(rolaNapis, x0, ny + i * 2.45);
            if (Sila.Aktywna) OknoPostaci.napisSily(ctx, $"siła {Js.Js.S(Sila.Poziom(c))}", x0 + ctx.measureText(rolaNapis).width, ny + i * 2.45);
            ctx.restore();

            // --- życie i sytość obok siebie, pod nimi zamiar
            double pw = (xMax - x0 - 12) / 2;
            OknoPostaci.pasek(ctx, x0, ny + i * 3.65, pw, c.hp / SLud.maxHp(sim, c), "rgba(196,58,40,0.95)", "życie", i * 0.82);
            OknoPostaci.pasek(ctx, x0 + pw + 12, ny + i * 3.65, pw, 1 - c.hunger, "rgba(150,170,80,0.95)", c.hunger > 0.6 ? "sytość — głodny!" : "sytość", i * 0.82);
            ctx.save(); ctx.font = $"italic {Js.Js.S(i * 0.88)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(232,214,180,0.95)"; ctx.textAlign = "left";
            var zamiar = !string.IsNullOrEmpty(c.zamiar) ? $"Teraz: {c.zamiar}." : "Czeka.";
            var linie = OknoPostaci.lamLinie(ctx, zamiar, xMax - x0, 1);
            if (linie.Count > 0) ctx.fillText(linie[0], x0, ny + i * 5.75);
            ctx.restore();

            // --- „S T E R O W A N I E” i pola możliwości
            double sy = ny + wysInfo + i * 0.75;
            ctx.save(); ctx.font = $"{Js.Js.S(i * 0.7)}px {Ink.SERIF}"; ctx.textAlign = "center";
            const string tytul = "S T E R U J E S Z   ·   M O Ż L I W O Ś C I";
            var tw = ctx.measureText(tytul).width;
            ctx.strokeStyle = "rgba(204,160,92,0.4)"; ctx.lineWidth = 1; ctx.beginPath();
            ctx.moveTo(K + Y, sy - i * 0.25); ctx.lineTo(K + W / 2 - tw / 2 - 8, sy - i * 0.25);
            ctx.moveTo(K + W / 2 + tw / 2 + 8, sy - i * 0.25); ctx.lineTo(K + W - Y, sy - i * 0.25); ctx.stroke();
            ctx.fillStyle = "rgba(224,168,96,0.85)"; ctx.fillText(tytul, K + W / 2, sy); ctx.restore();
            double py = sy + i * 0.75;
            Mozliwosc? podKursorem = null; Obszar? polePod = null;
            if (lista.Count == 0)
            {
                ctx.save(); ctx.font = $"italic {Js.Js.S(i * 0.88)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(200,184,150,0.8)"; ctx.textAlign = "center";
                ctx.fillText("teraz nic szczególnego — prowadź go, dokąd trzeba", K + W / 2, py + i * 1.05); ctx.restore();
            }
            for (int n = 0; n < lista.Count; n++)
            {
                var m = lista[n];
                var d = new Obszar(K + Y + n * (s + odstep), py, s, s);
                var nad = w(d, kursor);
                if (nad) { podKursorem = m; polePod = d; }
                ctx.save();
                if (m.pilne)
                {
                    var a = Nastroj.wolnoRuszac() ? 0.5 + 0.5 * JsM.Sin(czas * 6e-3) : 0.7;
                    ctx.shadowColor = Barwa.Rgba(230, 60, 40, 0.5 + 0.4 * a); ctx.shadowBlur = 8 + 8 * a;
                }
                ctx.beginPath(); ctx.roundRect(d.x, d.y, d.w, d.h, 6);
                var gr = ctx.createLinearGradient(0, d.y, 0, d.y + d.h);
                gr.addColorStop(0, "#0b0907"); gr.addColorStop(1, "#1b150f"); ctx.fillStyle = gr; ctx.fill(); ctx.shadowBlur = 0;
                if (nad && m.ok)
                {
                    ctx.save(); ctx.clip();
                    var bl = ctx.createRadialGradient(d.x + d.w / 2, d.y + d.h * 1.05, 2, d.x + d.w / 2, d.y + d.h, d.w * 0.8);
                    bl.addColorStop(0, "rgba(255,160,70,0.34)"); bl.addColorStop(1, "rgba(255,160,70,0)"); ctx.fillStyle = bl; ctx.fillRect(d.x, d.y, d.w, d.h); ctx.restore();
                }
                ctx.strokeStyle = m.pilne ? "rgba(210,80,60,0.9)" : nad && m.ok ? "rgba(246,214,150,0.8)" : m.ok ? "rgba(222,206,172,0.32)" : "rgba(222,206,172,0.14)";
                ctx.lineWidth = nad ? 1.5 : 1; ctx.stroke();
                IkonyHud.ikonaMozliwosci(ctx, m.akcja, d.x + d.w / 2, d.y + d.h * 0.42, d.h * 0.56, czas, m.ok ? nad ? 1 : 0.8 : 0.28);
                // cyfra w rogu
                ctx.font = $"600 {Js.Js.S(i * 0.78)}px {Ink.SERIF_TYTUL}"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                ctx.fillStyle = m.ok ? "rgba(40,22,8,0.95)" : "rgba(40,30,22,0.8)";
                ctx.beginPath(); ctx.arc(d.x + i * 0.75, d.y + i * 0.75, i * 0.6, 0, Math.PI * 2);
                ctx.fillStyle = m.ok ? "rgba(226,184,110,0.95)" : "rgba(120,104,84,0.7)"; ctx.fill();
                ctx.fillStyle = "rgba(30,16,6,0.95)"; ctx.fillText(Js.Js.S(n + 1), d.x + i * 0.75, d.y + i * 0.78);
                // krótka nazwa pod ikoną
                ctx.font = $"{Js.Js.S(i * 0.7)}px {Ink.SERIF}"; ctx.textBaseline = "alphabetic";
                ctx.fillStyle = m.ok ? "rgba(240,224,192,0.95)" : "rgba(160,146,124,0.6)";
                ctx.fillText(KROTKO.TryGetValue(m.akcja, out var kr) ? kr : m.nazwa, d.x + d.w / 2, d.y + d.h - i * 0.35, d.w - 4);
                ctx.restore();
                pola.Add(new PoleOkna { akcja = m.akcja, x = d.x, y = d.y, w = d.w, h = d.h });
            }

            // --- róża kierunków i klawisze
            double hy = py + wysPol + i * 1.25, rr = i * 0.75;
            roza(ctx, K + Y + rr, hy - i * 0.3, rr, kierunek, czas);
            ctx.save(); ctx.font = $"italic {Js.Js.S(i * 0.8)}px {Ink.SERIF}"; ctx.textAlign = "left"; ctx.fillStyle = "rgba(200,182,150,0.85)";
            var ruch = rola == "robotnik" ? "WASD / strzałki — idzie, w skałę kuje" : "WASD / strzałki — idzie";
            var cyfry = lista.Count > 0 ? $" · 1–{Js.Js.S(lista.Count)} — możliwości" : "";
            ctx.fillText($"{ruch}{cyfry} · {klawiszQ()} — okno postaci", K + Y + rr * 2 + 8, hy, W - Y * 2 - rr * 2 - 8);
            ctx.restore();

            // --- dymek nad paskiem: co robi możliwość pod kursorem (albo czemu teraz nie)
            if (podKursorem is { } pm && polePod is { } pp) dymek(ctx, g, pm, pp, S, i);
            return pola;
        }

        /// <summary>Dymek nad paskiem z pełną nazwą, kosztem i opisem możliwości (albo powodem, czemu teraz nie).</summary>
        static void dymek(IPlotno ctx, Plate g, Mozliwosc m, Obszar pole, double gornaKrawedz, double i)
        {
            double sz = Math.Max(240, Math.Min(380, i * 25)), pad = 10;
            ctx.save();
            ctx.font = $"italic {Js.Js.S(i * 0.85)}px {Ink.SERIF}";
            var opis = OknoPostaci.lamLinie(ctx, m.ok ? m.opis : $"teraz nie: {m.powod ?? ""}", sz - pad * 2, 3);
            double h = pad * 1.6 + i * 1.3 + opis.Count * i * 1.15;
            double x = Math.Max(g.x + 8, Math.Min(g.x + g.w - sz - 8, pole.x + pole.w / 2 - sz / 2)), y = gornaKrawedz - h - 8;
            Panele.panelKamien(ctx, x, y, sz, h, 8);
            ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            ctx.font = $"600 {Js.Js.S(i * 1.0)}px {Ink.SERIF_TYTUL}"; ctx.fillStyle = m.ok ? "rgba(250,228,174,1)" : "rgba(214,196,170,0.9)";
            ctx.fillText(m.nazwa, x + pad, y + pad + i * 0.95, sz - pad * 2);
            if (!string.IsNullOrEmpty(m.koszt))
            {
                ctx.font = $"italic {Js.Js.S(i * 0.78)}px {Ink.SERIF}"; ctx.textAlign = "right"; ctx.fillStyle = "rgba(214,180,120,0.9)";
                ctx.fillText(m.koszt!, x + sz - pad, y + pad + i * 0.95);
                ctx.textAlign = "left";
            }
            ctx.font = $"italic {Js.Js.S(i * 0.85)}px {Ink.SERIF}"; ctx.fillStyle = m.ok ? "rgba(240,222,180,0.95)" : "rgba(236,128,100,0.95)";
            for (int k = 0; k < opis.Count; k++) ctx.fillText(opis[k], x + pad, y + pad + i * 2.15 + k * i * 1.15);
            ctx.restore();
        }
    }
}
