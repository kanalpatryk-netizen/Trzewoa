// (Krąg ze zmianami, 6.12 — prośba użytkownika) MAŁE ZAPASY — TOBOŁKI:
//   „daj możliwość zrobienia małych zapasów, niech każda jednostka ma mieć opcję zrobienia małych zapasów, będzie wtedy okno
//    wyboru wg procentów (5% 15% 20% 30% 40%), wtedy bierze wór, lub jeśli zapasy są za duże, musi wziąć parę osób, i do
//    tego wora pakuje jedzenie. To jedzenie może wtedy wziąć gdziekolwiek i upuścić gdziekolwiek — dzięki temu nie będzie
//    trzeba bez przerwy się wracać.”
//
// 1. ZRÓB MAŁY ZAPAS (okno postaci → PROCENTY): z jedzenia stojącego w worach i wiadrach (krypta, wiadra z szybu) bierze się
//    tyle procent. Jeden unosi UDZWIG porcji — gdy zapas większy, bierze do pomocy kolejnych (najpierw zaznaczonych, potem
//    najbliższych wolnych). Każdy idzie do worów/wiader i pakuje swoją część (T_PAKUJE przy każdym), najpierw jabłka, potem
//    mięso. Pomocnicy niosą swoje wory ZA tym, kto zapas zaczął (Creature.tobolekZa).
// 2. NIESIE (stan „niesie”): żyje i pracuje jak zwykle, z worem na plecach. Głodny je z wora (JE_OD; jabłka, potem mięso),
//    a gdy sam syty — karmi z niego głodnych obok (KARMI_W). Do jedzenia w krypcie nie wraca.
// 3. UPUŚĆ WÓR: kładzie wór tam, gdzie stoi — powstaje mały zapas (WiadroJedzenia z zapas „tobolek”; obok innego — dosypuje
//    do niego). Pomocnicy podchodzą i dosypują swoje. Z małego zapasu je każdy jak z wiadra.
// 4. WEŹ WÓR: idzie do najbliższego małego zapasu i bierze z niego, ile udźwignie.
// 5. Kto zginie z worem — wór zostaje tam, gdzie padł.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawyLud;
using static Trzewia.Nastawy.NastawyStworzenia;
using static Trzewia.Symulacja.Lud;
using static Trzewia.Symulacja.Dziennik;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class Tobolki
    {
        /// <summary>Okno „mały zapas”: ile procent jedzenia z worów i wiader wziąć.</summary>
        public static readonly double[] PROCENTY = { 5, 15, 20, 30, 40 };
        /// <summary>Tyle porcji unosi jeden w worze.</summary>
        public const double UDZWIG = 10;
        /// <summary>Pakuje przy worze/wiadrze; kładzie wór na ziemi; bierze wór z ziemi (tiki).</summary>
        public const double T_PAKUJE = 150, T_UPUSZCZA = 50, T_BIERZE = 90;
        /// <summary>Od tego głodu je z wora; co tyle tików najwyżej porcja.</summary>
        public const double JE_OD = 0.4, JE_CO = 40;
        /// <summary>Syty niosący karmi z wora głodnych w tylu kaflach od siebie.</summary>
        public const double KARMI_W = 2.5;
        /// <summary>Upuszczony wór dosypuje się do małego zapasu leżącego tak blisko (kafle).</summary>
        public const double SCAL_W = 1.5;
        /// <summary>Pomocnik trzyma się tak blisko tego, za kim niesie (kafle).</summary>
        public const double ZA_BLISKO = 2.5;

        public static bool Aktywne(Sim sim) => ZmianyKregu.Aktywne;

        // ───────────────────────────── ile czego

        /// <summary>Skąd pakuje się zapas: wory i wiadra stojące na ziemi (bez małych zapasów).</summary>
        static bool zrodlo(WiadroJedzenia wd) => wd.faza == "stoi" && wd.zapas != "tobolek" && wd.porcje > 0;

        /// <summary>Jedzenie w worach i wiadrach (od tego liczą się procenty).</summary>
        public static double wWorach(Sim sim)
        {
            double n = 0;
            foreach (var wd in Wiadro.wiadra(sim)) if (zrodlo(wd)) n += wd.porcje;
            return n;
        }

        /// <summary>Ile porcji to `procent` jedzenia z worów (najmniej jedna, gdy coś jest).</summary>
        public static double porcji(Sim sim, double procent)
        {
            var w = wWorach(sim);
            if (w <= 0) return 0;
            return Math.Min(w, Math.Max(1, Math.Round(w * procent / 100)));
        }

        /// <summary>(7.12) Liczba porcji do napisu: całe jak zwykle, ułamki racji z przecinkiem („60,75”).</summary>
        public static string liczbaPorcji(double n) =>
            n == Math.Floor(n) ? JS.S(n) : Math.Round(n, 2).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>„1 porcja” (biernik — „1 porcję”), „22 porcje”, „15 porcji”, „7,75 porcji”.</summary>
        public static string porcjiSlowo(double n, bool biernik = false)
        {
            var o = n % 10; var e = n % 100;
            return $"{liczbaPorcji(n)} {(n == 1 ? (biernik ? "porcję" : "porcja") : n == Math.Floor(n) && o >= 2 && o <= 4 && (e < 12 || e > 14) ? "porcje" : "porcji")}";
        }

        /// <summary>Ilu ludzi trzeba do tylu porcji.</summary>
        public static int ludzi(double porcji) => Math.Max(1, (int)Math.Ceiling(porcji / UDZWIG));

        /// <summary>Małe zapasy leżące na ziemi.</summary>
        public static IEnumerable<WiadroJedzenia> lezace(Sim sim) => Wiadro.wiadra(sim).Where(wd => wd.zapas == "tobolek" && wd.porcje > 0);

        /// <summary>Może wziąć wór (nie niesie trupa, mięsa, nie pielgrzymuje, nie pakuje już).</summary>
        public static bool wolny(Creature c) => !c.dead && rolaPostaci(c) != null && c.tobolekStan == null && (c.tobolek ?? 0) <= 0
            && c.niesieTrup == null && c.poTrupa == null && c.rzeznia == null && c.niesieMieso == null && c.job != Job.PIELGRZYM && c.wyprawa != true && c.carry <= 0;

        // ───────────────────────────── rozkazy

        /// <summary>
        /// Zrób mały zapas: `c` bierze wór, a gdy zapas za duży na jednego — pomocników (najpierw z `wybrani`, potem najbliżsi
        /// wolni). Zwraca napis dla gracza (null — nie ma czego powiedzieć).
        /// </summary>
        public static string zrob(Sim sim, Creature c, double procent, IEnumerable<double>? wybrani = null)
        {
            if (!Aktywne(sim)) return "Tu nie ma z czego robić zapasów.";
            if (c.dead || rolaPostaci(c) == null) return "To nie twój lud.";
            if (c.tobolekStan != null && c.tobolekStan != "niesie" || (c.tobolek ?? 0) > 0) return "Już niesie wór — najpierw niech go upuści.";
            if (!wolny(c)) return "Teraz nie może — jest zajęty.";
            var n = porcji(sim, procent);
            if (n <= 0) return "W worach i wiadrach nie ma już jedzenia.";
            var potrzeba = ludzi(n);
            var grupa = new List<Creature> { c };
            if (wybrani != null)
                foreach (var id in wybrani)
                {
                    if (grupa.Count >= potrzeba) break;
                    var o = sim.creatureById(id);
                    if (o != null && !grupa.Contains(o) && wolny(o)) grupa.Add(o);
                }
            if (grupa.Count < potrzeba)
            {
                var reszta = sim.creatures.Where(o => !grupa.Contains(o) && wolny(o) && o.polecenie == null).ToList();
                JS.Sort(reszta, (a, b) => JS.Hypot(a.x - c.x, a.y - c.y) - JS.Hypot(b.x - c.x, b.y - c.y));
                foreach (var o in reszta) { if (grupa.Count >= potrzeba) break; grupa.Add(o); }
            }
            var naprawde = Math.Min(n, grupa.Count * UDZWIG);
            var zostalo = naprawde;
            foreach (var o in grupa)
            {
                var dzial = Math.Min(UDZWIG, zostalo);
                zostalo -= dzial;
                Polecenia.odwolajPolecenie(sim, o);
                Mieso.porzuc(sim, o);
                o.tobolekStan = "po"; o.tobolekIle = dzial; o.tobolek = 0; o.tobolekMieso = 0; o.tobolekCel = null;
                o.tobolekZa = o == c ? (double?)null : c.id; o.tobolekOd = sim.tick;
                o.droga = null; o.jt = 0; o.zamiarDo = sim.tick;
            }
            var pom = grupa.Count - 1;
            sim.gdzie(c.x, c.y).log($"{kto(sim, c)} bierze wór — mały zapas: {porcjiSlowo(naprawde)} ({JS.S(procent)}%)"
                + (pom > 0 ? $", do pomocy {JS.S(pom)} {(pom == 1 ? "osoba" : "osoby")}" : "") + ".", "praca");
            if (naprawde < n) return $"Wolnych rąk za mało — wezmą {liczbaPorcji(naprawde)} z {liczbaPorcji(n)} porcji.";
            return pom > 0 ? $"Pakują {porcjiSlowo(naprawde, true)} — w {JS.S(grupa.Count)} {(grupa.Count <= 4 ? "wory" : "worów")}." : $"Pakuje {porcjiSlowo(naprawde, true)} do wora.";
        }

        /// <summary>Upuść wór: kładzie go tam, gdzie stoi; pomocnicy podchodzą i dosypują swoje. Napis dla gracza albo null.</summary>
        public static string? upusc(Sim sim, Creature c)
        {
            if ((c.tobolek ?? 0) <= 0 && !(c.tobolekStan == "po" || c.tobolekStan == "pakuje")) return "Nie niesie wora.";
            WiadroJedzenia? wd = null;
            if ((c.tobolek ?? 0) > 0) wd = poloz(sim, c, Math.Floor(c.x), Math.Floor(c.y));
            else wyczysc(c);
            foreach (var o in sim.creatures)
            {
                if (o.dead || o.tobolekZa != c.id) continue;
                o.tobolekZa = null;
                if ((o.tobolek ?? 0) <= 0) { wyczysc(o); o.jt = 0; continue; }
                if (wd == null) { poloz(sim, o, Math.Floor(o.x), Math.Floor(o.y)); continue; }
                o.tobolekStan = "do"; o.tobolekCel = wd.id; o.tobolekOd = sim.tick;
                o.droga = null; o.jt = 0;
            }
            return null;
        }

        /// <summary>Weź wór: idzie do najbliższego małego zapasu i bierze z niego, ile udźwignie. Napis dla gracza albo null.</summary>
        public static string? wez(Sim sim, Creature c)
        {
            if (!Aktywne(sim)) return "Tu nie ma małych zapasów.";
            var ma = c.tobolek ?? 0;
            if (ma >= UDZWIG) return "Więcej nie udźwignie.";
            if (!(c.tobolekStan == null || c.tobolekStan == "niesie") || c.dead || rolaPostaci(c) == null || c.niesieTrup != null || c.poTrupa != null)
                return "Teraz nie może — jest zajęty.";
            WiadroJedzenia? best = null; var bd = double.PositiveInfinity;
            foreach (var wd in lezace(sim))
            {
                var d = JS.Hypot(wd.x + 0.5 - c.x, wd.cel - c.y);
                if (d < bd) { bd = d; best = wd; }
            }
            if (best == null) return "Nigdzie nie leży mały zapas.";
            Polecenia.odwolajPolecenie(sim, c);
            Mieso.porzuc(sim, c);
            c.tobolekStan = "bierze"; c.tobolekCel = best.id; c.tobolekOd = sim.tick; c.tobolekZa = null;
            c.tobolek = ma; c.tobolekMieso ??= 0;
            c.droga = null; c.jt = 0; c.zamiarDo = sim.tick;
            return null;
        }

        /// <summary>Rozkaz gracza przerywa: kto pakował — niesie, co spakował; kto szedł za kimś — niesie sam.</summary>
        public static void przerwij(Sim sim, Creature c)
        {
            if (c.tobolekStan == null) return;
            c.tobolekZa = null; c.tobolekCel = null;
            c.tobolekStan = (c.tobolek ?? 0) > 0 ? "niesie" : null;
            if (c.tobolekStan == null) wyczysc(c);
        }

        // ───────────────────────────── wór na ziemi i w rękach

        /// <summary>Kładzie wór na ziemi (albo dosypuje do małego zapasu obok). Zwraca ten zapas.</summary>
        static WiadroJedzenia poloz(Sim sim, Creature c, double x, double y)
        {
            var w = sim.world;
            if (!w.inb(x, y)) { x = Math.Max(0, Math.Min(w.w - 1, x)); y = Math.Max(0, Math.Min(w.h - 1, y)); }
            var n = c.tobolek ?? 0; var m = Math.Min(n, c.tobolekMieso ?? 0);
            var dno = Wiadro.dnoKolumny(sim, x, y);
            var wd = lezace(sim).FirstOrDefault(q => Math.Abs(q.x - x) <= SCAL_W && Math.Abs(q.cel - dno) <= 1);
            if (wd != null)
            {
                wd.mieso = Mieso.miesaW(wd) + m;
                wd.porcje += n;
                wd.pelne = Math.Max(wd.pelne, wd.porcje);
            }
            else
            {
                wd = Wiadro.dodajZapas(sim, x, y, "tobolek", n);
                wd.mieso = m;
            }
            sim.spark(wd.x + 0.5, wd.cel + 0.7, "dust");
            sim.gdzie(wd.x, wd.cel).log($"{kto(sim, c)} kładzie wór na ziemi — mały zapas: {porcjiSlowo(wd.porcje)}.", "praca", "tobolek-upuszczony",
                k => $"Upuszczono już {JS.S(k)} worów z małymi zapasami.");
            wyczysc(c);
            c.jt = 0;
            return wd;
        }

        static void wyczysc(Creature c)
        {
            c.tobolek = null; c.tobolekMieso = null; c.tobolekIle = null; c.tobolekZa = null; c.tobolekCel = null; c.tobolekOd = null;
            c.tobolekStan = null;
        }

        /// <summary>Porcja z wora `z` dla `kto`: jabłko, a gdy jabłek nie ma — mięso (syci bardziej, obłęd).</summary>
        static void jedzZWora(Sim sim, Creature z, Creature kto)
        {
            var n = z.tobolek ?? 0;
            if (n <= 0) return;
            var m = Math.Min(n, z.tobolekMieso ?? 0);
            // (7.12) kęs — tyle, ile racja: najpierw jabłka, potem mięso
            var ile = Math.Min(n, Racje.kes(sim));
            var zJablek = Math.Min(ile, n - m);
            var zMiesa = ile - zJablek;
            z.tobolek = n - ile;
            if (zMiesa > 0) z.tobolekMieso = m - zMiesa;
            sim.meals++;
            kto.hunger = Math.Max(0, kto.hunger - Racje.syci(sim, zJablek, false) - Racje.syci(sim, zMiesa, true));
            kto.hp = Math.Min(maxHp(sim, kto), kto.hp + STWORZENIA.kesLeczy * Racje.leczenie(sim));
            if (zMiesa > 0) Obled.ZjadlTrupa(sim, kto, zMiesa);
            sim.spark(kto.x, kto.y - 0.5, "spore");
        }

        // ───────────────────────────── krok (raz na tik)

        /// <summary>Wory zmarłych zostają na ziemi; niosący jedzą z wora i karmią głodnych obok; pomocnik bez przewodnika niesie sam.</summary>
        public static void tik(Sim sim)
        {
            if (!Aktywne(sim)) return;
            for (var i = 0; i < sim.creatures.Count; i++)
            {
                var c = sim.creatures[i];
                if (c.tobolekStan == null && c.tobolek == null) continue;
                if (c.dead) { zostaw(sim, c); continue; }
                if (c.tobolekZa is double za)
                {
                    var p = sim.creatureById(za);
                    if (p == null || p.dead || p.tobolekStan == null)
                    {
                        c.tobolekZa = null;
                        if (c.tobolekStan == "za") { c.tobolekStan = "niesie"; c.jt = 0; }
                    }
                }
                var n = c.tobolek ?? 0;
                if (n <= 0)
                {
                    if (c.tobolekStan == "niesie" || c.tobolekStan == "za") { wyczysc(c); c.jt = 0; }
                    continue;
                }
                if ((sim.tick + c.id) % JE_CO != 0 || c.tobolekStan == "pakuje") continue;
                if (c.hunger > JE_OD) { jedzZWora(sim, c, c); continue; }
                // syty — karmi z wora głodnego obok (bez własnego wora)
                foreach (var o in sim.creatures)
                {
                    if (o == c || o.dead || o.hunger <= JE_OD || (o.tobolek ?? 0) > 0 || rolaPostaci(o) == null) continue;
                    if (JS.Hypot(o.x - c.x, o.y - c.y) > KARMI_W) continue;
                    jedzZWora(sim, c, o);
                    break;
                }
            }
        }

        /// <summary>
        /// Zmarły zostawia wór tam, gdzie padł (z tik, a też z Sim.step, zanim martwi znikną z listy — co 16 tików, przed
        /// krokiem kręgu, więc tik by ich już nie zobaczył).
        /// </summary>
        public static void zostaw(Sim sim, Creature c)
        {
            // mięso z rzeźni, niesione do worka — też zostaje w worze na ziemi
            if (c.niesieMieso is double nm && nm > 0)
            {
                c.tobolek = (c.tobolek ?? 0) + nm; c.tobolekMieso = (c.tobolekMieso ?? 0) + nm;
                c.niesieMieso = null; c.rzeznia = null;
            }
            if (c.tobolekStan == null && c.tobolek == null) return;
            if ((c.tobolek ?? 0) > 0) poloz(sim, c, Math.Floor(c.x), Math.Floor(c.y));
            wyczysc(c);
        }

        /// <summary>Kto niesie wór — nie musi iść jeść gdzie indziej (CzasDoJedzenia, planer).</summary>
        public static bool maJedzenie(Creature c) => (c.tobolek ?? 0) > 0 && c.tobolekStan != "pakuje" && c.tobolekStan != "po";
    }

    public static partial class Stworzenia
    {
        /// <summary>
        /// Planer: mały zapas — po jedzenie do worów (pakuje), za tym, kto zapas zaczął, do upuszczonego wora (dosypać), po
        /// wór leżący na ziemi. Kto po prostu niesie wór — żyje jak zwykle (false). True — zaplanował.
        /// </summary>
        static bool planujTobolek(Sim sim, Creature c, NaDrogeF naDroge, ZamiarF zamiar, DrogaF droga, PodrozF podroz)
        {
            if (c.tobolekStan == null || c.tobolekStan == "niesie") return false;
            if (!Tobolki.Aktywne(sim)) { c.tobolekStan = (c.tobolek ?? 0) > 0 ? "niesie" : null; return false; }
            switch (c.tobolekStan)
            {
                case "po":
                case "pakuje":
                {
                    var brak = (c.tobolekIle ?? 0) - (c.tobolek ?? 0);
                    if (brak <= 0) { spakowany(sim, c); return false; }
                    if (c.tobolekStan == "pakuje" && Wiadro.wiadroId(sim, c.tobolekCel) is { } jest && jest.porcje > 0)
                    {
                        c.droga = null;
                        zamiar("pakuje jedzenie do wora", Job.TOBOLEK, Tobolki.T_PAKUJE + 60);
                        return true;
                    }
                    c.tobolekStan = "po";
                    var zrodla = Wiadro.wiadra(sim).Where(wd => wd.faza == "stoi" && wd.zapas != "tobolek" && wd.porcje > 0).ToList();
                    if (zrodla.Count == 0) { spakowany(sim, c); return false; }
                    var d = droga((x, y) => zrodla.Any(wd => Math.Abs(x - wd.x) <= 1 && Math.Abs(y - wd.cel) <= 1), LUD.dostawaLimit);
                    if (d == null)
                    {
                        if (Droga.budzetDrog() <= 0) { zamiar("zastanawia się, którędy iść", Job.STOI, 30); return true; }
                        // obok stoi — nie trzeba iść
                        var tu = zrodla.FirstOrDefault(wd => Math.Abs(Math.Floor(c.x) - wd.x) <= 1 && Math.Abs(Math.Floor(c.y) - wd.cel) <= 1);
                        if (tu == null) { spakowany(sim, c); return false; }
                        c.tobolekCel = tu.id; c.jx = tu.x; c.jy = tu.cel; c.droga = null;
                    }
                    else
                    {
                        naDroge(d);
                        var kx = c.jx; var ky = c.jy;
                        var cel = zrodla.OrderBy(wd => Math.Abs(kx - wd.x) + Math.Abs(ky - wd.cel)).First();
                        c.tobolekCel = cel.id; c.jx = cel.x; c.jy = cel.cel;
                    }
                    zamiar("idzie z worem po jedzenie — mały zapas", Job.TOBOLEK, (d != null ? podroz(d) : 0) + Tobolki.T_PAKUJE + 600);
                    return true;
                }
                case "za":
                {
                    var p = c.tobolekZa is double za ? sim.creatureById(za) : null;
                    if (p == null || p.dead || p.tobolekStan == null) { c.tobolekZa = null; c.tobolekStan = "niesie"; return false; }
                    double px = Math.Floor(p.x), py = Math.Floor(p.y);
                    var opis = $"niesie wór za {kto(sim, p)}";
                    if (Math.Abs(px - Math.Floor(c.x)) <= Tobolki.ZA_BLISKO && Math.Abs(py - Math.Floor(c.y)) <= 1)
                    {
                        c.droga = null; c.jx = Math.Floor(c.x); c.jy = Math.Floor(c.y);
                        zamiar(opis, Job.TOBOLEK, 60);
                        return true;
                    }
                    var d = droga((x, y) => Math.Abs(x - px) <= 1 && Math.Abs(y - py) <= 1, LUD.dostawaLimit);
                    if (d != null) naDroge(d, px, py); else { c.jx = px; c.jy = py; c.droga = null; }
                    zamiar(opis, Job.TOBOLEK, 90);
                    return true;
                }
                case "do":
                case "bierze":
                {
                    var wd = Wiadro.wiadroId(sim, c.tobolekCel);
                    if (wd == null || wd.zapas != "tobolek" || (c.tobolekStan == "bierze" && wd.porcje <= 0))
                    {
                        // wora już nie ma — kto niesie swój, niesie dalej; kto szedł po wór — nic
                        c.tobolekCel = null;
                        c.tobolekStan = (c.tobolek ?? 0) > 0 ? "niesie" : null;
                        if (c.tobolekStan == null) { c.tobolek = null; c.tobolekMieso = null; }
                        return false;
                    }
                    var d = Math.Abs(wd.x - Math.Floor(c.x)) > 1 || Math.Abs(wd.cel - Math.Floor(c.y)) > 1
                        ? droga((x, y) => Math.Abs(x - wd.x) <= 1 && Math.Abs(y - wd.cel) <= 1, LUD.dostawaLimit) : null;
                    if (d != null) naDroge(d, wd.x, wd.cel); else { c.jx = wd.x; c.jy = wd.cel; c.droga = null; }
                    zamiar(c.tobolekStan == "do" ? "niesie wór do małego zapasu — dosypie swoje" : "idzie po wór z małym zapasem", Job.TOBOLEK,
                        (d != null ? podroz(d) : 0) + Tobolki.T_BIERZE + 600);
                    return true;
                }
                default:
                    c.tobolekStan = (c.tobolek ?? 0) > 0 ? "niesie" : null;
                    return false;
            }
        }

        /// <summary>Swoją część ma (albo więcej jedzenia nie ma) — niesie; pomocnik idzie za tym, kto zapas zaczął.</summary>
        static void spakowany(Sim sim, Creature c)
        {
            c.tobolekCel = null; c.tobolekOd = sim.tick;
            if ((c.tobolek ?? 0) <= 0)
            {
                c.tobolekStan = null; c.tobolek = null; c.tobolekMieso = null; c.tobolekIle = null;
                if (c.tobolekZa == null) sim.gdzie(c.x, c.y).log($"{kto(sim, c)}: w worach i wiadrach nie ma już jedzenia — wór został pusty.", "praca");
                c.tobolekZa = null;
                return;
            }
            c.tobolekStan = c.tobolekZa != null ? "za" : "niesie";
            if (c.tobolekZa == null)
                sim.gdzie(c.x, c.y).log($"{kto(sim, c)} niesie mały zapas: {Tobolki.porcjiSlowo(c.tobolek ?? 0)} w worze"
                    + ((c.tobolekMieso ?? 0) > 0 ? $" (mięsa {JS.S(c.tobolekMieso ?? 0)})" : "") + ".", "praca", "tobolek-spakowany",
                    k => $"Spakowano już {JS.S(k)} małych zapasów.");
        }

        /// <summary>Zajęcie Job.TOBOLEK: idzie do wora/wiadra i pakuje, idzie za przewodnikiem, dosypuje do małego zapasu, bierze wór.</summary>
        static void doTobolek(Sim sim, Creature c)
        {
            var od = sim.tick - (c.tobolekOd ?? sim.tick);
            switch (c.tobolekStan)
            {
                case "po":
                {
                    var wd = Wiadro.wiadroId(sim, c.tobolekCel);
                    if (wd == null || wd.porcje <= 0) { c.jt = 0; return; }
                    if (Math.Abs(c.x - (wd.x + 0.5)) < 1.4 && Math.Abs(Math.Floor(c.y) - wd.cel) <= 1)
                    {
                        c.tobolekStan = "pakuje"; c.tobolekOd = sim.tick; c.droga = null;
                        return;
                    }
                    idz(sim, c, wd.x, wd.cel, false);
                    return;
                }
                case "pakuje":
                {
                    var wd = Wiadro.wiadroId(sim, c.tobolekCel);
                    if (wd == null || wd.porcje <= 0) { c.tobolekStan = "po"; c.jt = 0; return; }
                    c.droga = null;
                    trzymajSieNaMiejscu(sim, c);
                    c.face = wd.x + 0.5 >= c.x ? 1 : -1;
                    c.czynnosc = "pakuje";
                    c.zamiar = "pakuje jedzenie do wora"; c.zamiarDo = sim.tick + 60;
                    if (od % 50 == 25) sim.spark(wd.x + 0.5, wd.cel + 0.5, "dust");
                    if (od < Tobolki.T_PAKUJE) return;
                    var brak = (c.tobolekIle ?? 0) - (c.tobolek ?? 0);
                    przesypDoWora(c, wd, brak);
                    c.czynnosc = null;
                    c.tobolekStan = "po"; c.tobolekOd = sim.tick;
                    if ((c.tobolekIle ?? 0) - (c.tobolek ?? 0) <= 0) spakowany(sim, c);
                    c.jt = 0;
                    return;
                }
                case "za":
                {
                    var p = c.tobolekZa is double za ? sim.creatureById(za) : null;
                    if (p == null || p.dead) { c.jt = 0; return; }
                    if (Math.Abs(p.x - c.x) <= Tobolki.ZA_BLISKO && Math.Abs(Math.Floor(p.y) - Math.Floor(c.y)) <= 1)
                    {
                        c.droga = null; trzymajSieNaMiejscu(sim, c);
                        c.face = p.x >= c.x ? 1 : -1;
                        return;
                    }
                    // przewodnik odszedł dalej, niż prowadzi droga — szuka nowej
                    if (c.droga == null || Math.Abs(c.jx - Math.Floor(p.x)) > 3 || Math.Abs(c.jy - Math.Floor(p.y)) > 2) { if ((sim.tick + c.id) % 30 == 0) c.jt = 0; }
                    idz(sim, c, c.jx, c.jy, false);
                    return;
                }
                case "do":
                case "bierze":
                {
                    var wd = Wiadro.wiadroId(sim, c.tobolekCel);
                    if (wd == null || wd.zapas != "tobolek") { c.jt = 0; return; }
                    if (Math.Abs(c.x - (wd.x + 0.5)) < 1.4 && Math.Abs(Math.Floor(c.y) - wd.cel) <= 1)
                    {
                        c.droga = null;
                        trzymajSieNaMiejscu(sim, c);
                        c.face = wd.x + 0.5 >= c.x ? 1 : -1;
                        c.czynnosc = "pakuje";
                        if (c.tobolekOd == null || od > Tobolki.T_BIERZE * 3) c.tobolekOd = sim.tick;
                        if (od < (c.tobolekStan == "do" ? Tobolki.T_UPUSZCZA : Tobolki.T_BIERZE)) return;
                        c.czynnosc = null;
                        if (c.tobolekStan == "do")
                        {
                            var n = c.tobolek ?? 0; var m = Math.Min(n, c.tobolekMieso ?? 0);
                            wd.mieso = Mieso.miesaW(wd) + m;
                            wd.porcje += n;
                            wd.pelne = Math.Max(wd.pelne, wd.porcje);
                            sim.spark(wd.x + 0.5, wd.cel + 0.7, "dust");
                            c.tobolek = null; c.tobolekMieso = null; c.tobolekIle = null; c.tobolekCel = null; c.tobolekOd = null; c.tobolekStan = null;
                        }
                        else
                        {
                            przesypDoWora(c, wd, Tobolki.UDZWIG - (c.tobolek ?? 0));
                            c.tobolekCel = null; c.tobolekOd = sim.tick;
                            c.tobolekStan = (c.tobolek ?? 0) > 0 ? "niesie" : null;
                            if (c.tobolekStan == null) { c.tobolek = null; c.tobolekMieso = null; }
                            else sim.gdzie(wd.x, wd.cel).log($"{kto(sim, c)} bierze wór z małego zapasu — niesie {Tobolki.porcjiSlowo(c.tobolek ?? 0, true)}.", "praca");
                        }
                        c.jt = 0;
                        return;
                    }
                    c.tobolekOd = null;
                    idz(sim, c, wd.x, wd.cel, false);
                    return;
                }
                default:
                    c.jt = 0;
                    return;
            }
        }

        /// <summary>Z pojemnika do wora do `ile` porcji: najpierw jabłka, potem mięso.</summary>
        static void przesypDoWora(Creature c, WiadroJedzenia wd, double ile)
        {
            var k = Math.Min(ile, Math.Max(0, wd.porcje));
            if (k <= 0) return;
            var jablek = Mieso.jablekW(wd);
            var miesa = Mieso.miesaW(wd);
            var zMiesa = Math.Max(0, k - jablek);
            wd.porcje -= k;
            if (wd.zapas != "trup") wd.mieso = Math.Max(0, miesa - zMiesa);
            c.tobolek = (c.tobolek ?? 0) + k;
            c.tobolekMieso = (c.tobolekMieso ?? 0) + zMiesa;
        }
    }
}
