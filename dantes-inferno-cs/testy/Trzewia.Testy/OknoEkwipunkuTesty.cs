using Trzewia.Aplikacja;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;

namespace Trzewia.Testy;

/// <summary>
/// 12.12 (prośba użytkownika: „Dodaj po prawej stronie mały kwadracik z możliwością otwarcia ekwipunku postaci … Pod
/// ekwipunkiem mają być statystyki postaci”): kwadracik ze skrzynią w oknie postaci i na pasku sterowania (albo klawisz I)
/// otwiera okno ekwipunku; dotknięcie rzeczy w skrzyni ją zakłada, „Ulepsz” zleca ulepszenie w kuźni, „Odwołaj” je
/// cofa; dotknięcie mapy okna nie zamyka, Esc zamyka najpierw okno. Zrzut: testy/wyniki/ekwipunek.png.
/// </summary>
public class OknoEkwipunkuTesty
{
    static void klik(SterowanieTesty.Partia t, double x, double y)
    {
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 1, pointerType = "mouse" }, Faza.dol);
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 0, pointerType = "mouse" }, Faza.gora);
        t.klatka(true);
    }

    static void klik(SterowanieTesty.Partia t, PoleOkna p) => klik(t, p.x + p.w / 2, p.y + p.h / 2);

    /// <summary>
    /// Klik w postać na mapie, gdy okna są otwarte: widok tak, by postać stała przy prawym brzegu płyty — z dala od okna
    /// postaci i okna ekwipunku (okno zasłania mapę: dotknięcie w nie nie trafia w postać za nim).
    /// </summary>
    static void kliknijZPrawej(SterowanieTesty.Partia t, Creature c, bool shift = false)
    {
        var g = t.gra;
        g.pokazMiejsce(c.x, c.y, 24);
        t.klatka(true);
        g.pokazMiejsce(c.x - g.plate.w * 0.36 / g.cam.zoom, c.y, 24);
        t.klatka(true);
        double x = g.plate.x + g.cam.toScreenX(c.x), y = g.plate.y + g.cam.toScreenY(c.y + 0.25);
        Assert.DoesNotContain(g.oknaGry(), o => x >= o.x && x <= o.x + o.w && y >= o.y && y <= o.y + o.h);
        g.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 1, shiftKey = shift, pointerType = "mouse" }, Faza.dol);
        g.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 0, shiftKey = shift, pointerType = "mouse" }, Faza.gora);
        t.klatka(true);
    }
    static void klik(SterowanieTesty.Partia t, PoleEkwipunku p) => klik(t, p.x + p.w / 2, p.y + p.h / 2);

    [Fact]
    public void KwadracikOtwieraOknoDotknieciaZakladajaIUlepszaja()
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        var rycerz = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "rycerz");

        // bez zaznaczenia I nic nie otwiera
        t.wcisnij("i"); t.klatka(true);
        Assert.False(t.gra.otwarteOknoEkwipunku);

        // rycerz zaznaczony (D): w jego oknie jest kwadracik ze skrzynią — otwiera ekwipunek
        t.wcisnij("d"); t.klatka(true);
        var kwadracik = t.gra.poleOkna("ekwipunek");
        Assert.NotNull(kwadracik);
        klik(t, kwadracik!);
        Assert.True(t.gra.otwarteOknoEkwipunku);
        Assert.Contains(t.zdarzenia, z => z.typ == "ekwipunek" && z.rodzaj == "okno");
        // okno nie zachodzi na okno postaci
        var tlo = t.gra.poleOkna("tlo")!;
        var okno = t.gra.oknaGry().Last();
        Assert.True(okno.x >= tlo.x + tlo.w || okno.y + okno.h <= tlo.y, $"okno ekwipunku {okno.x},{okno.y} na oknie postaci {tlo.x},{tlo.y}");

        // dotknięcie przeszywanicy w skrzyni — zakłada ją (kolczuga idzie do skrzyni)
        var przeszywanica = rycerz.ekw!.First(p => p.wzor == "przeszywanica");
        var pole = t.gra.poleEkwipunku("zaloz", przeszywanica.nr);
        Assert.NotNull(pole);
        klik(t, pole!);
        Assert.Equal("przeszywanica", Ekwipunek.zalozony(rycerz, "stroj")?.wzor);
        Assert.Equal(5.5, Ekwipunek.ciezar(rycerz), 6);
        Assert.Contains(t.zdarzenia, z => z.typ == "ekwipunek" && z.rodzaj == "zaloz" && z.opis == "przeszywanica");
        Assert.NotNull(t.gra.poleEkwipunku("zaloz", rycerz.ekw!.First(p => p.wzor == "kolczuga").nr));
        Assert.True(t.gra.otwarteOknoEkwipunku);

        // „Ulepsz” przy mieczu — zlecenie w kuźni (czeka: nie ma kuźni), przycisk staje się „Odwołaj”
        var miecz = rycerz.ekw!.First(p => p.wzor == "miecz");
        klik(t, t.gra.poleEkwipunku("ulepsz", miecz.nr)!);
        Assert.NotNull(Ekwipunek.zlecenie(sim, rycerz, miecz));
        Assert.Contains(t.zdarzenia, z => z.typ == "ekwipunek" && z.rodzaj == "ulepsz" && z.opis == "miecz");
        Assert.Null(t.gra.poleEkwipunku("ulepsz", miecz.nr));
        var odwolaj = t.gra.poleEkwipunku("odwolaj", miecz.nr);
        Assert.NotNull(odwolaj);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "ekwipunek.png")));
        klik(t, odwolaj!);
        Assert.Null(Ekwipunek.zlecenie(sim, rycerz, miecz));
        Assert.Equal(1, miecz.poziom);

        // dotknięcie mapy z dala od okna nie zamyka okna; I zamyka i otwiera; Esc zamyka okno, potem odznacza
        klik(t, t.gra.plate.x + t.gra.plate.w * 0.9, t.gra.plate.y + t.gra.plate.h * 0.2);
        Assert.True(t.gra.otwarteOknoEkwipunku);
        t.wcisnij("i"); t.klatka(true);
        Assert.False(t.gra.otwarteOknoEkwipunku);
        t.wcisnij("i"); t.klatka(true);
        Assert.True(t.gra.otwarteOknoEkwipunku);
        t.wcisnij("Escape"); t.klatka(true);
        Assert.False(t.gra.otwarteOknoEkwipunku);
        Assert.Single(t.gra.zaznaczeni);
        t.wcisnij("Escape"); t.klatka(true);
        Assert.Empty(t.gra.zaznaczeni);
    }

    [Fact]
    public void KwadracikNaPaskuSterowaniaIOknoIdzieZaPostacia()
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        var mnich = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "pobozny");
        var grabarz = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "robotnik");

        // klik w mnicha — sterowanie; kwadracik jest na pasku sterowania
        t.kliknij(mnich);
        Assert.True(t.gra.sterujesz);
        t.klatka(true);
        var kwadracik = t.gra.poleOkna("ekwipunek");
        Assert.NotNull(kwadracik);
        klik(t, kwadracik!);
        Assert.True(t.gra.otwarteOknoEkwipunku);
        // w oknie mnicha są jego rzeczy: laska i habit na sobie, szaty w skrzyni
        var habit = mnich.ekw!.First(p => p.wzor == "habit");
        Assert.NotNull(t.gra.poleEkwipunku("ulepsz", habit.nr));
        Assert.NotNull(t.gra.poleEkwipunku("zaloz", mnich.ekw!.First(p => p.wzor == "szata_pikowana").nr));

        // okno idzie za postacią: przejęcie grabarza pokazuje jego ekwipunek
        kliknijZPrawej(t, grabarz);
        Assert.Equal(new[] { grabarz.id }, t.gra.zaznaczeni.ToArray());
        Assert.True(t.gra.otwarteOknoEkwipunku);
        // (numery rzeczy są osobne dla każdej postaci — sprawdzamy rzeczy grabarza)
        Assert.NotNull(t.gra.poleEkwipunku("zaloz", grabarz.ekw!.First(p => p.wzor == "kilof_gorniczy").nr));
        Assert.NotNull(t.gra.poleEkwipunku("ulepsz", grabarz.ekw!.First(p => p.wzor == "fartuch").nr));
        Assert.Equal(grabarz.ekw!.Count(p => p.zalozony != true), Enumerable.Range(1, 20).Count(nr => t.gra.poleEkwipunku("zaloz", nr) != null));

        // Shift+klik dokłada drugiego grabarza — grupa nie ma jednej postaci: okno się zamyka, kwadracika nie ma
        var drugi = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "robotnik" && c.id != grabarz.id);
        kliknijZPrawej(t, drugi, shift: true);
        Assert.Equal(2, t.gra.zaznaczeni.Count);
        Assert.False(t.gra.otwarteOknoEkwipunku);
        Assert.Null(t.gra.poleOkna("ekwipunek"));
        // I przy grupie nie otwiera
        t.wcisnij("i"); t.klatka(true);
        Assert.False(t.gra.otwarteOknoEkwipunku);
    }
}
