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

    /// <summary>
    /// Film z kopania (klatki JPEG do złożenia ffmpegiem): menu „Budowa” z dołem na urobek, a potem kamera idzie za
    /// pracującym grabarzem — narzędzia, pochodnia na ścianie, kucie, łopata, kosz, dół — z podpisem, co robi. Nudne
    /// odcinki (chodzenie, jedzenie) lecą szybciej. Tylko z TRZEWIA_PODGLAD=1 i TRZEWIA_FILM=katalog (klatki k00000.jpg…);
    /// TRZEWIA_FILM_MIN — ile minut gry (domyślnie 6).
    /// </summary>
    [Fact]
    public void Film()
    {
        var katalog = Environment.GetEnvironmentVariable("TRZEWIA_FILM");
        if (Environment.GetEnvironmentVariable("TRZEWIA_PODGLAD") != "1" || string.IsNullOrEmpty(katalog)) return;
        Directory.CreateDirectory(katalog);
        foreach (var f in Directory.GetFiles(katalog, "k*.jpg")) File.Delete(f);
        var minut = double.Parse(Environment.GetEnvironmentVariable("TRZEWIA_FILM_MIN") ?? "6", System.Globalization.CultureInfo.InvariantCulture);
        // zegar sceny zamiast zegara komputera: komunikaty gry gasną po swoim czasie, a nie po czasie liczenia klatek
        double zegar = 1000;
        var bylZegar = Trzewia.Rdzen.Wydajnosc.Zegar;
        Trzewia.Rdzen.Wydajnosc.Zegar = () => zegar;
        try { NagrajFilm(katalog, minut, () => zegar += 1000.0 / 60); }
        finally { Trzewia.Rdzen.Wydajnosc.Zegar = bylZegar; }
    }

    void NagrajFilm(string katalog, double minut, Action tyk)
    {
        using var t = new SterowanieTesty.Partia();
        var sim = t.gra.sim;
        int nr = 0;
        void zapisz(string podpis, double tempo)
        {
            PodpisFilmu(t.p, podpis, tempo);
            t.p.ZapiszJpg(Path.Combine(katalog, $"k{nr++:D5}.jpg"), 90);
        }
        void bot() { tyk(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }

        // 1. menu „Budowa”: dół na urobek (3 s)
        t.gra.ustawSzablon("dol");
        for (int i = 0; i < 180; i++)
        {
            t.klatka(i % 2 == 1); tyk();
            if (i % 2 == 1) zapisz("Menu „Budowa” — nowy plan: dół na urobek. Tu grabarze będą wysypywać ziemię z kopania.", 1);
        }
        t.gra.ustawSzablon(null);
        t.gra.ui.say("");
        t.gra.przelaczPanelDolny();
        t.klatki(40);

        // 2. do pierwszego grabarza, który bierze się do pracy (bez zapisu)
        bool pracuje(Creature c) => !c.dead && Lud.rolaPostaci(c) == "robotnik" && (c.kopFaza != null || sim.tick - (c.kujeT ?? -1e9) < 240);
        Creature? kto = null;
        for (int i = 0; i < 20000 && kto == null; i++)
        {
            t.klatka(false); bot();
            kto = sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == "robotnik" && c.kopFaza != null);
        }
        Assert.NotNull(kto);
        t.gra.cam.maxZoom = 50;
        const double ZOOM = 46;
        double kx = kto!.x, ky = kto.y - 0.4;
        var koniec = sim.tick + minut * 7200;
        double licznik = 0, kucieKlatek = 0;
        string? poprzednia = null;
        while (sim.tick < koniec && nr < 30 * 240 && sim.ending == null)
        {
            // śledzony nie pracuje (je, idzie z jedzeniem), a inny tak — kamera przechodzi do tego, który pracuje
            if (kto == null || !pracuje(kto))
            {
                var inny = sim.creatures.FirstOrDefault(pracuje);
                if (inny != null) kto = inny;
                else if (kto == null || kto.dead || Lud.rolaPostaci(kto) != "robotnik") kto = sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == "robotnik");
            }
            if (kto == null) break;
            var faza = kto.kopFaza;
            var kuje = faza == null && sim.tick - (kto.kujeT ?? -1e9) < 40;
            var dol = kuje && kto.kujeX != null && kto.kujeY != null ? KopanieZiemi.dolKafla(sim, sim.world.idx(kto.kujeX.Value, kto.kujeY.Value)) : null;
            var (podpis, tempo) = faza switch
            {
                "przygotowuje" => ("Przygotowuje narzędzia: wbija pochodnię w ziemię, bierze kosz na plecy, kilof i łopatę", 1.0),
                "wiesza" => ("Osadza pochodnię w żelaznym uchwycie na ścianie — od teraz świeci ona, a nie on", 1.0),
                "laduje" => ($"Ładuje urobek łopatą do kosza ({Math.Floor(kto.kosz ?? 0)} z {KopanieZiemi.KOSZ} miar)", 1.0),
                "niesie" => ("Niesie pełny kosz do dołu na urobek", 3.0),
                "wysypuje" => ("Wysypuje urobek z kosza do dołu", 1.0),
                "wraca" => (poprzednia == "zdejmuje" || (poprzednia?.StartsWith("Niesie pochodnię") ?? false) ? "Niesie pochodnię bliżej przodka" : "Wraca z pustym koszem do przodka", 3.0),
                "po-pochodnie" => ("Światło pochodni nie sięga już przodka — wraca po nią", 3.0),
                "zdejmuje" => ("Wyjmuje pochodnię z uchwytu na ścianie", 1.0),
                "czeka" => ("Nie ma gdzie wysypać urobku — czeka, aż będzie dół", 4.0),
                _ when dol != null => ("Kopie dół na urobek — ziemia z samego dołu idzie na wał przy krawędzi", kucieKlatek < 240 ? 1.0 : 3.0),
                _ when kuje => ("Kuje — skała odpada bryłami, kawałek po kawałku, a urobek sypie się pod nogi", kucieKlatek < 360 ? 1.0 : 3.0),
                _ when kto.job == Job.DIG => ("Idzie do przodka", 4.0),
                _ => (string.IsNullOrEmpty(kto.zamiar) ? "…" : char.ToUpperInvariant(kto.zamiar[0]) + kto.zamiar[1..], 12.0),
            };
            if (faza == "wraca" && poprzednia != null && (poprzednia.StartsWith("Zdejmuje") || poprzednia.StartsWith("Niesie pochodnię"))) podpis = "Niesie pochodnię bliżej przodka";
            // kamera: łagodnie za nim, trochę nad nim (żeby było widać ścianę z pochodnią)
            kx += (kto.x - kx) * 0.05; ky += (kto.y - 0.4 - ky) * 0.05;
            licznik++;
            var klatkaFilmu = licznik >= 2 * tempo;
            if (klatkaFilmu) { licznik = 0; t.gra.pokazMiejsce(kx, ky, ZOOM); }
            t.klatka(klatkaFilmu); bot();
            if (klatkaFilmu)
            {
                if (kuje || dol != null) kucieKlatek++;
                zapisz(podpis, tempo);
                poprzednia = podpis;
            }
        }

        // 3. na koniec doły wzdłuż drogi wiernych z daleka (3 s)
        var ostatni = KopanieZiemi.doly(sim).LastOrDefault();
        if (ostatni != null)
        {
            t.gra.cam.maxZoom = 40;
            for (int i = 0; i < 180; i++)
            {
                if (i % 2 == 1) t.gra.pokazMiejsce(ostatni.x + ostatni.w / 2, ostatni.y - 2, 20);
                t.klatka(i % 2 == 1); bot();
                if (i % 2 == 1) zapisz("Doły na urobek przy drodze wiernych — pełny dół zasypuje się od dna i znika", 1);
            }
        }
        wyj.WriteLine($"klatek {nr}, tik {sim.tick}, doły {KopanieZiemi.doly(sim).Count()}");
    }

    /// <summary>Podpis filmu: ciemny pasek u góry z tym, co robi grabarz, i tempo w rogu.</summary>
    static void PodpisFilmu(PlotnoSkia p, string tekst, double tempo)
    {
        p.save();
        p.setTransform(1, 0, 0, 1, 0, 0);
        p.globalAlpha = 1; p.globalCompositeOperation = "source-over";
        p.font = $"600 25px {Ink.SERIF}";
        p.textAlign = "center"; p.textBaseline = "middle";
        var szer = p.measureText(tekst).width + 44;
        p.fillStyle = "rgba(12,8,6,0.78)";
        p.fillRect(683 - szer / 2, 14, szer, 46);
        p.strokeStyle = "rgba(214,170,96,0.7)"; p.lineWidth = 1.2;
        p.strokeRect(683 - szer / 2 + 0.5, 14.5, szer - 1, 45);
        p.fillStyle = "rgba(240,214,160,1)";
        p.fillText(tekst, 683, 38);
        if (tempo > 1)
        {
            p.font = $"600 22px {Ink.SERIF}";
            p.fillStyle = "rgba(12,8,6,0.78)"; p.fillRect(1366 - 92, 14, 78, 40);
            p.fillStyle = "rgba(240,214,160,1)"; p.fillText($"×{tempo:0}", 1366 - 53, 35);
        }
        p.restore();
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
