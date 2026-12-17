using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (17.12) Walka z Cerberem na tarasie w trzech wymiarach — bot gra partie: po rozbiciu pieczęci rycerz i grabarze
/// wychodzą pod jaskinię, oko się otwiera, Cerber (6000 życia, pancerz 50, atak ×2,3) wypada i walczą; trzy łby → ofiara
/// na ołtarzu → ziemia się zapada (uwolnienie). Liczby (czas walki, ile wygranych) — dla użytkownika.
/// </summary>
public class WalkaNaTarasieTesty
{
    readonly ITestOutputHelper wyj;
    public WalkaNaTarasieTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    public sealed record Wynik(double ziarno, string? koniec, double walkaS, double doOfiaryS, int sciete, int polegli, int pylow, double minuty, string zgony = "", double pieczecMin = double.NaN);

    static void KrokBota(Sim sim)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
    }

    /// <summary>Bot gra, aż mnisi skruszą pieczęć (ołtarz „otwarty”) — najwyżej `doPieczeciMin` minut. False — nie zdążył.</summary>
    static bool DoPieczeci(Sim sim, double doPieczeciMin)
    {
        while (sim.ending == null && sim.tick < doPieczeciMin * 7200 && sim.lud.pomnik?.faza != "otwarty") KrokBota(sim);
        return sim.lud.pomnik?.faza == "otwarty";
    }

    /// <summary>Partia: bot gra od początku; po skruszeniu pieczęci walczy z Cerberem na tarasie (najwyżej `limitMin` minut).</summary>
    public static Wynik Partia(double ziarno, double doPieczeciMin = 45, double limitMin = 45)
    {
        var sim = new Sim(ziarno);
        Dziennik.DZIENNIK.wlaczony = true; Dziennik.DZIENNIK.wpisy.Clear();
        if (!DoPieczeci(sim, doPieczeciMin)) return new Wynik(ziarno, sim.ending ?? "pieczęć cała", double.NaN, double.NaN, 0, 0, 0, sim.tick / 7200.0);
        var pieczecMin = sim.tick / 7200.0;
        double walkaOd = -1, glowyTik = -1;
        var pyly = 0; var bylOdstraszony = false;
        var limit = sim.tick + limitMin * 7200;
        while (sim.ending == null && sim.tick < limit)
        {
            KrokBota(sim);
            if (walkaOd < 0 && CerberTarasu.walczy(sim)) walkaOd = sim.tick;
            var p = sim.lud.krag?.powierzchnia;
            var odstr = p?.faza == "odstraszony";
            if (odstr && !bylOdstraszony) pyly++;
            bylOdstraszony = odstr;
            if (glowyTik < 0 && CerberTarasu.scietych(sim) >= 3) glowyTik = sim.tick;
            if (sim.creatures.Count(c => !c.dead && Lud.rolaPostaci(c) != null) == 0) break;
        }
        var polegli = Dziennik.DZIENNIK.wpisy.Count(w => w.kat == "zgon" && walkaOd >= 0 && w.tick >= walkaOd && !w.tekst.Contains("uniknął"));
        return new Wynik(ziarno, sim.ending, walkaOd >= 0 && glowyTik >= 0 ? (glowyTik - walkaOd) / 120 : double.NaN,
            glowyTik >= 0 && sim.ending != null ? (sim.tick - glowyTik) / 120 : double.NaN,
            CerberTarasu.scietych(sim), polegli, pyly, sim.tick / 7200.0,
            string.Join("; ", Dziennik.DZIENNIK.wpisy.Where(w => w.kat == "zgon" && walkaOd >= 0 && w.tick >= walkaOd).Select(w => $"{w.tick / 7200:F1}m {w.tekst.Replace(" (Potępieni)", "")}")), pieczecMin);
    }

    /// <summary>Trzy łby ścięte: bot niesie je na dno, ofiara trwa ok. 20 s, ziemia się zapada — wygrana.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(8)]
    public void LbyNaOltarzKonczaPartie(double ziarno)
    {
        var sim = new Sim(ziarno);
        void krok() => KrokBota(sim);
        Assert.True(DoPieczeci(sim, 45), $"pieczęć cała po {sim.tick / 7200:F1} min ({sim.ending})");
        var od = sim.tick;
        var p = Zapasy.powierzchnia(sim);
        p.sciete = new List<double>(CerberTarasu.KOLEJNOSC.Select(n => (double)n));
        p.scieteTik = new List<double> { sim.tick, sim.tick, sim.tick };
        p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
        Assert.True(OfiaraZGlow.glowyZebrane(sim));
        double? ofiaraOd = null, zapadaOd = null;
        var limit = sim.tick + 6 * 7200;
        while (sim.ending == null && sim.tick < limit)
        {
            krok();
            var f = sim.lud.pomnik?.faza;
            if (f == "ofiara") ofiaraOd ??= sim.tick;
            if (f == "zapada") zapadaOd ??= sim.tick;
        }
        wyj.WriteLine($"ziarno {ziarno}: koniec {sim.ending} · ofiara po {(ofiaraOd - od) / 120:F0} s · trwała {(zapadaOd - ofiaraOd) / 120:F1} s · zapadanie {(sim.tick - zapadaOd) / 120:F1} s");
        Assert.StartsWith("uwolnienie", sim.ending);
        Assert.NotNull(ofiaraOd);
        Assert.Equal(OfiaraZGlow.T_OFIARY, zapadaOd!.Value - ofiaraOd!.Value);
        Assert.InRange(sim.tick - zapadaOd.Value, OfiaraZGlow.T_ZAPADA, OfiaraZGlow.T_ZAPADA + 2);
    }

    /// <summary>
    /// Pomiar dla balansu (ok. 2,5 min, tylko z TRZEWIA_POMIAR=1): sześć partii botem, czas walki do trzeciego łba,
    /// ile wygranych, kto poległ. Bez progu „ile ma wygrać” — to decyzja o liczbach Cerbera, nie błąd w kodzie.
    /// Ostatni pomiar (17.12, 6000 życia / pancerz 50 / atak ×2,3): wygrane 2/6, walka 1313–1738 s.
    /// </summary>
    [Fact]
    public void BotWygrywaWalkeNaTarasie()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_POMIAR") != "1") return;
        var ziarna = new[] { 1.0, 2, 3, 5, 8, 13 };
        var wyniki = new List<Wynik>();
        foreach (var z in ziarna)
        {
            var w = Partia(z);
            wyniki.Add(w);
            wyj.WriteLine($"ziarno {z}: {w.koniec ?? "—"} po {w.minuty:F1} min (pieczęć {w.pieczecMin:F1} min) · walka do 3. łba {w.walkaS:F0} s · łby {w.sciete}/3 · polegli {w.polegli} · pył w pysk {w.pylow}× · ofiara i zapadnięcie {w.doOfiaryS:F0} s");
            if (w.zgony.Length > 0) wyj.WriteLine($"   zgony: {w.zgony}");
        }
        var wygrane = wyniki.Count(w => w.koniec?.StartsWith("uwolnienie") == true);
        var czasy = wyniki.Where(w => !double.IsNaN(w.walkaS)).Select(w => w.walkaS).OrderBy(t => t).ToList();
        wyj.WriteLine($"wygrane {wygrane}/{wyniki.Count}; walka: mediana {(czasy.Count > 0 ? czasy[czasy.Count / 2] : double.NaN):F0} s, najkrótsza {(czasy.Count > 0 ? czasy[0] : double.NaN):F0} s, najdłuższa {(czasy.Count > 0 ? czasy[^1] : double.NaN):F0} s");
        // ofiara (~20 s) i zapadnięcie ziemi kończą partię
        foreach (var w in wyniki.Where(w => w.koniec?.StartsWith("uwolnienie") == true)) Assert.InRange(w.doOfiaryS, 20, 400);
    }
}
