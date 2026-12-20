// (Krąg ze zmianami, 6.12) Rysunek zapasów w krypcie i wypraw po trupy (logika: Symulacja/Zapasy.cs, WyprawaPoTrupa.cs).
// W krypcie stoją drewniane wiadra i worki z jabłkami — z każdą porcją kupka jabłek maleje, a pusty worek opada i się
// marszczy; obok leżą zniesione z tarasu trupy potępionych, z każdą porcją bardziej obgryzione. Z bloczka na koźle zwisa
// lina aż do dna krypty — po niej grabarze wspinają się na taras. Kto niesie trupa, ma go przerzuconego przez ramiona.
// (6.12, prośba użytkownika: „pełna animacja tego, jak bierze się go na dół, kładzie na ziemi i przyrządza”) w rzeźni
// grabarz zdejmuje trupa z pleców i kładzie go przed sobą (RZEŹNIA), klęczy i ćwiartuje — trup ubywa, kałuża rośnie,
// obok rośnie kupka mięsa — potem niesie mięso w rękach do worka i wkłada je; w workach widać mięso zamiast jabłek.
// Małe zapasy (Tobolki): wór na plecach (grabarz ma duszka z workiem), wór otwarty przy pakowaniu, mały wór na ziemi.
using System;
using System.Linq;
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
            var zapasy = Zapasy.Aktywne(sim);
            if (!zapasy && !Tobolki.Aktywne(sim)) return;
            ctx.save();
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            if (zapasy && !sim.laka) rysujLine(ctx, sim, cam, teraz);
            // w jednej kolumnie może leżeć kilka trupów — każdy następny trochę obok i wyżej (na stosie)
            var wKolumnie = new System.Collections.Generic.Dictionary<double, int>();
            // (20.12) zapasy stoją w różnych miejscach w głębi sali (Glebia.zapasu) — od najdalszych
            var lista = new System.Collections.Generic.List<WiadroJedzenia>();
            foreach (var wd in Wiadro.wiadra(sim)) if (wd.zapas != null && (zapasy || wd.zapas == "tobolek")) lista.Add(wd);
            lista.Sort((a, b) => glebiaZapasu(b).CompareTo(glebiaZapasu(a)));
            foreach (var wd in lista)
            {
                var (sx, dno, sk) = Glebia3D.ekran(sim, cam, wd.x + 0.5, wd.y + 1, glebiaZapasu(wd));
                var z = cam.zoom * sk;
                if (sx < -80 || sx > cam.vw + 80 || dno < -60 || dno > cam.vh + 80) continue;
                var pelno = wd.pelne > 0 ? Math.Max(0, Math.Min(1, wd.porcje / wd.pelne)) : 0;
                if (wd.zapas == "trup")
                {
                    wKolumnie.TryGetValue(wd.x, out var n);
                    wKolumnie[wd.x] = n + 1;
                    if (wd.porcje <= 0) continue;
                    trupWKrypcie(ctx, sx + (n % 2 == 0 ? 1 : -1) * n * z * 0.25, dno - n * z * 0.22, z, wd.wariant ?? 0, pelno, wd.id, n % 2 == 0 ? 1 : -1);
                }
                else if (wd.zapas == "worek") worek(ctx, sx, dno, z, pelno, wd.id, Mieso.miesaW(wd) > Mieso.jablekW(wd));
                // (6.12) mały zapas na ziemi — mniejszy wór, zawiązany luźno
                else if (wd.zapas == "tobolek") worek(ctx, sx, dno, z * 0.7, Math.Min(1, wd.porcje / Tobolki.UDZWIG), wd.id, Mieso.miesaW(wd) > Mieso.jablekW(wd));
                else
                {
                    var Z = Math.Max(10, z * 1.6);
                    ctx.save();
                    ctx.translate(sx, dno - Z);
                    RysWiadra.kubel(ctx, wd.porcje, wd.pelne, Z, false, true);
                    ctx.restore();
                }
            }
            // (6.12) rzeźnia: trupy położone na ziemi, ćwiartowane
            if (zapasy) foreach (var t in Mieso.trupyWKrypcie(sim).OrderByDescending(t => Glebia.trupa(t.id))) trupWRzezni(ctx, sim, cam, t, teraz);
            ctx.restore();
        }

        /// <summary>(20.12) Gdzie w głębi stoi zapas (kubeł na linie — w szybie, przy linie).</summary>
        public static double glebiaZapasu(WiadroJedzenia wd) => wd.zapas == null ? Glebia.LINA : Glebia.zapasu(wd.id);

        /// <summary>
        /// Trup w rzeźni: leży na ziemi; z postępem ćwiartowania ubywa go (trzewia na wierzchu, bez ręki, bez nogi, bez
        /// głowy, w końcu sam tułów), kałuża rośnie, a obok, po stronie nóg, rośnie kupka mięsa.
        /// </summary>
        static void trupWRzezni(IPlotno ctx, Sim sim, Camera cam, TrupWKrypcie t, double teraz)
        {
            var (sx, dno, sk) = Glebia3D.ekran(sim, cam, t.x + 0.5, t.y + 1, Glebia.trupa(t.id));
            var z = cam.zoom * sk;
            if (sx < -100 || sx > cam.vw + 100 || dno < -60 || dno > cam.vh + 100) return;
            var k = Math.Max(0, Math.Min(1, t.postep));
            // (11.12) łąka: w rzeźni leży owca (wariant od Owce.WARIANT)
            if (t.wariant >= Owce.WARIANT)
            {
                var drgaO = t.kto != null && sim.creatureById(t.kto.Value) is { } ko && !ko.dead && ko.rzeznia == "cwiartuje" ? Math.Max(0, JsM.Sin(teraz * 0.03 + t.id)) * z * 0.03 : 0;
                RysZwierzeta.owcaWRzezni(ctx, sx, dno, z, t.wariant, k, t.zwrot, t.id, drgaO);
                return;
            }
            var hV = wysokoscPotepionego(z) * TRUP_W_KRYPCIE;
            ctx.save();
            ctx.translate(sx, dno);
            Ludzik.kaluzaKrwi(ctx, 0, hV * 0.02, hV * (0.45 + 0.35 * k), 0.45 + 0.55 * k, t.id);
            // kupka mięsa obok trupa
            if (k > 0.05)
            {
                ctx.save();
                ctx.translate(t.zwrot * hV * 0.72, 0);
                kupkaMiesa(ctx, hV * 0.26, hV * (0.06 + 0.16 * k), Math.Max(1, z * 0.05), k, t.id);
                ctx.restore();
            }
            var p = Ludzik.pozaTrup(1 + los(t.id) * 4);
            p.bloto = 1; p.krew = 0.6 + 0.4 * k;
            if (t.wariant == 0 || k > 0.1) p.trzewia = true;
            if (t.wariant == 1 || k > 0.85) p.polowa = "gora";
            if (t.wariant == 3 || k > 0.25) p.bezRekiP = true;
            if (k > 0.45) p.bezNogiL = true;
            if (k > 0.6) p.bezRekiL = true;
            if (t.wariant == 4 || k > 0.72) p.bezGlowy = true;
            // ćwiartowany — drga pod ciosami
            var drga = t.kto != null && sim.creatureById(t.kto.Value) is { } o && !o.dead && o.rzeznia == "cwiartuje" ? Math.Max(0, JsM.Sin(teraz * 0.03 + t.id)) * hV * 0.012 : 0;
            ctx.translate(0, -hV * 0.08 - drga);
            ctx.scale(t.zwrot, 1);
            Ludzik.rysujLudzika(ctx, hV, p);
            ctx.restore();
        }

        /// <summary>
        /// Kupka mięsa: (0,0) — środek u podstawy, `szer` — połowa szerokości, `wys` — wysokość; `ile` 0…1 — ile kawałków.
        /// Krwiste płaty z żyłką tłuszczu, tu i ówdzie kość.
        /// </summary>
        internal static void kupkaMiesa(IPlotno ctx, double szer, double wys, double lw, double ile, double ziarno)
        {
            var n = Math.Max(1, (int)Math.Ceiling(7 * Math.Max(0, Math.Min(1, ile))));
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            for (int i = 0; i < n; i++)
            {
                // pierwsze kawałki na dole, kolejne wyżej, do środka
                var rzad = i < 3 ? 0 : i < 5 ? 1 : i < 6 ? 2 : 3;
                var wRzedzie = rzad == 0 ? i : rzad == 1 ? i - 3 : 0;
                var nRzedu = rzad == 0 ? 3 : rzad == 1 ? 2 : 1;
                double fx = nRzedu == 1 ? 0 : (wRzedzie / (double)(nRzedu - 1) - 0.5) * (1.3 - rzad * 0.45);
                double x = fx * szer + (los(ziarno * 3 + i) - 0.5) * szer * 0.15;
                double r = szer * (0.42 - rzad * 0.05) * (0.85 + 0.3 * los(ziarno + i * 7));
                double y = -r * 0.55 - rzad * Math.Max(wys * 0.42, r * 0.7);
                var kat = (los(ziarno * 11 + i) - 0.5) * 1.2;
                ctx.save();
                ctx.translate(x, y); ctx.rotate(kat);
                ctx.beginPath();
                ctx.moveTo(-r, 0);
                ctx.bezierCurveTo(-r * 1.05, -r * 0.6, -r * 0.2, -r * 0.75, r * 0.35, -r * 0.55);
                ctx.bezierCurveTo(r * 1.05, -r * 0.35, r * 1.05, r * 0.35, r * 0.4, r * 0.5);
                ctx.bezierCurveTo(-r * 0.2, r * 0.62, -r * 0.95, r * 0.45, -r, 0);
                ctx.closePath();
                ctx.fillStyle = i % 3 == 1 ? "rgba(150,30,28,1)" : i % 3 == 2 ? "rgba(122,22,22,1)" : "rgba(172,44,36,1)";
                ctx.fill();
                ctx.strokeStyle = "rgba(40,6,4,0.95)"; ctx.lineWidth = lw; ctx.stroke();
                // żyłka tłuszczu — tylko gdy kawałek dość duży (z daleka byłyby same pasy)
                if (r > 5)
                {
                    ctx.strokeStyle = "rgba(232,196,176,0.7)"; ctx.lineWidth = Math.Max(0.5, r * 0.09);
                    ctx.beginPath(); ctx.moveTo(-r * 0.7, -r * 0.15); ctx.quadraticCurveTo(0, -r * 0.42, r * 0.6, -r * 0.1); ctx.stroke();
                }
                if (i % 3 == 0 && r > 3.5)
                {
                    // kość
                    ctx.fillStyle = "rgba(236,224,200,1)"; ctx.strokeStyle = "rgba(40,6,4,0.95)"; ctx.lineWidth = Math.Max(0.6, lw * 0.8);
                    ctx.beginPath(); ctx.roundRect(r * 0.5, -r * 0.12, r * 0.75, r * 0.22, r * 0.1); ctx.fill(); ctx.stroke();
                    ctx.beginPath(); ctx.arc(r * 1.25, -r * 0.08, r * 0.14, 0, Math.PI * 2); ctx.arc(r * 1.25, r * 0.12, r * 0.13, 0, Math.PI * 2); ctx.fill();
                }
                ctx.restore();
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

        /// <summary>
        /// Worek z grubego płótna, zawiązany sznurkiem, z jabłkami w rozchylonym wylocie (`mieso` — z kawałkami mięsa); pusty
        /// — opadły i pomarszczony.
        /// </summary>
        static void worek(IPlotno ctx, double sx, double dno, double z, double pelno, double ziarno, bool mieso = false)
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
                if (mieso) kupkaMiesa(ctx, szyja * 0.95, Z * (0.06 + 0.2 * pelno), lw * 0.7, 0.3 + 0.7 * pelno, ziarno);
                else RysWiadra.kupkaJablek(ctx, szyja * 0.95, Z * (0.06 + 0.2 * pelno), lw * 0.7, 0.35 + 0.65 * pelno);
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

        /// <summary>(6.12) Trup w rękach ludu i w rzeźni — w skali ludu (potępieni na tarasie są drobniejsi od duszków ludu).</summary>
        const double TRUP_W_KRYPCIE = 1.3;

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
            var zapasy = Zapasy.Aktywne(sim);
            if (!zapasy && !Tobolki.Aktywne(sim)) return;
            var z = cam.zoom;
            foreach (var c in sim.creatures)
            {
                if (c.dead) continue;
                // (6.12) mięso w rękach, wór małego zapasu
                if (c.niesieMieso is double nm && nm > 0) niesioneMieso(ctx, sim, cam, c, nm, teraz);
                if (c.tobolekStan != null || (c.tobolek ?? 0) > 0) worNaPlecach(ctx, sim, cam, c, teraz);
                if (!zapasy || !(c.niesieTrup is double n) || n <= 0) continue;
                // (20.12) niosący stoi w głębi (ChodWGlab) — trup na jego plecach też
                var (sx, sy, gs) = Glebia3D.przyPostaci(cam, c, c.x, c.y + 1);
                var h = Figury.wysokoscPostaci(c, z) * gs;
                sy -= Figury.uniesienieNaTarasie(sim, c) * z;
                if (sx < -h * 2 || sx > cam.vw + h * 2 || sy < -h * 2 || sy > cam.vh + h * 2) continue;
                var kier = c.face >= 0 ? 1 : -1;
                var hV = wysokoscPotepionego(z) * TRUP_W_KRYPCIE;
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
                // (11.12) łąka: owca przerzucona przez kark (w rzeźni — zsuwa ją na ziemię przed siebie)
                if (wariant >= Owce.WARIANT)
                {
                    if (c.rzeznia == "kladzie")
                    {
                        var tF = ZegarGry.tikZUlamkiem(sim, teraz);
                        var k = Math.Max(0, Math.Min(1, (tF - (c.rzezniaOd ?? tF)) / Mieso.T_KLADZIE));
                        var p0 = new RysZwierzeta.PozaOwcy { kier = kier, skala = wariant - Owce.WARIANT >= 4 ? 0.6 : 0.9, wariant = (wariant - Owce.WARIANT) % 4, stan = "martwa" };
                        RysZwierzeta.owca(ctx, sx + kier * h * (0.1 + 0.45 * k), sy - h * 0.75 * (1 - k), z, p0);
                        continue;
                    }
                    RysZwierzeta.owcaNaPlecach(ctx, sx - kier * h * 0.04, sy - h * (naLinie ? 0.74 : 0.82), z, wariant, kier, krok);
                    continue;
                }
                if (wariant == 1) p.polowa = "gora";
                if (wariant == 4) p.bezGlowy = true;
                // (6.12) w rzeźni zdejmuje trupa z pleców i kładzie go przed sobą na ziemi
                if (c.rzeznia == "kladzie")
                {
                    var tF = ZegarGry.tikZUlamkiem(sim, teraz);
                    var k = Math.Max(0, Math.Min(1, (tF - (c.rzezniaOd ?? tF)) / Mieso.T_KLADZIE));
                    kladzieTrupa(ctx, sx, sy, h, hV, kier, k, wariant, c.id);
                    continue;
                }
                ctx.save();
                ctx.translate(sx + kier * h * 0.05, sy - h * (naLinie ? 0.74 : 0.8));
                // oś x w tył (od twarzy niosącego)
                ctx.scale(-kier, 1);
                ctx.rotate(krok * 0.12);
                Ludzik.rysujLudzika(ctx, hV, p);
                ctx.restore();
            }
        }

        /// <summary>
        /// Kładzenie trupa (`k` 0…1): najpierw zsuwa go z ramienia przed siebie (tułów obraca się z pleców ku ziemi), potem
        /// opuszcza go na ziemię przed sobą — tam, gdzie w rzeźni będzie leżał. `sy` — stopy niosącego.
        /// </summary>
        static void kladzieTrupa(IPlotno ctx, double sx, double sy, double h, double hV, double kier, double k, double wariant, double ziarno)
        {
            double m(double a, double b, double u) => a + (b - a) * u;
            // poza: z przerzuconego przez ramię (jak przy niesieniu) płynnie w bezwładnego trupa na ziemi (jak w rzeźni)
            var e = k * k * (3 - 2 * k);
            var a = Ludzik.pozaTrup(1 + los(ziarno) * 4);
            var p = Ludzik.pozaStoi();
            p.tulow = m(Math.PI / 2 + 0.4, a.tulow, e); p.glowa = m(1.1, a.glowa, e);
            p.ramieL = m(0.1, a.ramieL, e); p.lokiecL = m(0.2, a.lokiecL, e); p.ramieP = m(-0.15, a.ramieP, e); p.lokiecP = m(0.15, a.lokiecP, e);
            p.udoL = m(0.05, a.udoL, e); p.kolanoL = m(0.5, a.kolanoL, e); p.udoP = m(-0.1, a.udoP, e); p.kolanoP = m(0.7, a.kolanoP, e);
            p.usta = 0.7; p.bloto = 1; p.krew = m(0.8, 0.6, e);
            if (wariant == 1) p.polowa = "gora";
            if (wariant == 4) p.bezGlowy = true;
            // droga bioder: z barku najpierw przed siebie, potem w dół — tam, gdzie trup będzie leżał (przed niosącym)
            var ux = 1 - (1 - k) * (1 - k);
            var uy = k * k;
            double x = m(sx + kier * h * 0.05, sx + kier * h * 0.62, ux), y = m(sy - h * 0.8, sy - hV * 0.08, uy);
            ctx.save();
            ctx.translate(x, y);
            ctx.scale(-kier, 1);
            // przechyla się, zsuwając z ramienia
            ctx.rotate(-Math.Sin(k * Math.PI) * 0.35);
            Ludzik.rysujLudzika(ctx, hV, p);
            ctx.restore();
        }

        /// <summary>Stopy postaci na ekranie (x, y) i jej wysokość; null — poza ekranem.</summary>
        static (double sx, double sy, double h)? stopy(Sim sim, Camera cam, Creature c)
        {
            // (20.12) pod ziemią postać stoi w głębi (ChodWGlab) — to, co niesie, też
            var (sx, sy, gs) = Glebia3D.przyPostaci(cam, c, c.x, c.y + 1);
            var h = Figury.wysokoscPostaci(c, cam.zoom) * gs;
            sy -= Figury.uniesienieNaTarasie(sim, c) * cam.zoom;
            if (sx < -h * 2 || sx > cam.vw + h * 2 || sy < -h * 2 || sy > cam.vh + h * 2) return null;
            return (sx, sy, h);
        }

        /// <summary>
        /// Mięso niesione w rękach (z rzeźni do worka): kupka płatów przy piersi, kołysze się w rytm kroku; przy wkładaniu —
        /// opada z rąk do wylotu worka.
        /// </summary>
        static void niesioneMieso(IPlotno ctx, Sim sim, Camera cam, Creature c, double n, double teraz)
        {
            if (!(stopy(sim, cam, c) is var (sx, sy, h))) return;
            var kier = c.face >= 0 ? 1 : -1;
            var krok = JsM.Sin(teraz * 0.012 + c.id) * h * 0.012;
            double x = sx + kier * h * 0.2, y = sy - h * 0.48 + krok;
            if (c.rzeznia == "wklada" && Wiadro.wiadroId(sim, c.rzezniaWorek) is { } wd)
            {
                var tF = ZegarGry.tikZUlamkiem(sim, teraz);
                var k = Math.Max(0, Math.Min(1, (tF - (c.rzezniaOd ?? tF)) / Mieso.T_WKLADA));
                double wx = cam.toScreenX(wd.x + 0.5), wy = cam.toScreenY(wd.y + 1) - Math.Max(10, cam.zoom * 1.6) * 0.85;
                x += (wx - x) * k; y += (wy - y) * k - Math.Sin(k * Math.PI) * h * 0.12;
            }
            ctx.save();
            ctx.translate(x, y);
            kupkaMiesa(ctx, h * 0.17, h * 0.1, Math.Max(1, cam.zoom * 0.04), Math.Min(1, n / Mieso.Z_CZLOWIEKA), c.id);
            ctx.restore();
        }

        /// <summary>
        /// Wór małego zapasu: przy pakowaniu stoi otwarty przed postacią i co chwilę wpada do niego jabłko (albo kawałek mięsa);
        /// niesiony — na plecach (grabarz ma go już w duszku — rysuje się tylko u mnichów i rycerzy).
        /// </summary>
        static void worNaPlecach(IPlotno ctx, Sim sim, Camera cam, Creature c, double teraz)
        {
            if (!(stopy(sim, cam, c) is var (sx, sy, h))) return;
            var kier = c.face >= 0 ? 1 : -1;
            var n = c.tobolek ?? 0;
            var mieso = n > 0 && n - (c.tobolekMieso ?? 0) <= 0;
            if (c.tobolekStan == "pakuje" || c.tobolekStan == "bierze" && c.czynnosc == "pakuje" || c.tobolekStan == "do" && c.czynnosc == "pakuje")
            {
                // otwarty wór na ziemi przed postacią
                var pelno = c.tobolekIle is double ile && ile > 0 ? Math.Min(1, n / ile) : Math.Min(1, n / Tobolki.UDZWIG);
                worek(ctx, sx + kier * h * 0.32, sy, cam.zoom * 0.62, Math.Max(0.25, pelno), c.id, mieso);
                // co chwilę leci do niego jabłko z worka/wiadra obok
                var wd = Wiadro.wiadroId(sim, c.tobolekCel);
                if (wd != null && c.tobolekStan == "pakuje")
                {
                    var f = (teraz * 0.0016 + c.id * 0.37) % 1;
                    double ax = cam.toScreenX(wd.x + 0.5), ay = cam.toScreenY(wd.y + 1) - Math.Max(10, cam.zoom * 1.6) * 0.9;
                    double bx = sx + kier * h * 0.32, by = sy - cam.zoom * 0.62 * 0.9;
                    double x = ax + (bx - ax) * f, y = ay + (by - ay) * f - Math.Sin(f * Math.PI) * h * 0.35;
                    var r = Math.Max(2, cam.zoom * 0.11);
                    ctx.save();
                    ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2);
                    ctx.fillStyle = Mieso.jablekW(wd) > 0 ? "rgba(196,64,44,1)" : "rgba(150,30,28,1)"; ctx.fill();
                    ctx.strokeStyle = OBRYS; ctx.lineWidth = Math.Max(0.8, r * 0.3); ctx.stroke();
                    ctx.restore();
                }
                return;
            }
            if (n <= 0 || Trzewia.Symulacja.Lud.rolaPostaci(c) == "robotnik") return;
            // na plecach: wór przewiązany przez ramię, kołysze się w rytm kroku
            var krok = JsM.Sin(teraz * 0.012 + c.id) * 0.08;
            ctx.save();
            ctx.translate(sx - kier * h * 0.24, sy - h * 0.55);
            ctx.rotate(-kier * 0.25 + krok);
            worek(ctx, 0, h * 0.24, cam.zoom * 0.42, Math.Min(1, n / Tobolki.UDZWIG), c.id, mieso);
            ctx.restore();
            ctx.strokeStyle = "rgba(70,52,30,1)"; ctx.lineWidth = Math.Max(1, cam.zoom * 0.05);
            ctx.beginPath(); ctx.moveTo(sx - kier * h * 0.22, sy - h * 0.66); ctx.lineTo(sx + kier * h * 0.06, sy - h * 0.58); ctx.stroke();
        }
    }
}
