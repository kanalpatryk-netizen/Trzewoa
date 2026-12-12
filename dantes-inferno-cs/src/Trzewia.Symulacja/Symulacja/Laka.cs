// (11.12, prośba użytkownika) ŁĄKA — krok świata nowego samouczka (Sim.step woła Laka.tik zamiast Krag.tikKregu).
//
// Świat i układ obozu — World.generujLake (WorldLaka.cs). Tu: to, co w kręgu robiły zmiany kręgu (siła od chodzenia,
// kopanie ziemi z pochodniami i urobkiem, obłęd, małe zapasy), a do tego owce (Owce.cs), wilk (Wilk.cs) i budowy na ziemi
// (Pomieszczenia: pokój nad trawą stawia się z drewna — BudowaNaZiemi).
//
// Krąg tego kodu nie woła — partie w kręgu są takie same jak przed łąką (los, kolejność, zapis).
using System;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Stan łąki (zapis gry: StanLudu.laka).</summary>
    public sealed class StanLaki
    {
        /// <summary>Owce i jagnięta (z zagryzionymi, które leżą na trawie), numer ostatniej, czy stado już wypuszczone.</summary>
        public List<Owca> owce = new List<Owca>();
        public double nr;
        public bool? stado;
        /// <summary>Kiedy urodziło się ostatnie jagnię; ile owiec zarżnięto i zabrano do rzeźni.</summary>
        public double? jagnieT;
        public double zabitych;
        /// <summary>Ile razy przyszedł wilk, ile owiec zagryzł, czy uciekł albo padł (ostatni).</summary>
        public double wilkow, zagryzl;
        public string? wilkKoniec;
    }

    public static class Laka
    {
        /// <summary>Krok łąki (co tik, z Sim.step).</summary>
        public static void tik(Sim sim)
        {
            // jak w kręgu (ZmianyKregu.tik): siła rośnie od chodzenia, pochodnie się dopalają, urobek się zsypuje,
            // obłęd (na łące rośnie tylko pod ziemią), jedzenie z worów
            Sila.Chod(sim);
            KopanieZiemi.tik(sim);
            Obled.Krok(sim);
            Tobolki.tik(sim);
            Owce.tik(sim);
            Wilk.tik(sim);
            if (sim.tick % 30 == 7) rycerzeNaWilka(sim);
        }

        /// <summary>
        /// Rycerze (i grabarze w hełmach) ruszają na wilka, gdy podejdzie do obozu albo do stada — jak na Strażnika w kręgu:
        /// walka idzie Walka.walkaRycerza (doFight). Głodny bije się tylko z bliska.
        /// </summary>
        static void rycerzeNaWilka(Sim sim)
        {
            var wilk = Wilk.wilk(sim);
            foreach (var c in sim.creatures)
            {
                if (c.dead || !walczacy(c)) continue;
                var obecny = sim.creatureById(sim.target.getOr(c.id, -1));
                if (wilk == null || wilk.wilkStan == "ucieka")
                {
                    // wilk uciekł albo padł — wracają do swoich zajęć
                    if (c.job == Job.FIGHT && (obecny == null || obecny.dead || obecny.wilk == true)) { sim.target.delete(c.id); c.jt = 0; c.zamiarDo = sim.tick; }
                    continue;
                }
                if (c.job == Job.FIGHT && obecny == wilk) continue;
                if (c.polecenie != null && c.polecenie.dokladnie == true) continue;
                var d = JS.Hypot(wilk.x - c.x, wilk.y - c.y);
                var glodny = c.hunger > LUD.glodSam;
                if (d > (glodny ? 6 : Wilk.RYCERZ_WIDZI) || !Wilk.naLace(sim, wilk)) continue;
                sim.target.set(c.id, wilk.id);
                c.job = Job.FIGHT; c.jt = 600; c.droga = null;
                c.zamiar = "walczy z wilkiem";
                c.zamiarDo = sim.tick + 600;
                c.wyprawa = false;
            }
        }
    }
}
