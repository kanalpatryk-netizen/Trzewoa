// (Krąg ze zmianami, 6.12 — użytkownik: „znacznie dopracuj wygląd planszy, poruszanie się tam ma być wyzwaniem”)
// TEREN TARASU — rysunek odcinków z Symulacja/TerenTarasu.cs:
//  - GRZĘZAWISKO: zapadnięte, tłuste błoto z łuną w lustrze, bąble pękają, toną w nim żarłocy (głowy, ręce); kto w nie
//    wejdzie, grzęźnie po kolana i wyżej — przód błota (rysujPrzod, po postaciach) zakrywa mu nogi;
//  - RUMOWISKO: zwalone głazy, mokre od deszczu, od spodu rozgrzane łuną, między nimi kości — lud się po nich wspina;
//  - POKOT CIAŁ: żarłocy leżą na sobie warstwami, drgają, któryś pełznie po innych — trzeba po nich przełazić;
//  - KŁADKA przy szybach: deski rzucone na błoto nad szybem ze światłem i wokół liny — jedyny równy grunt.
// Postać na tarasie stoi na terenie: uniesienie (głazy, ciała w górę, grzęzawisko w dół) — Figury.uniesienieNaTarasie,
// Cerber (KragSwiat) i tłum (Potepieni) też.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Rysunek
{
    public static class RysTeren
    {
        const string TUSZ = "rgba(14,10,8,0.95)";
        static double los(double n) => Pieklo.los(n);
        static double SURFACE_Y => World.SURFACE_Y;

        /// <summary>O ile kafli w górę stoi stopa względem gruntu kręgu (głazy, ciała; w grzęzawisku — w dół).</summary>
        public static double uniesienie(Sim sim, double x) => TerenTarasu.wysokosc(sim, x) - TerenTarasu.zanurzenie(sim, x);

        /// <summary>Gdzie (y kafli) stoi stopa na tarasie w kolumnie x — z terenem.</summary>
        public static double stopa(Sim sim, double x) => KragSwiat.gruntKregu(sim, x) - uniesienie(sim, x);

        /// <summary>Lustro grzęzawiska leży tyle kafli pod gruntem.</summary>
        const double LUSTRO = 0.1;

        static bool widac(Camera cam) => cam.toScreenY(SURFACE_Y - 8) < cam.vh && cam.toScreenY(SURFACE_Y + 2) > 0;

        /// <summary>Teren za postaciami (po gruncie kręgu): grzęzawiska, rumowiska, pokoty ciał i kładka przy szybach.</summary>
        public static void rysujTeren(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var od = TerenTarasu.odcinki(sim);
            if (od.Count == 0 || !widac(cam)) return;
            var t = Nastroj.wolnoRuszac() ? teraz / 1000 : 0;
            var u = Pieklo.wygladzUlewe(Krag.ulewa(sim), teraz);
            var L = Pieklo.luna(teraz);
            var b = Pieklo.blyskawica(teraz, u);
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            kladka(ctx, sim, cam, L, b.a);
            foreach (var o in od)
            {
                if (cam.toScreenX(o.x1 + 2) < 0 || cam.toScreenX(o.x0 - 2) > cam.vw) continue;
                if (o.rodzaj == "bagno") bagno(ctx, sim, cam, o, t, L, b.a, u);
                else if (o.rodzaj == "glazy") glazy(ctx, sim, cam, o, t, L, b.a);
                else ciala(ctx, sim, cam, o, t, L, b.a);
            }
            ctx.restore();
        }

        // ---------------------------------------------------------------- grzęzawisko

        /// <summary>
        /// Jak daleko w głąb tarasu sięga tafla grzęzawiska (kafle nad linią chodu, z boku — perspektywa): prawie cały pas
        /// posadzki tarasu pod lejem (lej zaczyna się 1,5 kafla nad gruntem — KragSwiat.rysujLej).
        /// </summary>
        const double GLEBIA = 1.25;

        /// <summary>Daleki brzeg tafli nad lustrem w kolumnie x: zaokrąglony na końcach, poszarpany.</summary>
        static double wGlab(OdcinekTerenu o, double x)
        {
            double x0 = o.x0 - 0.5, x1 = o.x1 + 0.5;
            var e = Math.Abs(x - (x0 + x1) / 2) / ((x1 - x0) / 2);
            if (e >= 1) return 0;
            return GLEBIA * Math.Sqrt(1 - e * e * e * e) * (0.8 + 0.3 * Pieklo.szum1(x * 0.9 + o.ziarno * 7, 3));
        }

        static double lustro(Sim sim, Camera cam, OdcinekTerenu o, double x, double t)
        {
            var fala = Math.Sin(x * 3.1 + t * 1.7 + o.ziarno) * 0.025 + Math.Sin(x * 1.3 - t * 0.9) * 0.02;
            // lustro poziome: grzęzawisko leży w niecce, grzbiet schodzi w nim do powierzchni (Grzbiet.rowneW)
            return cam.toScreenY(SURFACE_Y + LUSTRO + fala);
        }

        static void bagno(IPlotno ctx, Sim sim, Camera cam, OdcinekTerenu o, double t, double L, double blysk, double u)
        {
            double z = cam.zoom, x0 = o.x0 - 0.5, x1 = o.x1 + 0.5;
            var krok = Math.Max(0.12, 3 / z);
            // brzegi: rozdeptane, wypchnięte błoto (wał) — ciemniejsze, mokre
            ctx.beginPath();
            var pierwszy = true;
            for (var x = x0 - 0.6; x <= x1 + 0.6 + 1e-9; x += krok)
            {
                var k = Math.Min(1, Math.Min(x - (x0 - 0.6), x1 + 0.6 - x) / 0.9);
                var wal = Math.Sin(Math.Max(0, Math.Min(1, k)) * Math.PI) * (x < o.x0 || x > o.x1 ? 0.16 : 0);
                var y = cam.toScreenY(KragSwiat.gruntKregu(sim, x) - wal);
                if (pierwszy) { ctx.moveTo(cam.toScreenX(x), y); pierwszy = false; } else ctx.lineTo(cam.toScreenX(x), y);
            }
            ctx.lineTo(cam.toScreenX(x1 + 0.6), cam.toScreenY(KragSwiat.gruntKregu(sim, x1 + 0.6) + 0.35));
            ctx.lineTo(cam.toScreenX(x0 - 0.6), cam.toScreenY(KragSwiat.gruntKregu(sim, x0 - 0.6) + 0.35));
            ctx.closePath();
            ctx.fillStyle = "rgba(30,22,16,0.96)"; ctx.fill();
            // rozlewisko w głąb tarasu: tafla sięga za linię chodu (daleki brzeg nad nią) — z boku widać płaską, tłustą
            // wodę z odbitą łuną, nie pasek pod stopami
            var yLu = cam.toScreenY(SURFACE_Y + LUSTRO);
            var yDal = cam.toScreenY(SURFACE_Y + LUSTRO - GLEBIA * 1.2);
            ctx.beginPath();
            pierwszy = true;
            for (var x = x0; x <= x1 + 1e-9; x += krok)
            {
                var y = cam.toScreenY(SURFACE_Y + LUSTRO - wGlab(o, x));
                if (pierwszy) { ctx.moveTo(cam.toScreenX(x), y); pierwszy = false; } else ctx.lineTo(cam.toScreenX(x), y);
            }
            ctx.lineTo(cam.toScreenX(x1), yLu + 1); ctx.lineTo(cam.toScreenX(x0), yLu + 1);
            ctx.closePath();
            var tg = ctx.createLinearGradient(0, yDal, 0, yLu);
            tg.addColorStop(0, Barwa.Rgba(150 * L + 120 * blysk, 50 * L + 130 * blysk, 34 + 160 * blysk, 0.96));
            tg.addColorStop(0.3, Barwa.Rgba(88 * L + 60 * blysk, 30 * L + 70 * blysk, 22 + 90 * blysk, 0.97));
            tg.addColorStop(0.75, "rgba(28,19,14,0.98)");
            tg.addColorStop(1, Barwa.Rgba(48 * L + 30 * blysk, 26 * L + 30 * blysk, 18 + 40 * blysk, 0.98));
            ctx.fillStyle = tg; ctx.fill();
            // daleki brzeg: ciemny, rozmiękły wał błota
            ctx.strokeStyle = "rgba(16,11,8,0.92)"; ctx.lineWidth = Math.Max(1, z * 0.07);
            ctx.beginPath();
            pierwszy = true;
            for (var x = x0; x <= x1 + 1e-9; x += krok)
            {
                var y = cam.toScreenY(SURFACE_Y + LUSTRO - wGlab(o, x)) - z * 0.02;
                if (pierwszy) { ctx.moveTo(cam.toScreenX(x), y); pierwszy = false; } else ctx.lineTo(cam.toScreenX(x), y);
            }
            ctx.stroke();
            // połysk w głębi: poziome smugi łuny, dalej gęstsze i jaśniejsze
            ctx.lineWidth = Math.Max(1, z * 0.035);
            for (int i = 0; i < (int)Math.Ceiling(o.x1 - o.x0) * 3; i++)
            {
                var d = los(o.ziarno + i * 37);
                var px = o.x0 + 0.3 + los(o.ziarno + i * 3 + 1) * (o.x1 - o.x0 - 0.6);
                var gl = wGlab(o, px);
                if (gl <= 0.05) continue;
                var dl = (0.25 + los(o.ziarno + i * 5 + 1) * 0.9) * (1 - 0.4 * d);
                var dx = Math.Sin(t * 0.3 + i * 1.3) * 0.2;
                var y = cam.toScreenY(SURFACE_Y + LUSTRO - gl * (0.1 + 0.85 * d));
                ctx.strokeStyle = Barwa.Rgba(190 * L + 60 * blysk, 84 * L + 120 * blysk, 58 + 160 * blysk, (0.12 + 0.3 * d) + 0.3 * blysk);
                ctx.beginPath(); ctx.moveTo(cam.toScreenX(px + dx), y); ctx.lineTo(cam.toScreenX(px + dx + dl), y); ctx.stroke();
            }
            // ręce i głowy z głębi: dalej mniejsze, toną i wynurzają się
            if (z >= 7)
            {
                var rak = (int)Math.Floor((o.x1 - o.x0) / 1.6);
                ctx.lineCap = "round";
                for (int i = 0; i < rak; i++)
                {
                    var px = o.x0 + 0.6 + los(o.ziarno + i * 53) * (o.x1 - o.x0 - 1.2);
                    var gl = wGlab(o, px);
                    if (gl <= 0.15) continue;
                    var d = 0.3 + los(o.ziarno + i * 59) * 0.6;
                    var py = cam.toScreenY(SURFACE_Y + LUSTRO - gl * d);
                    var sk = z * (1 - 0.45 * d);
                    var faza = t * (0.3 + los(o.ziarno + i * 61) * 0.3) + i * 2.1;
                    var wyn = Math.Max(0, Math.Sin(faza));                    // wynurza się i znów tonie
                    if (wyn < 0.05) continue;
                    var sx = cam.toScreenX(px);
                    ctx.strokeStyle = Barwa.Rgba(128, 100, 84, 0.85); ctx.lineWidth = Math.Max(1, sk * 0.09);
                    if (los(o.ziarno + i * 67) < 0.6)
                    {
                        // ramię z rozcapierzoną dłonią
                        var kat = (los(o.ziarno + i * 71) - 0.5) * 0.5 + Math.Sin(t * 2 + i) * 0.08;
                        double ex = sx + Math.Sin(kat) * sk * 0.55 * wyn, ey = py - Math.Cos(kat) * sk * 0.55 * wyn;
                        ctx.beginPath(); ctx.moveTo(sx, py); ctx.lineTo(ex, ey);
                        for (int p = -2; p <= 2; p++) { ctx.moveTo(ex, ey); ctx.lineTo(ex + Math.Sin(kat + p * 0.35) * sk * 0.12, ey - Math.Cos(kat + p * 0.35) * sk * 0.12); }
                        ctx.stroke();
                    }
                    else
                    {
                        // czubek głowy z otwartymi ustami
                        ctx.fillStyle = Barwa.Rgba(128, 100, 84, 0.85);
                        ctx.beginPath(); ctx.ellipse(sx, py - sk * 0.08 * wyn, sk * 0.13, sk * 0.11 * wyn + 0.5, 0, Math.PI, Math.PI * 2); ctx.fill();
                        ctx.fillStyle = "rgba(20,10,8,0.9)";
                        ctx.fillRect(sx - sk * 0.03, py - sk * 0.07 * wyn, sk * 0.06, sk * 0.05 * wyn + 0.5);
                    }
                    // krąg na wodzie wokół
                    ctx.strokeStyle = Barwa.Rgba(160 * L, 80 * L, 60 * L, 0.45); ctx.lineWidth = 1;
                    ctx.beginPath(); ctx.ellipse(sx, py, sk * 0.22, sk * 0.04, 0, 0, Math.PI * 2); ctx.stroke();
                }
            }
            // opar nad grzęzawiskiem (cięższy w ulewie)
            var yOp = cam.toScreenY(SURFACE_Y + LUSTRO - GLEBIA - 1.1);
            var op = ctx.createLinearGradient(0, yOp, 0, yLu);
            op.addColorStop(0, "rgba(110,60,46,0)");
            op.addColorStop(0.6, Barwa.Rgba(110 * L, 60 * L, 46 * L, 0.1 + 0.06 * u));
            op.addColorStop(1, "rgba(110,60,46,0)");
            ctx.fillStyle = op;
            ctx.fillRect(cam.toScreenX(o.x0), yOp, (o.x1 - o.x0) * z, yLu - yOp);
            // lustro błota: w nim czerwone niebo (w błysku — sine), tłusty połysk
            ctx.beginPath();
            pierwszy = true;
            for (var x = x0; x <= x1 + 1e-9; x += krok)
            {
                var y = lustro(sim, cam, o, x, t);
                if (pierwszy) { ctx.moveTo(cam.toScreenX(x), y); pierwszy = false; } else ctx.lineTo(cam.toScreenX(x), y);
            }
            for (var x = x1; x >= x0 - 1e-9; x -= krok) ctx.lineTo(cam.toScreenX(x), cam.toScreenY(KragSwiat.gruntKregu(sim, x) + LUSTRO + 0.3));
            ctx.closePath();
            var yL = cam.toScreenY(KragSwiat.gruntKregu(sim, (o.x0 + o.x1) / 2) + LUSTRO);
            var g = ctx.createLinearGradient(0, yL - z * 0.05, 0, yL + z * 0.3);
            g.addColorStop(0, Barwa.Rgba(120 * L + 130 * blysk, 40 * L + 140 * blysk, 26 + 170 * blysk, 0.95));
            g.addColorStop(0.35, Barwa.Rgba(44 + 30 * blysk, 24 + 30 * blysk, 18 + 40 * blysk, 0.97));
            g.addColorStop(1, "rgba(20,14,10,0.98)");
            ctx.fillStyle = g; ctx.fill();
            // połysk: smugi odbitej łuny
            ctx.strokeStyle = Barwa.Rgba(200 * L + 50 * blysk, 90 * L + 120 * blysk, 60 + 160 * blysk, 0.35 + 0.4 * blysk);
            ctx.lineWidth = Math.Max(1, z * 0.04);
            ctx.beginPath();
            for (int i = 0; i < (int)Math.Ceiling(o.x1 - o.x0) * 2; i++)
            {
                var px = o.x0 + 0.3 + los(o.ziarno + i * 3) * (o.x1 - o.x0 - 0.6);
                var dl = 0.3 + los(o.ziarno + i * 5) * 0.8;
                var dx = Math.Sin(t * 0.4 + i) * 0.15;
                var y = lustro(sim, cam, o, px, t) + z * 0.03;
                ctx.moveTo(cam.toScreenX(px + dx), y); ctx.lineTo(cam.toScreenX(px + dx + dl), y);
            }
            ctx.stroke();
            var h = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
            // toną: głowy z otwartymi ustami i ręce sięgające nieba (dół zakryje przód błota)
            var tonacych = (int)Math.Floor((o.x1 - o.x0) / 2.2);
            ctx.save();
            ctx.beginPath(); ctx.rect(cam.toScreenX(o.x0 - 1), -10, (o.x1 - o.x0 + 2) * z, cam.toScreenY(SURFACE_Y + LUSTRO - 0.02) + 10); ctx.clip();
            for (int i = 0; i < tonacych && h >= 12; i++)
            {
                var px = o.x0 + 0.9 + (i + 0.5) / tonacych * (o.x1 - o.x0 - 1.8) + (los(o.ziarno + i * 11) - 0.5) * 0.8;
                var faza = t * (0.25 + los(o.ziarno + i * 13) * 0.2) + i * 1.7;
                var zan = 0.5 + 0.12 * Math.Sin(faza);                       // jak głęboko (część wzrostu)
                var y = lustro(sim, cam, o, px, t);
                var poza = Ludzik.pozaWyje(t * 0.7 + i, o.ziarno + i);
                poza.tulow = -0.05 + Math.Sin(faza * 1.3) * 0.15; poza.glowa = -0.5;
                poza.ramieL = Math.PI - 0.35 + Math.Sin(faza * 2.1) * 0.25; poza.lokiecL = 0.2;
                poza.ramieP = Math.PI + 0.3 + Math.Sin(faza * 1.7 + 1) * 0.3; poza.lokiecP = -0.3;
                poza.udoL = 0; poza.kolanoL = 0; poza.udoP = 0.1; poza.kolanoP = 0.1;
                if (los(o.ziarno + i * 17) < 0.4) { poza.ramieP = 0.4; poza.lokiecP = 0.4; }
                ctx.save();
                ctx.translate(cam.toScreenX(px), y + h * zan);
                ctx.scale(los(o.ziarno + i * 19) < 0.5 ? 1 : -1, 1);
                Ludzik.rysujLudzikaDuszkiem(ctx, h, poza);
                ctx.restore();
            }
            ctx.restore();
            // bąble: rosną na lustrze i pękają (krąg)
            if (z >= 5)
            {
                ctx.lineWidth = Math.Max(1, z * 0.03);
                var babli = (int)Math.Ceiling((o.x1 - o.x0) * 1.5);
                for (int i = 0; i < babli; i++)
                {
                    var okr = 1.6 + los(o.ziarno + i * 7) * 2.4;
                    var f = ((t + los(o.ziarno + i * 3) * okr) % okr) / okr;
                    var cykl = Math.Floor((t + los(o.ziarno + i * 3) * okr) / okr);
                    var px = o.x0 + 0.3 + los(o.ziarno + i * 5 + cykl * 13) * (o.x1 - o.x0 - 0.6);
                    var d = los(o.ziarno + i * 9 + cykl * 17) * 0.85;
                    double sx = cam.toScreenX(px), sy = lustro(sim, cam, o, px, t) - wGlab(o, px) * d * z;
                    var zw = z;
                    z *= 1 - 0.45 * d;
                    if (f < 0.75)
                    {
                        var r = z * (0.04 + 0.12 * f / 0.75);
                        ctx.fillStyle = "rgba(38,26,18,0.95)";
                        ctx.beginPath(); ctx.arc(sx, sy, r, Math.PI, Math.PI * 2); ctx.fill();
                        ctx.strokeStyle = Barwa.Rgba(190 * L, 90 * L, 60 * L, 0.5);
                        ctx.beginPath(); ctx.arc(sx - r * 0.2, sy - r * 0.2, r * 0.6, Math.PI * 1.15, Math.PI * 1.5); ctx.stroke();
                    }
                    else
                    {
                        var k = (f - 0.75) / 0.25;
                        ctx.strokeStyle = Barwa.Rgba(150 * L, 80 * L, 60 * L, 0.5 * (1 - k));
                        var r = z * (0.12 + k * 0.4);
                        ctx.beginPath(); ctx.ellipse(sx, sy, r, r * 0.22, 0, 0, Math.PI * 2); ctx.stroke();
                    }
                    z = zw;
                }
            }
            // kręgi od deszczu na lustrze
            if (z >= 8)
            {
                ctx.lineWidth = 1;
                var n = (int)Math.Ceiling((o.x1 - o.x0) * (2 + 3 * u));
                for (int i = 0; i < n; i++)
                {
                    var okr = 0.7 + los(o.ziarno + i * 23) * 0.5;
                    var f = ((t + los(o.ziarno + i * 29) * okr) % okr) / okr;
                    var cykl = Math.Floor((t + los(o.ziarno + i * 29) * okr) / okr);
                    var px = o.x0 + 0.2 + los(o.ziarno + i * 31 + cykl * 7) * (o.x1 - o.x0 - 0.4);
                    var d = los(o.ziarno + i * 37 + cykl * 11) * 0.9;
                    var r = z * (0.04 + f * 0.3) * (1 - 0.45 * d);
                    ctx.strokeStyle = Barwa.Rgba(210, 170, 160, 0.35 * (1 - f));
                    ctx.beginPath(); ctx.ellipse(cam.toScreenX(px), lustro(sim, cam, o, px, t) - wGlab(o, px) * d * z, r, r * 0.25, 0, 0, Math.PI * 2); ctx.stroke();
                }
            }
        }

        /// <summary>Błoto zakrywa zanurzone nogi: miękka plama pod lustrem (nad lustrem nic — kolana i tułów widać).</summary>
        static void blotoNaNogach(IPlotno ctx, double sx, double sy, double rx, double ry, double blysk)
        {
            if (rx < 1 || ry < 1) return;
            ctx.save();
            ctx.beginPath(); ctx.rect(sx - rx - 2, sy, rx * 2 + 4, ry + 2); ctx.clip();
            ctx.translate(sx, sy); ctx.scale(1, ry / rx);
            var g = ctx.createRadialGradient(0, 0, 0, 0, 0, rx);
            g.addColorStop(0, Barwa.Rgba(34 + 30 * blysk, 26 + 30 * blysk, 20 + 40 * blysk, 0.99));
            g.addColorStop(0.72, "rgba(30,23,17,0.97)");
            g.addColorStop(1, "rgba(30,23,17,0)");
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.arc(0, 0, rx, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
        }

        /// <summary>Ekranowe y lustra grzęzawiska w kolumnie x albo null (poza grzęzawiskiem) — tłum w nim tonie po kolana.</summary>
        public static double? lustroNaEkranie(Sim sim, Camera cam, double x, double teraz)
        {
            var o = TerenTarasu.gdzie(sim, x);
            if (o == null || o.rodzaj != "bagno") return null;
            return lustro(sim, cam, o, x, Nastroj.wolnoRuszac() ? teraz / 1000 : 0);
        }

        /// <summary>
        /// Przód grzęzawisk (po postaciach i Cerberze): przekrój błota od lustra w dół — zakrywa nogi grzęznących, a wokół
        /// każdego, kto brodzi, błoto faluje kręgiem.
        /// </summary>
        public static void rysujPrzod(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var od = TerenTarasu.odcinki(sim);
            if (od.Count == 0 || !widac(cam)) return;
            var t = Nastroj.wolnoRuszac() ? teraz / 1000 : 0;
            var u = Pieklo.wygladzUlewe(Krag.ulewa(sim), teraz);
            var L = Pieklo.luna(teraz);
            var b = Pieklo.blyskawica(teraz, u);
            var z = cam.zoom;
            var krok = Math.Max(0.12, 3 / z);
            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            foreach (var o in od)
            {
                if (o.rodzaj != "bagno") continue;
                if (cam.toScreenX(o.x1 + 2) < 0 || cam.toScreenX(o.x0 - 2) > cam.vw) continue;
                // (bez przekroju misy na całą szerokość — wyglądał jak skrzynia wkopana w ziemię; nogi grzęznących zakrywa błoto
                // przy każdym z osobna, niżej)
                // lustro z przodu: tłusta krawędź łapie łunę
                ctx.strokeStyle = Barwa.Rgba(150 * L + 80 * b.a, 64 * L + 110 * b.a, 44 + 150 * b.a, 0.4 + 0.3 * b.a);
                ctx.lineWidth = Math.Max(1, z * 0.05);
                ctx.beginPath();
                var pierwszy = true;
                for (var x = o.x0 - 0.2; x <= o.x1 + 0.2 + 1e-9; x += krok)
                {
                    var y = lustro(sim, cam, o, x, t);
                    if (pierwszy) { ctx.moveTo(cam.toScreenX(x), y); pierwszy = false; } else ctx.lineTo(cam.toScreenX(x), y);
                }
                ctx.stroke();
            }
            // kto brodzi — wokół nóg błoto faluje
            var h = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
            ctx.lineWidth = Math.Max(1, z * 0.04);
            foreach (var c in sim.creatures)
            {
                // (17.12) brodzą tylko ci w pasie terenu przy przednim skraju tarasu
                if (c.dead || c.gl is not double gl || gl >= TarasKregu.PAS_TERENU) continue;
                var o = TerenTarasu.gdzie(sim, c.x);
                if (o == null || o.rodzaj != "bagno") continue;
                double sx = cam.toScreenX(c.x), sy = lustro(sim, cam, o, c.x, t);
                var f = (t * 1.4 + c.id * 0.31) % 1;
                ctx.strokeStyle = Barwa.Rgba(170 * L, 90 * L, 60 * L, 0.5 * (1 - f));
                ctx.beginPath(); ctx.ellipse(sx, sy, h * (0.2 + f * 0.35), h * (0.03 + f * 0.04), 0, 0, Math.PI * 2); ctx.stroke();
                blotoNaNogach(ctx, sx, sy, h * 0.34, (TerenTarasu.zanurzenie(sim, c.x) + 0.3) * z, b.a);
                ctx.fillStyle = "rgba(40,28,20,0.95)";
                ctx.beginPath(); ctx.ellipse(sx, sy, h * 0.2, h * 0.035, 0, 0, Math.PI * 2); ctx.fill();
            }
            var cer = Krag.cerberNaPowierzchni(sim);
            if (cer.jest && Krag.cerberNaTarasie(sim) && cer.g < TarasKregu.PAS_TERENU)
            {
                var o = TerenTarasu.gdzie(sim, cer.x);
                if (o != null && o.rodzaj == "bagno")
                {
                    double sx = cam.toScreenX(cer.x), sy = lustro(sim, cam, o, cer.x, t);
                    var f = (t * 0.9) % 1;
                    ctx.strokeStyle = Barwa.Rgba(170 * L, 90 * L, 60 * L, 0.55 * (1 - f));
                    ctx.beginPath(); ctx.ellipse(sx, sy, z * (2.4 + f * 1.6), z * (0.18 + f * 0.12), 0, 0, Math.PI * 2); ctx.stroke();
                    var sk = Zapasy.Aktywne(sim) ? Zapasy.SKALA_CERBERA : 1;
                    blotoNaNogach(ctx, sx, sy, z * 2.3 * sk, (TerenTarasu.zanurzenie(sim, cer.x) * 1.3 + 0.35) * z, b.a);
                }
            }
            ctx.restore();
        }

        // ---------------------------------------------------------------- rumowisko

        static void glazy(IPlotno ctx, Sim sim, Camera cam, OdcinekTerenu o, double t, double L, double blysk)
        {
            var z = cam.zoom;
            var szer = o.x1 - o.x0;
            var n = (int)Math.Round(szer * 1.3) + 2;
            // głazy od największych (z tyłu) do najmniejszych; wierzchołki sięgają profilu, po którym idzie lud
            Span<(double cx, double baza, double hh, double rx, double zi)> g = stackalloc (double, double, double, double, double)[n * 2];
            var m = 0;
            for (int i = 0; i < n; i++)
            {
                var uu = (i + 0.5) / n + (los(o.ziarno + i * 3) - 0.5) * 0.5 / n;
                var cx = o.x0 + 0.2 + uu * (szer - 0.4);
                var wierzch = o.wys * TerenTarasu.profil(o, cx);
                var rx = 0.55 + los(o.ziarno + i * 5) * 0.5;
                var hh = Math.Max(0.4, wierzch + 0.1 + (los(o.ziarno + i * 7) - 0.5) * 0.2);
                var baza = KragSwiat.gruntKregu(sim, cx) + 0.15;
                if (hh > 1.0)
                {
                    // dwa piętra: duży na dole, mniejszy wciśnięty na nim
                    g[m++] = (cx - 0.1, baza, hh * 0.6, rx * 1.3, o.ziarno + i * 7 + 1);
                    g[m++] = (cx + (los(o.ziarno + i * 9) - 0.5) * 0.35, baza - hh * 0.52, hh * 0.5, rx * 0.9, o.ziarno + i * 7 + 2);
                }
                else g[m++] = (cx, baza, hh, rx, o.ziarno + i * 7 + 3);
            }
            // kolejność: wysokie i szerokie najpierw
            for (int i = 1; i < m; i++)
            {
                var a = g[i]; var j = i - 1;
                while (j >= 0 && g[j].rx * g[j].hh < a.rx * a.hh) { g[j + 1] = g[j]; j--; }
                g[j + 1] = a;
            }
            var lw = Math.Max(1, z * 0.06);
            // cień i rozlany szlam u podnóża
            ctx.fillStyle = "rgba(14,9,7,0.7)";
            ctx.beginPath(); ctx.ellipse(cam.toScreenX((o.x0 + o.x1) / 2), cam.toScreenY(KragSwiat.gruntKregu(sim, (o.x0 + o.x1) / 2) + 0.08), (szer / 2 + 0.8) * z, z * 0.22, 0, 0, Math.PI * 2); ctx.fill();
            Span<(double x, double y)> pkt = stackalloc (double, double)[12];
            for (int i = 0; i < m; i++)
            {
                var (cx, baza, hh, rx, zi) = g[i];
                double sx = cam.toScreenX(cx), sDol = cam.toScreenY(baza), sGora = cam.toScreenY(baza - hh);
                var R = rx * z; var H = sDol - sGora;
                // obrys: kanciasty wielokąt (łupany kamień), spód płaski — w ziemi
                const int W = 9;
                for (int k = 0; k <= W; k++)
                {
                    var a = Math.PI + k * Math.PI / W + (los(zi + k * 5) - 0.5) * 0.25;
                    var r = 0.78 + los(zi + k * 3) * 0.3;
                    pkt[k] = (sx + Math.Cos(a) * R * r, Math.Min(sDol, sDol - H * 0.06 + Math.Sin(a) * H * 0.94 * r));
                }
                pkt[0] = (pkt[0].x, sDol); pkt[W] = (pkt[W].x, sDol);
                ctx.beginPath();
                for (int k = 0; k <= W; k++) { if (k == 0) ctx.moveTo(pkt[k].x, pkt[k].y); else ctx.lineTo(pkt[k].x, pkt[k].y); }
                ctx.closePath();
                // kamień: od góry oświetlony czerwonym niebem leja, mokry; od dołu w cieniu błota
                var gr = ctx.createLinearGradient(0, sGora, 0, sDol);
                gr.addColorStop(0, Barwa.Rgba(112 + 40 * L + 100 * blysk, 92 + 14 * L + 110 * blysk, 86 + 120 * blysk, 1));
                gr.addColorStop(0.5, Barwa.Rgba(70 + 14 * L + 50 * blysk, 58 + 50 * blysk, 54 + 60 * blysk, 1));
                gr.addColorStop(1, Barwa.Rgba(34 + 20 * L, 25 + 6 * L, 22, 1));
                ctx.fillStyle = gr; ctx.fill();
                if (z >= 6)
                {
                    ctx.save(); ctx.clip();
                    // ściany łupanego kamienia: jasna lewa ściana (od nieba), ciemna prawa
                    var k1 = 2 + (int)Math.Floor(los(zi * 13) * 3);
                    var k2 = Math.Min(W - 1, k1 + 3);
                    var srodekX = sx + (los(zi * 17) - 0.5) * R * 0.4;
                    var srodekY = sGora + H * (0.45 + los(zi * 19) * 0.2);
                    ctx.fillStyle = Barwa.Rgba(160 + 60 * blysk, 120 + 80 * blysk, 104 + 100 * blysk, 0.22 + 0.2 * blysk);
                    ctx.beginPath(); ctx.moveTo(pkt[0].x, pkt[0].y);
                    for (int k = 1; k <= k1; k++) ctx.lineTo(pkt[k].x, pkt[k].y);
                    ctx.lineTo(srodekX, srodekY); ctx.lineTo(sx - R * 0.3, sDol); ctx.closePath(); ctx.fill();
                    ctx.fillStyle = "rgba(6,3,2,0.38)";
                    ctx.beginPath(); ctx.moveTo(pkt[k2].x, pkt[k2].y);
                    for (int k = k2 + 1; k <= W; k++) ctx.lineTo(pkt[k].x, pkt[k].y);
                    ctx.lineTo(sx + R * 0.2, sDol); ctx.lineTo(srodekX + R * 0.15, srodekY + H * 0.1); ctx.closePath(); ctx.fill();
                    // krawędzie ścian i rysa
                    ctx.strokeStyle = "rgba(12,7,5,0.55)"; ctx.lineWidth = Math.Max(0.8, lw * 0.6);
                    ctx.beginPath();
                    ctx.moveTo(pkt[k1].x, pkt[k1].y); ctx.lineTo(srodekX, srodekY); ctx.lineTo(pkt[k2].x, pkt[k2].y);
                    ctx.moveTo(srodekX, srodekY); ctx.lineTo(srodekX + (los(zi * 23) - 0.5) * R * 0.5, sDol);
                    ctx.stroke();
                    // zacieki deszczu i szlamu
                    ctx.fillStyle = "rgba(10,6,4,0.3)";
                    for (int k = 0; k < 3; k++) ctx.fillRect(sx + (los(zi + k * 13) - 0.5) * R * 1.4, sGora + H * (0.25 + los(zi + k * 29) * 0.2), Math.Max(1, z * 0.05), H * (0.35 + los(zi + k * 17) * 0.45));
                    // łuna z dołu odbita od mokrego spodu
                    ctx.fillStyle = Barwa.Rgba(170 * L, 60 * L, 30 * L, 0.18);
                    ctx.fillRect(sx - R, sDol - H * 0.18, R * 2, H * 0.18);
                    ctx.restore();
                }
                ctx.strokeStyle = TUSZ; ctx.lineWidth = lw;
                ctx.beginPath();
                for (int k = 0; k <= W; k++) { if (k == 0) ctx.moveTo(pkt[k].x, pkt[k].y); else ctx.lineTo(pkt[k].x, pkt[k].y); }
                ctx.stroke();
                // mokry połysk na wierzchu (sine światło burzy)
                ctx.strokeStyle = Barwa.Rgba(190 + 60 * blysk, 196 + 50 * blysk, 210 + 40 * blysk, 0.32 + 0.5 * blysk);
                ctx.lineWidth = Math.Max(1, z * 0.05);
                ctx.beginPath();
                for (int k = 2; k <= 5; k++) { var px = pkt[k].x + R * 0.05; var py = pkt[k].y + H * 0.06; if (k == 2) ctx.moveTo(px, py); else ctx.lineTo(px, py); }
                ctx.stroke();
            }
            // kości i czaszki wciśnięte między głazy
            if (z >= 9)
            {
                var hS = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
                for (int i = 0; i < (int)Math.Ceiling(szer / 2); i++)
                {
                    var px = o.x0 + 0.4 + los(o.ziarno + i * 53) * (szer - 0.8);
                    ctx.save();
                    ctx.translate(cam.toScreenX(px), cam.toScreenY(KragSwiat.gruntKregu(sim, px) + 0.08));
                    ctx.rotate((los(o.ziarno + i * 59) - 0.5) * 0.9);
                    ctx.fillStyle = "rgb(176,160,132)"; ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, z * 0.03);
                    if (i % 2 == 0)
                    {
                        var s = hS * 0.09;
                        ctx.beginPath(); ctx.ellipse(0, -s * 0.9, s, s * 0.85, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
                        ctx.fillStyle = "rgba(14,10,8,0.9)";
                        ctx.fillRect(-s * 0.55, -s * 1.05, s * 0.4, s * 0.35); ctx.fillRect(s * 0.15, -s * 1.05, s * 0.4, s * 0.35);
                    }
                    else { ctx.beginPath(); ctx.rect(-hS * 0.16, -hS * 0.03, hS * 0.32, hS * 0.05); ctx.fill(); ctx.stroke(); }
                    ctx.restore();
                }
            }
        }

        // ---------------------------------------------------------------- pokot ciał

        static void ciala(IPlotno ctx, Sim sim, Camera cam, OdcinekTerenu o, double t, double L, double blysk)
        {
            var z = cam.zoom;
            var szer = o.x1 - o.x0;
            var h = Math.Max(16, z * 1.9 * ustawienia.wielkoscSylwetek);
            var krok = Math.Max(0.15, 3 / z);
            // zwał: błoto i ciała splecione w kopiec (po jego wierzchu idzie lud)
            ctx.beginPath();
            ctx.moveTo(cam.toScreenX(o.x0 - 0.4), cam.toScreenY(KragSwiat.gruntKregu(sim, o.x0 - 0.4) + 0.1));
            for (var x = o.x0; x <= o.x1 + 1e-9; x += krok)
                ctx.lineTo(cam.toScreenX(x), cam.toScreenY(KragSwiat.gruntKregu(sim, x) - o.wys * TerenTarasu.profil(o, x) * 0.78 + 0.05));
            ctx.lineTo(cam.toScreenX(o.x1 + 0.4), cam.toScreenY(KragSwiat.gruntKregu(sim, o.x1 + 0.4) + 0.1));
            ctx.closePath();
            var yG = cam.toScreenY(KragSwiat.gruntKregu(sim, (o.x0 + o.x1) / 2) - o.wys);
            var gm = ctx.createLinearGradient(0, yG, 0, yG + o.wys * z);
            gm.addColorStop(0, Barwa.Rgba(74 + 40 * blysk, 56 + 40 * blysk, 46 + 50 * blysk, 1));
            gm.addColorStop(1, "rgba(30,21,15,1)");
            ctx.fillStyle = gm; ctx.fill();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(1, z * 0.05); ctx.stroke();
            if (h < 14)
            {
                // z daleka: blade plamy ciał na zwale
                ctx.fillStyle = Barwa.Rgba(160 + 60 * blysk, 132 + 60 * blysk, 112 + 70 * blysk, 0.85);
                for (int i = 0; i < (int)Math.Ceiling(szer * 1.4); i++)
                {
                    var px = o.x0 + 0.3 + los(o.ziarno + i * 3) * (szer - 0.6);
                    var wy = o.wys * TerenTarasu.profil(o, px) * 0.78;
                    ctx.beginPath(); ctx.ellipse(cam.toScreenX(px), cam.toScreenY(KragSwiat.gruntKregu(sim, px) - wy * (0.4 + los(o.ziarno + i * 5) * 0.6)), z * 0.55, Math.Max(1, z * 0.14), (los(o.ziarno + i) - 0.5) * 0.4, 0, Math.PI * 2); ctx.fill();
                }
                return;
            }
            // trzy warstwy: wciśnięci w zwał, na nim, na wierzchu (jeden czasem pełznie po innych)
            for (int warstwa = 0; warstwa < 3; warstwa++)
            {
                var ile = warstwa == 0 ? Math.Max(2, (int)Math.Round(szer / 1.2)) : warstwa == 1 ? Math.Max(2, (int)Math.Round(szer / 1.6)) : Math.Max(1, (int)Math.Round(szer / 2.6));
                for (int i = 0; i < ile; i++)
                {
                    var zi = o.ziarno + warstwa * 101 + i * 7;
                    var uu = (i + 0.5) / ile;
                    var zakres = warstwa == 0 ? 1.0 : warstwa == 1 ? 0.75 : 0.45;
                    var px = o.x0 + szer * (0.5 + (uu - 0.5) * zakres) + (los(zi) - 0.5) * 0.4;
                    var wierzch = o.wys * TerenTarasu.profil(o, px) * 0.78;
                    var wy = warstwa == 0 ? wierzch * 0.35 : warstwa == 1 ? wierzch * 0.75 : wierzch;
                    PozaLudzika poza;
                    var r = los(zi * 3);
                    var pelznie = warstwa == 2 && i == ile - 1 && r < 0.6;
                    if (pelznie) poza = Ludzik.pozaCzolga(t * 0.35, 0.5, zi);
                    else if (r < 0.5) poza = Ludzik.pozaLezy(t * (0.4 + los(zi * 5) * 0.5), zi);
                    else poza = Ludzik.pozaTrup(los(zi * 7) * 4);
                    if (warstwa == 0) poza.krew = 0;
                    var lezy = Math.Abs(poza.tulow) > 1.1;
                    ctx.save();
                    ctx.translate(cam.toScreenX(px), cam.toScreenY(KragSwiat.gruntKregu(sim, px) - wy) - h * (lezy ? 0.06 : 0.18));
                    ctx.rotate((los(zi * 13) - 0.5) * 0.35);
                    ctx.scale(los(zi * 11) < 0.5 ? 1 : -1, 1);
                    if (warstwa == 0) ctx.globalAlpha = 0.8;
                    Ludzik.rysujLudzikaDuszkiem(ctx, h, poza);
                    ctx.restore();
                }
            }
            // błoto i krew spływające po zwale
            for (int i = 0; i < (int)Math.Ceiling(szer * 1.5); i++)
            {
                var px = o.x0 + los(o.ziarno + i * 61) * szer;
                var wy = o.wys * TerenTarasu.profil(o, px) * 0.78 * (0.3 + los(o.ziarno + i * 71) * 0.7);
                ctx.fillStyle = i % 4 == 0 ? "rgba(96,16,12,0.55)" : "rgba(34,24,16,0.6)";
                ctx.beginPath(); ctx.ellipse(cam.toScreenX(px), cam.toScreenY(KragSwiat.gruntKregu(sim, px) - wy), z * (0.15 + los(o.ziarno + i * 67) * 0.25), z * 0.05, 0, 0, Math.PI * 2); ctx.fill();
            }
        }

        // ---------------------------------------------------------------- kładka przy szybach

        /// <summary>Deski rzucone na błoto: nad szybem ze światłem (dwie belki po bokach światła) i plac przy linie.</summary>
        static void kladka(IPlotno ctx, Sim sim, Camera cam, double L, double blysk)
        {
            var w = sim.world; var z = cam.zoom;
            var pol = (int)Nastawy.NastawySwiat.SWIAT.warstwy.szyb >> 1;
            double xa = w.szybX - pol - 2.2, xb = w.szybWiadraX + 2.6;
            if (cam.toScreenX(xb) < 0 || cam.toScreenX(xa) > cam.vw) return;
            var lw = Math.Max(1, z * 0.05);
            var y0 = cam.toScreenY(SURFACE_Y) - z * 0.02;
            // deski: kilka nierównych, porzuconych, przegniłych
            double x = xa; var i = 0;
            // (20.12) na tarasie w 3D nad wylotami szybów desek nie ma — tam zieją otwory (OtworyTarasu)
            var trzyD = RysTaras.jest(sim);
            while (x < xb)
            {
                var dl = 1.4 + los(i * 7 + 3) * 1.6;
                var x2 = Math.Min(xb, x + dl);
                if (trzyD)
                {
                    var nad = false;
                    foreach (var o in TarasKregu.otwory(sim)) if (x2 > o.x0 - 0.15 && x < o.x1 + 0.15) { nad = true; break; }
                    if (nad) { x = x2 + 0.08 + los(i * 13) * 0.25; i++; continue; }
                }
                var gr = z * (0.12 + los(i * 5) * 0.05);
                var tilt = (los(i * 11) - 0.5) * z * 0.12;
                double sxa = cam.toScreenX(x + 0.05), sxb = cam.toScreenX(x2 - 0.05);
                ctx.save();
                ctx.beginPath();
                ctx.moveTo(sxa, y0 - gr + tilt); ctx.lineTo(sxb, y0 - gr - tilt); ctx.lineTo(sxb, y0 - tilt); ctx.lineTo(sxa, y0 + tilt); ctx.closePath();
                var g = ctx.createLinearGradient(0, y0 - gr, 0, y0);
                g.addColorStop(0, Barwa.Rgba(96 + 60 * blysk + 30 * L, 72 + 50 * blysk + 8 * L, 48 + 60 * blysk, 1));
                g.addColorStop(1, Barwa.Rgba(46 + 20 * blysk, 32 + 16 * blysk, 22 + 20 * blysk, 1));
                ctx.fillStyle = g; ctx.fill();
                ctx.strokeStyle = TUSZ; ctx.lineWidth = lw; ctx.stroke();
                if (z >= 8)
                {
                    // słoje i gwoździe
                    ctx.strokeStyle = "rgba(20,12,8,0.45)"; ctx.lineWidth = Math.Max(0.6, lw * 0.5);
                    ctx.beginPath(); ctx.moveTo(sxa + z * 0.2, y0 - gr * 0.5); ctx.lineTo(sxb - z * 0.2, y0 - gr * 0.45); ctx.stroke();
                    ctx.fillStyle = "rgba(30,24,22,0.9)";
                    ctx.fillRect(sxa + z * 0.12, y0 - gr * 0.65, Math.Max(1, z * 0.05), Math.Max(1, z * 0.05));
                    ctx.fillRect(sxb - z * 0.17, y0 - gr * 0.65, Math.Max(1, z * 0.05), Math.Max(1, z * 0.05));
                }
                ctx.restore();
                x = x2 + 0.08 + los(i * 13) * 0.25; i++;
            }
        }
    }
}
