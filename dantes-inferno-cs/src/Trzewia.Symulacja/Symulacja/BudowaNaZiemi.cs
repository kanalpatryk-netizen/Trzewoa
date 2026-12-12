// (11.12, prośba użytkownika) BUDOWA NA ZIEMI — „kopanie w dół ma działać normalnie, tak samo jak budowanie. Ale jeśli
// budowla jest na ziemi, a nie pod powierzchnią, to ma mieć inną teksturę”.
//
// Na łące pokój (sypialnia, warsztat, kuźnia) wyznaczony nad trawą to dom: nie ma tu czego kuć, więc grabarze go stawiają.
// Rozkaz „buduj” (Polecenia.budujDom): grabarz staje w obrysie domu, przy podłodze, i stuka młotkiem; dom rośnie jak sztuka
// w warsztacie (więcej rąk — szybciej, ale nie wprost). Gotowy działa jak pokój pod ziemią — śpi się w nim, pracuje, wiesza
// zbroję. Rysunek: drewniany dom z dachem z gontu (Rysunek/Swiat/RysDomy.cs) zamiast wykutej komory.
//
// Pod ziemią (także na łące) plan kuje się jak w kręgu — tu nic się nie zmienia. Krąg tego kodu nie woła.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Symulacja.Tiles;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class BudowaNaZiemi
    {
        /// <summary>Tyle tików pracy jednego grabarza na kafel domu (sypialnia 5×3 — 15 kafli, ok. 11 s gry).</summary>
        public const double TIKOW_NA_KAFEL = 90;
        /// <summary>Każdy następny grabarz przy tej samej budowie dokłada tyle, ile pół pierwszego.</summary>
        public const double POMOC = 0.5;
        /// <summary>Obóz (kolumny od środka): namioty, worki, kapliczka, ognisko, rzeźnia i dźwignia — tu domu nie postawią.</summary>
        public const double OBOZ_OD = -30, OBOZ_DO = 23;

        /// <summary>Kursor na trawie (lity kafel, nad nim niebo): dom stanie rząd wyżej — na niej, nie w gruncie.</summary>
        public static double naTrawie(Sim sim, double x, double y)
        {
            var w = sim.world;
            return w.inb(x, y) && w.inb(x, y - 1) && w.solid(x, y) && w.get(x, y - 1) == T.SKY ? y - 1 : y;
        }

        /// <summary>Czy plan sięga nieba nad łąką (choć jeden kafel to otwarte niebo, nie wykuta pustka).</summary>
        public static bool nadTrawa(World w, List<double> kafle) => kafle.Any(i => w.get(i % w.w, JS.ToInt32(i / w.w)) == T.SKY);

        /// <summary>Powód, dla którego domu tu nie postawią (albo null — wolno).</summary>
        public static string? czemuNie(World w, ProbaPlanu p)
        {
            double cx = w.salaStart.x;
            if (p.x > w.zagroda.x1 + 1) return "za płotem zagrody — tam lud nie dojdzie";
            if (p.x + p.w > w.zagroda.x0 - 1) return "w zagrodzie pasą się owce — dom postaw na wolnej łące";
            if (p.x + p.w > cx + OBOZ_OD && p.x < cx + OBOZ_DO) return "tu stoi obóz — dom postaw obok, na wolnej łące";
            foreach (var i in p.kafle) if (w.solid(i % w.w, JS.ToInt32(i / w.w))) return "dom stawia się na równej trawie, nie w zboczu";
            for (var x = p.x; x < p.x + p.w; x++) if (!w.solid(x, p.y + p.h)) return "pod domem musi być równy grunt";
            return null;
        }

        /// <summary>Ile kafli domu jeszcze nie stoi.</summary>
        public static double zostalo(Pomieszczenie pom) => Math.Max(0, (pom.doKucia ?? 0) - Math.Floor(pom.budowa ?? 0));

        /// <summary>Jaka część domu już stoi (0..1) — do rysunku.</summary>
        public static double postep(Pomieszczenie pom) => pom.gotowe ? 1 : Math.Max(0, Math.Min(1, (pom.budowa ?? 0) / Math.Max(1, pom.doKucia ?? 1)));

        static readonly double[] MIEJSCA = { 0.25, 0.75, 0.5, 0, 1 };

        /// <summary>Gdzie stoi `n`-ty z budujących (rząd podłogi domu, rozstawieni wzdłuż niej).</summary>
        public static (double x, double y) stanowisko(Pomieszczenie pom, double n) =>
            (pom.x + Math.Round(MIEJSCA[(int)(n % MIEJSCA.Length)] * (pom.w - 1)), Pomieszczenia.podlogaPom(pom));

        /// <summary>Kto teraz stuka przy tej budowie.</summary>
        public static int stawiajacych(Sim sim, Pomieszczenie pom) =>
            sim.creatures.Count(c => !c.dead && c.czynnosc == "buduje" && c.polecenie?.typ == "buduj" && c.polecenie.pom == pom.id);

        /// <summary>Co tik (łąka): domy rosną pod rękami grabarzy; z każdym postawionym kaflem — wióry spod młotków.</summary>
        public static void tik(Sim sim)
        {
            foreach (var pom in sim.pomieszczenia)
            {
                if (pom.gotowe || pom.naZiemi != true) continue;
                var ilu = stawiajacych(sim, pom);
                if (ilu == 0) continue;
                var przed = Math.Floor(pom.budowa ?? 0);
                pom.budowa = Math.Min(pom.doKucia ?? 0, (pom.budowa ?? 0) + (1 + POMOC * (ilu - 1)) / TIKOW_NA_KAFEL);
                if (Math.Floor(pom.budowa.Value) > przed) sim.spark(pom.x + 0.5 + (przed * 2.7) % pom.w, pom.y + pom.h - 0.3, "dust");
            }
        }
    }
}
