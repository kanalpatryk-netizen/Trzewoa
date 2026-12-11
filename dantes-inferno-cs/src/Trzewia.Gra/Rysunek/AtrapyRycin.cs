// Atrapy postaci do rycin (atlas, ryciny dłoni demona): ten sam lud z arkuszy duszków co w grze, bez partii — jeden
// mały świat na wszystkie ryciny, bo rysunek z arkuszy pyta świat o kafle i tik.
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class AtrapyRycin
    {
        static Sim? swiat;
        /// <summary>Świat dla atrap — jeden na wszystkie ryciny.</summary>
        public static Sim Swiat => swiat ??= new Sim(1);

        static readonly Dictionary<string, Creature> atrapy = new Dictionary<string, Creature>();

        /// <summary>Atrapa postaci: rasa, rola (robotnik, pobozny, rycerz) i hełm.</summary>
        public static (Sim sim, Creature c) atrapa(int rasa, string? rola = null, bool helm = false)
        {
            var klucz = $"{rasa}|{rola ?? ""}|{(helm ? 1 : 0)}";
            if (!atrapy.TryGetValue(klucz, out var c))
            {
                c = Stworzenia.makeCreature(rasa, 0, 0, 0, 900 + rasa);
                if (rola != null) c.rola = rola;
                if (helm) c.helm = true;
                atrapy[klucz] = c;
            }
            return (Swiat, c);
        }

        /// <summary>Postać z ludu: stopy w (x, y), wysokość hh, czynność, zwrócona w prawo (kier 1) albo w lewo (−1).</summary>
        public static void postac(IPlotno ctx, double x, double y, double hh, double t, string cz, double kier = 1, string rola = "robotnik")
        {
            var (sim, c) = atrapa(Race.GOBLIN, rola);
            ctx.save(); ctx.translate(x, y); ctx.scale(kier, 1);
            Figury.rysujPostac(ctx, sim, c, hh, t, cz);
            ctx.restore();
        }
    }
}
