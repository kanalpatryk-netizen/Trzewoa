// (Krąg ze zmianami, 7.12 — prośba użytkownika) RACJE:
//   „Teraz dodaj system racji, daj go gdzieś w księdze, racje od najmniejszych do największych 0,25 0,50 1 (normalne) 1,25
//    1,50, 2.”
//
// Racja to ile porcji idzie na jeden kęs (posiłek je się kęs po kęsie, aż się naje). Mniejszy kęs syci mniej, ale nie
// w tej samej mierze: kęs racji r zdejmuje głodu tyle, co √r zwykłej porcji (SYTOSC). Przez to:
//   - jedzenia schodzi √r tyle co przy racji 1 (¼ — połowa, ½ — 0,71, 1¼ — 1,12, 1½ — 1,22, 2 — 1,41);
//   - przy małych racjach głód wraca szybciej — częściej chodzą jeść (mniej pracy); przy dużych — rzadziej.
// Do tego skutki (SKUTKI): niedojadający słabną (siła, szybkość, kopanie, modlitwa — Lud.mnoznik), wolniej się leczą
// i łatwiej tracą rozum (Obled.Dodaj — każdy przyrost obłędu: z upływu czasu, z jedzenia trupów, z krzyku pożartego;
// głód gryzie umysł mocniej, niż mięso z mniejszego kęsa go oszczędza); dobrze karmieni odwrotnie. Racja 1 — wszystko jak dawniej (testy i boty).
// Tylko tam, gdzie jedzenie jest policzone — w Kręgu ze zmianami z zapasami (Zapasy.Aktywne). Ustawia się w księdze
// (przy jedzeniu); stan: StanLudu.racja (null — 1).
using System;
using System.Linq;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class Racje
    {
        /// <summary>Racje do wyboru, od najmniejszej (użytkownik: „0,25 0,50 1 (normalne) 1,25 1,50, 2”).</summary>
        public static readonly double[] POZIOMY = { 0.25, 0.5, 1, 1.25, 1.5, 2 };

        /// <summary>Skutki racji: mnożnik siły, szybkości, kopania i modlitwy; leczenia; każdego przyrostu obłędu.</summary>
        static readonly (double praca, double leczenie, double obled)[] SKUTKI =
        {
            (0.80, 0.30, 2.50),   // 0,25
            (0.90, 0.60, 1.60),   // 0,50
            (1.00, 1.00, 1.00),   // 1
            (1.04, 1.20, 0.85),   // 1,25
            (1.07, 1.40, 0.70),   // 1,50
            (1.10, 1.70, 0.50),   // 2
        };

        public static bool Aktywne(Sim sim) => Zapasy.Aktywne(sim);

        /// <summary>Bieżąca racja (poza Kręgiem ze zmianami — zawsze 1).</summary>
        public static double racja(Sim sim) => Aktywne(sim) ? (sim.lud.racja ?? 1) : 1;

        static int indeks(double r)
        {
            var i = Array.IndexOf(POZIOMY, r);
            return i >= 0 ? i : Array.IndexOf(POZIOMY, 1.0);
        }

        /// <summary>„0,25”, „0,50”, „1”, „1,25”, „1,50”, „2” — jak w prośbie.</summary>
        public static string napis(double r) => r == Math.Floor(r) ? JS.S(r) : r.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>„0,25 porcji na kęs”, „porcja na kęs”, „2 porcje na kęs”.</summary>
        public static string naKes(double r) => r == 1 ? "porcja na kęs" : $"{napis(r)} {(r == 2 ? "porcje" : "porcji")} na kęs";

        /// <summary>Krótko, co znaczy racja.</summary>
        public static string nazwa(double r) => r <= 0.25 ? "głodowa" : r < 1 ? "skąpa" : r == 1 ? "zwykła" : r < 2 ? "suta" : "podwójna";

        /// <summary>Ustawia rację (gracz w księdze). Zwraca napis dla gracza albo null, gdy nic się nie zmieniło.</summary>
        public static string? ustaw(Sim sim, double r)
        {
            if (!Aktywne(sim) || Array.IndexOf(POZIOMY, r) < 0) return null;
            var byla = racja(sim);
            if (byla == r) return null;
            sim.lud.racja = r == 1 ? (double?)null : r;
            var t = r < 1
                ? $"Racje: {naKes(r)} ({nazwa(r)}) — jedzenia starczy na dłużej, ale lud słabnie, wolniej się leczy i łatwiej traci rozum."
                : r == 1
                    ? "Racje: zwykłe — porcja na kęs."
                    : $"Racje: {naKes(r)} ({nazwa(r)}) — jedzenie schodzi szybciej, a lud jest silniejszy, szybciej się leczy i wolniej popada w obłęd.";
            sim.log(t, "praca", "racje", k => $"Racje zmieniano już {JS.S(k)} razy.");
            return t;
        }

        /// <summary>O jeden poziom w dół (`kier` −1) albo w górę (+1); null — dalej się nie da.</summary>
        public static double? obok(Sim sim, int kier)
        {
            var i = indeks(racja(sim)) + kier;
            return i >= 0 && i < POZIOMY.Length ? POZIOMY[i] : (double?)null;
        }

        // ───────────────────────────── jedzenie

        /// <summary>Tyle porcji bierze się na jeden kęs.</summary>
        public static double kes(Sim sim) => racja(sim);

        /// <summary>Kęs racji r syci jak √r zwykłej porcji — porcja zjedzona przy racji r syci 1/√r tyle co zwykle.</summary>
        public static double sytosc(double r) => Math.Sqrt(r);

        /// <summary>Ile głodu zdejmuje zjedzenie `ile` porcji (jabłek albo mięsa) przy bieżącej racji.</summary>
        public static double syci(Sim sim, double ile, bool mieso)
        {
            var r = racja(sim);
            return r == 1 ? Mieso.posilek(mieso) * ile : Mieso.posilek(mieso) * ile * sytosc(r) / r;
        }

        /// <summary>Jedzenia schodzi tyle razy, co przy racji 1 (√r).</summary>
        public static double zuzycie(double r) => r / sytosc(r);

        // ───────────────────────────── skutki

        public static (double praca, double leczenie, double obled) skutki(double r) => SKUTKI[indeks(r)];

        /// <summary>Mnożnik siły, szybkości, kopania i modlitwy (Lud.mnoznik).</summary>
        public static double mnoznik(Sim sim, string co)
        {
            if (co != "szybkosc" && co != "kopanie" && co != "modlitwa" && co != "sila") return 1;
            var r = racja(sim);
            return r == 1 ? 1 : skutki(r).praca;
        }

        /// <summary>Mnożnik leczenia (kęs leczy, najedzony goi się z czasem).</summary>
        public static double leczenie(Sim sim)
        {
            var r = racja(sim);
            return r == 1 ? 1 : skutki(r).leczenie;
        }

        /// <summary>Mnożnik każdego przyrostu obłędu (Obled.Dodaj; poza wstrząsem z panelu dewelopera).</summary>
        public static double obled(Sim sim)
        {
            var r = racja(sim);
            return r == 1 ? 1 : skutki(r).obled;
        }

        /// <summary>Opis skutków do dymka / okna: „jedzenia ×0,71 · siła i praca −10% · leczenie ×0,6 · obłęd ×1,6”.</summary>
        public static string opisSkutkow(double r)
        {
            if (r == 1) return "porcja na kęs — wszystko jak zwykle";
            var s = skutki(r);
            string proc(double m) => (m >= 1 ? "+" : "−") + JS.S(Math.Round(Math.Abs(m - 1) * 100)) + "%";
            string razy(double m) => "×" + m.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
            return $"jedzenia schodzi {razy(Math.Round(zuzycie(r), 2))} · siła i praca {proc(s.praca)} · leczenie {razy(s.leczenie)} · obłęd {razy(s.obled)}";
        }
    }
}
