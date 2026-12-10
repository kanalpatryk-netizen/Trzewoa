using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;
using static Trzewia.Nastawy.NastawyLud;

namespace Trzewia.Testy;

/// <summary>
/// Mięso, rzeźnia i małe zapasy (6.12, Symulacja/Mieso.cs i Tobolki.cs, docs/zapasy-i-trupy.md — użytkownik: „jeden
/// człowiek ma dawać 16 pożywienia”, „po przygotowaniu człowieka do zjedzenia w workach ma się pojawiać mięso, które syci
/// bardziej”, „pełna animacja tego, jak bierze się go na dół, kładzie na ziemi i przyrządza”, „kółko, które nakazuje zdobyć
/// mięso”, „obłęd ma następować dużo wolniej”, „okno wyboru wg procentów (5% 15% 20% 30% 40%)… może wziąć gdziekolwiek
/// i upuścić gdziekolwiek”).
/// </summary>
public class MiesoTesty
{
    readonly ITestOutputHelper wyj;
    public MiesoTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, wzor = WalkaWzor.Wlaczony, zapasy = Zapasy.Wlaczone, obled = Obled.Wlaczony;
        public WKregu() { Krag.Ustaw(true); ZmianyKregu.Wlaczone = true; WalkaWzor.Wlaczony = true; Zapasy.Wlaczone = true; Obled.Wlaczony = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; WalkaWzor.Wlaczony = wzor; Zapasy.Wlaczone = zapasy; Obled.Wlaczony = obled; Krag.Ustaw(false); }
    }

    static List<Creature> lud(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();

    /// <summary>Krok bez głodu (nikt nie je — liczy się tylko to, co sprawdzamy).</summary>
    static void sytyKrok(Sim sim)
    {
        foreach (var c in lud(sim)) c.hunger = 0;
        sim.step();
    }

    static Sim nowa(double ziarno = 1)
    {
        var sim = new Sim(ziarno);
        for (int i = 0; i < 600; i++) sim.step();
        return sim;
    }

    [Fact]
    public void ZCzlowiekaSzesnasciePorcjiMiesaKtoreSyciBardziej()
    {
        Assert.Equal(16, Mieso.Z_CZLOWIEKA);
        Assert.Equal(16, Zapasy.porcjiTrupa(0));
        Assert.Equal(16, Zapasy.porcjiTrupa(4));
        Assert.Equal(0, Zapasy.porcjiTrupa(2));
        Assert.True(Mieso.posilek(true) > Mieso.posilek(false) * 1.4);
        Assert.Equal(LUD.posilek, Mieso.posilek(false));
    }

    [Fact]
    public void ZPojemnikaNajpierwJablkaPotemMieso()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var (mx, my) = Mieso.miejsceRzezni(sim);
        var wd = Wiadro.dodajZapas(sim, mx, my, "worek", 5);
        wd.mieso = 3;
        Assert.Equal(2, Mieso.jablekW(wd));
        Assert.Equal(3, Mieso.miesaW(wd));
        var sp = Wiadro.zrodlaJedzenia(sim).First(m => m.id == wd.id);
        Assert.Equal(1, sp.wez(1));
        Assert.Equal(0, sp.wzietoMiesa);
        Assert.Equal(2, sp.wez(2));
        Assert.Equal(1, sp.wzietoMiesa);
        Assert.Equal(2, wd.porcje);
        Assert.Equal(2, Mieso.miesaW(wd));
        sp.odlozMieso!(1);
        Assert.Equal(3, Mieso.miesaW(wd));
        Assert.Equal(0, Mieso.jablekW(wd));
    }

    [Fact]
    public void TrupKladzieSieWRzezniCwiartujeIMiesoIdzieDoWorka()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var jablekPrzed = Mieso.jablek(sim);
        var miesaPrzed = Mieso.miesa(sim);
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var (mx, my) = Mieso.miejsceRzezni(sim);
        g.x = mx + 0.5; g.y = my; g.droga = null; g.polecenie = null;
        g.niesieTrup = Mieso.Z_CZLOWIEKA; g.trupWariant = 0;
        Mieso.zacznijKlasc(sim, g);
        Assert.Equal("kladzie", g.rzeznia);
        // kładzie trupa: chwilę trwa, trup wciąż na plecach
        for (int i = 0; i < Mieso.T_KLADZIE / 2; i++) sytyKrok(sim);
        Assert.NotNull(g.niesieTrup);
        Assert.Empty(Mieso.trupyWKrypcie(sim));
        for (int i = 0; i < Mieso.T_KLADZIE; i++) sytyKrok(sim);
        Assert.Null(g.niesieTrup);
        var t = Assert.Single(Mieso.trupyWKrypcie(sim));
        Assert.Equal(Mieso.Z_CZLOWIEKA, t.mieso);
        Assert.Equal(1, sim.lud.krag!.powierzchnia!.zniesionych);
        // ćwiartuje — trup ubywa, aż mięso trafi do worka
        double maxPostep = 0;
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 2 && (Mieso.trupyWKrypcie(sim).Count > 0 || g.niesieMieso != null || g.rzeznia != null))
        {
            sytyKrok(sim);
            if (Mieso.trupyWKrypcie(sim).FirstOrDefault() is { } tt) maxPostep = Math.Max(maxPostep, tt.postep);
            if (g.rzeznia == "cwiartuje" && Mieso.trupyWKrypcie(sim).Count > 0) Assert.Equal("buduje", g.czynnosc);
        }
        wyj.WriteLine($"ćwiartował {(sim.tick - t0) / 120.0:F1} s, mięsa w workach {Mieso.miesa(sim)}");
        Assert.Empty(Mieso.trupyWKrypcie(sim));
        Assert.Null(g.rzeznia);
        Assert.True(maxPostep > 0.5);
        // w workach przybyło mięsa, nie jabłek
        Assert.Equal(miesaPrzed + Mieso.Z_CZLOWIEKA, Mieso.miesa(sim));
        Assert.True(Mieso.jablek(sim) <= jablekPrzed);
        Assert.Contains(Wiadro.wiadra(sim), w => w.zapas == "worek" && Mieso.miesaW(w) > 0 && Mieso.jablekW(w) == 0);
        Assert.All(Wiadro.wiadra(sim).Where(w => w.zapas == "worek"), w => Assert.True(Mieso.miesaW(w) <= Mieso.W_WORKU));
    }

    [Fact]
    public void GlodniGryzaTrupaWRzezniNaSurowo()
    {
        using var _ = new WKregu();
        var sim = nowa();
        foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) wd.porcje = 0;
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var (mx, my) = Mieso.miejsceRzezni(sim);
        g.x = mx + 0.5; g.y = my; g.droga = null;
        g.niesieTrup = Mieso.Z_CZLOWIEKA; g.trupWariant = 0;
        Mieso.zacznijKlasc(sim, g);
        for (int i = 0; i < Mieso.T_KLADZIE + 5; i++) sytyKrok(sim);
        Assert.Single(Mieso.trupyWKrypcie(sim));
        // jedzenie w księdze liczy i trupa w rzeźni
        Assert.Equal(Mieso.Z_CZLOWIEKA, Wiadro.porcjiWWiadrach(sim));
        foreach (var c in lud(sim)) c.hunger = 0.8;
        var posilki = sim.meals;
        for (int i = 0; i < 120 * 40 && lud(sim).Any(c => c.hunger > 0.7); i++) sim.step();
        wyj.WriteLine($"posiłków {sim.meals - posilki}, głód: {string.Join(", ", lud(sim).Select(c => c.hunger.ToString("F2")))}");
        Assert.True(sim.meals - posilki >= 3, "głodni nie jedli z trupa w rzeźni");
        Assert.Equal(0, lud(sim).Count(c => c.hunger > 0.9));
    }

    [Fact]
    public void ZlecenieMiesaPosylaPoTrupa()
    {
        using var _ = new WKregu();
        var sim = nowa();
        Assert.Equal(0, Mieso.zlecenia(sim));
        for (int i = 0; i < 5; i++) Mieso.zlecMieso(sim);
        Assert.Equal(Mieso.ZLECEN_NAJWIECEJ, Mieso.zlecenia(sim));
        Assert.True(Zapasy.trzebaTrupow(sim));
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 3 && !sim.creatures.Any(c => !c.dead && c.poTrupa != null)) sim.step();
        Assert.Contains(sim.creatures, c => !c.dead && c.poTrupa != null);
        Mieso.odwolajZlecenia(sim);
        Assert.Equal(0, Mieso.zlecenia(sim));
    }

    [Fact]
    public void WyprawaJestGrozniejsza()
    {
        // goniony z trupem na plecach nie ucieknie Cerberowi (musi rzucić trupa), zarzucanie trwa i słychać je dalej
        Assert.True(Zapasy.V_GONI > 0.115 * Zapasy.NIESIE_WOLNIEJ);
        Assert.True(Zapasy.BIERZE_TIKOW >= 240);
        Assert.True(Zapasy.HALAS > 0);
        Assert.True(Zapasy.WZROK >= 24 && Zapasy.PORZUCA >= 38);
    }

    [Fact]
    public void ObledNarastaDuzoWolniej()
    {
        // dawniej: 0,014 na minutę, 0,024 za porcję, 0,04 za kęs na surowo, 0,05 za połkniętego
        Assert.True(Obled.ZA_MINUTE <= 0.014 / 2.5);
        Assert.True(Obled.ZA_PORCJE_TRUPA <= 0.024 / 2.5);
        Assert.True(Obled.ZA_KES_NA_SUROWO <= 0.04 / 2.5);
        Assert.True(Obled.ZA_POZARTEGO <= 0.05 / 1.9);
    }

    [Fact]
    public void MalyZapasPakujaNiosaUpuszczajaIBiora()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var l = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var wWorach = Tobolki.wWorach(sim);
        var n = Tobolki.porcji(sim, 30);
        Assert.Equal(Math.Round(wWorach * 0.3), n);
        var trzeba = Tobolki.ludzi(n);
        Assert.True(trzeba >= 2, $"30% z {wWorach} porcji to {n} — jeden by uniósł");
        wyj.WriteLine(Tobolki.zrob(sim, l, 30));
        var grupa = lud(sim).Where(c => c.tobolekStan != null).ToList();
        Assert.Equal(trzeba, grupa.Count);
        Assert.All(grupa.Where(c => c != l), c => Assert.Equal(l.id, c.tobolekZa));
        // pakują: każdy swoją część
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 3 && grupa.Any(c => c.tobolekStan == "po" || c.tobolekStan == "pakuje")) sytyKrok(sim);
        Assert.Equal("niesie", l.tobolekStan);
        Assert.All(grupa.Where(c => c != l), c => Assert.Equal("za", c.tobolekStan));
        Assert.Equal(n, grupa.Sum(c => c.tobolek ?? 0));
        Assert.Equal(Tobolki.UDZWIG, l.tobolek);
        Assert.Equal(wWorach - n, Tobolki.wWorach(sim));
        // niosący nie musi iść jeść gdzie indziej
        l.hunger = 0.9;
        Assert.Null(CzasDoJedzenia.ocen(sim, l));
        l.hunger = 0;
        // upuszcza: wór na ziemi, pomocnicy dosypują swoje
        Assert.Null(Tobolki.upusc(sim, l));
        Assert.Null(l.tobolekStan);
        t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 && grupa.Any(c => c.tobolekStan != null)) sytyKrok(sim);
        var lezy = Assert.Single(Tobolki.lezace(sim));
        Assert.Equal(n, lezy.porcje);
        // ktoś inny bierze wór
        var o = lud(sim).First(c => Tobolki.wolny(c));
        Assert.Null(Tobolki.wez(sim, o));
        t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 && o.tobolekStan == "bierze") sytyKrok(sim);
        Assert.Equal("niesie", o.tobolekStan);
        Assert.Equal(Math.Min(Tobolki.UDZWIG, n), o.tobolek);
        Assert.Equal(n - o.tobolek, Tobolki.lezace(sim).Sum(w => w.porcje));
    }

    [Fact]
    public void NiosacyJeZWoraAZmarlyGoZostawia()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var l = lud(sim).First(c => Lud.rolaPostaci(c) == "pobozny");
        foreach (var c in lud(sim)) c.hunger = 0;
        l.tobolekStan = "niesie"; l.tobolek = 3; l.tobolekMieso = 1;
        l.hunger = 0.6;
        var obled = Obled.Poziom(l);
        for (int i = 0; i < Tobolki.JE_CO; i++) sim.step();
        Assert.Equal(2, l.tobolek);
        Assert.Equal(1, l.tobolekMieso);
        Assert.True(l.hunger < 0.6 - LUD.posilek * 0.9, $"głód {l.hunger}");
        // jabłka zjedzone — teraz mięso (obłęd)
        l.tobolek = 1; l.hunger = 0.6;
        for (int i = 0; i < Tobolki.JE_CO + 1; i++) sim.step();
        Assert.Null(l.tobolek);
        Assert.True(Obled.Poziom(l) - obled >= Obled.ZA_PORCJE_TRUPA * 0.99);
        // zmarły zostawia wór na ziemi
        var r = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        r.tobolekStan = "niesie"; r.tobolek = 6; r.tobolekMieso = 0;
        r.dead = true;
        sim.step();
        Assert.Contains(Tobolki.lezace(sim), w => w.porcje == 6);
        Assert.Null(r.tobolek);
        // także ten, kto ginie w tiku, w którym martwi znikają z listy (zanim krok kręgu go zobaczy), i rzeźnik z mięsem
        while (sim.tick % 16 != 15) sim.step();
        var q = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik" && c != r);
        q.niesieMieso = 5; q.rzeznia = "niesie";
        q.dead = true;
        sim.step();
        Assert.DoesNotContain(sim.creatures, c => c == q);
        Assert.Contains(Tobolki.lezace(sim), w => w.porcje == 5 && Mieso.miesaW(w) == 5);
    }

    [Fact]
    public void ZapisZRzezniaIWorami()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var (mx, my) = Mieso.miejsceRzezni(sim);
        g.x = mx + 0.5; g.y = my; g.droga = null;
        g.niesieTrup = Mieso.Z_CZLOWIEKA; g.trupWariant = 0;
        Mieso.zacznijKlasc(sim, g);
        for (int i = 0; i < Mieso.T_KLADZIE + 300; i++) sytyKrok(sim);
        var l = lud(sim).First(c => Tobolki.wolny(c));
        Tobolki.zrob(sim, l, 5);
        Mieso.zlecMieso(sim);
        for (int i = 0; i < 200; i++) sytyKrok(sim);
        var t = Assert.Single(Mieso.trupyWKrypcie(sim));
        var r = Zapis.restore(Zapis.serialize(sim));
        Assert.NotNull(r);
        var tr = Assert.Single(Mieso.trupyWKrypcie(r!));
        Assert.Equal(t.postep, tr.postep);
        Assert.Equal(t.mieso, tr.mieso);
        Assert.Equal(Mieso.zlecenia(sim), Mieso.zlecenia(r!));
        var gr = r!.creatureById(g.id)!;
        Assert.Equal(g.rzeznia, gr.rzeznia);
        var lr = r.creatureById(l.id)!;
        Assert.Equal(l.tobolekStan, lr.tobolekStan);
        Assert.Equal(l.tobolekIle, lr.tobolekIle);
        // wczytana toczy się dalej tak samo
        for (int i = 0; i < 600; i++) { sytyKrok(sim); sytyKrok(r); }
        Assert.Equal(Mieso.miesa(sim), Mieso.miesa(r));
        Assert.Equal(Mieso.trupyWKrypcie(sim).Count, Mieso.trupyWKrypcie(r).Count);
        Assert.Equal(lud(sim).Sum(c => c.tobolek ?? 0), lud(r).Sum(c => c.tobolek ?? 0));
    }

    [Fact]
    public void OknoPostaciIKsiega()
    {
        using var _ = new WKregu();
        var sim = nowa();
        var c = lud(sim).First(x => Lud.rolaPostaci(x) == "robotnik");
        var m = OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { c });
        var zapas = Assert.Single(m, q => q.akcja == "tobolek");
        Assert.True(zapas.ok);
        Assert.DoesNotContain(m, q => q.akcja == "upusc");
        c.tobolekStan = "niesie"; c.tobolek = 4;
        m = OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { c });
        Assert.Contains(m, q => q.akcja == "upusc");
        Assert.DoesNotContain(m, q => q.akcja == "tobolek");
        Assert.Equal(new double[] { 5, 15, 20, 30, 40 }, Tobolki.PROCENTY);
        // ikona jedzenia w księdze: jabłko, a gdy jabłek nie ma — mięso
        Assert.Equal("jablko", Ksiega.ikonaJedzenia(sim));
        foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) wd.porcje = 0;
        Assert.Equal("mieso", Ksiega.ikonaJedzenia(sim));
    }
}
