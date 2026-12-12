// Ekwipunek postaci ludu (prośba użytkownika z 12.12). Każdy z ludu ma przedmioty na 1. poziomie: broń swojej roli
// (rycerz — miecz, grabarz — kilof, mnich — laskę) i strój (zbroję albo szatę), a w skrzyni po parę innych zbroi, szat
// i broni do wyboru. Każda rzecz zadaje inne obrażenia albo daje inną ochronę, ale przede wszystkim waży: im ciężej ktoś
// jest ubrany i uzbrojony, tym wolniej chodzi i szybciej się męczy — więc szybciej głodnieje. Kuźnia ulepsza przedmioty
// (do poziomu MAKS_POZIOM) za żelazo. Z zabitych stworzeń (nie z ludzi) i z bossów będą kiedyś wypadać łupy — `dodaj`
// kładzie taką rzecz do skrzyni postaci.
//
// Wszystko liczy się względem zestawu, z którym rola zaczyna: kto nosi to, co dostał na start, na pierwszym poziomie, ma
// dokładnie te same liczby co przedtem (mnożniki 1, pancerz bez zmian), więc dotychczasowy balans ról, walki i głodu
// zostaje bit w bit. Rzeczy w skrzyni nic nie ważą — liczy się tylko to, co założone.
using System;
using System.Collections.Generic;
using System.Linq;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Jedna rzecz postaci: wzór z katalogu, numer w ekwipunku, poziom (1–5) i czy jest założona.</summary>
    public sealed class Przedmiot
    {
        /// <summary>numer w ekwipunku tej postaci (u niej się nie powtarza)</summary>
        public double nr;
        /// <summary>id wzoru z Ekwipunek.KATALOG</summary>
        public string wzor = "";
        public double poziom = 1;
        public bool? zalozony;
    }

    /// <summary>Wzór przedmiotu z katalogu.</summary>
    public sealed class WzorPrzedmiotu
    {
        public string id = "", nazwa = "", rodzaj = "", slot = "", rola = "", opis = "";
        /// <summary>broń: obrażenia — porównywane z bronią, z którą rola zaczyna (ona bije tak jak dotąd)</summary>
        public double obrazenia;
        /// <summary>strój: ochrona w punktach pancerza (rana = cios · 100 / (100 + pancerz))</summary>
        public double ochrona;
        /// <summary>waga w kilogramach</summary>
        public double waga;
        /// <summary>kilof: tempo kucia względem zwykłego kilofa</summary>
        public double kopanie = 1;
        /// <summary>z tym rola zaczyna</summary>
        public bool startowy;
    }

    /// <summary>Ulepszenie zlecone kuźni: czyja rzecz (id postaci i numer rzeczy) i która kuźnia już za nie zapłaciła.</summary>
    public sealed class ZlecenieKuzni
    {
        public double kto, nr;
        /// <summary>id kuźni, która wzięła żelazo i pracuje (null — czeka w kolejce)</summary>
        public double? kuznia;
        /// <summary>ile żelaza kuźnia za nie wzięła (wraca przy odwołaniu)</summary>
        public double? zaplacono;
    }

    /// <summary>Kolejka ulepszeń w kuźni (w sim.lud — trafia do zapisu).</summary>
    public sealed class StanKuzni
    {
        public List<ZlecenieKuzni> kolejka = new List<ZlecenieKuzni>();
    }

    public static class Ekwipunek
    {
        public const double MAKS_POZIOM = 5;
        /// <summary>Szybkość: tyle wolniej za każdy kilogram ponad zestaw startowy roli (i tyle szybciej za każdy lżej).</summary>
        public const double SZYBKOSC_ZA_KG = 0.015;
        /// <summary>Głód: tyle szybciej się męczy, więc głodnieje, za każdy kilogram ponad zestaw startowy.</summary>
        public const double GLOD_ZA_KG = 0.02;
        public const double SZYBKOSC_MIN = 0.6, SZYBKOSC_MAX = 1.25, GLOD_MIN = 0.75, GLOD_MAX = 1.6;
        /// <summary>Każdy poziom ponad pierwszy: broń +15% obrażeń, strój +25% ochrony, kilof +8% tempa kucia.</summary>
        public const double OBRAZENIA_ZA_POZIOM = 0.15, OCHRONA_ZA_POZIOM = 0.25, KOPANIE_ZA_POZIOM = 0.08;
        /// <summary>Pancerz nie spada niżej (lekki strój u rycerza daje mniej niż kolczuga, ale rana nie rośnie bez końca).</summary>
        const double PANCERZ_MIN = -50;

        public static readonly string[] SLOTY = { "bron", "stroj" };
        public static string nazwaSlotu(string slot) => slot == "bron" ? "Broń" : "Strój";

        static WzorPrzedmiotu W(string id, string nazwa, string rodzaj, string rola, string opis, double obr = 0, double ochr = 0,
            double waga = 0, double kop = 1, bool start = false) => new WzorPrzedmiotu
            {
                id = id, nazwa = nazwa, rodzaj = rodzaj, slot = rodzaj == "zbroja" || rodzaj == "szata" ? "stroj" : "bron", rola = rola,
                opis = opis, obrazenia = obr, ochrona = ochr, waga = waga, kopanie = kop, startowy = start,
            };

        /// <summary>Wszystkie przedmioty, jakie zna gra (kolejność: rola, broń, strój — od startowego).</summary>
        public static readonly List<WzorPrzedmiotu> KATALOG = new List<WzorPrzedmiotu>
        {
            // ── rycerz: miecze i zbroje ──
            W("miecz", "Miecz rycerski", "miecz", "rycerz", "Prosty, wyważony miecz — na każdą walkę.", obr: 10, waga: 1.5, start: true),
            W("miecz_krotki", "Krótki miecz", "miecz", "rycerz", "Lekki, nie ciąży w marszu, ale tnie słabiej.", obr: 7, waga: 0.9),
            W("miecz_poltora", "Miecz półtoraręczny", "miecz", "rycerz", "Długie ostrze: mocny cios, ciężar w marszu.", obr: 14, waga: 3),
            W("kolczuga", "Kolczuga", "zbroja", "rycerz", "Koszula z żelaznych kółek — dobra osłona, swoje waży.", ochr: 20, waga: 12, start: true),
            W("przeszywanica", "Przeszywanica", "zbroja", "rycerz", "Pikowany kaftan — lekki, chroni słabo.", ochr: 8, waga: 4),
            W("brygantyna", "Brygantyna", "zbroja", "rycerz", "Blachy nitowane pod suknem — mocniejsza od kolczugi, cięższa.", ochr: 30, waga: 16),
            W("plytowa", "Zbroja płytowa", "zbroja", "rycerz", "Pełna płyta: cios ledwo rani, ale chodzi się w niej wolno i szybko głodnieje.", ochr: 45, waga: 25),
            // ── grabarz: kilofy i stroje do roboty ──
            W("kilof", "Kilof", "kilof", "robotnik", "Zwykły kilof grabarza — kuje skałę, a gdy trzeba, bije.", obr: 6, waga: 3, start: true),
            W("kilof_lekki", "Lekki kilof", "kilof", "robotnik", "Lżejszy w drodze, ale kuje wolniej i bije słabiej.", obr: 4, waga: 2, kop: 0.9),
            W("kilof_gorniczy", "Kilof górniczy", "kilof", "robotnik", "Ciężki grot z hartowanej stali — kuje szybciej i mocniej bije.", obr: 8, waga: 4.5, kop: 1.2),
            W("fartuch", "Skórzany fartuch", "zbroja", "robotnik", "Gruba skóra od odprysków skały.", ochr: 6, waga: 3, start: true),
            W("kaftan", "Wełniany kaftan", "zbroja", "robotnik", "Lekki i ciepły, przed ciosem prawie nie chroni.", ochr: 2, waga: 1.5),
            W("kurta", "Kurta nabijana ćwiekami", "zbroja", "robotnik", "Skóra z żelaznymi ćwiekami — wytrzyma niejeden cios.", ochr: 16, waga: 7),
            W("kaftan_kolczy", "Kolczy kaftan", "zbroja", "robotnik", "Krótka kolczuga do roboty — chroni prawie jak rycerska, męczy przy kuciu.", ochr: 24, waga: 11),
            // ── mnich: laski i szaty ──
            W("laska", "Laska", "laska", "pobozny", "Prosta laska z jesionu — podpora w drodze i obrona.", obr: 4, waga: 1.5, start: true),
            W("kij", "Kij pielgrzymi", "laska", "pobozny", "Lekki kij — nie męczy, ale słabo bije.", obr: 3, waga: 0.8),
            W("laska_okuta", "Laska okuta żelazem", "laska", "pobozny", "Okucia na obu końcach — cios mocniejszy, laska cięższa.", obr: 6, waga: 2.5),
            W("habit", "Wełniany habit", "szata", "pobozny", "Zwykły habit z kapturem.", ochr: 4, waga: 2.5, start: true),
            W("szata_lniana", "Lniana szata", "szata", "pobozny", "Lekka i przewiewna — prawie nie chroni.", ochr: 1, waga: 1),
            W("szata_gruba", "Gruba szata z kapturem", "szata", "pobozny", "Podwójna wełna — ciepła i trochę chroni.", ochr: 8, waga: 4),
            W("szata_pikowana", "Pikowana szata", "szata", "pobozny", "Pikowana jak przeszywanica — chroni najlepiej z szat, waży najwięcej.", ochr: 14, waga: 6),
        };

        static readonly Dictionary<string, WzorPrzedmiotu> PO_ID = KATALOG.ToDictionary(w => w.id);

        public static WzorPrzedmiotu? wzor(string id) => PO_ID.TryGetValue(id, out var w) ? w : null;
        public static WzorPrzedmiotu? wzor(Przedmiot p) => wzor(p.wzor);

        /// <summary>Przedmiot startowy roli w danym miejscu (broń albo strój).</summary>
        public static WzorPrzedmiotu? startowy(string rola, string slot) => KATALOG.FirstOrDefault(w => w.rola == rola && w.slot == slot && w.startowy);

        /// <summary>Ekwipunek na start: rzeczy startowe założone, reszta przedmiotów roli w skrzyni — wszystko na 1. poziomie.</summary>
        public static List<Przedmiot> zestawStartowy(string rola)
        {
            var lista = new List<Przedmiot>();
            foreach (var w in KATALOG.Where(w => w.rola == rola).OrderBy(w => w.startowy ? 0 : 1))
                lista.Add(new Przedmiot { nr = lista.Count + 1, wzor = w.id, poziom = 1, zalozony = w.startowy ? true : (bool?)null });
            return lista;
        }

        /// <summary>
        /// Wołane z Lud.nadajRole: postać dostaje zestaw swojej roli — chyba że już ma rzeczy tej roli (wskrzeszony
        /// wraca z tym, co miał).
        /// </summary>
        public static void nadajZestaw(Creature c, string rola)
        {
            if (c.ekw != null && c.ekw.Any(p => wzor(p)?.rola == rola)) return;
            c.ekw = zestawStartowy(rola);
        }

        /// <summary>Ekwipunek postaci ludu — gdy go jeszcze nie ma (zapis sprzed ekwipunku), dostaje zestaw swojej roli.</summary>
        public static List<Przedmiot> ekwipunek(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            if (r == null) return c.ekw ?? new List<Przedmiot>();
            nadajZestaw(c, r);
            return c.ekw!;
        }

        /// <summary>Po wczytaniu zapisu: każdy z ludu ma ekwipunek.</summary>
        public static void uzupelnijPoWczytaniu(Sim sim)
        {
            foreach (var c in sim.creatures) if (!c.dead && Lud.rolaPostaci(c) != null) ekwipunek(c);
        }

        /// <summary>Rzecz założona w tym miejscu (broń albo strój) — null, gdy postać nie ma ekwipunku albo nic tam nie nosi.</summary>
        public static Przedmiot? zalozony(Creature c, string slot)
        {
            if (c.ekw == null) return null;
            foreach (var p in c.ekw) if (p.zalozony == true && wzor(p)?.slot == slot) return p;
            return null;
        }

        /// <summary>Rzeczy w skrzyni (nie założone).</summary>
        public static IEnumerable<Przedmiot> wSkrzyni(Creature c) => (c.ekw ?? new List<Przedmiot>()).Where(p => p.zalozony != true);

        // ── liczby przedmiotów (z poziomem) ──

        static double naPoziomie(double baza, double zaPoziom, double poziom) => baza * (1 + zaPoziom * (poziom - 1));

        public static double obrazenia(Przedmiot p) => naPoziomie(wzor(p)?.obrazenia ?? 0, OBRAZENIA_ZA_POZIOM, p.poziom);
        public static double ochrona(Przedmiot p) => naPoziomie(wzor(p)?.ochrona ?? 0, OCHRONA_ZA_POZIOM, p.poziom);
        public static double kopanie(Przedmiot p) => naPoziomie(wzor(p)?.kopanie ?? 1, KOPANIE_ZA_POZIOM, p.poziom);
        public static double waga(Przedmiot p) => wzor(p)?.waga ?? 0;

        /// <summary>Ile waży to, co postać ma na sobie (bez ekwipunku — tyle co zestaw startowy roli).</summary>
        public static double ciezar(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            if (c.ekw == null) return r == null ? 0 : ciezarStartowy(r);
            double kg = 0;
            foreach (var p in c.ekw) if (p.zalozony == true) kg += waga(p);
            return kg;
        }

        /// <summary>Ile waży zestaw startowy roli.</summary>
        public static double ciezarStartowy(string rola) => (startowy(rola, "bron")?.waga ?? 0) + (startowy(rola, "stroj")?.waga ?? 0);

        // ── wpływ na postać (wszystko względem zestawu startowego roli — on daje dokładnie 1 albo 0) ──

        /// <summary>Mnożnik siły ciosu od broni: obrażenia założonej broni przez obrażenia broni startowej roli.</summary>
        public static double mnoznikBroni(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            var b = r == null ? null : zalozony(c, "bron");
            var s = r == null ? null : startowy(r, "bron");
            if (b == null || s == null || s.obrazenia <= 0) return 1;
            return obrazenia(b) / s.obrazenia;
        }

        /// <summary>Mnożnik szybkości od ciężaru: każdy kilogram ponad zestaw startowy spowalnia, każdy lżej — przyspiesza.</summary>
        public static double mnoznikSzybkosci(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            if (r == null || c.ekw == null) return 1;
            var nadwaga = ciezar(c) - ciezarStartowy(r);
            if (nadwaga == 0) return 1;
            return Math.Max(SZYBKOSC_MIN, Math.Min(SZYBKOSC_MAX, 1 - SZYBKOSC_ZA_KG * nadwaga));
        }

        /// <summary>Mnożnik głodu od ciężaru: kto dźwiga więcej, szybciej się męczy — i szybciej głodnieje.</summary>
        public static double mnoznikGlodu(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            if (r == null || c.ekw == null) return 1;
            var nadwaga = ciezar(c) - ciezarStartowy(r);
            if (nadwaga == 0) return 1;
            return Math.Max(GLOD_MIN, Math.Min(GLOD_MAX, 1 + GLOD_ZA_KG * nadwaga));
        }

        /// <summary>
        /// Mnożniki szybkości i głodu od ciężaru, gdyby postać założyła tę rzecz zamiast tego, co nosi w tym miejscu (dla
        /// podpowiedzi w oknie ekwipunku).
        /// </summary>
        public static (double szybkosc, double glod) poZalozeniu(Creature c, Przedmiot p)
        {
            var r = Lud.rolaPostaci(c);
            var w = wzor(p);
            if (r == null || w == null) return (1, 1);
            var teraz = zalozony(c, w.slot);
            var nadwaga = ciezar(c) - (teraz == null ? 0 : waga(teraz)) + waga(p) - ciezarStartowy(r);
            if (nadwaga == 0) return (1, 1);
            return (Math.Max(SZYBKOSC_MIN, Math.Min(SZYBKOSC_MAX, 1 - SZYBKOSC_ZA_KG * nadwaga)),
                Math.Max(GLOD_MIN, Math.Min(GLOD_MAX, 1 + GLOD_ZA_KG * nadwaga)));
        }

        /// <summary>Mnożnik tempa kucia od kilofa (tylko grabarz).</summary>
        public static double mnoznikKopania(Creature c)
        {
            if (Lud.rolaPostaci(c) != "robotnik") return 1;
            var b = zalozony(c, "bron");
            var s = startowy("robotnik", "bron");
            if (b == null || s == null || wzor(b)?.rodzaj != "kilof") return 1;
            return kopanie(b) / s.kopanie;
        }

        /// <summary>Pancerz od stroju ponad strój startowy roli (doliczany w WalkaWzor.Pancerz; strój startowy — 0).</summary>
        public static double pancerz(Creature c)
        {
            var r = Lud.rolaPostaci(c);
            var z = r == null ? null : zalozony(c, "stroj");
            var s = r == null ? null : startowy(r, "stroj");
            if (z == null || s == null) return 0;
            var p = ochrona(z) - s.ochrona;
            return p == 0 ? 0 : Math.Max(PANCERZ_MIN, p);
        }

        // ── zmiany ekwipunku ──

        /// <summary>Zakłada rzecz ze skrzyni (to, co nosił w tym miejscu, wraca do skrzyni). Zwraca, czy coś się zmieniło.</summary>
        public static bool zaloz(Sim sim, Creature c, double nr)
        {
            if (c.dead) return false;
            var lista = ekwipunek(c);
            var p = lista.FirstOrDefault(q => q.nr == nr);
            var w = p == null ? null : wzor(p);
            if (p == null || w == null || p.zalozony == true || w.rola != Lud.rolaPostaci(c)) return false;
            foreach (var q in lista) if (q.zalozony == true && wzor(q)?.slot == w.slot) q.zalozony = null;
            p.zalozony = true;
            sim.efekt(c.x, c.y - 0.6, "mysl", $"zakłada: {w.nazwa.ToLowerInvariant()}");
            return true;
        }

        /// <summary>Łup (na przyszłość: ze stworzeń i bossów) — rzecz trafia do skrzyni postaci. Zwraca ją albo null.</summary>
        public static Przedmiot? dodaj(Creature c, string idWzoru, double poziom = 1)
        {
            var w = wzor(idWzoru);
            if (w == null || Lud.rolaPostaci(c) == null) return null;
            var lista = ekwipunek(c);
            var p = new Przedmiot { nr = lista.Count == 0 ? 1 : lista.Max(q => q.nr) + 1, wzor = w.id, poziom = Math.Max(1, Math.Min(MAKS_POZIOM, poziom)) };
            lista.Add(p);
            return p;
        }

        // ── kuźnia: ulepszenia ──

        /// <summary>Ile kosztuje ulepszenie z obecnego poziomu: żelazo i tiki pracy jednego grabarza.</summary>
        public static (double zelazo, double tikow) kosztUlepszenia(Przedmiot p) => (2 * p.poziom, 900 + 300 * p.poziom);

        static (Creature c, Przedmiot p)? znajdz(Sim sim, ZlecenieKuzni z)
        {
            var c = sim.creatureById(z.kto);
            if (c == null || c.dead) return null;
            var p = c.ekw?.FirstOrDefault(q => q.nr == z.nr);
            return p == null ? null : (c, p);
        }

        /// <summary>Zlecenie ulepszenia tej rzeczy — jeśli czeka w kuźni albo już się kuje.</summary>
        public static ZlecenieKuzni? zlecenie(Sim sim, Creature c, Przedmiot p) =>
            sim.lud.kuznia?.kolejka.FirstOrDefault(z => z.kto == c.id && z.nr == p.nr);

        /// <summary>Gotowe kuźnie.</summary>
        public static IEnumerable<Pomieszczenie> kuznie(Sim sim) => sim.pomieszczenia.Where(q => q.rodzaj == "kuznia" && q.gotowe);

        /// <summary>Zleca kuźni ulepszenie rzeczy. Zwraca powód, gdy się nie da (null — w kolejce).</summary>
        public static string? zlecUlepszenie(Sim sim, Creature c, double nr)
        {
            if (c.dead) return "nie żyje";
            var p = ekwipunek(c).FirstOrDefault(q => q.nr == nr);
            if (p == null) return "nie ma takiej rzeczy";
            if (p.poziom >= MAKS_POZIOM) return "najwyższy poziom";
            if (zlecenie(sim, c, p) != null) return "już w kuźni";
            var K = sim.lud.kuznia ??= new StanKuzni();
            K.kolejka.Add(new ZlecenieKuzni { kto = c.id, nr = p.nr });
            return null;
        }

        /// <summary>Odwołuje ulepszenie; jeśli kuźnia już wzięła żelazo — oddaje je.</summary>
        public static bool odwolajUlepszenie(Sim sim, Creature c, double nr)
        {
            var K = sim.lud.kuznia;
            var z = K?.kolejka.FirstOrDefault(q => q.kto == c.id && q.nr == nr);
            if (K == null || z == null) return false;
            if (z.kuznia != null) zwolnijKuznie(sim, z);
            K.kolejka.Remove(z);
            return true;
        }

        /// <summary>Kuźnia przestaje kuć to zlecenie: oddaje wzięte żelazo, zaczyna od nowa.</summary>
        static void zwolnijKuznie(Sim sim, ZlecenieKuzni z)
        {
            sim.zelazo += z.zaplacono ?? 0;
            var pom = sim.pomieszczenia.FirstOrDefault(q => q.id == z.kuznia);
            if (pom != null) { pom.zaplacone = false; pom.postep = 0; }
            z.kuznia = null; z.zaplacono = null;
        }

        /// <summary>Wyrzuca z kolejki zlecenia bez rzeczy (postać zginęła) albo z rzeczą już na najwyższym poziomie.</summary>
        static void sprzatnij(Sim sim, StanKuzni K)
        {
            for (var i = K.kolejka.Count - 1; i >= 0; i--)
            {
                var z = K.kolejka[i];
                var cp = znajdz(sim, z);
                if (cp == null || cp.Value.p.poziom >= MAKS_POZIOM)
                {
                    if (z.kuznia != null) zwolnijKuznie(sim, z);
                    K.kolejka.RemoveAt(i);
                    continue;
                }
                // kuźnia, która za nie zapłaciła, zniknęła — zlecenie wraca do kolejki, żelazo do skarbca
                if (z.kuznia != null && !kuznie(sim).Any(q => q.id == z.kuznia)) zwolnijKuznie(sim, z);
            }
        }

        /// <summary>
        /// Krok kuźni (Pomieszczenia.tikPomieszczen — gotowa kuźnia, przy której ktoś pracuje): ulepszenia zlecone przez
        /// gracza idą przed zbroją rycerza z wieszaka (ale część zbroi zaczętą kuźnia najpierw kończy). Zwraca true, gdy
        /// kuźnia zajmuje się teraz ulepszeniem (wtedy nie kuje zbroi).
        /// </summary>
        public static bool krokKuzni(Sim sim, Pomieszczenie pom, double ilu, double sx, double sy)
        {
            var K = sim.lud.kuznia;
            if (K == null || K.kolejka.Count == 0) return false;
            sprzatnij(sim, K);
            var z = K.kolejka.FirstOrDefault(q => q.kuznia == pom.id);
            if (z == null)
            {
                if (pom.zaplacone == true) return false;
                z = K.kolejka.FirstOrDefault(q => q.kuznia == null);
                if (z == null) return false;
            }
            var cp = znajdz(sim, z);
            if (cp == null) return false;
            var (c, p) = cp.Value;
            var w = wzor(p)!;
            var (zelazo, tikow) = kosztUlepszenia(p);
            if (z.kuznia == null)
            {
                if (sim.zelazo < zelazo) { pom.brak = $"brak żelaza ({w.nazwa.ToLowerInvariant()}: {JS.S(zelazo)})"; return true; }
                sim.zelazo -= zelazo; z.kuznia = pom.id; z.zaplacono = zelazo; pom.zaplacone = true; pom.postep = 0; pom.brak = null;
            }
            pom.postep = (pom.postep ?? 0) + (1 + 0.5 * (ilu - 1)) / tikow;
            if (pom.postep >= 1)
            {
                pom.postep = 0; pom.zaplacone = false;
                p.poziom = Math.Min(MAKS_POZIOM, p.poziom + 1);
                K.kolejka.Remove(z);
                sim.efekt(sx + 1.5, sy - 0.3, "mysl", $"{w.nazwa.ToLowerInvariant()} — poziom {JS.S(p.poziom)}");
                sim.gdzie(sx + 1, sy).log($"Kuźnia ulepszyła {w.nazwa.ToLowerInvariant()} ({nazwaPostaci(c)}) — teraz poziom {JS.S(p.poziom)}.", "swiat");
            }
            return true;
        }

        /// <summary>
        /// Co kuźnia ulepsza albo zaraz zacznie ulepszać (nazwa rzeczy, dla zamiaru kowala) — null, gdy kuje zbroję albo
        /// kolejka pusta.
        /// </summary>
        public static string? coUlepsza(Sim sim, Pomieszczenie pom)
        {
            var K = sim.lud.kuznia;
            if (K == null || K.kolejka.Count == 0) return null;
            var z = K.kolejka.FirstOrDefault(q => q.kuznia == pom.id) ?? (pom.zaplacone == true ? null : K.kolejka.FirstOrDefault(q => q.kuznia == null));
            var cp = z == null ? null : znajdz(sim, z);
            return cp == null ? null : wzor(cp.Value.p)?.nazwa.ToLowerInvariant();
        }

        /// <summary>Co się dzieje z ulepszeniem tej rzeczy (dla okna ekwipunku) — null, gdy nie zlecone.</summary>
        public static string? stanUlepszenia(Sim sim, Creature c, Przedmiot p)
        {
            var z = zlecenie(sim, c, p);
            if (z == null) return null;
            if (z.kuznia != null)
            {
                var pom = sim.pomieszczenia.FirstOrDefault(q => q.id == z.kuznia);
                return $"w kuźni: {JS.S(Math.Floor((pom?.postep ?? 0) * 100))}%";
            }
            var k = kuznie(sim).ToList();
            if (k.Count == 0) return "czeka — nie ma kuźni";
            if (!sim.creatures.Any(q => !q.dead && q.polecenie?.typ == "praca" && k.Any(kz => kz.id == q.polecenie.pom))) return "czeka — nikt nie pracuje w kuźni";
            var przed = sim.lud.kuznia!.kolejka.Where(q => q.kuznia == null).TakeWhile(q => q != z).Count();
            if (przed > 0) return $"w kolejce ({JS.S(przed + 1)}.)";
            var zel = kosztUlepszenia(p).zelazo;
            return sim.zelazo < zel ? $"czeka — brak żelaza ({JS.S(zel)})" : "zaraz w kuźni";
        }

        /// <summary>„Rycerz #12” — jak w kronice siły.</summary>
        static string nazwaPostaci(Creature c) => $"{(Lud.rolaPostaci(c) switch { "robotnik" => "grabarz", "rycerz" => "rycerz", _ => "mnich" })} #{JS.S(c.id)}";
    }
}
