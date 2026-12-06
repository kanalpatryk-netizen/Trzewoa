// Przeliczenie, kiedy postać ludu musi iść po jedzenie (5.12, prośba użytkownika: „stwórz system przeliczenia kiedy
// jednostka musi iść po jedzenie, bo teraz jest to po prostu błędne i jednostki umierają po drodze do jedzenia
// (oczywiście ma być w tym margines błędu)”).
//
// Co było źle (pomiar: partie botów, ziarna 1–12): postać ruszała do wiadra przy stałym progu głodu (0,6), bez względu na
// to, jak daleko ma do jedzenia. Na drogę dostawała czas `noszenieTikow + kafli × tikowNaKafel` (14 tików na kafel), a
// prawdziwy chód jest wolniejszy: rycerz po schodach drogi wiernych ok. 23 tiki na kafel, obżarty i w ulewie ponad 35.
// Czas kończył się kafel czy dwa przed wiadrem — postać uznawała, że „nie doszła”, odpuszczała wszystkie wiadra na 10 s
// (LUD.spizarniaPrzerwa) i wracała do pracy, by umrzeć z głodu w drodze. Spod krypty (droga 200–260 kafli) ruszała przy
// głodzie 0,6, a dochodziła przy 0,9–1,0.
//
// Teraz (tylko Krąg ze zmianami — ZmianyKregu.Aktywne; bez zmian liczy się jak w TS):
//   1. Czas drogi do najbliższego jedzenia (wiadro stojące z porcjami, kosz przy kracie, wiadro, które właśnie zjeżdża)
//      liczy się po prawdziwej drodze (szukajDrogi) kafel po kaflu: w bok, w górę (wspinaczka albo schody), w dół —
//      z szybkością tej postaci (rola, zbroja, weteran, obżarstwo, ulewa, woda).
//   2. Czas do głodu: ile tików, zanim głód dojdzie do K.glodZabija (od tej chwili głód zjada życie) — bez ulgi
//      pielgrzyma (w drodze do wiadra pielgrzymem już nie jest).
//   3. Margines błędu: postać musi ruszyć, gdy czas do głodu ≤ czas drogi × (1 + MARGINES) + ZAPAS_TIKOW.
//      Pomiar (5.12, boty rozsądny/budowniczy/speedrun, ziarna 1–12, 1049 dróg do wiadra ≥ 20 kafli): prawdziwy czas
//      drogi / wyliczony — mediana 0,97, 99% ≤ 1,26, najwięcej 1,32; prawdziwy głód w drodze / wyliczony — 99% ≤ 1,13,
//      najwięcej 1,18 (ulewa zaczęła się w drodze). Razem najgorzej ok. 1,56 × — margines 1,5 × i 10 s to pokrywa.
//   4. Na drogę dostaje tyle samo (czas drogi × (1 + MARGINES) + ZAPAS_TIKOW, nie mniej niż dawniej) — nie zawraca
//      kafel przed wiadrem. Gdy mimo to nie zdąży, a głód jest pilny, szuka drogi znów po PONOW_PO tikach, zamiast
//      odpuszczać jedzenie na 10 s.
//   5. Kto musi iść, przerywa każde zajęcie poza drogą do jedzenia, niesieniem jedzenia i walką rycerza (rycerzowi
//      w walce jedzenie przynoszą — kurierzy); mnich nie zostaje przy wrogu, gdy musi iść jeść.
//   6. Kto musi jeść, a nie ma do jedzenia drogi (np. w lochu za opuszczoną kratą), dostaje je od kuriera, choć nie
//      stacjonuje (Stworzenia.glodnyDoNakarmienia).
// Rozkaz ze sterowania postacią (Polecenie.dokladnie) nie jest przerywany — postacią prowadzi wtedy gracz.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using static Trzewia.Nastawy.NastawyStworzenia;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyLoch;
using static Trzewia.Symulacja.Races;
using static Trzewia.Symulacja.Lud;
using static Trzewia.Symulacja.Droga;
using static Trzewia.Symulacja.Wiadro;

namespace Trzewia.Symulacja
{
    /// <summary>Ocena jednej postaci: ile tików do jedzenia, ile do głodu i czy musi już iść.</summary>
    public sealed class OcenaGlodu
    {
        /// <summary>Tiki drogi do najbliższego jedzenia (z szybkością postaci), bez marginesu.</summary>
        public double drogaTikow;
        /// <summary>Tiki, zanim głód dojdzie do K.glodZabija.</summary>
        public double doGloduTikow;
        /// <summary>Droga znaleziona (false — czas drogi z odległości w linii prostej × KRETOSC).</summary>
        public bool zDrogi;
        /// <summary>Kafli drogi (albo szacunek z linii prostej).</summary>
        public double kafli;
        /// <summary>Musi iść jeść już teraz.</summary>
        public bool musi;
    }

    public static class CzasDoJedzenia
    {
        /// <summary>Margines błędu: czas drogi × (1 + MARGINES) — o połowę dłużej, niż wychodzi z rachunku.</summary>
        public const double MARGINES = 0.5;
        /// <summary>Do tego stały zapas: 10 s (120 tików = 1 s) — na tłok w szybie, ominięcie, zjazd wiadra.</summary>
        public const double ZAPAS_TIKOW = 1200;
        /// <summary>Co ile tików postać sprawdza, czy musi iść (rozłożone po id — nie wszyscy w jednym tiku).</summary>
        public const double SPRAWDZ_CO = 60;
        /// <summary>Poniżej tego głodu nie liczy (syty — najdłuższa droga w górze z marginesem i tak się zmieści).</summary>
        public const double OD_GLODU = 0.15;
        /// <summary>Nie doszedł na czas, a głód pilny: znów szuka drogi do jedzenia po tylu tikach (dawniej 1200).</summary>
        public const double PONOW_PO = 120;
        /// <summary>Drogi nie znalazł (za daleko dla szukania): odległość w linii prostej (w kaflach, |dx| + |dy|) × tyle.</summary>
        public const double KRETOSC = 1.6;

        static Trzewia.Nastawy.Typ_STWORZENIA K => STWORZENIA;

        /// <summary>Przeliczenie działa: Krąg Trzeci ze zmianami po porcie.</summary>
        public static bool Aktywny => ZmianyKregu.Aktywne;

        sealed class Pamiec { public double tik = -1; public readonly Dictionary<double, OcenaGlodu?> oceny = new Dictionary<double, OcenaGlodu?>(); }
        static readonly ConditionalWeakTable<Sim, Pamiec> pamieci = new ConditionalWeakTable<Sim, Pamiec>();

        /// <summary>Limit czasu na drogę do jedzenia: czas drogi z marginesem błędu.</summary>
        public static double limitWedrowki(double drogaTikow) => drogaTikow * (1 + MARGINES) + ZAPAS_TIKOW;

        /// <summary>Głód na tik tej postaci — jak w Stworzenia.krokStworzenia, ale bez ulgi pielgrzyma (w drodze do wiadra nim nie jest).</summary>
        public static double glodNaTik(Sim sim, Creature c)
        {
            var d = RACES[c.race];
            var m = CechyNacji.cechaNacji(sim.clans[c.clan]);
            var over = sim.crowding[c.race] - 1;
            var press = over > 0 ? Math.Min(K.glodOdTlokuMax, 1 + over * over * K.glodOdTloku) : 1;
            var v = K.glodNaTik * d.metabolism * m.glod * mnoznik(sim, c, "glod") * (1 + c.mad * K.glodOdSzalenstwa) * press
                * (sim.spokojnySwiat ? K.glodWSamouczku : 1);
            return Math.Max(1e-9, v);
        }

        /// <summary>Szybkość postaci w kaflach na tik (w bok) — jak w Stworzenia.krok.</summary>
        public static double szybkosc(Sim sim, Creature c)
        {
            var v = RACES[c.race].speed * mnoznik(sim, c, "szybkosc");
            return Math.Max(1e-6, v);
        }

        /// <summary>Ile tików zajmie przejście drogi (kafel po kaflu, jak liczy Stworzenia.krok).</summary>
        public static double czasDrogi(Sim sim, Creature c, List<double> droga)
        {
            var w = sim.world;
            var v = szybkosc(sim, c);
            double t = 0;
            double prev = w.idx(Math.Floor(c.x), Math.Floor(c.y));
            foreach (var nast in droga)
            {
                double py = Math.Floor(prev / w.w), ny = Math.Floor(nast / w.w);
                var schody = w.schody[prev] == 1 || w.schody[nast] == 1;
                var mn = w.water[prev] > K.wodaSpowalniaOd ? K.wodaSpowalnia : 1;
                if (ny < py) t += 1 / (v * mn * (schody ? SCHODY.wGore : K.wspinanie));
                else if (ny > py) t += 1 / (v * mn * (schody ? SCHODY.wDol : K.schodzenie));
                else t += 1 / (v * mn);
                prev = nast;
            }
            // (6.12) obłąkany staje po drodze w napadach — i to trzeba doliczyć
            return t + Obled.CzasNapadow(sim, c, t);
        }

        /// <summary>Najwolniejszy kafel (wspinaczka po schodach) — do szacunku, gdy drogi nie znaleziono.</summary>
        static double tikowNaKafelNajwolniej(Sim sim, Creature c) => 1 / (szybkosc(sim, c) * Math.Min(SCHODY.wGore, K.wspinanie));

        /// <summary>Miejsca z jedzeniem: wiadra stojące z porcjami i kosz przy kracie, a także wiadra, które już zjeżdżają.</summary>
        public static List<(double x, double y)> miejscaJedzenia(Sim sim)
        {
            var @out = new List<(double, double)>();
            foreach (var sp in wszystkieSpizarnie(sim)) @out.Add((sp.x, sp.y));
            foreach (var wd in wiadra(sim))
                if (wd.porcje > 0 && (wd.faza == "zapowiedz" || wd.faza == "zjezdza")) @out.Add((wd.x, wd.cel));
            return @out;
        }

        /// <summary>
        /// Ocena tej postaci w tym tiku (raz na tik — drugi raz z pamięci). null: syta, nie z ludu, nie ma jedzenia albo
        /// w tym tiku nie było już czasu szukać drogi (Droga.budzetDrog) — wtedy nic się nie zmienia.
        /// </summary>
        public static OcenaGlodu? ocen(Sim sim, Creature c)
        {
            if (!Aktywny || c.dead || rolaPostaci(c) == null || c.hunger < OD_GLODU) return null;
            // (6.12) niesie wór z małym zapasem — je z niego
            if (Tobolki.maJedzenie(c)) return null;
            var p = pamieci.GetValue(sim, _ => new Pamiec());
            if (p.tik != sim.tick) { p.tik = sim.tick; p.oceny.Clear(); }
            if (p.oceny.TryGetValue(c.id, out var juz)) return juz;
            var o = policz(sim, c);
            // brak czasu na szukanie w tym tiku — bez zapamiętania, następna próba przy następnym sprawdzeniu
            if (o == null && budzetDrog() <= 0) return null;
            p.oceny[c.id] = o;
            return o;
        }

        static OcenaGlodu? policz(Sim sim, Creature c)
        {
            var miejsca = miejscaJedzenia(sim);
            if (miejsca.Count == 0) return null;
            var doGlodu = Math.Max(0, K.glodZabija - c.hunger) / glodNaTik(sim, c);
            if (budzetDrog() <= 0) return null;
            var droga = szukajDrogi(sim, c, (_i, x, y) =>
            {
                foreach (var (mx, my) in miejsca) if (Math.Abs(x - mx) <= 1 && Math.Abs(y - my) <= 1) return true;
                return false;
            }, LUD.doSpizarni);
            double drogaTikow, kafli;
            bool zDrogi = droga != null;
            if (droga != null) { drogaTikow = czasDrogi(sim, c, droga); kafli = droga.Count; }
            else
            {
                // za daleko dla szukania (albo odcięty): odległość w linii prostej × krętość, najwolniejszym krokiem
                kafli = double.PositiveInfinity;
                foreach (var (mx, my) in miejsca) kafli = Math.Min(kafli, Math.Abs(mx - c.x) + Math.Abs(my - c.y));
                kafli *= KRETOSC;
                drogaTikow = kafli * tikowNaKafelNajwolniej(sim, c);
            }
            return new OcenaGlodu
            {
                drogaTikow = drogaTikow, doGloduTikow = doGlodu, zDrogi = zDrogi, kafli = kafli,
                musi = doGlodu <= limitWedrowki(drogaTikow),
            };
        }

        /// <summary>Czy musi już iść jeść (z marginesem błędu).</summary>
        public static bool musiIscJesc(Sim sim, Creature c) => ocen(sim, c)?.musi == true;

        /// <summary>
        /// Odcięty od jedzenia i musi już jeść (Stworzenia.glodnyDoNakarmienia): nie ma do jedzenia drogi — np. w lochu za
        /// opuszczoną kratą — więc kurier `kurier` niesie mu jedzenie, choć nie stacjonuje.
        /// </summary>
        public static bool odcietyGlodny(Sim sim, Creature o, Creature kurier)
        {
            if (!Aktywny || o.dead || o.id == kurier.id || o.clan != kurier.clan || o.carry > 0 || rolaPostaci(o) == null) return false;
            var oc = ocen(sim, o);
            return oc != null && oc.musi && !oc.zDrogi;
        }

        /// <summary>
        /// Zajęcia, które przerywa ten, kto musi iść jeść: wszystkie poza drogą do jedzenia, wspinaczką do wiadra,
        /// jedzeniem, ucieczką (od ognia, wody) i walką (rycerz w walce — jedzenie mu przynoszą; mnich — patrz Stworzenia2).
        /// </summary>
        public static bool przerywa(int job) =>
            job != Job.ZAPAS && job != Job.LINA && job != Job.EAT && job != Job.FLEE && job != Job.FIGHT && job != Job.DOSTAWA && job != Job.HAUL;

        /// <summary>Sprawdzenie co SPRAWDZ_CO tików (Stworzenia.krokStworzenia): czy przerwać zajęcie, bo trzeba iść jeść.</summary>
        public static bool przerwacDlaJedzenia(Sim sim, Creature c)
        {
            if (!Aktywny || c.carry > 0 || rolaPostaci(c) == null || (sim.tick + c.id) % SPRAWDZ_CO != 0) return false;
            if (!przerywa(c.job) || c.polecenie?.dokladnie == true) return false;
            return musiIscJesc(sim, c);
        }
    }
}
