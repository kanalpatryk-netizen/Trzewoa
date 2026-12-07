using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Księga pod płytą (Rysunek/Interfejs/Ksiega.cs) w kilku stanach naraz — arkusz do oglądania wyglądu
/// (testy/wyniki/ksiega-1366x820.png, ksiega-1920x1080.png): początek partii, zaznaczeni mnisi, mało krwi i kruszce,
/// pełna krew i wysokie oddanie z martwym rycerzem, dymek nad pieczęcią „Nakarm” i nad krwią; (7.12) w Kręgu ze zmianami
/// mózg ludu w obłędzie i dymek nad racją. Rysunek nie może rzucić wyjątkiem, pola do kliknięcia (medaliony ról,
/// „Nakarm”, „racje”) muszą leżeć w księdze.
/// </summary>
public class KsiegaTesty
{
    readonly ITestOutputHelper wyj;
    public KsiegaTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    sealed class DaneZFolderu : IDaneGry
    {
        readonly string folder;
        public DaneZFolderu(string folder) { this.folder = folder; }
        public Stream? Otworz(string sciezka)
        {
            var p = Path.Combine(folder, sciezka.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.OpenRead(p) : null;
        }
    }

    sealed class Kontekst : IKontekst
    {
        public IPlotno ctx { get; init; } = null!;
        public double w { get; init; }
        public double h { get; init; }
        public Dzwiek dzwiek { get; } = new Dzwiek();
        public Muzyka muzyka { get; } = new Muzyka();
        public Gesty gesty { get; } = new Gesty();
        public void idz(string nazwa, object? dane = null) { }
        public void zarejestruj(Ekran ekran) { }
        public Ekran? ekran(string nazwa) => null;
    }

    [Theory]
    [InlineData(1366, 820)]
    [InlineData(1920, 1080)]
    public void ArkuszStanow(int W, int H)
    {
        Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        SettingsStore.ustawienia.rycinaWWatku = false;
        Fonts.zaladujKroje();
        Krag.Ustaw(true);
        try
        {
            using var p = new PlotnoSkia(W, H);
            var gra = new EkranGry(new Kontekst { ctx = p, w = W, h = H });
            gra.wejdz("samouczek");
            gra.nowaGra(5, zWstepem: false);
            gra.nasluch = _ => { };
            gra.rozmiar(W, H);
            double teraz = 1000;
            void klatka(bool krok = true, double dt = 1000.0 / 60)
            {
                teraz += dt;
                if (krok) gra.krok(1000.0 / 60, teraz);
                p.setTransform(1, 0, 0, 1, 0, 0);
                gra.rysuj(p, W, H, teraz);
            }
            void mysz(double x, double y) => gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = -1, buttons = 0, pointerType = "mouse" }, Faza.ruch);
            for (int i = 0; i < 20; i++) klatka();
            var u = Przyciski.ukladDolu(gra.plate, H);
            var uk = Przyciski.ukladKsiegi(u, Obled.Aktywny(gra.sim));
            // wycinek: księga z medalionami nad nią
            double cx0 = Math.Max(0, u.ksiega.x - u.oprawa - 24), cy0 = Math.Max(0, u.ksiega.y - u.oprawa - 110);
            double cw = Math.Min(W - cx0, u.ksiega.w + u.oprawa * 2 + 48), ch = H - cy0;
            var stany = new List<(string nazwa, Action przygotuj)>
            {
                ("początek partii", () => { }),
                ("zaznaczeni mnisi, kursor na grabarzach", () =>
                {
                    gra.klawisz(Keybinds.akcjaDlaKlawisza("s"), new Klawisz { key = "s" });
                    var m = uk.medaliony[0]; mysz(m.x, m.y);
                }),
                ("mało krwi, kruszce, zaznaczony rycerz", () =>
                {
                    gra.sim.krew = 6; gra.sim.wiara = 245; gra.sim.zelazo = 7; gra.sim.zloto = 12;
                    gra.klawisz(Keybinds.akcjaDlaKlawisza("d"), new Klawisz { key = "d" });
                    mysz(10, 10);
                }),
                ("pełna krew, oddanie, martwy rycerz", () =>
                {
                    gra.sim.krew = GoraKrewMax(); gra.sim.wiara = 1234;
                    foreach (var k in gra.sim.clans) k.devotion = 0.92;
                    foreach (var c in gra.sim.creatures.Where(c => Lud.rolaPostaci(c) == "rycerz")) c.dead = true;
                    gra.klawisz(Akcja.menu, new Klawisz { key = "Escape" });
                }),
                ("dymek nad „Nakarm”", () => { var n = Przyciski.ukladKsiegi(Przyciski.ukladDolu(gra.plate, H)).nakarm; mysz(n.x, n.y); }),
                ("dymek nad krwią", () => { var z = Przyciski.ukladKsiegi(Przyciski.ukladDolu(gra.plate, H)).zasoby["krew"]; mysz(z.x, z.y); }),
                ("dymek nad oddaniem", () => { var z = Przyciski.ukladKsiegi(Przyciski.ukladDolu(gra.plate, H)).zasoby["oddanie"]; mysz(z.x, z.y); }),
                ("(7.12) mózg w obłędzie, głodowa racja", () =>
                {
                    var l = gra.sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null).ToList();
                    for (int j = 0; j < l.Count; j++) Obled.Wstrzas(gra.sim, l[j], j % 2 == 0 ? 0.8 : 0.45);
                    Racje.ustaw(gra.sim, 0.25);
                    if (Przyciski.ukladKsiegi(Przyciski.ukladDolu(gra.plate, H), Obled.Aktywny(gra.sim)).mozg is { } m) mysz(m.x, m.y);
                }),
                ("(7.12) dymek nad racją", () =>
                {
                    var r = gra.miejscePolaKsiegi("racje");
                    if (r != null) mysz(r.x + r.w / 2, r.y + r.h / 2);
                }),
                ("zwykły widok, kursor poza księgą", () => { gra.sim.krew = 64; mysz(10, 10); }),
                ("księga zwinięta (walka z bossem)", () => { Przyciski.KsiegaZwinieta = true; gra.rozmiar(W, H); }),
            };
            const int kol = 2;
            var wiersze = (stany.Count + kol - 1) / kol;
            const double podpis = 26;
            using var arkusz = new PlotnoSkia((int)(cw * kol), (int)((ch + podpis) * wiersze));
            arkusz.fillStyle = "rgb(12,10,9)"; arkusz.fillRect(0, 0, arkusz.width, arkusz.height);
            for (int i = 0; i < stany.Count; i++)
            {
                stany[i].przygotuj();
                // rysunek bez kroków świata — stan, który ustawiono, zostaje (pola liczone z tego rysunku); półtorej
                // sekundy zegara w kilku dużych krokach: loty zasobów do księgi lądują, „+N” gaśnie; bez komunikatu przy kursorze
                gra.ui.say("");
                for (int k = 0; k < 4; k++) klatka(false, 450);
                klatka(false);
                // (6.12) pieczęć „Nakarm” jest tylko bez zapasów w krypcie
                if (!Przyciski.KsiegaZwinieta) Assert.Equal(!Zapasy.Aktywne(gra.sim), gra.miejscePolaKsiegi("nakarm") != null);
                // (7.12) plakietka racji — tylko tam, gdzie są racje
                if (!Przyciski.KsiegaZwinieta) Assert.Equal(Racje.Aktywne(gra.sim), gra.miejscePolaKsiegi("racje") != null);
                foreach (var rola in new[] { "robotnik", "pobozny", "rycerz" }) Assert.NotNull(gra.miejscePolaDruzyny("rola", rola));
                if (i == 0) { var kat = Path.Combine(Sciezka.Testy, "wyniki"); Directory.CreateDirectory(kat); Assert.True(p.ZapiszPng(Path.Combine(kat, $"ksiega-ekran-{W}x{H}.png"))); }
                double ax = (i % kol) * cw, ay = (i / kol) * (ch + podpis);
                arkusz.drawImage(p, cx0, cy0, cw, ch, ax, ay + podpis, cw, ch);
                arkusz.font = "15px \"Trzewia Tekst\", serif"; arkusz.fillStyle = "rgba(230,214,186,0.9)"; arkusz.textAlign = "left";
                arkusz.fillText(stany[i].nazwa, ax + 10, ay + 18);
            }
            var katalog = Path.Combine(Sciezka.Testy, "wyniki");
            Directory.CreateDirectory(katalog);
            Assert.True(arkusz.ZapiszPng(Path.Combine(katalog, $"ksiega-{W}x{H}.png")));
        }
        finally { Krag.Ustaw(false); Przyciski.KsiegaZwinieta = false; }
    }

    static double GoraKrewMax() => Trzewia.Nastawy.NastawyGora.GORA.krewMax;
}
