// (11.12, łąka samouczka) Wyprawa po owcę — zamiast wyprawy po trupa potępionego na taras kręgu (WyprawaPoTrupa.cs).
// Gdy zapasów w obozie (z tym, co już niosą) jest mniej niż Zapasy.PORCJI_NA_GLOWE na głowę albo gracz zlecił mięso
// (kółko „mięso”), grabarz idzie do najbliższej owcy, do której prowadzi droga (do zagrody — tylko przez otwartą
// bramę), łapie ją, zarzyna i zarzuca na plecy; zagryzioną przez wilka od razu podnosi. Dalej niesie ją jak trupa:
// do rzeźni w obozie (planujZniesienieTrupa), tam kładzie, ćwiartuje i chowa mięso do worka (Mieso.cs).
using System;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static partial class Stworzenia
    {
        /// <summary>Plan wyprawy po owcę (albo dalszy ciąg tej, którą przerwał koniec zajęcia). True — zaplanował.</summary>
        static bool planujWyprawePoOwce(Sim sim, Creature c, string rola, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga)
        {
            if (c.carry > 0 || c.niesieTrup != null) return false;
            if (c.tobolekStan != null || (c.tobolek ?? 0) > 0 || c.rzeznia != null || c.niesieMieso != null) return false;
            if (c.polecenie?.dokladnie == true || c.wyprawa == true || c.job == Job.PIELGRZYM) { puscOwce(sim, c); return false; }
            // wilk na łące — po owce nie chodzą, póki rycerz go nie przegoni (zagryziona poleży)
            if (Wilk.wilk(sim) is { } wl && Wilk.naLace(sim, wl) && wl.wilkStan != "ucieka") { puscOwce(sim, c); return false; }
            var juz = Owce.owca(sim, c.owcaCel);
            Owca? cel = null;
            List<double>? d = null;
            if (juz != null && (juz.kto == null || juz.kto == c.id))
            {
                // ciąg dalszy: ta sama owca (gdy jeszcze do niej prowadzi droga)
                double ox = Math.Floor(juz.x), oy = Math.Floor(juz.y);
                d = juz.kto == c.id ? new List<double>() : droga((x, y) => Math.Abs(x - ox) <= 1 && Math.Abs(y - oy) <= 1, LUD.doSpizarni);
                if (d != null) cel = juz;
            }
            if (cel == null)
            {
                puscOwce(sim, c);
                if (!Zapasy.trzebaTrupow(sim)) return false;
                var role = liczRole(sim);
                var moze = rola == "robotnik" || (rola == "rycerz" && role.robotnik == 0) || (rola == "pobozny" && role.robotnik == 0 && role.rycerz == 0);
                if (!moze || Zapasy.naWyprawie(sim) >= Zapasy.wyprawNaRaz(sim)) return false;
                // zagryzione najpierw (mięso się marnuje), potem najbliższe; drogi szuka się do trzech
                var kandydaci = Owce.doUboju(sim, c);
                kandydaci.Sort((a, b) =>
                {
                    var ma = a.stan == "martwa" ? 0 : 1; var mb = b.stan == "martwa" ? 0 : 1;
                    if (ma != mb) return ma.CompareTo(mb);
                    return (Math.Abs(a.x - c.x) + Math.Abs(a.y - c.y) * 3).CompareTo(Math.Abs(b.x - c.x) + Math.Abs(b.y - c.y) * 3);
                });
                var prob = 0;
                foreach (var o in kandydaci)
                {
                    if (++prob > 3) break;
                    // do zagrody za zamkniętą bramą nie dojdzie — nawet nie szuka
                    if (Owce.wZagrodzie(sim, o) && !Brama.stanBramy(sim).wolne && !sim.world.wZagrodzie(c.x, c.y)) continue;
                    double ox = Math.Floor(o.x), oy = Math.Floor(o.y);
                    d = droga((x, y) => Math.Abs(x - ox) <= 1 && Math.Abs(y - oy) <= 1, LUD.doSpizarni);
                    if (d != null) { cel = o; break; }
                }
                if (cel == null) return false;
            }
            if (d!.Count > 0) naDroge(d, Math.Floor(cel.x), Math.Floor(cel.y));
            else { c.droga = null; c.jx = Math.Floor(cel.x); c.jy = Math.Floor(cel.y); }
            c.owcaCel = cel.id;
            var t = d.Count > 0 ? CzasDoJedzenia.czasDrogi(sim, c, d) : 0;
            zamiar(cel.stan == "martwa" ? "idzie po zagryzioną owcę — zaniesie ją do rzeźni" : "idzie po owcę — zapasy w obozie się kończą", Job.TRUP,
                t * 1.5 + Owce.T_LAPIE + Owce.T_ZARZYNA + Owce.T_PODNOSI + 600);
            return true;
        }

        /// <summary>Porzuca wyprawę po owcę: trzymaną puszcza (ucieka), zabitą zostawia na trawie.</summary>
        static void puscOwce(Sim sim, Creature c)
        {
            if (c.owcaCel == null) return;
            var o = Owce.owca(sim, c.owcaCel);
            if (o != null && o.kto == c.id) Owce.pusc(sim, o);
            c.owcaCel = null; c.owcaFaza = null; c.owcaFazaOd = null;
        }

        /// <summary>Wołane z Owce.tik: kto porzucił zajęcie (głód, rozkaz, napad) — porzuca też owcę.</summary>
        public static void pilnujWypraw(Sim sim)
        {
            foreach (var c in sim.creatures)
            {
                if (c.owcaCel == null) continue;
                if (c.dead || c.job != Job.TRUP) puscOwce(sim, c);
            }
        }

        static void fazaOwcy(Sim sim, Creature c, string f) { c.owcaFaza = f; c.owcaFazaOd = sim.tick; }

        /// <summary>Zajęcie Job.TRUP na łące: do owcy, łapie, zarzyna, zarzuca na plecy (potem planer niesie ją do rzeźni).</summary>
        static void doOwcy(Sim sim, Creature c)
        {
            var o = Owce.owca(sim, c.owcaCel);
            if (o == null || (o.kto != null && o.kto != c.id)) { puscOwce(sim, c); c.jt = 0; return; }
            var od = sim.tick - (c.owcaFazaOd ?? sim.tick);
            switch (c.owcaFaza)
            {
                case "lapie":
                    c.droga = null; trzymajSieNaMiejscu(sim, c);
                    c.face = o.x >= c.x ? 1 : -1;
                    c.zamiar = "łapie owcę"; c.zamiarDo = sim.tick + 120;
                    if (od >= Owce.T_LAPIE) fazaOwcy(sim, c, "zarzyna");
                    return;
                case "zarzyna":
                    c.droga = null; trzymajSieNaMiejscu(sim, c);
                    c.face = o.x >= c.x ? 1 : -1;
                    c.czynnosc = "buduje";
                    c.zamiar = $"zarzyna owcę ({JS.S(Math.Floor(Math.Min(1, od / Owce.T_ZARZYNA) * 100))}%)"; c.zamiarDo = sim.tick + 120;
                    if ((sim.tick + c.id) % 70 == 0) sim.spark(o.x, o.y + 0.7, "hit");
                    if (od >= Owce.T_ZARZYNA) { c.czynnosc = null; Owce.zarznij(sim, o, c); fazaOwcy(sim, c, "podnosi"); }
                    return;
                case "podnosi":
                    c.droga = null; trzymajSieNaMiejscu(sim, c);
                    c.czynnosc = null;
                    c.zamiar = "zarzuca owcę na plecy"; c.zamiarDo = sim.tick + 120;
                    if (od >= Owce.T_PODNOSI)
                    {
                        Owce.naPlecy(sim, o, c);
                        c.owcaCel = null; c.owcaFaza = null; c.owcaFazaOd = null;
                        // planer zaplanuje drogę do rzeźni (planujZniesienieTrupa)
                        c.jt = 0;
                    }
                    return;
            }
            // idzie do owcy: doszedł — łapie (zagryzioną od razu podnosi)
            double ox = o.x, oy = Math.Floor(o.y);
            if (Math.Abs(ox - c.x) <= 1.0 && Math.Abs(oy - Math.Floor(c.y)) <= 1)
            {
                Owce.zlap(sim, o, c);
                c.droga = null;
                fazaOwcy(sim, c, o.stan == "martwa" ? "podnosi" : "lapie");
                return;
            }
            // owca zamknięta w zagrodzie (brama opadła) — nie dojdzie: porzuca, planer poszuka innej
            if (Owce.wZagrodzie(sim, o) && !Brama.stanBramy(sim).wolne && !sim.world.wZagrodzie(c.x, c.y)) { puscOwce(sim, c); c.jt = 0; return; }
            // owca odeszła od końca drogi — dalej idzie wprost do niej
            if (c.droga != null && c.droga.Count > 0)
            {
                var k = c.droga[c.droga.Count - 1];
                var w = sim.world;
                if (Math.Abs(k % w.w - Math.Floor(ox)) > 3 || Math.Abs(JS.ToInt32(k / w.w) - oy) > 1) c.droga = null;
            }
            idz(sim, c, Math.Floor(ox), oy, false);
        }
    }
}
