using System.Text.Json;
using SkiaSharp;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Rysunek.Duszki;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>Arkusze duszków postaci (dane/grafika/duszki-ludzie i dane/grafika/duszki): kompletne i wczytywalne.</summary>
public class DuszkiTesty
{
    readonly ITestOutputHelper wyj;
    public DuszkiTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class DaneZFolderu : IDaneGry
    {
        readonly string folder;
        public DaneZFolderu(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    static void Gospodarz()
    {
        Rdzen.Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
    }

    /// <summary>Każdy arkusz z dane/grafika/duszki wczytuje się, ma te same klatki na każdym poziomie i strony na dysku.</summary>
    [Fact]
    public void ArkuszeSaKompletne()
    {
        Gospodarz();
        var folder = Path.Combine(Sciezka.Testy, "..", "dane", "grafika", "duszki");
        var pliki = Directory.GetFiles(folder, "*.json");
        Assert.True(pliki.Length >= 19, $"za mało arkuszy: {pliki.Length}");
        int klatek = 0;
        foreach (var plik in pliki)
        {
            var nazwa = Path.GetFileNameWithoutExtension(plik);
            var d = Duszek.Daj(nazwa);
            Assert.NotNull(d);
            Assert.True(d!.klatek > 0 && d.poziomy.Length > 0, nazwa);
            Assert.Equal(d.klatek, d.glowa.Length);
            foreach (var p in d.poziomy)
            {
                Assert.Equal(d.klatek * 7, p.klatki.Length);
                // (etap 7d: nowi ludzie mają strony w swoim katalogu — dane/grafika/duszki-ludzie)
                foreach (var s in p.strony) Assert.True(File.Exists(Path.Combine(Sciezka.Testy, "..", "dane", p.katalog, s)), $"{nazwa}: brak strony {s}");
            }
            foreach (var a in d.animacje.Values) Assert.True(a.od >= 0 && a.n > 0 && a.od + a.n <= d.klatek, $"{nazwa}/{a.nazwa}");
            klatek += d.klatek;
        }
        wyj.WriteLine($"{pliki.Length} arkuszy, {klatek} klatek");
    }
}
