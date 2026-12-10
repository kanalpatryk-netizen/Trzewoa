using SkiaSharp;
using Trzewia.Plotna;
using Trzewia.Rysunek.Ludzie;
using Trzewia.Skia;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// Podgląd kopania z bliska (cały ekran gry): partia Dante's Inferno biegnie, aż grabarz zacznie kuć, a potem kamera
/// staje przy nim i co chwilę robi zrzut. Uruchamia się tylko z TRZEWIA_PODGLAD=1 (testy/wyniki/kopanie-*.png).
/// Nastawy z otoczenia: TRZEWIA_KLATKI (ile klatek gry przed zrzutami), TRZEWIA_CO (co ile klatek zrzut), TRZEWIA_ZOOM,
/// TRZEWIA_STARE=1 (dawne kucie kaflami, do porównania), TRZEWIA_KAFLE=1 (wypisuje doły, kupki i kafle przy grabarzu).
/// </summary>
public class PodgladKopania
{
    readonly ITestOutputHelper wyj;
    public PodgladKopania(ITestOutputHelper wyj) { this.wyj = wyj; }

    [Fact]
    public void Zrzuty()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        var klatek = int.Parse(Environment.GetEnvironmentVariable("TRZEWIA_KLATKI") ?? "3000");
        var bylo = KopanieZiemi.Wlaczone;
        if (Environment.GetEnvironmentVariable("TRZEWIA_STARE") == "1") KopanieZiemi.Wlaczone = false;
        try { ZrzutyGry(klatek); } finally { KopanieZiemi.Wlaczone = bylo; }
    }

    void ZrzutyGry(int klatek)
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        // bot gra za gracza (rozkazy kucia drogi wiernych)
        for (int i = 0; i < klatek; i++)
        {
            t.klatka(false);
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
        }
        var n = 0;
        for (int i = 0; i < 4800 && n < 8; i++)
        {
            t.klatka(false);
            if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny");
            if (i % int.Parse(Environment.GetEnvironmentVariable("TRZEWIA_CO") ?? "600") != 0) continue;
            // grabarz przy kafla w połowie kucia — tam widać bryły, które już odpadły
            var w = sim.world;
            var c = sim.creatures.Where(k => !k.dead && Lud.rolaPostaci(k) == "robotnik")
                .OrderByDescending(k => k.kopFaza is "laduje" or "wysypuje" or "wiesza" or "przygotowuje" or "zdejmuje")
                .ThenByDescending(k => w.kucie.Any(kv => Math.Abs(kv.Key % w.w - k.x) < 2 && Math.Abs(Math.Floor(kv.Key / w.w) - k.y) < 3 && kv.Value > 0.25 && kv.Value < 0.8))
                .ThenByDescending(k => k.kujeT).FirstOrDefault();
            if (c == null) continue;
            // co drugi zrzut: dół na urobek (jeśli jest)
            var dol = n % 2 == 1 ? KopanieZiemi.doly(sim).FirstOrDefault() : null;
            if (dol != null) t.gra.pokazMiejsce(dol.x + dol.w / 2, dol.y + 1, 34);
            else t.gra.pokazMiejsce(c.x, c.y, double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_ZOOM") ?? "34", System.Globalization.CultureInfo.InvariantCulture));
            t.klatki(3, true);
            var plik = Path.Combine(katalog, $"kopanie-{n++}.png");
            t.p.ZapiszPng(plik);
            wyj.WriteLine($"{plik}: tik {sim.tick}, grabarz ({c.x:F1}, {c.y:F1}), kuje {sim.tick - c.kujeT} tików temu, faza {c.kopFaza ?? "-"}, kosz {c.kosz ?? 0}"
                + (dol != null ? $", dół ({dol.x},{dol.y}) {dol.w}×{dol.h} gotowy={dol.gotowe} urobek={dol.urobek ?? 0:F1}/{KopanieZiemi.pojemnosc(dol)} wał={dol.wal ?? 0:F1}" : "")
                + $", kupek {sim.lud.kopanie?.kupki.Count ?? 0}, pochodni {sim.lud.kopanie?.pochodnie.Count ?? 0}"
                + $", na ekranie ({t.gra.plate.x + t.gra.cam.toScreenX(c.x):F0}, {t.gra.plate.y + t.gra.cam.toScreenY(c.y):F0}) zoom {t.gra.cam.zoom:F0}");
            if (Environment.GetEnvironmentVariable("TRZEWIA_KAFLE") == "1")
            {
                foreach (var d in KopanieZiemi.doly(sim)) wyj.WriteLine($"  dół {d.id} ({d.x},{d.y}) {d.w}×{d.h} kier {d.kier} gotowy={d.gotowe} urobek={d.urobek ?? 0:F1} wał={d.wal ?? 0:F1}");
                foreach (var k in sim.lud.kopanie?.kupki ?? new()) wyj.WriteLine($"  kupka ({k.x},{k.y}) ziemia {k.ziemia:F1} kamień {k.kamien:F1}");
            }
            if (Environment.GetEnvironmentVariable("TRZEWIA_KAFLE") == "1")
                for (int yy = (int)c.y - 3; yy <= (int)c.y + 4; yy++)
                {
                    var sb = new System.Text.StringBuilder();
                    for (int xx = (int)c.x - 8; xx <= (int)c.x + 2; xx++)
                    {
                        var ii = (int)w.idx(xx, yy);
                        sb.Append(((int)w.get(xx, yy)).ToString("00") + (w.kucie.TryGet(ii, out var kk) ? $"k{kk:F1}" : "    ") + " ");
                    }
                    wyj.WriteLine($"  y{yy}: {sb}");
                }
        }
    }

    /// <summary>Menu „Budowa” z dołem na urobek (testy/wyniki/menu-budowy.png). Tylko z TRZEWIA_PODGLAD=1.</summary>
    [Fact]
    public void MenuBudowy()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        using var t = new SterowanieTesty.Partia();
        t.klatki(60);
        t.gra.ustawSzablon("dol");
        t.klatki(30, true);
        var katalog = Path.Combine(Sciezka.Testy, "wyniki");
        Directory.CreateDirectory(katalog);
        t.p.ZapiszPng(Path.Combine(katalog, "menu-budowy.png"));
    }

    /// <summary>
    /// Bryły kutego kafla z bliska: w litej skale i w ziemi wykuta komora, a w jej ścianie kafle w różnym stopniu kucia
    /// (0,15 … 0,9) — sama rycina (testy/wyniki/bryly-*.png). Tylko z TRZEWIA_PODGLAD=1.
    /// </summary>
    [Fact]
    public void Bryly()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        var bylKrag = Krag.Wlaczony;
        Krag.Ustaw(true);
        try
        {
            var sim = new Sim(12);
            var w = sim.world;
            var katalog = Path.Combine(Sciezka.Testy, "wyniki");
            Directory.CreateDirectory(katalog);
            foreach (var (nazwa, mat, y0) in new[] { ("skala", T.ROCK, 90), ("ziemia", T.SOIL, 60) })
            {
                int x0 = 40;
                var kucie = new Dictionary<int, float>();
                for (int y = y0 - 4; y <= y0 + 6; y++)
                    for (int x = x0 - 4; x <= x0 + 14; x++)
                    {
                        var i = (int)w.idx(x, y);
                        w.tile.d[i] = (byte)mat;
                        w.ever.d[i] = 1; w.lastSeen.d[i] = (int)sim.tick; w.mem.d[i] = (byte)mat;
                    }
                // komora 10×2, nad nią strop; ściana z prawej i podłoga kute w różnym stopniu
                for (int y = y0; y <= y0 + 1; y++) for (int x = x0; x < x0 + 10; x++) w.tile.d[(int)w.idx(x, y)] = T.AIR;
                double[] st = { 0.15, 0.3, 0.45, 0.6, 0.75, 0.9 };
                for (int n = 0; n < 6; n++) kucie[(int)w.idx(x0 + 1 + n, y0 + 2)] = (float)st[n];
                kucie[(int)w.idx(x0 + 10, y0)] = 0.35f; kucie[(int)w.idx(x0 + 10, y0 + 1)] = 0.7f;
                foreach (var kv in kucie) w.kucie.set(kv.Key, kv.Value);
                var e = new Engraver();
                e.resize(900, 420, 1);
                e.zrodla = new double[] { x0 + 5, y0 + 1, 9, 1, 3 };
                e.rowne = Grzbiet.rowneW(w);
                e.kucie = Odlamki.Zdjecie(w);
                var kam = new KameraRyciny(x0 + 5, y0 + 1.5, 60, 900, 420);
                e.rebuild(w, sim.tick, kam, 1000);
                using var img = SKImage.FromPixelCopy(new SKImageInfo(e.aw, e.ah, SKColorType.Rgba8888, SKAlphaType.Unpremul), e.dane, e.aw * 4);
                using var dane = img.Encode(SKEncodedImageFormat.Png, 100);
                var plik = Path.Combine(katalog, $"bryly-{nazwa}.png");
                File.WriteAllBytes(plik, dane.ToArray());
                wyj.WriteLine(plik + $" ({e.aw}×{e.ah}, wpisów kucia {e.kucie?.Count})");
            }
        }
        finally { Krag.Ustaw(bylKrag); }
    }

    /// <summary>Tablica nowych póz grabarza przy kopaniu (testy/wyniki/pozy-kopania.png) — po 8 klatek każdej animacji.</summary>
    [Fact]
    public void Pozy()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1") return;
        Plotno.Fabryka ??= new FabrykaSkia();
        var nazwy = new[] { "przygotowuje", "wiesza", "laduje", "wysypuje", "stoi-kosz", "idzie-kosz", "kopie-kosz", "wspina-kosz", "kuca-idzie-kosz", "schody-gora-kosz" };
        const int K = 8, W = 130, H = 150; const double h = 80;
        using var p = new PlotnoSkia(W * K, H * nazwy.Length);
        p.fillStyle = "rgb(214,200,176)"; p.fillRect(0, 0, W * K, H * nazwy.Length);
        var s = new Stroj { rola = "robotnik", wzor = 3 };
        for (int a = 0; a < nazwy.Length; a++)
            for (int i = 0; i < K; i++)
            {
                var kl = Animacje.Klatka(s, nazwy[a], (i + 0.5) / K);
                p.setTransform(1, 0, 0, 1, 0, 0);
                p.translate(i * W + W * 0.45, a * H + H * 0.82);
                Postac.Rysuj(p, h, kl.p, kl.r, s);
            }
        var plik = Path.Combine(Sciezka.Testy, "wyniki", "pozy-kopania.png");
        Directory.CreateDirectory(Path.GetDirectoryName(plik)!);
        p.ZapiszPng(plik);
        wyj.WriteLine(plik);
    }
}
