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
        /// <summary>Kolumna liny przy wejściu na drogę wiernych (Laka.linaWejscia) — gdy lejek się poszerzy, lina przechodzi dalej.</summary>
        public double? linaWejscia;
        /// <summary>Samouczek: do lekcji liny lejek przy schodach zostaje bez liny — w tej lekcji gracz wiesza ją sam.</summary>
        public bool? bezLinyWejscia;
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
            if (sim.tick % 60 == 23) linaWejscia(sim);
        }

        /// <summary>
        /// (12.12) Lina przy wejściu na drogę wiernych (Pielgrzymka.planLaki): schody schodzą pod trawę, a sypka darń nad
        /// nimi się osypuje — w trawie zostaje lejek. Od strony szczytu schodów wchodzi się do niego i wychodzi stopniami,
        /// ale z drugiej strony ściana lejka jest za wysoka: przy niej sama spada lina, jak przy dole na urobek
        /// (KopanieZiemi.linyDolu). Inaczej kto zszedł na łąkę za schodami, nie wróciłby już do obozu. W samouczku tę linę
        /// wiesza gracz (lekcja „Lina”) — do niej lina sama nie spada (StanLaki.bezLinyWejscia).
        /// </summary>
        static void linaWejscia(Sim sim)
        {
            var st = Owce.stan(sim);
            if (st.bezLinyWejscia == true || miejsceLinyWejscia(sim) is not { } m) return;
            var w = sim.world;
            if (st.linaWejscia is double stara && stara != m.x)
                for (var y = m.y; y < m.y + 12 && w.inb(stara, y); y++) w.lina[w.idx(stara, y)] = 0;
            st.linaWejscia = m.x;
            var dno = m.y;
            while (w.inb(m.x, dno + 1) && w.passable(m.x, dno + 1)) dno++;
            for (var y = m.y; y < dno; y++) w.lina[w.idx(m.x, y)] = 1;
        }

        /// <summary>
        /// Gdzie przy wejściu na drogę wiernych powinna wisieć lina: kafel trawy nad lejkiem, tuż przy jego ścianie od
        /// strony obozu (hak wbija się w jej krawędź) — null, póki lejka nie ma.
        /// </summary>
        public static (double x, double y)? miejsceLinyWejscia(Sim sim)
        {
            var p = sim.planDrogi;
            if (!sim.laka || p == null || p.sciezka.Count == 0) return null;
            var w = sim.world;
            var gora = w.salaStart.y;
            var szczyt = p.sciezka[p.sciezka.Count - 1];
            double x0 = szczyt % w.w;
            if (JS.ToInt32(szczyt / w.w) != gora) return null;
            // pierwsza kolumna za lejkiem, w której trawa znów ma pod sobą grunt — lina wisi tuż przed nią
            for (var x = x0 + 1; x < x0 + 12 && w.inb(x, gora + 1); x++)
                if (w.solid(x, gora + 1)) return x - 1 > x0 ? (x - 1, gora) : null;
            return null;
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
