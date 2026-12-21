// (17.12, prośba użytkownika) DRZEWO ULEPSZEŃ zamiast ekwipunku postaci („usuń system ekwipunku — to był błąd, dodaj na
// dole ekranu drzewo ulepszeń; ma być spore, ale jedno, nie osobne dla każdej postaci: w jednym kierunku rozwijamy
// obrażenia (wspólne dla każdego), w jednym szybkość poruszania, w jeszcze innym szybkość kopania”).
//
// Trzy gałęzie po OSIEM węzłów, każda płaci swoim zasobem (decyzja użytkownika: „każda gałąź ma swój zasób, obrażenia na
// pewno krwią”): obrażenia — krwią, chód — jedzeniem z zapasów (filar „Głód”: każdy kęs coś kosztuje), kopanie — żelazem.
// Węzły kupuje się po kolei; skutek działa od razu na całą szóstkę (także na wskrzeszonych). Bez kupionych węzłów
// wszystkie mnożniki są dokładnie 1 — partia toczy się bit w bit jak dawniej (testy zgodności z TS).
// Rysunek i klik: Trzewia.Gra/Rysunek/Interfejs/OknoUlepszen.cs, medalion z drzewem obok młotka (EkranGry.PanelDolny.cs).
using System;
using System.Collections.Generic;
using System.Linq;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Kupione poziomy gałęzi (w sim.lud — trafia do zapisu).</summary>
    public sealed class StanUlepszen
    {
        public double obrazenia, chod, kopanie;
    }

    /// <summary>Węzeł drzewa: nazwa, krótki opis i cena w zasobie gałęzi.</summary>
    public sealed class WezelUlepszenia
    {
        public string nazwa = "", opis = "";
        public double koszt;
    }

    /// <summary>Gałąź drzewa: id („obrazenia” | „chod” | „kopanie”), nazwa, zasób („krew” | „jedzenie” | „zelazo”), skutek węzła.</summary>
    public sealed class GalazUlepszen
    {
        public string id = "", nazwa = "", zasob = "", skutek = "";
        /// <summary>Tyle dokłada każdy kupiony węzeł do mnożnika gałęzi (0,12 — +12%).</summary>
        public double zaWezel;
        public WezelUlepszenia[] wezly = Array.Empty<WezelUlepszenia>();
    }

    public static class DrzewoUlepszen
    {
        static WezelUlepszenia W(string nazwa, double koszt, string opis) => new WezelUlepszenia { nazwa = nazwa, koszt = koszt, opis = opis };

        /// <summary>Trzy gałęzie (kolejność na rysunku: od góry).</summary>
        public static readonly GalazUlepszen[] GALEZIE =
        {
            new GalazUlepszen
            {
                id = "obrazenia", nazwa = "Obrażenia", zasob = "krew", zaWezel = 0.12, skutek = "każdy z szóstki bije mocniej",
                wezly = new[]
                {
                    W("Zacięcie", 10, "Pierwsza krew za pierwszy gniew."),
                    W("Gniew", 15, "Głód zamienia się w złość."),
                    W("Krwawe ręce", 20, "Ręce pamiętają, co już zabiły."),
                    W("Ciężka ręka", 25, "Cios spada jak łopata na trumnę."),
                    W("Szał", 35, "Ból przestaje hamować zamach."),
                    W("Rzeźnicki cios", 45, "Mięso pod ostrzem ustępuje jak w rzeźni."),
                    W("Furia potępionych", 60, "Cały krąg krzyczy w każdym uderzeniu."),
                    W("Kat Cerbera", 80, "Ręka, która utnie trzy głowy."),
                },
            },
            new GalazUlepszen
            {
                id = "chod", nazwa = "Chód", zasob = "jedzenie", zaWezel = 0.05, skutek = "każdy z szóstki chodzi szybciej",
                wezly = new[]
                {
                    W("Lekki krok", 3, "Stopa przestaje grzęznąć w błocie."),
                    W("Ścieżka", 4, "Szóstka zna już swoje korytarze."),
                    W("Pewna stopa", 5, "Nikt się nie potyka na drabinie."),
                    W("Marsz", 6, "Krok równy jak w procesji."),
                    W("Bieg w błocie", 7, "Grzęzawisko nie trzyma za kostki."),
                    W("Zwinność", 8, "Prześlizgują się między ciałami."),
                    W("Wiatr w płucach", 9, "Oddech nie kończy się w biegu."),
                    W("Ucieczka", 10, "Szybciej niż Cerber za plecami."),
                },
            },
            new GalazUlepszen
            {
                id = "kopanie", nazwa = "Kopanie", zasob = "zelazo", zaWezel = 0.1, skutek = "grabarze (i każdy, kto kuje) kują szybciej",
                wezly = new[]
                {
                    W("Ostry grot", 1, "Naostrzone kilofy."),
                    W("Hartowany kilof", 2, "Grot nie tępi się o skałę."),
                    W("Mocny zamach", 2, "Każde uderzenie odłupuje więcej."),
                    W("Czytanie skały", 3, "Widać, gdzie skała pęknie."),
                    W("Żelazne ramię", 3, "Ramię nie męczy się od kucia."),
                    W("Kucie w ciemności", 4, "Kilof trafia bez światła."),
                    W("Kret", 5, "Ziemia rozstępuje się jak przed kretem."),
                    W("Trzewia ustępują", 6, "Krąg sam otwiera przed nimi drogę w dół."),
                },
            },
        };

        public static GalazUlepszen? galaz(string id) => GALEZIE.FirstOrDefault(g => g.id == id);

        public static StanUlepszen stan(Sim sim) => sim.lud.ulepszenia ??= new StanUlepszen();

        /// <summary>Ile węzłów gałęzi już kupiono.</summary>
        public static double poziom(Sim sim, string id)
        {
            var s = sim.lud.ulepszenia;
            if (s == null) return 0;
            return id switch { "obrazenia" => s.obrazenia, "chod" => s.chod, "kopanie" => s.kopanie, _ => 0 };
        }

        static void ustaw(Sim sim, string id, double v)
        {
            var s = stan(sim);
            if (id == "obrazenia") s.obrazenia = v; else if (id == "chod") s.chod = v; else if (id == "kopanie") s.kopanie = v;
        }

        /// <summary>Mnożnik gałęzi: 1 + zaWezel · kupionych (bez kupionych — dokładnie 1).</summary>
        public static double mnoznik(Sim sim, string id)
        {
            var p = poziom(sim, id);
            if (p <= 0) return 1;
            var g = galaz(id);
            return g == null ? 1 : 1 + g.zaWezel * p;
        }

        /// <summary>Mnożnik siły ciosu każdego z ludu.</summary>
        public static double obrazenia(Sim sim) => mnoznik(sim, "obrazenia");
        /// <summary>Mnożnik szybkości chodu każdego z ludu.</summary>
        public static double chod(Sim sim) => mnoznik(sim, "chod");
        /// <summary>Mnożnik tempa kucia.</summary>
        public static double kopanie(Sim sim) => mnoznik(sim, "kopanie");

        /// <summary>Następny węzeł gałęzi do kupienia — null, gdy gałąź pełna.</summary>
        public static WezelUlepszenia? nastepny(Sim sim, string id)
        {
            var g = galaz(id);
            var p = (int)poziom(sim, id);
            return g == null || p >= g.wezly.Length ? null : g.wezly[p];
        }

        /// <summary>Ile jest teraz zasobu gałęzi (jedzenie — porcje w worach i wiadrach).</summary>
        public static double zasobu(Sim sim, string zasob) => zasob switch
        {
            "krew" => sim.krew,
            "zelazo" => sim.zelazo,
            "jedzenie" => jedzenia(sim),
            _ => 0,
        };

        /// <summary>Nazwa zasobu w dopełniaczu („brak krwi”).</summary>
        public static string nazwaZasobu(string zasob, bool dopelniacz = false) => zasob switch
        {
            "krew" => dopelniacz ? "krwi" : "krew",
            "zelazo" => dopelniacz ? "srebra" : "srebro",
            _ => dopelniacz ? "jedzenia" : "jedzenie",
        };

        /// <summary>Jedzenie, którym da się zapłacić: porcje w stojących worach i wiadrach (bez małych zapasów i trupów).</summary>
        static IEnumerable<WiadroJedzenia> zrodla(Sim sim) => Wiadro.wiadra(sim).Where(wd => wd.faza == "stoi" && wd.zapas != "tobolek" && wd.zapas != "trup" && wd.porcje > 0);

        public static double jedzenia(Sim sim)
        {
            double n = 0;
            foreach (var wd in zrodla(sim)) n += wd.porcje;
            return n;
        }

        /// <summary>Czemu nie da się teraz kupić następnego węzła — null, gdy się da.</summary>
        public static string? czemuNie(Sim sim, string id)
        {
            var g = galaz(id);
            if (g == null) return "nie ma takiej gałęzi";
            var w = nastepny(sim, id);
            if (w == null) return "gałąź rozwinięta do końca";
            if (zasobu(sim, g.zasob) < w.koszt) return $"brak {nazwaZasobu(g.zasob, true)} (trzeba {JS.S(w.koszt)})";
            return null;
        }

        /// <summary>Kupuje następny węzeł gałęzi: płaci zasobem i podnosi poziom. Zwraca powód odmowy albo null.</summary>
        public static string? kup(Sim sim, string id)
        {
            var powod = czemuNie(sim, id);
            if (powod != null) return powod;
            var g = galaz(id)!;
            var w = nastepny(sim, id)!;
            zaplac(sim, g.zasob, w.koszt);
            var p = poziom(sim, id) + 1;
            ustaw(sim, id, p);
            var (x, y) = (sim.world.salaStart.x, sim.world.salaStart.y);
            sim.gdzie(x, y).log($"Drzewo ulepszeń: „{w.nazwa}” ({g.nazwa.ToLowerInvariant()} {JS.S(p)}/{JS.S(g.wezly.Length)}) — {g.skutek}. Zapłacono: {JS.S(w.koszt)} {nazwaZasobu(g.zasob, true)}.", "swiat");
            return null;
        }

        static void zaplac(Sim sim, string zasob, double ile)
        {
            if (zasob == "krew") { sim.krew -= ile; return; }
            if (zasob == "zelazo") { sim.zelazo -= ile; return; }
            // jedzenie: z worów i wiader, najpierw jabłka, potem mięso (jak przy pakowaniu wora)
            foreach (var wd in zrodla(sim).ToList())
            {
                if (ile <= 0) break;
                var k = Math.Min(ile, wd.porcje);
                var jablek = Mieso.jablekW(wd);
                var miesa = Mieso.miesaW(wd);
                var zMiesa = Math.Max(0, k - jablek);
                wd.porcje -= k;
                if (wd.mieso != null) wd.mieso = Math.Max(0, miesa - zMiesa);
                ile -= k;
            }
        }

        /// <summary>Wszystkie kupione węzły (do napisów i testów).</summary>
        public static double kupionych(Sim sim) => GALEZIE.Sum(g => poziom(sim, g.id));
    }
}
