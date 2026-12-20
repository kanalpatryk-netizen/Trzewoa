using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>Próba głębi pomieszczeń (Glebia3D) — zrzuty przed/po (TRZEWIA_PODGLAD=1; testy/wyniki/glebia-*.png).</summary>
public class PodgladGlebi
{
    readonly ITestOutputHelper wyj;
    public PodgladGlebi(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class Dane : Rdzen.IDaneGry
    {
        readonly string folder;
        public Dane(string folder) { this.folder = folder; }
        public Stream? Otworz(string s) { var p = Path.Combine(folder, s.Replace('/', Path.DirectorySeparatorChar)); return File.Exists(p) ? File.OpenRead(p) : null; }
    }

    [Fact]
    public void Zrzuty()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        var tik = double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_TIK") ?? "20000");
        var sim = PodgladTarasu.Przewin(3, tik);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var w = sim.world;
        var s = w.salaStart;
        Rdzen.SettingsStore.ustawienia.jasnosc = 1.8;
        var miejsca = new List<(string, double, double, double)> { ("sala", s.x, s.y - 2, 18) };
        foreach (var pom in sim.pomieszczenia.Where(q => q.gotowe && Pomieszczenia.czyPokoj(q.rodzaj)).Take(3)) miejsca.Add(($"pokoj-{pom.rodzaj}", pom.x + pom.w / 2, pom.y + pom.h / 2, 22));
        if (w.loch.x1 > w.loch.x0) miejsca.Add(("loch", (w.loch.x0 + w.loch.x1) / 2, (w.loch.y0 + w.loch.y1) / 2, 14));
        if (w.komnata.x1 > w.komnata.x0) miejsca.Add(("komnata", (w.komnata.x0 + w.komnata.x1) / 2, (w.komnata.y0 + w.komnata.y1) / 2, 14));
        foreach (var (n, x, y, zoom) in miejsca)
            foreach (var g in new[] { false, true })
            {
                Glebia3D.Wlaczona = g;
                var plik = Path.Combine(katalog, $"glebia-{n}-{(g ? "3d" : "2d")}.png");
                PodgladTarasu.Zrzut(sim, plik, x, y, zoom);
                wyj.WriteLine($"{n} ({x},{y}) → {plik}");
            }
        Glebia3D.Wlaczona = true;
    }
}
