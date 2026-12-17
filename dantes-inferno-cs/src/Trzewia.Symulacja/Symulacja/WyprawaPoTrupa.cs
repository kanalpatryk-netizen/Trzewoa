// (Krąg ze zmianami, 6.12) Wyprawa po trupa potępionego — plan i zajęcie ludu (Job.TRUP). Stan tarasu, Cerber, ruch po
// linie i po tarasie: Symulacja/Zapasy.cs.
using System;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static partial class Stworzenia
    {
        /// <summary>
        /// Niesie trupa (zszedł już z liny) — do rzeźni w krypcie (Mieso.miejsceRzezni), gdzie go położy i poćwiartuje.
        /// True — zaplanował.
        /// </summary>
        static bool planujZniesienieTrupa(Sim sim, Creature c, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga, PodrozF podroz)
        {
            if (!(c.niesieTrup is double n) || n <= 0 || c.poTrupa != null) return false;
            if (!Zapasy.Aktywne(sim)) { c.niesieTrup = null; c.trupWariant = null; c.rzeznia = null; return false; }
            // właśnie zdejmuje trupa z pleców — kończy (to chwila)
            if (c.rzeznia == "kladzie")
            {
                c.droga = null;
                zamiar(Mieso.kladzie(sim), Job.TRUP, Mieso.T_KLADZIE + 120);
                return true;
            }
            c.rzeznia = null;
            Zapasy.jeZNiesionego(sim, c);
            var (mx, my) = Mieso.miejsceRzezni(sim);
            var d = droga((x, y) => x == mx && y == my, LUD.dostawaLimit);
            if (d == null)
            {
                // nie ma drogi (albo czasu na szukanie) — kładzie trupa tam, gdzie stoi, i tam go ćwiartuje
                if (Droga.budzetDrog() > 0) { Mieso.zacznijKlasc(sim, c); return true; }
                zamiar("zastanawia się, którędy iść", Job.STOI, 30);
                return true;
            }
            naDroge(d, mx, my);
            zamiar(sim.laka ? "niesie owcę do rzeźni w obozie" : "znosi trupa potępionego do rzeźni w krypcie", Job.TRUP, podroz(d) + 600);
            return true;
        }

        /// <summary>
        /// Zapasów w krypcie (z tym, co już niosą) za mało — idzie po trupa potępionego na taras kręgu. Idą grabarze; gdy
        /// grabarzy nie ma — rycerz, a gdy i jego — mnich. True — zaplanował.
        /// </summary>
        static bool planujWyprawePoTrupa(Sim sim, Creature c, string rola, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga)
        {
            // (11.12) na łące zamiast tarasu — stado owiec (WyprawaPoOwce.cs)
            if (sim.laka) return planujWyprawePoOwce(sim, c, rola, naDroge, zamiar, droga);
            if (!Zapasy.Taras(sim) || c.carry > 0 || c.poTrupa != null || c.niesieTrup != null) return false;
            // (6.12) z worem małego zapasu albo przy rzeźni — nie
            if (c.tobolekStan != null || (c.tobolek ?? 0) > 0 || c.rzeznia != null || c.niesieMieso != null) return false;
            if (c.polecenie?.dokladnie == true || c.wyprawa == true || c.job == Job.PIELGRZYM) return false;
            // (17.12) na rozkaz na tarasie albo z łbami Cerbera — nie
            if (c.polecenie?.typ == "taras" || c.taras != null || c.glowyNiesie == true) return false;
            if (!Krag.cerberNaTarasie(sim) && sim.lud.krag?.powierzchnia?.trupy.Count == 0) return false;
            if (!Zapasy.trzebaTrupow(sim)) return false;
            var role = liczRole(sim);
            var moze = rola == "robotnik" || (rola == "rycerz" && role.robotnik == 0) || (rola == "pobozny" && role.robotnik == 0 && role.rycerz == 0);
            if (!moze || walczacy(c) && Straznicy.trybWiernych(sim)) return false;
            if (Zapasy.naWyprawie(sim) >= Zapasy.wyprawNaRaz(sim)) return false;
            var (lx, ly) = Zapasy.stopaLiny(sim);
            var d = droga((x, y) => x == lx && y == ly, LUD.doSpizarni);
            if (d == null) return false;
            var doLiny = CzasDoJedzenia.czasDrogi(sim, c, d);
            var t = Zapasy.wybierzTrupa(sim, c, doLiny);
            if (t == null) return false;
            naDroge(d, lx, ly);
            c.trupCel = t.id;
            zamiar("zapasy się kończą — idzie do liny w szybie kosza, na taras po trupa potępionego", Job.TRUP, doLiny * 1.5 + 600);
            return true;
        }

        /// <summary>Zajęcie Job.TRUP: do liny (potem wyprawa — Zapasy.krokWyprawy) albo z trupem na miejsce w krypcie.</summary>
        static void doTrup(Sim sim, Creature c)
        {
            if (!Zapasy.Aktywne(sim)) { c.trupCel = null; c.rzeznia = null; c.jt = 0; return; }
            // (6.12) w rzeźni: kładzie trupa, ćwiartuje, niesie mięso do worka (Symulacja/Mieso.cs)
            if (c.rzeznia != null) { doRzeznia(sim, c); return; }
            if (c.niesieTrup is double n && n > 0)
            {
                if (Math.Abs(c.x - (c.jx + 0.5)) < 0.7 && Math.Abs(Math.Floor(c.y) - c.jy) <= 1) { Mieso.zacznijKlasc(sim, c); return; }
                if (idz(sim, c, c.jx, c.jy, false) && Math.Abs(c.x - (c.jx + 0.5)) < 1.2) Mieso.zacznijKlasc(sim, c);
                return;
            }
            // (11.12) łąka: po owcę (WyprawaPoOwce.cs)
            if (sim.laka) { doOwcy(sim, c); return; }
            var t = Zapasy.trup(sim, c.trupCel);
            if (t == null || t.porcje <= 0) { c.trupCel = null; c.jt = 0; return; }
            var (lx, ly) = Zapasy.stopaLiny(sim);
            if (Math.Abs(c.x - (lx + 0.5)) < 0.6 && Math.Floor(c.y) == ly) { Zapasy.zacznijWspinaczke(sim, c); return; }
            idz(sim, c, lx, ly, false);
        }
    }
}
