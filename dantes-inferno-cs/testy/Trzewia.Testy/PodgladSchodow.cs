using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (21.12) Schody drogi wiernych z pochodniami na słupie — zrzuty (TRZEWIA_PODGLAD=1; testy/wyniki/schody-*.png, 1280×720).
/// Bot gra, aż stanie kawałek schodów, potem zrzut szybu w połowie budowy i po jej końcu.
/// </summary>
public class PodgladSchodow
{
    readonly ITestOutputHelper wyj;
    public PodgladSchodow(ITestOutputHelper wyj) { this.wyj = wyj; }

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
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var sim = new Sim(3);
        var zrobione = new HashSet<string>();
        while (sim.tick < 120 * 60 * 45 && sim.ending == null)
        {
            sim.step();
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
            if (sim.tick % 600 != 0) continue;
            var s = sim.lud.schody;
            if (s == null) continue;
            for (int n = 0; n < s.odcinki.Count && n < sim.world.odcinkiDrogi.Count; n++)
            {
                var o = sim.world.odcinkiDrogi[n];
                var N = BudowaSchodow.liczbaStopni(BudowaSchodow.spirala(sim, o));
                var etap = s.odcinki[n].stopni >= N ? "gotowe" : s.odcinki[n].stopni >= 40 ? "w-budowie" : null;
                if (etap == null || !zrobione.Add($"{n}-{etap}")) continue;
                var plik = Path.Combine(katalog, $"schody-{n}-{etap}.png");
                var cx = (o.x0 + o.x1 + 1) / 2.0;
                PodgladTarasu.Zrzut(sim, plik, cx, (o.y0 + o.y1) / 2.0 + 1, 26, 1280, 720);
                // z bliska: najwyższe zbudowane stopnie i pochodnie pod nimi
                PodgladTarasu.Zrzut(sim, plik.Replace(".png", "-blisko.png"), cx, BudowaSchodow.wysokoscSzczytu(sim, n) + 4, 70, 1280, 720);
                var ile = BudowaSchodow.pochodnieSchodow(sim).Count(p => p.id > -(1 + (n + 1) * 1000) && p.id <= -(1 + n * 1000));
                var wMroku = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null && BudowaSchodow.numerOdcinka(sim, Math.Floor(c.x), Math.Floor(c.y)) == n)
                    .Count(c => ChodWGlab.wMroku(sim, c));
                wyj.WriteLine($"odcinek {n} {etap}: tik {sim.tick}, stopni {s.odcinki[n].stopni}/{N}, pochodni na słupie {ile}, w szybie w mroku {wMroku} → {plik}");
            }
        }
        wyj.WriteLine($"koniec: tik {sim.tick}, {sim.ending}, stopnie: {string.Join(", ", sim.lud.schody?.odcinki.Select(b => $"{b.stopni} ({b.etap})") ?? new string[0])}");
    }
}
