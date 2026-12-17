using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using static Trzewia.Nastawy.NastawyPomnik;

namespace Trzewia.Testy;

/// <summary>
/// Podgląd pieczęci zejścia (Krąg Trzeci): cztery stany pękania (0–3) obok siebie, na tle krypty.
/// Uruchamia się tylko z TRZEWIA_PODGLAD=1 (zapis do testy/wyniki/pieczec.png).
/// </summary>
public class PodgladPieczeci
{
    sealed class DaneZPliku : IDaneGry
    {
        readonly string folder;
        public DaneZPliku(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    [Fact]
    public void CzteryStany()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Gospodarz.Dane = new DaneZPliku(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Fonts.zaladujKroje();
        const int W = 1600, H = 520;
        using var p = new PlotnoSkia(W, H);
        var tlo = p.createLinearGradient(0, 0, 0, H);
        tlo.addColorStop(0, "#1a1210"); tlo.addColorStop(1, "#0b0807");
        p.fillStyle = tlo; p.fillRect(0, 0, W, H);
        double wys = 340, z = wys / POMNIK.wysokosc, podloga = H - 60;
        p.fillStyle = "#2a201a"; p.fillRect(0, podloga, W, H - podloga);
        for (int stan = 0; stan < 4; stan++)
        {
            double x = W * (stan + 0.5) / 4;
            RysPomnik.rysujPosag(p, x, podloga, wys, z, stan, 5000 + stan * 333, 0, true);
            p.font = $"18px {Ink.SERIF}"; p.textAlign = "center"; p.fillStyle = "rgba(230,210,170,0.9)";
            p.fillText(stan == 0 ? "cała" : $"{stan} {(stan == 1 ? "rysa" : "rysy")}", x, H - 22);
        }
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        Assert.True(p.ZapiszPng(Path.Combine(katalog, "pieczec.png")));
    }
}
