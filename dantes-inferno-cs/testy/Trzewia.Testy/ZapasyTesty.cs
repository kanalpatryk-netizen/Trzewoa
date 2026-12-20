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
        var sim = new Sim(ziarno);
        var zywi = new Dictionary<double, Creature>();
        int zGlodu = 0, pozarci = 0;
        double maxKrok = 0, xPoprz = double.NaN;
        var wTarasie = false;
        // (17.12) do skruszenia pieczęci — dalej to już walka z Cerberem na tarasie (WalkaNaTarasieTesty)
        while (sim.ending == null && sim.tick < 120 * 60 * 40 && !OfiaraZGlow.pieczecSkruszona(sim))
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
        Assert.True(OfiaraZGlow.pieczecSkruszona(sim), $"pieczęć cała ({sim.ending})");
        Assert.True(wTarasie, "nikt nie wyszedł na taras");
        // (do pieczęci — ok. 9–11 min — zapasy w krypcie jeszcze starczają na długo; pomiar 17.12: 3, 3 i 4)
        Assert.True(pp.zniesionych >= 2, $"zniesiono tylko {pp.zniesionych} trupów");
        Assert.Equal(0, zGlodu);
        // Cerber na tarasie nie biega szybciej niż w pościgu
        Assert.True(maxKrok <= Zapasy.V_GONI + 1e-9, $"Cerber przeszedł {maxKrok} kafla w tiku");
        // (do 17.12 na tych ziarnach Cerber dopadał dokładnie jednego; od 17.12 siedzi w jaskini, a wyprawy idą skrajem
        // i liczą oko z góry — pożarcie sprawdza CerberWybiegaIPozeraTegoKtoPodejdzieDoJaskini)
    }

    /// <summary>
    /// (17.12) Grabarz stoi na tarasie tuż przed jaskinią: oko otwiera się do końca, Cerber wybiega, grabarz sypie mu
    /// pyłem w pysk (odstrasza go na chwilę). (20.12, decyzja użytkownika „Trzymają się z dala”) grabarz nie umie walczyć:
    /// nie bije Cerbera, tylko odsuwa się od cielska — pożarty albo nie, Cerbera nie tknął.
    /// </summary>
    [Fact]
    public void CerberWybiegaNaTegoKtoPodejdzieDoJaskini()
    {
        var sim = new Sim(3);
        for (int i = 0; i < 1200; i++) sim.step();
        var p = Zapasy.powierzchnia(sim);
        // Cerber leży w jaskini (bez łowów na potępionych w czasie testu)
        p.faza = "jaskinia"; p.od = sim.tick; p.polowanieDo = sim.tick + 100000; p.czujnosc = 0;
        var jx = TarasKregu.jaskiniaX(sim);
        var c = sim.creatures.First(x => !x.dead && Lud.rolaPostaci(x) == "robotnik");
        Polecenia.przerwij(sim, c);
        c.poTrupa = null; c.taras = "chodzi";
        TarasKregu.postaw(sim, c, jx + 1.5, TarasKregu.GLEB - 2);
        c.polecenie = new Polecenie { typ = "taras", x = c.x, y = World.SURFACE_Y - 1, g = c.gl, od = sim.tick, na = true };
        var zywychPrzed = sim.creatures.Count(x => !x.dead && Lud.rolaPostaci(x) != null);
        double? okoPelne = null, goniOd = null;
        var odstraszony = false; var odsuwalSie = false;
        for (int i = 0; i < 4800 && !c.dead; i++)
        {
            sim.step();
            if (c.zamiar?.StartsWith("odsuwa się od Cerbera") == true) odsuwalSie = true;
            if (okoPelne == null && p.czujnosc >= 1) okoPelne = sim.tick;
            if (goniOd == null && p.faza == "goni") goniOd = sim.tick;
            if (p.faza == "odstraszony") odstraszony = true;
        }
        wyj.WriteLine($"oko pełne po {(okoPelne - 1200) / 120:F1} s, pościg od {(goniOd - 1200) / 120:F1} s, pył {odstraszony}, pożarty {c.dead} w tiku {sim.tick}");
        Assert.NotNull(goniOd);
        Assert.True(odstraszony, "grabarz nie sypnął Cerberowi pyłem w pysk");
        Assert.True(odsuwalSie, "grabarz nie odsunął się od Cerbera");
        Assert.NotEqual(c.id, p.ktoCial);
        Assert.Equal(c.dead ? 1 : 0, p.zjedzonych);
        Assert.Equal(zywychPrzed - (c.dead ? 1 : 0), sim.creatures.Count(x => !x.dead && Lud.rolaPostaci(x) != null));
    }

    [Fact]
    public void ZapisIWczytanieZTrupami()
    {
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
