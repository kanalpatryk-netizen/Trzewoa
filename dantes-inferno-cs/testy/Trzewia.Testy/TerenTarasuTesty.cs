using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Teren tarasu kręgu (6.12, Symulacja/TerenTarasu.cs — użytkownik: „poruszanie się tam ma być wyzwaniem”): grzęzawiska,
/// rumowiska i pokoty ciał spowalniają lud i Cerbera. Teren zależy tylko od ziarna świata, przy szybach zostaje równy plac,
/// a czas drogi liczony przez wyprawy zgadza się z tym, jak naprawdę idą. Bez zmian kręgu — płasko, jak dawniej.
/// </summary>
public class TerenTarasuTesty
{
    readonly ITestOutputHelper wyj;
    public TerenTarasuTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, zapasy = Zapasy.Wlaczone;
        public WKregu(bool zmianyKregu = true) { Krag.Ustaw(true); ZmianyKregu.Wlaczone = zmianyKregu; Zapasy.Wlaczone = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; Zapasy.Wlaczone = zapasy; Krag.Ustaw(false); }
    }

    [Fact]
    public void TerenZalezyTylkoOdZiarnaAPlacPrzySzybachJestRowny()
    {
        using var _ = new WKregu();
        var a = new Sim(3); var b = new Sim(3);
        var oa = TerenTarasu.odcinki(a); var ob = TerenTarasu.odcinki(b);
        Assert.True(oa.Count >= 6, $"tylko {oa.Count} odcinków terenu");
        Assert.Equal(oa.Select(o => (o.x0, o.x1, o.rodzaj, o.wys)), ob.Select(o => (o.x0, o.x1, o.rodzaj, o.wys)));
        foreach (var o in oa) wyj.WriteLine($"{o.rodzaj,-6} {o.x0,5:F1}..{o.x1,5:F1} wys {o.wys:F2}");
        // wszystkie trzy rodzaje, odcinki się nie nakładają
        Assert.Equal(new[] { "bagno", "ciala", "glazy" }, oa.Select(o => o.rodzaj).Distinct().OrderBy(r => r));
        for (int i = 1; i < oa.Count; i++) Assert.True(oa[i].x0 >= oa[i - 1].x1, $"odcinki {i - 1} i {i} nachodzą na siebie");
        // przy wylotach szybów (światło i lina) — równo: tu lud wychodzi i wraca
        var w = a.world;
        for (var x = w.szybX - 3.0; x <= w.szybWiadraX + 3; x += 0.25)
            Assert.Equal(1.0, TerenTarasu.mnoznik(a, x));
    }

    [Fact]
    public void TerenSpowalniaALudIdzieTakJakPrzewidujaWyprawy()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        var od = TerenTarasu.odcinki(sim);
        var bagno = od.First(o => o.rodzaj == "bagno");
        var x = (bagno.x0 + bagno.x1) / 2;
        Assert.Equal(TerenTarasu.BAGNO_LUD, TerenTarasu.mnoznik(sim, x), 6);
        Assert.Equal(TerenTarasu.BAGNO_CERBER, TerenTarasu.mnoznik(sim, x, true), 6);
        Assert.True(TerenTarasu.zanurzenie(sim, x) > 0.3, "w grzęzawisku nie grzęźnie");
        // droga przez cały taras trwa dłużej niż po prostej, a Cerbera teren hamuje mniej niż lud
        double x0 = 12, x1 = 172, v = 0.05;
        var prosto = (x1 - x0) / v;
        var lud = TerenTarasu.czas(sim, x0, x1, v);
        var cerber = TerenTarasu.czas(sim, x0, x1, v, true);
        wyj.WriteLine($"po prostej {prosto:F0} tików, lud {lud:F0}, Cerber {cerber:F0}");
        Assert.True(lud > prosto * 1.15, $"teren prawie nie spowalnia ({lud:F0} vs {prosto:F0})");
        Assert.True(cerber < lud && cerber > prosto);
        // poCzasie odwraca czas: po przewidzianym czasie jest u celu, w połowie czasu — gdzieś po drodze
        Assert.Equal(x1, TerenTarasu.poCzasie(sim, x0, x1, v, lud), 3);
        Assert.Equal(x0, TerenTarasu.poCzasie(sim, x1, x0, v, lud), 3);
        var polowa = TerenTarasu.poCzasie(sim, x0, x1, v, lud / 2);
        Assert.InRange(polowa, x0 + 1, x1 - 1);
        Assert.Equal(lud / 2, TerenTarasu.czas(sim, x0, polowa, v), 3);
    }

    [Fact]
    public void BezZmianKreguTarasJestPlaski()
    {
        using var _ = new WKregu(zmianyKregu: false);
        var sim = new Sim(1);
        Assert.Empty(TerenTarasu.odcinki(sim));
        Assert.Equal(1.0, TerenTarasu.mnoznik(sim, 40));
        Assert.Equal(100.0 / 0.05, TerenTarasu.czas(sim, 20, 120, 0.05), 6);
    }
}
