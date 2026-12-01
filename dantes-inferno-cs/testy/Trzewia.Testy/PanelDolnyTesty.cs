using Trzewia.Aplikacja;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
/// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
/// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”): zakładka nad środkiem księgi chowa dolny
/// panel (księga, atlas, Budowa, odwołaj, przyciski) — w czasie jazdy i po niej nic z niego się nie klika, płyta
/// wydłuża się w dół, zakładka zostaje na dole ekranu; drugi klik wysuwa panel z powrotem. Zrzuty:
/// testy/wyniki/panel-schowany.png, panel-widoczny.png.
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

    [Fact]
    public void ZakladkaChowaIWysuwaPanel()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        try
        {
            var h0 = gra.plate.h;
            var nakarm = gra.miejscePolaKsiegi("nakarm");
            Assert.NotNull(nakarm);
            Assert.NotNull(gra.miejscePrzycisku("zapiski"));
            var z = gra.zakladkaKsiegi!.Value;
            // okrągła zakładka na dolnej krawędzi płyty, nad środkiem księgi
            var k = Przyciski.ukladDolu(gra.plate, H).ksiega;
            Assert.Equal(z.w, z.h);
            Assert.InRange(z.x + z.w / 2, k.x + k.w / 2 - 1, k.x + k.w / 2 + 1);
            Assert.InRange(z.y + z.h / 2, gra.plate.y + gra.plate.h - 2, k.y + 2);
            wyj.WriteLine($"zakładka ({z.x:F0}, {z.y:F0}) {z.w}×{z.h}, płyta do {gra.plate.y + gra.plate.h:F0}, księga od {k.y:F0}");

            // sterujesz postacią — klik w zakładkę nie gasi sterowania (nie jest kliknięciem w mapę)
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
            // w połowie jazdy: panel nie przyjmuje kliknięć, płyta jeszcze dawna
            t.klatki(12, true);
            Assert.Null(gra.miejscePolaKsiegi("nakarm"));
            Assert.Null(gra.miejscePrzycisku("zapiski"));
            Assert.Equal(h0, gra.plate.h);
            // po jeździe: płyta do samego dołu ekranu (bez pasa pod nią), górna krawędź widoku w miejscu, medalion na dole
            t.klatki(30, true);
            Assert.Equal(H, gra.plate.y + gra.plate.h, 3);
            Assert.True(gra.plate.h > h0 + 100, $"płyta nie urosła ({h0} → {gra.plate.h})");
            Assert.Equal(gornaKrawedz, gra.cam.toWorldY(0), 1);
            Assert.Null(gra.miejscePolaKsiegi("nakarm"));
            var zs = gra.zakladkaKsiegi!.Value;
            Assert.True(zs.y + zs.h <= H && zs.y + zs.h >= H - 20, $"medalion nie leży na dole ekranu ({zs.y + zs.h:F0} z {H})");
            Assert.InRange(zs.x + zs.w / 2, z.x + z.w / 2 - 1, z.x + z.w / 2 + 1);
            var katalog = Path.Combine(Sciezka.Testy, "wyniki");
            Directory.CreateDirectory(katalog);
            // najechana zakładka (z podpisem)
            gra.dotyk(new Wskaznik { clientX = zs.x + zs.w / 2, clientY = zs.y + zs.h / 2, button = -1, buttons = 0, pointerType = "mouse" }, Faza.ruch);
            t.klatka(true);
            Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-schowany.png")));

            // drugi klik: płyta od razu wraca, panel wjeżdża i znów się klika
            kliknij(t, zs);
            Assert.False(gra.panelDolnySchowany);
            t.klatka(true);
            Assert.Equal(h0, gra.plate.h);
            t.klatki(40, true);
            Assert.NotNull(gra.miejscePolaKsiegi("nakarm"));
            Assert.NotNull(gra.miejscePrzycisku("zapiski"));
            Assert.Equal(z.y, gra.zakladkaKsiegi!.Value.y, 1);
            Assert.True(gra.sterujesz);
            Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "panel-widoczny.png")));
        }
        finally { Przyciski.PanelSchowany = false; }
    }

    [Fact]
    public void KlikWPolowieJazdyZawraca()
    {
        using var t = new SterowanieTesty.Partia();
        var gra = t.gra;
        t.klatka(true);
        try
        {
            var h0 = gra.plate.h;
            var z = gra.zakladkaKsiegi!.Value;
            kliknij(t, z);
            t.klatki(10, true);
            // zawraca z miejsca, w którym jest — zakładka nie skacze
            var yPrzed = gra.zakladkaKsiegi!.Value.y;
            kliknij(t, gra.zakladkaKsiegi!.Value);
            t.klatka(true);
            Assert.InRange(gra.zakladkaKsiegi!.Value.y, z.y - 1, yPrzed + 1);
            t.klatki(40, true);
            Assert.False(gra.panelDolnySchowany);
            Assert.Equal(h0, gra.plate.h);
            Assert.Equal(z.y, gra.zakladkaKsiegi!.Value.y, 1);
            Assert.NotNull(gra.miejscePolaKsiegi("nakarm"));
        }
        finally { Przyciski.PanelSchowany = false; }
    }
}
