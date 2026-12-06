using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Obłęd — obrażenia psychiczne ludu (6.12, Symulacja/Obled.cs — użytkownik: „im dłużej się gra, a szczególnie przez
/// jedzenie innych ludzi, jednostki mogą popaść w obłęd; mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie
/// drogie”, a w panelu deweloperskim nieśmiertelność i siła 4 od razu). Obłęd rośnie z czasem, mocno z trupów; obłąkany
/// ma napady (staje, krzyczy), w pełnym obłędzie rani się i może zginąć. Ukojenie przy ołtarzu kosztuje krew i wiarę
/// i zdejmuje obłęd. Nieśmiertelnego nic nie zabija, Cerber go wypluwa. Bez zmian kręgu — nic z tego.
/// </summary>
public class ObledTesty
{
    readonly ITestOutputHelper wyj;
    public ObledTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, wzor = WalkaWzor.Wlaczony, zapasy = Zapasy.Wlaczone, obled = Obled.Wlaczony;
        public WKregu(bool zmianyKregu = true)
        {
            Krag.Ustaw(true); ZmianyKregu.Wlaczone = zmianyKregu; WalkaWzor.Wlaczony = true; Zapasy.Wlaczone = true; Obled.Wlaczony = true;
        }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; WalkaWzor.Wlaczony = wzor; Zapasy.Wlaczone = zapasy; Obled.Wlaczony = obled; Krag.Ustaw(false); }
    }

    static void Krok(Sim sim, string styl)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, styl); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, styl); }
    }

    static List<Creature> lud(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();

    [Fact]
    public void ObledRosnieZCzasemAZTrupaDuzoMocniej()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        // dwie minuty na jabłkach: tylko czas
        while (sim.tick < 120 * 60 * 2) sim.step();
        foreach (var c in lud(sim)) Assert.InRange(Obled.Poziom(c), Obled.ZA_MINUTE * 1.9, Obled.ZA_MINUTE * 2.1);
        // jabłek już nie ma, w krypcie leży trup — głodni jedzą z niego
        foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null) wd.porcje = 0;
        var m = Zapasy.miejsceNaTrupa(sim);
        Wiadro.dodajZapas(sim, m.x, m.y, "trup", 30, 0);
        foreach (var c in lud(sim)) { c.hunger = 0.85; c.carry = 0; c.carryTrup = null; }
        var przed = lud(sim).ToDictionary(c => c.id, Obled.Poziom);
        var posilkowPrzed = sim.meals;
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 2) sim.step();
        var zCzasu = Obled.ZA_MINUTE * 2;
        var zjedli = lud(sim).Where(c => Obled.Poziom(c) - przed[c.id] > zCzasu + 0.01).ToList();
        wyj.WriteLine($"posiłków z trupa {sim.meals - posilkowPrzed}, obłęd: {string.Join(", ", lud(sim).Select(c => $"#{c.id} {przed[c.id]:F3}→{Obled.Poziom(c):F3}"))}");
        Assert.True(sim.meals - posilkowPrzed >= 3, "nikt nie jadł z trupa");
        Assert.NotEmpty(zjedli);
        // każda porcja trupa — ZA_PORCJE_TRUPA obłędu, a kęs gryziony na surowo na tarasie (grabarze na wyprawie) — więcej
        var przybylo = lud(sim).Sum(c => Obled.Poziom(c) - przed[c.id] - zCzasu);
        var porcji = sim.meals - posilkowPrzed;
        Assert.InRange(przybylo, porcji * Obled.ZA_PORCJE_TRUPA - 0.005, porcji * Obled.ZA_KES_NA_SUROWO + 0.005);
    }

    [Fact]
    public void ObLakanyMaNapadyAWPelnymObledzieSieRani()
    {
        using var _ = new WKregu();
        var sim = new Sim(2);
        for (int i = 0; i < 600; i++) sim.step();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        var spokojny = lud(sim).First(c => c != g && Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, Obled.OBLED + 0.05);
        Assert.Equal(2, Obled.Stopien(g));
        Assert.True(Lud.mnoznik(sim, g, "szybkosc") < Lud.mnoznik(sim, spokojny, "szybkosc"), "obłąkany chodzi tak samo szybko");
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa.StartsWith("obłąkany"));
        // napad przychodzi w ciągu dwóch minut: staje w miejscu i nie słucha
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 120 && !Obled.WNapadzie(sim, g)) sim.step();
        Assert.True(Obled.WNapadzie(sim, g), "obłąkany nie miał napadu");
        Assert.True(g.przystanDo > sim.tick);
        Assert.Equal(1, sim.stat.napadowObledu);
        // pełny obłęd: w napadach rani się, aż w końcu się zabija
        var r = lud(sim).First(c => Lud.rolaPostaci(c) == "rycerz");
        Obled.Wstrzas(sim, r, 1);
        Assert.Equal(3, Obled.Stopien(r));
        var minHp = r.hp; var napadow = sim.stat.napadowObledu ?? 0;
        t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 10 && !r.dead) { sim.step(); minHp = Math.Min(minHp, r.hp); }
        wyj.WriteLine($"rycerz w pełnym obłędzie: napadów {sim.stat.napadowObledu - napadow}, najmniej życia {minHp:F1}, nie żyje: {r.dead}");
        Assert.True(r.dead || minHp <= Lud.maxHp(sim, r) - Obled.RANA_W_NAPADZIE + 0.01, "w pełnym obłędzie napady nie ranią");
        if (r.dead) Assert.Contains(sim.deaths, kv => kv.Key.StartsWith("obłęd"));
    }

    [Fact]
    public void UkojeniePrzyOltarzuLeczyIKosztujeKrewIWiare()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        var o = sim.world.oltarz;
        var mnich = lud(sim).First(c => Lud.rolaPostaci(c) == "pobozny");
        mnich.x = o.x + 2.5; mnich.y = o.y; mnich.droga = null; mnich.vy = 0;
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        // nikt nie oszalał — nie ma kogo koić
        sim.krew = 120; sim.wiara = 100;
        Assert.Equal("nikt nie popadł w obłęd", Oltarz.czemuNie(sim, Obled.RYTUAL));
        Obled.Wstrzas(sim, g, 0.8);
        sim.krew = 120; sim.wiara = 10;
        Assert.StartsWith("za mało wiary", Oltarz.czemuNie(sim, Obled.RYTUAL, g.id));
        sim.wiara = 100;
        Assert.Null(Oltarz.czemuNie(sim, Obled.RYTUAL, g.id));
        Assert.Null(Oltarz.odprawRytual(sim, Obled.RYTUAL, g.id, mnich.id));
        Assert.Equal(120 - Obled.KREW_UKOJENIA, sim.krew, 6);
        Assert.Equal(100 - Obled.WIARA_UKOJENIA, sim.wiara, 6);
        var mnichPrzed = Obled.Poziom(mnich);
        var t0 = sim.tick;
        while (Oltarz.rytualOltarza(sim) != null && sim.tick < t0 + Obled.TIKOW_UKOJENIA + 600) sim.step();
        Assert.Null(Oltarz.rytualOltarza(sim));
        Assert.True(Obled.Poziom(g) < 0.01, $"obłęd po ukojeniu {Obled.Poziom(g):F3}");
        Assert.Equal(1, sim.stat.ukojen);
        Assert.True(Obled.Poziom(mnich) > mnichPrzed + Obled.MNICH_BIERZE * 0.5, "mnich nie wziął na siebie nic z cudzego obłędu");

        // przerwane (ten, za kogo się modli, ginie) — krew i wiara wracają
        Obled.Wstrzas(sim, g, 0.7);
        sim.krew = 120; sim.wiara = 100;
        Assert.Null(Oltarz.odprawRytual(sim, Obled.RYTUAL, g.id, mnich.id));
        for (int i = 0; i < 120; i++) sim.step();
        var krewZeSmierci = sim.krew;
        sim.kill(g, "w próbie", "inne");
        krewZeSmierci = sim.krew - krewZeSmierci;   // śmierć ludu też daje krew
        sim.step();
        Assert.Null(Oltarz.rytualOltarza(sim));
        Assert.Equal(120 + krewZeSmierci, sim.krew, 0);
        Assert.Equal(100, sim.wiara, 0);
    }

    [Fact]
    public void BotKoiObLakanych()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 1200; i++) Krok(sim, "rozsadny");
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, 0.97);
        g.niesmiertelny = true;   // żeby w napadzie nie zginął, zanim mnich dojdzie
        sim.krew = Math.Max(sim.krew, 150); sim.wiara = Math.Max(sim.wiara, 80);
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 3 && (sim.stat.ukojen ?? 0) == 0 && !g.dead) Krok(sim, "rozsadny");
        wyj.WriteLine($"po {(sim.tick - t0) / 120.0:F0} s: ukojeń {sim.stat.ukojen ?? 0}, obłęd {Obled.Poziom(g):F2}, żyje {!g.dead}");
        Assert.Equal(1, sim.stat.ukojen);
    }

    [Fact]
    public void NiesmiertelnyNieGinieACerberGoWypluwa()
    {
        using var _ = new WKregu();
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var c = lud(sim).First(x => Lud.rolaPostaci(x) == "robotnik");
        c.niesmiertelny = true;
        c.hp = 0.5;
        sim.kill(c, "w próbie", "inne");
        Assert.False(c.dead);
        Assert.Equal(Lud.maxHp(sim, c), c.hp);
        // na tarasie, przyparty do skraju — Cerber chwyta, ale nie połknie
        var p = Zapasy.powierzchnia(sim);
        p.x = 30; p.cel = 60; p.zwrot = -1;
        c.x = 18; c.y = World.SURFACE_Y - 1; c.poTrupa = "wraca"; c.poTrupaOd = sim.tick;
        for (int i = 0; i < 2400; i++) sim.step();
        Assert.False(c.dead);
        Assert.Equal(0, p.zjedzonych);
        // bez nieśmiertelności — znów śmiertelny
        c.niesmiertelny = null;
        sim.kill(c, "w próbie", "inne");
        Assert.True(c.dead);
    }

    [Fact]
    public void Sila4OdRazu()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        sim.step();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Sila.Ustaw(sim, g, 4);
        Assert.Equal(4, Sila.Poziom(g));
        Assert.Equal(0, Sila.Postep(g));
        Assert.True(Sila.Poziom(g) >= Dzwignia.POTRZEBA);
        // nie obniża, gdy już ma więcej
        g.poziomSily = 6;
        Sila.Ustaw(sim, g, 4);
        Assert.Equal(6, Sila.Poziom(g));
    }

    [Fact]
    public void ZapisIWczytanieZObledem()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, 0.7);
        g.niesmiertelny = true;
        var r = Zapis.restore(Zapis.serialize(sim))!;
        var q = r.creatureById(g.id)!;
        Assert.Equal(g.obled, q.obled);
        Assert.Equal(g.obledNastepny, q.obledNastepny);
        Assert.True(q.niesmiertelny);
        for (int i = 0; i < 2400; i++) { sim.step(); r.step(); }
        Assert.Equal(Obled.Poziom(g), Obled.Poziom(q), 9);
        Assert.Equal(sim.stat.napadowObledu, r.stat.napadowObledu);
    }

    [Fact]
    public void BezZmianKreguObleduNieMa()
    {
        using var _ = new WKregu(zmianyKregu: false);
        var sim = new Sim(1);
        for (int i = 0; i < 120 * 60 * 3; i++) Krok(sim, "rozsadny");
        Assert.All(sim.creatures, c => Assert.Null(c.obled));
        Assert.Null(sim.stat.napadowObledu);
        Assert.NotEqual(Obled.RYTUAL, Oltarz.rytualOltarza(sim)?.rodzaj);
        Assert.NotNull(Oltarz.czemuNie(sim, Obled.RYTUAL));
    }
}
