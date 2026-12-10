using Trzewia.Aplikacja;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// 2.12 — dolny panel (prośby użytkownika: medalion z księgą nad środkiem księgi chowa panel w dół ekranu i go wysuwa;
/// po schowaniu na dole nie widać żadnego panelu, tylko okrągły medalion, który wygląda jak książka; przy otwartej księdze
/// bez pustych przestrzeni po bokach i bez przycisków poza „Budową” i „odwołaj rozkaz”). Płyta sięga zawsze do dołu
/// ekranu, księga i „Budowa” leżą na niej; okno postaci i pasek sterowania nie wchodzą na księgę; atlas pod klawiszem T.
/// Zrzuty: testy/wyniki/panel-widoczny.png, panel-schowany.png, panel-okno-grupy.png.
/// </summary>
public class PanelDolnyTesty
{
    readonly ITestOutputHelper wyj;
    public PanelDolnyTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    const int H = 820;

    static void kliknij(SterowanieTesty.Partia t, Obszar o)
    {
        double x = o.x + o.w / 2, y = o.y + o.h / 2;
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 1, pointerType = "mouse" }, Faza.dol);
        t.gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 0, pointerType = "mouse" }, Faza.gora);
    }

    /// <summary>Okno postaci (pasek sterowania) nie wchodzi na księgę: kończy się przed jej okładką albo stoi nad jej pasem.</summary>
    static void oknoObokKsiegi(EkranGry gra)
    {
        var tlo = gra.poleOkna("tlo")!;
        var u = Przyciski.ukladDolu(gra.plate, H);
        double lewaKsiegi = u.ksiega.x - u.oprawa, goraKsiegi = u.ksiega.y - u.oprawa;
        Assert.True(tlo.x + tlo.w <= lewaKsiegi || tlo.y + tlo.h <= goraKsiegi,
            $"okno ({tlo.x:F0}–{tlo.x + tlo.w:F0}, {tlo.y:F0}–{tlo.y + tlo.h:F0}) wchodzi na księgę (od x {lewaKsiegi:F0}, y {goraKsiegi:F0})");
    }

    [Fact]
    public void BezPrzyciskowIPustychMiejscZMedalionem()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        // płyta do samego dołu ekranu; z przycisków pod płytą zostały tylko „Budowa” i „odwołaj rozkaz”
        Assert.Equal(H, gra.plate.y + gra.plate.h, 3);
        Assert.NotNull(gra.miejscePolaKsiegi("rola"));  // (6.12: przy zapasach w krypcie księga nie ma pieczęci „Nakarm”)
        Assert.NotNull(gra.miejscePolaDruzyny("pomieszczenia"));
        foreach (var a in new[] { "atlas", "kamera", "zapiski", "zapis", "legenda", "pauza" }) Assert.Null(gra.miejscePrzycisku(a));
        // atlas pod klawiszem T
        t.wcisnij("t");
        Assert.True(gra.atlas.otwarte);
        t.wcisnij("Escape");
        t.klatka(true);
        Assert.False(gra.atlas.otwarte);
        // okrągły medalion na górnej krawędzi księgi, nad jej środkiem
        var z = gra.zakladkaKsiegi!.Value;
        var u = Przyciski.ukladDolu(gra.plate, H);
        Assert.Equal(z.w, z.h);
        Assert.InRange(z.x + z.w / 2, u.ksiega.x + u.ksiega.w / 2 - 1, u.ksiega.x + u.ksiega.w / 2 + 1);
        Assert.InRange(z.y + z.h / 2, u.ksiega.y - u.oprawa - z.h, u.ksiega.y);
        // okno grupy (medalion roli — S) i pasek sterowania nie wchodzą na księgę
        t.wcisnij("s");
        t.klatka(true);
        Assert.False(gra.sterujesz);
        oknoObokKsiegi(gra);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-okno-grupy.png")));
        t.wcisnij("q");
        t.klatka(true);
        Assert.True(gra.sterujesz);
        oknoObokKsiegi(gra);
    }

    [Fact]
    public void MedalionChowaIWysuwaPanel()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        var h0 = gra.plate.h;
        var z = gra.zakladkaKsiegi!.Value;
        // sterujesz postacią — klik w medalion nie gasi sterowania (nie jest kliknięciem w mapę)
        var c = gra.sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == "pobozny");
        t.kliknij(c);
        Assert.True(gra.sterujesz);
        t.klatka(true);
        // (kamera przejęta ręcznie — inaczej idzie za sterowaną postacią i sama się przesuwa)
        gra.recznaKamera = true;
        var gornaKrawedz = gra.cam.toWorldY(0);
        kliknij(t, gra.zakladkaKsiegi!.Value);
        Assert.True(gra.panelDolnySchowany);
        Assert.True(gra.sterujesz);
        // w połowie jazdy panel nie przyjmuje kliknięć
        t.klatki(12, true);
        Assert.Null(gra.miejscePolaKsiegi("rola"));
        Assert.Null(gra.miejscePolaDruzyny("pomieszczenia"));
        // po jeździe: z panelu nic, płyta bez zmian (zawsze do dołu ekranu), widok stoi, medalion sam na dole ekranu
        t.klatki(30, true);
        Assert.Null(gra.miejscePolaKsiegi("rola"));
        Assert.Equal(h0, gra.plate.h);
        Assert.Equal(gornaKrawedz, gra.cam.toWorldY(0), 1);
        var zs = gra.zakladkaKsiegi!.Value;
        Assert.True(zs.y + zs.h <= H && zs.y + zs.h >= H - 20, $"medalion nie leży na dole ekranu ({zs.y + zs.h:F0} z {H})");
        Assert.InRange(zs.x + zs.w / 2, z.x + z.w / 2 - 1, z.x + z.w / 2 + 1);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        // najechany medalion
        gra.dotyk(new Wskaznik { clientX = zs.x + zs.w / 2, clientY = zs.y + zs.h / 2, button = -1, buttons = 0, pointerType = "mouse" }, Faza.ruch);
        t.klatka(true);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-schowany.png")));

        // drugi klik: panel wjeżdża i znów się klika, medalion wraca na krawędź księgi
        kliknij(t, zs);
        Assert.False(gra.panelDolnySchowany);
        t.klatki(40, true);
        Assert.NotNull(gra.miejscePolaKsiegi("rola"));  // (6.12: przy zapasach w krypcie księga nie ma pieczęci „Nakarm”)
        Assert.NotNull(gra.miejscePolaDruzyny("pomieszczenia"));
        Assert.Equal(z.y, gra.zakladkaKsiegi!.Value.y, 1);
        Assert.True(gra.sterujesz);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-widoczny.png")));
    }

    [Fact]
    public void KlikWPolowieJazdyZawraca()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        var z = gra.zakladkaKsiegi!.Value;
        kliknij(t, z);
        t.klatki(10, true);
        // zawraca z miejsca, w którym jest — medalion nie skacze
        var yPrzed = gra.zakladkaKsiegi!.Value.y;
        kliknij(t, gra.zakladkaKsiegi!.Value);
        t.klatka(true);
        Assert.InRange(gra.zakladkaKsiegi!.Value.y, z.y - 1, yPrzed + 1);
        t.klatki(40, true);
        Assert.False(gra.panelDolnySchowany);
        Assert.Equal(z.y, gra.zakladkaKsiegi!.Value.y, 1);
        Assert.NotNull(gra.miejscePolaKsiegi("rola"));  // (6.12: przy zapasach w krypcie księga nie ma pieczęci „Nakarm”)
    }

    [Fact]
    public void MlotekToMenuBudowyAObokOdwolajRozkaz()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        var z = gra.zakladkaKsiegi!.Value;
        var m = gra.poleBudowy("buduj")!.Value;
        var o = gra.poleBudowy("odwolaj")!.Value;
        // młotek tuż obok medalionu z księgą po prawej, „odwołaj” — mniejszy, tuż obok po lewej; wszystkie na jednej wysokości
        Assert.Equal(z.w, m.w, 1);
        Assert.True(o.w < m.w);
        Assert.InRange(m.x - (z.x + z.w), 4, 14);
        Assert.InRange(z.x - (o.x + o.w), 4, 14);
        Assert.Equal(z.y + z.h / 2, m.y + m.h / 2, 1);
        Assert.Equal(z.y + z.h / 2, o.y + o.h / 2, 1);
        // młotek otwiera menu budowy (kafle pomieszczeń nad nim) i je zamyka
        kliknij(t, m);
        Assert.True(gra.menuBudowy);
        t.klatka(true);
        var warsztat = gra.poleBudowy("szablon", "warsztat");
        Assert.NotNull(warsztat);
        Assert.True(warsztat!.Value.y + warsztat.Value.h < m.y, "menu budowy nie stoi nad młotkiem");
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-menu-budowy.png")));
        kliknij(t, warsztat.Value);
        Assert.Equal("warsztat", gra.szablon);
        t.wcisnij("Escape");
        Assert.Null(gra.szablon);
        Assert.False(gra.menuBudowy);
        // „odwołaj rozkaz”: zaznaczony (sterowany) ma rozkaz — klik go odwołuje
        var c = gra.sim.creatures.First(q => !q.dead && Lud.rolaPostaci(q) == "rycerz");
        t.kliknij(c);
        Assert.Null(Polecenia.wydajPolecenie(gra.sim, c, "idz", Math.Floor(c.x) - 3, Math.Floor(c.y)));
        Assert.NotNull(c.polecenie);
        t.klatka(true);
        kliknij(t, gra.poleBudowy("odwolaj")!.Value);
        Assert.Null(c.polecenie);
        Assert.True(gra.sterujesz);
        // schowany panel: młotek i „odwołaj” jadą w dół razem z księgą — na dole zostaje sam medalion z księgą
        kliknij(t, gra.zakladkaKsiegi!.Value);
        t.klatki(40, true);
        Assert.Null(gra.poleBudowy("buduj"));
        Assert.Null(gra.poleBudowy("odwolaj"));
    }
}
