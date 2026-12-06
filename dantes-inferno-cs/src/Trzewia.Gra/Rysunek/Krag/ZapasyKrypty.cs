// (Krąg ze zmianami, 6.12) Rysunek zapasów w krypcie i wypraw po trupy (logika: Symulacja/Zapasy.cs, WyprawaPoTrupa.cs).
// W krypcie stoją drewniane wiadra i worki z jabłkami — z każdą porcją kupka jabłek maleje, a pusty worek opada i się
// marszczy; obok leżą zniesione z tarasu trupy potępionych, z każdą porcją bardziej obgryzione. Z bloczka na koźle zwisa
// lina aż do dna krypty — po niej grabarze wspinają się na taras. Kto niesie trupa, ma go przerzuconego przez ramiona.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Zapasy w krypcie, lina w szybie kosza i trupy niesione na plecach (RysZapasy — bo Zapasy to klasa symulacji).</summary>
    public static class RysZapasy
    {
        const string OBRYS = "rgba(16,10,6,0.95)";
        const string LINA = "rgba(176,140,92,0.95)";
        const string LINA_CIEN = "rgba(20,12,8,0.85)";

        static double los(double n) => Pieklo.los(n);

        /// <summary>Przed mrokiem, po wiadrach: lina w szybie, zapasy i trupy w krypcie.</summary>
        public static void rysujZapasy(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            if (!Zapasy.Aktywne(sim)) return;
            ctx.save();
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            rysujLine(ctx, sim, cam, teraz);
            // w jednej kolumnie może leżeć kilka trupów — każdy następny trochę obok i wyżej (na stosie)
            var wKolumnie = new System.Collections.Generic.Dictionary<double, int>();
            foreach (var wd in Wiadro.wiadra(sim))
            {
                if (wd.zapas == null) continue;
                var z = cam.zoom;
                double sx = cam.toScreenX(wd.x + 0.5), dno = cam.toScreenY(wd.y + 1);
                if (sx < -80 || sx > cam.vw + 80 || dno < -60 || dno > cam.vh + 80) continue;
                var pelno = wd.pelne > 0 ? Math.Max(0, Math.Min(1, wd.porcje / wd.pelne)) : 0;
                if (wd.zapas == "trup")
                {
                    wKolumnie.TryGetValue(wd.x, out var n);
                    wKolumnie[wd.x] = n + 1;
                    if (wd.porcje <= 0) continue;
                    trupWKrypcie(ctx, sx + (n % 2 == 0 ? 1 : -1) * n * z * 0.25, dno - n * z * 0.22, z, wd.wariant ?? 0, pelno, wd.id, n % 2 == 0 ? 1 : -1);
                }
                else if (wd.zapas == "worek") worek(ctx, sx, dno, z, pelno, wd.id);
                else
                {
                    var Z = Math.Max(10, z * 1.6);
                    ctx.save();
                    ctx.translate(sx, dno - Z);
                    RysWiadra.kubel(ctx, wd.porcje, wd.pelne, Z, false, true);
                    ctx.restore();
                }
            }
            ctx.restore();
        }

        /// <summary>Lina z bloczka na koźle (albo spod wylotu szybu) do dna krypty; zwój na dnie, napięta pod wspinającym się.</summary>
        static void rysujLine(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world;
            var z = cam.zoom;
            var b = Konwoj.bloczekWiadra(w);
            var (lx, ly) = Zapasy.stopaLiny(sim);
            double sx = cam.toScreenX(b?.x ?? lx + 0.5), gora = cam.toScreenY(b?.y ?? World.SURFACE_Y - 1), dno = cam.toScreenY(ly + 1);
            if (sx < -40 || sx > cam.vw + 40 || dno < -40 || gora > cam.vh + 40) return;
            // ktoś na linie — napięta i prosta; wolna — kołysze się lekko
            var ktos = false;
            foreach (var c in sim.creatures) if (!c.dead && (c.poTrupa == "w_gore" || c.poTrupa == "w_dol")) { ktos = true; break; }
            var fala = ktos ? 0 : JsM.Sin(teraz * 0.0012) * z * 0.18;
            var gr = Math.Max(1, z * 0.09);
            var konY = dno - z * 0.1;
            ctx.strokeStyle = LINA_CIEN; ctx.lineWidth = gr + 1.2;
            ctx.beginPath(); ctx.moveTo(sx, gora); ctx.quadraticCurveTo(sx + fala, (gora + konY) / 2, sx + fala * 0.3, konY); ctx.stroke();
            ctx.strokeStyle = LINA; ctx.lineWidth = gr;
            ctx.stroke();
            // węzły co kawałek — łatwiej się wspinać
            if (z >= 6)
            {
                ctx.fillStyle = "rgba(150,114,70,0.98)"; ctx.strokeStyle = LINA_CIEN; ctx.lineWidth = Math.Max(0.6, z * 0.025);
                var krok = z * 2.5;
                for (var y = gora + krok; y < konY - z * 0.5; y += krok)
                {
                    var u = (y - gora) / Math.Max(1, konY - gora);
                    var x = sx + fala * 2 * u * (1 - u) + fala * 0.3 * u * u;
                    ctx.beginPath(); ctx.ellipse(x, y, z * 0.11, z * 0.07, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
                }
            }
            // zwój na dnie
            ctx.strokeStyle = LINA_CIEN; ctx.lineWidth = Math.Max(1.4, z * 0.1);
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass != 0) { ctx.strokeStyle = LINA; ctx.lineWidth = Math.Max(0.8, z * 0.06); }
                for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.ellipse(sx + fala * 0.3 + z * 0.25 + i * z * 0.05, dno - z * 0.06 - i * z * 0.06, z * (0.3 - i * 0.06), z * 0.07, 0.05, 0, Math.PI * 2); ctx.stroke(); }
            }
        }

        /// <summary>Worek z grubego płótna, zawiązany sznurkiem, z jabłkami w rozchylonym wylocie; pusty — opadły i pomarszczony.</summary>
        static void worek(IPlotno ctx, double sx, double dno, double z, double pelno, double ziarno)
        {
            var Z = Math.Max(10, z * 1.6);
            var lw = Math.Max(1, Z * 0.06);
            // wysokość i szerokość: pełny stoi wysoko i pękato, pusty leży płasko
            double h = Z * (0.35 + 0.65 * pelno), szer = Z * (0.42 + 0.12 * (1 - pelno)), szyja = szer * (0.45 + 0.3 * pelno);
            var przechyl = (los(ziarno * 7) - 0.5) * 0.12;
            ctx.save();
            ctx.translate(sx, dno);
            ctx.rotate(przechyl);
            // cień
            ctx.fillStyle = "rgba(0,0,0,0.35)";
            ctx.beginPath(); ctx.ellipse(0, -Z * 0.02, szer * 1.2, Z * 0.08, 0, 0, Math.PI * 2); ctx.fill();
            // jabłka w wylocie (za przednią ścianką worka)
            if (pelno > 0)
            {
                ctx.save(); ctx.translate(0, -h + Z * 0.06);
                RysWiadra.kupkaJablek(ctx, szyja * 0.95, Z * (0.06 + 0.2 * pelno), lw * 0.7, 0.35 + 0.65 * pelno);
                ctx.restore();
            }
            // płótno
            ctx.beginPath();
            ctx.moveTo(-szyja, -h);
            ctx.bezierCurveTo(-szer * 1.25, -h * 0.75, -szer * 1.2, -Z * 0.05, -szer * 0.7, 0);
            ctx.lineTo(szer * 0.7, 0);
            ctx.bezierCurveTo(szer * 1.2, -Z * 0.05, szer * 1.25, -h * 0.75, szyja, -h);
            // wylot: przednia krawędź rozchylona
            ctx.quadraticCurveTo(0, -h + Z * 0.1, -szyja, -h);
            ctx.closePath();
            var g = ctx.createLinearGradient(-szer, 0, szer, 0);
            g.addColorStop(0, "rgba(112,90,56,1)"); g.addColorStop(0.45, "rgba(168,140,92,1)"); g.addColorStop(1, "rgba(96,76,46,1)");
            ctx.fillStyle = g; ctx.fill();
            ctx.strokeStyle = OBRYS; ctx.lineWidth = lw; ctx.stroke();
            // splot płótna i fałdy (pusty — więcej fałd)
            if (z >= 7)
            {
                ctx.strokeStyle = "rgba(60,44,24,0.55)"; ctx.lineWidth = Math.Max(0.5, z * 0.022);
                ctx.beginPath();
                var falda = 2 + (int)Math.Round((1 - pelno) * 3);
                for (int i = 0; i < falda; i++)
                {
                    var fx = (los(ziarno * 13 + i) - 0.5) * szer * 1.3;
                    ctx.moveTo(fx, -h * 0.85); ctx.quadraticCurveTo(fx + szer * 0.15, -h * 0.45, fx - szer * 0.05, -Z * 0.06);
                }
                ctx.stroke();
                // łata
                ctx.fillStyle = "rgba(128,100,62,1)"; ctx.strokeStyle = "rgba(40,28,14,0.8)";
                ctx.beginPath(); ctx.rect(szer * 0.1, -h * 0.55, szer * 0.42, h * 0.28); ctx.fill(); ctx.stroke();
            }
            // sznurek pod wylotem
            ctx.strokeStyle = "rgba(70,52,30,1)"; ctx.lineWidth = Math.Max(1, z * 0.06);
            ctx.beginPath(); ctx.moveTo(-szyja * 1.02, -h + Z * 0.12); ctx.quadraticCurveTo(0, -h + Z * 0.18, szyja * 1.02, -h + Z * 0.12); ctx.stroke();
            ctx.beginPath(); ctx.moveTo(szyja * 0.6, -h + Z * 0.16); ctx.quadraticCurveTo(szyja * 0.9, -h + Z * 0.35, szyja * 0.7, -h + Z * 0.45); ctx.stroke();
            ctx.restore();
        }

        /// <summary>Wysokość potępionego na rysunku (jak tłum na tarasie — Potepieni).</summary>
        static double wysokoscPotepionego(double z) => Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);

        /// <summary>
        /// Trup potępionego leżący w krypcie: tak, jak go Cerber zostawił (wariant), z każdą porcją bardziej obgryziony —
        /// najpierw trzewia na wierzchu, potem bez ręki, potem bez nogi i bez głowy.
        /// </summary>
        static void trupWKrypcie(IPlotno ctx, double sx, double dno, double z, double wariant, double pelno, double ziarno, double zwrot)
        {
            var hV = wysokoscPotepionego(z) * 0.95;
            var p = Ludzik.pozaTrup(1 + los(ziarno) * 4);
            p.bloto = 1; p.krew = 0.6 + 0.4 * (1 - pelno);
            if (wariant == 0 || pelno < 0.8) p.trzewia = true;
            if (wariant == 1) p.polowa = "gora";
            if (wariant == 3 || pelno < 0.6) p.bezRekiP = true;
            if (pelno < 0.4) p.bezNogiL = true;
            if (wariant == 4 || pelno < 0.2) p.bezGlowy = true;
            ctx.save();
            ctx.translate(sx, dno);
            Ludzik.kaluzaKrwi(ctx, 0, hV * 0.02, hV * 0.55, 0.5 + 0.5 * (1 - pelno), ziarno);
            ctx.translate(0, -hV * 0.08);
            ctx.scale(zwrot, 1);
            Ludzik.rysujLudzika(ctx, hV, p);
            ctx.restore();
        }

        /// <summary>
        /// Po postaciach: trup przerzucony przez ramię tego, kto go niesie — biodra na barku, tułów, głowa i ręce zwisają
        /// po plecach, nogi z przodu; kołyszą się w rytm kroku.
        /// </summary>
        public static void rysujNiesione(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            if (!Zapasy.Aktywne(sim)) return;
            var z = cam.zoom;
            foreach (var c in sim.creatures)
            {
                if (c.dead || !(c.niesieTrup is double n) || n <= 0) continue;
                var h = Figury.wysokoscPostaci(c, z);
                double sx = cam.toScreenX(c.x), sy = cam.toScreenY(c.y + 1) - Figury.uniesienieNaTarasie(sim, c) * z;
                if (sx < -h * 2 || sx > cam.vw + h * 2 || sy < -h * 2 || sy > cam.vh + h * 2) continue;
                var kier = c.face >= 0 ? 1 : -1;
                var hV = wysokoscPotepionego(z) * 0.9;
                // w rytm kroku (na linie — prawie nieruchomo, przyciśnięty do pleców)
                var naLinie = c.poTrupa == "w_gore" || c.poTrupa == "w_dol";
                var krok = naLinie ? 0 : JsM.Sin(teraz * 0.012 + c.id) * 0.18;
                // jak strażak: biodra na barku, tułów w dół po plecach, głowa i ręce zwisają z tyłu, nogi z przodu
                var p = Ludzik.pozaStoi();
                p.tulow = Math.PI / 2 + 0.4;
                p.glowa = 1.1 + krok * 0.4;
                p.ramieL = 0.1 + krok; p.lokiecL = 0.2;
                p.ramieP = -0.15 - krok; p.lokiecP = 0.15;
                p.udoL = 0.05 - krok * 0.7; p.kolanoL = 0.5;
                p.udoP = -0.1 + krok * 0.7; p.kolanoP = 0.7;
                p.usta = 0.7; p.bloto = 1; p.krew = 0.8;
                var wariant = c.trupWariant ?? 0;
                if (wariant == 1) p.polowa = "gora";
                if (wariant == 4) p.bezGlowy = true;
                ctx.save();
                ctx.translate(sx + kier * h * 0.05, sy - h * (naLinie ? 0.74 : 0.8));
                // oś x w tył (od twarzy niosącego)
                ctx.scale(-kier, 1);
                ctx.rotate(krok * 0.12);
                Ludzik.rysujLudzika(ctx, hV, p);
                ctx.restore();
            }
        }
    }
}
