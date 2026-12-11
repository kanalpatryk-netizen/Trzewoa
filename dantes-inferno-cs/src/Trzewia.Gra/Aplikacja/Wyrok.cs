// Wyrok po partii i osiągnięcia. (11.12: zapisy partii — osobno, w Zapisy.cs.)
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyCzas;
using static Trzewia.Nastawy.NastawyCele;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Aplikacja
{
    /// <summary>
    /// Wyrok po partii: dlaczego to się tak skończyło i jedna rada na następny raz.
    /// </summary>
    public sealed class WyrokPartii
    {
        public string przyczyna = "", rada = "";
        /// <summary>Jak daleko zaszła droga do Uwolnienia — to, co warto pamiętać z tej partii.</summary>
        public string etap = "";
        /// <summary>v4 beta: liczby z całej partii (jedna linijka).</summary>
        public string statystyki = "";
    }

    public static class Wyrok
    {
        /// <summary>Czas, najwięcej ludu naraz, polegli, wskrzeszeni, wykopane bloki, karty wydarzeń.</summary>
        public static string statystyki(Sim sim)
        {
            var sek = Math.Floor(sim.tick / (TIKOW_NA_MINUTE / 60));
            return $"{Js.Js.S(Math.Floor(sek / 60))}:{Js.Js.S(sek % 60).PadLeft(2, '0')} min · najwięcej ludu {Js.Js.S(sim.stat.ludMax)} · poległych {Js.Js.S(sim.stat.ludZgonow)} · wskrzeszonych {Js.Js.S(sim.stat.wskrzeszen)}"
                + $" · bloków wykopanych {Js.Js.S(sim.dug)} · kart {Js.Js.S(sim.stat.kart)}";
        }

        public static WyrokPartii wyrok(Sim sim)
        {
            var rodzaj = (sim.ending ?? "upadek").Split(':')[0];
            var minut = Math.Max(1, Math.Floor(sim.tick / TIKOW_NA_MINUTE + 0.5));
            var oddanie = sim.clans.Aggregate(0.0, (m, k) => Math.Max(m, k.devotion));
            var pek = sim.rytual.pekniecia;

            var etap = rodzaj == "uwolnienie" ? $"Droga przebyta w {Js.Js.S(minut)} min."
                : sim.lud.pomnik != null && sim.lud.pomnik.faza != "stoi" ? "Najdalej: Pieczęć zejścia legła w gruzach, a Cerber wstał — zabrakło tylko ostatniego uderzenia."
                : pek > 0 ? $"Najdalej: Pieczęć zejścia pękła do {Js.Js.S(Rytual.procentSkorupy(sim))}%. Brakowało niewiele."
                : oddanie > 0.6 ? "Najdalej: ktoś uwierzył dość mocno, ale nie zszedł do krypty — zabrakło drogi."
                : "Najdalej: nikt nie uwierzył w ciebie dość mocno, by zejść do krypty.";

            if (rodzaj == "uwolnienie")
                return new WyrokPartii
                {
                    przyczyna = "Mnisi skruszyli modlitwą pieczęć zejścia, a rycerz pokonał Cerbera, który w niej spał.",
                    rada = "Spróbuj szybciej — i tak, żeby jak najmniej ludu zostało na ziemi jako trupy. Osiągnięcia podpowiadają, co jeszcze da się zrobić.",
                    etap = etap, statystyki = statystyki(sim),
                };
            // upadek: nie żyje żaden mnich
            return new WyrokPartii
            {
                przyczyna = "Zabrakło mnichów — nikt już nie skruszy pieczęci zejścia.",
                rada = "Drużyna jest stała: pilnuj obu mnichów jak oka w głowie — karm ich, nie posyłaj ostatniego do krypty bez straży i trzymaj z dala od tarasu, po którym chodzi Cerber.",
                etap = etap, statystyki = statystyki(sim),
            };
        }
    }

    public sealed class Osiagniecie
    {
        public string id = "", nazwa = "";
        /// <summary>Co trzeba zrobić — jedno zdanie.</summary>
        public string opis = "";
        /// <summary>Czy ta partia je zdobywa (wołane raz, na końcu).</summary>
        public Func<Sim, bool, bool> sprawdz = null!;
    }

    /// <summary>Podsumowanie skończonej partii: nowe osiągnięcia.</summary>
    public sealed class Podsumowanie { public List<Osiagniecie> nowe = new List<Osiagniecie>(); }

    /// <summary>
    /// Osiągnięcia — cele dodatkowe, sprawdzane raz, na końcu partii. Zdobyte zostają w plikach gracza, między partiami.
    /// Progi są w nastawach (CELE). (11.12) Bez celów z pierwszych wersji gry (ryt „Nakarm”, wiadro zjeżdżające z góry) —
    /// zdobyte dawniej nie liczą się, bo zdobyte() bierze tylko te z obecnej listy.
    /// </summary>
    public static class Osiagniecia
    {
        static string PLIK => "osiagniecia-krag.json";

        public static readonly Osiagniecie[] OSIAGNIECIA =
        {
            new Osiagniecie { id = "pierwsza", nazwa = "Pierwsze zejście", opis = "Wygraj pierwszą partię.", sprawdz = (_s, w) => w },
            new Osiagniecie { id = "szybko", nazwa = "Jak kamień w studnię", opis = $"Wygraj w mniej niż {Js.Js.S(CELE.szybkoMinut)} minut czasu gry.", sprawdz = (s, w) => w && s.tick < CELE.szybkoMinut * TIKOW_NA_MINUTE },
            new Osiagniecie { id = "syci", nazwa = "Pełne wiadra", opis = "Wygraj tak, żeby nikt z ludu nie umarł z głodu.", sprawdz = (s, w) => w && s.stat.zGlodu == 0 },
            new Osiagniecie { id = "ocaleni", nazwa = "Mało grobów", opis = $"Wygraj, tracąc najwyżej {Js.Js.S(CELE.zgonowMaks)} z ludu.", sprawdz = (s, w) => w && s.stat.ludZgonow <= CELE.zgonowMaks },
            new Osiagniecie { id = "bezWskrzeszen", nazwa = "Bez cudów przy mensie", opis = "Wygraj, ani razu nie wskrzeszając nikogo przy ołtarzu.", sprawdz = (s, w) => w && s.stat.wskrzeszen == 0 },
            new Osiagniecie { id = "rozum", nazwa = "Trzeźwe głowy", opis = "Wygraj bez ani jednego napadu obłędu.", sprawdz = (s, w) => w && (s.stat.napadowObledu ?? 0) == 0 },
            new Osiagniecie { id = "druzyna", nazwa = "Cała drużyna", opis = "Wygraj, nie tracąc nikogo z ludu.", sprawdz = (s, w) => w && s.stat.ludZgonow == 0 },
            new Osiagniecie { id = "helmy", nazwa = "Kilofy zamiast mieczy", opis = "Wygraj partię, w której grabarze musieli założyć hełmy.", sprawdz = (s, w) => w && s.stat.helmy > 0 },
            new Osiagniecie { id = "weterani", nazwa = "Stara gwardia", opis = $"Miej naraz {Js.Js.S(CELE.weteranow)} weteranów.", sprawdz = (s, _w) => s.stat.weteranowMax >= CELE.weteranow },
            new Osiagniecie { id = "ludna", nazwa = "Więcej rąk", opis = $"Miej naraz {Js.Js.S(CELE.lud)} postaci ludu.", sprawdz = (s, _w) => s.stat.ludMax >= CELE.lud },
            new Osiagniecie { id = "dlon", nazwa = "Wyrwani z dłoni", opis = "Odepchnij Cudem dłoń z otchłani, zanim kogoś chwyci.", sprawdz = (s, _w) => s.stat.odepchnieta > 0 },
            new Osiagniecie { id = "dlug", nazwa = "Dłużnik", opis = "Weź krew od głębi i mimo to wygraj.", sprawdz = (s, w) => w && s.stat.dlug > 0 },
        };

        static List<string> wczytaj()
        {
            try
            {
                var raw = Gospodarz.Pliki.Czytaj(PLIK);
                var wynik = new List<string>();
                if (raw != null && Json.Czytaj(raw) is List<object?> l) foreach (var x in l) if (x is string s && !wynik.Contains(s)) wynik.Add(s);
                return wynik;
            }
            catch { return new List<string>(); }
        }

        /// <summary>Zdobyte osiągnięcia (id) — tylko te, które są na obecnej liście (stare z dawnych wersji nie liczą się).</summary>
        public static HashSet<string> zdobyte()
        {
            var juz = wczytaj();
            return new HashSet<string>(OSIAGNIECIA.Where(o => juz.Contains(o.id)).Select(o => o.id));
        }

        /// <summary>
        /// Podsumowanie skończonej partii: zapisuje nowe osiągnięcia. Liczy się raz na partię — wczytany po końcu zapis
        /// nie liczy ich drugi raz.
        /// </summary>
        public static Podsumowanie podsumujPartie(Sim sim)
        {
            if (sim.ending == null) return new Podsumowanie();
            var wygrana = sim.ending.StartsWith("uwolnienie");
            if (sim.stat.podsumowana != 0) return sim.podsumowanie as Podsumowanie ?? new Podsumowanie();
            sim.stat.podsumowana = 1;
            var @out = new Podsumowanie();
            var juz = wczytaj();
            foreach (var o in OSIAGNIECIA)
            {
                if (juz.Contains(o.id)) continue;
                if (o.sprawdz(sim, wygrana)) { juz.Add(o.id); @out.nowe.Add(o); }
            }
            try { Gospodarz.Pliki.Zapisz(PLIK, Json.Pisz(juz.Cast<object?>().ToList())); } catch { /* bez plików gracza */ }
            sim.podsumowanie = @out;
            return @out;
        }
    }

}
