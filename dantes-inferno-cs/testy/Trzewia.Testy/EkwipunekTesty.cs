using System.Reflection;
using Trzewia.Symulacja;
using Xunit.Abstractions;

namespace Trzewia.Testy;

/// <summary>
/// (12.12) Ekwipunek postaci (Symulacja/Ekwipunek.cs): każdy z ludu ma broń i strój na 1. poziomie, a w skrzyni inne
/// stroje i broń swojej roli. Zestaw startowy niczego nie zmienia; cięższy strój spowalnia i szybciej głodzi, broń zmienia
/// siłę ciosu, strój — pancerz, kilof — tempo kucia. Kuźnia ulepsza przedmioty za żelazo; ekwipunek przeżywa zapis
/// i wskrzeszenie.
/// </summary>
public class EkwipunekTesty
{
    readonly ITestOutputHelper wyj;
    public EkwipunekTesty(ITestOutputHelper wyj) { this.wyj = wyj; }

    static List<Creature> ZLudu(Sim sim) => sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null && c.straznik != true).ToList();
    static Creature Pierwszy(Sim sim, string rola) => ZLudu(sim).First(c => Lud.rolaPostaci(c) == rola);
    static Przedmiot Rzecz(Creature c, string wzor) => Ekwipunek.ekwipunek(c).First(p => p.wzor == wzor);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KazdyMaZestawStartowyNaPierwszymPoziomie(bool laka)
    {
        var sim = laka ? new Sim(20261212, true) : new Sim(7);
        var lud = ZLudu(sim);
        Assert.NotEmpty(lud);
        foreach (var rola in new[] { "rycerz", "robotnik", "pobozny" }) Assert.Contains(lud, c => Lud.rolaPostaci(c) == rola);
        foreach (var c in lud)
        {
            var r = Lud.rolaPostaci(c)!;
            Assert.NotNull(c.ekw);
            foreach (var slot in Ekwipunek.SLOTY)
            {
                var z = Ekwipunek.zalozony(c, slot);
                Assert.NotNull(z);
                Assert.Equal(Ekwipunek.startowy(r, slot)!.id, z!.wzor);
                Assert.Single(c.ekw!, p => p.zalozony == true && Ekwipunek.wzor(p)!.slot == slot);
            }
            Assert.All(c.ekw!, p => Assert.Equal(1, p.poziom));
            Assert.All(c.ekw!, p => Assert.Equal(r, Ekwipunek.wzor(p)!.rola));
            // po parę dodatkowych zbroi albo szat (i broni) w skrzyni
            Assert.True(Ekwipunek.wSkrzyni(c).Count(p => Ekwipunek.wzor(p)!.slot == "stroj") >= 3, $"{r}: za mało strojów w skrzyni");
            Assert.True(Ekwipunek.wSkrzyni(c).Count(p => Ekwipunek.wzor(p)!.slot == "bron") >= 2, $"{r}: za mało broni w skrzyni");
            Assert.Equal(c.ekw!.Count, c.ekw.Select(p => p.nr).Distinct().Count());
            // zestaw startowy nic nie zmienia
            Assert.Equal(1.0, Ekwipunek.mnoznikBroni(c));
            Assert.Equal(1.0, Ekwipunek.mnoznikSzybkosci(c));
            Assert.Equal(1.0, Ekwipunek.mnoznikGlodu(c));
            Assert.Equal(1.0, Ekwipunek.mnoznikKopania(c));
            Assert.Equal(0.0, Ekwipunek.pancerz(c));
        }
    }

    [Fact]
    public void CiezarSpowalniaIGlodziBronIStrojDzialaja()
    {
        var sim = new Sim(7);
        var k = Pierwszy(sim, "rycerz");
        double szybkosc0 = Lud.mnoznik(sim, k, "szybkosc"), glod0 = Lud.mnoznik(sim, k, "glod"), sila0 = Lud.mnoznik(sim, k, "sila"), p0 = WalkaWzor.Pancerz(k);

        Assert.True(Ekwipunek.zaloz(sim, k, Rzecz(k, "plytowa").nr));
        Assert.Single(k.ekw!, p => p.zalozony == true && Ekwipunek.wzor(p)!.slot == "stroj");
        Assert.Null(Rzecz(k, "kolczuga").zalozony);
        Assert.Equal(1.0 - Ekwipunek.SZYBKOSC_ZA_KG * 13, Ekwipunek.mnoznikSzybkosci(k), 9);
        Assert.Equal(1.0 + Ekwipunek.GLOD_ZA_KG * 13, Ekwipunek.mnoznikGlodu(k), 9);
        Assert.True(Lud.mnoznik(sim, k, "szybkosc") < szybkosc0 * 0.85, "w płycie nie zwolnił");
        Assert.True(Lud.mnoznik(sim, k, "glod") > glod0 * 1.2, "w płycie nie głodnieje szybciej");
        Assert.Equal(p0 + 25, WalkaWzor.Pancerz(k), 9);
        var rana0 = WalkaWzor.O(50, p0);
        Assert.True(WalkaWzor.O(50, WalkaWzor.Pancerz(k)) < rana0 * 0.85, "płyta nie chroni lepiej");

        Assert.True(Ekwipunek.zaloz(sim, k, Rzecz(k, "przeszywanica").nr));
        Assert.True(Lud.mnoznik(sim, k, "szybkosc") > szybkosc0, "w przeszywanicy nie przyspieszył");
        Assert.True(Lud.mnoznik(sim, k, "glod") < glod0, "w przeszywanicy głodnieje tak samo");
        Assert.True(WalkaWzor.Pancerz(k) < p0, "przeszywanica chroni tak jak kolczuga");
        Assert.False(Ekwipunek.zaloz(sim, k, Rzecz(k, "przeszywanica").nr), "założona rzecz zakłada się drugi raz");

        Assert.True(Ekwipunek.zaloz(sim, k, Rzecz(k, "miecz_poltora").nr));
        Assert.Equal(1.4, Lud.mnoznik(sim, k, "sila") / sila0, 9);
        Assert.True(Ekwipunek.zaloz(sim, k, Rzecz(k, "miecz_krotki").nr));
        Assert.Equal(0.7, Lud.mnoznik(sim, k, "sila") / sila0, 9);

        var g = Pierwszy(sim, "robotnik");
        var silaG = Lud.mnoznik(sim, g, "sila");
        Assert.True(Ekwipunek.zaloz(sim, g, Rzecz(g, "kilof_gorniczy").nr));
        Assert.Equal(1.2, Ekwipunek.mnoznikKopania(g), 9);
        Assert.Equal(8.0 / 6.0, Lud.mnoznik(sim, g, "sila") / silaG, 9);
        Assert.True(Ekwipunek.zaloz(sim, g, Rzecz(g, "kaftan").nr));
        Assert.True(Ekwipunek.mnoznikSzybkosci(g) > 1 - 1e-9, "lekki kaftan i ciężki kilof: razem lżej niż na start");

        var m = Pierwszy(sim, "pobozny");
        Assert.True(Ekwipunek.zaloz(sim, m, Rzecz(m, "laska_okuta").nr));
        Assert.Equal(1.5, Ekwipunek.mnoznikBroni(m), 9);
        // rzecz innej roli się nie zakłada
        Assert.Null(Ekwipunek.dodaj(m, "nie_ma_takiej_rzeczy"));
        var cudza = Ekwipunek.dodaj(m, "miecz")!;
        Assert.NotNull(cudza);
        Assert.False(Ekwipunek.zaloz(sim, m, cudza.nr));
        wyj.WriteLine($"rycerz w płycie: szybkość ×{1 - Ekwipunek.SZYBKOSC_ZA_KG * 13:0.###}, głód ×{1 + Ekwipunek.GLOD_ZA_KG * 13:0.###}");
    }

    [Fact]
    public void PoziomWzmacniaPrzedmiot()
    {
        var sim = new Sim(7);
        var k = Pierwszy(sim, "rycerz");
        var miecz = Ekwipunek.zalozony(k, "bron")!;
        var kolczuga = Ekwipunek.zalozony(k, "stroj")!;
        miecz.poziom = 3; kolczuga.poziom = 5;
        Assert.Equal(1.3, Ekwipunek.mnoznikBroni(k), 9);
        Assert.Equal(20.0, Ekwipunek.pancerz(k), 9);
        Assert.Equal(1.0, Ekwipunek.mnoznikSzybkosci(k));   // poziom nie dokłada wagi
    }

    [Fact]
    public void KolejkaKuzni()
    {
        var sim = new Sim(7);
        var pom = new Pomieszczenie { id = 9002, rodzaj = "kuznia", x = 10, y = 10, w = 4, h = 3, gotowe = true };
        sim.pomieszczenia.Add(pom);
        var k = Pierwszy(sim, "rycerz");
        var miecz = Ekwipunek.zalozony(k, "bron")!;
        miecz.poziom = 4;
        sim.zelazo = 3;
        Assert.Null(Ekwipunek.zlecUlepszenie(sim, k, miecz.nr));
        Assert.Equal("już w kuźni", Ekwipunek.zlecUlepszenie(sim, k, miecz.nr));
        // za mało żelaza — kuźnia czeka (i nie kuje w tym czasie zbroi)
        Assert.True(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12));
        Assert.Equal(3, sim.zelazo);
        Assert.StartsWith("brak żelaza", pom.brak);
        // żelazo jest — bierze je i zaczyna
        sim.zelazo = 20;
        Assert.True(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12));
        Assert.Equal(12, sim.zelazo);
        Assert.Equal(pom.id, Ekwipunek.zlecenie(sim, k, miecz)!.kuznia);
        Assert.True(pom.zaplacone);
        Assert.StartsWith("w kuźni", Ekwipunek.stanUlepszenia(sim, k, miecz));
        // odwołane — żelazo wraca
        Assert.True(Ekwipunek.odwolajUlepszenie(sim, k, miecz.nr));
        Assert.Equal(20, sim.zelazo);
        Assert.NotEqual(true, pom.zaplacone);
        Assert.Null(Ekwipunek.zlecenie(sim, k, miecz));
        // do końca: z 4 na 5 — 2100 tików pracy, dwóch kowali robi to w 1400
        Assert.Null(Ekwipunek.zlecUlepszenie(sim, k, miecz.nr));
        var tiki = 0;
        while (miecz.poziom < 5 && tiki < 5000) { Assert.True(Ekwipunek.krokKuzni(sim, pom, 2, 10, 12)); tiki++; }
        Assert.Equal(5, miecz.poziom);
        Assert.InRange(tiki, 1399, 1401);
        Assert.Equal(12, sim.zelazo);
        Assert.Empty(sim.lud.kuznia!.kolejka);
        Assert.Equal("najwyższy poziom", Ekwipunek.zlecUlepszenie(sim, k, miecz.nr));
        Assert.False(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12), "pusta kolejka — kuźnia kuje zbroję jak dotąd");

        // część zbroi zaczęta (zapłacona) — kuźnia najpierw ją kończy
        var m = Pierwszy(sim, "pobozny");
        var habit = Ekwipunek.zalozony(m, "stroj")!;
        pom.zaplacone = true;
        Assert.Null(Ekwipunek.zlecUlepszenie(sim, m, habit.nr));
        Assert.False(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12));
        pom.zaplacone = false;
        Assert.True(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12));
        Assert.Equal(10, sim.zelazo);

        // właściciel zginął — zlecenie wypada, żelazo wraca
        m.dead = true;
        Assert.False(Ekwipunek.krokKuzni(sim, pom, 1, 10, 12));
        Assert.Empty(sim.lud.kuznia.kolejka);
        Assert.Equal(12, sim.zelazo);
    }

    [Fact]
    public void KuzniaNaLaceUlepszaMieczRycerza()
    {
        var sim = new Sim(20261212, true);
        for (int i = 0; i < 300; i++) sim.step();
        // kuźnia gotowa od razu (w grze grabarze ją wykuwają — patrz lekcja „Izba w skale”), podłoga na trawie przy obozie
        var pom = new Pomieszczenie { id = 9001, rodzaj = "kuznia", x = 47, y = 11, w = 4, h = 3, gotowe = true, od = sim.tick };
        sim.pomieszczenia.Add(pom);
        var g = Pierwszy(sim, "robotnik");
        var w = Polecenia.wydajNaPomieszczenie(sim, new[] { g.id }, pom);
        Assert.True(w.przyjeli == 1, string.Join("; ", w.odmowy));
        sim.zelazo = 10;
        var k = Pierwszy(sim, "rycerz");
        var miecz = Ekwipunek.zalozony(k, "bron")!;
        Assert.Null(Ekwipunek.zlecUlepszenie(sim, k, miecz.nr));
        wyj.WriteLine($"zlecone: {Ekwipunek.stanUlepszenia(sim, k, miecz)}");
        var t0 = sim.tick;
        string? zamiar = null;
        while (miecz.poziom < 2 && sim.tick - t0 < 6000)
        {
            sim.step();
            if (g.czynnosc == "buduje") zamiar = g.zamiar;
        }
        wyj.WriteLine($"poziom {miecz.poziom} po {sim.tick - t0} tikach; grabarz: {zamiar}; żelazo {sim.zelazo}");
        Assert.Equal(2, miecz.poziom);
        Assert.Equal(8, sim.zelazo);
        Assert.Equal(1.15, Ekwipunek.mnoznikBroni(k), 9);
        Assert.Contains("ulepsza", zamiar);
        Assert.Empty(sim.lud.kuznia!.kolejka);
    }

    [Fact]
    public void EkwipunekPrzetrwaZapisIWskrzeszenie()
    {
        var sim = new Sim(7);
        var k = Pierwszy(sim, "rycerz");
        Assert.True(Ekwipunek.zaloz(sim, k, Rzecz(k, "brygantyna").nr));
        Ekwipunek.zalozony(k, "bron")!.poziom = 3;
        Assert.Null(Ekwipunek.zlecUlepszenie(sim, k, Rzecz(k, "brygantyna").nr));
        static string Opis(Creature c) => string.Join(",", c.ekw!.Select(p => $"{p.nr}:{p.wzor}:{p.poziom}:{p.zalozony == true}"));

        var r = Zapis.restore(Zapis.serialize(sim))!;
        Assert.NotNull(r);
        var k2 = r.creatureById(k.id)!;
        Assert.Equal(Opis(k), Opis(k2));
        Assert.Single(r.lud.kuznia!.kolejka);
        Assert.Equal(Lud.mnoznik(sim, k, "szybkosc"), Lud.mnoznik(r, k2, "szybkosc"));

        // zapis sprzed ekwipunku — po wczytaniu każdy z ludu ma zestaw swojej roli
        foreach (var c in sim.creatures) c.ekw = null;
        sim.lud.kuznia = null;
        var stary = Zapis.restore(Zapis.serialize(sim))!;
        foreach (var c in ZLudu(stary))
        {
            Assert.NotNull(c.ekw);
            Assert.Equal(Ekwipunek.startowy(Lud.rolaPostaci(c)!, "stroj")!.id, Ekwipunek.zalozony(c, "stroj")!.wzor);
        }

        // poległy rycerz wstaje przy ołtarzu z tym, co miał
        var s3 = new Sim(7);
        var k3 = Pierwszy(s3, "rycerz");
        Assert.True(Ekwipunek.zaloz(s3, k3, Rzecz(k3, "plytowa").nr));
        var przed = Opis(k3);
        s3.kill(k3, "w teście", "walka");
        var trup = s3.lud.trupy?.FirstOrDefault(t => t.id == k3.id);
        Assert.NotNull(trup);
        Assert.NotNull(trup!.ekw);
        // ciało zostaje na liście, a zmarły znika ze stworzeń przy sprzątaniu (co 16 tików)
        for (int i = 0; i < 16; i++) s3.step();
        Assert.Null(s3.creatureById(k3.id));
        var wskrzes = typeof(Oltarz).GetMethod("wskrzes", BindingFlags.NonPublic | BindingFlags.Static)!;
        var nowy = (Creature?)wskrzes.Invoke(null, new object[] { s3, k3.id });
        Assert.NotNull(nowy);
        Assert.Equal(przed, Opis(nowy!));
    }
}
