using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Skia;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (20.12, próba) Film poglądowy: cała gra w głębi jak taras — sala startowa, kopanie, zejście szybem, pieczęć,
/// walka na tarasie, ofiara. Klatki JPEG 1280×720 do testy/wyniki/film-glebi/SCENA/ (TRZEWIA_FILM=1, wybór scen:
/// TRZEWIA_SCENY=A,B,...). Film składa się ffmpeg-iem.
/// </summary>
public class FilmGlebi
{
    readonly ITestOutputHelper wyj;
    public FilmGlebi(ITestOutputHelper wyj) { this.wyj = wyj; }
    const int VW = 1280, VH = 720;

    sealed class Dane : Rdzen.IDaneGry
    {
        readonly string folder;
        public Dane(string folder) { this.folder = folder; }
        public Stream? Otworz(string s) { var p = Path.Combine(folder, s.Replace('/', Path.DirectorySeparatorChar)); return File.Exists(p) ? File.OpenRead(p) : null; }
    }

    static void krok(Sim sim) { sim.step(); if (sim.tick % Bot.BOT_CO == 0) Bot.ruchBota(sim, "rozsadny"); }
    static void doTiku(Sim sim, double tik) { while (sim.tick < tik && sim.ending == null) krok(sim); }

    sealed class Nagrywarka
    {
        readonly PlytaSwiata plyta = new PlytaSwiata();
        readonly PlotnoSkia p = new PlotnoSkia(VW, VH);
        readonly string katalog;
        int n;
        public double x, y, zoom;
        bool pierwsza = true;
        public Nagrywarka(string katalog) { this.katalog = katalog; Directory.CreateDirectory(katalog); plyta.rycina.resize(VW, VH); }

        public void Klatka(Sim sim, double tx, double ty, double tz, string podpis, bool hud = false, double gladko = 0.08)
        {
            if (pierwsza) { x = tx; y = ty; zoom = tz; pierwsza = false; }
            else { x += (tx - x) * gladko; y += (ty - y) * gladko; zoom += (tz - zoom) * gladko; }
            var cam = new Camera(VW, VH) { x = x, y = y, zoom = zoom };
            cam.clamp(sim.world.w, sim.world.h);
            var teraz = 5000 + n * 1000.0 / 30;
            plyta.rycina.klatka(sim, cam, teraz, true);
            p.setTransform(1, 0, 0, 1, 0, 0);
            p.fillStyle = "#000"; p.fillRect(0, 0, VW, VH);
            plyta.Rysuj(p, sim, cam, teraz, false, 0.5);
            if (hud) HudCerbera.rysuj(p, sim, cam, new Plate { x = 0, y = 0, w = VW, h = VH }, teraz);
            // podpis sceny przez pierwsze 3 s
            if (n < 100)
            {
                var a = Math.Min(1, Math.Min(n / 15.0, (100 - n) / 20.0));
                p.save();
                p.globalAlpha = a;
                p.font = $"italic 30px {Ink.SERIF}"; p.textAlign = "left"; p.textBaseline = "bottom";
                p.fillStyle = "rgba(0,0,0,0.6)"; p.fillText(podpis, 42, VH - 38);
                p.fillStyle = "rgb(232,206,160)"; p.fillText(podpis, 40, VH - 40);
                p.restore();
            }
            Assert.True(p.ZapiszJpg(Path.Combine(katalog, $"k{n:D5}.jpg"), 90));
            n++;
        }
    }

    static Creature? postac(Sim sim, string rola) => sim.creatures.FirstOrDefault(c => !c.dead && Lud.rolaPostaci(c) == rola);

    [Fact]
    public void Nagraj()
    {
        if (Environment.GetEnvironmentVariable("TRZEWIA_FILM") != "1") return;
        Rdzen.Gospodarz.Dane = new Dane(Path.Combine(Sciezka.Testy, "..", "dane"));
        Plotno.Fabryka ??= new FabrykaSkia();
        Rdzen.SettingsStore.ustawienia.rycinaWWatku = false;
        // jasność z ustawień gry na najwyższą (suwak „Jasność”, 1,8) — żeby w mroku było widać ściany
        Rdzen.SettingsStore.ustawienia.jasnosc = 1.8;
        Fonts.zaladujKroje();
        var sceny = (Environment.GetEnvironmentVariable("TRZEWIA_SCENY") ?? "A,B,C,D,E,F").Split(',');
        var baza = Path.Combine(Sciezka.Testy, "wyniki", "film-glebi");
        const int S = 30;

        if (sceny.Contains("A"))
        {
            // sala startowa: szóstka przy ołtarzu, kamera powoli się zbliża
            var sim = new Sim(3); doTiku(sim, 900);
            var r = new Nagrywarka(Path.Combine(baza, "A"));
            var s = sim.world.salaStart;
            for (int i = 0; i < 8 * S; i++) { krok(sim); krok(sim); r.Klatka(sim, s.x + 2 - i * 0.012, s.y - 2.5, 15 + i * 0.025, "Sala startowa", gladko: 1); }
        }
        if (sceny.Contains("B"))
        {
            // grabarz kuje korytarz (kamera za nim)
            var sim = new Sim(3); doTiku(sim, 15000);
            var r = new Nagrywarka(Path.Combine(baza, "B"));
            var c = postac(sim, "robotnik")!;
            for (int i = 0; i < 9 * S; i++) { for (int k = 0; k < 3; k++) krok(sim); r.Klatka(sim, c.x, c.y - 1.5, 24, "Grabarze kopią w ciemności"); }
        }
        if (sceny.Contains("C"))
        {
            // mnich schodzi korytarzami (kamera za nim)
            var sim = new Sim(3); doTiku(sim, 40000);
            var r = new Nagrywarka(Path.Combine(baza, "C"));
            var c = postac(sim, "pobozny")!;
            for (int i = 0; i < 9 * S; i++) { for (int k = 0; k < 3; k++) krok(sim); r.Klatka(sim, c.x, c.y - 1.5, 22, "Korytarze i szyby w głąb"); }
        }
        if (sceny.Contains("D"))
        {
            // mnisi przy pieczęci: modlitwa, pieczęć pęka
            var sim = new Sim(3);
            while (sim.ending == null && sim.tick < 200000 && (sim.lud.pomnik?.faza ?? "stoi") == "stoi") krok(sim);
            var tikP = sim.tick;
            wyj.WriteLine($"pieczęć pęka w tiku {tikP}");
            var sim2 = new Sim(3); doTiku(sim2, tikP - 600);
            var r = new Nagrywarka(Path.Combine(baza, "D"));
            var m = Pomnik.miejscePomnika(sim2);
            for (int i = 0; i < 13 * S; i++) { krok(sim2); krok(sim2); r.Klatka(sim2, m.x, m.y - 3, 22, "Krypta: mnisi kruszą pieczęć"); }
        }
        if (sceny.Contains("E"))
        {
            // walka na tarasie (jak PodgladTarasu): rycerz i grabarze przed jaskinią, Cerber wypada
            var sim = PodgladTarasu.Przewin(3, 6000);
            var p = Zapasy.powierzchnia(sim);
            var jx = TarasKregu.jaskiniaX(sim);
            var lud = sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null && Lud.rolaPostaci(c) != "pobozny").Take(3).ToList();
            for (var i = 0; i < lud.Count; i++)
            {
                var c = lud[i];
                Polecenia.przerwij(sim, c);
                c.taras = "chodzi"; c.poTrupa = null;
                TarasKregu.postaw(sim, c, jx + 6 + i * 2.2, TarasKregu.GLEB * 0.45 + i * 1.5);
                c.polecenie = new Polecenie { typ = "taras", x = c.x, y = World.SURFACE_Y - 1, g = c.gl, od = sim.tick, na = true };
            }
            p.czujnosc = 0.6;
            var r = new Nagrywarka(Path.Combine(baza, "E"));
            for (int i = 0; i < 14 * S; i++)
            {
                if (i == 60) p.czujnosc = 1;
                krok(sim); krok(sim);
                var cx = p.faza == "jaskinia" ? jx + 3 : p.x + 2;
                var cy = p.faza == "jaskinia" ? TarasKregu.yNaTarasie(sim, jx, TarasKregu.GLEB * 0.5) - 2 : TarasKregu.yNaTarasie(sim, p.x, p.g) - 2;
                r.Klatka(sim, cx, cy, 22, "Taras: Cerber wybiega z jaskini", hud: true, gladko: 0.05);
            }
        }
        if (sceny.Contains("F"))
        {
            // ofiara z łbów na ołtarzu na dnie i zapadanie ziemi (jak PodgladOfiary)
            var sim = new Sim(8);
            while (sim.ending == null && sim.tick < 45 * 7200 && sim.lud.pomnik?.faza != "otwarty") krok(sim);
            var p = Zapasy.powierzchnia(sim);
            p.sciete = new List<double>(CerberTarasu.KOLEJNOSC.Select(n => (double)n));
            p.scieteTik = new List<double> { sim.tick, sim.tick, sim.tick };
            p.hp = 0; p.faza = "martwy"; p.od = sim.tick;
            while (sim.ending == null && sim.lud.pomnik?.faza != "ofiara" && sim.tick < 60 * 7200) krok(sim);
            var m = Pomnik.miejscePomnika(sim);
            var r = new Nagrywarka(Path.Combine(baza, "F"));
            var s = sim.lud.pomnik!;
            for (int i = 0; i < 18 * S && sim.ending == null; i++)
            {
                for (int k = 0; k < 5; k++) krok(sim);
                r.Klatka(sim, m.x, m.y - 2.5, 22, "Ołtarz na dnie: ofiara z trzech łbów");
                if (s.faza == "zapada" && sim.tick - s.od > 560) break;
            }
        }
    }
}
