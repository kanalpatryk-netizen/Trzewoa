using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Modlitwa o cud (8.12, Symulacja/Cuda.cs — użytkownik: „pobożni mogą przy ołtarzu modlić się o cuda, cudów dodamy dużo
/// później. A to, czy zostanie pobożny wysłuchany, będzie zależeć od poziomu szczęścia, którym też zajmiemy się później,
/// bo będzie skomplikowany i nie będzie się dało go podejrzeć, będzie go widzieć tylko gra”). Rytuał jest za darmo i trwa
/// 20 s; na końcu gra losuje ze szczęścia (Szczescie.cs, internal — interfejs go nie widzi), czy niebo wysłuchało.
/// Lista cudów jest pusta, więc niebo zawsze milczy — tak samo dla wysłuchanego i niewysłuchanego.
/// </summary>
public class CudaTesty
{
    readonly ITestOutputHelper wyj;
    public CudaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    static List<Creature> lud(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();

    static (Sim sim, Creature mnich) PrzyOltarzu(double ziarno)
    {
        var sim = new Sim(ziarno);
        for (int i = 0; i < 600; i++) sim.step();
        var o = sim.world.oltarz;
        var mnich = lud(sim).First(c => Lud.rolaPostaci(c) == "pobozny");
        mnich.x = o.x + 2.5; mnich.y = o.y; mnich.droga = null; mnich.vy = 0;
        return (sim, mnich);
    }

    [Fact]
    public void ModlitwaOCudJestZaDarmoIKonczySieMilczeniemNieba()
    {
        var (sim, mnich) = PrzyOltarzu(1);
        Assert.Null(Oltarz.czemuNie(sim, Cuda.RYTUAL));
        var krew = sim.krew;
        Assert.Null(Oltarz.odprawRytual(sim, Cuda.RYTUAL, null, mnich.id));
        Assert.Equal(krew, sim.krew, 6);   // za darmo
        var r = Oltarz.rytualOltarza(sim)!;
        Assert.Equal(Cuda.RYTUAL, r.rodzaj);
        Assert.Equal(mnich.id, r.kto);
        Assert.Equal(Cuda.TIKOW, r.@do - r.od, 6);
        Assert.Equal("Modlitwa o cud", Oltarz.nazwaRytualu(Cuda.RYTUAL));
        // w trakcie żaden inny rytuał
        Assert.Equal("trwa już inny rytuał", Oltarz.czemuNie(sim, "modlitwa"));
        var koniec = r.@do;
        while (sim.tick <= koniec + 2 && Oltarz.rytualOltarza(sim) != null) sim.step();
        Assert.Null(Oltarz.rytualOltarza(sim));
        var st = sim.lud.oltarz!;
        wyj.WriteLine($"modlitw {st.modlitwOCud}, wysłuchanych {st.wysluchanych}, cudów {st.cudow}");
        Assert.Equal(1, st.modlitwOCud);
        Assert.Null(st.cudow);   // cudów jeszcze nie ma
        Assert.Contains(sim.chronicle, w => w.text.Contains("modlił się przy ołtarzu o cud. Niebo milczy."));
        Assert.Contains(sim.zdarzeniaOltarza, z => z.rodzaj == Cuda.RYTUAL && z.faza == "koniec");
    }

    [Fact]
    public void BezPobożnegoPrzyOltarzuNieMaModlitwy()
    {
        var sim = new Sim(1);
        for (int i = 0; i < 10; i++) sim.step();
        var o = sim.world.oltarz;
        foreach (var c in lud(sim)) { c.x = o.x + 30; c.droga = null; }
        Assert.NotNull(Oltarz.czemuNie(sim, Cuda.RYTUAL));
    }

    [Fact]
    public void ModlitwaPrzerwanaNieZwracaKrwiBoNicNieKosztowala()
    {
        var (sim, mnich) = PrzyOltarzu(2);
        Assert.Null(Oltarz.odprawRytual(sim, Cuda.RYTUAL, null, mnich.id));
        var krew = sim.krew;
        sim.kill(mnich, "w teście", "test");
        sim.step();
        Assert.Null(Oltarz.rytualOltarza(sim));
        Assert.Contains(sim.chronicle, w => w.text.Contains("Modlitwa o cud przy ołtarzu przerwana — odprawiający nie żyje.") && !w.text.Contains("wróciła"));
        Assert.Null(sim.lud.oltarz!.modlitwOCud);
    }

    [Fact]
    public void WysluchanieZalezyOdSzczescia()
    {
        var cud = new Cud { id = "probny", nazwa = "próbny cud", waga = 1, skutek = (s, c) => c.hp = 1 };
        var lista = new List<Cud> { cud };
        // szczęście 1 — zawsze wysłuchany, a jest cud do dania
        var (sim, mnich) = PrzyOltarzu(3);
        sim.lud.szczescie = 1;
        for (int i = 0; i < 20; i++) Cuda.Wysluchaj(sim, mnich, sim, lista);
        var st = sim.lud.oltarz!;
        Assert.Equal(20, st.modlitwOCud);
        Assert.Equal(20, st.wysluchanych);
        Assert.Equal(20, st.cudow);
        Assert.Equal(1, mnich.hp, 6);
        Assert.Contains(sim.chronicle, w => w.text.Contains("Cud przy ołtarzu: próbny cud."));
        // szczęście 0 — nigdy
        var (sim0, mnich0) = PrzyOltarzu(3);
        sim0.lud.szczescie = 0;
        for (int i = 0; i < 20; i++) Cuda.Wysluchaj(sim0, mnich0, sim0, lista);
        Assert.Equal(20, sim0.lud.oltarz!.modlitwOCud);
        Assert.Null(sim0.lud.oltarz!.wysluchanych);
        Assert.Null(sim0.lud.oltarz!.cudow);
        // szczęście pośrednie — część; ten sam stan losowania daje ten sam wynik
        int Wysluchanych(double szczescie)
        {
            var (s, m) = PrzyOltarzu(4);
            s.lud.szczescie = szczescie;
            for (int i = 0; i < 400; i++) Cuda.Wysluchaj(s, m, s, new List<Cud>());
            return (int)(s.lud.oltarz!.wysluchanych ?? 0);
        }
        var w = Wysluchanych(0.5);
        wyj.WriteLine($"szczęście 0,5: wysłuchanych {w}/400");
        Assert.InRange(w, 150, 250);
        Assert.Equal(w, Wysluchanych(0.5));
        Assert.True(Wysluchanych(0.15) < w);
        // pusta lista cudów: wysłuchany też słyszy milczenie — z napisu nie da się wyczytać szczęścia
        var (sim1, mnich1) = PrzyOltarzu(5);
        sim1.lud.szczescie = 1;
        Cuda.Wysluchaj(sim1, mnich1, sim1, new List<Cud>());
        Assert.Equal(1, sim1.lud.oltarz!.wysluchanych);
        Assert.Contains(sim1.chronicle, x => x.text.Contains("Niebo milczy."));
    }

    [Fact]
    public void SzczescieJestUkryteIPrzetrwaZapis()
    {
        // ukryte: nie ma go w publicznym API (interfejs gry go nie widzi)
        Assert.False(typeof(Szczescie).IsPublic);
        Assert.False(typeof(Szczescie).IsVisible);
        var sim = new Sim(1);
        Assert.Equal(Szczescie.POCZATEK, Szczescie.Poziom(sim), 6);
        sim.lud.szczescie = 0.77;
        (sim.lud.oltarz ??= new StanOltarza()).modlitwOCud = 3;
        sim.lud.oltarz.wysluchanych = 1;
        var r = Zapis.restore(Zapis.serialize(sim))!;
        Assert.Equal(0.77, Szczescie.Poziom(r), 6);
        Assert.Equal(3, r.lud.oltarz!.modlitwOCud);
        Assert.Equal(1, r.lud.oltarz!.wysluchanych);
        // poza zakresem — przycięte
        r.lud.szczescie = 7;
        Assert.Equal(1, Szczescie.Poziom(r), 6);
        r.lud.szczescie = -2;
        Assert.Equal(0, Szczescie.Poziom(r), 6);
    }

    [Fact]
    public void BotyNieModlaSieOCud()
    {
        var sim = new Sim(7);
        while (sim.ending == null && sim.tick < 120 * 60 * 6)
        {
            sim.step();
            if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
            Assert.NotEqual(Cuda.RYTUAL, Oltarz.rytualOltarza(sim)?.rodzaj);
        }
        Assert.Null(sim.lud.oltarz?.modlitwOCud);
    }
}
