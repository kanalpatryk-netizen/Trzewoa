using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>Pomiar: koszt tiku symulacji w kolejnych minutach partii bota. Tylko z TRZEWIA_POMIAR_TIKU=1.</summary>
public class PomiarWydajnosci
{
    readonly ITestOutputHelper wyj;
    public PomiarWydajnosci(ITestOutputHelper wyj) { this.wyj = wyj; }

    [Fact]
    public void Tik()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_POMIAR_TIKU") != "1") return;
        var minut = int.Parse(Environment.GetEnvironmentVariable("TRZEWIA_MINUT") ?? "15");
        var sim = new Sim(3);
        var sw = new System.Diagnostics.Stopwatch();
        for (int m = 0; m < minut && sim.ending == null; m++)
        {
            sw.Restart();
            double maks = 0;
            for (int i = 0; i < 120 * 60 && sim.ending == null; i++)
            {
                var t0 = sw.Elapsed.TotalMilliseconds;
                sim.step();
                if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); }
                if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny");
                maks = Math.Max(maks, sw.Elapsed.TotalMilliseconds - t0);
            }
            wyj.WriteLine($"minuta {m + 1}: {sw.Elapsed.TotalMilliseconds / 7200:F3} ms/tik (najdłuższy {maks:F1} ms), stworzeń {sim.creatures.Count}");
        }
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

    sealed class Kontekst : IKontekst
    {
        public IPlotno ctx { get; init; } = null!;
        public double w { get; init; }
        public double h { get; init; }
        public Dzwiek dzwiek { get; } = new Dzwiek();
        public Muzyka muzyka { get; } = new Muzyka();
        public Gesty gesty { get; } = new Gesty();
        public void idz(string nazwa, object? dane = null) { }
        public void zarejestruj(Ekran ekran) { }
        public Ekran? ekran(string nazwa) => null;
    }

    /// <summary>Klatki ekranu gry w środku partii bota (rysunek programowy Skii). TRZEWIA_POMIAR_KLATKI=1.</summary>
    [Fact]
    public void Klatka()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_POMIAR_KLATKI") != "1") return;
        var minut = double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_MINUT") ?? "10", System.Globalization.CultureInfo.InvariantCulture);
        var klatek = int.Parse(Environment.GetEnvironmentVariable("TRZEWIA_KLATEK") ?? "40");
        Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        SettingsStore.ustawienia.rycinaWWatku = Environment.GetEnvironmentVariable("TRZEWIA_RYCINA_TU") != "1";
        Glebia3D.Wlaczona = Environment.GetEnvironmentVariable("TRZEWIA_GLEBIA_2D") != "1";
        Fonts.zaladujKroje();
        const int W = 1600, H = 900;
        using var p = new PlotnoSkia(W, H);
        var gra = new EkranGry(new Kontekst { ctx = p, w = W, h = H });
        gra.rozmiar(W, H);
        gra.nowaGra(3, false);
        var sim = gra.sim;
        while (sim.tick < minut * 7200 && sim.ending == null)
        {
            sim.step();
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
            if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny");
        }
        // zapis do pomiaru prawdziwej gry: TRZEWIA_ZAPIS=katalog gracza, potem Trzewia --ekran wczytaj --licznik --pomiar
        var katalogZapisu = Environment.GetEnvironmentVariable("TRZEWIA_ZAPIS");
        if (katalogZapisu != null)
        {
            Directory.CreateDirectory(katalogZapisu);
            File.WriteAllText(Path.Combine(katalogZapisu, "zapis-pomiar.json"), Zapis.serialize(sim));
            File.WriteAllText(Path.Combine(katalogZapisu, "zapis-pomiar.opis.json"), $"{{\"nazwa\":\"pomiar\",\"data\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()},\"tick\":{sim.tick}}}");
        }
        double teraz = double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_TERAZ") ?? "1000", System.Globalization.CultureInfo.InvariantCulture);
        // kamery: „x,y,zoom;…” — każda mierzona osobno (bez kamery za życiem); TRZEWIA_NAGRANIE=1 — rysunek do nagrania
        // (SKPicture): sam koszt poleceń rysunku na procesorze, bez malowania pikseli — jak w grze na karcie graficznej
        var kamery = (Environment.GetEnvironmentVariable("TRZEWIA_KAMERY") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries);
        var nagranie = Environment.GetEnvironmentVariable("TRZEWIA_NAGRANIE") == "1";
        var sw = System.Diagnostics.Stopwatch.StartNew();
        void Seria(string nazwa)
        {
            double sumK = 0, sumR = 0;
            for (int k = 0; k < klatek; k++)
            {
                teraz += 1000.0 / 60;
                var t0 = sw.Elapsed.TotalMilliseconds;
                gra.krok(1000.0 / 60, teraz);
                var t1 = sw.Elapsed.TotalMilliseconds;
                if (nagranie)
                {
                    using var rek = new SkiaSharp.SKPictureRecorder();
                    var cv = rek.BeginRecording(new SkiaSharp.SKRect(0, 0, W, H));
                    using var pn = new PlotnoSkia(cv, W, H);
                    t1 = sw.Elapsed.TotalMilliseconds;
                    gra.rysuj(pn, W, H, teraz);
                    using var obraz = rek.EndRecording();
                }
                else
                {
                    p.setTransform(1, 0, 0, 1, 0, 0);
                    gra.rysuj(p, W, H, teraz);
                }
                var t2 = sw.Elapsed.TotalMilliseconds;
                if (k >= 5) { sumK += t1 - t0; sumR += t2 - t1; }
            }
            wyj.WriteLine($"  duszków żarłoków: {Ludzik.DuszkowZrobionych}");
            wyj.WriteLine($"{nazwa}: krok {sumK / (klatek - 5):F2} ms, rysuj {sumR / (klatek - 5):F2} ms; kamera {gra.cam.x:F0},{gra.cam.y:F0} zoom {gra.cam.zoom:F1}");
        }
        if (kamery.Length == 0) Seria("kamera za życiem");
        foreach (var kd in kamery)
        {
            var c = kd.Split(',').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            gra.pokazMiejsce(c[0], c[1], c[2]);
            Seria(kd);
            var zr = Environment.GetEnvironmentVariable("TRZEWIA_ZRZUTY");
            if (zr != null) { p.setTransform(1, 0, 0, 1, 0, 0); gra.rysuj(p, W, H, teraz); p.ZapiszPng(Path.Combine(zr, $"kamera-{kd.Replace(',', '_').Replace(';', '_')}.png")); }
        }
        var plik = Environment.GetEnvironmentVariable("TRZEWIA_ZRZUT");
        if (plik != null) p.ZapiszPng(plik);
    }
}
public class PomiarObrazu
{
    readonly ITestOutputHelper wyj;
    public PomiarObrazu(ITestOutputHelper wyj) { this.wyj = wyj; }
    [Fact]
    public void Rycina()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_POMIAR_OBRAZU") != "1") return;
        Plotno.Fabryka ??= new FabrykaSkia();
        int W = 1600, H = 900, aw = 1792, ah = 1092;
        var px = new byte[aw * ah * 4]; var r = new Random(1); r.NextBytes(px); for (int i = 3; i < px.Length; i += 4) px[i] = 255;
        var img = Plotno.Fabryka.ObrazZPikseli(aw, ah, px);
        using var p = new PlotnoSkia(W, H);
        p.imageSmoothingEnabled = true;
        foreach (var f in new[] { "none", "brightness(0.86) saturate(0.68) contrast(1.1)" })
            foreach (var s in new[] { 1.0, 0.98, 1.3 })
            {
                p.filter = f;
                var sw = System.Diagnostics.Stopwatch.StartNew();
                for (int i = 0; i < 10; i++) p.drawImage(img, -96, -96, aw * s, ah * s);
                wyj.WriteLine($"{f} skala {s}: {sw.Elapsed.TotalMilliseconds / 10:F1} ms");
            }
    }
}
