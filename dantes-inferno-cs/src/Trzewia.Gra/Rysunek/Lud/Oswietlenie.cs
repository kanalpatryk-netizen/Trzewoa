// Port: alpha-1/src/render/lud/oswietlenie.ts
using System;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyMrok;
using JS = Trzewia.Js.Js;

namespace Trzewia.Rysunek.Lud
{
    /// <summary>
    /// Światło otoczenia na postaci ludu: skąd pada najbliższe cudze światło — świece i dzień nad ołtarzem,
    /// lampa siedziby, ogień kuźni, świeca warsztatu, obóz, lampka sąsiada. Od tej strony sylwetka dostaje
    /// ciepłą krawędź, więc postać stoi w tym samym świetle co skała wokół.
    /// Własna lampka się nie liczy — świeci z miejsca postaci, z każdej strony po równo.
    /// </summary>
    public sealed class SwiatloOtoczenia
    {
        /// <summary>kierunek do światła na ekranie (jednostkowy, y w dół)</summary>
        public double x, y;
        /// <summary>0..1</summary>
        public double sila;
        public double[] barwa = { 255, 204, 136 };
    }

    public static class Oswietlenie
    {
        static readonly double[] SWIECA = { 255, 204, 136 }, OGIEN = { 255, 150, 72 }, DZIEN = { 255, 234, 190 };

        static SwiatloOtoczenia? biezace;

        /// <summary>8.12: rysuje się właśnie mapa (Figury.rysujStworzenia), nie portret w interfejsie — pochodnie migoczą.</summary>
        public static bool NaMapie;

        /// <summary>Światło postaci rysowanej właśnie na mapie; null — portret w interfejsie (bez światła otoczenia).</summary>
        public static void ustawSwiatlo(SwiatloOtoczenia? s) { biezace = s; }
        public static SwiatloOtoczenia? swiatloOtoczenia() => biezace;

        /// <summary>
        /// Suma świateł w zasięgu, ważona spadkiem (1 − d/R)²: kierunek i barwa. `wys` — wysokość sylwetki w kaflach
        /// (światło liczymy do piersi, nie do stóp). Bez światła w pobliżu — null.
        /// </summary>
        public static SwiatloOtoczenia? swiatloDla(Sim sim, Creature c, double wys)
        {
            var S = MROK.swiatlo; var w = sim.world;
            double cx = c.x, cy = c.y + 1 - wys * 0.55;
            double vx = 0, vy = 0, r = 0, g = 0, b = 0, waga = 0;
            void dodaj(double x, double y, double R, double[] barwa, double moc = 1)
            {
                double dx = x - cx, dy = y - cy, d = JS.Hypot(dx, dy);
                if (d >= R || d < 0.35) return;
                var f = (1 - d / R) * (1 - d / R) * moc;
                vx += (dx / d) * f; vy += (dy / d) * f;
                r += barwa[0] * f; g += barwa[1] * f; b += barwa[2] * f; waga += f;
            }
            // 8.12 (Ciemnosc.TylkoPochodnie): z dawnych świateł zostaje dzień nad ołtarzem i pochodnie sąsiadów
            var tylko = Ciemnosc.TylkoPochodnie;
            // lampa siedziby wisi nad gniazdem, nie leży na podłodze
            if (!tylko) foreach (var k in sim.clans) if (!k.dead && k.pop > 0) dodaj(k.hx + 0.5, k.hy - 2, S.siedziba * 0.8, SWIECA, 0.8);
            if (w.salaOltarza.x1 >= 0) dodaj(w.oltarz.x + 0.5, w.oltarz.y - 0.6, S.oltarz * 1.6, DZIEN, 1.1);
            if (!tylko) foreach (var p in sim.pomieszczenia)
            {
                if (!p.gotowe || !S.pomieszczenia.TryGetValue(p.rodzaj, out var z) || !JS.Tak(z)) continue;
                var ogien = p.rodzaj == "kuznia";
                dodaj(p.x + p.w / 2, p.y + p.h * 0.6, Math.Max(p.w, p.h) / 2 + z, ogien ? OGIEN : SWIECA, ogien ? 1.2 : p.rodzaj == "sypialnia" ? 0.4 : 0.8);
            }
            if (!tylko) foreach (var o in sim.lud.obozy) dodaj(o.x + 0.5, o.y + 0.5, S.oboz, SWIECA, 0.8);
            // lampka sąsiada (robotnicy noszą oliwne lampki) — słabsza, za to blisko; 8.12: pochodnia sąsiada, każdego
            // (gdy oprawa zbiera źródła tej klatki, pochodnie są na jej liście — niżej)
            var ileZ = Visual.SwiatloOprawy.Ile;
            if (!(tylko && ileZ > 0)) foreach (var o in sim.creatures)
            {
                var rolaO = ReferenceEquals(o, c) || o.dead ? null : Symulacja.Lud.rolaPostaci(o);
                if (rolaO == null || (!tylko && rolaO != "robotnik")) continue;
                if (Math.Abs(o.x - cx) > 4 || Math.Abs(o.y - c.y) > 4) continue;
                // (kopanie ziemi: pochodnia grabarza wisi na ścianie — świeci ona, nie on)
                dodaj(o.x, o.y + 1 - wys * 0.5, (tylko ? Ciemnosc.Pochodnia : 3.6) * (rolaO == "robotnik" ? RysKopanie.lampa(o) : 1), tylko ? OGIEN : SWIECA, 0.55);
            }
            if (tylko && ileZ == 0) foreach (var (px, py, moc, _) in RysKopanie.pochodnie(sim))
                if (Math.Abs(px - cx) <= 4 && Math.Abs(py - c.y) <= 4) dodaj(px, py, Ciemnosc.Pochodnia * (0.6 + 0.45 * moc), OGIEN, 0.55);
            // oprawa walki (etap 1): ogień lochu, piec (komora bossa), aura modlących się i żar bossa — ze wspólnej listy
            // źródeł tej klatki (Visual/SwiatloOprawy.cs); bez oprawy lista jest pusta i nic się nie zmienia
            for (int i = 0; i < ileZ; i++)
            {
                ref readonly var z = ref Visual.SwiatloOprawy.Zrodlo(i);
                if (z.rodzaj == Visual.RodzajSwiatla.Lampa) continue;
                // własna pochodnia się nie liczy (jak dawna lampka) — świeci z miejsca postaci
                if (tylko && Math.Abs(z.x - (c.x + 0.5)) < 0.05 && Math.Abs(z.y - (c.y + 0.1)) < 0.05) continue;
                // własna aura modlącego się się nie liczy (jak własna lampka) — świeci z jego miejsca
                if (z.rodzaj == Visual.RodzajSwiatla.Aura && Math.Abs(z.x - (c.x + 0.5)) < 0.05 && Math.Abs(z.y - (c.y + 0.2)) < 0.05) continue;
                var barwa = z.rodzaj == Visual.RodzajSwiatla.Piec ? Visual.VisualConfig.Swiatla.BarwaPieca
                    : z.rodzaj == Visual.RodzajSwiatla.Aura ? Visual.VisualConfig.Swiatla.BarwaAury : Visual.VisualConfig.Swiatla.BarwaOgnia;
                dodaj(z.x, z.y, z.r * Visual.VisualConfig.Swiatla.KrawedzZasieg, barwa, z.sila * Visual.VisualConfig.Swiatla.KrawedzMoc);
            }
            var dl = JS.Hypot(vx, vy);
            if (waga < 0.04 || dl < 0.03) return null;
            var sila = Math.Min(1, dl * 1.5);
            // światło spod nóg wyglądałoby jak żarząca się podłoga — co najwyżej z boku, raczej z góry
            vx /= dl; vy /= dl;
            if (vy > -0.3) { vy = -0.3; dl = JS.Hypot(vx, vy); vx /= dl; vy /= dl; }
            return new SwiatloOtoczenia { x = vx, y = vy, sila = sila, barwa = new[] { r / waga, g / waga, b / waga } };
        }
    }
}
