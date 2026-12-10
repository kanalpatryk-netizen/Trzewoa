// Oprawa walki, etap 7b (docs/plan-oprawy-cerber.md; użytkownik 22.11, film 4:02): treść napisów końcowych po wygranej
// w Kręgu Trzecim (ekran EkranNapisow). 10.12 — treść od użytkownika (docs/napisy-koncowe.md): Inicjator, Muzyka
// (czarno-biała: biała plama z logo Pillow Bleach na czarnym tle, „mają być mocno wyróżnieni”), Podłożenie głosu,
// Grafika, Obliczenia i balans. Żeby zmienić treść, wystarczy poprawić te listy: kolejność = kolejność na ekranie, rodzaj linijki decyduje
// o jej wyglądzie.
namespace Trzewia.Aplikacja
{
    public static class NapisyKoncowe
    {
        /// <summary>
        /// Rodzaj linijki: duży tytuł, podtytuł, nagłówek działu, zwykła linijka, rola (rola po lewej, osoba po prawej),
        /// odstęp, sekcja muzyki (biała plama z logo zespołu i nazwiska — treść w ZESPOL, LOGO_ZESPOLU, MUZYCY), ostatnia
        /// (zostaje na środku).
        /// </summary>
        public enum Rodzaj { Tytul, Podtytul, Dzial, Linijka, Rola, Odstep, Muzyka, Ostatnia }

        /// <summary>Linijka napisów: rodzaj i tekst, a w roli jeszcze osoba (po prawej).</summary>
        public readonly struct Wpis
        {
            public readonly Rodzaj rodzaj;
            public readonly string tekst, osoba;
            public Wpis(Rodzaj rodzaj, string tekst = "", string osoba = "") { this.rodzaj = rodzaj; this.tekst = tekst; this.osoba = osoba; }
        }

        public static readonly Wpis[] TEKST =
        {
            new Wpis(Rodzaj.Tytul, "TRZEWIA"),
            new Wpis(Rodzaj.Podtytul, "Dante's Inferno"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Inicjator"),
            new Wpis(Rodzaj.Linijka, "Patryk Brych"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Muzyka, "Muzyka"),
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Dzial, "Podłożenie głosu"),
            new Wpis(Rodzaj.Rola, "Mnich", "Paweł Gierczyński"),
            new Wpis(Rodzaj.Rola, "Rycerz", "Milan Wieczorek"),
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
            new Wpis(Rodzaj.Odstep),
            new Wpis(Rodzaj.Ostatnia, "Koniec"),
        };

        /// <summary>Sekcja muzyki: zespół, jego logo (białe kreski — w białej plamie rysowane na czarno) i kto gra.</summary>
        public const string ZESPOL = "Pillow Bleach";
        public const string LOGO_ZESPOLU = "grafika/menu/zespol-pillow-bleach.png";
        public static readonly string[] MUZYCY = { "Bartosz Gąsior", "Milan Wieczorek", "Paweł Gierczyński" };
    }
}
