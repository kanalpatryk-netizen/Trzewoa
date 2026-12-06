// (Krąg ze zmianami, 6.12 — prośba użytkownika: „niech każda jednostka ma mieć opcję zrobienia małych zapasów, będzie wtedy
// okno wyboru wg procentów (5% 15% 20% 30% 40%)”) OKNO MAŁEGO ZAPASU: jasna tablica jak okno ołtarza — ile jedzenia stoi
// w worach i wiadrach, a pod spodem pięć pól: procent, ile to porcji i ilu ludzi poniesie wór (jeden unosi
// Tobolki.UDZWIG porcji). Dotknięcie pola — biorą wór i pakują; dotknięcie poza oknem — zamyka je. Czas biegnie dalej.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyBarwy;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Pole okna małego zapasu: „procent” (z `procent`), „zamknij” albo „tlo”.</summary>
    public sealed class PoleZapasu { public string akcja = ""; public double procent; public bool ok; public double x, y, w, h; }

    public static class OknoZapasu
    {
        const string TYTUL = "#2a1810", TEKST = "rgba(58,38,24,0.92)", WYBOR = "#2a1810", WYBOR_NIE = "rgba(80,62,48,0.72)",
            SKUTEK = "rgba(62,40,26,0.9)", CENA = "#7e2c16", POWOD = "#b0301c", RAMKA = "rgba(142,58,34,0.8)", RAMKA_NIE = "rgba(110,90,70,0.4)",
            STOPKA = "rgba(90,64,44,0.8)";

        static string porcji(double n)
        {
            var o = n % 10; var e = n % 100;
            return $"{Js.Js.S(n)} {(n == 1 ? "porcja" : o >= 2 && o <= 4 && (e < 12 || e > 14) ? "porcje" : "porcji")}";
        }

        static string ludzi(int n) => n == 1 ? "niesie sam" : n <= 4 ? $"{Js.Js.S(n)} osoby niosą wory" : $"{Js.Js.S(n)} osób niesie wory";

        /// <summary>
        /// Rysuje okno; `kto` — zaznaczeni, dla których je otwarto (pierwszy bierze wór, reszta pomaga najpierw). Zwraca pola
        /// do dotknięcia (podświetla to pod wskaźnikiem).
        /// </summary>
        public static List<PoleZapasu> rysujOknoZapasu(IPlotno ctx, Plate p, Sim sim, double teraz, (double x, double y) wskaznik, IReadOnlyList<double> kto)
        {
            var pola = new List<PoleZapasu>();
            var wsz = Tobolki.wWorach(sim);
            double jab = 0, mie = 0;
            foreach (var wd in Wiadro.wiadra(sim))
                if (wd.faza == "stoi" && wd.zapas != "tobolek" && wd.porcje > 0) { jab += Mieso.jablekW(wd); mie += Mieso.miesaW(wd); }
            var wolnych = sim.creatures.Count(c => Tobolki.wolny(c));
            var szer = p.waski ? p.w - 16 : Math.Min(520, Math.Max(320, p.w * (p.niski ? 0.55 : 0.42)));
            var rz = Math.Max(13, Math.Min(18, p.w / 32));
            var wew = szer - rz * 2.2;
            var opis = wsz <= 0
                ? "W worach i wiadrach nie ma już jedzenia — nie ma czego pakować."
                : $"W worach i wiadrach: {porcji(wsz)}" + (mie > 0 ? $" (jabłek {Js.Js.S(jab)}, mięsa {Js.Js.S(mie)})" : "")
                  + $". Jeden unosi {porcji(Tobolki.UDZWIG)} — przy większym zapasie biorą do pomocy innych. Wór da się potem upuścić"
                  + " gdziekolwiek i wziąć znowu; kto go niesie, je z niego i karmi głodnych obok.";
            ctx.save();
            ctx.font = $"italic {Js.Js.S(rz * 0.9)}px {Ink.SERIF}";
            var lOpis = Ink.linieAkapitu(ctx, opis, wew);
            ctx.restore();
            var bh = rz * 2.6;
            var wys = rz * 1.4 + rz * 1.6 + rz * 1.2 + lOpis * rz * 1.15 + rz * 0.5 + Tobolki.PROCENTY.Length * (bh + rz * 0.35) + rz * 1.3;
            wys = Math.Min(wys, p.h - 16);
            var x = p.x + (p.w - szer) / 2;
            var y = p.y + 8;
            var puls = 0.5 + 0.5 * JsM.Sin(teraz * 0.004);

            pola.Add(new PoleZapasu { akcja = "tlo", ok = true, x = x - 3, y = y - 3, w = szer + 6, h = wys + 6 });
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
            ctx.fillText("M A Ł Y   Z A P A S", lx, yy, wew - rz * 3);
            ctx.font = $"{Js.Js.S(rz * 1.1)}px {Ink.SERIF}";
            ctx.textAlign = "right";
            ctx.fillStyle = CENA;
            ctx.fillText("×", lx + wew, yy + rz * 0.1);
            var zw = Math.Max(rz * 1.8, 34);
            pola.Add(new PoleZapasu { akcja = "zamknij", ok = true, x = lx + wew - zw + rz * 0.4, y = yy - zw / 2 - rz * 0.3, w = zw, h = zw });
            ctx.textAlign = "left";
            yy += rz * 1.6;
            ctx.font = $"{Js.Js.S(rz * 1.25)}px {Ink.SERIF}";
            ctx.fillStyle = TYTUL;
            ctx.fillText("Wór na jedzenie", lx, yy, wew);
            yy += rz * 1.2;
            ctx.font = $"italic {Js.Js.S(rz * 0.9)}px {Ink.SERIF}";
            ctx.fillStyle = TEKST;
            Ink.akapit(ctx, opis, lx, yy, wew, rz * 1.15);
            yy += lOpis * rz * 1.15 + rz * 0.2;

            var dostepni = Math.Max(1, wolnych);
            foreach (var pr in Tobolki.PROCENTY)
            {
                var n = Tobolki.porcji(sim, pr);
                var trzeba = Tobolki.ludzi(n);
                var ok = n > 0;
                double bx = lx - rz * 0.3, bw = wew + rz * 0.6, by = yy;
                var pod = ok && wskaznik.x >= bx && wskaznik.x <= bx + bw && wskaznik.y >= by && wskaznik.y <= by + bh;
                ctx.fillStyle = ok ? Barwa.Rgba(142, 58, 34, (pod ? 0.14 : 0.05) + 0.04 * puls) : "rgba(40,24,14,0.04)";
                ctx.fillRect(bx, by, bw, bh);
                ctx.strokeStyle = ok ? RAMKA : RAMKA_NIE;
                ctx.lineWidth = pod ? 2 : 1.2;
                ctx.strokeRect(bx + 0.5, by + 0.5, bw - 1, bh - 1);
                var ty = by + bh / 2 + rz * 0.35;
                // procent — duży, po lewej
                ctx.font = $"600 {Js.Js.S(rz * 1.25)}px {Ink.SERIF}";
                ctx.textAlign = "left";
                ctx.fillStyle = ok ? WYBOR : WYBOR_NIE;
                ctx.fillText($"{Js.Js.S(pr)}%", bx + rz * 0.6, ty + rz * 0.05);
                // ile porcji i ilu niesie
                ctx.font = $"{Js.Js.S(rz * 0.98)}px {Ink.SERIF}";
                ctx.fillStyle = ok ? CENA : POWOD;
                var lewa = bx + rz * 4.2;
                ctx.fillText(ok ? porcji(n) : "nie ma czego wziąć", lewa, ty - rz * 0.35, bw - rz * 4.8);
                ctx.font = $"italic {Js.Js.S(rz * 0.78)}px {Ink.SERIF}";
                ctx.fillStyle = trzeba > dostepni && ok ? POWOD : SKUTEK;
                if (ok) ctx.fillText(ludzi(trzeba) + (trzeba > dostepni ? $" — wolnych rąk tylko {Js.Js.S(dostepni)}" : ""), lewa, ty + rz * 0.6, bw - rz * 4.8);
                // wory: tyle małych worków, ilu ludzi
                for (var i = 0; i < Math.Min(trzeba, 4) && ok; i++)
                {
                    double wx = bx + bw - rz * (1.1 + i * 1.15), wy = by + bh / 2 + rz * 0.15;
                    ctx.beginPath();
                    ctx.moveTo(wx - rz * 0.42, wy + rz * 0.45);
                    ctx.quadraticCurveTo(wx - rz * 0.55, wy - rz * 0.1, wx - rz * 0.2, wy - rz * 0.38);
                    ctx.lineTo(wx + rz * 0.2, wy - rz * 0.38);
                    ctx.quadraticCurveTo(wx + rz * 0.55, wy - rz * 0.1, wx + rz * 0.42, wy + rz * 0.45);
                    ctx.closePath();
                    ctx.fillStyle = "#a07a4e"; ctx.fill();
                    ctx.strokeStyle = "rgba(60,40,24,0.9)"; ctx.lineWidth = 1.1; ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(wx - rz * 0.22, wy - rz * 0.38); ctx.lineTo(wx, wy - rz * 0.58); ctx.lineTo(wx + rz * 0.22, wy - rz * 0.38); ctx.stroke();
                }
                pola.Add(new PoleZapasu { akcja = "procent", procent = pr, ok = ok, x = bx, y = by, w = bw, h = bh });
                yy += bh + rz * 0.35;
            }
            ctx.font = $"italic {Js.Js.S(Math.Max(11, rz * 0.7))}px {Ink.SERIF}";
            ctx.textAlign = "center";
            ctx.fillStyle = STOPKA;
            ctx.fillText("dotknij, ile wziąć · dotknij poza oknem, by je zamknąć", lx + wew / 2, y + wys - rz * 0.5);
            ctx.restore();
            return pola;
        }
    }
}
