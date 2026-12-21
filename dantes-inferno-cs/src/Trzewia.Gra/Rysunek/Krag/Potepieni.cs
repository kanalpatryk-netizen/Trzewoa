// Port: krag-3-beta/src/render/potepieni.ts — POTĘPIENI ŻARŁOCY, tłum, który zalega cały krąg (tej samej wysokości
// co nasza szóstka, każdy z własną czynnością i rytmem):
//  - leży twarzą w błocie i drga, klęczy i wyje w deszcz jak pies, żre błoto garściami, grzebie w nim palcami,
//  - błąka się powoli po kręgu, dwóch szarpie się o resztki.
// Gdzie: cały taras trzeciego kręgu (powierzchnia), a pod nim w trzewiach — w jaskiniach, ruinach, w sali i przy
// pieczęci na dnie (Krąg ze zmianami, 6.12 — użytkownik: „usuń potępionych z każdego miejsca oprócz samego tarasu”:
// tylko na tarasie). Czysto rysunek — nie wchodzą w drogę symulacji. Postacie przy szóstce, Cerberze i szybach są
// pomijane; przy świeżym zabójstwie Cerbera leżą szczątki (Zabijanie.rysujSzczatki).
// W TS każdy potępiony to stworzenie z makeCreature tylko po to, by mieć położenie, zwrot i numer — tu lekka klasa.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Rysunek
{
    public static class Potepieni
    {
        static double los(double n) => Pieklo.los(n);
        static double SURFACE_Y => World.SURFACE_Y;

        enum Typ { lezy, wyje, zre, grzebie, blaka, szarpie }

        sealed class Potepiony
        {
            public Typ typ;
            /// <summary>numer (rytm pozy) i zwrot</summary>
            public double id, face;
            /// <summary>gdzie stoi (x — środek stopy), rząd podłogi (y — kafel, na którym stoi), granice błąkania, tempo</summary>
            public double x, y, xa, xb, v;
            /// <summary>na powierzchni (grunt z grzbietu) czy w trzewiach (podłoga jaskini)</summary>
            public bool gora;
            /// <summary>(17.12) głębia na tarasie w trzech wymiarach (−1 — taras płaski, jak dawniej)</summary>
            public double g = -1;
        }

        sealed class Tlum { public readonly List<Potepiony> lista = new List<Potepiony>(); public double nr; }
        static readonly ConditionalWeakTable<Sim, Tlum> tlumy = new ConditionalWeakTable<Sim, Tlum>();

        static Typ typLosowy(double r, bool gora)
        {
            if (gora) return r < 0.42 ? Typ.lezy : r < 0.56 ? Typ.wyje : r < 0.7 ? Typ.zre : r < 0.8 ? Typ.grzebie : r < 0.94 ? Typ.blaka : Typ.szarpie;
            return r < 0.5 ? Typ.lezy : r < 0.62 ? Typ.wyje : r < 0.75 ? Typ.zre : r < 0.85 ? Typ.grzebie : Typ.blaka;
        }

        static Potepiony nowy(Tlum t, Typ typ, double x, double y, bool gora, double xa, double xb, double ziarno) => new Potepiony
        {
            typ = typ, id = 100000 + t.nr++, face = los(ziarno * 3) < 0.5 ? 1 : -1,
            x = x, y = y, xa = xa, xb = xb, v = (0.25 + los(ziarno * 5) * 0.35) * (los(ziarno * 7) < 0.5 ? 1 : -1), gora = gora,
        };

        /// <summary>
        /// (17.12, prośba użytkownika: „potępieni mają być głównie obok tej jaskini, po prawej nie ma być prawie nikogo”)
        /// Tłum na tarasie w trzech wymiarach: gęsto wokół wylotu jaskini Cerbera (w głąb, przy ścianie), rzadko dalej
        /// w lewo, za liną w prawo — prawie nikt. Od najdalszych (rysują się pierwsze).
        /// </summary>
        static Tlum zbudujTaras(Sim sim)
        {
            var w = sim.world;
            var t = new Tlum();
            double jx = TarasKregu.jaskiniaX(sim), lina = TarasKregu.wyjscieX(sim), G = TarasKregu.GLEB;
            void dodaj(double x, double g, double ziarno)
            {
                if (x < 3 || x > w.w - 12) return;
                // wylot jaskini zostaje wolny (stamtąd wychodzi Cerber), przy linie też nikt nie leży
                if (Math.Abs(x - jx) < TarasKregu.SZER_JASKINI * 0.6 && g > G - 2.6) g = G - 2.6 - los(ziarno * 41) * 1.5;
                if (Math.Abs(x - lina) < 3 && g < 3) return;
                var typ = typLosowy(los(ziarno * 29 + 1), true);
                // (20.12) nad otworami szybów (światło, lina) nikt nie leży ani nie przechodzi (błąkający się chodzi ±2 kafle)
                foreach (var o in TarasKregu.otwory(sim))
                    if (x > o.x0 - (typ == Typ.blaka ? 2.6 : 1.4) && x < o.x1 + (typ == Typ.blaka ? 2.6 : 1.4) && g < o.g1 + 0.9) return;
                var p = nowy(t, typ, x, SURFACE_Y - 1, true, x - 2, x + 2, ziarno); p.g = g;
                t.lista.Add(p);
                if (typ == Typ.szarpie)
                {
                    var q = nowy(t, Typ.szarpie, x + 0.9, SURFACE_Y - 1, true, x, x, ziarno + 999); q.g = g;
                    p.face = 1; q.face = -1;
                    t.lista.Add(q);
                }
            }
            // przy jaskini: gęsty tłum, im bliżej wylotu, tym głębiej (przy ścianie)
            for (int i = 0; i < 95; i++)
            {
                // rozkład prawie normalny wokół wylotu (suma trzech losów)
                var r = (los(i * 13 + 1) + los(i * 17 + 2) + los(i * 19 + 3)) / 3 - 0.5;
                var x = jx + r * 52;
                var blisko = Math.Exp(-Math.Pow((x - jx) / 12, 2));
                var g = G * (0.12 + 0.86 * (blisko * 0.55 + los(i * 23 + 5) * (1 - blisko * 0.55)));
                if (x > lina - 4) continue;
                dodaj(x, Math.Min(G - 0.6, g), i);
            }
            // dalej w lewo i między jaskinią a liną: rzadko
            for (int i = 0; i < 26; i++)
            {
                var x = 4 + los(i * 31 + 7) * (lina - 10);
                if (Math.Abs(x - jx) < 14) continue;
                dodaj(x, G * (0.1 + 0.85 * los(i * 37 + 9)), 500 + i);
            }
            // za liną w prawo: pojedynczy
            for (int i = 0; i < 3; i++) dodaj(lina + 6 + los(i * 43 + 11) * (w.w - 20 - lina - 6), G * (0.3 + 0.6 * los(i * 47 + 13)), 900 + i);
            t.lista.Sort((a, b) => b.g.CompareTo(a.g));
            return t;
        }

        /// <summary>Rozmieszcza tłum raz na górę: taras (gęsto) i dno pustek pod ziemią, które były od początku.</summary>
        static Tlum zbuduj(Sim sim)
        {
            var w = sim.world;
            if (RysTaras.jest(sim)) return zbudujTaras(sim);
            var t = new Tlum();
            var k = Katedra.ukladKatedry(w); var b = Konwoj.bloczekWiadra(w); var plac = Konwoj.placKonwoju(w);
            // taras kręgu
            int i = 0;
            for (double x = 4.5; x < w.w - 11; x += 1.15 + los(i * 13) * 0.5, i++)
            {
                if (k != null && x > k.cx - 10 && x < k.cx + 8) continue;
                if (b != null && Math.Abs(x - b.Value.x) < 3.5) continue;
                if (plac != null && x > plac.Value.x0 - 1.5 && x < plac.Value.x1 + 1.5) continue;
                if (los(i * 17 + 3) < 0.12) continue;
                var typ = typLosowy(los(i * 29 + 1), true);
                var p = nowy(t, typ, x, SURFACE_Y - 1, true, x - 3, x + 3, i);
                t.lista.Add(p);
                if (typ == Typ.szarpie)
                {
                    // drugi do szarpaniny — twarzą w twarz
                    var q = nowy(t, Typ.szarpie, x + 0.9, SURFACE_Y - 1, true, x, x, i + 999);
                    p.face = 1; q.face = -1;
                    t.lista.Add(q); x += 1;
                }
            }
            // trzewia: dno pustek, które były od początku
            var sala = w.salaOltarza;
            double n = 0;
            // (Krąg, ZmianyKregu — użytkownik 22.11: „ludzie obok pomnika Cerbera oraz w jego krypcie — do usunięcia
            // natychmiast”): nikogo w lochu z kryptą, na przedprożu ani w komorze pomnika
            var pom = Pomnik.miejscePomnika(sim);
            bool przyPomniku(double x, double y) => (w.wLochu(x, y, 2) || w.wPrzedprozu(x, y) || (Math.Abs(x - pom.x) < 16 && y > pom.y - 16 && y < pom.y + 4));
            for (var y = SURFACE_Y + 3; y < w.h - 3; y++)
            {
                double ostatni = -9;
                for (double x = 3; x < w.w - 12; x++)
                {
                    if (!w.passable(x, y) || w.passable(x, y + 1) || !w.passable(x, y - 1)) continue;
                    if (x - ostatni < 3) continue;
                    if (przyPomniku(x, y)) continue;
                    var r = los(x * 7919 + y * 104729);
                    // w sali mniej (tam mieszka szóstka) — i nie przy ołtarzu ani pod szybami
                    var wSali = sala.x1 >= 0 && x >= sala.x0 && x <= sala.x1 && y >= sala.y0 - 2 && y <= sala.y1 + 2;
                    if (wSali && (Math.Abs(x - w.oltarz.x) < 6 || Math.Abs(x - w.szybWiadraX) < 3 || r > 0.25)) continue;
                    if (!wSali && r > 0.42) continue;
                    ostatni = x;
                    var typ = typLosowy(los(x * 31 + y * 7), false);
                    // granice błąkania: dopóki jest podłoga i wolne powietrze
                    double xa = x, xb = x;
                    while (xa > 2 && w.passable(xa - 1, y) && !w.passable(xa - 1, y + 1) && x - xa < 6) xa--;
                    while (xb < w.w - 3 && w.passable(xb + 1, y) && !w.passable(xb + 1, y + 1) && xb - x < 6) xb++;
                    t.lista.Add(nowy(t, typ, x + 0.5, y, false, xa + 0.5, xb + 0.5, n++));
                }
            }
            return t;
        }

        static double ostatniCzas = 0;
        static readonly List<Creature> lud = new List<Creature>();

        /// <summary>
        /// Rysuje potępionych w kadrze — przed mrokiem (w trzewiach widać tylko tych w świetle; taras nie jest w mroku).
        /// Pomija tych, na których miejscu stanęło coś innego (wykopano im podłogę, zasypano, stoi tam nasza szóstka).
        /// </summary>
        public static void rysujPotepionych(IPlotno ctx, Sim sim, Camera cam, double czas)
        {
            if (!KragSwiat.WIDOK_tlum) return;
            if (!tlumy.TryGetValue(sim, out var t)) { t = zbuduj(sim); tlumy.Add(sim, t); }
            var z = cam.zoom; var w = sim.world;
            var h = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
            var dt = Math.Min(0.1, Math.Max(0, (czas - ostatniCzas) / 1000));
            ostatniCzas = czas;
            var ruch = Nastroj.wolnoRuszac();
            var tik = KragSwiat.WIDOK_tik ?? sim.tick;
            // (6.12) przy zapasach Cerber na tarasie ma stan (także we wstępie — 20.12: siedzi wtedy w jaskini), a jest większy
            var cer = Krag.cerberNaPowierzchni(sim, KragSwiat.WIDOK_tik);
            var zabicia = Krag.zabiciaCerbera(sim, KragSwiat.WIDOK_tik);
            var obokCerbera = 2.6 * (Zapasy.Aktywne(sim) ? Zapasy.SKALA_CERBERA : 1);
            zabicia.RemoveAll(q => !(tik < q.@do));
            lud.Clear();
            foreach (var c in sim.creatures) if (!c.dead && c.race == Race.GOBLIN) lud.Add(c);
            double xL = cam.toWorldX(0) - 2, xP = cam.toWorldX(cam.vw) + 2, yG = cam.toWorldY(0) - 3, yD = cam.toWorldY(cam.vh) + 2;
            // (Krąg ze zmianami, 6.12 — użytkownik: „usuń potępionych z każdego miejsca oprócz samego tarasu”): w trzewiach
            // (jaskinie, ruiny, sala, krypta) nikogo — tłum leży tylko na tarasie kręgu
            var tylkoTaras = true;
            ctx.save();
            foreach (var p in t.lista)
            {
                if (tylkoTaras && !p.gora) continue;
                // (20.12) zabity na rozkaz — już go nie ma; ten, po którego ktoś idzie, czeka w miejscu, gdzie go wskazano
                if (p.g >= 0 && TarasKregu.zabity(sim, p.id)) continue;
                var cel = p.g >= 0 ? TarasKregu.celZabicia(sim, p.id) : null;
                if (cel is { } cl) { p.x = cl.x; p.g = cl.g; }
                // błąkający się: krok w tę i z powrotem
                else if (p.typ == Typ.blaka && ruch)
                {
                    p.x += p.v * dt;
                    if (p.x < p.xa) { p.x = p.xa; p.v = Math.Abs(p.v); }
                    if (p.x > p.xb) { p.x = p.xb; p.v = -Math.Abs(p.v); }
                    p.face = p.v > 0 ? 1 : -1;
                }
                var trzyD = p.g >= 0;
                if (p.x < xL || p.x > xP || (!trzyD && (p.y < yG || p.y > yD))) continue;
                var yStopy = trzyD ? RysTaras.stopa(sim, p.x, p.g) : p.gora ? RysTeren.stopa(sim, p.x) : p.y + 1;
                if (!p.gora && (!w.passable(Math.Floor(p.x), p.y) || w.passable(Math.Floor(p.x), p.y + 1))) continue;
                if (trzyD)
                {
                    // (17.12) w głąb: przy Cerberze (w kole wokół cielska) i tam, gdzie stoi ktoś z ludu, nikt nie leży
                    if (cer.jest && cer.faza != "jaskinia" && Math.Abs(p.x - cer.x) < obokCerbera * TarasKregu.skala(cer.g) && Math.Abs(p.g - cer.g) < 2.2) continue;
                }
                else if (p.gora && cer.jest && Math.Abs(p.x - cer.x) < obokCerbera) continue;
                var zajety = false;
                if (cel == null) foreach (var c in lud)
                    if (trzyD ? (c.gl is double cg && Math.Abs(c.x - p.x) < 0.8 && Math.Abs(cg - p.g) < 0.9) : (Math.Abs(c.x - p.x) < 0.8 && Math.Abs(c.y - p.y) < 1.5)) { zajety = true; break; }
                if (zajety) continue;
                // przy świeżym zabójstwie Cerbera — tu leżą szczątki, nie żywy (cień odrodzi się, gdy szczątki znikną)
                if (p.gora)
                {
                    var szczatki = false;
                    foreach (var q in zabicia) if (Math.Abs(q.x - p.x) < 1.9 && (!trzyD || Math.Abs(q.g - p.g) < 1.5)) { szczatki = true; break; }
                    if (szczatki) continue;
                }
                double sx = cam.toScreenX(p.x), sy = cam.toScreenY(yStopy);
                var tt = czas / 1000 + p.id * 0.37;
                var poza = pozaTlumu(p.typ, tt, p.id);
                var lezy = Math.Abs(poza.tulow) > 1.1;
                ctx.save();
                // (teren tarasu) w grzęzawisku tonie po kolana: pod lustrem nic nie widać
                var lustro = p.gora && (!trzyD || p.g < TarasKregu.PAS_TERENU) ? RysTeren.lustroNaEkranie(sim, cam, p.x, czas) : null;
                var hp = trzyD ? h * TarasKregu.skala(p.g) : h;
                if (lustro is double yl) { ctx.beginPath(); ctx.rect(sx - hp * 2, sy - hp * 3, hp * 4, yl - (sy - hp * 3)); ctx.clip(); }
                // (oprawa, etap 7c: biodro tak wysoko, by stopy i kolana stały na ziemi — nie wisiały nad nią)
                ctx.translate(sx, sy - hp * (lezy ? 0.08 : Ludzik.punkty(1, poza).Dno));
                ctx.scale(p.face, 1);
                Ludzik.rysujLudzikaDuszkiem(ctx, hp, poza);
                ctx.restore();
                // błoto oblepia stopy (na tarasie — kałuża)
                ctx.fillStyle = p.gora ? "rgba(44,42,30,0.85)" : "rgba(40,36,28,0.6)";
                ctx.beginPath(); ctx.ellipse(sx, lustro ?? sy, hp * (lezy ? 0.6 : 0.3), hp * 0.05, 0, 0, Math.PI * 2); ctx.fill();
            }
            // szczątki ofiar Cerbera i kałuże krwi
            foreach (var q in zabicia)
            {
                if (tik < q.od + (q.zabite - q.od) * 2.25 || q.x < xL || q.x > xP) continue;
                var a = Math.Min(1, (q.@do - tik) / 1500);
                ctx.save();
                var trzyD = RysTaras.jest(sim);
                ctx.translate(cam.toScreenX(q.x), cam.toScreenY(trzyD ? RysTaras.stopa(sim, q.x, q.g) : RysTeren.stopa(sim, q.x)));
                ctx.scale(q.zwrot, 1);
                Zabijanie.rysujSzczatki(ctx, trzyD ? h * TarasKregu.skala(q.g) : h, q.wariant, a, czas / 1000, q.k);
                ctx.restore();
            }
            ctx.restore();
        }

        /// <summary>
        /// (20.12, rozkazy kliknięciem w cel) Żywy potępiony z tłumu na tarasie pod punktem świata (wx, wy): numer i miejsce
        /// (x, głębia) — albo null. Z kilku pod palcem — najbliższy środka sylwetki.
        /// </summary>
        public static (double id, double x, double g)? pod(Sim sim, Camera cam, double wx, double wy)
        {
            if (!RysTaras.jest(sim) || !KragSwiat.WIDOK_tlum) return null;
            if (!tlumy.TryGetValue(sim, out var t)) { t = zbuduj(sim); tlumy.Add(sim, t); }
            var h = Math.Max(16, cam.zoom * 1.9 * ustawienia.wielkoscSylwetek) / cam.zoom;
            var cer = Krag.cerberNaPowierzchni(sim, null);
            var obokCerbera = 2.6 * (Zapasy.Aktywne(sim) ? Zapasy.SKALA_CERBERA : 1);
            (double id, double x, double g)? best = null; var bd = double.PositiveInfinity;
            foreach (var p in t.lista)
            {
                if (!p.gora || p.g < 0 || TarasKregu.zabity(sim, p.id)) continue;
                if (cer.jest && cer.faza != "jaskinia" && Math.Abs(p.x - cer.x) < obokCerbera * TarasKregu.skala(cer.g) && Math.Abs(p.g - cer.g) < 2.2) continue;
                var hp = h * TarasKregu.skala(p.g);
                var ys = RysTaras.stopa(sim, p.x, p.g);
                double dx = Math.Abs(wx - p.x), dy = ys - wy;
                if (dx > hp * 0.45 + 0.2 || dy < -0.35 || dy > hp * 1.05) continue;
                var d = Math.Sqrt(dx * dx + Math.Pow(dy - hp * 0.5, 2));
                if (d < bd) { bd = d; best = (p.id, p.x, p.g); }
            }
            return best;
        }

        /// <summary>Poza żarłoka z tłumu według jego czynności.</summary>
        static PozaLudzika pozaTlumu(Typ typ, double t, double z)
        {
            switch (typ)
            {
                case Typ.lezy: return Ludzik.pozaLezy(t, z);
                case Typ.wyje: return Ludzik.pozaWyje(t, z);
                case Typ.zre: return Ludzik.pozaZre(t, z);
                case Typ.grzebie: return Ludzik.pozaCzolga(t * 0.35, 0.6, z);
                case Typ.blaka: return Ludzik.pozaIdzie(t, z);
                default: return Ludzik.pozaSzarpie(t, z);
            }
        }
    }
}
