// (20.12, prośba użytkownika: „rzeczy takie jak ten krzyż albo jabłka nie mają być przy samej przedniej krawędzi tylko
// w różnych miejscach w tej głębi”) GŁĘBIA POD ZIEMIĄ: każda wykuta pustka ma GLEBIA kafli w głąb (rysunek:
// Rysunek/Swiat/Glebia3D.cs). Tu stoi, gdzie w tej głębi leżą rzeczy — wspólne dla rysunku i dla ludu, który do nich
// podchodzi. Głębokość to kafle za przekrojem: 0 — przedni skraj (przekrój), GLEBIA — tylna ściana.
// Wszystko wynika z ziarna rzeczy (id, położenie) — bez losowania z symulacji, więc partia idzie tak samo jak bez głębi.
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class Glebia
    {
        /// <summary>Głębia wykutej pustki (kafle).</summary>
        public const double GLEBIA = 6;
        /// <summary>Ołtarz z krzyżem na środku sali startowej — trochę w głębi, przed nim jest miejsce na modlitwę.</summary>
        public const double OLTARZ = 2.7;
        /// <summary>Pieczęć zejścia w krypcie (pomnik) — na środku posadzki krypty, da się ją obejść z przodu i z tyłu.</summary>
        public const double PIECZEC = 3.2;
        /// <summary>Pod tylną ścianą (półki, palenisko, nisza ze świecą, kosze ognia, krew na murach).</summary>
        public const double POD_SCIANA = GLEBIA - 0.7;
        /// <summary>Pochodnia w uchwycie na bocznej ścianie — blisko przodu, żeby świeciła na przekrój.</summary>
        public const double POCHODNIA = 1.1;
        /// <summary>Lina i drabiny w szybach.</summary>
        public const double LINA = 0;

        /// <summary>Liczba 0..1 z ziarna (bez stanu — ten sam wynik przy każdym rysunku i w każdej partii).</summary>
        public static double los(double n)
        {
            unchecked
            {
                int h = (JS.ToInt32(n) ^ (int)0x9e3779b9) * (int)0x85ebca6b;
                h = (h ^ (int)((uint)h >> 13)) * (int)0xc2b2ae35;
                return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0;
            }
        }

        /// <summary>Głębokość rzeczy z ziarna, w przedziale [od, do] kafli.</summary>
        public static double rzecz(double ziarno, double od, double @do) => od + (@do - od) * los(ziarno);

        /// <summary>Zapas (kosz jabłek, wór, kubeł, trup w krypcie): od przodu sali po jej tył.</summary>
        public static double zapasu(double id) => rzecz(id * 7 + 3, 0.9, 4.9);
        /// <summary>Trup na ziemi (rzeźnia, polegli): byle gdzie na posadzce.</summary>
        public static double trupa(double id) => rzecz(id * 11 + 5, 0.7, 4.7);
        /// <summary>Kupka urobku pod przodkiem.</summary>
        public static double kupki(double x, double y) => rzecz(x * 131 + y * 71, 0.5, 3.4);

        // ---- pokoje: wyposażenie (kuźnia, warsztat, sypialnia)
        /// <summary>Kowadło na pniu i stół warsztatu — wolno stojące, na środku izby.</summary>
        public const double KOWADLO = 2.3, STOL = 2.6;
        /// <summary>Dwa posłania sypialni: jedno pod tylną ścianą, drugie bliżej przodu.</summary>
        public static readonly double[] POSLANIA = { 4.3, 1.5 };

        // ---- loch, przedproże i komnata z dźwignią
        /// <summary>Dźwignia bramy w starej komnacie (ciągnący stają przed nią, na tej samej głębokości).</summary>
        public const double DZWIGNIA = 2.2;
        /// <summary>Kosze ognia w lochu, łańcuchy spod sklepienia.</summary>
        public const double KOSZ = 2.0, LANCUCH = 2.8;
        /// <summary>Dwa złamane filary w komnacie.</summary>
        public static readonly double[] FILARY = { 1.6, 3.9 };

        // ---- ruiny w skale
        /// <summary>Szyny i wózek starej kopalni — środkiem chodnika.</summary>
        public const double TORY = 2.4;
        /// <summary>Drewno ruiny (słupy, oczepy, zwalone belki) — bliżej tyłu, za drogą.</summary>
        public static double belki(double x, double y) => rzecz(x * 37 + y * 101, 3.4, 5.0);
        /// <summary>Zabytek na posadzce ruiny (n — numer ruiny).</summary>
        public static double zabytku(double n) => rzecz(n * 17 + 3, 1.2, 3.8);
    }
}
