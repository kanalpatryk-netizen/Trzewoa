using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Racje i mózg w księdze (7.12, Symulacja/Racje.cs, Rysunek/Interfejs/Mozg.cs i OknoRacji.cs, docs/racje.md —
/// użytkownik: „dodaj system racji, daj go gdzieś w księdze, racje od najmniejszych do największych 0,25 0,50 1 (normalne)
/// 1,25 1,50, 2. Oraz dodaj do księgi też jakiś rysunek, najlepiej mózg, który będzie się stawał coraz bardziej zepsuty,
/// im gorszy jest stan psychiczny”).
/// </summary>
public class RacjeTesty
{
    readonly ITestOutputHelper wyj;
    public RacjeTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, wzor = WalkaWzor.Wlaczony, zapasy = Zapasy.Wlaczone, obled = Obled.Wlaczony;
        public WKregu() { Krag.Ustaw(true); ZmianyKregu.Wlaczone = true; WalkaWzor.Wlaczony = true; Zapasy.Wlaczone = true; Obled.Wlaczony = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; WalkaWzor.Wlaczony = wzor; Zapasy.Wlaczone = zapasy; Obled.Wlaczony = obled; Krag.Ustaw(false); }
    }

    static List<Creature> lud(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();

    static Sim nowa(double ziarno = 1)
    {
        var sim = new Sim(ziarno);
        for (int i = 0; i < 600; i++) sim.step();
        return sim;
    }

    [Fact]
    public void SzescRacjiOdNajmniejszejINapisyJakWProsbie()
    {
        Assert.Equal(new[] { 0.25, 0.5, 1, 1.25, 1.5, 2 }, Racje.POZIOMY);
        Assert.Equal(new[] { "0,25", "0,50", "1", "1,25", "1,50", "2" }, Racje.POZIOMY.Select(Racje.napis));
        Assert.Equal("2 porcje na kęs", Racje.naKes(2));
        Assert.Equal("porcja na kęs", Racje.naKes(1));
        Assert.Equal("0,25 porcji na kęs", Racje.naKes(0.25));
        Assert.Equal("zwykła", Racje.nazwa(1));
        // skutki rosną z racją: praca i leczenie w górę, obłęd w dół; racja 1 — bez zmian
        for (int i = 1; i < Racje.POZIOMY.Length; i++)
        {
            var a = Racje.skutki(Racje.POZIOMY[i - 1]); var b = Racje.skutki(Racje.POZIOMY[i]);
            Assert.True(b.praca > a.praca && b.leczenie > a.leczenie && b.obled < a.obled);
            Assert.True(Racje.zuzycie(Racje.POZIOMY[i]) > Racje.zuzycie(Racje.POZIOMY[i - 1]));
        }
        Assert.Equal((1.0, 1.0, 1.0), Racje.skutki(1));
        Assert.Equal(0.5, Racje.zuzycie(0.25), 9);
        Assert.Equal(Math.Sqrt(2), Racje.zuzycie(2), 9);
        Assert.Contains("obłęd ×2,5", Racje.opisSkutkow(0.25));
    }

    [Fact]
    public void PozaKregiemZeZmianamiRacjiNieMa()
    {
        var sim = nowa();
        Assert.False(Racje.Aktywne(sim));
        Assert.Null(Racje.ustaw(sim, 0.5));
        Assert.Equal(1, Racje.racja(sim));
        Assert.Null(sim.lud.racja);
    }

    [Fact]
    public void UstawienieRacjiZapisujeSieWKroniceIWZapisie()
    {
        using var _ = new WKregu();
        var sim = nowa();
        Assert.True(Racje.Aktywne(sim));
        Assert.Equal(1, Racje.racja(sim));
        Assert.Null(Racje.ustaw(sim, 1));          // ta sama — nic
        Assert.Null(Racje.ustaw(sim, 0.7));        // spoza listy — nic
        var t = Racje.ustaw(sim, 0.25);
        Assert.NotNull(t);
        Assert.Contains("głodowa", t);
        Assert.Equal(0.25, sim.lud.racja);
        Assert.Equal(0.5, Racje.obok(sim, 1));
        Assert.Null(Racje.obok(sim, -1));
        var r = Zapis.restore(Zapis.serialize(sim))!;
        Assert.Equal(0.25, Racje.racja(r));
        // racja 1 to brak pola — zapis jak dawniej
        Assert.NotNull(Racje.ustaw(sim, 1));
        Assert.Null(sim.lud.racja);
        Assert.Contains(sim.chronicle, w => w.key == "racje");
    }

    [Fact]
    public void KesRacjiSyciJakPierwiastekZwyklej()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var zwykly = Racje.syci(sim, 1, false);
        Assert.Equal(Mieso.posilek(false), zwykly);
        Racje.ustaw(sim, 0.25);
        Assert.Equal(0.25, Racje.kes(sim));
        // ćwierć porcji syci jak pół zwykłej — porcja zjedzona przy głodowej racji syci dwa razy tyle
        Assert.Equal(zwykly * 0.5, Racje.syci(sim, 0.25, false), 9);
        Assert.Equal(Mieso.posilek(true) * 0.5, Racje.syci(sim, 0.25, true), 9);
        Racje.ustaw(sim, 2);
        Assert.Equal(zwykly * Math.Sqrt(2), Racje.syci(sim, 2, false), 9);
    }

    [Fact]
    public void SkutkiRacjiNaSileLeczenieIObled()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var szybko = Lud.mnoznik(sim, g, "szybkosc"); var sila = Lud.mnoznik(sim, g, "sila");
        Racje.ustaw(sim, 0.25);
        Assert.Equal(szybko * 0.8, Lud.mnoznik(sim, g, "szybkosc"), 9);
        Assert.Equal(sila * 0.8, Lud.mnoznik(sim, g, "sila"), 9);
        Assert.Equal(0.3, Racje.leczenie(sim), 9);
        // każdy przyrost obłędu ×2,5 przy głodowej racji (wstrząs z panelu dewelopera — bez mnożnika)
        g.obled = null;
        Obled.ZjadlTrupa(sim, g, 1);
        Assert.Equal(Obled.ZA_PORCJE_TRUPA * 2.5, Obled.Poziom(g), 9);
        g.obled = null;
        Obled.Wstrzas(sim, g, 0.1);
        Assert.Equal(0.1, Obled.Poziom(g), 9);
        Racje.ustaw(sim, 2);
        g.obled = null;
        Obled.ZjadlTrupa(sim, g, 1);
        Assert.Equal(Obled.ZA_PORCJE_TRUPA * 0.5, Obled.Poziom(g), 9);
        Assert.Equal(szybko * 1.1, Lud.mnoznik(sim, g, "szybkosc"), 9);
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa.Contains("racja"));
    }

    /// <summary>Ten sam świat przez trzy minuty: przy głodowej racji zjadają wyraźnie mniej porcji niż przy zwykłej, przy podwójnej — więcej.</summary>
    [Fact]
    public void MniejszaRacjaOszczedzaJedzenie()
    {
        using var _ = new WKregu();
        double zjedli(double r)
        {
            var sim = nowa(3);
            Racje.ustaw(sim, r);
            var przed = Tobolki.wWorach(sim);
            for (int i = 0; i < 3 * 7200; i++) sim.step();
            var po = Tobolki.wWorach(sim);
            wyj.WriteLine($"racja {Racje.napis(r)}: zjedli {przed - po:F2} porcji, posiłków {sim.meals}, żywych {lud(sim).Count}");
            return przed - po;
        }
        double z1 = zjedli(1), zMalo = zjedli(0.25), zDuzo = zjedli(2);
        Assert.True(z1 > 0);
        Assert.True(zMalo < z1 * 0.8, $"głodowa {zMalo} vs zwykła {z1}");
        Assert.True(zDuzo > z1 * 1.1, $"podwójna {zDuzo} vs zwykła {z1}");
    }

    [Fact]
    public void MozgMaStanySlowemOdSpokojnegoDoRozpadu()
    {
        Assert.Equal("spokojny", Mozg.stan(0));
        Assert.Equal("zmącony", Mozg.stan(0.2));
        Assert.Equal("niespokojny", Mozg.stan(0.4));
        Assert.Equal("obłąkany", Mozg.stan(0.7));
        Assert.Equal("w rozpadzie", Mozg.stan(0.95));
    }
}
