// (6.12, Krąg ze zmianami — prośba użytkownika: „dodaj system obrażeń psychicznych. Im dłużej się gra, a szczególnie
// przez jedzenie innych ludzi, jednostki mogą popaść w obłęd. Mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co
// będzie drogie”).
//
// OBŁĘD — rana duszy ludu (0…1, Creature.obled):
//  - rośnie z każdą minutą w trzewiach (ZA_MINUTE), a mocno z każdą zjedzoną porcją trupa (ZA_PORCJE_TRUPA; gryziony
//    na surowo w błocie tarasu albo z pleców — ZA_KES_NA_SUROWO) i gdy Cerber połknie kogoś z ludu (ZA_POZARTEGO —
//    słyszą to wszyscy);
//  - progi: NIEPOKOJ (mamrocze, trochę wolniej pracuje), OBLED (obłąkany: dużo wolniej, co chwilę napad — staje,
//    krzyczy, nie słucha), PELNY (napady częste, w napadzie rani się, a czasem się zabija — zgon „obłęd”);
//  - sam z siebie nie mija. Leczy go tylko UKOJENIE — rytuał przy ołtarzu (Oltarz.cs): mnich modli się za obłąkanego,
//    płaci się krwią i wiarą (drogo), obłęd schodzi do zera, a mnich bierze na siebie odrobinę (MNICH_BIERZE).
//
// (6.12, użytkownik: „obłęd ma następować dużo wolniej”) narastanie jest mniej więcej trzy razy wolniejsze niż w pierwszej
// wersji (było: 0,014 na minutę, 0,024 za porcję, 0,04 za kęs na surowo, 0,05 za połkniętego).
//
// Losowość napadów idzie z własnego skrótu (id postaci, tik) — nie z losu gry, by nie przestawiać reszty świata.
// Działa tylko przy zmianach kręgu (poza samouczkiem); bez nich pola zostają puste (null) — zapis jak dawniej.
using System;
using System.Collections.Generic;
using System.Linq;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class Obled
    {
        /// <summary>Wyłącznik (testy dawnego świata bez obłędu).</summary>
        public static bool Wlaczony = true;
        public static bool Aktywny(Sim sim) => Wlaczony && ZmianyKregu.Aktywne && !sim.spokojnySwiat;

        // ───────────────────────────── narastanie
        /// <summary>Tyle obłędu przybywa za każdą minutę gry w trzewiach (po kwadransie ok. 0,08).</summary>
        public const double ZA_MINUTE = 0.005;
        /// <summary>Za każdą porcję trupa zjedzoną w krypcie (z wiadra, z rąk grabarza).</summary>
        public const double ZA_PORCJE_TRUPA = 0.008;
        /// <summary>Za kęs trupa gryzionego na surowo — w błocie tarasu albo z niesionego na plecach.</summary>
        public const double ZA_KES_NA_SUROWO = 0.015;
        /// <summary>Cerber połknął kogoś z ludu — wszyscy żywi słyszą krzyk.</summary>
        public const double ZA_POZARTEGO = 0.025;

        // ───────────────────────────── progi i skutki
        public const double NIEPOKOJ = 0.3, OBLED = 0.6, PELNY = 0.95;
        /// <summary>Mnożnik szybkości, kopania i modlitwy: niespokojny, obłąkany.</summary>
        public const double MNOZNIK_NIEPOKOJ = 0.92, MNOZNIK_OBLED = 0.75;
        /// <summary>Siła ciosu obłąkanego (niespokojny bije jak zwykle) — łagodniej, by obłęd nie przesądzał walki z demonem.</summary>
        public const double MNOZNIK_SILA_OBLED = 0.9;
        /// <summary>Napad: co ile tików (od–do) u obłąkanego i w pełnym obłędzie, ile trwa.</summary>
        public const double ATAK_CO_OD = 45 * 120, ATAK_CO_DO = 90 * 120, ATAK_PELNY_OD = 18 * 120, ATAK_PELNY_DO = 36 * 120;
        public const double ATAK_TRWA_OD = 6 * 120, ATAK_TRWA_DO = 10 * 120;
        /// <summary>W pełnym obłędzie napad rani (życia) i z tą szansą kończy się śmiercią.</summary>
        public const double RANA_W_NAPADZIE = 4, SMIERC_W_NAPADZIE = 0.08;

        // ───────────────────────────── ukojenie (rytuał przy ołtarzu)
        public const string RYTUAL = "ukojenie";
        public const string NAZWA_RYTUALU = "Ukojenie";
        /// <summary>Cena: krew i wiara (drogo — wskrzeszenie kosztuje 100 krwi, modlitwa 15).</summary>
        public const double KREW_UKOJENIA = 40, WIARA_UKOJENIA = 25;
        /// <summary>Jak długo mnich modli się przy ołtarzu (tiki).</summary>
        public const double TIKOW_UKOJENIA = 2400;
        /// <summary>Od ilu obłędu da się ukoić (niżej — nie ma czego leczyć).</summary>
        public const double UKOJENIE_OD = 0.15;
        /// <summary>Mnich bierze na siebie tyle cudzego obłędu.</summary>
        public const double MNICH_BIERZE = 0.06;

        static readonly string[] MAMROTANIE =
        {
            "słyszę ich w ścianach…", "ktoś tu jeszcze jest…", "smakował jak ja…", "nie patrz na mnie…",
            "on wciąż mnie woła…", "ciemno… ciemno…",
        };
        static readonly string[] KRZYK =
        {
            "ZABIERZCIE ICH!", "TO BYŁ CZŁOWIEK!", "CZUJĘ GO W BRZUCHU!", "ONI PATRZĄ!", "NIE JA! NIE JA!", "WYPUŚĆCIE MNIE!",
        };

        // ───────────────────────────── odczyt

        /// <summary>Obłęd postaci (0…1).</summary>
        public static double Poziom(Creature c) => c.obled ?? 0;

        /// <summary>Stopień: 0 — spokój, 1 — niepokój, 2 — obłąkany, 3 — pełny obłęd.</summary>
        public static int Stopien(Creature c)
        {
            var o = Poziom(c);
            return o >= PELNY ? 3 : o >= OBLED ? 2 : o >= NIEPOKOJ ? 1 : 0;
        }

        /// <summary>Czy postać jest teraz w napadzie obłędu.</summary>
        public static bool WNapadzie(Sim sim, Creature c) => c.obledNapadDo is double d && sim.tick < d;

        /// <summary>Mnożnik szybkości, kopania, modlitwy i siły ciosu (Lud.mnoznik).</summary>
        public static double Mnoznik(Creature c, string co)
        {
            var s = Stopien(c);
            if (co == "sila") return s >= 2 ? MNOZNIK_SILA_OBLED : 1;
            if (co != "szybkosc" && co != "kopanie" && co != "modlitwa") return 1;
            return s >= 2 ? MNOZNIK_OBLED : s == 1 ? MNOZNIK_NIEPOKOJ : 1;
        }

        /// <summary>Obłąkani ludu, najciężsi pierwsi (od progu ukojenia).</summary>
        public static List<Creature> Oblakani(Sim sim, double od = UKOJENIE_OD) =>
            sim.creatures.Where(c => !c.dead && Lud.rolaPostaci(c) != null && Poziom(c) >= od).OrderByDescending(Poziom).ThenBy(c => c.id).ToList();

        // ───────────────────────────── narastanie

        static void Dodaj(Sim sim, Creature c, double ile, bool racja = true)
        {
            if (c.dead || ile <= 0 || Lud.rolaPostaci(c) == null) return;
            // (7.12) racje: głodni łatwiej tracą rozum, dobrze karmieni trudniej (Racje.cs; przy racji 1 — ×1)
            if (racja) ile *= Racje.obled(sim);
            var przed = Stopien(c);
            c.obled = Math.Min(1, Poziom(c) + ile);
            var po = Stopien(c);
            if (po <= przed) return;
            var kto = Kto(c);
            if (po == 1) sim.efekt(c.x, c.y - 0.6, "mysl", MAMROTANIE[(int)(Skrot(c.id, sim.tick) * MAMROTANIE.Length)]);
            else if (po == 2)
            {
                sim.gdzie(c.x, c.y).log($"{kto} popada w obłęd — mnich może go ukoić przy ołtarzu.", "krew", "obled");
                c.obledNastepny = sim.tick + ATAK_CO_OD * 0.3;
            }
            else
            {
                sim.gdzie(c.x, c.y).log($"{kto} w pełnym obłędzie — w napadzie może się zabić. Ukój go przy ołtarzu.", "krew", "obled-pelny");
                c.obledNastepny = Math.Min(c.obledNastepny ?? double.MaxValue, sim.tick + ATAK_PELNY_OD * 0.5);
            }
        }

        /// <summary>(panel dewelopera, testy) Dokłada obłędu wprost — z wpisami w kronice jak zwykle.</summary>
        public static void Wstrzas(Sim sim, Creature c, double ile) => Dodaj(sim, c, ile, racja: false);

        /// <summary>Zjadł porcje trupa — mięso (w krypcie — `surowo` false; gryziony w błocie, z pleców, przy ćwiartowaniu — true).</summary>
        public static void ZjadlTrupa(Sim sim, Creature c, double porcji, bool surowo = false)
        {
            if (!Aktywny(sim) || porcji <= 0) return;
            Dodaj(sim, c, porcji * (surowo ? ZA_KES_NA_SUROWO : ZA_PORCJE_TRUPA));
        }

        /// <summary>Cerber połknął kogoś z ludu: krzyk słyszą wszyscy żywi.</summary>
        public static void Pozarty(Sim sim)
        {
            if (!Aktywny(sim)) return;
            foreach (var c in sim.creatures.ToList()) if (!c.dead) Dodaj(sim, c, ZA_POZARTEGO);
        }

        /// <summary>Krok — raz na tik (ZmianyKregu.tik): czas w trzewiach i napady.</summary>
        public static void Krok(Sim sim)
        {
            if (!Aktywny(sim)) return;
            var naTik = ZA_MINUTE / 7200;
            for (var i = 0; i < sim.creatures.Count; i++)
            {
                var c = sim.creatures[i];
                if (c.dead || c.straznik == true || Lud.rolaPostaci(c) == null) continue;
                Dodaj(sim, c, naTik);
                var st = Stopien(c);
                if (st < 2) { c.obledNapadDo = null; continue; }
                if (c.obledNastepny == null) c.obledNastepny = sim.tick + Odstep(c, sim.tick, st);
                if (WNapadzie(sim, c))
                {
                    // w napadzie: stoi w miejscu (przystanDo), krzyczy co parę sekund
                    if ((sim.tick - c.id * 7) % 300 == 0) sim.efekt(c.x, c.y - 0.6, "mysl", KRZYK[(int)(Skrot(c.id * 3, sim.tick) * KRZYK.Length)]);
                    continue;
                }
                if (sim.tick < c.obledNastepny || !MozeMiecNapad(sim, c)) continue;
                Napad(sim, c, st);
            }
        }

        /// <summary>
        /// Ile tików napady obłędu mogą zabrać w drodze trwającej `t` tików (CzasDoJedzenia: kiedy iść jeść) — z góry:
        /// reszta trwającego napadu i każdy, który może się zacząć po drodze (od zapisanego następnego, potem co najmniej
        /// co ATAK_*_OD), liczony najdłużej. Bez obłędu — 0.
        /// </summary>
        public static double CzasNapadow(Sim sim, Creature c, double t)
        {
            if (c.obled == null || !Aktywny(sim)) return 0;
            double dodatkowo = 0;
            if (WNapadzie(sim, c)) dodatkowo += c.obledNapadDo!.Value - sim.tick;
            var st = Stopien(c);
            if (st < 2) return dodatkowo;
            var co = st >= 3 ? ATAK_PELNY_OD : ATAK_CO_OD;
            var nastepny = Math.Max(c.obledNastepny ?? sim.tick, sim.tick + dodatkowo);
            var koniec = sim.tick + dodatkowo + t;
            while (nastepny < koniec)
            {
                dodatkowo += ATAK_TRWA_DO; koniec += ATAK_TRWA_DO;
                nastepny += ATAK_TRWA_DO + co;
            }
            return dodatkowo;
        }

        /// <summary>Napad zaczyna się tylko tam, gdzie postać stoi na własnych nogach i nic jej nie niesie.</summary>
        static bool MozeMiecNapad(Sim sim, Creature c) =>
            c.poTrupa == null && c.naLinie == null && c.naWiadrze != true && c.lot == null && c.wDloni != true && c.ruch == null
            && c.naprawia == null && c.czynnosc != "spi" && Oltarz.odprawia(sim, c) == null
            && Droga.stoi(sim, Math.Floor(c.x), Math.Floor(c.y));

        static void Napad(Sim sim, Creature c, int st)
        {
            var trwa = ATAK_TRWA_OD + (ATAK_TRWA_DO - ATAK_TRWA_OD) * Skrot(c.id * 5, sim.tick);
            c.obledNapadDo = sim.tick + trwa;
            c.przystanDo = Math.Max(c.przystanDo ?? 0, sim.tick + trwa);
            c.droga = null;
            c.zamiar = st >= 3 ? "w napadzie obłędu — bije głową o skałę" : "w napadzie obłędu — krzyczy i nie słucha";
            c.zamiarDo = sim.tick + trwa;
            c.obledNastepny = sim.tick + trwa + Odstep(c, sim.tick, st);
            sim.stat.napadowObledu = (sim.stat.napadowObledu ?? 0) + 1;
            sim.efekt(c.x, c.y - 0.6, "mysl", KRZYK[(int)(Skrot(c.id * 11, sim.tick) * KRZYK.Length)]);
            if (st < 3) return;
            // pełny obłęd: rani się, a czasem zabija
            c.hp -= RANA_W_NAPADZIE;
            sim.spark(c.x, c.y - 0.5, "hit");
            if (c.hp <= 0 || Skrot(c.id * 13, sim.tick) < SMIERC_W_NAPADZIE)
                sim.kill(c, "w obłędzie — rozbił sobie głowę o skałę", "obłęd");
        }

        static double Odstep(Creature c, double tick, int st)
        {
            double od = st >= 3 ? ATAK_PELNY_OD : ATAK_CO_OD, @do = st >= 3 ? ATAK_PELNY_DO : ATAK_CO_DO;
            return od + (@do - od) * Skrot(c.id * 17 + 1, tick);
        }

        // ───────────────────────────── ukojenie

        /// <summary>Kogo ukoi rytuał: wskazany (gdy jeszcze żyje i ma czego leczyć) albo najciężej obłąkany.</summary>
        public static Creature? CelUkojenia(Sim sim, double? cel)
        {
            if (cel != null)
            {
                var c = sim.creatureById(cel.Value);
                return c != null && !c.dead && Poziom(c) >= UKOJENIE_OD ? c : null;
            }
            return Oblakani(sim).FirstOrDefault();
        }

        /// <summary>Powód, czemu ukojenia nie da się teraz odprawić (poza krwią — tę liczy ołtarz), albo null.</summary>
        public static string? CzemuNie(Sim sim, double? cel)
        {
            if (!Aktywny(sim)) return "nikt tu nie popada w obłęd";
            if (sim.wiara < WIARA_UKOJENIA) return $"za mało wiary (trzeba {JS.S(WIARA_UKOJENIA)})";
            if (cel != null && CelUkojenia(sim, cel) == null) return "ten już nie potrzebuje ukojenia";
            if (CelUkojenia(sim, null) == null) return "nikt nie popadł w obłęd";
            return null;
        }

        /// <summary>Rytuał dobiegł końca: obłęd schodzi, napad mija, mnich bierze na siebie odrobinę.</summary>
        public static bool Ukoj(Sim sim, Creature cel, Creature mnich)
        {
            if (cel.dead) return false;
            var bylo = Poziom(cel);
            cel.obled = 0;
            cel.obledNapadDo = null; cel.obledNastepny = null;
            if (cel.przystanDo != null && cel.przystanDo > sim.tick) cel.przystanDo = sim.tick;
            sim.stat.ukojen = (sim.stat.ukojen ?? 0) + 1;
            sim.efekt(cel.x, cel.y - 0.6, "mysl", "cisza…");
            if (mnich != cel) Dodaj(sim, mnich, MNICH_BIERZE * Math.Max(0.3, bylo));
            return true;
        }

        // ───────────────────────────── narzędzia

        /// <summary>„Grabarz #12” (duża litera) albo w dopełniaczu „grabarza #12”.</summary>
        public static string Kto(Creature c, bool mianownik = true)
        {
            var rola = Lud.rolaPostaci(c) switch
            {
                "robotnik" => mianownik ? Krag.T("Robotnik", "Grabarz") : Krag.T("robotnika", "grabarza"),
                "rycerz" => mianownik ? "Rycerz" : "rycerza",
                _ => mianownik ? Krag.T("Pobożny", "Mnich") : Krag.T("pobożnego", "mnicha"),
            };
            return $"{rola} #{JS.S(c.id)}";
        }

        /// <summary>Skrót liczb → 0…1 (własny los napadów — nie rusza losu gry).</summary>
        static double Skrot(double a, double b)
        {
            unchecked
            {
                var h = (uint)((long)a * 0x9e3779b1L) ^ (uint)((long)b * 0x85ebca77L);
                h ^= h >> 15; h *= 0x2c1b3c6dU; h ^= h >> 12; h *= 0x297a2d39U; h ^= h >> 15;
                return h / 4294967296.0;
            }
        }
    }
}
