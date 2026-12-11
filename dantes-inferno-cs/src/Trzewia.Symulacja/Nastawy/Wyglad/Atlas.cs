// Nastawy wyglądu atlasu. Liczby można zmienić bez kompilacji: dane/nastawy/wyglad-atlas.json.
using System.Collections.Generic;

namespace Trzewia.Nastawy
{
    public static partial class NastawyWygladAtlas
    {
        /// <summary>
        /// ATLAS — okno z tablicami (w grze i w menu). Wygląda jak reszta interfejsu: tło jak w menu i Ustawieniach, tytuł
        /// z ozdobnikami, pod nim działy, a pośrodku otwarta księga z pergaminu — na lewej karcie spis tablic działu, na
        /// prawej wybrana tablica. Treść tablic (nazwy, opisy, ryciny) jest w Trzewia.Gra/Atlas/Tablice.cs.
        /// „r” to rozmiar liter napisów wokół księgi; wymiary w × r.
        /// </summary>
        public static Typ_ATLAS ATLAS = new Typ_ATLAS
        {
            tytul = "Atlas",
            wsteczMenu = "‹ menu",
            wsteczGra = "‹ wróć do gry",
            postep = "odkryte {ile} z {z} tablic",
            wDziale = "odkryte {ile} z {z}",
            nowaTablica = "nowa tablica w atlasie",
            nieodkryta = "nieodkryta",
            nieodkrytaTytul = "Nieodkryta tablica",
            nieodkrytaOpis = "Tej tablicy jeszcze nie znasz. Odkryjesz ją w grze — atlas pamięta wszystko, co odkryłeś, także po przegranej.",
            koszt = "Koszt: ",
            podpowiedz = "strzałki w górę i w dół — tablice · w lewo i w prawo — działy · Esc — zamknij",
            podpowiedzWaska = "strzałki — tablice i działy · Esc — zamknij",
            drogaPoTikach = 2400,
            tlo = "#000000",
            tloAlfa = 0.86,
            tytulBarwa = "#d9d4cb",
            napis = "#a9a49c",
            napisWybrany = "#f2ede4",
            napisCichy = "#5f5b55",
            ozdobnik = "#78736c",
            rozmiar = 0.034,
            rozmiarMin = 14,
            rozmiarMax = 28,
            tytulRozmiar = 0.058,
            tytulMin = 24,
            tytulMax = 52,
            stronaProporcje = 0.8,
            ksiegaMax = 1500,
            oprawa = 14,
            rycinaCzesc = 0.4,
            rycinaMinCzesc = 0.2,
            pismoMin = 12,
            pismoMax = 20,
            kolkoKrok = 100,
            grupy = new string[] { "lud", "oltarz", "zasoby", "krag", "droga" },
        };
    }

    /// <summary>ATLAS — okno z tablicami (w grze i w menu).</summary>
    public sealed partial class Typ_ATLAS
    {
        /// <summary>------------------------------------------------------------------ napisy</summary>
        public string tytul;
        /// <summary>Powrót w lewym górnym rogu: w menu i w grze.</summary>
        public string wsteczMenu;
        public string wsteczGra;
        /// <summary>Pod tytułem; {ile} i {z} podmieniane na liczby.</summary>
        public string postep;
        /// <summary>Pod nagłówkiem spisu działu.</summary>
        public string wDziale;
        /// <summary>Pod tytułem zamiast postępu, gdy atlas otworzył się sam na świeżo odkrytej tablicy.</summary>
        public string nowaTablica;
        /// <summary>Nieodkryta tablica: w spisie, nagłówek i opis na karcie.</summary>
        public string nieodkryta;
        public string nieodkrytaTytul;
        public string nieodkrytaOpis;
        public string koszt;
        /// <summary>Pod księgą (szeroki i wąski ekran).</summary>
        public string podpowiedz;
        public string podpowiedzWaska;
        /// <summary>Tablica „Droga do wolności” otwiera się sama po tylu tikach nowej gry (przy domyślnym tempie 2× i 60 klatkach: 2400 ≈ 20 s).</summary>
        public double drogaPoTikach;
        /// <summary>
        /// ----------------------------------------------------------------- barwy
        /// Tło w menu; w grze świat zostaje pod spodem, przyciemniony do tloAlfa.
        /// </summary>
        public string tlo;
        public double tloAlfa;
        public string tytulBarwa;
        public string napis;
        public string napisWybrany;
        public string napisCichy;
        public string ozdobnik;
        /// <summary>
        /// ----------------------------------------------------------------- układ
        /// Rozmiar liter wokół księgi: wysokość ekranu × rozmiar (min–max).
        /// </summary>
        public double rozmiar;
        public double rozmiarMin;
        public double rozmiarMax;
        /// <summary>Tytuł „Atlas”: wysokość ekranu × tytulRozmiar (min–max).</summary>
        public double tytulRozmiar;
        public double tytulMin;
        public double tytulMax;
        /// <summary>Karta księgi: szerokość / wysokość; najszersza księga (px) i skóra oprawy wokół kart (px).</summary>
        public double stronaProporcje;
        public double ksiegaMax;
        public double oprawa;
        /// <summary>Rycina zajmuje najwyżej / co najmniej taką część wysokości karty.</summary>
        public double rycinaCzesc;
        public double rycinaMinCzesc;
        /// <summary>Pismo opisu tablicy (px): maleje, gdy opis się nie mieści.</summary>
        public double pismoMin;
        public double pismoMax;
        /// <summary>Tyle przewinięcia kółkiem to jedna tablica dalej (ząbek kółka = 100).</summary>
        public double kolkoKrok;
        /// <summary>Kolejność działów.</summary>
        public string[] grupy;
    }
}
