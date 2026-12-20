using Trzewia.Aplikacja;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// 1.12 (prośba użytkownika: „po kliknięciu w jakąś postać domyślnie ma być włączony tryb kontrolowania jej i używania
/// wtedy każdej z perek danej postaci; można przełączać widok okna postaci i samodzielnego kontrolowania klikając Q”):
/// klik w postać na mapie = sterowanie nią od razu; Q przełącza na jej okno i z powrotem; WASD i strzałki ją prowadzą
/// (i nie zaznaczają ról), cyfry wybierają jej możliwości z paska sterowania; puszczony klawisz — staje. Ramka, medalion
/// roli i Shift+klik zaznaczają jak dawniej (okno postaci). Zrzut paska: testy/wyniki/sterowanie.png.
/// </summary>
public class SterowanieTesty
{
    readonly ITestOutputHelper wyj;
    public SterowanieTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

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
        readonly Dictionary<string, Ekran> ekrany = new();
        public void idz(string nazwa, object? dane = null) { }
        public void zarejestruj(Ekran ekran) => ekrany[ekran.nazwa] = ekran;
        public Ekran? ekran(string nazwa) => ekrany.TryGetValue(nazwa, out var e) ? e : null;
    }

    const int W = 1366, H = 820;

    /// <summary>Partia Dante's Inferno bez filmu; samouczkowy podsłuch wyłącza auto-pauzę i karty sytuacji (także dla PanelDolnyTesty).</summary>
    internal sealed class Partia : IDisposable
    {
        public readonly PlotnoSkia p = new PlotnoSkia(W, H);
        public readonly EkranGry gra;
        public readonly List<ZdarzenieGry> zdarzenia = new();
        double teraz = 1000;

        public Partia(double ziarno = 5)
        {
            Gospodarz.Dane = new DaneZFolderu(Path.Combine(Sciezka.Testy, "..", "dane"));
            Plotno.Fabryka ??= new FabrykaSkia();
            SettingsStore.ustawienia.rycinaWWatku = false;
            Fonts.zaladujKroje();
            var app = new Kontekst { ctx = p, w = W, h = H };
            gra = new EkranGry(app);
            app.zarejestruj(gra);
            gra.wejdz("samouczek");
            gra.nowaGra(ziarno, zWstepem: false);
            gra.nasluch = z => zdarzenia.Add(z);
            klatki(5, true);
        }

        public void klatka(bool rysuj)
        {
            teraz += 1000.0 / 60;
            gra.krok(1000.0 / 60, teraz);
            if (rysuj) { p.setTransform(1, 0, 0, 1, 0, 0); gra.rysuj(p, W, H, teraz); }
        }

        public void klatki(int n, bool rysujOstatnia = false) { for (int i = 0; i < n; i++) klatka(rysujOstatnia && i == n - 1); }

        /// <summary>Klik lewym przyciskiem w postać (kamera najpierw na niej — trafia się w nią, nie w interfejs).</summary>
        public void kliknij(Creature c, bool shift = false)
        {
            gra.pokazMiejsce(c.x, c.y, 24);
            klatka(true);
            // (20.12) pod ziemią postać stoi w głębi (ChodWGlab) — klik tam, gdzie ją widać
            var (ex, ey, _) = Glebia3D.przyPostaci(gra.cam, c, c.x, c.y + 0.25);
            double x = gra.plate.x + ex, y = gra.plate.y + ey;
            gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 1, shiftKey = shift, pointerType = "mouse" }, Faza.dol);
            gra.dotyk(new Wskaznik { clientX = x, clientY = y, button = 0, buttons = 0, shiftKey = shift, pointerType = "mouse" }, Faza.gora);
        }

        public void wcisnij(string key, string code = "", bool repeat = false) =>
            gra.klawisz(Keybinds.akcjaDlaKlawisza(key), new Klawisz { key = key, code = code, repeat = repeat });

        public void pusc(string key, string code = "") => gra.klawiszPuszczony(new Klawisz { key = key, code = code });

        public void Dispose() { p.Dispose(); }
    }

    static Creature Pierwszy(Sim sim, string rola) => sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == rola);

    [Fact]
    public void KlikWPostacToSterowanieAQPrzelaczaNaOkno()
    {
        using var t = new Partia();
        var c = Pierwszy(t.gra.sim, "pobozny");
        t.kliknij(c);
        Assert.True(t.gra.sterujesz, "klik w postać — sterowanie od razu");
        Assert.Equal(new[] { c.id }, t.gra.zaznaczeni.ToArray());
        Assert.Contains(t.zdarzenia, z => z.typ == "sterowanie" && z.stoi);
        t.klatka(true);
        // pasek sterowania: przycisk okna i możliwości postaci (te same nazwy co w oknie)
        Assert.NotNull(t.gra.poleOkna("okno"));
        foreach (var m in OknoPostaci.mozliwosciPostaci(t.gra.sim, new List<Creature> { c }).Take(9)) Assert.NotNull(t.gra.poleOkna(m.akcja));

        // Q — okno postaci (zaznaczenie zostaje), drugi raz Q — znów sterowanie
        t.wcisnij("q");
        Assert.False(t.gra.sterujesz);
        Assert.Equal(new[] { c.id }, t.gra.zaznaczeni.ToArray());
        t.klatka(true);
        Assert.NotNull(t.gra.poleOkna("steruj"));
        Assert.Null(t.gra.poleOkna("okno"));
        t.wcisnij("q");
        Assert.True(t.gra.sterujesz);

        // przycisk „okno postaci” na pasku robi to samo, co Q
        t.klatka(true);
        var okno = t.gra.poleOkna("okno")!;
        t.gra.dotyk(new Wskaznik { clientX = okno.x + okno.w / 2, clientY = okno.y + okno.h / 2, button = 0, buttons = 1, pointerType = "mouse" }, Faza.dol);
        t.gra.dotyk(new Wskaznik { clientX = okno.x + okno.w / 2, clientY = okno.y + okno.h / 2, button = 0, buttons = 0, pointerType = "mouse" }, Faza.gora);
        Assert.False(t.gra.sterujesz);

        // Esc — odznacza i kończy sterowanie
        t.wcisnij("q");
        Assert.True(t.gra.sterujesz);
        t.wcisnij("Escape");
        Assert.False(t.gra.sterujesz);
        Assert.Empty(t.gra.zaznaczeni);
    }

    [Fact]
    public void ZaznaczenieBezKlikuWPostacToOkno()
    {
        using var t = new Partia();
        var sim = t.gra.sim;
        // medalion roli (klawisz) — okno grupy, bez sterowania
        t.wcisnij("s");
        Assert.False(t.gra.sterujesz);
        Assert.True(t.gra.zaznaczeni.Count > 0);
        // Q z grupą: przejmuje pierwszą zaznaczoną postać
        t.wcisnij("q");
        Assert.True(t.gra.sterujesz);
        Assert.Single(t.gra.zaznaczeni);
        // Shift+klik dokłada do grupy — to już okno, nie sterowanie
        var inny = sim.creatures.First(c => !c.dead && Lud.rolaPostaci(c) == "robotnik");
        t.kliknij(inny, shift: true);
        Assert.False(t.gra.sterujesz);
        Assert.Equal(2, t.gra.zaznaczeni.Count);
        // klik bez Shifta w postać — znów sterowanie, tylko nią
        t.kliknij(inny);
        Assert.True(t.gra.sterujesz);
        Assert.Equal(new[] { inny.id }, t.gra.zaznaczeni.ToArray());
    }

    [Fact]
    public void WsadProwadziPostacINieZaznaczaRol()
    {
        using var t = new Partia();
        var sim = t.gra.sim;
        var c = Pierwszy(sim, "rycerz");
        t.kliknij(c);
        Assert.True(t.gra.sterujesz);
        // A to tu krok w lewo, nie medalion robotników
        var przesuniecia = new List<string>();
        var ruszyl = false;
        foreach (var (key, code) in new[] { ("a", "KeyA"), ("d", "KeyD"), ("ArrowLeft", "ArrowLeft"), ("ArrowRight", "ArrowRight") })
        {
            var x0 = c.x;
            t.wcisnij(key, code);
            Assert.Equal(new[] { c.id }, t.gra.zaznaczeni.ToArray());
            Assert.True(t.gra.sterujesz);
            t.wcisnij(key, code, repeat: true);
            t.klatki(150, true);
            t.pusc(key, code);
            przesuniecia.Add($"{key}: {c.x - x0:+0.0;-0.0}");
            if (Math.Abs(c.x - x0) >= 1.5) { ruszyl = true; break; }
        }
        wyj.WriteLine(string.Join(", ", przesuniecia));
        Assert.True(ruszyl, $"rycerz nie ruszył się w żadną stronę ({string.Join(", ", przesuniecia)})");
        // puszczony klawisz: staje i czeka (rozkaz „idź” na miejscu, nie wraca do swoich zajęć)
        t.klatki(30);
        var x1 = c.x;
        t.klatki(120);
        Assert.True(Math.Abs(c.x - x1) < 1, $"po puszczeniu klawisza szedł dalej ({x1:F1} → {c.x:F1})");
        Assert.NotNull(c.polecenie);
        Assert.True(t.gra.sterujesz);
    }

    [Fact]
    public void GrabarzKujeWSkale()
    {
        using var t = new Partia();
        var sim = t.gra.sim;
        var w = sim.world;
        // grabarz, przy którym z którejś strony stoi lita skała do kucia
        foreach (var c in sim.creatures.Where(q => !q.dead && Lud.rolaPostaci(q) == "robotnik"))
        {
            double cx = Math.Floor(c.x), cy = Math.Floor(c.y);
            foreach (var (dx, key, code) in new[] { (-1, "ArrowLeft", "ArrowLeft"), (1, "ArrowRight", "ArrowRight") })
            {
                // idzie w stronę skały, aż na nią trafi — wtedy kuje (kafel znika)
                var skala = Enumerable.Range(1, 12).Select(k => cx + dx * k).FirstOrDefault(x => w.solid(x, cy) && w.hardness(x, cy) > 0, -1);
                if (skala < 0) continue;
                t.kliknij(c);
                Assert.True(t.gra.sterujesz);
                t.wcisnij(key, code);
                for (int i = 0; i < 1500 && w.solid(skala, cy); i++) t.klatka(i % 300 == 299);
                t.pusc(key, code);
                wyj.WriteLine($"grabarz #{c.id}: skała ({skala}, {cy}) {(w.solid(skala, cy) ? "stoi" : "wykuta")}, x {cx} → {c.x:F1}");
                Assert.False(w.solid(skala, cy), "trzymając kierunek na skałę, grabarz jej nie wykuł");
                return;
            }
        }
        Assert.Fail("żaden grabarz nie ma obok siebie skały w poziomie");
    }

    [Fact]
    public void CyfryToMozliwosciPostaci()
    {
        using var t = new Partia();
        var sim = t.gra.sim;
        var c = Pierwszy(sim, "pobozny");
        t.kliknij(c);
        var lista = OknoPostaci.mozliwosciPostaci(sim, new List<Creature> { c });
        var n = lista.FindIndex(m => m.akcja == "zaInnych");
        Assert.True(n >= 0 && n < 9, "mnich ma „Módl się za innych”");
        var wiadra = sim.lud.wiadra?.lista.Count ?? 0;
        t.wcisnij((n + 1).ToString());
        // cyfra to możliwość postaci (tu: modlitwa za innych), a nie „Nakarm” (1) czy ryt
        Assert.True(c.polecenie?.zaInnych == true, "cyfra nie wybrała możliwości z paska");
        Assert.Equal(wiadra, sim.lud.wiadra?.lista.Count ?? 0);
        Assert.True(t.gra.sterujesz);
        // zrzut paska sterowania (z dymkiem nad możliwością pod kursorem)
        t.klatka(true);
        var pole = t.gra.poleOkna(lista[0].akcja)!;
        t.gra.dotyk(new Wskaznik { clientX = pole.x + pole.w / 2, clientY = pole.y + pole.h / 2, button = -1, buttons = 0, pointerType = "mouse" }, Faza.ruch);
        t.wcisnij("ArrowLeft", "ArrowLeft");
        t.klatki(20, true);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        Assert.True(t.p.ZapiszPng(Path.Combine(katalog, "sterowanie.png")));
        t.pusc("ArrowLeft", "ArrowLeft");
    }
}
