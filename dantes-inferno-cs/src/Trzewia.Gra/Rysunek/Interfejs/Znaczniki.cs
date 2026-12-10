// Port: alpha-1/src/render/znaczniki.ts (cel podpowiedzi) i render/lud.ts (znaczniki ludu). (8.12: minimapa usunięta —
// zrobimy ją kiedyś od nowa; to, co zostało w tym pliku, to znaczniki na samej płycie.)
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyBarwy;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Cel podpowiedzi (render/znaczniki.ts: Cel).</summary>
    public sealed class Cel { public double x, y, r; public string? tekst; public double? klan; }

    public static class Znaczniki
    {
        /// <summary>
        /// Strzałka przy krawędzi płyty, gdy cel jest poza kadrem (współrzędne płyty), albo null, gdy cel widać.
        /// Rysunek (podswietlCel) i dotyk (ekran gry: dotknięcie strzałki wiezie tam kamerę) liczą ją tak samo.
        /// </summary>
        public static (double x, double y, double kat)? strzalkaCelu(Camera cam, Cel cel)
        {
            var z = cam.zoom;
            double left = cam.x - cam.vw / 2 / z, top = cam.y - cam.vh / 2 / z;
            double sx = (cel.x - left) * z, sy = (cel.y - top) * z;
            if (sx > 0 && sy > 0 && sx < cam.vw && sy < cam.vh) return null;
            double cx = cam.vw / 2, cy = cam.vh / 2;
            var kat = JsM.Atan2(sy - cy, sx - cx);
            return (cx + JsM.Cos(kat) * (cam.vw / 2 - 52), cy + JsM.Sin(kat) * (cam.vh / 2 - 52), kat);
        }

        /// <summary>Od kiedy wisi ten sam cel (tekst i miejsce) — podpowiedź odświeża się co kilka sekund nowym obiektem.</summary>
        static string wiekKlucz = ""; static double wiekOd = 0;

        /// <summary>Podświetlenie celu: pierścień, a gdy cel poza kadrem — strzałka na krawędzi. Jedyne „patrz tutaj”.</summary>
        public static void podswietlCel(IPlotno ctx, Camera cam, Cel cel, double teraz)
        {
            var z = cam.zoom;
            double left = cam.x - cam.vw / 2 / z, top = cam.y - cam.vh / 2 / z;
            double sx = (cel.x - left) * z, sy = (cel.y - top) * z;
            var klucz = $"{cel.tekst ?? ""}|{Js.Js.S(Math.Floor(cel.x + 0.5))}|{Js.Js.S(Math.Floor(cel.y + 0.5))}";
            if (klucz != wiekKlucz) { wiekKlucz = klucz; wiekOd = teraz; }
            // świeży cel woła, a po kilku sekundach przygasa — rytuał trwa minutami i pierścień nad kryptą wisiał jak znacznik debugowy
            var wiek = (teraz - wiekOd) / 1000;
            var glos = wiek < 6 ? 1 : Math.Max(0.4, 1 - (wiek - 6) * 0.2);
            var puls = (0.6 + 0.4 * JsM.Sin(teraz * 0.004)) * glos;
            // pierścień nie większy niż kawałek kadru — dawniej dwa wielkie okręgi z nacięciami zasłaniały scenę
            var r = Math.Min(Math.Max(18, cel.r * z), Math.Min(cam.vw, cam.vh) * 0.11);

            var wKadrze = sx > 0 && sy > 0 && sx < cam.vw && sy < cam.vh;
            // (Krąg, ZmianyKregu — użytkownik 22.11: cienki okrąg z nacięciami nad środkiem krypty — „usuń”): w kadrze nic;
            // strzałka przy krawędzi, gdy cel jest poza kadrem, zostaje
            if (wKadrze && ZmianyKregu.Aktywne) return;
            ctx.save();
            if (wKadrze)
            {
                // jeden cienki, oddychający pierścień i delikatna poświata pod nim
                ctx.strokeStyle = Paleta.rgba(BARWA.zarBlady, 0.12 * glos + 0.08 * puls);
                ctx.lineWidth = 5;
                ctx.beginPath();
                ctx.arc(sx, sy, r * (0.94 + 0.08 * puls), 0, Math.PI * 2);
                ctx.stroke();
                ctx.strokeStyle = Paleta.rgba(BARWA.zarBlady, 0.3 * glos + 0.25 * puls);
                ctx.lineWidth = 1.2;
                ctx.beginPath();
                ctx.arc(sx, sy, r * (0.94 + 0.08 * puls), 0, Math.PI * 2);
                ctx.stroke();
                // cztery nacięcia celownika
                for (int i = 0; i < 4; i++)
                {
                    var a = i * Math.PI / 2 + Math.PI / 4;
                    ctx.beginPath();
                    ctx.moveTo(sx + JsM.Cos(a) * r * 1.35, sy + JsM.Sin(a) * r * 1.35);
                    ctx.lineTo(sx + JsM.Cos(a) * r * 1.7, sy + JsM.Sin(a) * r * 1.7);
                    ctx.stroke();
                }
            }
            else
            {
                // strzałka przy krawędzi
                var s = strzalkaCelu(cam, cel);
                if (s == null) { ctx.restore(); return; }
                var (px, py, kat) = s.Value;
                ctx.save();
                ctx.translate(px, py);
                ctx.rotate(kat);
                ctx.fillStyle = Paleta.rgba(BARWA.zarBlady, 0.6 + 0.35 * puls);
                ctx.beginPath();
                ctx.moveTo(18, 0); ctx.lineTo(-11, -10); ctx.lineTo(-4, 0); ctx.lineTo(-11, 10);
                ctx.closePath();
                ctx.fill();
                ctx.restore();
            }
            ctx.restore();
        }

        /// <summary>render/lud.ts — znaczniki ludu na mapie: obozy (namiot bez podpisu, Alpha 0.2).</summary>
        public static void rysujZnacznikiLudu(IPlotno ctx, Sim sim, Camera cam)
        {
            var z = cam.zoom;
            ctx.save();
            foreach (var o in sim.lud.spizarnie)
            {
                double x = cam.toScreenX(o.x + 0.5), y = cam.toScreenY(o.y + 1);
                var r = Math.Max(7, z * 0.9);
                // namiot: wypełniony trójkąt z ciemnym wejściem — widać go na każdym przybliżeniu
                ctx.beginPath(); ctx.moveTo(x - r, y); ctx.lineTo(x, y - r * 1.3); ctx.lineTo(x + r, y); ctx.closePath();
                ctx.fillStyle = "rgba(150,104,60,0.88)"; ctx.fill();
                ctx.strokeStyle = "rgba(240,214,164,0.98)"; ctx.lineWidth = 1.5; ctx.stroke();
                ctx.fillStyle = "rgba(12,8,7,0.95)";
                ctx.beginPath(); ctx.moveTo(x - r * 0.25, y); ctx.lineTo(x, y - r * 0.6); ctx.lineTo(x + r * 0.25, y); ctx.closePath(); ctx.fill();
            }
            ctx.restore();
        }
    }
}
