using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (12.12) Łąka samouczka: po skończonym kopaniu grabarze sprzątają przodek — urobek, który został przy nim (za mało,
/// żeby nosić go w czasie roboty), ładują do kosza i zanoszą do dołu (Stworzenia.sprzatajPoRobocie). Miejsca jak
/// w lekcjach „Dół na urobek” i „Kopanie”.
/// </summary>
public class LakaTesty
{
    readonly ITestOutputHelper wyj;
    public LakaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    [Fact]
    public void UrobekPoRobocieTrafiaDoDolu()
    {
        var sim = new Sim(20261212, true);
        Assert.True(sim.laka);
        for (int i = 0; i < 300; i++) sim.step();
        var rob = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) == "robotnik").Select(c => c.id).ToList();
        Assert.NotEmpty(rob);
        bool pracuja() => sim.creatures.Any(c => !c.dead && rob.Contains(c.id) && c.polecenie != null);

        // dół na urobek przy obozie, wykopany przez grabarzy (ziemia z samego dołu idzie na wał, nie na kupki)
        var p = Pomieszczenia.probaPlanu(sim, "dol", 57, 13, 53, 13);
        Assert.True(p.ok, p.powod);
        var dol = Pomieszczenia.polozPlan(sim, p);
        Assert.True(Polecenia.wydajNaPomieszczenie(sim, rob, dol).przyjeli > 0);
        for (int t = 0; t < 8000 && (!dol.gotowe || pracuja()); t++) sim.step();
        Assert.True(dol.gotowe, "dół nie został wykopany");
        var wDolePrzed = dol.urobek ?? 0;

        // pas ziemi pod darnią — urobku z niego jest mniej niż „pełny przodek”, więc w czasie roboty nikt go nie nosi
        var kafle = Enumerable.Range(41, 4).Select(x => (double)sim.world.idx(x, 14)).ToList();
        var o = Polecenia.wydajObszar(sim, rob, kafle);
        Assert.True(o.przyjeli > 0 && o.kafli > 0, $"ramka nie przyjęta: {string.Join("; ", o.odmowy)}");
        var t0 = sim.tick;
        for (int t = 0; t < 12000 && pracuja(); t++) sim.step();
        Assert.False(pracuja(), "grabarze nie skończyli roboty");
        foreach (var x in Enumerable.Range(41, 4)) Assert.False(sim.world.solid(x, 14), $"kafel ({x}, 14) nie wykopany");

        var wDole = (dol.urobek ?? 0) - wDolePrzed;
        var przyPrzodku = KopanieZiemi.urobekPrzy(sim, 42, 14, 6);
        var wKoszach = sim.creatures.Where(c => !c.dead && rob.Contains(c.id)).Sum(c => c.kosz ?? 0);
        wyj.WriteLine($"robota: {sim.tick - t0} tików · do dołu: {wDole:0.00} · przy przodku: {przyPrzodku:0.00} · w koszach: {wKoszach:0.00}");
        Assert.True(wDole > 1, $"do dołu trafiło tylko {wDole:0.00} urobku");
        Assert.True(przyPrzodku < 1e-6, $"przy przodku zostało {przyPrzodku:0.00} urobku");
        Assert.True(wKoszach < 1e-6, $"w koszach zostało {wKoszach:0.00} urobku");
    }
}
