// (17.12, prośba użytkownika) OFIARA Z TRZECH GŁÓW CERBERA I ZAPADNIĘCIE ZIEMI:
//   „gdy zbierzemy wszystkie 3, trzeba je zanieść do ołtarza na samym dole (aktualnego posągu, z którego przywołujemy
//    Cerbera), złożyć je tam w ofierze (wtedy ma być cała cutscenka dawania ich, około 20 sekund), a pod nami ma zapaść
//    się ziemia — wchodzimy wtedy do kręgu 4, który jeszcze nie istnieje.”
//
// 1. (20.12, LbyNaLinach.cs) Ścięte łby spadają na taras najwyżej 5 m od Cerbera. Gdy leżą wszystkie trzy, dwie
//    najsilniejsze postacie same idą po nie, wiążą je linami w tobół, niosą do liny w szybie kosza, spuszczają, schodzą
//    i niosą tobół przez trzewia na półkę nad ostatnią kryptą (nad ołtarzem pieczęci).
// 2. Gdy pieczęć jest skruszona (Pomnik: „otwarty”), a niosący stoją nad otworem w półce: „ofiara” (T_OFIARY tików, ok.
//    20 s — przerywnik: rozhuśtują tobół i puszczają, spada w kryptę na ołtarz, łby zapalają się jeden po drugim
//    w pieczęci), potem „zapada” (ziemia pod nimi się zapada) i koniec partii — wygrana: zejście do kręgu czwartego.
// 3. Niosący zginął — jego miejsce zajmuje następny najsilniejszy (LbyNaLinach).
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

        /// <summary>Kto niesie łby (żywy, pierwszy z niosących) — albo null.</summary>
        public static Creature? niosacy(Sim sim) => sim.creatures.FirstOrDefault(c => !c.dead && c.glowyNiesie == true);

        /// <summary>Pieczęć skruszona — ołtarz przyjmie ofiarę.</summary>
        public static bool oltarzOtwarty(Sim sim) => sim.lud.pomnik?.faza == "otwarty";

        /// <summary>Mnisi skruszyli pieczęć (ołtarz czeka na łby, przyjmuje je albo ziemia już się zapada).</summary>
        public static bool pieczecSkruszona(Sim sim) => sim.lud.pomnik?.faza is "otwarty" or "ofiara" or "zapada";

        /// <summary>
        /// (20.12) Czemu łbów nie da się teraz ruszyć (null — można): po łby idą same dwie najsilniejsze postacie
        /// (LbyNaLinach), gdy tylko wszystkie trzy leżą na tarasie.
        /// </summary>
        public static string? czemuNie(Sim sim, Creature c)
        {
            if (!glowyZebrane(sim)) return "Cerber ma jeszcze łby na karku";
            var f = sim.lud.pomnik?.faza;
            if (f == "ofiara" || f == "zapada") return "ofiara już trwa";
            if (!LbyNaLinach.wszystkieLeza(sim)) return "łby jeszcze spadają";
            if (LbyNaLinach.wDrodze(sim)) return "najsilniejsi już wiążą łby linami";
            return null;
        }

        /// <summary>Gdzie leżą łby: stos (łeb najbliżej liny) albo pierwszy, który spadł (x, głębia).</summary>
        public static (double x, double g) gdzieLby(Sim sim)
        {
            var L = Zapasy.powierzchnia(sim).lby;
            if (L != null && L.nr.Count > 0)
            {
                var i = L.stos >= 0 ? (int)L.stos : 0;
                return (L.x[i], L.g[i]);
            }
            var p = Zapasy.powierzchnia(sim);
            return (Math.Max(TarasKregu.xa(sim), Math.Min(TarasKregu.xb(sim), p.x)), Math.Max(0, Math.Min(TarasKregu.G_MAX, p.g)));
        }

        /// <summary>
        /// „Zwiąż łby i zrzuć do krypty” (okno postaci, bot): zwykle rusza samo; to tylko przyspiesza start (bez czekania
        /// na cielsko). Powód odmowy albo null.
        /// </summary>
        public static string? zanies(Sim sim, Creature c)
        {
            var czemu = czemuNie(sim, c);
            if (czemu != null) return Polecenia.odmow(sim, c, czemu);
            var L = LbyNaLinach.stan(sim);
            for (var i = 0; i < L.tik.Count; i++) L.tik[i] = Math.Min(L.tik[i], sim.tick - LbyNaLinach.T_LOT - LbyNaLinach.ZWLOKA);
            LbyNaLinach.tik(sim);
            return LbyNaLinach.wDrodze(sim) ? null : Polecenia.odmow(sim, c, "nie ma kto udźwignąć łbów");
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
                // (20.12) niosący stoją z tobołem nad otworem w półce — zrzucają łby do ostatniej krypty
                if (!glowyZebrane(sim) || !LbyNaLinach.gotowi(sim)) return;
                var c = niosacy(sim);
                if (c == null) return;
                s.faza = "ofiara"; s.od = sim.tick; s.kto = c.id;
                foreach (var n in sim.creatures) if (n.glowyNiesie == true) Polecenia.odwolajPolecenie(sim, n);
                LbyNaLinach.zrzucaja(sim);
                sim.gdzie(m.x, m.y).log("Rozhuśtują tobół z trzema łbami Cerbera nad ostatnią kryptą i puszczają.", "koniec", "ofiara");
                Dziennik.zapisz(sim, "rytual", "łby Cerbera zrzucone do ostatniej krypty — ofiara na ołtarzu pieczęci", m.x, m.y);
                return;
            }
            if (s.faza == "ofiara")
            {
                // niosący stoi przy ołtarzu i kładzie łby (rysunek: PomnikKregu)
                foreach (var c in sim.creatures)
                {
                    if (c.dead || Lud.rolaPostaci(c) == null) continue;
                    c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + 30);
                }
                for (var i = 0; i < KLADZIE.Length; i++)
                    if (t == Math.Round(KLADZIE[i] * T_OFIARY))
                    {
                        for (var k = 0; k < 10; k++) sim.spark(m.x + sim.rng.range(-2, 2), m.y - sim.rng.range(1, 6), "hit");
                        sim.gdzie(m.x, m.y).log(i == 0 ? "Tobół z łbami spada na ołtarz w ostatniej krypcie — pierwszy łeb zapala się czerwienią." : i == 1 ? "Drugi łeb płonie — z pęknięć bucha żar kręgu czwartego." : "Trzeci łeb. Ziemia jęczy.", "koniec", $"ofiara-{i + 1}");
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
