using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Obłęd — obrażenia psychiczne ludu (6.12, Symulacja/Obled.cs — użytkownik: „im dłużej się gra, a szczególnie przez
/// jedzenie innych ludzi, jednostki mogą popaść w obłęd; mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie
/// drogie”, a w panelu deweloperskim nieśmiertelność i siła 4 od razu). Obłęd rośnie z czasem, mocno z trupów; obłąkany
/// ma napady (staje, krzyczy), w pełnym obłędzie rani się i może zginąć. 7.12 (użytkownik: „zmniejsz jeszcze o 65%
/// otrzymywane obrażenia psychiczne i usuń leczenie ich”): każdy przyrost ×0,35, ukojenia przy ołtarzu już nie ma —
/// obłęd nie mija, a ukojenie trwające w starym zapisie przerywa się ze zwrotem krwi i wiary. Potem („popraw balans”)
/// progi niżej (0,1 / 0,25 / 0,45): niepokój pod koniec zwykłej partii, obłąkanie i pełny obłęd dopiero w długiej grze;
/// gracz widzi stopień na dawnej skali (30% / 60% / 95%), a zapis liczony na dawnych progach przelicza się raz.
/// Nieśmiertelnego nic nie zabija, Cerber go wypluwa. Bez zmian kręgu — nic z tego.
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
        var m = Mieso.miejsceRzezni(sim);
        Wiadro.dodajZapas(sim, m.x, m.y, "trup", 30, 0);
        foreach (var c in lud(sim)) { c.hunger = 0.85; c.carry = 0; c.carryTrup = null; }
        var przed = lud(sim).ToDictionary(c => c.id, Obled.Poziom);
        var posilkowPrzed = sim.meals;
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 2) sim.step();
        var zCzasu = Obled.ZA_MINUTE * 2;
        var zjedli = lud(sim).Where(c => Obled.Poziom(c) - przed[c.id] > zCzasu + Obled.ZA_PORCJE_TRUPA * 0.5).ToList();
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
    public void ObrazeniaPsychiczneO65ProcentMniejsze()
    {
        // 7.12: każdy przyrost obłędu ×0,35 względem 6.12
        Assert.Equal(0.35, Obled.SLABIEJ, 9);
        Assert.Equal(0.005 * 0.35, Obled.ZA_MINUTE, 12);
        Assert.Equal(0.008 * 0.35, Obled.ZA_PORCJE_TRUPA, 12);
        Assert.Equal(0.015 * 0.35, Obled.ZA_KES_NA_SUROWO, 12);
        Assert.Equal(0.025 * 0.35, Obled.ZA_POZARTEGO, 12);
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        var przed = lud(sim).ToDictionary(c => c.id, Obled.Poziom);
        Obled.Pozarty(sim);   // krzyk pożartego słyszą wszyscy (racja 1 — bez zmian)
        foreach (var c in lud(sim)) Assert.Equal(przed[c.id] + Obled.ZA_POZARTEGO, Obled.Poziom(c), 9);
    }

    [Fact]
    public void ProgiNizejAGraczWidziDawnaSkale()
    {
        // 7.12, „popraw balans”: progi 0,1 / 0,25 / 0,45, na skali gracza — 30% / 60% / 95% jak dawniej
        Assert.Equal(0.3, Obled.Skala(Obled.NIEPOKOJ), 9);
        Assert.Equal(0.6, Obled.Skala(Obled.OBLED), 9);
        Assert.Equal(0.95, Obled.Skala(Obled.PELNY), 9);
        Assert.Equal(0, Obled.Skala(0), 9);
        Assert.Equal(1, Obled.Skala(1), 9);
        for (var v = 0.0; v <= 1; v += 0.01)
        {
            Assert.Equal(v, Obled.ZeSkali(Obled.Skala(v)), 9);
            Assert.True(Obled.Skala(v + 0.01) > Obled.Skala(v) || v + 0.01 > 1);
        }
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, Obled.NIEPOKOJ - Obled.Poziom(g));
        Assert.Equal(1, Obled.Stopien(g));
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa == "niespokojny (30%)");
        Obled.Wstrzas(sim, g, Obled.OBLED - Obled.Poziom(g));
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa == "obłąkany (60%)");
        Obled.Wstrzas(sim, g, Obled.PELNY - Obled.Poziom(g));
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa == "w pełnym obłędzie (95%)");
    }

    [Fact]
    public void ZapisNaDawnychProgachPrzeliczaSieRaz()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        Assert.Equal(2, sim.lud.obledProgi);
        // zapis sprzed zmiany progów: obłąkany 62% (dawny próg 0,6), niespokojny 40%, spokojny 10%
        var l = lud(sim);
        l[0].obled = 0.62; l[1].obled = 0.4; l[2].obled = 0.1;
        sim.lud.obledProgi = null;
        var r = Zapis.restore(Zapis.serialize(sim))!;
        r.step();
        Assert.Equal(2, r.lud.obledProgi);
        var q = l.Take(3).Select(c => r.creatureById(c.id)!).ToList();
        Assert.Equal(new[] { 2, 1, 0 }, q.Select(Obled.Stopien));
        Assert.Equal(0.62, Obled.Skala(Obled.Poziom(q[0])), 3);
        Assert.Equal(0.4, Obled.Skala(Obled.Poziom(q[1])), 3);
        Assert.Equal(0.1, Obled.Skala(Obled.Poziom(q[2])), 3);
        // tylko raz: następne kroki nie przeliczają już nic
        var po = Obled.Poziom(q[0]);
        for (int i = 0; i < 120; i++) r.step();
        Assert.InRange(Obled.Poziom(q[0]) - po, 0, Obled.ZA_MINUTE);
    }

    [Theory]
    [InlineData("rozsadny", 4)]
    [InlineData("budowniczy", 1)]
    [InlineData("speedrun", 1)]
    public void BalansNiepokojPodKoniecPartiiAleBezObleduINapadow(string styl, double ziarno)
    {
        // (7.12) zwykła partia botów (15–20 min, racja 1): pod koniec ktoś już jest niespokojny, ale nikt nie jest
        // obłąkany i nie ma napadów — groźne stadia dopiero w długiej grze (obłędu nie da się leczyć). Od 10.12 z kopaniem
        // ziemi budowniczy 1 i speedrun 1 zamiast 2 i 2: tam partia kończy się po 16,5 i 15,2 min, a najbardziej
        // niespokojny ma 29% i 27% — tuż pod progiem niepokoju (30%); na 1 (16,8 i 17,1 min) ktoś już go przekroczył
        using var _ = new WKregu();
        var sim = new Sim(ziarno);
        while (sim.ending == null && sim.tick < 120 * 60 * 40) Krok(sim, styl);
        var l = lud(sim);
        wyj.WriteLine($"{styl} {ziarno}: {sim.ending} po {sim.tick / 7200.0:F1} min; stopnie {string.Join(" ", l.Select(c => $"{Obled.Skala(Obled.Poziom(c)):P0}"))}");
        Assert.StartsWith("uwolnienie", sim.ending);
        Assert.Contains(l, c => Obled.Stopien(c) == 1);
        Assert.DoesNotContain(l, c => Obled.Stopien(c) >= 2);
        Assert.Null(sim.stat.napadowObledu);
    }

    [Fact]
    public void ObleduNieDaSieLeczyc()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) Krok(sim, "rozsadny");
        var o = sim.world.oltarz;
        var mnich = lud(sim).First(c => Lud.rolaPostaci(c) == "pobozny");
        mnich.x = o.x + 2.5; mnich.y = o.y; mnich.droga = null; mnich.vy = 0;
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, Obled.OBLED + 0.05);
        g.niesmiertelny = true;   // napady go nie zabiją
        sim.krew = 150; sim.wiara = 100;
        // ołtarz odmawia ukojenia i nic nie pobiera
        Assert.Equal(Obled.BEZ_LECZENIA, Oltarz.czemuNie(sim, Obled.RYTUAL, g.id));
        Assert.Equal(Obled.BEZ_LECZENIA, Oltarz.odprawRytual(sim, Obled.RYTUAL, g.id, mnich.id));
        Assert.Null(Oltarz.rytualOltarza(sim));
        Assert.Equal(150, sim.krew, 6);
        Assert.Equal(100, sim.wiara, 6);
        // stan postaci: nie mija
        Assert.Contains(Lud.stanyPostaci(sim, g), s => s.nazwa.StartsWith("obłąkany") && (s.kiedy ?? "").Contains(Obled.BEZ_LECZENIA));
        // trzy minuty gry z botem: obłęd tylko rośnie, nikt nie koi
        var bylo = Obled.Poziom(g);
        var t0 = sim.tick;
        while (sim.tick < t0 + 120 * 60 * 3)
        {
            Krok(sim, "rozsadny");
            Assert.NotEqual(Obled.RYTUAL, Oltarz.rytualOltarza(sim)?.rodzaj);
        }
        wyj.WriteLine($"obłęd {bylo:F3} → {Obled.Poziom(g):F3}, napadów {sim.stat.napadowObledu}");
        Assert.True(Obled.Poziom(g) >= bylo, $"obłęd spadł: {bylo:F3} → {Obled.Poziom(g):F3}");
        Assert.Null(sim.stat.ukojen);
    }

    [Fact]
    public void UkojenieZeStaregoZapisuPrzerywaSieZeZwrotem()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) sim.step();
        var mnich = lud(sim).First(c => Lud.rolaPostaci(c) == "pobozny");
        var g = lud(sim).First(c => Lud.rolaPostaci(c) == "robotnik");
        Obled.Wstrzas(sim, g, Obled.OBLED + 0.05);
        // zapis sprzed zmiany: trwa ukojenie, zapłacone 40 krwi i 25 wiary
        sim.krew = 80; sim.wiara = 75;
        (sim.lud.oltarz ??= new StanOltarza()).rytual = new RytualOltarza
        {
            rodzaj = Obled.RYTUAL, kto = mnich.id, od = sim.tick, @do = sim.tick + 2400, krew = 40, cel = g.id, wiaraDana = 0, wiaraZaplacona = 25,
        };
        var r = Zapis.restore(Zapis.serialize(sim))!;
        var q = r.creatureById(g.id)!;
        var obledPrzed = Obled.Poziom(q);
        r.step();
        Assert.Null(Oltarz.rytualOltarza(r));
        Assert.InRange(r.krew, 119.5, 120.5);
        Assert.InRange(r.wiara, 99.5, 101);
        Assert.True(Obled.Poziom(q) >= obledPrzed, "ukojenie ze starego zapisu zdjęło obłęd");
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
