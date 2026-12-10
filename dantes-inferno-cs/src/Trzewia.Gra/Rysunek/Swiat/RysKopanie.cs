// Kopanie ziemi na płycie świata (KopanieZiemi, tylko w Kręgu ze zmianami): kupki urobku pod przodkiem, dół na urobek
// z warstwą wysypanej ziemi i wałem przy wejściu, latarnie grabarzy powieszone na hakach w ścianach (hak i latarnia —
// pod mrokiem, blask szybek — nad nim), ziemia sypiąca się z kosza do dołu, i światło latarń dla mroku, ryciny
// i krawędzi postaci. Grabarz, którego latarnia wisi na ścianie, nie niesie własnego światła — świeci mu ona.
using System;
using System.Collections.Generic;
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
            var st = sim.lud.kopanie;
            if (!KopanieZiemi.Aktywne || st == null) yield break;
            foreach (var p in st.pochodnie)
            {
                if (!RysLoch.widziany(sim, p.x, p.y) || wDloni(sim, p)) continue;
                var moc = p.porzuconaOd == null ? 1 : Math.Max(0.15, 1 - (sim.tick - p.porzuconaOd.Value) / KopanieZiemi.PALI_SIE);
                yield return (p.px, p.py - 0.22, moc, p.id);
            }
        }

        /// <summary>Lampka grabarza (mnożnik promienia): jego latarnia wisi na ścianie — sam nie świeci, tylko ledwo widać, gdzie stoi.</summary>
        public static double lampa(Creature c) => KopanieZiemi.Aktywne && c.pochodnia != null && c.kopFaza != "zdejmuje" ? 0.3 : 1;

        /// <summary>Latarnię właśnie zdejmuje ze ściany jej grabarz — jest już w jego dłoni (animacja), nie na haku.</summary>
        static bool wDloni(Sim sim, PochodniaScienna p)
        {
            var c = sim.creatureById(p.kto);
            return c != null && !c.dead && c.pochodnia == p.id && c.kopFaza == "zdejmuje";
        }

        /// <summary>Kupki urobku, dół z wysypaną ziemią i wał, haki i drzewca pochodni — pod mrokiem.</summary>
        public static void rysujPod(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var st = sim.lud.kopanie;
            if (!KopanieZiemi.Aktywne) return;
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
                foreach (var k in st.kupki)
                {
                    if (!widac(cam, k.x, k.y, 1, 1) || !RysLoch.widziany(sim, k.x, k.y)) continue;
                    kupa(ctx, cam, k.x + 0.5, k.y + 1, KopanieZiemi.ile(k), k.kamien, k.x * 131 + k.y * 71 + k.od, 1);
                }
                foreach (var p in st.pochodnie)
                {
                    if (!widac(cam, p.x - 1, p.y - 1, 3, 3) || !RysLoch.widziany(sim, p.x, p.y) || wDloni(sim, p)) continue;
                    latarniaNaHaku(ctx, cam, p, sim.tick);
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
            if (!KopanieZiemi.Aktywne || sim.lud.kopanie == null) return;
            var z = cam.zoom;
            ctx.save();
            foreach (var (x, y, moc, id) in pochodnie(sim))
            {
                if (!widac(cam, x - 1, y - 1, 2, 2)) continue;
                // blask szybek latarni: ciepły, drga wolno; dopalająca się — mniejszy i ciemniejszy
                double sx = cam.toScreenX(x), sy = cam.toScreenY(y + 0.1);
                var m = Nastroj.wolnoRuszac() ? Fresk.migotLampy(teraz + id * 997) : 0.5;
                var R = z * (0.55 + 0.1 * m) * (0.5 + 0.5 * moc);
                var g = ctx.createRadialGradient(sx, sy, 0, sx, sy, R);
                g.addColorStop(0, Barwa.Rgba(255, 214, 140, (0.42 + 0.08 * m) * (0.4 + 0.6 * moc)));
                g.addColorStop(0.35, Barwa.Rgba(255, 160, 70, 0.16 * (0.4 + 0.6 * moc)));
                g.addColorStop(1, "rgba(140,60,20,0)");
                ctx.fillStyle = g; ctx.fillRect(sx - R, sy - R, R * 2, R * 2);
                ctx.fillStyle = Barwa.Rgba(255, 236, 180, (0.75 + 0.15 * m) * (0.35 + 0.65 * moc));
                ctx.beginPath(); ctx.ellipse(sx, sy + z * 0.01, z * 0.035, z * 0.06, 0, 0, Math.PI * 2); ctx.fill();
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
        /// Latarnia grabarza na haku: hak wbity w ścianę z boku (ramię w poprzek) albo w skałę za plecami (krótki kołek),
        /// na nim żelazna klatka z szybkami — ta sama latarnia, którą nosi. Świeżo powieszona jeszcze się kołysze.
        /// </summary>
        static void latarniaNaHaku(IPlotno ctx, Camera cam, PochodniaScienna p, double tick)
        {
            var z = cam.zoom;
            double hx = cam.toScreenX(p.px), hy = cam.toScreenY(p.py - 0.32);
            // hak
            ctx.strokeStyle = "rgb(34,30,28)"; ctx.lineWidth = Math.Max(1.2, z * 0.06);
            ctx.beginPath();
            if (p.strona != 0)
            {
                double sx = cam.toScreenX(Math.Floor(p.px) + (p.strona > 0 ? 1 : 0));
                ctx.moveTo(sx, hy + z * 0.04); ctx.lineTo(hx, hy); ctx.lineTo(hx, hy + z * 0.05);
            }
            else
            {
                ctx.moveTo(hx - z * 0.05, hy - z * 0.02); ctx.lineTo(hx, hy); ctx.lineTo(hx, hy + z * 0.05);
            }
            ctx.stroke();
            // kołysanie po powieszeniu (gaśnie w 2 s)
            var t = (tick - p.od) / 120;
            var kat = t < 2 && Nastroj.wolnoRuszac() ? Math.Sin(t * 7) * 0.22 * (1 - t / 2) : 0;
            ctx.save();
            ctx.translate(hx, hy + z * 0.05);
            ctx.rotate(kat);
            double w = z * 0.17, wy = z * 0.26;
            // kabłąk
            ctx.strokeStyle = "rgba(20,12,8,0.95)"; ctx.lineWidth = Math.Max(0.8, z * 0.03);
            ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0, z * 0.05); ctx.stroke();
            double y0 = z * 0.05;
            // szybki z płomieniem (dopalająca się — ciemniejsza)
            var moc = p.porzuconaOd == null ? 1 : 0.55;
            var g = ctx.createRadialGradient(0, y0 + wy * 0.55, 0, 0, y0 + wy * 0.55, w * 0.75);
            g.addColorStop(0, Barwa.Rgba(255, 236, 170, moc)); g.addColorStop(0.5, Barwa.Rgba(255, 170, 70, moc)); g.addColorStop(1, Barwa.Rgba(150, 70, 20, 1));
            ctx.fillStyle = g;
            ctx.fillRect(-w * 0.42, y0 + wy * 0.2, w * 0.84, wy * 0.7);
            // klatka: daszek, pręty, podstawa
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.7, z * 0.025);
            ctx.strokeRect(-w * 0.42, y0 + wy * 0.2, w * 0.84, wy * 0.7);
            ctx.fillStyle = Barwa.Rgba(70, 64, 58);
            ctx.beginPath(); ctx.moveTo(-w * 0.55, y0 + wy * 0.22); ctx.lineTo(0, y0); ctx.lineTo(w * 0.55, y0 + wy * 0.22); ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.fillRect(-w * 0.5, y0 + wy * 0.88, w, wy * 0.12);
            ctx.beginPath(); ctx.moveTo(0, y0 + wy * 0.2); ctx.lineTo(0, y0 + wy * 0.9); ctx.stroke();
            ctx.restore();
            if (p.porzuconaOd != null)
            {
                // dopala się: kopeć osiada na ścianie nad latarnią
                ctx.fillStyle = "rgba(10,8,6,0.3)";
                ctx.beginPath(); ctx.ellipse(hx, hy - z * 0.18, z * 0.12, z * 0.2, 0, 0, Math.PI * 2); ctx.fill();
            }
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
