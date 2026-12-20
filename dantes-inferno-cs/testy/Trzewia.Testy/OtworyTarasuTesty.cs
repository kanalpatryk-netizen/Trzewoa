using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12) Otwory w posadzce tarasu i drabina drogi wiernych (Symulacja/TarasKregu.cs: otwory, omijaj, przyLinie;
/// BudowaSchodow.pozycjaDrabiny). Użytkownik: „postacie przechodzą nad dziurami (ta od światła i ta od liny), jakby tam
/// było podłoże, w efekcie czego lewitują, to samo dzieje się w kopalni, gdy chcą się dostać do drabiny drogi wiernych”.
/// Lud obchodzi otwory w głębi, na linę wchodzi z boku jej otworu, a drabina stoi po stronie, z której się do szybu wchodzi.
/// </summary>
public class OtworyTarasuTesty
{
    readonly ITestOutputHelper wyj;
    public OtworyTarasuTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    /// <summary>Sim po 10 s, Cerber śpi w jaskini (bez łowów), grabarz stoi na tarasie w (x, g) z rozkazem „taras”.</summary>
    static (Sim sim, Creature c) NaTarasie(Func<Sim, double> x, double g)
    {
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        p.faza = "jaskinia"; p.od = sim.tick; p.polowanieDo = sim.tick + 1e6; p.czujnosc = 0;
        var c = sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == "robotnik");
        Polecenia.przerwij(sim, c);
        c.poTrupa = null; c.taras = "chodzi"; c.hunger = 0;
        TarasKregu.postaw(sim, c, x(sim), g);
        c.polecenie = new Polecenie { typ = "taras", x = c.x, y = World.SURFACE_Y - 1, g = c.gl, od = sim.tick, na = true };
        return (sim, c);
    }

    /// <summary>Każe iść do (x, g) i prowadzi, póki nie dojdzie — co tik sprawdza, że stopy nie stoją nad otworem.</summary>
    (double gMax, double tikow) Prowadz(Sim sim, Creature c, double x, double g, int najwyzej = 4000)
    {
        c.polecenie = new Polecenie { typ = "taras", x = x, y = World.SURFACE_Y - 1, g = g, od = sim.tick, na = false };
        double gMax = 0, start = sim.tick;
        for (int i = 0; i < najwyzej && c.polecenie?.na != true; i++)
        {
            sim.step();
            Assert.Equal("chodzi", c.taras);
            var gl = c.gl ?? 0;
            gMax = Math.Max(gMax, gl);
            Assert.False(TarasKregu.nadOtworem(sim, c.x, gl, TarasKregu.PRZY_OTWORZE - 0.02),
                $"tik {sim.tick}: stopy nad otworem w x={c.x:F2}, g={gl:F2}");
        }
        Assert.True(c.polecenie?.na == true, $"nie doszedł do ({x:F1}, {g:F1}) — stoi w x={c.x:F2}, g={c.gl:F2}");
        return (gMax, sim.tick - start);
    }

    [Fact]
    public void OtworySzybuSwiatlaILinyLezaPrzyPrzednimSkraju()
    {
        var sim = new Sim(3);
        var otw = TarasKregu.otwory(sim);
        var w = sim.world;
        Assert.Equal(2, otw.Length);
        var swiatlo = otw.Single(o => !o.lina);
        var lina = otw.Single(o => o.lina);
        wyj.WriteLine($"światło {swiatlo.x0}..{swiatlo.x1} (g do {swiatlo.g1}), lina {lina.x0}..{lina.x1} (g do {lina.g1}), wyjście z liny {TarasKregu.wyjscieX(sim)}");
        Assert.InRange(w.szybX + 0.5, swiatlo.x0, swiatlo.x1);
        Assert.InRange(TarasKregu.wyjscieX(sim), lina.x0, lina.x1);
        Assert.True(TarasKregu.nadOtworem(sim, w.szybX + 0.5, 0.3));
        Assert.True(TarasKregu.nadOtworem(sim, TarasKregu.wyjscieX(sim), 0.3));
        // w głębi tarasu posadzka już cała
        Assert.False(TarasKregu.nadOtworem(sim, w.szybX + 0.5, swiatlo.g1 + 0.5));
        Assert.False(TarasKregu.nadOtworem(sim, TarasKregu.wyjscieX(sim), lina.g1 + 0.5));
    }

    [Fact]
    public void PostacObchodziObaOtworyZaNimiIDochodzi()
    {
        var (sim, c) = NaTarasie(s => TarasKregu.otwory(s).Max(o => o.x1) + 3, 0.3);
        var otw = TarasKregu.otwory(sim);
        var cel = otw.Min(o => o.x0) - 3;
        var (gMax, tikow) = Prowadz(sim, c, cel, 0.3);
        wyj.WriteLine($"w lewo: najgłębiej g={gMax:F2}, {tikow / 120:F1} s");
        Assert.True(gMax >= otw.Max(o => o.g1) + TarasKregu.PRZY_OTWORZE, "nie obszedł otworu za nim");
        Assert.InRange(c.x, cel - 0.05, cel + 0.05);
        // i z powrotem, wzdłuż samego skraju
        (gMax, tikow) = Prowadz(sim, c, otw.Max(o => o.x1) + 3, 0.05);
        wyj.WriteLine($"w prawo: najgłębiej g={gMax:F2}, {tikow / 120:F1} s");
    }

    /// <summary>
    /// Wyprawa po trupa idzie skrajem (Zapasy.etapSkrajem) — za otworem szybu światła skraj biegnie w głębi, więc grabarz
    /// dochodzi do trupa po drugiej stronie otworu i wraca z nim do liny (20.12: dawniej, gdy skraj prowadził nad otworem,
    /// stawał przy jego krawędzi na zawsze i lud umierał z głodu).
    /// </summary>
    [Fact]
    public void GrabarzPoTrupaZaOtworemSwiatlaDochodziIWraca()
    {
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        p.faza = "jaskinia"; p.od = sim.tick; p.polowanieDo = sim.tick + 1e6; p.czujnosc = 0;
        var swiatlo = TarasKregu.otwory(sim).Single(o => !o.lina);
        var trup = new TrupPotepionego { id = 9001, x = swiatlo.x0 - 7, g = 1.2, zwrot = 1, porcje = 4, od = sim.tick, zabite = sim.tick, lezyOd = sim.tick, @do = sim.tick + 1e6 };
        p.trupy.Add(trup);
        var c = sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == "robotnik");
        Polecenia.przerwij(sim, c);
        c.taras = null; c.hunger = 0;
        var (ex, eg) = TarasKregu.przyLinie(sim, trup.x);
        TarasKregu.postaw(sim, c, ex, eg);
        c.trupCel = trup.id; c.poTrupa = "idzie"; c.poTrupaOd = sim.tick;
        double? wziety = null, naDole = null;
        double gMax = 0;
        for (int i = 0; i < 6000 && naDole == null; i++)
        {
            sim.step();
            c.hunger = 0;
            if (c.gl is double g)
            {
                gMax = Math.Max(gMax, g);
                Assert.False(TarasKregu.nadOtworem(sim, c.x, g, TarasKregu.PRZY_OTWORZE - 0.02), $"tik {sim.tick}: stopy nad otworem w x={c.x:F2}, g={g:F2}");
            }
            if (wziety == null && c.niesieTrup > 0) wziety = sim.tick;
            if (wziety != null && c.poTrupa == null) naDole = sim.tick;
        }
        wyj.WriteLine($"wziął trupa po {(wziety - 1200) / 120:F1} s, w krypcie po {(naDole - 1200) / 120:F1} s, najgłębiej g={gMax:F2}; zamiar: {c.zamiar}");
        Assert.NotNull(wziety);
        Assert.NotNull(naDole);
        Assert.True(gMax >= swiatlo.g1 + TarasKregu.PRZY_OTWORZE, "nie obszedł otworu za nim");
    }

    [Fact]
    public void CelNadOtworemPrzesuwaSieNaJegoKrawedz()
    {
        var (sim, c) = NaTarasie(s => TarasKregu.otwory(s).Max(o => o.x1) + 3, 0.3);
        var swiatlo = TarasKregu.otwory(sim).Single(o => !o.lina);
        Prowadz(sim, c, (swiatlo.x0 + swiatlo.x1) / 2, 0.4);
        var g = c.gl ?? 0;
        wyj.WriteLine($"stanął w x={c.x:F2}, g={g:F2} (otwór {swiatlo.x0}..{swiatlo.x1}, g do {swiatlo.g1})");
        // przy krawędzi, nie nad otworem
        var odKrawedzi = Math.Max(Math.Max(swiatlo.x0 - c.x, c.x - swiatlo.x1), g - swiatlo.g1);
        Assert.InRange(odKrawedzi, TarasKregu.PRZY_OTWORZE, TarasKregu.PRZY_OTWORZE + 0.2);
    }

    [Fact]
    public void NaLineWchodziSieZBokuJejOtworu()
    {
        var sim = new Sim(3);
        var lina = TarasKregu.otwory(sim).Single(o => o.lina);
        var sx = TarasKregu.wyjscieX(sim);
        foreach (var odX in new[] { sx - 20, sx + 20 })
        {
            var (x, g) = TarasKregu.przyLinie(sim, odX);
            wyj.WriteLine($"od x={odX}: przy linie w x={x:F2}, g={g:F2}");
            Assert.False(TarasKregu.nadOtworem(sim, x, g, TarasKregu.PRZY_OTWORZE - 0.02));
            // tuż przy krawędzi, po stronie, z której się przyszło
            Assert.True(odX < sx ? x < lina.x0 : x > lina.x1);
            Assert.InRange(Math.Min(Math.Abs(x - lina.x0), Math.Abs(x - lina.x1)), TarasKregu.PRZY_OTWORZE, 0.5);
        }
    }

    [Fact]
    public void DrabinaDrogiWiernychStoiPoStronieWejscia()
    {
        var odcinkow = 0;
        foreach (var ziarno in new[] { 1, 2, 3, 4, 5, 6 })
        {
            var sim = new Sim(ziarno);
            var w = sim.world;
            for (var n = 0; n < w.odcinkiDrogi.Count; n++)
            {
                var o = w.odcinkiDrogi[n];
                var sp = BudowaSchodow.spirala(sim, o);
                var (x, glebia) = BudowaSchodow.pozycjaDrabiny(sp);
                // krawędź posadzki, z której się schodzi do szybu
                var krawedz = sp.strona > 0 ? o.x1 + 1 : o.x0;
                wyj.WriteLine($"ziarno {ziarno}, odcinek {n}: szyb {o.x0}..{o.x1}, wejście z {(sp.strona > 0 ? "prawej" : "lewej")}, drabina x={x:F2} (głębia {glebia:F2}), krawędź {krawedz}");
                Assert.Equal(sp.strona, Math.Sign(x - sp.c));
                Assert.InRange(Math.Abs(x - krawedz), 0, 1);
                odcinkow++;
            }
        }
        Assert.True(odcinkow > 0, "żaden świat nie ma drogi wiernych");
    }
}
