using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Zapasy w krypcie i trupy potępionych (6.12, Symulacja/Zapasy.cs, docs/zapasy-i-trupy.md): w Kręgu ze zmianami na start
/// w krypcie stoi sześć wiader i worków jabłek, z góry nic nie zjeżdża (bez konwoju i „Nakarm”), gdy zapasy się kończą,
/// grabarze znoszą z tarasu trupy potępionych, a Cerber — wolniejszy — może ich złapać i pożreć. Bez zmian kręgu
/// i w samouczku wszystko jak dawniej.
/// </summary>
public class ZapasyTesty
{
    readonly ITestOutputHelper wyj;
    public ZapasyTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class WKregu : IDisposable
    {
        readonly bool zmiany = ZmianyKregu.Wlaczone, wzor = WalkaWzor.Wlaczony, zapasy = Zapasy.Wlaczone;
        public WKregu(bool zmianyKregu = true) { Krag.Ustaw(true); ZmianyKregu.Wlaczone = zmianyKregu; WalkaWzor.Wlaczony = true; Zapasy.Wlaczone = true; }
        public void Dispose() { ZmianyKregu.Wlaczone = zmiany; WalkaWzor.Wlaczony = wzor; Zapasy.Wlaczone = zapasy; Krag.Ustaw(false); }
    }

    static void Krok(Sim sim, string styl)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, styl); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, styl); }
    }

    static List<WiadroJedzenia> zZapasu(Sim sim, string? rodzaj = null) =>
        Wiadro.wiadra(sim).Where(w => w.zapas != null && (rodzaj == null || w.zapas == rodzaj)).ToList();

    [Fact]
    public void ZapasyStojaWKrypcieIZGoryNicNieZjezdza()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        for (int i = 0; i < 600; i++) Krok(sim, "rozsadny");
        var zapasy = zZapasu(sim);
        Assert.Equal(Zapasy.NA_START.Length, zapasy.Count);
        Assert.Equal(3, zapasy.Count(w => w.zapas == "wiadro"));
        Assert.Equal(3, zapasy.Count(w => w.zapas == "worek"));
        var w = sim.world;
        foreach (var wd in zapasy)
        {
            // w krypcie z ołtarzem, na podłodze
            Assert.InRange(wd.x, w.salaOltarza.x0, w.salaOltarza.x1);
            Assert.True(w.passable(wd.x, wd.y) && !w.passable(wd.x, wd.y + 1), $"zapas w ({wd.x}, {wd.y}) nie stoi na podłodze");
        }
        // „Nakarm” odmawia i nic nie kosztuje
        var krew = sim.krew;
        Assert.Equal(Zapasy.ODMOWA_NAKARM, Moce.nakarm(sim, w.salaStart.x, w.salaStart.y));
        Assert.Equal(krew, sim.krew);
        // przez 6 minut z góry nie zjeżdża żadne wiadro, a porcji tylko ubywa
        var porcje = Zapasy.porcjiWZapasach(sim);
        Assert.Equal(3 * Zapasy.PORCJI_WIADRA + 3 * Zapasy.PORCJI_WORKA, porcje);
        while (sim.tick < 120 * 60 * 6)
        {
            Krok(sim, "rozsadny");
            if (sim.tick % 120 != 0) continue;
            Assert.DoesNotContain(Wiadro.wiadra(sim), x => x.zapas == null);
            var teraz = Zapasy.porcjiWZapasach(sim);
            // (zniesiony trup dokłada porcje — 6.12: mięso w worku, Mieso.Z_CZLOWIEKA z człowieka)
            var trupy = (sim.lud.krag?.powierzchnia?.zniesionych ?? 0) * Mieso.Z_CZLOWIEKA;
            Assert.True(teraz <= porcje + trupy, $"tik {sim.tick}: porcji przybyło bez trupa ({porcje} → {teraz})");
        }
        wyj.WriteLine($"po 6 min w krypcie {Zapasy.porcjiWZapasach(sim)} porcji, trupów zniesiono {sim.lud.krag?.powierzchnia?.zniesionych}");
    }

    [Theory]
    [InlineData("rozsadny", 1)]
    [InlineData("budowniczy", 5)]
    [InlineData("speedrun", 1)]
    public void GrabarzeZnosząTrupyACerberMozePozrec(string styl, double ziarno)
    {
        using var _ = new WKregu();
        var sim = new Sim(ziarno);
        var zywi = new Dictionary<double, Creature>();
        int zGlodu = 0, pozarci = 0;
        double maxKrok = 0, xPoprz = double.NaN;
        var wTarasie = false;
        while (sim.ending == null && sim.tick < 120 * 60 * 40)
        {
            Krok(sim, styl);
            var p = sim.lud.krag?.powierzchnia;
            if (p != null && Krag.cerberNaTarasie(sim))
            {
                if (!double.IsNaN(xPoprz)) maxKrok = Math.Max(maxKrok, Math.Abs(p.x - xPoprz));
                xPoprz = p.x;
            }
            if (sim.creatures.Any(c => !c.dead && c.poTrupa == "idzie")) wTarasie = true;
            foreach (var c in sim.creatures) if (!c.dead && Lud.rolaPostaci(c) != null) zywi[c.id] = c;
            foreach (var (id, c) in zywi.ToList())
            {
                if (!c.dead) continue;
                zywi.Remove(id);
                if (c.rana == "glod") zGlodu++;
            }
        }
        var pp = sim.lud.krag!.powierzchnia!;
        pozarci = (int)pp.zjedzonych;
        wyj.WriteLine($"{styl}, ziarno {ziarno}: {sim.ending} po {sim.tick / 7200.0:F1} min; trupów zniesiono {pp.zniesionych}, pościgów {pp.poscigow}, pożarci {pozarci}, z głodu {zGlodu}; najszybszy krok Cerbera {maxKrok:F3}");
        Assert.StartsWith("uwolnienie", sim.ending);
        Assert.True(wTarasie, "nikt nie wyszedł na taras");
        Assert.True(pp.zniesionych >= 5, $"zniesiono tylko {pp.zniesionych} trupów");
        Assert.Equal(0, zGlodu);
        // Cerber na tarasie nie biega szybciej niż w pościgu
        Assert.True(maxKrok <= Zapasy.V_GONI + 1e-9, $"Cerber przeszedł {maxKrok} kafla w tiku");
        // na tych ziarnach Cerber dopada jednego z ludu (sprawdzone botami; od 6.12 z mięsem i groźniejszymi wyprawami —
        // rozsądny 5, budowniczy 2, speedrun 6; na speedrun 5 pożera dwóch, na rozsądny 2 wszyscy wracają cało; od 10.12
        // z kopaniem ziemi rozsądny 1, budowniczy 5, speedrun 1 — pierwsze ziarna z dokładnie jednym pożartym, bo na
        // dawnych rozsądny 5 pożera dwóch, a na budowniczy 2 i speedrun 6 wszyscy wracają cało) — połknięty nie zostawia ciała
        Assert.Equal(1, pozarci);
        Assert.True(sim.deaths.TryGet("zjedzony:" + Races.RACES[Race.GOBLIN].@short, out var zj) && zj >= 1);
    }

    [Fact]
    public void CerberGoniIPozeraTegoKtoStanieObokNaTarasie()
    {
        using var _ = new WKregu();
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        Assert.Equal("idzie", p.faza);
        // grabarz stoi na tarasie 12 kafli od Cerbera, przyparty do skraju — nie ucieknie
        var c = sim.creatures.First(x => !x.dead && Lud.rolaPostaci(x) == "robotnik");
        p.x = 30; p.cel = 60; p.zwrot = -1;
        c.x = 18; c.y = World.SURFACE_Y - 1; c.poTrupa = "wraca"; c.poTrupaOd = sim.tick;
        var zywychPrzed = sim.creatures.Count(x => !x.dead && Lud.rolaPostaci(x) != null);
        for (int i = 0; i < 2400 && !c.dead; i++) sim.step();
        Assert.True(c.dead, "Cerber nie dopadł grabarza przypartego do skraju tarasu");
        Assert.Equal(1, p.zjedzonych);
        Assert.Equal(1, p.poscigow);
        Assert.Equal("zre", p.faza);
        Assert.Equal(zywychPrzed - 1, sim.creatures.Count(x => !x.dead && Lud.rolaPostaci(x) != null));
    }

    [Fact]
    public void BezZmianKreguJakDawniej()
    {
        using var _ = new WKregu(zmianyKregu: false);
        var sim = new Sim(1);
        for (int i = 0; i < 120 * 60 * 3; i++) Krok(sim, "rozsadny");
        Assert.False(Zapasy.Aktywne(sim));
        Assert.Empty(zZapasu(sim));
        Assert.Null(sim.lud.krag?.powierzchnia);
        Assert.Contains(Wiadro.wiadra(sim), w => w.zapas == null);
    }

    [Fact]
    public void ZapisIWczytanieZTrupami()
    {
        using var _ = new WKregu();
        var sim = new Sim(1);
        while (sim.tick < 120 * 60 * 8) Krok(sim, "rozsadny");
        var p = sim.lud.krag!.powierzchnia!;
        Assert.NotEmpty(p.trupy);
        var tekst = Zapis.serialize(sim);
        var r = Zapis.restore(tekst);
        Assert.NotNull(r);
        var q = r!.lud.krag!.powierzchnia!;
        Assert.Equal(p.x, q.x); Assert.Equal(p.faza, q.faza); Assert.Equal(p.k, q.k);
        Assert.Equal(p.trupy.Count, q.trupy.Count);
        Assert.Equal(p.zniesionych, q.zniesionych);
        Assert.Equal(Zapasy.porcjiWZapasach(sim), Zapasy.porcjiWZapasach(r));
        Assert.Equal(zZapasu(sim).Count, zZapasu(r).Count);
        // wczytana partia toczy się dalej tak samo
        for (int i = 0; i < 1200; i++) { Krok(sim, "rozsadny"); Krok(r, "rozsadny"); }
        Assert.Equal(sim.lud.krag!.powierzchnia!.x, r.lud.krag!.powierzchnia!.x);
        Assert.Equal(Zapasy.porcjiWZapasach(sim), Zapasy.porcjiWZapasach(r));
    }
}
