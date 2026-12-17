// (17.12, prośba użytkownika) OFIARA Z TRZECH GŁÓW CERBERA I ZAPADNIĘCIE ZIEMI:
//   „gdy zbierzemy wszystkie 3, trzeba je zanieść do ołtarza na samym dole (aktualnego posągu, z którego przywołujemy
//    Cerbera), złożyć je tam w ofierze (wtedy ma być cała cutscenka dawania ich, około 20 sekund), a pod nami ma zapaść
//    się ziemia — wchodzimy wtedy do kręgu 4, który jeszcze nie istnieje.”
//
// 1. Ścięte łby (CerberTarasu) są w lewym górnym rogu ekranu, a leżą przy cielsku Cerbera na tarasie. Gdy są wszystkie
//    trzy, a pieczęć na dnie jest skruszona (Pomnik: „otwarty”), możliwość „Zanieś głowy do ołtarza” (okno postaci) posyła
//    jedną postać po nie: wychodzi na taras (rozkaz „taras” z poGlowy), bierze łby przy cielsku, schodzi po linie i niesie
//    je na dno — na półkę nad ołtarzem, skąd mnisi kruszyli pieczęć.
// 2. Przy ołtarzu: „ofiara” (T_OFIARY tików, ok. 20 s — przerywnik: kładzie łby jeden po drugim, każdy zapala się
//    w pieczęci), potem „zapada” (ziemia pod nimi się zapada) i koniec partii — wygrana: zejście do kręgu czwartego.
// 3. Niosący zginął — łby wracają do rogu ekranu; możliwość daje je komuś innemu.
using System;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyRytual;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class OfiaraZGlow
    {
        /// <summary>Przerywnik ofiary (tiki): ok. 20 s; kolejne łby kładzie w tych chwilach (ułamki).</summary>
        public const double T_OFIARY = 2400;
        public static readonly double[] KLADZIE = { 0.16, 0.4, 0.64 };
        /// <summary>Ziemia zapada się tyle tików, potem koniec partii.</summary>
        public const double T_ZAPADA = 540;
        /// <summary>Niosący składa ofiarę, gdy stanie tak blisko miejsca ofiary (kafle w poziomie i w pionie).</summary>
        public const double PRZY_OLTARZU_X = 5, PRZY_OLTARZU_Y = 3;

        /// <summary>Wszystkie trzy łby spadły.</summary>
        public static bool glowyZebrane(Sim sim) => CerberTarasu.scietych(sim) >= 3;

        /// <summary>Kto niesie łby (żywy) — albo null.</summary>
        public static Creature? niosacy(Sim sim) => sim.creatures.FirstOrDefault(c => !c.dead && c.glowyNiesie == true);

        /// <summary>Pieczęć skruszona — ołtarz przyjmie ofiarę.</summary>
        public static bool oltarzOtwarty(Sim sim) => sim.lud.pomnik?.faza == "otwarty";

        /// <summary>Mnisi skruszyli pieczęć (ołtarz czeka na łby, przyjmuje je albo ziemia już się zapada).</summary>
        public static bool pieczecSkruszona(Sim sim) => sim.lud.pomnik?.faza is "otwarty" or "ofiara" or "zapada";

        /// <summary>Czemu ta postać nie może teraz zanieść łbów (null — może).</summary>
        public static string? czemuNie(Sim sim, Creature c)
        {
            if (!glowyZebrane(sim)) return "Cerber ma jeszcze łby na karku";
            var f = sim.lud.pomnik?.faza;
            if (f == "ofiara" || f == "zapada") return "ofiara już trwa";
            if (f != "otwarty") return "pieczęć na dnie jeszcze cała — najpierw niech mnisi ją skruszą";
            if (c.glowyNiesie == true) return "już je niesie";
            return null;
        }

        /// <summary>Gdzie leżą łby: przy cielsku Cerbera na tarasie (x, głębia — tam, dokąd lud dojdzie).</summary>
        public static (double x, double g) gdzieLby(Sim sim)
        {
            var p = Zapasy.powierzchnia(sim);
            return (Math.Max(TarasKregu.xa(sim), Math.Min(TarasKregu.xb(sim), p.x)), Math.Max(0, Math.Min(TarasKregu.G_MAX, p.g)));
        }

        /// <summary>Stoi przy łbach na tarasie (może je podnieść).</summary>
        public static bool przyLbach(Sim sim, Creature c)
        {
            if (!TarasKregu.naTarasie(c)) return false;
            var (x, g) = gdzieLby(sim);
            return TarasKregu.odl(c.x, c.gl ?? 0, x, g) <= 2.5;
        }

        /// <summary>
        /// Posyła tę postać po łby: stoi przy nich — bierze je i niesie do ołtarza; inaczej wychodzi na taras (rozkaz „taras”
        /// z poGlowy) i weźmie je na miejscu. Powód odmowy albo null.
        /// </summary>
        public static string? zanies(Sim sim, Creature c)
        {
            var czemu = czemuNie(sim, c);
            if (czemu != null) return Polecenia.odmow(sim, c, czemu);
            if (niosacy(sim) is { } inny && inny != c) return Polecenia.odmow(sim, c, "łby niesie już ktoś inny");
            if (przyLbach(sim, c)) return wez(sim, c);
            var (x, g) = gdzieLby(sim);
            var blad = TarasKregu.wydaj(sim, c, x, g);
            if (blad != null) return blad;
            c.polecenie!.poGlowy = true;
            Dziennik.zapisz(sim, "rytual", $"{Dziennik.kto(sim, c)} idzie na taras po łby Cerbera", c.x, c.y);
            return null;
        }

        /// <summary>Podnosi łby przy cielsku i rusza z nimi do ołtarza (z tarasu najpierw zejdzie po linie). Powód odmowy albo null.</summary>
        public static string? wez(Sim sim, Creature c)
        {
            var czemu = czemuNie(sim, c);
            if (czemu != null) return czemu;
            var (x, y) = miejsceOfiary(sim);
            var blad = Polecenia.wydajPolecenie(sim, c, "idz", x, y);
            if (blad != null) return blad;
            foreach (var o in sim.creatures) if (o != c) o.glowyNiesie = null;
            c.glowyNiesie = true;
            sim.gdzie(c.x, c.y).log($"{(Lud.rolaPostaci(c) == "rycerz" ? "Rycerz" : Lud.rolaPostaci(c) == "robotnik" ? "Grabarz" : "Mnich")} podnosi z błota trzy łby Cerbera i niesie je do ołtarza na dnie.", "koniec", "glowy-niesie");
            Dziennik.zapisz(sim, "rytual", $"{Dziennik.kto(sim, c)} niesie łby Cerbera do ołtarza", c.x, c.y);
            return null;
        }

        /// <summary>
        /// Gdzie staje niosący: na półce nad ołtarzem (pieczęcią) na dnie — tam, skąd mnisi kruszą pieczęć (komora z ołtarzem
        /// jest niżej, nie da się do niej zejść).
        /// </summary>
        public static (double x, double y) miejsceOfiary(Sim sim)
        {
            var w = sim.world;
            double x = w.coreX, y = w.coreY - PIELGRZYMKA.wartaNadRdzeniem;
            var p = Polecenia.najblizszaPodloga(sim, x, y, 8);
            return p ?? (x, y);
        }

        /// <summary>Z tikPomnika, w fazach „otwarty”, „ofiara”, „zapada”.</summary>
        public static void tik(Sim sim, StanPomnika s)
        {
            var w = sim.world;
            var m = Pomnik.miejscePomnika(sim);
            var t = sim.tick - s.od;
            if (s.faza == "otwarty")
            {
                var c = niosacy(sim);
                if (c == null || c.taras != null || !glowyZebrane(sim)) return;
                var (ox, oy) = miejsceOfiary(sim);
                if (Math.Abs(c.x - (ox + 0.5)) > PRZY_OLTARZU_X || Math.Abs(c.y - oy) > PRZY_OLTARZU_Y) return;
                s.faza = "ofiara"; s.od = sim.tick; s.kto = c.id;
                Polecenia.odwolajPolecenie(sim, c);
                c.face = m.x >= c.x ? 1 : -1;
                sim.gdzie(m.x, m.y).log("Trzy łby Cerbera na ołtarzu pieczęci. Krąg trzeci wstrzymuje oddech.", "koniec", "ofiara");
                Dziennik.zapisz(sim, "rytual", "ofiara z łbów Cerbera na ołtarzu pieczęci", m.x, m.y);
                return;
            }
            if (s.faza == "ofiara")
            {
                // niosący stoi przy ołtarzu i kładzie łby (rysunek: PomnikKregu)
                foreach (var c in sim.creatures)
                {
                    if (c.dead || Lud.rolaPostaci(c) == null) continue;
                    c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + 30);
                    if (c.id == s.kto) c.face = m.x >= c.x ? 1 : -1;
                }
                for (var i = 0; i < KLADZIE.Length; i++)
                    if (t == Math.Round(KLADZIE[i] * T_OFIARY))
                    {
                        for (var k = 0; k < 10; k++) sim.spark(m.x + sim.rng.range(-2, 2), m.y - sim.rng.range(1, 6), "hit");
                        sim.gdzie(m.x, m.y).log(i == 0 ? "Pierwszy łeb na ołtarzu — pieczęć zapala się czerwienią." : i == 1 ? "Drugi łeb — z pęknięć bucha żar kręgu czwartego." : "Trzeci łeb. Ziemia jęczy.", "koniec", $"ofiara-{i + 1}");
                    }
                if (t >= T_OFIARY)
                {
                    s.faza = "zapada"; s.od = sim.tick;
                    sim.gdzie(m.x, m.y).log("Ziemia pod nimi pęka i zapada się — potępieni spadają w krąg czwarty.", "koniec", "zapada");
                }
                return;
            }
            if (s.faza == "zapada")
            {
                foreach (var c in sim.creatures) if (!c.dead && Lud.rolaPostaci(c) != null) c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + 30);
                if (t >= T_ZAPADA && sim.ending == null)
                {
                    foreach (var c in Straznicy.zywiStraznicy(sim)) sim.kill(c, "rozsypał się razem z Cerberem", "walka");
                    var klan = Lud.klanLudu(sim);
                    sim.ending = $"uwolnienie:{klan?.name ?? "Lud"}";
                    sim.gdzie(m.x, m.y).log("Zejście do kręgu czwartego stoi otworem. Krąg trzeci zostaje za nimi.", "koniec");
                }
            }
        }
    }
}
