using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;

namespace Trzewia.Testy;

/// <summary>
/// Okno postaci wg rysunku (17.12): pola ①–⑥ to szóstka — klik zaznacza tę postać, Shift dokłada; X zamyka;
/// płytka możliwości nad oknem ma te same akcje co dawniej.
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
    public void PolaSzostkiZaznaczajaPostacie()
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        var szostka = OknoPostaci.szostka(sim);
        Assert.Equal(6, szostka.Count);
        var mnich = szostka.First(c => Lud.rolaPostaci(c) == "pobozny");
        var rycerz = szostka.First(c => Lud.rolaPostaci(c) == "rycerz");
        var grabarz = szostka.First(c => Lud.rolaPostaci(c) == "robotnik");

        // klik w mnicha (sterowanie), Q — okno postaci
        t.kliknij(mnich);
        t.wcisnij("q");
        Assert.False(t.gra.sterujesz);
        t.klatka(true);

        // sześć pól, po jednym na członka szóstki; możliwości mnicha na płytce nad oknem
        foreach (var c in szostka) Assert.NotNull(t.gra.poleOkna($"postac:{Js.Js.S(c.id)}"));
        Assert.NotNull(t.gra.poleOkna("cud"));
        var tlo = t.gra.poleOkna("tlo")!;
        Assert.True(t.gra.poleOkna("cud")!.y >= tlo.y && t.gra.poleOkna($"postac:{Js.Js.S(rycerz.id)}")!.y + 1 <= tlo.y + tlo.h);

        // pole rycerza: zaznacza tylko jego
        klik(t, t.gra.poleOkna($"postac:{Js.Js.S(rycerz.id)}")!);
        Assert.Equal(new[] { rycerz.id }, t.gra.zaznaczeni.ToArray());
        Assert.False(t.gra.sterujesz);

        // z Shiftem — dokłada grabarza; drugi raz z Shiftem — zdejmuje
        klik(t, t.gra.poleOkna($"postac:{Js.Js.S(grabarz.id)}")!, shift: true);
        Assert.Equal(new[] { rycerz.id, grabarz.id }.OrderBy(i => i), t.gra.zaznaczeni.OrderBy(i => i));
        klik(t, t.gra.poleOkna($"postac:{Js.Js.S(grabarz.id)}")!, shift: true);
        Assert.Equal(new[] { rycerz.id }, t.gra.zaznaczeni.ToArray());

        // X — odznacza, okno znika
        klik(t, t.gra.poleOkna("zamknij")!);
        Assert.Empty(t.gra.zaznaczeni);
        Assert.Null(t.gra.poleOkna("tlo"));
    }
}
