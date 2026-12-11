using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Visual;

namespace Trzewia.Testy;

/// <summary>Oprawa walki z bossem (docs/plan-oprawy-cerber.md): wyłącznik F9 i przełącznik --oprawa.</summary>
public class OprawaTesty
{
    sealed class Okno : IOknoGry
    {
        public int PikseleW => 320;
        public int PikseleH => 200;
        public double Dpr => 1;
        public bool NowaPowierzchnia { get; set; }
        public void Podepnij(IPlotno ctx, int pw, int ph, bool wprost) { }
        public void Rozciagnij(IPlotno ctx) { }
    }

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

    /// <summary>Ekran, który zapisuje, jakie klawisze do niego doszły.</summary>
    sealed class Sluchacz : Ekran
    {
        public readonly List<string> klawisze = new();
        public override string nazwa => "sluchacz";
        public override void krok(double dt, double teraz) { }
        public override void rysuj(IPlotno ctx, double w, double h, double teraz) { }
        public override void klawisz(Akcja? akcja, Klawisz e) => klawisze.Add(e.key);
    }

    [Theory]
    [InlineData("wl", true)]
    [InlineData("WŁ", true)]
    [InlineData("on", true)]
    [InlineData("wyl", false)]
    [InlineData("wył", false)]
    [InlineData("0", false)]
    [InlineData("może", null)]
    public void PrzelacznikOprawa(string napis, bool? oczekiwane) => Assert.Equal(oczekiwane, VisualConfig.Czytaj(napis));

    /// <summary>Etap 1: pula błysków — stała wielkość, nowy błysk wypiera najstarszy, słaby (siła 0) się nie zapisuje.</summary>
    [Fact]
    public void PulaBlyskow()
    {
        LightEvents.Wyczysc();
        var czerwony = new double[] { 255, 54, 24 };
        LightEvents.Zegar = 1000;
        LightEvents.Flash(czerwony, 0, 100);
        Assert.DoesNotContain(LightEvents.Pula, b => b.jest);
        for (int i = 0; i < LightEvents.MAKS + 3; i++)
        {
            LightEvents.Zegar = 1000 + i;
            LightEvents.Flash(czerwony, 0.5, 10000, 10, 20, 5);
        }
        Assert.Equal(LightEvents.MAKS, LightEvents.Pula.Count(b => b.jest));
        // trzy najstarsze wyparte: zostały błyski od 1003 do 1010
        Assert.Equal(1003, LightEvents.Pula.Min(b => b.od));
        Assert.Equal("rgb(255,54,24)", LightEvents.Pula[0].styl);
        LightEvents.Flash(czerwony, 3, 50);
        Assert.Contains(LightEvents.Pula, b => b.jest && b.sila == 1 && b.promien == 0);
        LightEvents.Wyczysc();
        Assert.DoesNotContain(LightEvents.Pula, b => b.jest);
    }
}
