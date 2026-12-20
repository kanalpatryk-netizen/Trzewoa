// (20.12, prośba użytkownika: „przygotuj ten system tak, że do wszystkiego będzie inny kursor. W przyszłości ci je wyślę,
// póki co daj jakieś placeholdery”) KURSOR ROZKAZU: ekran gry co klatkę mówi, co zrobi klik w miejscu pod myszą
// (EkranGry.Cele.cs), a okno (Trzewia/Okno/Kursor.cs) pokazuje kursor tego rodzaju.
//
// Nowy kursor to plik `dane/grafika/kursory/<rodzaj>.png` (rodzaje niżej). Gra przycina go do nieprzezroczystych pikseli
// i zmniejsza jak rękawicę (KURSOR.rozmiar); punkt, który klika, to lewy górny róg przyciętego obrazka — chyba że
// w CZUBKI podano inny (w pikselach oryginalnego obrazka). Póki pliku nie ma, gra rysuje zastępczy: strzałkę
// z kolorowym znaczkiem.
using System.Collections.Generic;

namespace Trzewia.Aplikacja
{
    public static class KursorGry
    {
        /// <summary>Rodzaj kursora w tej klatce (ekran gry ustawia go co klatkę, inne ekrany — zwykły).</summary>
        public static string Rodzaj = ZWYKLY;

        public const string ZWYKLY = "zwykly";

        /// <summary>Rodzaje kursora i co znaczą (nazwa pliku w dane/grafika/kursory/ bez .png).</summary>
        public static readonly IReadOnlyDictionary<string, string> RODZAJE = new Dictionary<string, string>
        {
            [ZWYKLY] = "nic do zrobienia pod myszą (rękawica)",
            ["zaznacz"] = "postać z drużyny — klik ją zaznacza",
            ["idz"] = "zaznaczeni pójdą tam",
            ["kop"] = "grabarze wykują tę skałę",
            ["taras"] = "zaznaczeni wyjdą na taras i pójdą tam",
            ["atak"] = "Cerber — zaznaczeni ruszą na niego",
            ["zabij"] = "żywy potępiony — grabarz go zabije i zniesie na mięso",
            ["bierz"] = "trup potępionego — grabarz go zabierze na mięso",
            ["pracuj"] = "pomieszczenie albo plan — idą tam pracować",
            ["sen"] = "sypialnia — idą spać",
            ["dzwignia"] = "dźwignia — idą ciągnąć",
            ["oltarz"] = "ołtarz — idą do ołtarza",
            ["nie"] = "nikt z zaznaczonych tego nie zrobi",
        };

        /// <summary>Punkt klikający w pikselach oryginalnego obrazka, gdy nie lewy górny róg (na razie pusto).</summary>
        public static readonly Dictionary<string, (double x, double y)> CZUBKI = new Dictionary<string, (double x, double y)>();
    }
}
