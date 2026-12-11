// Port: alpha-1/src/render/panele.ts — tła pod zasobami, mocami, medalionami postaci, kroniką i przyciskami
// (placeholdery w kodzie do podmiany przez grafika): kamień w złotej obwódce, płótno obszyte ściegiem, przegródki.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class Panele
    {
        static Styl ZLOTO(double a) => Barwa.Rgba(204, 160, 92, a);

        /// <summary>Ścieżka prostokąta z zaokrąglonymi rogami.</summary>
        public static void zaokraglony(IPlotno ctx, double x, double y, double w, double h, double r)
        {
            var rr = Math.Max(0, Math.Min(r, Math.Min(w / 2, h / 2)));
            ctx.beginPath();
            ctx.moveTo(x + rr, y);
            ctx.arcTo(x + w, y, x + w, y + h, rr);
            ctx.arcTo(x + w, y + h, x, y + h, rr);
            ctx.arcTo(x, y + h, x, y, rr);
            ctx.arcTo(x, y, x + w, y, rr);
            ctx.closePath();
        }

        /// <summary>Tani skrót liczby — stałe ziarno faktury (rysunek nie sięga po los gry).</summary>
        static double los(double n)
        {
            unchecked
            {
                int h = (Js.Js.ToInt32(n) ^ (int)0x9e3779b9) * (int)0x85ebca6b;
                h = (h ^ (int)((uint)h >> 13)) * (int)0xc2b2ae35;
                return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0;
            }
        }

        static double round(double v) => Math.Floor(v + 0.5);

        /// <summary>Kamienna tablica w złotej obwódce — tło zasobów, mocy, dłoni oddania i panelu przycisków.</summary>
        public static void panelKamien(IPlotno ctx, double x, double y, double w, double h, double r = 7)
        {
            ctx.save();
            // cień pod tablicą
            ctx.shadowColor = "rgba(0,0,0,0.55)"; ctx.shadowBlur = 10; ctx.shadowOffsetY = 3;
            zaokraglony(ctx, x, y, w, h, r);
            var g = ctx.createLinearGradient(x, y, x, y + h);
            g.addColorStop(0, "rgba(46,37,31,0.94)"); g.addColorStop(1, "rgba(22,17,14,0.94)");
            ctx.fillStyle = g; ctx.fill();
            ctx.shadowColor = "transparent";
            // ziarno kamienia: kilka jaśniejszych i ciemniejszych plamek
            ctx.save(); ctx.clip();
            for (int i = 0; i < Math.Min(60, (w * h) / 220); i++)
            {
                double px = x + los(i * 3 + round(x)) * w, py = y + los(i * 7 + round(y)) * h;
                ctx.fillStyle = los(i) > 0.5 ? "rgba(120,104,86,0.08)" : "rgba(0,0,0,0.12)";
                ctx.beginPath(); ctx.arc(px, py, 1 + los(i * 11) * 3, 0, Math.PI * 2); ctx.fill();
            }
            ctx.restore();
            // fazowanie: jasna krawędź u góry
            ctx.strokeStyle = "rgba(255,236,200,0.08)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(x + r, y + 1.5); ctx.lineTo(x + w - r, y + 1.5); ctx.stroke();
            // podwójna obwódka: złota na zewnątrz, ciemna wewnątrz
            zaokraglony(ctx, x + 0.5, y + 0.5, w - 1, h - 1, r);
            ctx.strokeStyle = ZLOTO(0.7); ctx.lineWidth = 1.4; ctx.stroke();
            zaokraglony(ctx, x + 3.5, y + 3.5, w - 7, h - 7, Math.Max(2, r - 3));
            ctx.strokeStyle = "rgba(96,70,40,0.75)"; ctx.lineWidth = 1; ctx.stroke();
            // nity w rogach
            if (w > 40 && h > 24)
            {
                foreach (var (nx, ny) in new[] { (x + 6, y + 6), (x + w - 6, y + 6), (x + 6, y + h - 6), (x + w - 6, y + h - 6) })
                {
                    ctx.fillStyle = ZLOTO(0.85); ctx.beginPath(); ctx.arc(nx, ny, 1.6, 0, Math.PI * 2); ctx.fill();
                }
            }
            ctx.restore();
        }

    }
}
