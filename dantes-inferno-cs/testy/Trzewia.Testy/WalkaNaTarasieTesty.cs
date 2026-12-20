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

    /// <summary>Cerber leży martwy na tarasie w (x, g), trzy łby ścięte jak w walce (spadają z karku na posadzkę).</summary>
    public static void ScieteLby(Sim sim, double x, double g)
    {
        var p = Zapasy.powierzchnia(sim);
        p.x = x; p.g = g; p.xPoprz = x; p.gPoprz = g; p.zwrot = 1;
        p.sciete = new List<double>(); p.scieteTik = new List<double>();
        foreach (var nr in CerberTarasu.KOLEJNOSC)
        {
            p.sciete.Add(nr); p.scieteTik.Add(sim.tick);
            var (hx, hg) = CerberTarasu.glowa(p);
            LbyNaLinach.spadl(sim, nr, hx, hg, p.x, p.g, p.zwrot);
        }
        p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
    }

    /// <summary>
    /// (20.12) Łby spadają najwyżej 5 m od Cerbera; dwaj najsilniejsi zbierają je, wiążą linami, niosą do szybu, spuszczają,
    /// niosą na półkę nad ostatnią kryptą i zrzucają — ofiara ok. 20 s, ziemia się zapada, wygrana.
    /// </summary>
    [Theory]
    [InlineData(3)]
    [InlineData(8)]
    public void LbyZwiazaneIZrzuconeKonczaPartie(double ziarno)
    {
        var sim = new Sim(ziarno);
        Dziennik.DZIENNIK.wlaczony = true; Dziennik.DZIENNIK.wpisy.Clear();
        Assert.True(DoPieczeci(sim, 45), $"pieczęć cała po {sim.tick / 7200:F1} min ({sim.ending})");
        var od = sim.tick;
        var silni = sim.creatures.Where(c => !c.dead && c.race == Race.GOBLIN && c.straznik != true && Lud.rolaPostaci(c) != null)
            .OrderByDescending(c => Sila.Poziom(c)).ThenByDescending(c => Lud.rolaPostaci(c) == "rycerz" ? 1 : 0).ThenByDescending(c => c.hp).ThenBy(c => c.id)
            .Take(2).Select(c => c.id).ToList();
        ScieteLby(sim, TarasKregu.jaskiniaX(sim) + 9, 6);
        var L = Zapasy.powierzchnia(sim).lby!;
        Assert.Equal(3, L.nr.Count);
        var p = Zapasy.powierzchnia(sim);
        for (var i = 0; i < 3; i++) Assert.InRange(TarasKregu.odl(L.x[i], L.g[i], p.x, p.g), 0, LbyNaLinach.PROMIEN);
        Assert.True(OfiaraZGlow.glowyZebrane(sim));
        var fazy = new List<string>();
        double? ofiaraOd = null, zapadaOd = null;
        var limit = sim.tick + 12 * 7200;
        while (sim.ending == null && sim.tick < limit)
        {
            KrokBota(sim);
            if (fazy.Count == 0 || fazy[^1] != L.faza) { fazy.Add(L.faza); wyj.WriteLine($"{(sim.tick - od) / 120,6:F0} s: {L.faza} ({string.Join(", ", L.kto.Select(n => $"{n.id}:{n.co}"))})"); }
            if (Environment.GetEnvironmentVariable("TRZEWIA_DEBUG_LBY") == "2" && L.faza == "niosa_dol" && (sim.tick - L.od) < 2400 && (sim.tick - L.od) % 30 == 0)
                { var c = sim.creatureById(L.kto[0].id)!; wyj.WriteLine($"   A {(sim.tick - L.od)} x={c.x:F2} y={c.y:F2} jx={c.jx} jy={c.jy} droga={c.droga?.Count} drogaI={c.drogaI} job={c.job} przystan={c.przystanDo} pol={c.polecenie?.typ}:{c.polecenie?.prob} zamiar={c.zamiar}"); }
            if (Environment.GetEnvironmentVariable("TRZEWIA_DEBUG_LBY") == "1" && (sim.tick - od) % 600 == 0)
                foreach (var n in L.kto) { var c = sim.creatureById(n.id)!; wyj.WriteLine($"   {(sim.tick - od) / 120,5:F0}s {c.id} {Lud.rolaPostaci(c)} {n.co} x={c.x:F1} y={c.y:F1} gl={c.gl} taras={c.taras} pol={c.polecenie?.typ}:{c.polecenie?.x},{c.polecenie?.y} job={c.job} hp={c.hp:F0} glod={c.hunger:F2} zamiar={c.zamiar} wx={L.wx:F1} wy={L.wy:F1}"); }
            // dwaj najsilniejsi (kto jest odcięty od liny, tego zastępuje następny)
            if (fazy.Count == 2 && L.faza == "zbieraja") { Assert.Equal(2, L.kto.Count); Assert.Contains(L.kto[0].id, silni.Concat(L.pominiety)); }
            var f = sim.lud.pomnik?.faza;
            if (f == "ofiara") ofiaraOd ??= sim.tick;
            if (f == "zapada") zapadaOd ??= sim.tick;
        }
        foreach (var w in Dziennik.DZIENNIK.wpisy.Where(w => w.tick >= od && (w.kat == "zgon" || w.kat == "rytual"))) wyj.WriteLine($"   dziennik {(w.tick - od) / 120:F0}s {w.kat}: {w.tekst}");
        wyj.WriteLine($"ziarno {ziarno}: koniec {sim.ending} · ofiara po {(ofiaraOd - od) / 120:F0} s · trwała {(zapadaOd - ofiaraOd) / 120:F1} s");
        foreach (var f in new[] { "zbieraja", "wiaza", "dzwigaja", "niosa", "spuszcza", "schodza", "niosa_dol", "na_miejscu", "wrzucone" })
            Assert.Contains(f, fazy);
        Assert.StartsWith("uwolnienie", sim.ending);
        Assert.Equal(OfiaraZGlow.T_OFIARY, zapadaOd!.Value - ofiaraOd!.Value);
    }

    /// <summary>(20.12) Każdy ścięty łeb ląduje najwyżej 5 m od środka cielska — gdziekolwiek Cerber stoi na tarasie.</summary>
    [Fact]
    public void LbySpadajaNajwyzejPiecMetrowOdCerbera()
    {
        var sim = new Sim(5);
        var p = Zapasy.powierzchnia(sim);
        foreach (var x in new[] { TarasKregu.xa(sim) + 1, TarasKregu.jaskiniaX(sim), TarasKregu.xb(sim) - 1 })
            foreach (var g in new[] { 0.3, 5.0, TarasKregu.G_MAX })
                for (var zw = -1; zw <= 1; zw += 2)
                {
                    p.lby = null;
                    foreach (var nr in CerberTarasu.KOLEJNOSC) LbyNaLinach.spadl(sim, nr, x + zw * CerberTarasu.GLOWA_DX, g, x, g, zw);
                    var L = p.lby!;
                    for (var i = 0; i < 3; i++)
                    {
                        Assert.InRange(TarasKregu.odl(L.x[i], L.g[i], x, g), 0, LbyNaLinach.PROMIEN);
                        Assert.InRange(L.g[i], 0, TarasKregu.G_MAX);
                    }
                }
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
