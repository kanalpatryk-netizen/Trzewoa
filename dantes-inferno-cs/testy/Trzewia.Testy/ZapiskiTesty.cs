using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;

namespace Trzewia.Testy;

/// <summary>
/// (12.12) Zapiski (pełna kronika, klawisz K) rysują wpis każdego rodzaju. Wpisy o pracy (zmiana racji, mały zapas
/// jedzenia) nie miały barwy i okno zapisków z takim wpisem rzucało wyjątkiem — w grze i w samouczku.
/// </summary>
public class ZapiskiTesty
{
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KazdyRodzajWpisuSieRysuje(bool laka)
    {
        Gospodarz.Dane ??= new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Fonts.zaladujKroje();
        var sim = new Sim(20261212, laka);
        foreach (var rodzaj in new[] { "swiat", "krew", "wiara", "otchlan", "koniec", "praca", "nieznany" })
            sim.log($"wpis rodzaju {rodzaj}", rodzaj);
        using var p = new PlotnoSkia(1366, 820);
        var plyta = Plyta.computePlate(1366, 820);
        var (trafienia, _, zamknij) = Zapiski.rysujZapiski(p, plyta, sim, 1366, 820, 0);
        Assert.NotNull(trafienia);
        Assert.True(zamknij.w > 0 && zamknij.h > 0);
    }
}
