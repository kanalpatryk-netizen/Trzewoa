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
//  - nie mija i nie da się go leczyć (7.12, użytkownik: „usuń leczenie ich” — dawne ukojenie przy ołtarzu zniknęło;
//    rytuał ukojenia z zapisu sprzed zmiany przerywa się przy wczytaniu, a krew i wiara wracają — Oltarz.tikOltarza).
//
// (6.12, użytkownik: „obłęd ma następować dużo wolniej”) narastanie jest mniej więcej trzy razy wolniejsze niż w pierwszej
// wersji (było: 0,014 na minutę, 0,024 za porcję, 0,04 za kęs na surowo, 0,05 za połkniętego).
// (7.12, użytkownik: „zmniejsz jeszcze o 65% otrzymywane obrażenia psychiczne”) i jeszcze o 65% mniej — każdy przyrost
// ×0,35 (było: 0,005 na minutę, 0,008 za porcję, 0,015 za kęs na surowo, 0,025 za połkniętego).
// (7.12, użytkownik: „popraw balans” — przy ×0,35 i dawnych progach nikt w zwykłej partii nie dochodził nawet do
// niepokoju) progi niżej: 0,1 / 0,25 / 0,45 (było 0,3 / 0,6 / 0,95). Przyrosty zostają ×0,35. Niepokój przychodzi pod
// koniec zwykłej partii, obłąkanie i pełny obłęd — dopiero w długiej grze, przy głodowych racjach albo jedzeniu na surowo
// (obłędu nie da się leczyć, więc groźne stadia muszą być rzadkie). Gracz widzi stopień na dawnej skali (Skala):
// niepokój od 30%, obłąkanie od 60%, pełny obłęd od 95% — tak liczy też mózg w księdze.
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
        /// <summary>
        /// Obłęd działa przy zmianach kręgu i (11.12) na łące samouczka — tam rośnie tylko pod ziemią (czas w trzewiach),
        /// a baranina głowie nie szkodzi.
        /// </summary>
        public static bool Aktywny(Sim sim) => !sim.spokojnySwiat || sim.laka;

        // ───────────────────────────── narastanie
        /// <summary>(7.12) Obrażenia psychiczne o 65% mniejsze niż w 6.12 — każdy przyrost niżej jest ×0,35.</summary>
        public const double SLABIEJ = 0.35;
        /// <summary>Tyle obłędu przybywa za każdą minutę gry w trzewiach (po godzinie ok. 0,1).</summary>
        public const double ZA_MINUTE = 0.005 * SLABIEJ;
        /// <summary>Za każdą porcję trupa zjedzoną w krypcie (z wiadra, z rąk grabarza).</summary>
        public const double ZA_PORCJE_TRUPA = 0.008 * SLABIEJ;
        /// <summary>Za kęs trupa gryzionego na surowo — w błocie tarasu albo z niesionego na plecach.</summary>
        public const double ZA_KES_NA_SUROWO = 0.015 * SLABIEJ;
        /// <summary>Cerber połknął kogoś z ludu — wszyscy żywi słyszą krzyk.</summary>
        public const double ZA_POZARTEGO = 0.025 * SLABIEJ;

        // ───────────────────────────── progi i skutki
        /// <summary>(7.12, balans) Progi na poziomie obłędu (dawniej 0,3 / 0,6 / 0,95 przy 3× szybszych przyrostach).</summary>
        public const double NIEPOKOJ = 0.1, OBLED = 0.25, PELNY = 0.45;
        /// <summary>Gdzie progi wypadają na skali dla gracza (Skala) — tak jak przed zmianą progów.</summary>
        public const double NIEPOKOJ_NA_SKALI = 0.3, OBLED_NA_SKALI = 0.6, PELNY_NA_SKALI = 0.95;
        /// <summary>Mnożnik szybkości, kopania i modlitwy: niespokojny, obłąkany.</summary>
        public const double MNOZNIK_NIEPOKOJ = 0.92, MNOZNIK_OBLED = 0.75;
        /// <summary>Siła ciosu obłąkanego (niespokojny bije jak zwykle) — łagodniej, by obłęd nie przesądzał walki z demonem.</summary>
        public const double MNOZNIK_SILA_OBLED = 0.9;
        /// <summary>Napad: co ile tików (od–do) u obłąkanego i w pełnym obłędzie, ile trwa.</summary>
        public const double ATAK_CO_OD = 45 * 120, ATAK_CO_DO = 90 * 120, ATAK_PELNY_OD = 18 * 120, ATAK_PELNY_DO = 36 * 120;
        public const double ATAK_TRWA_OD = 6 * 120, ATAK_TRWA_DO = 10 * 120;
        /// <summary>W pełnym obłędzie napad rani (życia) i z tą szansą kończy się śmiercią.</summary>
        public const double RANA_W_NAPADZIE = 4, SMIERC_W_NAPADZIE = 0.08;

        // ───────────────────────────── dawne ukojenie (7.12: usunięte — tylko dla zapisów sprzed zmiany)
        /// <summary>Rodzaj dawnego rytuału ukojenia — trwający w starym zapisie przerywa się (Oltarz.tikOltarza).</summary>
        public const string RYTUAL = "ukojenie";
        public const string NAZWA_RYTUALU = "Ukojenie";
        /// <summary>Czemu ukojenia nie ma.</summary>
        public const string BEZ_LECZENIA = "obłędu nie da się uleczyć";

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

        static readonly double[] PROGI = { 0, NIEPOKOJ, OBLED, PELNY, 1 };
        static readonly double[] NA_SKALI = { 0, NIEPOKOJ_NA_SKALI, OBLED_NA_SKALI, PELNY_NA_SKALI, 1 };

        /// <summary>
        /// (7.12) Stopień obłędu dla gracza (0…1): poziom przeliczony odcinkami tak, by progi wypadały na 30%, 60% i 95%
        /// (okno postaci, dymek i mózg w księdze, panel dewelopera).
        /// </summary>
        public static double Skala(double poziom) => Przelicz(poziom, PROGI, NA_SKALI);

        /// <summary>Odwrotność Skala: poziom obłędu dla stopnia na skali gracza.</summary>
        public static double ZeSkali(double skala) => Przelicz(skala, NA_SKALI, PROGI);

        static double Przelicz(double v, double[] z, double[] na)
        {
            v = Math.Max(0, Math.Min(1, v));
            for (var i = 1; i < z.Length; i++)
                if (v <= z[i]) return na[i - 1] + (na[i] - na[i - 1]) * (v - z[i - 1]) / (z[i] - z[i - 1]);
            return 1;
        }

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

        // ───────────────────────────── narastanie

        static void Dodaj(Sim sim, Creature c, double ile, bool racja = true)
        {
            if (c.dead || ile <= 0 || Lud.rolaPostaci(c) == null) return;
            if (sim.lud.obledProgi == null) PrzeliczDawneProgi(sim);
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
                sim.gdzie(c.x, c.y).log($"{kto} popada w obłęd.", "krew", "obled");
                c.obledNastepny = sim.tick + ATAK_CO_OD * 0.3;
            }
            else
            {
                sim.gdzie(c.x, c.y).log($"{kto} w pełnym obłędzie — w napadzie może się zabić.", "krew", "obled-pelny");
                c.obledNastepny = Math.Min(c.obledNastepny ?? double.MaxValue, sim.tick + ATAK_PELNY_OD * 0.5);
            }
        }

        /// <summary>(panel dewelopera, testy) Dokłada obłędu wprost — z wpisami w kronice jak zwykle.</summary>
        public static void Wstrzas(Sim sim, Creature c, double ile) => Dodaj(sim, c, ile, racja: false);

        /// <summary>Zjadł porcje trupa — mięso (w krypcie — `surowo` false; gryziony w błocie, z pleców, przy ćwiartowaniu — true).</summary>
        public static void ZjadlTrupa(Sim sim, Creature c, double porcji, bool surowo = false)
        {
            if (!Aktywny(sim) || porcji <= 0 || sim.laka) return;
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
            if (sim.lud.obledProgi == null) PrzeliczDawneProgi(sim);
            var naTik = ZA_MINUTE / 7200;
            for (var i = 0; i < sim.creatures.Count; i++)
            {
                var c = sim.creatures[i];
                if (c.dead || c.straznik == true || Lud.rolaPostaci(c) == null) continue;
                // (20.12, światło i mrok) w mroku pod ziemią obłęd rośnie szybciej (ChodWGlab.MROK_OBLED; śpiący go nie czuje)
                if (!sim.laka || PodZiemia(sim, c)) { Dodaj(sim, c, naTik * ChodWGlab.mnoznikObledu(sim, c)); ChodWGlab.mamrocze(sim, c); }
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

        /// <summary>(11.12, łąka) Czy postać jest pod ziemią — dalej niż rząd pod dawną linią trawy.</summary>
        static bool PodZiemia(Sim sim, Creature c)
        {
            var w = sim.world;
            var x = (int)Math.Max(0, Math.Min(w.w - 1, Math.Floor(c.x)));
            return Math.Floor(c.y) > w.surface[x] + 1;
        }

        /// <summary>
        /// (7.12) Zapis sprzed zmiany progów: poziomy liczono na dawnych progach (0,3 / 0,6 / 0,95 — dziś to stopnie na
        /// skali gracza). Przelicza je raz, tak by każdy miał ten sam stopień i procent co przed wczytaniem. W nowej grze
        /// nikt jeszcze nie ma obłędu — tylko zapamiętuje, że progi są obecne.
        /// </summary>
        static void PrzeliczDawneProgi(Sim sim)
        {
            foreach (var c in sim.creatures) if (c.obled is double o) c.obled = ZeSkali(o);
            sim.lud.obledProgi = 2;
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

        // ───────────────────────────── narzędzia

        /// <summary>„Grabarz #12” (duża litera) albo w dopełniaczu „grabarza #12”.</summary>
        public static string Kto(Creature c, bool mianownik = true)
        {
            var rola = Lud.rolaPostaci(c) switch
            {
                "robotnik" => mianownik ? "Grabarz" : "grabarza",
                "rycerz" => mianownik ? "Rycerz" : "rycerza",
                _ => mianownik ? "Mnich" : "mnicha",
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
