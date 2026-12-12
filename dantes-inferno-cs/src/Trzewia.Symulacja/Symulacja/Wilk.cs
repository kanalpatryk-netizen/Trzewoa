// (11.12, prośba użytkownika) WILK — na łące samouczka zamiast Cerbera: „kręgów będzie dużo, więc [samouczek] nie będzie
// obejmował części z walką z Cerberem, zamiast tego daj jakieś zwierzę”.
//
// Wilk wychodzi z lasu na skraju łąki (samouczek go przywołuje — Wilk.przywolaj) i idzie na stado: skrada się do owcy,
// która pasie się poza zagrodą, goni ją i zagryza, potem ją je. Do zagrody za zamkniętą bramą nie wejdzie (płot i brama
// to dla niego ściana). Lud omija go wzrokiem, ale rycerze (Laka.rycerzeNaWilka) ruszają na niego jak na Strażnika:
// walka idzie zwykłym kodem walki rycerza (Walka.walkaRycerza → Straznicy.ranStraznika), a wilk kąsa tego, kto go bije
// (Walka.przyjmijCios — tarcza, blok i unik rycerza działają). Ranny (poniżej UCIEKA_OD życia) ucieka do lasu i znika;
// może też paść.
//
// W symulacji to Creature (rasa TROLL, straznik = true, wilk = true) — dzięki temu rycerz widzi w nim przeciwnika, a jego
// krok idzie tu (Straznicy.krokStraznika woła Wilk.krok). Chodzi tylko po trawie, jak owca (Owce.rzad), ale zeskoczy wyżej.
using System;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Symulacja.Lud;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    public static class Wilk
    {
        /// <summary>Życie wilka (rycerz bije 45–67 przy pancerzu 20 — kilka ciosów).</summary>
        public const double HP = 230;
        /// <summary>Ucieka do lasu, gdy życia zostanie mniej niż ta część.</summary>
        public const double UCIEKA_OD = 0.3;
        /// <summary>Rycerz rusza na wilka z tylu kafli (Laka.rycerzeNaWilka).</summary>
        public const double RYCERZ_WIDZI = 36;
        /// <summary>Chód (kafle na tik): idzie, skrada się, goni, ucieka.</summary>
        public const double V_IDZIE = 0.05, V_SKRADA = 0.022, V_GONI = 0.125, V_UCIEKA = 0.14;
        /// <summary>Skrada się od tylu kafli od owcy, rusza w pogoń z tylu; kąsa z tylu.</summary>
        public const double SKRADA_OD = 16, GONI_OD = 7, ZASIEG = 1.2;
        /// <summary>Je zagryzioną owcę tyle tików (co JE_CO zjada porcję mięsa), potem rusza po następną.</summary>
        public const double JE_TIKOW = 3000, JE_CO = 500;
        /// <summary>Ugryzienie: rana jak broń (pułapy, zamach, przerwa — WalkaWzor).</summary>
        public static readonly WalkaWzor.Bron KLY = new WalkaWzor.Bron { min = 3, max = 5.5, czas = 0.35, przerwa = 0.85 };

        /// <summary>Żywy wilk na łące (albo null).</summary>
        public static Creature? wilk(Sim sim)
        {
            if (!sim.laka) return null;
            foreach (var c in sim.creatures) if (!c.dead && c.wilk == true) return c;
            return null;
        }

        /// <summary>Czy wilk jest już na łące (wyszedł spomiędzy drzew) — wcześniej rycerze go nie widzą.</summary>
        public static bool naLace(Sim sim, Creature c) => c.x > sim.world.lasL - 6 && c.x < sim.world.lasP + 6;

        /// <summary>Nacja wilków (osobna — żeby nie liczył się do ludu); siedziba w skale, by nie zostawiać gniazda na trawie.</summary>
        static int klanWilkow(Sim sim)
        {
            foreach (var k in sim.clans) if (k.race == Race.TROLL && k.name == "Wilki") return k.id;
            var w = sim.world;
            var klan = sim.newClan(Race.TROLL, 0, w.h - 1);
            klan.name = "Wilki"; klan.cecha = null; klan.devotion = 0;
            return klan.id;
        }

        /// <summary>Samouczek: wilk wychodzi z lasu po tej stronie łąki (−1 — z lewej, 1 — z prawej). Zwraca wilka.</summary>
        public static Creature? przywolaj(Sim sim, int strona = -1)
        {
            var jest = wilk(sim);
            if (jest != null) return jest;
            var w = sim.world;
            double x = strona < 0 ? 4 : w.w - 5;
            var y = w.surface[(int)x] - 1;
            var c = sim.spawn(Race.TROLL, klanWilkow(sim), x, y);
            if (c == null) return null;
            c.straznik = true; c.wilk = true;
            c.hp = HP; c.hpMax = HP; c.hunger = 0; c.devotion = 0;
            c.face = strona < 0 ? 1 : -1;
            c.wilkStan = "idzie"; c.wilkOd = sim.tick; c.wilkOwca = null;
            c.zamiar = "wilk z lasu — idzie na stado";
            var st = Owce.stan(sim);
            st.wilkow++; st.wilkKoniec = null;
            sim.gdzie(x, y).log("Z lasu wyszedł wilk. Idzie na stado!", "krew", "wilk");
            return c;
        }

        static void stan(Sim sim, Creature c, string s) { c.wilkStan = s; c.wilkOd = sim.tick; }

        /// <summary>Kto z ludu teraz bije wilka (walczy z nim) — najbliższy.</summary>
        static Creature? napastnik(Sim sim, Creature c, double zasieg)
        {
            Creature? best = null; var bd = zasieg;
            foreach (var o in sim.creatures)
            {
                if (o.dead || rolaPostaci(o) == null || o.job != Job.FIGHT || sim.target.getOr(o.id, -1) != c.id) continue;
                var d = JS.Hypot(o.x - c.x, o.y - c.y);
                if (d < bd) { bd = d; best = o; }
            }
            return best;
        }

        /// <summary>Owca, na którą poluje: najbliższa żywa poza zagrodą, do której da się dojść po trawie.</summary>
        static Owca? ofiara(Sim sim, Creature c)
        {
            Owca? best = null; var bd = double.PositiveInfinity;
            foreach (var o in Owce.wszystkie(sim))
            {
                if (!Owce.zywa(o) || o.stan == "trzymana") continue;
                if (Owce.wZagrodzie(sim, o) && !Brama.stanBramy(sim).wolne) continue;
                var d = Math.Abs(o.x - c.x) + Math.Abs(o.y - c.y) * 2;
                if (d < bd && doLapy(sim, c, o)) { bd = d; best = o; }
            }
            return best;
        }

        /// <summary>Czy po trawie dojdzie od siebie do owcy (bez ściany wyższej niż stopień po drodze).</summary>
        static bool doLapy(Sim sim, Creature c, Owca o)
        {
            var kier = o.x > c.x ? 1 : -1;
            var dokad = Owce.zasieg(sim, c.x, c.y, kier, Math.Abs(Math.Floor(o.x) - Math.Floor(c.x)), 4);
            return Math.Abs(dokad - o.x) < 1.6;
        }

        /// <summary>Krok wilka (Straznicy.krokStraznika → tu).</summary>
        public static void krok(Sim sim, Creature c)
        {
            var w = sim.world;
            c.anim++;
            // spada (wykopano trawę spod łap)
            if (w.passable(Math.Floor(c.x), Math.Floor(c.y) + 1))
            {
                c.vy = Math.Min(0.6, c.vy + 0.035);
                c.y += c.vy;
                if (!w.passable(Math.Floor(c.x), Math.Floor(c.y) + 1)) { c.y = Math.Floor(c.y); c.vy = 0; }
                return;
            }
            c.vy = 0;
            var s = c.wilkStan ?? "idzie";
            // ranny — ucieka do lasu
            if (s != "ucieka" && c.hp < c.hpMax * UCIEKA_OD)
            {
                stan(sim, c, "ucieka");
                c.zamiar = "ranny wilk ucieka do lasu";
                c.atakOd = null;
                sim.gdzie(c.x, c.y).log("Ranny wilk podkulił ogon i ucieka do lasu.", "wiara", "wilk-ucieka");
                s = "ucieka";
            }
            if (s == "ucieka")
            {
                var kier = c.x < w.w / 2 ? -1 : 1;
                idz(sim, c, kier < 0 ? 1 : w.w - 2, V_UCIEKA, 4);
                if (c.x < 3.5 || c.x > w.w - 4.5) zniknij(sim, c, "uciekl");
                return;
            }
            // kto go bije — odgryza się (nawet znad owcy)
            var wrog = napastnik(sim, c, 5);
            if (wrog != null)
            {
                if (s != "walczy") { stan(sim, c, "walczy"); c.zamiar = "wilk szczerzy kły i kąsa"; }
                var d = JS.Hypot(wrog.x - c.x, wrog.y - c.y);
                c.face = wrog.x > c.x ? 1 : -1;
                var wZasiegu = d <= ZASIEG + (c.atakOd != null ? 0.5 : 0);
                if (!wZasiegu && c.atakOd == null) { idz(sim, c, wrog.x, V_GONI * 0.8, 4); return; }
                if ((c.ogluszonyAtakDo ?? -1) > sim.tick) { c.atakOd = null; return; }
                if (WalkaWzor.Zamach(sim, c, KLY, wZasiegu, ref c.ciosT)) ugryz(sim, c, wrog);
                return;
            }
            if (s == "walczy") { stan(sim, c, "idzie"); c.zamiar = "wilk z lasu — idzie na stado"; }
            if (s == "je")
            {
                var o = Owce.owca(sim, c.wilkOwca);
                if (o == null || o.stan != "martwa" || (o.mieso ?? 0) <= 0 || sim.tick - (c.wilkOd ?? 0) > JE_TIKOW) { c.wilkOwca = null; stan(sim, c, "idzie"); return; }
                c.face = o.x > c.x ? 1 : -1;
                if ((sim.tick - (c.wilkOd ?? 0)) % JE_CO == JE_CO - 1) { o.mieso = Math.Max(0, (o.mieso ?? 0) - 1); sim.spark(o.x, o.y + 0.6, "hit"); }
                return;
            }
            // poluje: najbliższa owca poza zagrodą (co pół sekundy wybiera na nowo)
            var cel = Owce.owca(sim, c.wilkOwca);
            if (cel == null || !Owce.zywa(cel) || sim.tick % 60 == c.id % 60) { cel = ofiara(sim, c); c.wilkOwca = cel?.id; }
            if (cel == null)
            {
                // nie ma po co iść — krąży przy zagrodzie i wyje
                var b = w.brama;
                var przy = b.x1 >= b.x0 ? b.x0 - 4 + JS.Sin(sim.tick * 0.004 + c.id) * 6 : w.w / 2;
                if (s != "wyje" && Math.Abs(c.x - przy) < 1 && sim.tick - (c.wilkOd ?? 0) > 900) { stan(sim, c, "wyje"); c.zamiar = "wilk wyje pod zagrodą"; }
                if (s == "wyje") { if (sim.tick - (c.wilkOd ?? 0) > 300) stan(sim, c, "idzie"); return; }
                idz(sim, c, przy, V_IDZIE, 4);
                return;
            }
            var dx = Math.Abs(cel.x - c.x);
            if (dx > SKRADA_OD) { if (s != "idzie") stan(sim, c, "idzie"); c.zamiar = "wilk idzie na stado"; idz(sim, c, cel.x, V_IDZIE, 4); return; }
            if (dx > GONI_OD && s != "goni") { if (s != "skrada") stan(sim, c, "skrada"); c.zamiar = "wilk skrada się do owcy"; idz(sim, c, cel.x, V_SKRADA, 4); return; }
            if (s != "goni") { stan(sim, c, "goni"); c.zamiar = "wilk goni owcę"; cel.beczy = sim.tick; }
            idz(sim, c, cel.x, V_GONI, 4);
            if (Math.Abs(cel.x - c.x) <= ZASIEG && Math.Abs(cel.y - c.y) < 1.5)
            {
                Owce.zagryziona(sim, cel);
                Owce.stan(sim).zagryzl++;
                c.wilkOwca = cel.id;
                stan(sim, c, "je");
                c.zamiar = "wilk je zagryzioną owcę";
            }
        }

        /// <summary>Krok po trawie w stronę `tx` (jak owca: stopień w górę, zeskok najwyżej o `skok`); false — ściana.</summary>
        static bool idz(Sim sim, Creature c, double tx, double v, double skok)
        {
            var dx = tx - c.x;
            if (Math.Abs(dx) < 0.1) return true;
            var kier = dx > 0 ? 1 : -1;
            c.face = kier;
            var nx = c.x + kier * Math.Min(v, Math.Abs(dx));
            double kol = Math.Floor(c.x), nkol = Math.Floor(nx + kier * 0.45);
            if (nkol != kol)
            {
                var r = Owce.rzad(sim, nkol, c.y, skok);
                // na skraju świata (las) — dalej po swoim rzędzie, w trawę nie zapada
                if (r == null && (nkol < 2 || nkol >= sim.world.w - 2)) r = Math.Floor(c.y);
                if (r == null) return false;
                if (Math.Floor(nx) != kol) c.y = r.Value;
            }
            c.x = Math.Max(1, Math.Min(sim.world.w - 2, nx));
            return true;
        }

        /// <summary>Ugryzienie: rana według wzoru, rycerz może się zasłonić tarczą, zrobić unik albo zablokować.</summary>
        static void ugryz(Sim sim, Creature c, Creature cel)
        {
            var kier = JS.Sign(c.x - cel.x);
            var o0 = WalkaWzor.O(WalkaWzor.Atak(sim, KLY, 1), WalkaWzor.Pancerz(cel));
            var rana = Walka.przyjmijCios(sim, cel, o0, new OpcjeCiosu { kier = JS.Tak(kier) ? kier : 1 });
            if (rana <= 0) return;
            cel.hp -= rana;
            oznaczCios(sim, cel, false);
            sim.spark(cel.x, cel.y - 0.5, "hit");
            if (cel.hp <= 0) sim.kill(cel, "zagryziony przez wilka", "wilk");
        }

        /// <summary>Wilk znika w lesie (uciekł) — bez trupa, bez krwi.</summary>
        static void zniknij(Sim sim, Creature c, string jak)
        {
            c.dead = true;
            sim.clans[c.clan].pop--;
            foreach (var o in sim.creatures) if (!o.dead && sim.target.getOr(o.id, -1) == c.id) { sim.target.delete(o.id); if (o.job == Job.FIGHT) o.jt = 0; }
            Owce.stan(sim).wilkKoniec = jak;
            sim.gdzie(c.x, c.y).log("Wilk zniknął w lesie. Stado może spać spokojnie.", "wiara", "wilk-w-lesie");
        }

        /// <summary>Wilk padł z ręki ludu (Sim.kill przez Straznicy.ranStraznika) — kronika łąki.</summary>
        public static void padl(Sim sim, Creature c)
        {
            Owce.stan(sim).wilkKoniec = "padl";
            sim.gdzie(c.x, c.y).log("Wilk padł. Stado jest bezpieczne.", "wiara", "wilk-padl");
        }

        /// <summary>Wołane co tik z Laka.tik: pilnuje, by po wilku nie zostali walczący z nikim.</summary>
        public static void tik(Sim sim)
        {
            if (sim.tick % 60 != 13) return;
            foreach (var c in sim.creatures)
            {
                if (c.dead || c.job != Job.FIGHT) continue;
                var cel = sim.creatureById(sim.target.getOr(c.id, -1));
                if (cel != null && cel.dead && cel.wilk == true) { sim.target.delete(c.id); c.jt = 0; c.zamiarDo = sim.tick; }
            }
        }
    }
}
