// Port: krag-3-beta/src/render/pomnik.ts — różnice trybu Kręgu Trzeciego (Krag.Wlaczony). Na dnie trzewi zamiast
// posągu demona stoi zapieczętowane zejście do kręgu czwartego: kamienne koło na cokole, w nim wyryty trójgłowy pies,
// runy, na krzyż dwa łańcuchy. Modlitwa kruszy pieczęć (rysy świecą czerwono od spodu); rozpad otwiera zejście (czarna
// studnia, łuna i ogień z dołu). Z góry zeskakuje Cerber, ląduje i wyje na trzy gardła; boss na mapie to Cerber
// (Rysunek/Krag/Cerber.cs), a po ostatniej ściętej głowie wali się w kałużę krwi — żadnego świętego światła.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyPomnik;

namespace Trzewia.Rysunek
{
    public static partial class RysPomnik
    {
        static readonly PozaCerbera pozaPieczeci = new PozaCerbera(), pozaWstaje = new PozaCerbera(), pozaKona = new PozaCerbera();

        /// <summary>Posąg w trybie kręgu: cokół, pieczęć zejścia, odłamki po świeżym pęknięciu, gruz od stanu 2.</summary>
        static void rysujPosagKregu(IPlotno ctx, double bx, double by, double H, double z, double stan, double teraz, double swieze, bool ruch)
        {
            var drga = ruch && swieze > 0 ? Math.Sin(teraz * 0.09) * H * 0.006 * swieze : 0;
            var top = cokol(ctx, bx, by, H, false, z);
            pieczec(ctx, bx + drga, top, H, z, stan, ruch ? teraz : 0, swieze, 1);
            if (swieze > 0) odlamki(ctx, bx, top, H, 1 - swieze, stan, z);
            if (stan >= 2) gruz(ctx, bx + H * 0.24, top, H * 0.35, 1, teraz, z);
        }

        /// <summary>Rozpad pieczęci (`k` 0…1): drży, rysy płoną, łańcuchy się naprężają — potem pęka i otwiera zejście.</summary>
        static void rozpadKregu(IPlotno ctx, double bx, double by, double H, double z, double k, double teraz, bool ruch)
        {
            const double PEK = 0.45;
            var top = cokol(ctx, bx, by, H, k >= PEK, z);
            var drga = ruch ? Math.Sin(teraz * 0.11) * H * 0.012 * gladko(k / PEK) : 0;
            if (k < PEK)
            {
                pieczec(ctx, bx + drga, top, H, z, 3, teraz, gladko(k / PEK), 1 + gladko(k / PEK));
                return;
            }
            var kk = (k - PEK) / (1 - PEK);
            otworZejscia(ctx, bx, top, H, teraz, gladko(kk * 2));
            gruz(ctx, bx, by, H, gladko(kk * 1.6), teraz, z);
            var L = warstwaPieczeci(ctx, H, z, teraz);
            rozbite(ctx, bx, top - H * 0.42, H * 0.5, kk, 300, 1, () => { ctx.drawImage(L.c, 0, 0, L.cw, L.ch, bx - L.ox, top - L.oy, L.W, L.Hh); });
        }

        /// <summary>Po rozpadzie: rozbity cokół, otwarte zejście, kopiec gruzu; w fazie „wychodzi” z góry zeskakuje Cerber.</summary>
        static void poRozpadzieKregu(IPlotno ctx, Sim sim, Camera cam, double bx, double by, double H, double z, string faza, double teraz)
        {
            var top = cokol(ctx, bx, by, H, true, z);
            otworZejscia(ctx, bx, top, H, teraz, 1);
            gruz(ctx, bx, by, H, 1, teraz, z);
            // (20.12) pieczęć stoi w głębi krypty (Glebia3D), a otwór w półce to skała przekroju — rysuje się na przekroju
            if (faza is "otwarty" or "ofiara" or "zapada") Glebia3D.naPrzekroju(ctx, cam, () => otworWPolce(ctx, sim, cam, teraz));
            if (faza == "wychodzi")
            {
                var s = sim.lud.pomnik!;
                rysujWstajacegoCerbera(ctx, bx, by, Duszki.DuszkiDemona.wysokoscDemona(cam.zoom), Math.Min(1, (sim.tick - s.od) / POMNIK.wyjscie), teraz);
            }
            else if (faza == "ofiara" || faza == "zapada") ofiaraNaOltarzu(ctx, sim, cam, bx, by, top, H, faza, teraz);
        }

        /// <summary>
        /// 17.12 — ofiara z łbów: niosący kładzie trzy łby Cerbera na brzegu zejścia (w tikach z OfiaraZGlow.KLADZIE,
        /// każdy spada z rąk i ląduje), łuna z dołu rośnie z każdym łbem; w „zapada” od zejścia rozchodzą się pęknięcia,
        /// gruz sypie się w głąb, a cała komora ciemnieje — ziemia pod nimi się zapada.
        /// </summary>
        /// <summary>
        /// (20.12) Rozpad pieczęci przebił półkę nad ostatnią kryptą: w posadzce półki postrzępiony otwór, przez skałę pod nią
        /// szyb do sklepienia krypty, z dołu łuna. Nad nim niosący rozhuśtują tobół z łbami i puszczają go w dół.
        /// </summary>
        static void otworWPolce(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world;
            var xo = LbyNaLinach.xOtworu(sim);
            var (_, oy) = OfiaraZGlow.miejsceOfiary(sim);
            var fx = Math.Floor(xo);
            // skała pod półką: od posadzki do pierwszej pustki (sklepienie krypty)
            var dno = oy + 1;
            while (dno < oy + 12 && !w.passable(fx, dno)) dno++;
            if (dno >= oy + 12) return;
            var z = cam.zoom;
            double x0 = cam.toScreenX(xo - 0.62), x1 = cam.toScreenX(xo + 0.62), yG = cam.toScreenY(oy + 1), yD = cam.toScreenY(dno);
            var sek = teraz / 1000;
            ctx.save();
            // szyb przez skałę: postrzępione brzegi
            ctx.beginPath();
            ctx.moveTo(x0, yG);
            const int N = 7;
            for (var i = 1; i <= N; i++) ctx.lineTo(x0 + (los(i * 5 + 1) - 0.3) * z * 0.16, yG + (yD - yG) * i / N);
            for (var i = N; i >= 0; i--) ctx.lineTo(x1 - (los(i * 7 + 3) - 0.3) * z * 0.16, yG + (yD - yG) * i / N);
            ctx.closePath();
            var g = ctx.createLinearGradient(0, yG, 0, yD);
            g.addColorStop(0, "rgb(6,4,4)"); g.addColorStop(0.7, "rgb(22,6,4)"); g.addColorStop(1, Barwa.Rgba(120 + 30 * Math.Sin(sek * 3), 30, 10, 1));
            ctx.fillStyle = g; ctx.fill();
            ctx.strokeStyle = "rgba(0,0,0,0.7)"; ctx.lineWidth = Math.Max(1, z * 0.06); ctx.stroke();
            // wylot w posadzce półki (z lekka z góry) i łuna z krypty
            ctx.fillStyle = "rgb(5,3,3)";
            ctx.beginPath(); ctx.ellipse((x0 + x1) / 2, yG, (x1 - x0) * 0.55, z * 0.14, 0, 0, Math.PI * 2); ctx.fill();
            ctx.globalCompositeOperation = "lighter";
            var gl = ctx.createRadialGradient((x0 + x1) / 2, yD, 0, (x0 + x1) / 2, yD, z * 1.4);
            gl.addColorStop(0, Barwa.Rgba(255, 90, 30, 0.35 + 0.1 * Math.Sin(sek * 4.3))); gl.addColorStop(1, "rgba(120,20,8,0)");
            ctx.fillStyle = gl; ctx.fillRect((x0 + x1) / 2 - z * 1.4, yD - z * 1.4, z * 2.8, z * 2.8);
            ctx.restore();
        }

        static readonly LbyCerbera TOBOL_ZASTEPCZY = new LbyCerbera { nr = { 0, 1, 2 } };

        static void ofiaraNaOltarzu(IPlotno ctx, Sim sim, Camera cam, double bx, double by, double top, double H, string faza, double teraz)
        {
            var s = sim.lud.pomnik!;
            var t = sim.tick - s.od;
            var T = OfiaraZGlow.T_OFIARY;
            double R = H * 0.36, cy = top - R;
            var zapada = faza == "zapada";
            var kZ = zapada ? Math.Min(1, t / OfiaraZGlow.T_ZAPADA) : 0;
            var sek = teraz / 1000;

            // łuna z zejścia: z każdym łbem jaśniej (a w zapadaniu bije na całą komorę)
            var polozone = zapada ? 3 : Array.FindAll(OfiaraZGlow.KLADZIE, f => t >= Math.Round(f * T)).Length;
            var sila = 0.18 + 0.22 * polozone + 0.3 * kZ;
            ctx.save();
            ctx.globalCompositeOperation = "lighter";
            var Ro = R * (3 + 1.2 * polozone + 3 * kZ);
            var g = ctx.createRadialGradient(bx, cy, 0, bx, cy, Ro);
            g.addColorStop(0, Barwa.Rgba(255, 90, 30, Math.Min(0.8, sila * (0.9 + 0.1 * Math.Sin(sek * 4.1)))));
            g.addColorStop(0.4, Barwa.Rgba(170, 30, 10, Math.Min(0.4, sila * 0.4)));
            g.addColorStop(1, "rgba(90,10,5,0)");
            ctx.fillStyle = g; ctx.fillRect(bx - Ro, cy - Ro, Ro * 2, Ro * 2);
            ctx.restore();

            // tobół z łbami: puszczony nad otworem w półce (RysLby.puszczony) spada w kryptę i ląduje na brzegu zejścia
            // w chwili pierwszego łba (KLADZIE[0]); łby w nim zapalają się po kolei
            var L = Zapasy.powierzchnia(sim).lby ?? TOBOL_ZASTEPCZY;
            var tPusc = Math.Round(LbyNaLinach.PUSZCZA * LbyNaLinach.T_RZUT);
            var tLad = Math.Round(OfiaraZGlow.KLADZIE[0] * T);
            // (20.12) puszczony liczy się z rąk niosących na przekroju, a pieczęć stoi w głębi krypty — przelicz na tę głębię
            (double x, double y, double r) start = RysLby.puszczony is { } pu ? Glebia3D.zPrzekroju(cam, pu.x, pu.y, pu.r) : (bx, top - H * 1.4, H * 0.16);
            var rT = start.r;
            double lx = bx, ly = top - H * 0.02 - rT * 0.8;
            if (zapada || t >= tPusc)
            {
                double px, py, obrot;
                if (!zapada && t < tLad)
                {
                    // spadek: przyspiesza (jak kamień), lekko się obraca
                    var f = (t - tPusc) / (tLad - tPusc);
                    px = start.x + (lx - start.x) * f; py = start.y + (ly - start.y) * f * f; obrot = 0.9 * f;
                }
                else
                {
                    var po = zapada ? 9999 : t - tLad;
                    // uderzenie: przysiada i odbija się raz
                    px = lx; py = ly - Math.Max(0, Math.Sin(Math.Min(1, po / 30.0) * Math.PI)) * rT * 0.35; obrot = 0.9 - 0.5 * gladko(po / 30.0);
                    if (zapada) { py += R * 1.8 * gladko(kZ * 1.3 - 0.25); }
                }
                ctx.save();
                if (zapada) ctx.globalAlpha *= 1 - gladko(kZ * 1.5 - 0.5);
                // żar pod każdym łbem: zapala się w swojej chwili (KLADZIE)
                var wLbach = new[] { (-0.42, 0.42), (0.45, 0.45), (0.0, -0.18) };
                for (var i = 0; i < 3; i++)
                {
                    var tk = Math.Round(OfiaraZGlow.KLADZIE[i] * T);
                    if (!zapada && t < tk) continue;
                    var po = zapada ? 9999 : t - tk;
                    double x = px + wLbach[i].Item1 * rT, y = py + wLbach[i].Item2 * rT;
                    ctx.save(); ctx.globalCompositeOperation = "lighter";
                    var zr = rT * (1.1 + 0.25 * Math.Sin(sek * 5 + i));
                    var gz = ctx.createRadialGradient(x, y, 0, x, y, zr * 1.6);
                    gz.addColorStop(0, Barwa.Rgba(255, 120, 50, 0.6 * Math.Min(1, po / 60.0 + 0.4))); gz.addColorStop(1, "rgba(200,40,10,0)");
                    ctx.fillStyle = gz; ctx.fillRect(x - zr * 1.6, y - zr * 1.6, zr * 3.2, zr * 3.2);
                    ctx.restore();
                }
                RysLby.tobol(ctx, L, px, py, rT, obrot, teraz);
                ctx.restore();
            }

            if (!zapada) return;
            // pęknięcia od zejścia na boki posadzki, coraz dłuższe i szersze; z każdego bucha żar
            ctx.save();
            ctx.lineCap = "round";
            for (var i = 0; i < 9; i++)
            {
                var kat = Math.PI * (0.05 + 0.9 * los(i * 13 + 2)) + (i % 2 == 0 ? 0 : Math.PI);
                var dl = H * (0.8 + 1.6 * los(i * 7 + 1)) * gladko(kZ * 1.6 - los(i) * 0.4);
                if (dl <= 0) continue;
                double x0 = bx + Math.Cos(kat) * R * 0.9, y0 = by - H * 0.02;
                ctx.beginPath(); ctx.moveTo(x0, y0);
                double x = x0, y = y0;
                for (var j = 1; j <= 5; j++)
                {
                    x = x0 + Math.Cos(kat) * dl * j / 5 + (los(i * 31 + j) - 0.5) * H * 0.12;
                    y = y0 + Math.Abs(Math.Sin(kat)) * dl * j / 5 * 0.25 + (los(i * 17 + j) - 0.5) * H * 0.06;
                    ctx.lineTo(x, y);
                }
                ctx.strokeStyle = Barwa.Rgba(255, 120, 40, 0.8);
                ctx.lineWidth = Math.Max(1, H * 0.018 * (0.5 + kZ));
                ctx.stroke();
                ctx.strokeStyle = Barwa.Rgba(255, 220, 150, 0.6);
                ctx.lineWidth = Math.Max(0.6, H * 0.006);
                ctx.stroke();
            }
            // gruz sypie się w zejście
            for (var i = 0; i < 26; i++)
            {
                var f = (sek * (0.6 + los(i * 3) * 0.5) + los(i * 9)) % 1;
                var px = bx + (los(i * 5) - 0.5) * R * 3;
                var py = top - H * 0.6 * los(i * 11) + f * H * 0.9;
                var r = H * (0.012 + 0.02 * los(i * 7));
                ctx.fillStyle = Barwa.Rgba(40, 30, 26, 0.9 * (1 - f) * gladko(kZ * 3));
                ctx.fillRect(px - r, py - r, r * 2, r * 2);
            }
            // komora ciemnieje: ziemia odchodzi spod nóg
            var Rc = H * 6;
            var gc = ctx.createRadialGradient(bx, cy, R * 1.2, bx, cy, Rc);
            gc.addColorStop(0, "rgba(0,0,0,0)"); gc.addColorStop(1, Barwa.Rgba(0, 0, 0, 0.75 * gladko(kZ * 1.2)));
            ctx.fillStyle = gc; ctx.fillRect(bx - Rc, cy - Rc, Rc * 2, Rc * 2);
            ctx.restore();
        }

        /// <summary>
        /// Pieczęć zejścia (17.12, nowy wygląd na prośbę użytkownika): w łuku z ciosów stoi kamienny krąg w brązowej
        /// obręczy z nitami; w pasie napis z bramy Kręgu Czwartego (Piekło VII, 1: „PAPE SATÀN, PAPE SATÀN ALEPPE”),
        /// w polu płaskorzeźba trójgłowego psa. Na krzyż i w poprzek trzymają go trzy łańcuchy — każde pęknięcie
        /// (`stan` 1…3) zrywa jeden, otwiera ciemną szczelinę, z której sączy się żar, i zapala oczy kolejnej głowy.
        /// `swieze` — pęknięcie przed chwilą (najnowsza rysa jaśniej). `napiecie` &gt; 1 — rozpad: krąg drży.
        /// </summary>
        static void pieczec(IPlotno ctx, double bx, double top, double H, double z, double stan, double teraz, double swieze, double napiecie, bool zCokolem = true)
        {
            double R = H * 0.36, cx = bx, cy = top - R - H * 0.05, RP = R * 1.3, RW = R * 1.06;
            var t = teraz / 1000;
            var lw = Math.Max(0.8, H * 0.006);
            var migot = 0.8 + 0.2 * Math.Sin(t * 5.3) * Math.Sin(t * 1.7 + 1);
            var drz = napiecie > 1 ? Math.Sin(t * 38) * H * 0.004 * (napiecie - 1) : 0;
            ctx.save(); ctx.lineJoin = "round"; ctx.lineCap = "round";

            // ── portal: łuk z ciosów, w otworze czerń (od drugiej rysy spod kręgu bije łuna) ──
            var podloga = top + H * 0.0885;
            void lukPortalu(double r)
            {
                ctx.moveTo(cx - r, podloga); ctx.lineTo(cx - r, cy); ctx.arc(cx, cy, r, Math.PI, Math.PI * 2); ctx.lineTo(cx + r, podloga);
            }
            ctx.beginPath(); lukPortalu(RP); ctx.closePath();
            var gp = ctx.createLinearGradient(cx - RP, cy - RP, cx + RP, top);
            gp.addColorStop(0, "rgb(92,82,72)"); gp.addColorStop(1, "rgb(40,34,30)");
            ctx.fillStyle = gp; ctx.fill();
            ctx.strokeStyle = "rgba(14,10,8,0.95)"; ctx.lineWidth = lw * 1.4; ctx.stroke();
            ctx.beginPath(); lukPortalu(RW); ctx.closePath();
            ctx.fillStyle = "rgb(8,5,4)"; ctx.fill(); ctx.stroke();
            if (stan >= 2)
            {
                ctx.save(); ctx.globalCompositeOperation = "lighter";
                var lu = ctx.createRadialGradient(cx, cy, R * 0.9, cx, cy, RW);
                lu.addColorStop(0, Barwa.Rgba(255, 70, 20, (stan >= 3 ? 0.45 : 0.22) * migot)); lu.addColorStop(1, "rgba(255,40,10,0)");
                ctx.fillStyle = lu; ctx.beginPath(); lukPortalu(RW); ctx.closePath(); ctx.fill();
                ctx.restore();
            }
            // spoiny ciosów: kliny łuku i bloki węgarów
            ctx.strokeStyle = "rgba(18,12,10,0.75)"; ctx.lineWidth = lw;
            ctx.beginPath();
            for (int i = 1; i < 9; i++)
            {
                var a = Math.PI + i * Math.PI / 9;
                ctx.moveTo(cx + Math.Cos(a) * RW, cy + Math.Sin(a) * RW); ctx.lineTo(cx + Math.Cos(a) * RP, cy + Math.Sin(a) * RP);
            }
            for (double y = cy + R * 0.38; y < podloga - R * 0.1; y += R * 0.38)
            {
                ctx.moveTo(cx - RP, y); ctx.lineTo(cx - RW, y); ctx.moveTo(cx + RW, y); ctx.lineTo(cx + RP, y);
            }
            ctx.stroke();
            // zwornik
            ctx.fillStyle = "rgb(104,94,82)"; ctx.strokeStyle = "rgba(14,10,8,0.95)"; ctx.lineWidth = lw * 1.2;
            ctx.beginPath(); ctx.moveTo(cx - R * 0.13, cy - RW + R * 0.02); ctx.lineTo(cx - R * 0.18, cy - RP - R * 0.06);
            ctx.lineTo(cx + R * 0.18, cy - RP - R * 0.06); ctx.lineTo(cx + R * 0.13, cy - RW + R * 0.02); ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "rgba(255,236,200,0.12)"; ctx.fillRect(cx - R * 0.17, cy - RP - R * 0.05, R * 0.34, R * 0.04);
            // cokół stoi przed portalem (rysowany przed pieczęcią — portal go zasłonił)
            if (zCokolem) cokol(ctx, bx, podloga, H, false, z);

            ctx.save(); ctx.translate(drz, 0);
            // ── krąg: cień w otworze, brązowa obręcz z nitami ──
            ctx.fillStyle = "rgba(0,0,0,0.55)"; ctx.beginPath(); ctx.arc(cx + R * 0.05, cy + R * 0.06, R, 0, Math.PI * 2); ctx.fill();
            var go = ctx.createRadialGradient(cx - R * 0.35, cy - R * 0.45, R * 0.1, cx, cy, R * 1.05);
            go.addColorStop(0, "rgb(170,128,72)"); go.addColorStop(0.55, "rgb(112,78,40)"); go.addColorStop(1, "rgb(52,34,18)");
            ctx.fillStyle = go; ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(14,8,4,0.95)"; ctx.lineWidth = lw * 1.3; ctx.stroke();
            for (int i = 0; i < 12; i++)
            {
                var a = i * Math.PI / 6 + Math.PI / 12; double nx = cx + Math.Cos(a) * R * 0.93, ny = cy + Math.Sin(a) * R * 0.93, nr = Math.Max(1, R * 0.035);
                ctx.fillStyle = "rgba(20,12,6,0.8)"; ctx.beginPath(); ctx.arc(nx + nr * 0.3, ny + nr * 0.3, nr, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "rgb(150,112,64)"; ctx.beginPath(); ctx.arc(nx, ny, nr, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "rgba(255,230,170,0.55)"; ctx.beginPath(); ctx.arc(nx - nr * 0.3, ny - nr * 0.3, nr * 0.4, 0, Math.PI * 2); ctx.fill();
            }
            // pas z napisem: ciemny bazalt, litery ryte (ciemne, z jasnym brzegiem od dołu)
            ctx.fillStyle = "rgb(44,40,36)"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.87, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(10,6,4,0.9)"; ctx.lineWidth = lw; ctx.stroke();
            double rn = R * 0.785, fn = R * 0.115;
            if (fn >= 4.5)
            {
                const string NAPIS = "PAPE SATÀN · PAPE SATÀN ALEPPE · ";
                ctx.font = $"600 {Js.Js.S(fn)}px {Ink.SERIF_TYTUL}"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                for (int i = 0; i < NAPIS.Length; i++)
                {
                    var a = -Math.PI / 2 + (i + 0.5) * Math.PI * 2 / NAPIS.Length;
                    ctx.save(); ctx.translate(cx + Math.Cos(a) * rn, cy + Math.Sin(a) * rn); ctx.rotate(a + Math.PI / 2);
                    ctx.fillStyle = "rgba(170,150,120,0.35)"; ctx.fillText(NAPIS[i].ToString(), 0, fn * 0.06);
                    ctx.fillStyle = "rgba(12,8,6,0.95)"; ctx.fillText(NAPIS[i].ToString(), 0, 0);
                    ctx.restore();
                }
            }
            else
            {
                ctx.strokeStyle = "rgba(12,8,6,0.8)"; ctx.lineWidth = Math.Max(0.6, lw * 0.6); ctx.beginPath();
                for (int i = 0; i < 28; i++)
                {
                    var a = i * Math.PI * 2 / 28;
                    ctx.moveTo(cx + Math.Cos(a) * R * 0.73, cy + Math.Sin(a) * R * 0.73); ctx.lineTo(cx + Math.Cos(a + 0.05) * R * 0.84, cy + Math.Sin(a + 0.05) * R * 0.84);
                }
                ctx.stroke();
            }
            // pole: bazalt z płaskorzeźbą psa (cień, odblask, kamień — wygląda na rytą w kamieniu)
            double RF = R * 0.71;
            var gf = ctx.createRadialGradient(cx - RF * 0.3, cy - RF * 0.4, RF * 0.1, cx, cy, RF);
            gf.addColorStop(0, "rgb(100,96,86)"); gf.addColorStop(1, "rgb(46,44,40)");
            ctx.fillStyle = gf; ctx.beginPath(); ctx.arc(cx, cy, RF, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(10,6,4,0.9)"; ctx.lineWidth = lw * 1.2; ctx.stroke();
            ctx.strokeStyle = "rgba(255,236,200,0.12)"; ctx.lineWidth = lw; ctx.beginPath(); ctx.arc(cx, cy, RF - lw * 1.5, Math.PI * 0.15, Math.PI * 0.85); ctx.stroke();
            ctx.save();
            ctx.beginPath(); ctx.arc(cx, cy, RF * 0.97, 0, Math.PI * 2); ctx.clip();
            var p = pozaPieczeci.Zeruj();
            p.czas = teraz; p.kamien = 1; p.lezy = 0;
            for (int i = 0; i < 3; i++) { var gl = p.glowy[i]; gl.oczy = 0; gl.paszcza = 0.3; gl.pochyl = -0.15; }
            double px0 = cx - RF * 0.12, py0 = cy + RF * 0.7, hr = RF * 1.42, d = Math.Max(1, RF * 0.022);
            PunktyCerbera pk = default;
            foreach (var (dx, filtr, alfa) in new[] { (d, "brightness(0)", 0.6), (-d * 0.7, "grayscale(1) brightness(1.5)", 0.3), (0.0, "grayscale(0.85) brightness(0.6)", 1.0) })
            {
                ctx.save(); ctx.translate(px0 + dx, py0 + dx); ctx.filter = filtr; ctx.globalAlpha = alfa;
                pk = RysCerber.rysujCerbera(ctx, hr, p);
                ctx.restore();
            }
            // oczy zapalają się po kolei — jedna głowa na każdą rysę
            ctx.save(); ctx.globalCompositeOperation = "lighter";
            var paszcze = new[] { pk.paszcza0, pk.paszcza1, pk.paszcza2 };
            for (int i = 0; i < 3; i++)
            {
                if (stan <= i) continue;
                double ox = px0 + paszcze[i].x - hr * 0.075, oy = py0 + paszcze[i].y - hr * 0.06, or = Math.Max(1.5, hr * 0.035);
                var zar = 0.7 + 0.3 * Math.Sin(t * 4 + i * 2);
                var go2 = ctx.createRadialGradient(ox, oy, 0, ox, oy, or * 3);
                go2.addColorStop(0, Barwa.Rgba(255, 200, 120, 0.9 * zar)); go2.addColorStop(0.3, Barwa.Rgba(255, 70, 20, 0.6 * zar)); go2.addColorStop(1, "rgba(255,30,10,0)");
                ctx.fillStyle = go2; ctx.fillRect(ox - or * 3, oy - or * 3, or * 6, or * 6);
            }
            ctx.restore();
            ctx.restore();

            // ── rysy: ciemne szczeliny, z których sączy się żar ──
            for (int k = 0; k < Math.Min(3, (int)stan); k++)
            {
                var swiezosc = k == (int)stan - 1 ? swieze : 0;
                rysaPieczeci(ctx, cx, cy, R, k, lw, migot, swiezosc);
            }
            if (stan >= 2)
            {
                // wyszczerbiona obręcz: brak kawałka przy drugiej rysie
                double a0 = -0.62, a1 = -0.38;
                ctx.save();
                ctx.beginPath(); ctx.arc(cx, cy, R * 1.01, a0, a1); ctx.lineTo(cx + Math.Cos(a1 - 0.04) * R * 0.8, cy + Math.Sin(a1 - 0.04) * R * 0.8);
                ctx.lineTo(cx + Math.Cos((a0 + a1) / 2) * R * 0.86, cy + Math.Sin((a0 + a1) / 2) * R * 0.86); ctx.lineTo(cx + Math.Cos(a0 + 0.03) * R * 0.82, cy + Math.Sin(a0 + 0.03) * R * 0.82); ctx.closePath();
                ctx.fillStyle = "rgb(10,6,4)"; ctx.fill();
                ctx.globalCompositeOperation = "lighter"; ctx.strokeStyle = Barwa.Rgba(255, 90, 30, 0.5 * migot); ctx.lineWidth = lw * 1.2; ctx.stroke();
                ctx.restore();
            }
            if (stan >= 3)
            {
                ctx.save(); ctx.globalCompositeOperation = "lighter";
                var lg = ctx.createRadialGradient(cx, cy, 0, cx, cy, R * 1.2);
                lg.addColorStop(0, Barwa.Rgba(255, 90, 30, 0.16 + 0.08 * Math.Sin(t * 5))); lg.addColorStop(1, "rgba(255,40,10,0)");
                ctx.fillStyle = lg; ctx.fillRect(cx - R * 1.2, cy - R * 1.2, R * 2.4, R * 2.4);
                ctx.restore();
            }
            ctx.restore();

            // ── łańcuchy: dwa na krzyż i jeden w poprzek; pęknięcie k zrywa łańcuch k (najpierw poprzeczny) ──
            var kotwice = new[]
            {
                ((cx - RP * 0.99, cy + R * 0.02), (cx + RP * 0.99, cy + R * 0.02)),
                ((cx - RP * 0.8, cy - RP * 0.62), (cx + RP * 0.86, top - H * 0.004)),
                ((cx + RP * 0.8, cy - RP * 0.62), (cx - RP * 0.86, top - H * 0.004)),
            };
            for (int k = 0; k < 3; k++)
            {
                var (a, b) = kotwice[k];
                if (stan > k) { zerwanyLancuch(ctx, a, b, R, lw, podloga); }
                else lancuchPieczeci(ctx, (a.Item1, a.Item2 + (k == 0 ? 0 : drz)), b, R, lw, 0.05);
                foreach (var q in new[] { a, b }) kolkoKotwicy(ctx, q.Item1, q.Item2, R, lw);
            }
            ctx.restore();
        }

        /// <summary>Rysa `k` pieczęci: od brzegu ku środkowi, z odnogami (kształt stały — z `los`).</summary>
        static void rysaPieczeci(IPlotno ctx, double cx, double cy, double R, int k, double lw, double migot, double swieze)
        {
            double[] START = { 2.55, -0.5, 1.25 };
            var pkt = new List<(double x, double y)>();
            double a = START[k], r = R * 0.99;
            for (int j = 0; j < 16; j++)
            {
                pkt.Add((cx + Math.Cos(a) * r, cy + Math.Sin(a) * r));
                a += (los(k * 31 + j * 7 + 3) - 0.5) * 0.32; r -= R * (0.045 + 0.035 * los(k * 13 + j));
                if (r < R * 0.06) break;
            }
            var odnogi = new List<List<(double x, double y)>>();
            foreach (var j in new[] { 3, 7, 10 })
            {
                if (j >= pkt.Count) continue;
                var o = new List<(double x, double y)> { pkt[j] };
                var kat = Math.Atan2(pkt[j].y - cy, pkt[j].x - cx) + Math.PI + (los(k * 5 + j) < 0.5 ? 1 : -1) * (0.7 + 0.5 * los(k * 9 + j));
                double x = pkt[j].x, y = pkt[j].y;
                for (int m = 0; m < 4; m++) { var dl = R * (0.05 - 0.008 * m); x += Math.Cos(kat) * dl; y += Math.Sin(kat) * dl; kat += (los(k * 3 + j + m) - 0.5) * 0.9; o.Add((x, y)); }
                odnogi.Add(o);
            }
            void sciezka(List<(double x, double y)> l) { ctx.beginPath(); ctx.moveTo(l[0].x, l[0].y); for (int i = 1; i < l.Count; i++) ctx.lineTo(l[i].x, l[i].y); }
            var wszystkie = new List<List<(double x, double y)>> { pkt }; wszystkie.AddRange(odnogi);
            ctx.save();
            ctx.globalCompositeOperation = "lighter";
            foreach (var l in wszystkie)
            {
                sciezka(l);
                ctx.strokeStyle = Barwa.Rgba(255, 60, 20, (0.16 + 0.25 * swieze) * migot); ctx.lineWidth = lw * 6; ctx.stroke();
                ctx.strokeStyle = Barwa.Rgba(255, 80, 30, (0.3 + 0.3 * swieze) * migot); ctx.lineWidth = lw * 3; ctx.stroke();
            }
            ctx.globalCompositeOperation = "source-over";
            foreach (var l in wszystkie) { sciezka(l); ctx.strokeStyle = "rgba(10,5,3,0.95)"; ctx.lineWidth = lw * (l == pkt ? 1.9 : 1.2); ctx.stroke(); }
            ctx.globalCompositeOperation = "lighter";
            foreach (var l in wszystkie) { sciezka(l); ctx.strokeStyle = Barwa.Rgba(255, 170, 80, (0.55 + 0.4 * swieze) * migot); ctx.lineWidth = lw * (l == pkt ? 0.7 : 0.45); ctx.stroke(); }
            ctx.restore();
        }

        /// <summary>Ogniwa łańcucha wzdłuż krzywej (punkty co `krok`): na przemian płasko (owal) i bokiem (belka).</summary>
        static void ogniwa(IPlotno ctx, Func<double, (double x, double y)> krzywa, double dl, double R, double lw)
        {
            var og = Math.Max(2.2, R * 0.07);
            var n = Math.Max(3, (int)Math.Floor(dl / (og * 1.25)));
            for (int pass = 0; pass < 2; pass++)
            {
                ctx.strokeStyle = pass == 0 ? "rgba(16,14,12,0.95)" : "rgba(128,120,108,0.95)";
                for (int i = 0; i <= n; i++)
                {
                    double u = (double)i / n;
                    var (x, y) = krzywa(u); var (x2, y2) = krzywa(Math.Min(1, u + 0.01)); var (x1, y1) = krzywa(Math.Max(0, u - 0.01));
                    var kat = Math.Atan2(y2 - y1, x2 - x1);
                    ctx.save(); ctx.translate(x, y); ctx.rotate(kat);
                    if (i % 2 == 0)
                    {
                        ctx.lineWidth = pass == 0 ? og * 0.42 : og * 0.18;
                        ctx.beginPath(); ctx.ellipse(0, 0, og * 0.62, og * 0.36, 0, 0, Math.PI * 2); ctx.stroke();
                    }
                    else
                    {
                        ctx.lineWidth = pass == 0 ? og * 0.5 : og * 0.22;
                        ctx.beginPath(); ctx.moveTo(-og * 0.62, 0); ctx.lineTo(og * 0.62, 0); ctx.stroke();
                    }
                    ctx.restore();
                }
            }
        }

        /// <summary>Napięty łańcuch od a do b (lekko zwisa).</summary>
        static void lancuchPieczeci(IPlotno ctx, (double x, double y) a, (double x, double y) b, double R, double lw, double zwis)
        {
            double dx = b.x - a.x, dy = b.y - a.y, dl = Math.Sqrt(dx * dx + dy * dy);
            ctx.save(); ctx.lineCap = "round";
            ogniwa(ctx, u => (a.x + dx * u, a.y + dy * u + Math.Sin(u * Math.PI) * dl * zwis), dl, R, lw);
            ctx.restore();
        }

        /// <summary>Zerwany łańcuch: połowa z górnej kotwicy zwisa, z dolnej (przy podłodze) leży; koniec nie schodzi pod `podloga`.</summary>
        static void zerwanyLancuch(IPlotno ctx, (double x, double y) a, (double x, double y) b, double R, double lw, double podloga)
        {
            double dx = b.x - a.x, dy = b.y - a.y, dl = Math.Sqrt(dx * dx + dy * dy) * 0.42;
            ctx.save(); ctx.lineCap = "round";
            foreach (var (k, kier) in new[] { (a, Math.Sign(dx)), (b, -Math.Sign(dx)) })
            {
                double ex, ey, kx, ky;
                if (podloga - k.y < R * 0.3) { ex = k.x + kier * dl * 0.75; ey = podloga - R * 0.03; kx = k.x + kier * dl * 0.3; ky = podloga - R * 0.02; }
                else
                {
                    // od kotwicy: chwilę w stronę zerwania, potem w dół — swobodnie zwisa
                    ex = k.x + kier * dl * 0.22; ey = Math.Min(podloga - R * 0.03, k.y + dl * 0.9); kx = k.x + kier * dl * 0.45; ky = k.y + dl * 0.05;
                }
                ogniwa(ctx, u => { var v = 1 - u; return (v * v * k.x + 2 * v * u * kx + u * u * ex, v * v * k.y + 2 * v * u * ky + u * u * ey); }, dl, R, lw);
            }
            ctx.restore();
        }

        /// <summary>Żelazne kółko kotwicy łańcucha, wbite w kamień.</summary>
        static void kolkoKotwicy(IPlotno ctx, double x, double y, double R, double lw)
        {
            var r = Math.Max(1.5, R * 0.055);
            ctx.save();
            ctx.fillStyle = "rgba(12,10,8,0.95)"; ctx.beginPath(); ctx.arc(x, y, r * 0.55, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(16,14,12,0.95)"; ctx.lineWidth = r * 0.55; ctx.beginPath(); ctx.arc(x, y + r * 0.4, r, 0, Math.PI * 2); ctx.stroke();
            ctx.strokeStyle = "rgba(140,130,116,0.95)"; ctx.lineWidth = r * 0.22; ctx.stroke();
            ctx.restore();
        }

        sealed class WarstwaPieczeci { public IPlotno c = null!; public int cw, ch; public double W, Hh, ox, oy; }
        static IPlotno? warstwaP;
        static readonly WarstwaPieczeci wP = new WarstwaPieczeci();

        /// <summary>Pieczęć na osobnej warstwie — rozpad kroi ją na bryły.</summary>
        static WarstwaPieczeci warstwaPieczeci(IPlotno ctx, double H, double z, double teraz)
        {
            var m = ctx.getTransform(); var dpr = Math.Max(1, Math.Sqrt(m.a * m.a + m.b * m.b));
            double W = Math.Ceiling(H * 1.2), Hh = Math.Ceiling(H * 1.0), ox = W / 2, oy = H * 0.95;
            warstwaP ??= Plotno.Nowe(1, 1);
            int cw = (int)Math.Ceiling(W * dpr), ch = (int)Math.Ceiling(Hh * dpr);
            if (warstwaP.width < cw || warstwaP.height < ch) { warstwaP.width = cw; warstwaP.height = ch; }
            var g = warstwaP;
            g.setTransform(1, 0, 0, 1, 0, 0);
            g.clearRect(0, 0, warstwaP.width, warstwaP.height);
            g.setTransform(dpr, 0, 0, dpr, 0, 0);
            pieczec(g, ox, oy, H, z, 3, teraz, 1, 1, false);
            g.setTransform(1, 0, 0, 1, 0, 0);
            wP.c = warstwaP; wP.cw = cw; wP.ch = ch; wP.W = W; wP.Hh = Hh; wP.ox = ox; wP.oy = oy;
            return wP;
        }

        /// <summary>Otwarte zejście do kręgu czwartego w miejscu pieczęci: czarna studnia, z dołu czerwona łuna i iskry.</summary>
        static void otworZejscia(IPlotno ctx, double bx, double top, double H, double teraz, double k)
        {
            if (k <= 0) return;
            var t = teraz / 1000;
            double R = H * 0.36, cy = top - R;
            ctx.save();
            ctx.globalAlpha = k;
            ctx.fillStyle = "rgb(6,4,4)";
            ctx.beginPath(); ctx.ellipse(bx, cy, R, R * 1.05, 0, 0, Math.PI * 2); ctx.fill();
            // dym kłębi się z zejścia
            for (int i = 0; i < 8; i++)
            {
                var f = (t * 0.12 + los(i * 5)) % 1;
                double px = bx + (los(i * 7) - 0.5) * R * 1.2 + Math.Sin(t * 0.7 + i) * R * 0.2, py = cy - f * R * 3.2;
                ctx.fillStyle = Barwa.Rgba(22, 10, 8, 0.35 * Math.Sin(f * Math.PI));
                ctx.beginPath(); ctx.arc(px, py, R * (0.3 + f * 0.6), 0, Math.PI * 2); ctx.fill();
            }
            ctx.globalCompositeOperation = "lighter";
            // łuna niższych kręgów: ze środka zejścia na całą okolicę
            var Ro = R * 4.5;
            var go = ctx.createRadialGradient(bx, cy + R * 0.4, 0, bx, cy + R * 0.4, Ro);
            go.addColorStop(0, Barwa.Rgba(230, 70, 20, 0.32 + 0.06 * Math.Sin(t * 2.3))); go.addColorStop(0.35, "rgba(150,30,10,0.14)"); go.addColorStop(1, "rgba(90,15,5,0)");
            ctx.fillStyle = go; ctx.fillRect(bx - Ro, cy - Ro, Ro * 2, Ro * 2);
            var g = ctx.createRadialGradient(bx, cy + R * 0.6, 0, bx, cy + R * 0.6, R * 1.3);
            g.addColorStop(0, Barwa.Rgba(255, 110, 40, 0.65 + 0.1 * Math.Sin(t * 3))); g.addColorStop(1, "rgba(160,30,10,0)");
            ctx.fillStyle = g; ctx.fillRect(bx - R * 1.4, cy - R * 1.2, R * 2.8, R * 2.6);
            // jęzory ognia liżą brzeg zejścia od dołu
            ctx.save();
            ctx.beginPath(); ctx.ellipse(bx, cy, R * 1.02, R * 1.07, 0, 0, Math.PI * 2); ctx.clip();
            for (int i = 0; i < 9; i++)
            {
                var fx = bx + (i / 8.0 - 0.5) * R * 1.6;
                var fala = Math.Sin(t * (5 + los(i) * 3) + i * 1.7) * 0.5 + Math.Sin(t * 11 + i) * 0.2;
                var wys = R * (0.7 + 0.5 * los(i * 3) + 0.35 * fala);
                var sz = R * (0.16 + 0.08 * los(i * 5));
                var y0 = cy + R * 1.05;
                var pg = ctx.createLinearGradient(0, y0, 0, y0 - wys);
                pg.addColorStop(0, "rgba(255,220,140,0.85)"); pg.addColorStop(0.35, "rgba(255,120,30,0.6)"); pg.addColorStop(0.75, "rgba(200,40,10,0.3)"); pg.addColorStop(1, "rgba(120,20,5,0)");
                ctx.fillStyle = pg;
                ctx.beginPath(); ctx.moveTo(fx - sz, y0);
                ctx.bezierCurveTo(fx - sz * 0.9, y0 - wys * 0.45, fx + sz * fala, y0 - wys * 0.7, fx + sz * 0.4 * fala, y0 - wys);
                ctx.bezierCurveTo(fx + sz * 0.6, y0 - wys * 0.6, fx + sz * 0.9, y0 - wys * 0.35, fx + sz, y0);
                ctx.closePath(); ctx.fill();
            }
            ctx.restore();
            for (int i = 0; i < 34; i++)
            {
                var f = (t * (0.35 + los(i * 9) * 0.3) + los(i)) % 1;
                ctx.fillStyle = Barwa.Rgba(255, (int)(170 - f * 90), 60, 0.85 * (1 - f));
                var r = 1.5 + los(i * 11) * 2;
                ctx.fillRect(bx + (los(i * 3) - 0.5) * R * 1.6 + Math.Sin(t * 2 + i) * R * 0.15, cy + R * 0.8 - f * R * 3.4, r, r);
            }
            ctx.restore();
        }

        /// <summary>
        /// Cerber zeskakuje z góry (`k` 0…1): stopy w (bx, by), `h` — wysokość Cerbera. Pieczęć pękła — skacze za potępionymi,
        /// ląduje, przysiada i wyje na trzy gardła. Także w atlasie.
        /// </summary>
        public static void rysujWstajacegoCerbera(IPlotno ctx, double bx, double by, double h, double k, double teraz)
        {
            const double SKOK = 0.4;
            var p = pozaWstaje.Zeruj();
            p.czas = teraz;
            double dy = 0;
            if (k < SKOK)
            {
                var f = k / SKOK;
                // oprawa (etap 4): skromny skok znad już otwartego zejścia — nie spadanie z nieoznaczonej wysokości nad
                // korytarzem (stary błąd: przebijał sufit i podłogę, choć pieczęć pęka tu, w piecu, nie gdzieś wyżej)
                var skokWys = Visual.VisualConfig.Przerywnikowe.WejscieSkokWysokosc;
                dy = -h * skokWys * (1 - f * f);
                p.deba = 0.25; p.krok = 0;
                foreach (var g in p.glowy) { g.pochyl = 0.4; g.paszcza = 0.6; }
            }
            else
            {
                p.przysiad = Math.Max(0, 1 - (k - SKOK) / 0.2);
                if (k > 0.62 && k < 0.94)
                {
                    var w = Math.Sin(((k - 0.62) / 0.32) * Math.PI);
                    for (int i = 0; i < 3; i++) { var g = p.glowy[i]; g.pochyl = -0.85 * w + 0.05 * i; g.paszcza = w; }
                    p.deba = 0.25 * w;
                }
            }
            ctx.save();
            ctx.translate(bx - h * 0.15, by + dy);
            RysCerber.rysujCerbera(ctx, h, p);
            ctx.restore();
            // lądowanie: fala pyłu i odłamki
            if (k >= SKOK && k < SKOK + 0.2)
            {
                var f = (k - SKOK) / 0.2;
                ctx.save();
                ctx.strokeStyle = Barwa.Rgba(170, 150, 130, 0.6 * (1 - f)); ctx.lineWidth = Math.Max(2, h * 0.02);
                ctx.beginPath(); ctx.ellipse(bx, by, h * (0.4 + f * 1.4), h * (0.06 + f * 0.15), 0, 0, Math.PI * 2); ctx.stroke();
                for (int i = 0; i < 12; i++)
                {
                    var a = Math.PI + los(i + 50) * Math.PI;
                    double x = bx + Math.Cos(a) * h * 1.2 * f, y = by + Math.Sin(a) * h * 0.8 * f + f * f * h * 0.6;
                    ctx.fillStyle = Barwa.Rgba(110, 98, 86, 1 - f);
                    ctx.fillRect(x - 2, Math.Min(by, y) - 2, 4, 4);
                }
                ctx.restore();
            }
            // wycie: czerwony błysk
            if (k > 0.62 && k < 0.94)
            {
                var a = Math.Sin(((k - 0.62) / 0.32) * Math.PI);
                var r = h * 1.3;
                var g = ctx.createRadialGradient(bx + h * 0.4, by - h * 0.8, 0, bx + h * 0.4, by - h * 0.8, r);
                g.addColorStop(0, Barwa.Rgba(255, 110, 60, 0.3 * a)); g.addColorStop(1, "rgba(255,60,30,0)");
                ctx.save(); ctx.globalCompositeOperation = "lighter"; ctx.fillStyle = g; ctx.fillRect(bx - r, by - h * 0.8 - r, r * 2.6, r * 2); ctx.restore();
            }
        }

        /// <summary>Cerber na mapie (boss) stopami w (0, 0), zwrot już ustawiony; po ostatnim uderzeniu kona.</summary>
        public static void rysujCerberaBossa(IPlotno ctx, Sim sim, Creature c, double h, double czas)
        {
            var s = sim.lud.pomnik;
            // oprawa (etap 2): boss oddaje punkty głów i obrys ciała (Visual.Czytelnosc) — tylko ten Cerber, nie podglądy
            Visual.Czytelnosc.ZbierajBossa = Visual.Czytelnosc.Aktywna;
            // oprawa (etap 3): błysk trafienia (biały), zapowiedź ataku (odchylenie, wyrzut z rozciągnięciem), oddech w spoczynku
            var uderzenie = Visual.Uderzenie.Aktywne;
            RysCerber.BlyskBialy = uderzenie ? Visual.Uderzenie.BlyskBossa(czas) : 0;
            if (s != null && s.faza == "kona") rysujKonajacegoCerbera(ctx, h, Math.Min(1, (sim.tick - s.od) / POMNIK.konanie), czas, c.glowyOdciete);
            else
            {
                var p = RysCerber.pozaBossa(sim, c, czas);
                double sx = 1, sy = 1;
                if (uderzenie) Visual.Uderzenie.ZapowiedzIOddech(sim, c, czas, ref p.odrzut, out sx, out sy);
                if (sx != 1 || sy != 1) { ctx.save(); ctx.scale(sx, sy); }
                RysCerber.rysujCerbera(ctx, h, p);
                if (sx != 1 || sy != 1) ctx.restore();
            }
            RysCerber.BlyskBialy = 0;
            Visual.Czytelnosc.ZbierajBossa = false;
        }

        /// <summary>
        /// Cerber kona po ostatnim uderzeniu (`k` 0…1), stopami w (0, 0). Z krwi i mięsa — nie pęka od światła: wyje, wali się
        /// na przednie łapy, pada w kałużę krwi, łby opadają, ślepia gasną, z paszcz i kikutów leje się krew.
        /// </summary>
        public static void rysujKonajacegoCerbera(IPlotno ctx, double h, double k, double czas, System.Collections.Generic.List<GlowaOdcieta>? odciete)
        {
            var p = pozaKona.Zeruj();
            p.czas = czas; p.krew = 1;
            if (odciete != null) foreach (var o in odciete) p.DodajOdcieta((int)o.nr, 6000 + k * 20000);
            var wyje = k < 0.2 ? Math.Sin((k / 0.2) * Math.PI) : 0;
            p.odrzut = k < 0.12 ? Math.Sin((k / 0.12) * Math.PI) * 0.7 : 0;
            p.kleka = gladko((k - 0.1) / 0.12) * (1 - gladko((k - 0.3) / 0.1));
            p.lezy = gladko((k - 0.28) / 0.15);
            for (int i = 0; i < 3; i++)
            {
                var g = p.glowy[i];
                g.oczy = 1 - gladko((k - 0.35 - i * 0.06) / 0.25);
                g.pochyl = -0.7 * wyje + 0.85 * gladko((k - 0.25) / 0.3) + 0.08 * Math.Sin(i * 2.1);
                g.paszcza = k < 0.2 ? 0.6 + 0.4 * wyje : 0.45 - 0.1 * i;
            }
            // kałuża krwi rośnie spod piersi i paszcz
            var kal = gladko((k - 0.22) / 0.78);
            if (kal > 0)
            {
                ctx.save();
                ctx.fillStyle = "rgba(64,3,2,0.92)";
                ctx.beginPath(); ctx.ellipse(h * 0.08, 0, h * (0.15 + 0.8 * kal), h * (0.025 + 0.06 * kal), 0, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "rgba(150,26,20,0.22)";
                ctx.beginPath(); ctx.ellipse(h * 0.02, -h * 0.004, h * 0.5 * kal, h * 0.012 * kal, 0, 0, Math.PI * 2); ctx.fill();
                ctx.restore();
            }
            // drgawki gasną
            var drga = Nastroj.wolnoRuszac() ? Math.Sin(czas * 0.09) * h * 0.006 * (1 - gladko((k - 0.3) / 0.5)) : 0;
            ctx.save(); ctx.translate(drga, 0);
            var pk = RysCerber.rysujCerbera(ctx, h, p);
            // krew leje się z paszcz strugami do kałuży
            if (k > 0.15)
            {
                ctx.strokeStyle = "rgba(96,5,3,0.8)"; ctx.lineCap = "round";
                for (int i = 0; i < 3; i++)
                {
                    if (p.Odcieta(i) >= 0) continue;
                    var (x, y) = pk.Paszcza(i);
                    ctx.lineWidth = Math.Max(1, h * 0.008);
                    ctx.beginPath(); ctx.moveTo(x, y); ctx.quadraticCurveTo(x + h * 0.02, (y + 0) / 2, x + h * 0.01, 0); ctx.stroke();
                    ctx.fillStyle = "rgba(110,6,4,0.9)";
                    for (int j = 0; j < 3; j++) { var f = ((czas / 500) + j * 0.33 + i * 0.2) % 1; ctx.beginPath(); ctx.ellipse(x + h * 0.01, y + (0 - y) * f, h * 0.005, h * 0.01, 0, 0, Math.PI * 2); ctx.fill(); }
                }
            }
            ctx.restore();
        }

        /// <summary>Nad pomnikiem przy konaniu Cerbera: czerwona mgła krwi po ostatnim ciosie (zamiast błysku i fali światła).</summary>
        static void nadKonaniemKregu(IPlotno ctx, Sim sim, Camera cam, StanPomnika s)
        {
            var k = (sim.tick - s.od) / POMNIK.konanie;
            var h = Duszki.DuszkiDemona.wysokoscDemona(cam.zoom);
            double dx = cam.toScreenX(s.cios!.x), dy = cam.toScreenY(s.cios.y + 1) - h * 0.55;
            if (k < 0.25)
            {
                double a = 1 - k / 0.25, r = h * (0.5 + k * 2);
                var g = ctx.createRadialGradient(dx, dy, 0, dx, dy, r);
                g.addColorStop(0, Barwa.Rgba(110, 4, 2, 0.35 * a)); g.addColorStop(0.6, Barwa.Rgba(90, 2, 1, 0.15 * a)); g.addColorStop(1, "rgba(80,0,0,0)");
                ctx.fillStyle = g; ctx.fillRect(dx - r, dy - r, r * 2, r * 2);
            }
        }
    }
}
