// (20.12) Zastępczy kursor rozkazu (Trzewia/Okno/Kursor.cs, Trzewia.Gra/Aplikacja/KursorGry.cs), póki nie ma obrazka
// w dane/grafika/kursory/<rodzaj>.png: jasna strzałka (czubek w lewym górnym rogu) i kółko w kolorze rodzaju ze znaczkiem.
using System;
using SkiaSharp;

namespace Trzewia.Skia
{

    public static class KursorZastepczy
    {
        /// <summary>Obrazek S×S pikseli (alfa przemnożona).</summary>
        public static SKBitmap Rysuj(string r, int S)
        {
            var b = new SKBitmap(new SKImageInfo(S, S, SKColorType.Rgba8888, SKAlphaType.Premul));
            using (var g = new SKCanvas(b))
            {
                g.Clear(SKColors.Transparent);
                float s = S;
                using var obrys = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = Math.Max(1.2f, s / 22), Color = new SKColor(20, 14, 10), StrokeJoin = SKStrokeJoin.Round };
                using var jasny = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = new SKColor(236, 226, 206) };
                using (var strz = new SKPath())
                {
                    strz.MoveTo(1, 1); strz.LineTo(1, s * 0.66f); strz.LineTo(s * 0.17f, s * 0.51f); strz.LineTo(s * 0.29f, s * 0.75f);
                    strz.LineTo(s * 0.38f, s * 0.71f); strz.LineTo(s * 0.27f, s * 0.47f); strz.LineTo(s * 0.49f, s * 0.47f); strz.Close();
                    g.DrawPath(strz, jasny); g.DrawPath(strz, obrys);
                }
                var kolor = r switch
                {
                    "zaznacz" => new SKColor(214, 176, 70), "idz" => new SKColor(96, 128, 160), "kop" => new SKColor(140, 96, 58),
                    "taras" => new SKColor(92, 150, 84), "atak" => new SKColor(196, 40, 32), "zabij" => new SKColor(120, 16, 20),
                    "bierz" => new SKColor(214, 120, 48), "pracuj" => new SKColor(120, 130, 140), "sen" => new SKColor(80, 70, 150),
                    "dzwignia" => new SKColor(200, 170, 40), "oltarz" => new SKColor(150, 90, 170), _ => new SKColor(110, 100, 100),
                };
                float cx = s * 0.71f, cy = s * 0.71f, R = s * 0.27f;
                using var tlo = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = kolor };
                g.DrawCircle(cx, cy, R, tlo); g.DrawCircle(cx, cy, R, obrys);
                using var z = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = Math.Max(1.4f, s / 16), Color = SKColors.White, StrokeCap = SKStrokeCap.Round };
                using var zp = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill, Color = SKColors.White };
                float k = R * 0.55f;
                void l(float x0, float y0, float x1, float y1) => g.DrawLine(cx + x0 * k, cy + y0 * k, cx + x1 * k, cy + y1 * k, z);
                switch (r)
                {
                    case "zaznacz": g.DrawCircle(cx, cy, k * 0.7f, z); break;
                    case "idz": l(-1, 0, 1, 0); l(0.3f, -0.6f, 1, 0); l(0.3f, 0.6f, 1, 0); break;
                    case "taras": l(0, 1, 0, -1); l(-0.6f, -0.3f, 0, -1); l(0.6f, -0.3f, 0, -1); break;
                    case "kop": l(-0.8f, 0.8f, 0.6f, -0.6f); l(-0.1f, -1, 1, 0.1f); break;
                    case "atak": l(-0.9f, -0.9f, 0.9f, 0.9f); l(0.9f, -0.9f, -0.9f, 0.9f); break;
                    case "zabij":
                        // kropla krwi
                        using (var kr = new SKPath())
                        {
                            kr.MoveTo(cx, cy - k * 1.05f); kr.LineTo(cx + k * 0.62f, cy + k * 0.15f); kr.LineTo(cx - k * 0.62f, cy + k * 0.15f); kr.Close();
                            g.DrawPath(kr, zp);
                        }
                        g.DrawCircle(cx, cy + k * 0.3f, k * 0.66f, zp);
                        break;
                    case "bierz": l(0, -1, 0, 0.5f); l(-0.5f, 0, 0, 0.5f); l(0.5f, 0, 0, 0.5f); l(-0.8f, 0.95f, 0.8f, 0.95f); break;
                    case "pracuj": l(0, -0.2f, 0, 1); l(-0.8f, -0.6f, 0.8f, -0.6f); break;
                    case "sen": g.DrawCircle(cx - k * 0.1f, cy, k * 0.75f, zp); g.DrawCircle(cx + k * 0.3f, cy - k * 0.25f, k * 0.65f, tlo); break;
                    case "dzwignia": l(-0.7f, 0.9f, 0.5f, -0.6f); g.DrawCircle(cx + k * 0.55f, cy - k * 0.65f, k * 0.3f, zp); l(-1, 0.9f, 1, 0.9f); break;
                    case "oltarz": l(0, -1, 0, 1); l(-0.6f, -0.35f, 0.6f, -0.35f); break;
                    default: g.DrawCircle(cx, cy, k * 0.85f, z); l(-0.6f, 0.6f, 0.6f, -0.6f); break;
                }
            }
            return b;
        }
    }
}
