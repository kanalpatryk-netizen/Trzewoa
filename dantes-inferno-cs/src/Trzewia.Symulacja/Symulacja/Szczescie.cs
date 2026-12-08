// 8.12 (prośba użytkownika): „A to, czy zostanie pobożny wysłuchany, będzie zależeć od poziomu szczęścia, którym też
// zajmiemy się później, bo będzie skomplikowany i nie będzie się dało go podejrzeć — będzie go widzieć tylko gra.”
//
// SZCZĘŚCIE — ukryty poziom 0..1 (StanLudu.szczescie; null — początkowy). Na razie zaślepka: stały poziom i szansa
// wysłuchania równa poziomowi. Celowo `internal`: interfejs (Trzewia.Gra) nie ma do niego dostępu — ani księga, ani okno
// ołtarza, ani panel dewelopera go nie pokażą. Widzą go tylko symulacja i testy.
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Trzewia.Testy")]

namespace Trzewia.Symulacja
{
    internal static class Szczescie
    {
        /// <summary>Poziom szczęścia na początku partii (i w zapisach sprzed 8.12).</summary>
        internal const double POCZATEK = 0.35;

        /// <summary>Poziom szczęścia ludu 0..1 — tylko dla gry.</summary>
        internal static double Poziom(Sim sim) => Math.Max(0, Math.Min(1, sim.lud.szczescie ?? POCZATEK));

        /// <summary>Szansa, że niebo wysłucha modlitwy o cud tego pobożnego (zaślepka: sam poziom szczęścia).</summary>
        internal static double SzansaWysluchania(Sim sim, Creature c) => Poziom(sim);

        /// <summary>Czy modlitwa o cud zostanie wysłuchana — jedno losowanie z ziarna partii (powtarzalne).</summary>
        internal static bool Wysluchany(Sim sim, Creature c) => sim.rng.next() < SzansaWysluchania(sim, c);
    }
}
