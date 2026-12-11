// Wygenerowane z alpha-1/src/nastawy/wyglad/postacie.ts przez narzedzia/nastawy/nastawy-cs.mjs — nie zmieniać ręcznie.
// Liczby zmienia się w TS (i generuje od nowa) albo bez kompilacji: dane/nastawy/wyglad-postacie.json.
using System.Collections.Generic;

namespace Trzewia.Nastawy
{
    /// <summary>Nastawy z alpha-1/src/nastawy/wyglad/postacie.ts — pola jak eksporty w TS.</summary>
    public static partial class NastawyWygladPostacie
    {

        /// <summary>Najszybszy krok, jaki oko jeszcze czyta (kroków na sekundę) — przy tempie ×8 nogi zlewały się w mgłę.</summary>
        public static double MAKS_KROKOW_NA_SEKUNDE = 3.2;
    }

    /// <summary>
    /// POSTACIE — sylwetki mieszkańców na płycie.
    ///
    /// Budowa: długości kończyn i tułowia jako ułamek wzrostu postaci,
    /// grubości jako ułamek wzrostu (większe = masywniej).
    /// </summary>
    public sealed partial class Budowa
    {
        public double udo;
        public double lydka;
        public double tulow;
        public double bark;
        public double pas;
        public double glowa;
        public double ramie;
        public double przedramie;
        public double grubUda;
        public double grubRamienia;
    }
}
