using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Głębia pomieszczeń (Glebia3D) — zrzuty przed/po (TRZEWIA_PODGLAD=1; testy/wyniki/glebia-*.png, 1280×720, jasność 1,8).
/// TRZEWIA_GLEBIA_2D=1 dokłada zrzuty bez głębi do porównania.
/// </summary>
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

    static void krok(Sim sim) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
    static Creature? postac(Sim sim, string rola) => sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == rola);

    [Fact]
    public void Zrzuty()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        Rdzen.SettingsStore.ustawienia.jasnosc = 1.8;
        var porownaj = Environment.GetEnvironmentVariable("TRZEWIA_GLEBIA_2D") == "1";
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        var sim = new Sim(3);
        var pomiar = Environment.GetEnvironmentVariable("TRZEWIA_POMIAR_GLEBI") == "1";
        void zrzut(string n, double x, double y, double zoom)
        {
            foreach (var g in porownaj ? new[] { false, true } : new[] { true })
            {
                Glebia3D.Wlaczona = g;
                var plik = Path.Combine(katalog, $"glebia-{n}{(g ? "" : "-2d")}.png");
                var t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                PodgladTarasu.Zrzut(sim, plik, x, y, zoom, 1280, 720);
                var ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                wyj.WriteLine($"{n} tik {sim.tick} ({x:0.0},{y:0.0}) zoom {zoom} — {ms:0} ms → {plik}");
            }
            Glebia3D.Wlaczona = true;
            if (pomiar) wyj.WriteLine($"   klatka: z głębią {klatka(x, y, zoom, true):0.0} ms, płasko {klatka(x, y, zoom, false):0.0} ms");
        }
        // (TRZEWIA_POMIAR_GLEBI=1) średni czas samej klatki (rycina już gotowa) — z głębią i bez
        double klatka(double x, double y, double zoom, bool g)
        {
            Glebia3D.Wlaczona = g;
            const int VW = 1280, VH = 720, N = 8;
            var cam = new Camera(VW, VH) { x = x, y = y, zoom = zoom };
            cam.clamp(sim.world.w, sim.world.h);
            var plyta = new PlytaSwiata();
            plyta.rycina.resize(VW, VH);
            using var p = new PlotnoSkia(VW, VH);
            plyta.rycina.klatka(sim, cam, 5000, true);
            plyta.Rysuj(p, sim, cam, 5000, false, 0.5);
            var t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 1; i <= N; i++) { p.fillStyle = "#000"; p.fillRect(0, 0, VW, VH); plyta.Rysuj(p, sim, cam, 5000 + i * 16, false, 0.5); }
            Glebia3D.Wlaczona = true;
            return (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency / N;
        }
        var tiki = (Environment.GetEnvironmentVariable("TRZEWIA_TIKI") ?? "900,15000,40000,74000").Split(',').Select(double.Parse).ToArray();
        foreach (var tik in tiki)
        {
            while (sim.tick < tik && sim.ending == null) krok(sim);
            var w = sim.world; var s = w.salaStart;
            if (tik < 5000) { zrzut("1-sala", s.x, s.y - 2.5, 22); zrzut("1-sala-szeroko", s.x, s.y + 4, 12); continue; }
            var c = postac(sim, tik < 30000 ? "robotnik" : "pobozny");
            if (c != null) zrzut($"2-postac-{tik}", c.x, c.y - 1.5, 24);
            if (tik >= 70000)
            {
                foreach (var pom in sim.pomieszczenia.Where(q => q.gotowe && Pomieszczenia.czyPokoj(q.rodzaj)).Take(2))
                    zrzut($"3-pokoj-{pom.rodzaj}", pom.x + pom.w / 2, pom.y + pom.h / 2 - 1, 22);
                var m = Pomnik.miejscePomnika(sim);
                zrzut("4-krypta", m.x, m.y - 3, 22);
                if (w.komnata.x1 > w.komnata.x0) zrzut("5-komnata", (w.komnata.x0 + w.komnata.x1) / 2, (w.komnata.y0 + w.komnata.y1) / 2, 20);
            }
        }
    }
}
