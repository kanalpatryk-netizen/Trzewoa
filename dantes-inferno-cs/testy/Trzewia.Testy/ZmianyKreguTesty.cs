using Trzewia.Nastawy;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Zmiany Kręgu po porcie (Symulacja/ZmianyKregu.cs, prośby użytkownika z 20.11): bez Cieni Żarłoków, ruchy wieloetapowe
/// jako jedno obrażenie, naprawy błędów (krata lochu w walce, rycerz poza kreską drogi, mnisi z księgą, kurier z jedzeniem,
/// zasypana droga bez grabarzy) — na ziarnach, na których te błędy kończyły partię przegraną albo bez końca.
/// </summary>
public class ZmianyKreguTesty
{
    readonly ITestOutputHelper wyj;
    public ZmianyKreguTesty(ITestOutputHelper wyj) { this.wyj = wyj; }


    static void Krok(Sim sim)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
    }

    /// <summary>(17.12) Bez Cieni Żarłoków — a Cerber nie jest już stworzeniem w trzewiach, tylko żyje na tarasie (CerberTarasu).</summary>
    [Fact]
    public void BezCieniTylkoCerberNaTarasie()
    {
        var sim = new Sim(3);
        var widziani = new HashSet<double>();
        var bossBył = false;
        while (sim.ending == null && sim.tick < 200000)
        {
            Krok(sim);
            if (sim.tick % 30 != 0) continue;
            foreach (var c in sim.creatures)
            {
                if (c.dead || c.straznik != true) continue;
                if (c.boss == null) widziani.Add(c.id); else bossBył = true;
            }
        }
        wyj.WriteLine($"{sim.ending} po {sim.tick / 7200.0:F1} min; Cerber ściął się {CerberTarasu.scietych(sim)} razy");
        Assert.Empty(widziani);
        Assert.False(bossBył, "Cerber wyszedł z pieczęci jako stworzenie — od 17.12 żyje tylko na tarasie");
        Assert.True(OfiaraZGlow.pieczecSkruszona(sim) || sim.ending != null);
    }

    /// <summary>
    /// Rytm ruchów wieloetapowych: obrażenie na ostatnim etapie. (Do 17.12 test sprawdzał też ruchy rycerza w walce
    /// z Cerberem przy pieczęci — tej walki już nie ma, walka jest na tarasie: WalkaNaTarasieTesty.)
    /// </summary>
    [Fact]
    public void RuchyWieloetapoweJednoObrazenieNaOstatnim()
    {
        // Cerber: rytm liczy się do ostatniego ugryzienia (dwie paszcze — 118. tik, łapa na piersi — 150.)
        Assert.Equal(118, Walka.tikTrafieniaBossa(NastawyWalka.RUCHY_BOSSA["podwojnyZamach"]));
        Assert.Equal(150, Walka.tikTrafieniaBossa(NastawyWalka.RUCHY_BOSSA["przygniecenie"]));
        Assert.Equal(70, Walka.tikTrafieniaBossa(NastawyWalka.RUCHY_BOSSA["zGory"]));
    }

    /// <summary>
    /// Ziarna, na których przed naprawami partia była przegrana albo nie kończyła się wcale: 12 (rycerz za kratą lochu),
    /// 56 (rycerz w bocznej komorze szybu), 47 (kurier z jedzeniem zawracał — rycerz umierał z głodu). (17.12: walka jest
    /// teraz na tarasie i trwa długo — test sprawdza drogę do niej: pieczęć skruszona, rycerz żyje.)
    /// </summary>
    [Theory]
    [InlineData(12)]
    [InlineData(56)]
    [InlineData(47)]
    public void NaprawioneZiarnaDochodzaDoPieczeci(double ziarno)
    {
        var sim = new Sim(ziarno);
        while (sim.ending == null && sim.tick < 250000 && !OfiaraZGlow.pieczecSkruszona(sim)) Krok(sim);
        wyj.WriteLine($"ziarno {ziarno}: {sim.ending} — pieczęć skruszona po {sim.tick / 7200.0:F1} min");
        Assert.True(OfiaraZGlow.pieczecSkruszona(sim), $"pieczęć cała po {sim.tick / 7200.0:F1} min ({sim.ending})");
        Assert.Contains(sim.creatures, c => !c.dead && Lud.rolaPostaci(c) == "rycerz");
    }
}
