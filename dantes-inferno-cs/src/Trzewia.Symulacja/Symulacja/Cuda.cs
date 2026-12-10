// 8.12 (prośba użytkownika): „Pobożni mogą przy ołtarzu modlić się o cuda, cudów dodamy dużo później. A to, czy zostanie
// pobożny wysłuchany, będzie zależeć od poziomu szczęścia” (Szczescie.cs — ukryty, widzi go tylko gra).
//
// MODLITWA O CUD — rytuał przy ołtarzu jak inne (Oltarz.cs: odprawRytual, tikOltarza, przerwij), tylko jego liczby i skutek
// są tu, bo nastawy ołtarza są wygenerowane z Alphy 1 (test pilnuje zgodności z TS). Mnich klęczy przy ołtarzu; gdy skończy,
// gra losuje ze szczęścia, czy niebo go wysłuchało. Wysłuchany — dostaje cud z listy CUDA (wagi), ale lista jest na razie
// pusta, więc i wysłuchany, i niewysłuchany słyszy to samo: „niebo milczy” (z napisu nie da się wyczytać szczęścia).
using System;
using System.Collections.Generic;
using System.Linq;

namespace Trzewia.Symulacja
{
    /// <summary>Cud, o który można się wymodlić: nazwa, waga w losowaniu i skutek (kto się modlił).</summary>
    public sealed class Cud
    {
        public string id = "", nazwa = "";
        public double waga = 1;
        public Action<Sim, Creature>? skutek;
    }

    public static class Cuda
    {
        /// <summary>Rodzaj rytuału ołtarza (RytualOltarza.rodzaj).</summary>
        public const string RYTUAL = "modlitwaOCud";
        public const string NAZWA = "Modlitwa o cud";
        /// <summary>Ile trwa (tiki; 120 na sekundę) i ile kosztuje krwi — na razie nic: cudów jeszcze nie ma.</summary>
        public const double TIKOW = 20 * 120, KREW = 0;
        /// <summary>Jedno zdanie do okna ołtarza (nic o szczęściu — tego gracz nie widzi).</summary>
        public static string Opis => $"{Krag.T("Pobożny", "Mnich")} klęczy i prosi niebo o cud ({Js.Js.S(TIKOW / 120)} s). Czy zostanie wysłuchany — tego nie wie nikt.";

        /// <summary>Cuda, o które można się wymodlić. Pusta — „cudów dodamy dużo później”.</summary>
        public static readonly List<Cud> CUDA = new List<Cud>();

        /// <summary>Modlitwa skończona: wysłuchany (szczęście) i jest cud do dania — cud; inaczej niebo milczy.</summary>
        internal static void Wysluchaj(Sim sim, Creature c, Sim tu) => Wysluchaj(sim, c, tu, CUDA);

        /// <summary>To samo z podaną listą cudów (testy — żeby nie ruszać wspólnej listy).</summary>
        internal static void Wysluchaj(Sim sim, Creature c, Sim tu, IReadOnlyList<Cud> cuda)
        {
            var st = sim.lud.oltarz ??= new StanOltarza();
            st.modlitwOCud = (st.modlitwOCud ?? 0) + 1;
            var wysluchany = Szczescie.Wysluchany(sim, c);
            var cud = wysluchany ? Wylosuj(sim, cuda) : null;
            if (wysluchany) st.wysluchanych = (st.wysluchanych ?? 0) + 1;
            if (cud == null)
            {
                tu.log($"{Krag.T("Pobożny", "Mnich")} modlił się przy ołtarzu o cud. Niebo milczy.", "wiara");
                return;
            }
            st.cudow = (st.cudow ?? 0) + 1;
            cud.skutek?.Invoke(sim, c);
            sim.efekt(c.x, c.y, "cud");
            tu.log($"Cud przy ołtarzu: {cud.nazwa}.", "wiara");
        }

        /// <summary>Cud z listy według wag (null — lista pusta).</summary>
        static Cud? Wylosuj(Sim sim, IReadOnlyList<Cud> cuda)
        {
            var suma = cuda.Sum(k => Math.Max(0, k.waga));
            if (suma <= 0) return null;
            var r = sim.rng.next() * suma;
            foreach (var k in cuda) { r -= Math.Max(0, k.waga); if (r < 0) return k; }
            return cuda[cuda.Count - 1];
        }
    }
}
