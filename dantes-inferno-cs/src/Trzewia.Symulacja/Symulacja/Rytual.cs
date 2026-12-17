// Port: alpha-1/src/sim/rytual.ts
using System;
using Trzewia.Nastawy;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyRytual;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyCzas;
using static Trzewia.Nastawy.NastawySwiat;
using static Trzewia.Nastawy.NastawyPomnik;
using static Trzewia.Symulacja.Tiles;
using static Trzewia.Symulacja.Dziennik;
using static Trzewia.Symulacja.Droga;
using static Trzewia.Symulacja.Wiadro;
using static Trzewia.Symulacja.Straznicy;
using static Trzewia.Symulacja.Pomnik;
using static Trzewia.Symulacja.Pielgrzymka;
using static Trzewia.Symulacja.Stworzenia;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public sealed class StanRytualu
    {
        /// <summary>Postęp nacji, która jest najbliżej przebicia — tylko do pokazania graczowi.</summary>
        public double postep;
        /// <summary>Nacja, która ostatnio ruszyła kamień.</summary>
        public double klan;
        public double wierni;
        public double pekniecia;
        /// <summary>Czy droga do rdzenia stoi otworem (w Kręgu Trzecim pieczęć zostaje cała — zawsze nie).</summary>
        public bool otwarta;
        /// <summary>Ile kafli skorupy stało w środkowej kolumnie na początku.</summary>
        public double skorupa;
    }

    /// <summary>
    /// Rytuał otwarcia rdzenia (Alpha, etap 5: modlitwa kruszy Wielki Pomnik) — postęp zapisuje się na nacji (patrz rytual.ts).
    /// </summary>
    public static class Rytual
    {
        static Typ_RYTUAL R => RYTUAL;
        static Typ_PIELGRZYMKA P => PIELGRZYMKA;

        /// <summary>
        /// (17.12, prośba użytkownika) W Kręgu Trzecim mnisi kruszą pieczęć 15 razy szybciej niż w nastawach z TS —
        /// pieczęć to już nie cała partia, tylko furtka do ofiary z głów Cerbera. Łąka zostaje przy dawnym tempie.
        /// </summary>
        public const double PIECZEC_SZYBCIEJ = 15;

        public static void tikRytualu(Sim sim, StanRytualu stan)
        {
            var w = sim.world;
            if (stan.skorupa == 0) stan.skorupa = POMNIK.pekniec;
            var liczniki = new JsMap<double, double>();
            var kierunek = new JsMap<double, double[]>();
            double najlepszy = -1, ilu = 0;

            foreach (var c in sim.creatures)
            {
                if (c.dead || c.race == Race.HUMAN) continue;
                var wPrzedsionku = c.job == Job.PIELGRZYM && Math.Abs(c.x - w.coreX) < P.przedsionekX && Math.Abs(c.y - w.przedsionekY) < P.przedsionekY;
                if (!wPrzedsionku && (Math.Abs(c.x - w.coreX) > R.promien || Math.Abs(c.y - w.coreY) > R.promien)) continue;
                if (c.devotion < R.minOddanie) continue;
                var n = liczniki.getOr(c.clan, 0) + 1;
                liczniki.set(c.clan, n);
                var k = kierunek.getOr(c.clan, null!) ?? new double[] { 0, 0 };
                k[0] += c.x - (w.coreX + 0.5); k[1] += c.y - (w.coreY + 0.5);
                kierunek.set(c.clan, k);
                if (n > ilu) { ilu = n; najlepszy = c.clan; }
            }

            double razem = 0;
            foreach (var n in liczniki.values()) razem += n;
            foreach (var kv in liczniki)
            {
                var id = kv.Key;
                if (stan.otwarta || pomnikRozbity(sim)) break;
                var n = razem;
                if (n < R.potrzebaWiernych || id != najlepszy) continue;
                // etap 3: dopóki trwa fala Strażników Snu, skorupa nie pęka
                if (falaTrwa(sim)) continue;
                // droga wiernych (25.10): pomnik słucha tylko tych, którzy zeszli wykopaną drogą
                if (sim.planDrogi?.szyb != null && czoloDrogi(sim) >= 0) continue;
                var klan = sim.klan(id);
                if (klan == null) continue;
                if (klan.dead && n > 0) klan.dead = false;
                var opor = 1 + klan.pekniecia * R.oporNaPekniecie;
                var przed = klan.rytual;
                var laska = (sim.koszmar ? R.koszmarMnoznik : 1) * (sim.laka ? 1 : PIECZEC_SZYBCIEJ);
                var wczesnie = R.wczesnieOd + (1 - R.wczesnieOd) * Math.Min(1, sim.tick / (TIKOW_NA_MINUTE * R.wczesnieMinut));
                klan.rytual = Math.Min(1, klan.rytual + R.tempo * laska * wczesnie * (Math.Min(R.maxWiernychLiczonych, n) / R.normaWiernych) * (R.podstawaOddania + klan.devotion) / opor);

                if (przed < R.kronikaStart && klan.rytual >= R.kronikaStart)
                {
                    sim.gdzie(w.coreX, w.przedsionekY)
                        .log(sim.laka ? $"{klan.name} zeszli do starej groty i modlą się przy kamieniu. Kamień drży."
                            : $"{klan.name} zeszli do krypty nad pieczęcią zejścia i nie chcą odejść. Modlą się, a pieczęć zejścia drży.", "wiara", $"rytual-start{JS.S(id)}");
                }
                else if (przed < R.kronikaPolowa && klan.rytual >= R.kronikaPolowa)
                {
                    sim.gdzie(w.coreX, w.przedsionekY)
                        .log(sim.laka ? "Modlitwa w grocie nie cichnie. Stary kamień zaczyna się rysować." : "Modlitwa w krypcie nie cichnie. Kamień pomnika zaczyna się rysować.", "otchlan", $"rytual-pol{JS.S(id)}");
                }

                if (klan.rytual >= 1) peknij(sim, stan, klan, id);
            }

            if (stan.otwarta && !falaTrwa(sim) && sim.tick % R.zejscieCo == 0)
            {
                var prowadzi = sim.klan(stan.klan >= 0 ? stan.klan : najlepszy);
                if (prowadzi != null)
                {
                    double idzie = 0, prob = 0;
                    foreach (var c in sim.creatures)
                    {
                        if (idzie >= R.zejscieNaRaz || prob >= R.zejscieProb) break;
                        if (c.dead || c.race == Race.HUMAN) continue;
                        if (c.clan != prowadzi.id && c.devotion <= R.zejscieObcyOddanie) continue;
                        if (c.devotion <= R.uwolnienieWlasne && prowadzi.devotion <= R.uwolnienieNacja) continue;
                        if (JS.Hypot(c.x - w.coreX, c.y - w.coreY) > R.zejscieZasieg) continue;
                        if (c.job == Job.DIG && c.jx == w.coreX && c.jy == w.coreY && c.droga != null) { idzie++; continue; }
                        prob++;
                        wyslijDoRdzenia(sim, c, R.zejscieTikow);
                        if (c.droga != null) idzie++;
                    }
                }
            }

            stan.wierni = razem;
            if (stan.klan < 0) stan.klan = najlepszy;
            double max = 0;
            foreach (var k in sim.clans) if (!k.dead && k.rytual > max) max = k.rytual;
            stan.postep = max;
        }

        /// <summary>Czy kafel leży w pustej komorze wokół rdzenia — wejście tam kończy drogę wiernych.</summary>
        public static bool wKomorze(Sim sim, double x, double y)
        {
            var w = sim.world;
            double dx = (x - w.coreX) / RDZEN.komoraX, dy = (y - w.coreY) / RDZEN.komoraY;
            return dx * dx + dy * dy <= 1 && w.passable(x, y);
        }

        /// <summary>Ilu pielgrzymów tej nacji jest właśnie w drodze albo na miejscu.</summary>
        public static double pielgrzymowKlanu(Sim sim, double clanId)
        {
            var w = sim.world;
            double n = 0;
            foreach (var c in sim.creatures)
            {
                if (c.dead || c.clan != clanId) continue;
                if (c.job == Job.PIELGRZYM || (Math.Abs(c.x - w.coreX) < P.wartaPudloX && Math.Abs(c.y - (w.coreY - P.wartaNadRdzeniem)) < P.wartaPudloY)) n++;
            }
            return n;
        }

        /// <summary>Jedzenie dla warty pod rdzeniem (Remake v2: porcje w wiadrach).</summary>
        public static double policzJedzeniePrzedsionka(Sim sim)
        {
            return porcjiWWiadrach(sim);
        }

        /// <summary>Postęp kruszenia całej skorupy w procentach (0–100).</summary>
        public static double procentSkorupy(Sim sim)
        {
            var r = sim.rytual;
            if (r.otwarta || pomnikRozbity(sim)) return 100;
            var potrzeba = POMNIK.pekniec;
            return Math.Min(99, Math.Floor(((r.pekniecia + r.postep) / potrzeba) * 100));
        }

        /// <summary>Jedno pęknięcie skorupy (z modlitwy albo z narzędzia dewelopera).</summary>
        static void peknij(Sim sim, StanRytualu stan, Clan klan, double id)
        {
            var w = sim.world;
            klan.rytual = 0;
            klan.pekniecia++;
            stan.pekniecia++;
            zapisz(sim, "rytual", $"pomnik pęka ({JS.S(procentSkorupy(sim))}%) — kują {klan.name}", w.coreX, w.coreY);
            sim.wiara += R.nagrodaWiary;
            stan.klan = id;
            // (11.12) łąka: pęknięcie starego kamienia widać w kronice (w kręgu mówi o nim pieczęć — Pomnik.cs)
            if (sim.laka) sim.gdzie(w.coreX, w.przedsionekY).log($"Stary kamień w grocie pękł od modlitwy (+{JS.S(R.nagrodaWiary)} wiary).", "wiara", "kamien-peka");
            // pęka pieczęć zejścia (stany i rozpad — Pomnik.cs), skorupa zostaje cała
        }

        /// <summary>Narzędzie dewelopera: wymuszone pęknięcie skorupy.</summary>
        public static void wymusPekniecie(Sim sim)
        {
            var stan = sim.rytual;
            if (stan.otwarta || pomnikRozbity(sim)) return;
            double id = stan.klan >= 0 && sim.klan(stan.klan)?.dead == false ? stan.klan : sim.clans.FindIndex(k => !k.dead && k.pop > 0);
            if (id < 0) return;
            peknij(sim, stan, sim.clans[(int)id], id);
        }
    }
}
