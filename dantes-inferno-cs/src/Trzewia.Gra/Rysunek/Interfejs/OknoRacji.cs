// (Krąg ze zmianami, 7.12 — prośba użytkownika: „dodaj system racji, daj go gdzieś w księdze, racje od najmniejszych do
// największych 0,25 0,50 1 (normalne) 1,25 1,50, 2”) OKNO RACJI: jasna tablica jak okno małego zapasu — ile jedzenia stoi
// w worach i wiadrach, a pod spodem sześć racji od najmniejszej: liczba, nazwa, skutki i miska z tyloma porcjami.
// Bieżąca w złotej ramce. Dotknięcie racji — ustawia ją (Racje.ustaw); dotknięcie poza oknem — zamyka je. Czas biegnie.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyBarwy;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Pole okna racji: „racja” (z `racja`), „zamknij” albo „tlo”.</summary>
    public sealed class PoleRacji { public string akcja = ""; public double racja; public double x, y, w, h; }

    public static class OknoRacji
    {
        const string TYTUL = "#2a1810", TEKST = "rgba(58,38,24,0.92)", WYBOR = "#2a1810", SKUTEK = "rgba(62,40,26,0.9)",
            CENA = "#7e2c16", GLOD = "#b0301c", SYTO = "#3e5214", RAMKA = "rgba(142,58,34,0.8)", STOPKA = "rgba(90,64,44,0.8)";

        /// <summary>Rysuje okno i zwraca pola do dotknięcia (podświetla to pod wskaźnikiem).</summary>
        public static List<PoleRacji> rysujOknoRacji(IPlotno ctx, Plate p, Sim sim, double teraz, (double x, double y) wskaznik)
        {
            var pola = new List<PoleRacji>();
            var biezaca = Racje.racja(sim);
            var wsz = Tobolki.wWorach(sim);
            var szer = p.waski ? p.w - 16 : Math.Min(600, Math.Max(340, p.w * (p.niski ? 0.6 : 0.46)));
            var rz = Math.Max(13, Math.Min(18, p.w / 32));
            var wew = szer - rz * 2.2;
            var opis = "Racja to ile porcji idzie na jeden kęs. Mniejszy kęs syci mniej, ale nie w tej samej mierze — przy małej racji"
                + " jedzenia starczy na dłużej, tylko lud słabnie, wolniej się goi i łatwiej traci rozum (a przy głodowej można"
                + " umrzeć z głodu przy pełnej krypcie). Duża racja — odwrotnie, ale zapasy topnieją szybciej."
                + (wsz > 0 ? $" W worach i wiadrach: {Tobolki.porcjiSlowo(wsz)}." : " W worach i wiadrach nie ma już jedzenia.");
            ctx.save();
            ctx.font = $"italic {Js.Js.S(rz * 0.88)}px {Ink.SERIF}";
            var lOpis = Ink.linieAkapitu(ctx, opis, wew);
            ctx.restore();
            var bh = rz * 2.7;
            var wys = rz * 1.4 + rz * 1.6 + rz * 1.2 + lOpis * rz * 1.12 + rz * 0.5 + Racje.POZIOMY.Length * (bh + rz * 0.3) + rz * 1.8;
            wys = Math.Min(wys, p.h - 16);
            var x = p.x + (p.w - szer) / 2;
            var y = p.y + 8;
            var puls = 0.5 + 0.5 * JsM.Sin(teraz * 0.004);

            pola.Add(new PoleRacji { akcja = "tlo", x = x - 3, y = y - 3, w = szer + 6, h = wys + 6 });
            ctx.save();
            Fresk.tablica(ctx, x, y, szer, wys, true);
            ctx.strokeStyle = Barwa.Rgba(224, 176, 104, 0.45 + 0.35 * puls);
            ctx.lineWidth = 1.5;
            ctx.strokeRect(x - 3, y - 3, szer + 6, wys + 6);
            var lx = x + rz * 1.1;
            var yy = y + rz * 1.4;
            ctx.textAlign = "left";
            ctx.font = $"{Js.Js.S(rz * 0.66)}px {Ink.SERIF}";
            ctx.fillStyle = FRESK.czerwien;
            ctx.fillText("R A C J E", lx, yy, wew - rz * 3);
            ctx.font = $"{Js.Js.S(rz * 1.1)}px {Ink.SERIF}";
            ctx.textAlign = "right";
            ctx.fillStyle = CENA;
            ctx.fillText("×", lx + wew, yy + rz * 0.1);
            var zw = Math.Max(rz * 1.8, 34);
            pola.Add(new PoleRacji { akcja = "zamknij", x = lx + wew - zw + rz * 0.4, y = yy - zw / 2 - rz * 0.3, w = zw, h = zw });
            ctx.textAlign = "left";
            yy += rz * 1.6;
            ctx.font = $"{Js.Js.S(rz * 1.25)}px {Ink.SERIF}";
            ctx.fillStyle = TYTUL;
            ctx.fillText($"Ile na kęs — teraz {Racje.napis(biezaca)} ({Racje.nazwa(biezaca)})", lx, yy, wew);
            yy += rz * 1.2;
            ctx.font = $"italic {Js.Js.S(rz * 0.88)}px {Ink.SERIF}";
            ctx.fillStyle = TEKST;
            Ink.akapit(ctx, opis, lx, yy, wew, rz * 1.12);
            yy += lOpis * rz * 1.12 + rz * 0.2;

            foreach (var r in Racje.POZIOMY)
            {
                var teraz_ = r == biezaca;
                double bx = lx - rz * 0.3, bw = wew + rz * 0.6, by = yy;
                var pod = wskaznik.x >= bx && wskaznik.x <= bx + bw && wskaznik.y >= by && wskaznik.y <= by + bh;
                ctx.fillStyle = teraz_ ? Barwa.Rgba(224, 176, 104, 0.22 + 0.06 * puls) : Barwa.Rgba(142, 58, 34, (pod ? 0.14 : 0.05) + 0.04 * puls);
                ctx.fillRect(bx, by, bw, bh);
                ctx.strokeStyle = teraz_ ? "rgba(168,120,40,0.95)" : RAMKA;
                ctx.lineWidth = teraz_ ? 2.4 : pod ? 2 : 1.2;
                ctx.strokeRect(bx + 0.5, by + 0.5, bw - 1, bh - 1);
                var ty = by + bh / 2 + rz * 0.35;
                // racja — duża, po lewej
                ctx.font = $"600 {Js.Js.S(rz * 1.3)}px {Ink.SERIF}";
                ctx.textAlign = "left";
                ctx.fillStyle = r < 1 ? GLOD : WYBOR;
                ctx.fillText(Racje.napis(r), bx + rz * 0.6, ty + rz * 0.05);
                // nazwa i skutki
                var lewa = bx + rz * 4.0;
                var miska = rz * 3.0;
                ctx.font = $"{Js.Js.S(rz * 0.98)}px {Ink.SERIF}";
                ctx.fillStyle = r < 1 ? GLOD : r > 1 ? SYTO : CENA;
                ctx.fillText(nazwaRacji(r) + (teraz_ ? " — teraz" : ""), lewa, ty - rz * 0.38, bw - rz * 4.4 - miska);
                ctx.font = $"italic {Js.Js.S(rz * 0.78)}px {Ink.SERIF}";
                ctx.fillStyle = SKUTEK;
                ctx.fillText(Racje.opisSkutkow(r), lewa, ty + rz * 0.6, bw - rz * 4.4 - miska);
                // miska: im większa racja, tym więcej w niej kawałków
                rysujMiske(ctx, bx + bw - rz * 1.7, by + bh / 2 + rz * 0.1, rz, r);
                pola.Add(new PoleRacji { akcja = "racja", racja = r, x = bx, y = by, w = bw, h = bh });
                yy += bh + rz * 0.3;
            }
            ctx.font = $"italic {Js.Js.S(Math.Max(11, rz * 0.7))}px {Ink.SERIF}";
            ctx.textAlign = "center";
            ctx.fillStyle = STOPKA;
            ctx.fillText("dotknij racji, by ją ustawić · dotknij poza oknem, by je zamknąć", lx + wew / 2, y + wys - rz * 0.75);
            ctx.restore();
            return pola;
        }

        static string nazwaRacji(double r) => r switch
        {
            0.25 => "głodowa — ćwierć porcji na kęs",
            0.5 => "skąpa — pół porcji na kęs",
            1 => "zwykła — porcja na kęs",
            1.25 => "suta — porcja z ćwiartką",
            1.5 => "suta — półtorej porcji",
            _ => "podwójna — dwie porcje na kęs",
        };

        /// <summary>Gliniana miska; kawałków w niej tyle, ile ćwiartek porcji w racji (1 do 8).</summary>
        static void rysujMiske(IPlotno ctx, double x, double y, double rz, double r)
        {
            double mw = rz * 1.15, mh = rz * 0.62;
            var kawalkow = (int)Math.Round(r * 4);
            // kawałki: piętrzą się nad brzegiem miski
            for (var i = 0; i < kawalkow; i++)
            {
                var rzad = i / 4; var wRzedzie = Math.Min(4, kawalkow - rzad * 4);
                var k = i % 4;
                var kx = x + (k - (wRzedzie - 1) / 2.0) * mw * 0.42;
                var ky = y - rz * 0.08 - rzad * rz * 0.3;
                ctx.beginPath();
                ctx.ellipse(kx, ky, rz * 0.24, rz * 0.17, (i * 0.7) % 1 - 0.5, 0, Math.PI * 2);
                ctx.fillStyle = i % 3 == 1 ? "#a8483a" : i % 3 == 2 ? "#b8705a" : "#9a3c30";
                ctx.fill();
                ctx.strokeStyle = "rgba(60,24,16,0.85)"; ctx.lineWidth = 0.9; ctx.stroke();
            }
            ctx.beginPath();
            ctx.moveTo(x - mw, y);
            ctx.quadraticCurveTo(x - mw * 0.95, y + mh * 1.25, x, y + mh * 1.2);
            ctx.quadraticCurveTo(x + mw * 0.95, y + mh * 1.25, x + mw, y);
            ctx.closePath();
            ctx.fillStyle = "#8a6440"; ctx.fill();
            ctx.strokeStyle = "rgba(50,30,18,0.9)"; ctx.lineWidth = 1.1; ctx.stroke();
            ctx.beginPath(); ctx.ellipse(x, y, mw, mh * 0.28, 0, 0, Math.PI * 2);
            ctx.strokeStyle = "rgba(50,30,18,0.75)"; ctx.stroke();
        }
    }
}
