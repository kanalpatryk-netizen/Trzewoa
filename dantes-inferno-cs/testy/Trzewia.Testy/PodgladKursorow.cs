using SkiaSharp;
using Trzewia.Aplikacja;
using Trzewia.Skia;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Kursory rozkazów (KursorGry): każdy rodzaj ma zastępczy kursor. Z TRZEWIA_PODGLAD=1 — arkusz wszystkich
/// zastępczych kursorów z opisami (testy/wyniki/kursory.png), żeby było widać, który plik czym zastąpić.
/// </summary>
public class PodgladKursorow
{
    [Fact]
    public void KazdyRodzajMaZastepczyKursor()
    {
        foreach (var r in KursorGry.RODZAJE.Keys.Where(q => q != KursorGry.ZWYKLY))
        {
            using var b = KursorZastepczy.Rysuj(r, 32);
            var widac = 0;
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) if (b.GetPixel(x, y).Alpha > 16) widac++;
            Assert.True(widac > 100, $"kursor {r} pusty");
        }
    }

    [Fact]
    public void ArkuszKursorow()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        var rodzaje = KursorGry.RODZAJE.Where(q => q.Key != KursorGry.ZWYKLY).ToList();
        int S = 64, wiersz = 84, W = 980, H = 40 + wiersz * rodzaje.Count;
        using var arkusz = new SKBitmap(W, H);
        using var g = new SKCanvas(arkusz);
        g.Clear(new SKColor(28, 22, 18));
        var czcionka = Path.Combine(Sciezka.Testy, "..", "dane", "czcionki", "LiberationSans-Bold.ttf");
        using var kroj = SKTypeface.FromFile(czcionka) ?? SKTypeface.Default;
        using var font = new SKFont(kroj, 20);
        using var maly = new SKFont(kroj, 17);
        using var bialy = new SKPaint { Color = new SKColor(236, 226, 206), IsAntialias = true };
        using var szary = new SKPaint { Color = new SKColor(170, 156, 136), IsAntialias = true };
        for (int i = 0; i < rodzaje.Count; i++)
        {
            var (r, opis) = rodzaje[i];
            float y = 20 + i * wiersz;
            using var b = KursorZastepczy.Rysuj(r, S);
            g.DrawBitmap(b, 24, y);
            g.DrawText($"{r}.png", 110, y + 30, font, bialy);
            g.DrawText(opis, 110, y + 56, maly, szary);
        }
        var folder = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(folder);
        using var dane = arkusz.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes(Path.Combine(folder, "kursory.png"), dane.ToArray());
    }
}
