// Światło ludu na rycinie (Engraver.swiatloLudu): w trzewiach świecą tylko pochodnie — każdej żywej postaci ludu
// i te zawieszone przez grabarzy na ścianach (Ciemnosc.cs). Po pięć liczb na źródło: środek x, y (kafle), promień,
// moc i zasięg w litej skale (nieskończoność — bez granicy).
using System;
using System.Collections.Generic;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class RycinaZrodla
    {
        public static double[] zrodlaSwiatla(Sim sim)
        {
            var z = new List<double>();
            foreach (var c in sim.creatures)
                if (!c.dead && c.straznik != true && Symulacja.Lud.rolaPostaci(c) is { } rc)
                    // (kopanie ziemi: grabarz, którego pochodnia wisi na ścianie, sam ledwo świeci — świeci ona, niżej)
                    z.AddRange(new[] { c.x + 0.5, c.y + 0.3, Ciemnosc.PochodniaRyciny * (rc == "robotnik" ? RysKopanie.lampa(c) : 1), Ciemnosc.MocPochodniRyciny, double.PositiveInfinity });
            foreach (var (px, py, moc, _) in RysKopanie.pochodnie(sim))
                z.AddRange(new[] { px, py, Ciemnosc.PochodniaRyciny * (0.6 + 0.45 * moc), Ciemnosc.MocPochodniRyciny * (0.7 + 0.35 * moc), double.PositiveInfinity });
            return z.ToArray();
        }
    }
}
