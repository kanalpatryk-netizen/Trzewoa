// Oprawa walki, etap 2 (docs/plan-oprawy-cerber.md): pasek bossa w Kręgu Trzecim (Cerber). Zamiast całego zdania —
//  - duży tytuł (imię bossa), obok mały wskaźnik fali („fala 4/4 · 2 cienie”);
//  - cel jedną linijką („Zetnij Cerberowi trzy głowy — zejdziecie niżej”) przez 5 s od początku walki, potem gaśnie,
//    a rząd się zwija;
//  - trzy paski głów w kolejności ścinania, każdy ze znakiem I / II / III — tym samym, który stoi nad głową na modelu
//    (Visual/Czytelnosc.cs); bieżąca głowa jaśnieje, pusta czeka na miecz i pulsuje czerwienią; pasek ściętej głowy
//    pęka (biały błysk, rysa) i gaśnie, jego połówki rozchodzą się wzdłuż rysy;
//  - pod paskiem mały dymek na pergaminie z instrukcją (najwyżej 2 linijki) — znika po 6 s albo po kliknięciu.
// Czasy z tików gry (5 s celu i 6 s dymku stoją w pauzie — gracz przeczyta je, gdy zamknie kartę). Bez alokacji w klatce:
// napisy stałe albo liczone raz na zmianę liczby.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using C = Trzewia.Visual.VisualConfig.Czytelne;
using SG = Trzewia.Nastawy.NastawyKrag;

namespace Trzewia.Visual
{
    public static class PasekBossa
    {

        const double TIKI_NA_S = 120;

        // stan walki: od kiedy (tik) trwa — cel i dymek liczą czas od niego
        static double bossId = double.NaN, tikStartu, ziarno = double.NaN;
        /// <summary>Gdzie ostatnio stał panel paska (ekran) — szerokość 0, gdy go nie ma. Etykiety go omijają.</summary>
        public static double PanelX, PanelY, PanelW, PanelH;

        /// <summary>
        /// Rysuje pasek Cerbera nad polem gry (zamiast dawnego zdania). `x`, `szer` — pas, w którego środku stoi;
        /// `y` — góra. Fałsz — nie ma czego rysować (wołający rysuje po staremu).
        /// </summary>
        public static bool Rysuj(IPlotno ctx, Sim sim, double x, double y, double szer, double nrFali, double ileFal, double zwykli, bool kona)
        {
            Creature? boss = null;
            foreach (var c in sim.creatures) if (c.boss == "demon" && (!c.dead || kona)) { boss = c; break; }
            if (boss == null) { PanelW = 0; return false; }
            // nowa walka (inny boss albo inna partia): czas walki od nowa
            if (boss.id != bossId || sim.seed != ziarno || sim.tick < tikStartu)
            {
                // początek walki z symulacji (faza „walka” pieczęci), nie z pierwszej narysowanej klatki — czas liczy się tak samo, czy ekran rysował od początku, czy dopiero teraz (wczytany zapis, film z kawałków)
                var p = sim.lud.pomnik;
                bossId = boss.id; ziarno = sim.seed;
                tikStartu = p != null && p.faza == "walka" && p.od <= sim.tick ? p.od : sim.tick;
            }
            var s = (sim.tick - tikStartu) / TIKI_NA_S * 1000;   // ms walki (czas gry)
            var teraz = Rdzen.Wydajnosc.Teraz();
            var roz = Math.Max(13, Math.Min(18, szer * 0.021));
            // decyzja użytkownika 22.11 („za dużo”): same paski życia głów
            samePaski(ctx, sim, boss, x, y, szer, roz, kona, teraz);
            return true;
        }

        /// <summary>
        /// Krąg ze zmianami (22.11): nad polem gry tylko trzy paski życia głów, w kolejności ścinania — bez tytułu, celu,
        /// znaków, imion i dymka. Bieżący pasek ma złotą krawędź, pusty (głowa czeka na miecz) pulsuje czerwienią, ścięty
        /// pęka jak dotąd.
        /// </summary>
        static void samePaski(IPlotno ctx, Sim sim, Creature boss, double x, double y, double szer, double roz, bool kona, double teraz)
        {
            var g = Walka.glowyCerbera(boss);
            var czeka = !kona && Walka.glowaCzeka(boss);
            var kol = SG.SCIECIE_GLOW.kolejnosc;
            double odstep = roz * 0.7, pw = Math.Min(szer * 0.16, roz * 9), ph = Math.Max(6, roz * 0.55);
            var razem = pw * 3 + odstep * 2;
            double x0 = x + szer / 2 - razem / 2, y0 = y + roz * 0.6;
            PanelX = x0 - 4; PanelY = y0 - 4; PanelW = razem + 8; PanelH = ph + 8;
            ctx.save();
            for (int k = 0; k < kol.Length && k < 3; k++)
            {
                var nr = (int)kol[k];
                var sciete = kona || k < g.odcietych;
                var biezaca = !kona && k == g.odcietych;
                var px = x0 + k * (pw + odstep);
                if (sciete)
                {
                    var u = 1.0;
                    if (boss.glowyOdciete != null)
                        foreach (var o in boss.glowyOdciete)
                            if ((int)o.nr == nr) { u = Math.Max(0, Math.Min(1, (sim.tick - o.tick) / TIKI_NA_S * 1000 / C.PekniecieMs)); break; }
                    peknietyPasek(ctx, px, y0, pw, ph, roz, u);
                    continue;
                }
                var f = biezaca ? Walka.pasekGlowy(boss, nr) : 1;
                var puls = biezaca ? Czytelnosc.Puls(teraz, czeka) : 0;
                ctx.fillStyle = Barwa.Rgba(20, 13, 10, 0.92); ctx.fillRect(px - 2, y0 - 2, pw + 4, ph + 4);
                ctx.fillStyle = Barwa.Rgba(40, 28, 22, 0.95); ctx.fillRect(px, y0, pw, ph);
                if (f > 0)
                {
                    ctx.fillStyle = biezaca ? Barwa.Rgba(200, 56, 38, 1) : Barwa.Rgba(140, 40, 30, 0.9);
                    ctx.fillRect(px, y0, pw * f, ph);
                    ctx.fillStyle = biezaca ? Barwa.Rgba(255, 150, 110, 0.45) : Barwa.Rgba(220, 110, 90, 0.25);
                    ctx.fillRect(px, y0, pw * f, Math.Max(1, ph * 0.22));
                    ctx.fillStyle = Barwa.Rgba(60, 8, 4, 0.45);
                    ctx.fillRect(px, y0 + ph * 0.7, pw * f, ph * 0.3);
                }
                ctx.lineWidth = biezaca ? 1.6 : 1;
                ctx.strokeStyle = biezaca && czeka ? Barwa.Rgba(255, 90 + 80 * puls, 60 + 40 * puls, 0.6 + 0.4 * puls)
                    : biezaca ? Barwa.Rgba(232, 186, 110, 0.9) : Barwa.Rgba(150, 120, 90, 0.5);
                ctx.strokeRect(px - 0.5, y0 - 0.5, pw + 1, ph + 1);
            }
            ctx.restore();
        }

        /// <summary>Rysa przez pasek (ułamki szerokości i wysokości), z góry na dół.</summary>
        static readonly double[] RYSA_X = { 0.46, 0.52, 0.47, 0.55, 0.5, 0.57 }, RYSA_Y = { -0.1, 0.22, 0.42, 0.62, 0.82, 1.1 };

        /// <summary>
        /// Pasek ściętej głowy: `u` 0…1 — przez pierwszą ćwierć biały błysk i rysa rośnie z góry na dół; potem połówki
        /// rozchodzą się wzdłuż rysy i gasną do `PoPeknieciuAlfa`.
        /// </summary>
        static void peknietyPasek(IPlotno ctx, double px, double py, double pw, double ph, double roz, double u)
        {
            double u1 = Math.Min(1, u / 0.25), u2 = Math.Max(0, (u - 0.25) / 0.75);
            var a = 1 - (1 - C.PoPeknieciuAlfa) * u2;
            var rozejscie = u2 * roz * 0.22;
            for (int strona = 0; strona < 2; strona++)
            {
                ctx.save();
                // połówka: od krawędzi paska do rysy
                ctx.beginPath();
                var brzeg = strona == 0 ? px - 2 : px + pw + 2;
                ctx.moveTo(brzeg, py + RYSA_Y[0] * ph);
                for (int i = 0; i < RYSA_X.Length; i++) ctx.lineTo(px + RYSA_X[i] * pw, py + RYSA_Y[i] * ph);
                ctx.lineTo(brzeg, py + RYSA_Y[RYSA_Y.Length - 1] * ph);
                ctx.closePath();
                var dx = (strona == 0 ? -1 : 1) * rozejscie;
                var dy = (strona == 0 ? 1 : -1) * rozejscie * 0.3;
                ctx.translate(dx, dy);
                ctx.clip();
                ctx.globalAlpha = a;
                ctx.fillStyle = Barwa.Rgba(74, 16, 10, 1); ctx.fillRect(px, py, pw, ph);
                ctx.fillStyle = Barwa.Rgba(40, 8, 6, 0.6); ctx.fillRect(px, py + ph * 0.6, pw, ph * 0.4);
                if (u1 < 1)
                {
                    ctx.fillStyle = Barwa.Rgba(255, 236, 210, 0.85 * (1 - u1));
                    ctx.fillRect(px, py, pw, ph);
                }
                ctx.lineWidth = 1;
                ctx.strokeStyle = Barwa.Rgba(150, 70, 50, 0.7);
                ctx.strokeRect(px - 0.5, py - 0.5, pw + 1, ph + 1);
                ctx.restore();
            }
            // rysa: jasna w błysku, potem ciemna szczelina
            var ile = 1 + (int)Math.Floor(u1 * (RYSA_X.Length - 1) + 1e-9);
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.strokeStyle = u1 < 1 ? Barwa.Rgba(255, 240, 210, 1) : Barwa.Rgba(10, 4, 2, 0.9 * a);
            ctx.lineWidth = Math.Max(1.2, roz * 0.1) + (u1 < 1 ? 0 : rozejscie);
            ctx.beginPath();
            ctx.moveTo(px + RYSA_X[0] * pw, py + RYSA_Y[0] * ph);
            for (int i = 1; i < Math.Min(ile, RYSA_X.Length); i++) ctx.lineTo(px + RYSA_X[i] * pw, py + RYSA_Y[i] * ph);
            ctx.stroke();
            ctx.restore();
        }

    }
}
