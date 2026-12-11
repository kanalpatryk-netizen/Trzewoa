using SkiaSharp;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Rycina świata (Rysunek/Swiat/Engraver.cs i RycinaZrodla.cs): w trzewiach świecą tylko pochodnie ludu (Ciemnosc.cs),
/// a pełna odbitka ekranu mieści się w czasie klatki (RycinaWydajnosc — tylko pomiar).
/// </summary>
public class RycinaTesty
{
    readonly ITestOutputHelper wyj;
    public RycinaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    /// <summary>
    /// 8.12 (prośba użytkownika: „światła na mapie nie ma w ogóle oprócz tarasu i startowego pomieszczenia… każda postać
    /// ma pochodnię, która daje małą ilość światła”): na rycinie świeci tylko pochodnia każdej żywej postaci ludu (i pochodnie
    /// zawieszone przez grabarzy na ścianach) — ani
    /// pomieszczenia, ani siedziba, ani obozy; a z kafli tylko magma i Znak (kuźnia, rdzeń, grzybnia, kryształ, kapliczka gasną).
    /// </summary>
    [Fact]
    public void WCiemnosciSwiecaTylkoPochodnie()
    {
        var sim = new Sim(3);
        while (sim.tick < 120 * 60 * 4 && sim.ending == null) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
        var lud = sim.creatures.Where(c => !c.dead && c.straznik != true && Lud.rolaPostaci(c) != null).ToList();
        var z = RycinaZrodla.zrodlaSwiatla(sim);
        var naScianach = RysKopanie.pochodnie(sim).Count();
        // pochodnia każdej postaci ludu i każda pochodnia zawieszona przez grabarza na ścianie — nic więcej
        Assert.Equal((lud.Count + naScianach) * 5, z.Length);
        for (int i = 0; i < lud.Count; i++)
        {
            Assert.Equal(lud[i].x + 0.5, z[i * 5], 9);
            Assert.Equal(Ciemnosc.MocPochodniRyciny, z[i * 5 + 3], 9);
        }
        wyj.WriteLine($"ludu {lud.Count}, pochodni na ścianach {naScianach}, źródeł {z.Length / 5}, pomieszczeń gotowych {sim.pomieszczenia.Count(p => p.gotowe)}");
    }
}

public class RycinaWydajnosc
{
    readonly ITestOutputHelper wyj;
    public RycinaWydajnosc(ITestOutputHelper wyj) { this.wyj = wyj; }

    /// <summary>Czas pełnej odbitki 1920×1080 i odbitki po przesunięciu kamery o kilka pikseli (tylko pomiar, bez progu).</summary>
    [Fact]
    public void PelnyEkran()
    {
        var sim = new Sim(1);
        while (sim.tick < 9000) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
        var e = new Engraver();
        e.resize(1920, 1080, 1);
        e.zrodla = RycinaZrodla.zrodlaSwiatla(sim);
        e.rowne = Grzbiet.rowneW(sim.world);
        var kam = new KameraRyciny(100, 40, 14 * 1080 / 820.0, 1920, 1080);
        e.rebuild(sim.world, sim.tick, kam, 1000);
        var z = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 5; i++) { e.rebuild(sim.world, sim.tick, new KameraRyciny(100 + i * 7, 40, 14 * 1080 / 820.0 * (1 + i * 0.001), 1920, 1080), 1000 + i); }
        wyj.WriteLine($"pełna odbitka 1920×1080: {z.Elapsed.TotalMilliseconds / 5:F1} ms (rdzeni: {Environment.ProcessorCount})");
        z.Restart();
        for (int i = 0; i < 20; i++) e.rebuild(sim.world, sim.tick, new KameraRyciny(100 + i * 0.07, 40, 14 * 1080 / 820.0 * 1.004, 1920, 1080), 2000 + i * 16);
        wyj.WriteLine($"odbitka po przesunięciu kamery (pamięć kafli): {z.Elapsed.TotalMilliseconds / 20:F1} ms");
        z.Restart();
        for (int i = 0; i < 20; i++) e.rebuild(sim.world, sim.tick, new KameraRyciny(100.49, 40, 14 * 1080 / 820.0 * 1.004, 1920, 1080), 3000 + i * 16);
        wyj.WriteLine($"odbitka przy stojącej kamerze: {z.Elapsed.TotalMilliseconds / 20:F1} ms");
    }
}
