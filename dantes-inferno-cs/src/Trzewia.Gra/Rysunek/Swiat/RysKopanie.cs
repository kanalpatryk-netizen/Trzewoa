// Kopanie ziemi na płycie świata (KopanieZiemi, tylko w Kręgu ze zmianami): kupki urobku pod przodkiem, dół na urobek
// z warstwą wysypanej ziemi i wałem przy wejściu, pochodnie grabarzy w żelaznych uchwytach na ścianach (uchwyt
// i drzewce — pod mrokiem, płomień — nad nim), ziemia sypiąca się z kosza do dołu, i światło pochodni dla mroku, ryciny
// i krawędzi postaci. Grabarz, którego pochodnia tkwi w uchwycie na ścianie, nie niesie własnego światła — świeci mu ona.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class RysKopanie
    {
        const string TUSZ = "rgba(20,12,8,0.92)";

        static double los(double n)
        {
            int h = unchecked((Js.Js.ToInt32(n) ^ (int)0x9e3779b9) * (int)0x85ebca6b);
            h = unchecked((h ^ (int)((uint)h >> 13)) * (int)0xc2b2ae35);
            return (uint)(h ^ (int)((uint)h >> 16)) / 4294967296.0;
        }

        /// <summary>Pochodnie na ścianach z ich mocą (0..1): zostawiona dopala się i słabnie. Tylko widziane kafle.</summary>
        public static IEnumerable<(double x, double y, double moc, double id)> pochodnie(Sim sim)
        {
            // (21.12) pochodnie na słupach zbudowanych schodów — palą się zawsze (id ujemne)
            foreach (var (x, y, strona, id) in BudowaSchodow.pochodnieSchodow(sim))
            {
                if (!RysLoch.widziany(sim, Math.Floor(x), Math.Floor(y))) continue;
                var (gx, gy) = glowicaNaSlupie(x, y, strona);
                yield return (gx, gy - 0.1, 1, id);
            }
            var st = sim.lud.kopanie;
            if (st == null) yield break;
            foreach (var p in st.pochodnie)
            {
                if (!RysLoch.widziany(sim, p.x, p.y) || wDloni(sim, p)) continue;
                var (gx, gy) = glowica(p);
                yield return (gx, gy - 0.1, moc(sim, p), p.id);
            }
        }

        /// <summary>
        /// (20.12) Gdzie w głębi wisi pochodnia: na bocznej ścianie — tam, gdzie stał grabarz, na skale za plecami — na tylnej
        /// ścianie (ChodWGlab.glebia).
        /// </summary>
        public static double glebiaPochodni(PochodniaScienna p) => ChodWGlab.glebia(p);
        public static double glebiaPochodni(Sim sim, double id)
        {
            if (id < 0) return Glebia.LINA;      // pochodnia na słupie schodów — przy przekroju, jak schody
            var st = sim.lud.kopanie;
            if (st != null) foreach (var p in st.pochodnie) if (p.id == id) return glebiaPochodni(p);
            return Glebia.POCHODNIA;
        }

        /// <summary>Moc pochodni (0.15..1): pod koniec palenia (3 minuty od zapalenia) słabnie, potem gaśnie.</summary>
        static double moc(Sim sim, PochodniaScienna p) => Math.Max(0.15, KopanieZiemi.moc(sim, p));

        /// <summary>Światło grabarza (mnożnik promienia): jego pochodnia tkwi na ścianie — sam nie świeci, tylko ledwo widać, gdzie stoi.</summary>
        public static double lampa(Creature c) => c.pochodnia != null && c.kopFaza != "zdejmuje" ? 0.3 : 1;

        /// <summary>Pochodnię właśnie zdejmuje ze ściany jej grabarz — jest już w jego dłoni (animacja), nie w uchwycie.</summary>
        static bool wDloni(Sim sim, PochodniaScienna p)
        {
            var c = sim.creatureById(p.kto);
            return c != null && !c.dead && c.pochodnia == p.id && c.kopFaza == "zdejmuje";
        }

        /// <summary>Kupki urobku, dół z wysypaną ziemią i wał, uchwyty i drzewca pochodni — pod mrokiem.</summary>
        public static void rysujPod(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var st = sim.lud.kopanie;
            var z = cam.zoom;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            foreach (var d in KopanieZiemi.doly(sim))
            {
                if (!d.gotowe || !widac(cam, d.x - 1, d.y, d.w + 2, d.h + 1) || !RysLoch.widziany(sim, d.x, d.y)) continue;
                rysujDol(ctx, sim, cam, d);
            }
            if (st != null)
            {
                // (20.12) kupki leżą w różnych miejscach w głębi (Glebia.kupki) — od najdalszych
                foreach (var k in st.kupki.OrderByDescending(k => Glebia.kupki(k.x, k.y)))
                {
                    if (!widac(cam, k.x, k.y, 1, 1) || !RysLoch.widziany(sim, k.x, k.y)) continue;
                    Glebia3D.wGlebi(ctx, sim, cam, Glebia.kupki(k.x, k.y), k.y + 1,
                        () => kupa(ctx, cam, k.x + 0.5, k.y + 1, KopanieZiemi.ile(k), k.kamien, k.x * 131 + k.y * 71 + k.od, 1));
                }
                foreach (var p in st.pochodnie)
                {
                    if (!widac(cam, p.x - 1, p.y - 1, 3, 3) || !RysLoch.widziany(sim, p.x, p.y) || wDloni(sim, p)) continue;
                    Glebia3D.wGlebi(ctx, sim, cam, glebiaPochodni(p), p.py, () => pochodniaWUchwycie(ctx, cam, p, moc(sim, p)));
                }
                // ziemia sypie się z przechylonego kosza do dołu
                foreach (var c in sim.creatures)
                {
                    if (c.dead || c.kopFaza != "wysypuje" || c.kopFazaOd == null || !widac(cam, c.x - 2, c.y - 2, 4, 6)) continue;
                    sypie(ctx, sim, cam, c, teraz);
                }
            }
            ctx.restore();
        }

        /// <summary>Płomienie pochodni na ścianach — nad mrokiem.</summary>
        public static void rysujNad(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var z = cam.zoom;
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            // (21.12) uchwyty i drzewca pochodni na słupach schodów (w ich świetle — rysowane nad mrokiem, płomień niżej)
            foreach (var (x, y, strona, _) in BudowaSchodow.pochodnieSchodow(sim))
            {
                if (!widac(cam, x - 1, y - 1, 2, 2) || !RysLoch.widziany(sim, Math.Floor(x), Math.Floor(y))) continue;
                pochodniaNaSlupie(ctx, cam, x, y, strona);
            }
            foreach (var (x, y, moc, id) in pochodnie(sim))
            {
                if (!widac(cam, x - 1, y - 1, 2, 2)) continue;
                // płomień nad głowicą (światło stoi 0.1 kafla nad nią): drga jak pochodnie postaci, chwieje się w przeciągu
                var m = Duszki.DuszkiLudu.MigotPochodni(teraz, id);
                var chwiej = Nastroj.wolnoRuszac() ? 0.5 * Math.Sin(teraz / 1000 * 2.3 + id * 1.3) + 0.25 * Math.Sin(teraz / 1000 * 5.1 + id) : 0;
                var (fx, fy, fs) = Glebia3D.ekran(sim, cam, x, y + 0.1, glebiaPochodni(sim, id));
                plomien(ctx, fx, fy, z * fs, moc, m, chwiej * 0.4);
            }
            ctx.restore();
        }

        static bool widac(Camera cam, double x, double y, double w, double h)
        {
            var z = cam.zoom;
            double sx = cam.toScreenX(x), sy = cam.toScreenY(y);
            return sx + w * z >= -z && sy + h * z >= -z && sx <= cam.vw + z && sy <= cam.vh + z;
        }

        /// <summary>
        /// Pochodnia grabarza w uchwycie na ścianie (od beta 2.0 każdy nosi pochodnię): żelazne ramię wbite w ścianę z boku
        /// (albo blaszka z pierścieniem na skale za plecami), w pierścieniu drzewce odchylone od ściany, na górze smolna
        /// głowica. Płomień rysuje się nad mrokiem (rysujNad). Dopalająca się — głowica zwęglona, kopeć na ścianie.
        /// </summary>
        static void pochodniaWUchwycie(IPlotno ctx, Camera cam, PochodniaScienna p, double moc)
        {
            var z = cam.zoom;
            var (gx, gy) = glowica(p);
            double rx = cam.toScreenX(p.px), ry = cam.toScreenY(p.py + 0.04);
            double ux = cam.toScreenX(gx) - rx, uy = cam.toScreenY(gy) - ry;
            // drzewce: od pierścienia w dół 0.16 kafla, w górę do głowicy
            double dl = Math.Sqrt(ux * ux + uy * uy);
            double ex = ux / dl, ey = uy / dl;
            double x0 = rx - ex * z * 0.16, y0 = ry - ey * z * 0.16;
            double x1 = rx + ux, y1 = ry + uy;
            if (p.porzuconaOd != null)
            {
                // kopeć osiada na ścianie nad głowicą
                ctx.fillStyle = Barwa.Rgba(10, 8, 6, 0.3 * (1.15 - moc));
                ctx.beginPath(); ctx.ellipse(x1, y1 - z * 0.2, z * 0.1, z * 0.18, 0, 0, Math.PI * 2); ctx.fill();
            }
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1.4, z * 0.055);
            ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke();
            ctx.strokeStyle = Barwa.Rgba(118, 82, 48); ctx.lineWidth = Math.Max(0.7, z * 0.03);
            ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke();
            // głowica: zwój szmaty nasączonej smołą (dopalająca się — zwęglona, krótsza)
            var dg = z * (0.05 + 0.03 * moc);
            double hx = x1 - ex * dg, hy = y1 - ey * dg;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(2.2, z * 0.085);
            ctx.beginPath(); ctx.moveTo(hx, hy); ctx.lineTo(x1, y1); ctx.stroke();
            ctx.strokeStyle = p.porzuconaOd == null ? Barwa.Rgba(62, 40, 26) : Barwa.Rgba(34, 26, 22); ctx.lineWidth = Math.Max(1.4, z * 0.06);
            ctx.beginPath(); ctx.moveTo(hx, hy); ctx.lineTo(x1, y1); ctx.stroke();
            // uchwyt: ramię z kutego żelaza i pierścień wokół drzewca
            ctx.strokeStyle = "rgb(34,30,28)"; ctx.lineWidth = Math.Max(1.2, z * 0.05);
            ctx.beginPath();
            if (p.strona != 0)
            {
                double sx = cam.toScreenX(Math.Floor(p.px) + (p.strona > 0 ? 1 : 0));
                ctx.moveTo(sx, ry + z * 0.06); ctx.lineTo(rx, ry);                       // ramię ze ściany
                ctx.moveTo(sx, ry + z * 0.16); ctx.lineTo(rx + (sx - rx) * 0.35, ry + z * 0.03);   // podpórka
            }
            else
            {
                ctx.moveTo(rx - z * 0.07, ry + z * 0.05); ctx.lineTo(rx + z * 0.07, ry + z * 0.05);   // blaszka na skale
            }
            ctx.stroke();
            ctx.lineWidth = Math.Max(0.9, z * 0.035);
            ctx.beginPath(); ctx.ellipse(rx, ry, z * 0.055, z * 0.025, 0, 0, Math.PI * 2); ctx.stroke();
        }

        /// <summary>Głowica pochodni na słupie schodów: drzewce wychyla się od słupa w bok i ku górze.</summary>
        static (double x, double y) glowicaNaSlupie(double x, double y, double strona)
        {
            var kat = strona * 0.36;
            return (x + 0.1 * strona + Math.Sin(kat) * 0.3, y + 0.04 - Math.Cos(kat) * 0.3);
        }

        /// <summary>
        /// Pochodnia na słupie schodów (21.12): żelazna obręcz opasuje bęben słupa, z niej ramię w bok, w pierścieniu ramienia
        /// drzewce ze smolną głowicą. Płomień — z pochodnie(), jak na ścianach.
        /// </summary>
        static void pochodniaNaSlupie(IPlotno ctx, Camera cam, double x, double y, double strona)
        {
            var z = cam.zoom;
            double sx = cam.toScreenX(x), sy = cam.toScreenY(y + 0.04);
            double rx = cam.toScreenX(x + 0.1 * strona), ry = sy;
            var (gx, gy) = glowicaNaSlupie(x, y, strona);
            double x1 = cam.toScreenX(gx), y1 = cam.toScreenY(gy);
            double ux = x1 - rx, uy = y1 - ry, dl = Math.Sqrt(ux * ux + uy * uy);
            double ex = ux / dl, ey = uy / dl;
            double x0 = rx - ex * z * 0.16, y0 = ry - ey * z * 0.16;
            // obręcz na słupie (widać jej przednią połowę) i ramię
            ctx.strokeStyle = "rgb(34,30,28)"; ctx.lineWidth = Math.Max(1.2, z * 0.05);
            double ox = cam.toScreenX(x - strona * (2 * Nastawy.NastawyLoch.SCHODY.slup + 0.08));
            ctx.beginPath(); ctx.moveTo(ox, sy + z * 0.03); ctx.quadraticCurveTo((ox + sx) / 2, sy + z * 0.09, sx, sy); ctx.stroke();
            ctx.beginPath();
            ctx.moveTo(sx, sy); ctx.lineTo(rx, ry);
            ctx.moveTo(sx, sy + z * 0.12); ctx.lineTo(sx + (rx - sx) * 0.6, ry + z * 0.02);
            ctx.stroke();
            // drzewce
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1.4, z * 0.055);
            ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke();
            ctx.strokeStyle = Barwa.Rgba(118, 82, 48); ctx.lineWidth = Math.Max(0.7, z * 0.03);
            ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke();
            // głowica
            var dg = z * 0.08;
            double hx = x1 - ex * dg, hy = y1 - ey * dg;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(2.2, z * 0.085);
            ctx.beginPath(); ctx.moveTo(hx, hy); ctx.lineTo(x1, y1); ctx.stroke();
            ctx.strokeStyle = Barwa.Rgba(62, 40, 26); ctx.lineWidth = Math.Max(1.4, z * 0.06);
            ctx.beginPath(); ctx.moveTo(hx, hy); ctx.lineTo(x1, y1); ctx.stroke();
            // pierścień ramienia
            ctx.strokeStyle = "rgb(34,30,28)"; ctx.lineWidth = Math.Max(0.9, z * 0.035);
            ctx.beginPath(); ctx.ellipse(rx, ry, z * 0.055, z * 0.025, 0, 0, Math.PI * 2); ctx.stroke();
        }

        /// <summary>
        /// Głowica pochodni na ścianie (kafle): drzewce wychyla się z pierścienia ku górze, od ściany (na skale za plecami —
        /// prawie pionowo). Nad nią płomień i światło (pochodnie()).
        /// </summary>
        static (double x, double y) glowica(PochodniaScienna p)
        {
            var kat = p.strona != 0 ? -p.strona * 0.32 : 0.08;
            return (p.px + Math.Sin(kat) * 0.3, p.py + 0.04 - Math.Cos(kat) * 0.3);
        }

        /// <summary>Płomień pochodni (jak u postaci: poświata, pomarańczowy język, jasny rdzeń — zawsze w górę), drga i chwieje się.</summary>
        static void plomien(IPlotno ctx, double fx, double fy, double z, double moc, double migot, double chwiej)
        {
            double fw = z * 0.06 * (0.55 + 0.45 * moc), fh = z * 0.24 * (0.45 + 0.55 * moc) * migot;
            var g = ctx.createRadialGradient(fx, fy - fh * 0.35, 0, fx, fy - fh * 0.35, fh * 1.6);
            g.addColorStop(0, Barwa.Rgba(255, 196, 110, 0.5 * (0.4 + 0.6 * moc)));
            g.addColorStop(0.45, Barwa.Rgba(255, 140, 50, 0.16 * (0.4 + 0.6 * moc)));
            g.addColorStop(1, Barwa.Rgba(255, 120, 40, 0));
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.arc(fx, fy - fh * 0.35, fh * 1.6, 0, Math.PI * 2); ctx.fill();
            void jezyk(double sz, double wys, Barwa barwa)
            {
                double tx = fx + chwiej * wys * 0.35;
                ctx.beginPath();
                ctx.moveTo(tx, fy - wys);
                ctx.quadraticCurveTo(fx + sz * 1.25, fy - wys * 0.35, fx + sz * 0.55, fy + sz * 0.25);
                ctx.quadraticCurveTo(fx, fy + sz * 0.7, fx - sz * 0.55, fy + sz * 0.25);
                ctx.quadraticCurveTo(fx - sz * 1.25, fy - wys * 0.35, tx, fy - wys);
                ctx.closePath();
                ctx.fillStyle = barwa; ctx.fill();
            }
            jezyk(fw, fh, Barwa.Rgba(236, 104, 30, 0.6 + 0.4 * moc));
            jezyk(fw * 0.62, fh * 0.68, Barwa.Rgba(255, 186, 72, 0.6 + 0.4 * moc));
            jezyk(fw * 0.32, fh * 0.38, Barwa.Rgba(255, 244, 196, 0.5 + 0.5 * moc));
        }

        /// <summary>Strużka ziemi z kosza do dołu, póki grabarz trzyma kosz wylotem w dół (środek animacji „wysypuje”).</summary>
        static void sypie(IPlotno ctx, Sim sim, Camera cam, Creature c, double teraz)
        {
            var u = (sim.tick - c.kopFazaOd!.Value) / KopanieZiemi.WYSYPYWANIE;
            if (u < 0.42 || u > 0.74) return;
            var z = cam.zoom;
            var sila = Math.Min(1, Math.Min((u - 0.42) / 0.06, (0.74 - u) / 0.08));
            var face = c.face >= 0 ? 1 : -1;
            // wylot kosza: przed nim, na wysokości pasa; ziemia spada do dna dołu (albo na podłogę)
            double x0 = c.x + 0.5 + face * 0.42, y0 = c.y + 1 - 0.62;
            var w = sim.world;
            double dno = Math.Floor(c.y) + 1;
            for (int i = 0; i < 6 && !w.solid(Math.Floor(x0), dno); i++) dno++;
            double sx = cam.toScreenX(x0), sy = cam.toScreenY(y0), sd = cam.toScreenY(dno);
            ctx.save();
            ctx.globalAlpha = sila;
            ctx.fillStyle = "rgba(70,50,34,0.85)";
            ctx.beginPath();
            ctx.moveTo(sx - z * 0.05, sy); ctx.lineTo(sx + z * 0.05, sy);
            ctx.lineTo(sx + z * 0.03 + face * z * 0.04, sd); ctx.lineTo(sx - z * 0.03 + face * z * 0.04, sd);
            ctx.closePath(); ctx.fill();
            // grudki w strudze
            var los0 = Math.Floor(teraz / 60);
            for (int i = 0; i < 7; i++)
            {
                var f = (los(los0 * 7 + i + c.id * 13) + teraz * 0.004 * (1 + i * 0.1)) % 1;
                var gx = sx + (los(i * 31 + c.id) - 0.5) * z * 0.12 + face * z * 0.04 * f;
                var gy = sy + (sd - sy) * f;
                ctx.beginPath(); ctx.arc(gx, gy, z * (0.025 + 0.02 * los(i * 17 + 3)), 0, Math.PI * 2); ctx.fill();
            }
            ctx.restore();
        }

        /// <summary>
        /// Kupka sypkiej ziemi z kamieniami na podłodze: środek (cx, podloga) w kaflach, ile — ziemi i kamieni razem,
        /// kamien — ile z tego kamieni. Kształt i kamienie stałe dla ziarna.
        /// </summary>
        static void kupa(IPlotno ctx, Camera cam, double cx, double podloga, double ile, double kamien, double ziarno, double szer)
        {
            if (ile <= 0.05) return;
            var z = cam.zoom;
            double hw = (0.32 + Math.Min(0.22, ile * 0.03)) * szer * z;
            double h = Math.Min(0.72, 0.1 + ile * 0.075) * z;
            double sx = cam.toScreenX(cx) + (los(ziarno) - 0.5) * z * 0.12, sy = cam.toScreenY(podloga) + 0.5;
            double skos = (los(ziarno + 3) - 0.5) * hw * 0.35;
            ctx.beginPath();
            ctx.moveTo(sx - hw * 1.08, sy);
            ctx.quadraticCurveTo(sx - hw * 0.7, sy - h * 0.35, sx - hw * 0.35 + skos, sy - h * 0.85);
            ctx.quadraticCurveTo(sx + skos, sy - h * 1.12, sx + hw * 0.4 + skos, sy - h * 0.78);
            ctx.quadraticCurveTo(sx + hw * 0.75, sy - h * 0.32, sx + hw * 1.08, sy);
            ctx.closePath();
            ctx.fillStyle = "rgb(66,47,32)"; ctx.fill();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.045); ctx.stroke();
            // grudy ziemi: ciemniejsze plamki na stoku
            if (z >= 8)
            {
                ctx.fillStyle = "rgba(34,24,16,0.7)";
                var n = Math.Min(10, 2 + (int)(ile * 1.2));
                for (int i = 0; i < n; i++)
                {
                    double u = los(ziarno + i * 17) * 2 - 1, v = los(ziarno + i * 29);
                    double gx = sx + u * hw * 0.8, gy = sy - v * h * (1 - Math.Abs(u)) * 0.85 - z * 0.03;
                    var r = z * (0.025 + 0.025 * los(ziarno + i * 41));
                    ctx.beginPath(); ctx.ellipse(gx, gy, r * 1.3, r, 0, 0, Math.PI * 2); ctx.fill();
                }
            }
            // kamienie z przodka: kanciaste, jasnoszare, z ciemnym konturem
            var kam = Math.Min(7, (int)Math.Round(kamien));
            for (int i = 0; i < kam; i++)
            {
                double u = los(ziarno + i * 13 + 5) * 1.6 - 0.8, v = los(ziarno + i * 31 + 7);
                double gx = sx + u * hw, gy = sy - v * h * (1 - Math.Abs(u) * 0.9) * 0.8 - z * 0.04;
                var r = z * (0.06 + 0.05 * los(ziarno + i * 23));
                var a = los(ziarno + i * 37) * Math.PI;
                ctx.beginPath();
                for (int q = 0; q < 5; q++)
                {
                    var kk = a + q * Math.PI * 2 / 5;
                    var rr = r * (0.7 + 0.45 * los(ziarno + i * 7 + q));
                    var px = gx + Math.Cos(kk) * rr; var py = gy + Math.Sin(kk) * rr * 0.8;
                    if (q == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py);
                }
                ctx.closePath();
                ctx.fillStyle = "rgb(104,98,92)"; ctx.fill();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, z * 0.03); ctx.stroke();
            }
        }

        /// <summary>
        /// Kładka nad dołem: gruba deska przez cały kafel (wierzch na wysokości `y` — tu stoją stopy), na dwóch kołkach
        /// wbitych w skałę za nią, z ukośnymi zastrzałami pod spodem; z deski zwisa lina dołu.
        /// </summary>
        static void kladka(IPlotno ctx, Camera cam, double x, double y, double ziarno)
        {
            var z = cam.zoom;
            double x0 = cam.toScreenX(x) - z * 0.04, x1 = cam.toScreenX(x + 1) + z * 0.04, sy = cam.toScreenY(y);
            var gr = Math.Max(2, z * 0.13);
            // zastrzały: od spodu deski skośnie w dół, do kołków w skale za kładką
            ctx.strokeStyle = "rgb(74,52,32)"; ctx.lineWidth = Math.Max(1.2, z * 0.07); ctx.lineCap = "round";
            ctx.beginPath();
            ctx.moveTo(x0 + z * 0.16, sy + gr); ctx.lineTo(x0 + z * 0.34, sy + z * 0.42);
            ctx.moveTo(x1 - z * 0.16, sy + gr); ctx.lineTo(x1 - z * 0.34, sy + z * 0.42);
            ctx.stroke();
            ctx.fillStyle = "rgb(36,26,18)";
            foreach (var px in new[] { x0 + z * 0.34, x1 - z * 0.34 }) { ctx.beginPath(); ctx.arc(px, sy + z * 0.42, Math.Max(1, z * 0.045), 0, Math.PI * 2); ctx.fill(); }
            // deska
            ctx.fillStyle = "rgb(118,84,52)";
            ctx.fillRect(x0, sy, x1 - x0, gr);
            if (z >= 10)
            {
                // słoje
                ctx.strokeStyle = "rgba(60,40,24,0.6)"; ctx.lineWidth = Math.Max(0.6, z * 0.018);
                ctx.beginPath();
                for (int i = 0; i < 2; i++)
                {
                    var yy = sy + gr * (0.35 + 0.3 * i);
                    var xa = x0 + (x1 - x0) * (0.1 + 0.3 * los(ziarno + i));
                    ctx.moveTo(xa, yy); ctx.lineTo(Math.Min(x1 - z * 0.05, xa + (x1 - x0) * (0.3 + 0.3 * los(ziarno + i * 5 + 1))), yy);
                }
                ctx.stroke();
            }
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.04);
            ctx.strokeRect(x0, sy, x1 - x0, gr);
            // gwoździe
            ctx.fillStyle = "rgb(30,26,24)";
            foreach (var px in new[] { x0 + z * 0.12, x1 - z * 0.12 }) { ctx.beginPath(); ctx.arc(px, sy + gr * 0.5, Math.Max(0.7, z * 0.022), 0, Math.PI * 2); ctx.fill(); }
        }

        /// <summary>Dół na urobek: w najniższym nie zasypanym rzędzie warstwa wysypanej ziemi, przy wejściu wał z ziemi z dołu.</summary>
        static void rysujDol(IPlotno ctx, Sim sim, Camera cam, Pomieszczenie d)
        {
            var z = cam.zoom;
            var w = sim.world;
            var naRzad = d.w * KopanieZiemi.DOL_NA_KAFEL;
            var zas = KopanieZiemi.zasypaneRzedy(d);
            var urobek = d.urobek ?? 0;
            var f = Math.Max(0, Math.Min(1, (urobek - zas * naRzad) / naRzad));
            var yr = d.y + d.h - 1 - zas;               // rząd, który się teraz zasypuje
            if (f > 0.01 && yr >= d.y)
            {
                double x0 = cam.toScreenX(d.x), x1 = cam.toScreenX(d.x + d.w), dno = cam.toScreenY(yr + 1) + 0.5;
                double top = dno - f * z;
                var ziarno = d.id * 97 + yr;
                ctx.beginPath();
                ctx.moveTo(x0, dno);
                ctx.lineTo(x0, top + z * 0.08);
                int n = Math.Max(2, (int)d.w * 2);
                for (int i = 1; i <= n; i++)
                {
                    double xa = x0 + (x1 - x0) * (i - 0.5) / n, xb = x0 + (x1 - x0) * i / n;
                    double fala = (los(ziarno + i * 11) - 0.5) * z * 0.16;
                    ctx.quadraticCurveTo(xa, top + fala, xb, top + (i == n ? z * 0.08 : fala * 0.4));
                }
                ctx.lineTo(x1, dno);
                ctx.closePath();
                ctx.fillStyle = "rgb(62,44,30)"; ctx.fill();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.04); ctx.stroke();
                // kamienie wysypane z koszy
                var kam = d.kamienie ?? 0;
                var ileK = Math.Min((int)d.w * 3, (int)Math.Round(kam * f * 0.6));
                for (int i = 0; i < ileK; i++)
                {
                    double gx = x0 + (x1 - x0) * los(ziarno + i * 19), gy = top + (dno - top) * (0.15 + 0.7 * los(ziarno + i * 23));
                    var r = z * (0.05 + 0.04 * los(ziarno + i * 29));
                    ctx.beginPath(); ctx.ellipse(gx, gy, r * 1.25, r * 0.85, los(ziarno + i) * 3, 0, Math.PI * 2);
                    ctx.fillStyle = "rgb(98,92,86)"; ctx.fill();
                    ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.7, z * 0.025); ctx.stroke();
                }
            }
            // kładki nad skrajnymi kolumnami gotowego dołu (KopanieZiemi.naKladce): z nich się wysypuje urobek
            if (d.gotowe)
                foreach (var kx in d.w > 1 ? new[] { d.x, d.x + d.w - 1 } : new[] { d.x })
                    if (w.passable(kx, d.y) && w.passable(kx, d.y + 1)) kladka(ctx, cam, kx, d.y + 1, d.id * 7 + kx);
            // wał przy wejściu: ziemia wykopana z samego dołu
            var wal = d.wal ?? 0;
            var wx = KopanieZiemi.wejscie(d);
            if (wal > 0.5 && w.passable(wx, d.y) && w.solid(wx, d.y + 1))
            {
                // wał leży po dalszej stronie kafla wejścia — tam, gdzie ziemię wyrzucano łopatą
                var kier = d.kier ?? 1;
                kupa(ctx, cam, wx + 0.5 - kier * 0.12, d.y + 1, Math.Min(5, wal * 0.25), Math.Min(3, wal * 0.08), d.id * 53, 1.1);
            }
        }
    }
}
