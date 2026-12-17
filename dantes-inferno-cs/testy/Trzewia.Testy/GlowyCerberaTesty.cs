using Trzewia.Nastawy;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Etap 6 — mechanika Cerbera (Symulacja/GlowyCerbera.cs) po decyzjach z 22.11: zostały ataki głów (bez zapowiedzi na
/// płycie); wyboru głowy, karmienia i dłoni z otchłani w walce nie ma.
/// </summary>
public class GlowyCerberaTesty
{
    readonly ITestOutputHelper wyj;
    public GlowyCerberaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }


    static void Krok(Sim sim)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
    }

    [Fact]
    public void KazdaGlowaMaSwojAtak()
    {
        Assert.Equal(GlowyCerbera.PITBULL, GlowyCerbera.GlowaRuchu("zGory"));
        Assert.Equal(GlowyCerbera.PITBULL, GlowyCerbera.GlowaRuchu("podciecie"));
        Assert.Equal(GlowyCerbera.WILK, GlowyCerbera.GlowaRuchu("wybuchAureoli"));
        Assert.Equal(GlowyCerbera.DOBERMAN, GlowyCerbera.GlowaRuchu("tchnienie"));
        Assert.Null(GlowyCerbera.GlowaRuchu("biczLancucha"));
        Assert.Same(GlowyCerbera.GRYZIE, GlowyCerbera.BronRuchu("zGory"));
        Assert.Same(GlowyCerbera.OGIEN, GlowyCerbera.BronRuchu("tchnienie"));
        Assert.Same(GlowyCerbera.WYJE, GlowyCerbera.BronRuchu("wybuchAureoli"));
        Assert.Same(WalkaWzor.CERBER, GlowyCerbera.BronRuchu("zamach"));
        // pozostałe głowy przyspieszają: przerwa × 0,8 po jednej ściętej
        var b = new Creature { boss = "demon" };
        Assert.Equal(120, GlowyCerbera.PrzerwaBossaT(b, 120));
        b.glowyOdciete = new List<GlowaOdcieta> { new GlowaOdcieta { nr = 2 } };
        Assert.Equal(96, GlowyCerbera.PrzerwaBossaT(b, 120));
        // ścięta głowa nie atakuje
        Assert.False(GlowyCerbera.MozeAtakowac(b, GlowyCerbera.PITBULL));
    }

    /// <summary>Walka bez karmienia i bez dłoni: nikt nie rzuca Cerberowi jedzenia, dłoń z otchłani nie wstaje.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(10)]
    public void WalkaBezKarmieniaIDloni(double ziarno)
    {
        var sim = new Sim(ziarno);
        var dlonWstala = false;
        while (sim.ending == null && sim.tick < 250000)
        {
            Krok(sim);
            if (!string.IsNullOrEmpty(sim.lud.dlonDemona?.akcja)) dlonWstala = true;
        }
        wyj.WriteLine($"ziarno {ziarno}: {sim.ending}, karmień {sim.lud.krag?.okupow ?? 0}, dłoń {dlonWstala}, łbów {CerberTarasu.scietych(sim)}");
        // (17.12: walka jest na tarasie — bez wymogu wygranej w tym czasie; pieczęć musi być skruszona, by była walka)
        Assert.True(OfiaraZGlow.pieczecSkruszona(sim) || sim.ending != null);
        Assert.Equal(0, sim.lud.krag?.okupow ?? 0);
        Assert.False(dlonWstala);
    }

    /// <summary>
    /// Głowy ścina się po kolei: pitbull, wilk, doberman — (17.12) na tarasie, co trzecią część z 6000 życia; po trzecim
    /// łbie cielsko kona.
    /// </summary>
    [Fact]
    public void GlowySpadajaPoKolei()
    {
        var sim = new Sim(5);
        for (var i = 0; i < 600; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        var rycerz = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "rycerz");
        p.faza = "goni"; p.od = sim.tick; p.x = TarasKregu.jaskiniaX(sim) + 6; p.g = TarasKregu.GLEB * 0.5;
        Assert.True(CerberTarasu.mozeOberwac(sim));
        var scietePo = new List<int>();
        for (var i = 0; i < 7; i++)
        {
            CerberTarasu.zran(sim, rycerz, 1000);
            scietePo.Add(CerberTarasu.scietych(sim));
        }
        wyj.WriteLine($"łby po kolejnych ranach po 1000: {string.Join(" ", scietePo)}");
        Assert.Equal(new[] { 0, 1, 1, 2, 2, 3, 3 }, scietePo.ToArray());
        Assert.Equal(new double[] { 2, 1, 0 }, p.sciete!.ToArray());
        Assert.Equal("kona", p.faza);
        Assert.False(CerberTarasu.zywy(sim));
    }
}
