using Trzewia.Symulacja;

namespace Trzewia.Testy;

/// <summary>
/// (17.12) Drzewo ulepszeń zamiast ekwipunku (Symulacja/DrzewoUlepszen.cs): trzy gałęzie po osiem węzłów, każda płaci
/// swoim zasobem (obrażenia — krew, chód — jedzenie z worów i wiader, kopanie — żelazo), węzły kupuje się po kolei,
/// skutek działa na całą szóstkę, a bez kupionych węzłów mnożniki są dokładnie 1.
/// </summary>
public class DrzewoUlepszenTesty
{
    [Fact]
    public void TrzyGaleziePoOsiemWezlowKazdaSwoimZasobem()
    {
        Assert.Equal(3, DrzewoUlepszen.GALEZIE.Length);
        Assert.All(DrzewoUlepszen.GALEZIE, g => Assert.Equal(8, g.wezly.Length));
        Assert.Equal("krew", DrzewoUlepszen.galaz("obrazenia")!.zasob);
        Assert.Equal("jedzenie", DrzewoUlepszen.galaz("chod")!.zasob);
        Assert.Equal("zelazo", DrzewoUlepszen.galaz("kopanie")!.zasob);
        // ceny rosną
        foreach (var g in DrzewoUlepszen.GALEZIE)
            for (int i = 1; i < g.wezly.Length; i++) Assert.True(g.wezly[i].koszt >= g.wezly[i - 1].koszt, $"{g.id}: węzeł {i + 1} tańszy niż {i}");
    }

    [Fact]
    public void BezKupionychMnoznikiSaJedynkami()
    {
        var sim = new Sim(1);
        foreach (var g in DrzewoUlepszen.GALEZIE) Assert.Equal(1, DrzewoUlepszen.mnoznik(sim, g.id));
        Assert.Null(sim.lud.ulepszenia);
    }

    [Fact]
    public void ObrazeniaKupujeSieKrwiaIDzialajaNaCalaSzostke()
    {
        var sim = new Sim(1);
        for (int i = 0; i < 300; i++) sim.step();
        var lud = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();
        Assert.NotEmpty(lud);
        var przed = lud.ToDictionary(c => c.id, c => Lud.mnoznik(sim, c, "sila"));
        sim.krew = 100;
        Assert.Null(DrzewoUlepszen.kup(sim, "obrazenia"));
        Assert.Equal(100 - DrzewoUlepszen.galaz("obrazenia")!.wezly[0].koszt, sim.krew);
        Assert.Equal(1, DrzewoUlepszen.poziom(sim, "obrazenia"));
        foreach (var c in lud) Assert.Equal(przed[c.id] * 1.12, Lud.mnoznik(sim, c, "sila"), 9);
    }

    [Fact]
    public void BezZasobuNieKupuje()
    {
        var sim = new Sim(1);
        sim.zelazo = 0;
        var powod = DrzewoUlepszen.kup(sim, "kopanie");
        Assert.NotNull(powod);
        Assert.Contains("żelaza", powod);
        Assert.Equal(0, DrzewoUlepszen.poziom(sim, "kopanie"));
        sim.zelazo = 1;
        Assert.Null(DrzewoUlepszen.kup(sim, "kopanie"));
        Assert.Equal(0, sim.zelazo);
        Assert.Equal(1.1, DrzewoUlepszen.kopanie(sim), 9);
    }

    [Fact]
    public void ChodPlaciSieJedzeniemZWorowIWiader()
    {
        var sim = new Sim(1);
        for (int i = 0; i < 300; i++) sim.step();
        var jest = DrzewoUlepszen.jedzenia(sim);
        Assert.True(jest > 10, $"w worach tylko {jest} porcji");
        Assert.Null(DrzewoUlepszen.kup(sim, "chod"));
        Assert.Equal(jest - DrzewoUlepszen.galaz("chod")!.wezly[0].koszt, DrzewoUlepszen.jedzenia(sim), 9);
        Assert.Equal(1.05, DrzewoUlepszen.chod(sim), 9);
    }

    [Fact]
    public void GalazKonczySiePoOsmiuWezlachIPrzetrwaZapis()
    {
        var sim = new Sim(1);
        sim.zelazo = 1000;
        for (int i = 0; i < 8; i++) Assert.Null(DrzewoUlepszen.kup(sim, "kopanie"));
        Assert.Equal("gałąź rozwinięta do końca", DrzewoUlepszen.kup(sim, "kopanie"));
        Assert.Equal(1.8, DrzewoUlepszen.kopanie(sim), 9);
        var json = Zapis.serialize(sim);
        var wczytana = Zapis.restore(json)!;
        Assert.Equal(8, DrzewoUlepszen.poziom(wczytana, "kopanie"));
    }
}
