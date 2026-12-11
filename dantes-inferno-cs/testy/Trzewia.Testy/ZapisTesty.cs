using Trzewia.Rdzen;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Zapis gry (Symulacja/Zapis.cs): partia z botem do tiku, zapis i wczytanie. Wczytana partia ma ten sam tik, te same
/// zasoby, tę samą górę i te same żywe postacie (miejsce, zdrowie, rola) — i daje się grać dalej.
/// </summary>
public class ZapisTesty
{
    readonly ITestOutputHelper wyj;
    public ZapisTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    const int DALEJ = 6000;

    static void Graj(Sim sim, double doTiku)
    {
        while (sim.tick < doTiku && sim.ending == null)
        {
            sim.step();
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
        }
    }

    static string Stan(Sim s) => string.Join("|", new object[] { s.tick, s.wiara, s.krew, s.zelazo, s.zloto, s.ending ?? "" }
        .Concat(s.creatures.Where(c => !c.dead).OrderBy(c => c.id).Select(c => $"{c.id}:{c.race}:{c.x}:{c.y}:{c.hp}:{Lud.rolaPostaci(c)}"))
        .Append(Kanon.Fnv64(string.Join(",", s.world.tile.d))));

    [Theory]
    [InlineData(1, 12000)]
    [InlineData(3, 35000)]
    [InlineData(6, 60000)]
    public void WczytanaPartiaMaTenSamStan(int ziarno, int tik)
    {
        var sim = new Sim(ziarno);
        Graj(sim, tik);
        var tekst = Zapis.serialize(sim);
        var r = Zapis.restore(tekst);
        Assert.NotNull(r);
        Assert.Equal(Stan(sim), Stan(r!));
        Graj(r!, r!.tick + DALEJ);
        Assert.True(r.tick >= tik + DALEJ || r.ending != null);
        wyj.WriteLine($"ziarno {ziarno}, tik {tik}: zapis {tekst.Length} znaków; wczytana partia doszła do tiku {r.tick}");
    }

    [Fact]
    public void ZlyZapisToNull()
    {
        Assert.Null(Zapis.restore("nie json"));
        Assert.Null(Zapis.restore("{\"v\":4}"));
        Assert.Null(Zapis.restore("[1,2]"));
        Assert.Null(Zapis.restore("{\"v\":5"));
    }
}
