// Oprawa walki, etap 7b (docs/plan-oprawy-cerber.md; użytkownik 22.11, film 4:02): treść napisów końcowych po wygranej
// w Kręgu Trzecim (ekran EkranNapisow). 10.12 — treść od użytkownika (docs/napisy-koncowe.md): Inicjator, Muzyka
// (czarno-biała: biała plama z logo Pillow Bleach na czarnym tle, „mają być mocno wyróżnieni”), Podłożenie głosu,
// Grafika, Obliczenia i balans. Potem (też 10.12) Programowanie, Efekty dźwiękowe, Testerzy, Podziękowania (na razie
// puste) i dawne propozycje: „Dollum przedstawia”, „na motywach Boskiej komedii”, podpis Brycha, narzędzia i kroje, wers
// Dantego na końcu. Żeby zmienić treść, wystarczy poprawić te listy: kolejność = kolejność na ekranie, rodzaj linijki
// decyduje o jej wyglądzie.
namespace Trzewia.Aplikacja
{
    public static class NapisyKoncowe
    {
        /// <summary>
        /// Rodzaj linijki: duży tytuł, podtytuł, dopisek (mały, szary), nagłówek działu, zwykła linijka, drobna linijka
        /// (mała, biała — spisy narzędzi i krojów), rola (rola po lewej, osoba po prawej), odstęp, sekcja muzyki (biała
        /// plama z logo zespołu i nazwiska — treść w ZESPOL, LOGO_ZESPOLU, MUZYCY), obrazek (tekst — plik w dane/, wys —
        /// wysokość w „r”; logo i podpis z menu, białe na czarnym), cytat, ostatnia (zostaje na środku).
        /// </summary>
        public enum Rodzaj { Tytul, Podtytul, Dopisek, Dzial, Linijka, Drobna, Rola, Odstep, Muzyka, Obraz, Cytat, Ostatnia }

        /// <summary>Linijka napisów: rodzaj i tekst, w roli jeszcze osoba (po prawej), w obrazku jego wysokość.</summary>
        public readonly struct Wpis
        {
            public readonly Rodzaj rodzaj;
            public readonly string tekst, osoba;
            public readonly double wys;
            public Wpis(Rodzaj rodzaj, string tekst = "", string osoba = "", double wys = 0)
            { this.rodzaj = rodzaj; this.tekst = tekst; this.osoba = osoba; this.wys = wys; }
        }

        public static readonly Wpis[] TEKST =
        {
            new Wpis(Rodzaj.Obraz, "grafika/menu/zespol-dollum.png", wys: 6.5),
            new Wpis(Rodzaj.Dopisek, "przedstawia"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Tytul, "TRZEWIA"),
            new Wpis(Rodzaj.Podtytul, "Dante's Inferno"),
            new Wpis(Rodzaj.Dopisek, "na motywach „Boskiej komedii” Dantego Alighieri"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Inicjator"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Obraz, "grafika/menu/zespol-podpis-brych.png", wys: 2.2),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Muzyka, "Muzyka"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Programowanie"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Podłożenie głosu"),
            new Wpis(Rodzaj.Rola, "Mnich", "Paweł Gierczyński"),
            new Wpis(Rodzaj.Rola, "Rycerz", "Milan Wieczorek"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Efekty dźwiękowe"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Grafika"),
            new Wpis(Rodzaj.Linijka, "Robert Sadło"),
            new Wpis(Rodzaj.Linijka, "Oliwia Latko"),
            new Wpis(Rodzaj.Linijka, "Robert Tomala"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Obliczenia i balans"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Linijka, "Martyna Sadło"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Testerzy"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Linijka, "Martyna Sadło"),
            new Wpis(Rodzaj.Linijka, "Oliwia Latko"),
            new Wpis(Rodzaj.Linijka, "Anastazja Shutko"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Narzędzia"),
            new Wpis(Rodzaj.Drobna, ".NET · SkiaSharp · HarfBuzz · SDL3 · ANGLE · NLayer"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Kroje pisma"),
            new Wpis(Rodzaj.Drobna, "EB Garamond · Cormorant Garamond · Almendra · Liberation Sans"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Podziękowania"),
            // (użytkownik 10.12: „Podziękowania narazie zostawiamy puste ale będą później” — osoby dopisać tu,
            // jako Rodzaj.Linijka)
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Cytat, "E quindi uscimmo a riveder le stelle."),
            new Wpis(Rodzaj.Dopisek, "I wyszliśmy znów ujrzeć gwiazdy."),
            new Wpis(Rodzaj.Dopisek, "— Dante Alighieri, „Piekło”, pieśń XXXIV"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Ostatnia, "Koniec"),
        };

        /// <summary>Sekcja muzyki: zespół, jego logo (białe kreski — w białej plamie rysowane na czarno) i kto gra.</summary>
        public const string ZESPOL = "Pillow Bleach";
        public const string LOGO_ZESPOLU = "grafika/menu/zespol-pillow-bleach.png";
        public static readonly string[] MUZYCY = { "Bartosz Gąsior", "Milan Wieczorek", "Paweł Gierczyński" };
    }
}
