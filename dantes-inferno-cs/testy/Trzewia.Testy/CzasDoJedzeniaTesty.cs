using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Przeliczenie, kiedy postać musi iść po jedzenie (5.12, Symulacja/CzasDoJedzenia.cs): na ziarnach, na których dawniej
/// lud umierał z głodu w drodze do wiadra (bot „budowniczy” 1, 4, 7 przegrywał przez to całe partie), nikt nie umiera
/// z głodu i partia kończy się wygraną; wyliczony czas drogi do wiadra zgadza się z prawdziwym chodem w granicach
/// marginesu błędu; bez zmian kręgu przeliczenie nie działa (Krąg jak w TS).
/// </summary>
public class CzasDoJedzeniaTesty
{
    readonly ITestOutputHelper wyj;
    public CzasDoJedzeniaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, wzor = WalkaWzor.Wlaczony;
        public WKregu(bool zmianyKregu = true) { Krag.Ustaw(true); ZmianyKregu.Wlaczone = zmianyKregu; WalkaWzor.Wlaczony = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; WalkaWzor.Wlaczony = wzor; Krag.Ustaw(false); }
    }

    static void Krok(Sim sim, string styl)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, styl); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, styl); }
    }

    [Theory]
    [InlineData("budowniczy", 1)]
    [InlineData("budowniczy", 4)]
    [InlineData("budowniczy", 7)]
    [InlineData("speedrun", 19)]
    [InlineData("rozsadny", 8)]
    public void NiktNieUmieraZGloduIPartiaWygrana(string styl, double ziarno)
    {
        using var _ = new WKregu();
        var sim = new Sim(ziarno);
        var zywi = new Dictionary<double, Creature>();
        var zGlodu = new List<string>();
        while (sim.ending == null && sim.tick < 120 * 60 * 40)
        {
            Krok(sim, styl);
            foreach (var c in sim.creatures) if (!c.dead && Lud.rolaPostaci(c) != null) zywi[c.id] = c;
            foreach (var (id, c) in zywi.ToList())
            {
                if (!c.dead) continue;
                zywi.Remove(id);
                if (c.rana == "glod") zGlodu.Add($"{Lud.rolaPostaci(c)} #{id} w tiku {sim.tick} („{c.zamiar}”)");
            }
        }
        wyj.WriteLine($"{styl}, ziarno {ziarno}: {sim.ending} po {sim.tick / 7200.0:F1} min, z głodu: {zGlodu.Count}");
        Assert.True(zGlodu.Count == 0, "umarli z głodu: " + string.Join("; ", zGlodu));
        Assert.StartsWith("uwolnienie", sim.ending);
    }

    [Fact]
    public void CzasDrogiZgadzaSieZChodem()
    {
        using var _ = new WKregu();
        var ilorazy = new List<double>();
        foreach (var ziarno in new[] { 1.0, 2.0, 3.0 })
        {
            var sim = new Sim(ziarno);
            var w = new Dictionary<double, (double t0, double est, double h0, int kafli)>();
            while (sim.ending == null && sim.tick < 120 * 60 * 20)
            {
                Krok(sim, "rozsadny");
                foreach (var c in sim.creatures)
                {
                    if (c.dead || Lud.rolaPostaci(c) == null) continue;
                    if (c.job == Job.ZAPAS && c.droga != null && c.drogaI == 0 && !w.ContainsKey(c.id))
                        w[c.id] = (sim.tick, CzasDoJedzenia.czasDrogi(sim, c, c.droga), c.hunger, c.droga.Count);
                    if (!w.TryGetValue(c.id, out var q)) continue;
                    // zjadł (głód spadł o posiłek) — droga skończona; przerwana (inne zajęcie) — nie liczy się
                    if (c.hunger < q.h0 - 0.1) { if (q.kafli >= 20) ilorazy.Add((sim.tick - q.t0) / q.est); w.Remove(c.id); }
                    else if (c.job != Job.ZAPAS) w.Remove(c.id);
                }
            }
        }
        ilorazy.Sort();
        var mediana = ilorazy[ilorazy.Count / 2];
        wyj.WriteLine($"dróg do wiadra (≥ 20 kafli): {ilorazy.Count}, prawdziwy / wyliczony: mediana {mediana:F2}, najwięcej {ilorazy[^1]:F2}");
        Assert.True(ilorazy.Count >= 30, $"za mało dróg do pomiaru: {ilorazy.Count}");
        // szacunek trafia (mediana blisko 1), a najdłuższa droga mieści się w marginesie błędu
        Assert.InRange(mediana, 0.8, 1.15);
        Assert.True(ilorazy[^1] <= 1 + CzasDoJedzenia.MARGINES, $"droga dłuższa niż margines: {ilorazy[^1]:F2}");
    }

    [Fact]
    public void BezZmianKreguNieLiczy()
    {
        using var _ = new WKregu(zmianyKregu: false);
        var sim = new Sim(3);
        for (var i = 0; i < 6000; i++) Krok(sim, "rozsadny");
        Assert.False(CzasDoJedzenia.Aktywny);
        foreach (var c in sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null))
        {
            c.hunger = 0.95;
            Assert.Null(CzasDoJedzenia.ocen(sim, c));
            Assert.False(CzasDoJedzenia.musiIscJesc(sim, c));
        }
    }

    [Fact]
    public void MusiIscGdyDrogaZMarginesemDluzszaNizCzasDoGlodu()
    {
        using var _ = new WKregu();
        var sim = new Sim(3);
        for (var i = 0; i < 6000; i++) Krok(sim, "rozsadny");
        var c = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) != null);
        // syty — nie liczy; prawie umiera z głodu — musi iść; ocena raz na tik (druga z pamięci)
        c.hunger = 0.05;
        Assert.Null(CzasDoJedzenia.ocen(sim, c));
        c.hunger = 0.99;
        Droga.nowyTik();
        var o = CzasDoJedzenia.ocen(sim, c);
        Assert.NotNull(o);
        Assert.True(o!.musi);
        Assert.Equal(o.doGloduTikow <= CzasDoJedzenia.limitWedrowki(o.drogaTikow), o.musi);
        Assert.Same(o, CzasDoJedzenia.ocen(sim, c));
        Assert.Equal(1000 * (1 + CzasDoJedzenia.MARGINES) + CzasDoJedzenia.ZAPAS_TIKOW, CzasDoJedzenia.limitWedrowki(1000));
    }
}
