using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;

namespace Trzewia.Testy;

/// <summary>
/// Okno postaci wg rysunku (17.12): pola ①–⑥ to umiejętności zaznaczonych (nie szóstka) — klik wykonuje; X zamyka.
/// Barwy okna nie z rysunku (niebieski, zielony, żółty).
/// </summary>
public class OknoPostaciTesty
{
    static void klik(SterowanieTesty.Partia t, PoleOkna p, bool shift = false)
    {
        double x = p.x + p.w / 2, y = p.y + p.h / 2;
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 1, shiftKey = shift, pointerType = "mouse" }, Faza.dol);
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 0, shiftKey = shift, pointerType = "mouse" }, Faza.gora);
        t.klatka(true);
    }

    [Fact]
    public void PolaToUmiejetnosciPostaci()
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        var mnich = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "pobozny");

        // klik w mnicha (sterowanie), Q — okno postaci
        t.kliknij(mnich);
        t.wcisnij("q");
        Assert.False(t.gra.sterujesz);
        t.klatka(true);

        // pola okna: umiejętności mnicha (najwyżej sześć), wszystkie w obrębie okna; żadnego pola z postacią
        var um = OknoPostaci.umiejetnosci(OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { mnich }));
        Assert.InRange(um.Count, 1, 6);
        Assert.Contains(um, m => m.akcja == "cud");
        var tlo = t.gra.poleOkna("tlo")!;
        foreach (var m in um)
        {
            var p = t.gra.poleOkna(m.akcja)!;
            Assert.NotNull(p);
            Assert.True(p.y >= tlo.y && p.y + p.h <= tlo.y + tlo.h + 1 && p.x >= tlo.x && p.x + p.w <= tlo.x + tlo.w + 1);
        }

        // klik w „Módl się” — mnich idzie się modlić (wydał rozkaz)
        if (um.FirstOrDefault(m => m.akcja == "modl" && m.ok) is { } modl)
        {
            klik(t, t.gra.poleOkna("modl")!);
            Assert.True(Moce.modliSie(mnich) || mnich.zamiar != null);
        }

        // barwy nie z rysunku: rycerz nie jest niebieski, grabarz nie zielony
        var (rr, rg, rb) = OknoPostaci.BARWA_OKNA["rycerz"];
        Assert.True(rr > rb && rr > rg);
        var (gr, gg, gb) = OknoPostaci.BARWA_OKNA["robotnik"];
        Assert.True(gr > gg);

        // X — odznacza, okno znika
        klik(t, t.gra.poleOkna("zamknij")!);
        Assert.Empty(t.gra.zaznaczeni);
        Assert.Null(t.gra.poleOkna("tlo"));
    }
}
