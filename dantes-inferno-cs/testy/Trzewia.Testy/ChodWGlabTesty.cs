using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Chodzenie w głąb pod ziemią i światło z mrokiem (Symulacja/ChodWGlab.cs, prośba użytkownika z 20.12: „postacie ma się dać
/// wysłać gdziekolwiek w tę głębię”, decyzje: „Też rozgrywka”, „Światło i mrok”).
/// </summary>
public class ChodWGlabTesty
{
    readonly ITestOutputHelper wyj;
    public ChodWGlabTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    static void Krok(Sim sim)
    {
        sim.step();
        if (sim.tick % Bot.BOT_CO == 0) { Bot.ruchBota(sim, "rozsadny"); if (sim.wydarzenia.biezace != null) Bot.kartaBota(sim, "rozsadny"); }
    }

    static IEnumerable<Creature> lud(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null);

    /// <summary>(pomiar) Kto żyje i jak daleko zaszła partia — z chodzeniem w głąb i bez (TRZEWIA_POMIAR_GLEBI=1).</summary>
    [Fact]
    public void Porownanie()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_POMIAR_GLEBI") != "1") return;
        foreach (var wl in new[] { false, true })
        {
            ChodWGlab.Wlaczone = wl;
            try
            {
                var sim = new Sim(3);
                var mrok = new Dictionary<string, (int m, int n)>();
                while (sim.tick < 90000 && sim.ending == null)
                {
                    Krok(sim);
                    if (sim.tick % 60 != 0) continue;
                    foreach (var c in lud(sim))
                    {
                        var r = Lud.rolaPostaci(c)!;
                        var (m, n) = mrok.GetValueOrDefault(r);
                        mrok[r] = (m + (ChodWGlab.wMroku(sim, c) ? 1 : 0), n + 1);
                    }
                }
                wyj.WriteLine($"głębia {wl}: tik {sim.tick}, koniec {sim.ending}, żywi: {string.Join(", ", lud(sim).Select(c => $"{Lud.rolaPostaci(c)}#{c.id} (obłęd {c.obled ?? 0:0.00})"))}");
                wyj.WriteLine("   w mroku: " + string.Join(", ", mrok.Select(kv => $"{kv.Key} {(double)kv.Value.m / Math.Max(1, kv.Value.n):P0}")));
                foreach (var w in sim.chronicle.TakeLast(10)) wyj.WriteLine($"   [{w.tick / 7200:0.0} min] {w.text}");
            }
            finally { ChodWGlab.Wlaczone = true; }
        }
    }

    /// <summary>Lud sam rozchodzi się po głębi (nie stoi tylko na przednim skraju) i nie wychodzi poza posadzkę.</summary>
    [Fact]
    public void LudRozchodziSiePoGlebi()
    {
        var sim = new Sim(3);
        var glebie = new List<double>();
        double mrok = 0, razem = 0;
        while (sim.tick < 30000 && sim.ending == null)
        {
            Krok(sim);
            if (sim.tick % 60 != 0) continue;
            foreach (var c in lud(sim))
            {
                if (!ChodWGlab.dotyczy(sim, c)) continue;
                var g = c.gd ?? 0;
                Assert.InRange(g, 0, Glebia.GLEBIA);
                glebie.Add(g);
                razem++;
                if (ChodWGlab.wMroku(sim, c)) mrok++;
            }
        }
        var wGlebi = glebie.Count(g => g > 1);
        wyj.WriteLine($"próbek {glebie.Count}, w głębi (>1) {wGlebi}, średnio {glebie.Average():0.00}, w mroku {mrok / Math.Max(1, razem):P0}");
        Assert.True(wGlebi > glebie.Count / 4, "lud prawie nie wchodzi w głąb");
        // (20.12: grabarze stawali na schodach nad dołem, gdy lina ciągnęła ich na głębię 0, a posadzka na 0,3 — i ginęli)
        Assert.Equal(6, lud(sim).Count());
    }

    /// <summary>Rozkaz z klikniętą głębią: postać dochodzi na tę głębokość i tam zostaje (trzyma posterunek).</summary>
    [Fact]
    public void RozkazZGlebiaStawiaPostacWGlebi()
    {
        var sim = new Sim(3);
        for (int i = 0; i < 120; i++) sim.step();
        var c = lud(sim).First(q => ChodWGlab.dotyczy(sim, q) && Lud.rolaPostaci(q) == "pobozny");
        var s = sim.world.salaStart;
        var r = Polecenia.wydajGrupie(sim, new[] { c.id }, s.x + 3, s.y, 4.2);
        Assert.Equal(1, r.przyjeli);
        Assert.Equal(4.2, c.polecenie!.gd!.Value, 3);
        for (int i = 0; i < 1500; i++) sim.step();
        Assert.InRange(c.gd ?? 0, 4.0, 4.4);
        Assert.InRange(c.x, s.x + 1.5, s.x + 4.5);
        // dalej niż posadzka (pod tylną ścianą) nie wejdzie
        Polecenia.wydajGrupie(sim, new[] { c.id }, s.x + 3, s.y, 99);
        for (int i = 0; i < 1500; i++) sim.step();
        Assert.Equal(ChodWGlab.DO, c.gd ?? 0, 3);
    }

    /// <summary>Światło świeci kulą z głębokości, na której wisi: ta sama odległość w bok — w świetle na tej głębokości, w mroku na innej.</summary>
    [Fact]
    public void PochodniaSwieciKulaZeSwojejGlebi()
    {
        var sim = new Sim(3);
        var w = sim.world;
        // miejsce pod ziemią z dala od sali startowej i pieczęci
        double x = w.coreX - 30, y = w.coreY - 30;
        Assert.False(ChodWGlab.jasno(sim, x, y, 1));
        var st = KopanieZiemi.stan(sim);
        st.pochodnie.Add(new PochodniaScienna { id = 999, x = x + 9, y = y, px = x + 9.5, py = y, strona = 1, kto = -1, od = 0, d = 1 });
        Assert.True(ChodWGlab.jasno(sim, x, y, 1));       // 9,5 kafla w bok, ta sama głębia
        Assert.False(ChodWGlab.jasno(sim, x, y, 5.2));    // 9,5 w bok i 4,2 w głąb — poza kulą (10 kafli)
        Assert.True(ChodWGlab.jasno(sim, x + 4, y, 5.2)); // bliżej w bok — znów w świetle
        // (21.12) dogasająca pod koniec 3 minut od zapalenia przygasa (kula się kurczy)
        st.pochodnie[^1].od = sim.tick - KopanieZiemi.PALI_SIE + 1;
        Assert.False(ChodWGlab.jasno(sim, x, y, 1));
    }

    /// <summary>W mroku obłęd rośnie dwa razy szybciej (śpiący mroku nie czuje), a kucie i modlitwa idą wolniej.</summary>
    [Fact]
    public void MrokPodwajaObledIZwalniaPrace()
    {
        var sim = new Sim(3);
        for (int i = 0; i < 10; i++) sim.step();
        var c = lud(sim).First(q => ChodWGlab.dotyczy(sim, q));
        // w sali startowej jasno
        Assert.False(ChodWGlab.wMroku(sim, c));
        Assert.Equal(1, ChodWGlab.mnoznikObledu(sim, c));
        // z dala od świateł — mrok
        c.x = sim.world.coreX - 30; c.y = sim.world.coreY - 30; c.gd = 1;
        c.mrokT = null;
        Assert.True(ChodWGlab.wMroku(sim, c));
        Assert.Equal(ChodWGlab.MROK_OBLED, ChodWGlab.mnoznikObledu(sim, c));
        Assert.Equal(ChodWGlab.MROK_PRACA, ChodWGlab.mnoznikPracy(sim, c));
        Assert.Contains(Lud.stanyPostaci(sim, c), st => st.nazwa == "w mroku");
        c.czynnosc = "spi";
        Assert.Equal(1, ChodWGlab.mnoznikObledu(sim, c));
        Assert.DoesNotContain(Lud.stanyPostaci(sim, c), st => st.nazwa == "w mroku");
    }

    /// <summary>Klik w posadzkę w głębi: promień spod palca trafia w posadzkę sali na tej głębokości, w którą kliknięto.</summary>
    [Fact]
    public void KlikTrafiaWPosadzkeWGlebi()
    {
        var sim = new Sim(3);
        var s = sim.world.salaStart;
        Assert.True(sim.world.solid(s.x, s.y + 1));
        var cam = new Camera(1280, 720) { x = s.x, y = s.y - 2, zoom = 24 };
        foreach (var d in new[] { 0.6, 2.0, 3.5, 5.0 })
        {
            // punkt posadzki (wierzch kafla pod salą) na głębokości d
            var (ex, ey, _) = Glebia3D.ekran(sim, cam, s.x + 0.5, s.y + 1 - 0.02, d);
            var pod = Glebia3D.posadzkaPod(sim, cam, ex, ey);
            Assert.NotNull(pod);
            Assert.Equal(s.x, pod.Value.x);
            Assert.Equal(s.y, pod.Value.y);
            Assert.InRange(pod.Value.d, d - 0.1, d + 0.1);
        }
        // skała przekroju pod palcem — nie posadzka (grabarz ją kuje)
        var (rx, ry, _) = Glebia3D.ekran(sim, cam, s.x + 0.5, s.y + 2.5, 0);
        Assert.Null(Glebia3D.posadzkaPod(sim, cam, rx, ry));
    }
}
