using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Rozkazy kliknięciem w cel (Symulacja/TarasKregu.cs): grabarz na żywego potępionego — zabija go i znosi trupa
/// do krypty; grabarz po trupa leżącego na tarasie; rycerz na Cerbera — bije go; grabarz bez rozkazu Cerbera nie bije
/// (decyzja użytkownika: „Trzymają się z dala”), a z rozkazem — bije.
/// </summary>
public class RozkazyNaCelTesty
{
    readonly ITestOutputHelper wyj;
    public RozkazyNaCelTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    /// <summary>Sim po 10 s, Cerber śpi w jaskini (bez łowów), postać o roli `rola` stoi na tarasie w (x, g).</summary>
    static (Sim sim, Creature c, PowierzchniaKregu p) NaTarasie(string rola, Func<Sim, double> x, double g)
    {
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        p.faza = "jaskinia"; p.od = sim.tick; p.polowanieDo = sim.tick + 1e6; p.czujnosc = 0;
        var c = sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == rola);
        Polecenia.przerwij(sim, c);
        c.poTrupa = null; c.taras = "chodzi"; c.hunger = 0;
        TarasKregu.postaw(sim, c, x(sim), g);
        c.polecenie = new Polecenie { typ = "taras", x = c.x, y = World.SURFACE_Y - 1, g = c.gl, od = sim.tick, na = true };
        return (sim, c, p);
    }

    /// <summary>Cerber wyszedł z jaskini i goni kogoś innego tuż obok postaci (walka trwa).</summary>
    static void CerberObok(Sim sim, PowierzchniaKregu p, Creature c)
    {
        p.faza = "goni"; p.od = sim.tick; p.x = c.x + CerberTarasu.CIALO_X + 0.5; p.g = c.gl ?? 0; p.czujnosc = 1;
        p.ofiara = sim.creatures.First(q => !q.dead && q != c && Lud.rolaPostaci(q) != null).id;
    }

    [Fact]
    public void GrabarzZabijaPotepionegoIZnosiGoDoKrypty()
    {
        var (sim, c, p) = NaTarasie("robotnik", s => TarasKregu.wyjscieX(s) - 4, 1);
        double px = TarasKregu.wyjscieX(sim) - 10, pg = 3, pid = 100007;
        var r = TarasKregu.wydajNaPotepionego(sim, new List<double> { c.id }, pid, px, pg);
        Assert.Equal(1, r.przyjeli);
        Assert.Equal((px, pg), TarasKregu.celZabicia(sim, pid));
        double? zabityTik = null, niesieTik = null, naDoleTik = null;
        for (int i = 0; i < 9000 && naDoleTik == null; i++)
        {
            sim.step();
            if (zabityTik == null && TarasKregu.zabity(sim, pid)) zabityTik = sim.tick;
            if (niesieTik == null && c.niesieTrup > 0) niesieTik = sim.tick;
            if (niesieTik != null && c.taras == null) naDoleTik = sim.tick;
        }
        wyj.WriteLine($"zabity po {(zabityTik - 1200) / 120:F1} s, niesie od {(niesieTik - 1200) / 120:F1} s, w krypcie po {(naDoleTik - 1200) / 120:F1} s; zamiar: {c.zamiar}");
        Assert.NotNull(zabityTik);
        Assert.NotNull(niesieTik);
        Assert.NotNull(naDoleTik);
        Assert.True(c.niesieTrup > 0 || c.rzeznia != null, "zgubił trupa po zejściu");
        Assert.Null(TarasKregu.celZabicia(sim, pid));
        // zabity już nie wraca, drugi rozkaz na niego — odmowa
        Assert.Equal(0, TarasKregu.wydajNaPotepionego(sim, new List<double> { c.id }, pid, px, pg).przyjeli);
    }

    [Fact]
    public void GrabarzBierzeTrupaLezacegoNaTarasie()
    {
        var (sim, c, p) = NaTarasie("robotnik", s => TarasKregu.wyjscieX(s) - 4, 1);
        var t = new TrupPotepionego { id = ++p.nr, k = 1, x = TarasKregu.wyjscieX(sim) - 12, g = 4, zwrot = 1, porcje = Mieso.Z_CZLOWIEKA, od = sim.tick, zabite = sim.tick, lezyOd = sim.tick, @do = sim.tick + Zapasy.TRUP_LEZY };
        p.trupy.Add(t);
        Assert.Equal(1, TarasKregu.wydajPoTrupa(sim, new List<double> { c.id }, t.id).przyjeli);
        for (int i = 0; i < 6000 && c.niesieTrup == null; i++) sim.step();
        Assert.Equal(Mieso.Z_CZLOWIEKA, c.niesieTrup ?? 0, 3);
        Assert.DoesNotContain(t, p.trupy);
        Assert.Equal("zejdz", c.polecenie?.typ);
    }

    [Fact]
    public void PoLudziZTarasuChodzaTylkoGrabarze()
    {
        var (sim, c, _) = NaTarasie("rycerz", s => TarasKregu.wyjscieX(s) - 4, 1);
        var r = TarasKregu.wydajNaPotepionego(sim, new List<double> { c.id }, 100003, c.x - 5, 2);
        Assert.Equal(0, r.przyjeli);
        Assert.Single(r.odmowy);
    }

    [Theory]
    [InlineData("robotnik", false)]
    [InlineData("robotnik", true)]
    [InlineData("rycerz", true)]
    public void CerberaBijeTylkoTenKogoWyslano(string rola, bool rozkaz)
    {
        var (sim, c, p) = NaTarasie(rola, s => TarasKregu.jaskiniaX(s) + 14, 3);
        CerberObok(sim, p, c);
        if (rozkaz) Assert.Equal(1, TarasKregu.wydajNaCerbera(sim, new List<double> { c.id }).przyjeli);
        var bil = false;
        for (int i = 0; i < 900 && !c.dead; i++)
        {
            sim.step();
            if (p.ktoCial == c.id) bil = true;
            // Cerber zostaje przy nim (testujemy ciosy, nie pościg)
            if (p.faza != "goni" && p.faza != "zre" && p.faza != "odstraszony") { p.faza = "goni"; p.od = sim.tick; }
        }
        wyj.WriteLine($"{rola}, rozkaz {rozkaz}: bił {bil}, życie Cerbera {CerberTarasu.zycie(p):F0}, zamiar: {c.zamiar}");
        Assert.Equal(rozkaz, bil);
    }
}
