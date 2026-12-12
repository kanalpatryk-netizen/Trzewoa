// (11.12, samouczek na łące) ZWIERZĘTA ŁĄKI: owce i wilk — „zamiast ludu który się je mają być owce (DOPRACUJ JE)”,
// „zamiast [Cerbera] daj jakieś zwierzę”. Rysunek wektorowy w tej samej kresce co lud: tusz obrysu, płaskie barwy.
//
// Owca: runo z kłębów (cieńszy spód, jaśniejszy grzbiet), pysk i nogi wg wyglądu (biała, z czarnym pyskiem, łaciata,
// szara). Chodzi (nogi idą z przebytą drogą), pasie się (łeb w trawie, żuje), stoi i rozgląda się, leży z podwiniętymi
// nogami, ucieka (galop, uszy po sobie), szarpie się w rękach grabarza, beczy („bee”, otwarty pysk). Jagnię mniejsze,
// rośnie i podskakuje. Zabita leży na boku w kałuży krwi. Ta sama owca na plecach grabarza i w rzeźni (RysZapasy).
//
// Wilk (Creature.wilk): szary, z jaśniejszą piersią i ciemnym grzbietem; idzie, skrada się nisko z łbem przy ziemi,
// goni galopem z ogonem w tył, je nad zagryzioną owcą, walczy (wypad z kłapnięciem), ucieka z podkulonym ogonem,
// wyje na siedząco pod zagrodą. Nad nim pasek życia, gdy jest ranny.
using System;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Rysunek
{
    public static class RysZwierzeta
    {
        const string TUSZ = "rgba(26,18,12,0.9)";
        static double los(int n) => RysLaka.los(n);
        static bool ruch => Nastroj.wolnoRuszac();

        /// <summary>Pozycja owcy do rysunku.</summary>
        public struct PozaOwcy
        {
            public double kier, skala, faza, wariant;
            /// <summary>„stoi”, „pasie”, „idzie”, „ucieka”, „lezy”, „trzymana”, „martwa”, „niesiona”.</summary>
            public string stan;
            public bool beczy, jagnie;
            public double zuje, szarpie;
        }

        static (Barwa runo, Barwa spod, Barwa grzbiet, Barwa pysk, Barwa nogi) barwy(double wariant)
        {
            switch ((int)wariant)
            {
                case 1: return (Barwa.Rgba(240, 236, 224), Barwa.Rgba(220, 212, 196), Barwa.Rgba(253, 251, 244), Barwa.Rgba(42, 36, 34), Barwa.Rgba(40, 34, 32));
                case 2: return (Barwa.Rgba(238, 232, 218), Barwa.Rgba(218, 210, 192), Barwa.Rgba(251, 248, 238), Barwa.Rgba(214, 196, 176), Barwa.Rgba(96, 80, 66));
                case 3: return (Barwa.Rgba(204, 198, 190), Barwa.Rgba(182, 176, 168), Barwa.Rgba(224, 219, 211), Barwa.Rgba(96, 90, 86), Barwa.Rgba(74, 68, 64));
                default: return (Barwa.Rgba(242, 238, 226), Barwa.Rgba(222, 214, 198), Barwa.Rgba(254, 252, 246), Barwa.Rgba(226, 206, 190), Barwa.Rgba(110, 94, 80));
            }
        }

        /// <summary>
        /// Owca w układzie lokalnym: (0,0) — ziemia pod środkiem tułowia, oś x w stronę pyska (kier ±1). `s` — piksele na
        /// kafel razy wielkość owcy.
        /// </summary>
        public static void owca(IPlotno ctx, double sx, double sy, double z, PozaOwcy p)
        {
            double s = z * p.skala;
            var (runo, spod, grzbiet, pysk, nogi) = barwy(p.wariant);
            ctx.save();
            ctx.translate(sx, sy);
            ctx.scale(p.kier >= 0 ? 1 : -1, 1);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.lineWidth = Math.Max(0.8, s * 0.045);
            ctx.strokeStyle = TUSZ;
            if (p.stan == "martwa") { owcaMartwa(ctx, s, p, runo, spod, pysk, nogi); ctx.restore(); return; }
            bool lezy = p.stan == "lezy", niesiona = p.stan == "niesiona";
            double szarp = p.szarpie;
            // wysokość tułowia: leżąca — przy ziemi
            double cy = lezy ? -0.34 * s : -0.62 * s;
            double rx = 0.6 * s, ry = 0.34 * s;
            if (szarp != 0) ctx.rotate(szarp * 0.08);
            // nogi: dalsza para (ciemniej) przed tułowiem w kolejności — rysowana pierwsza
            double krokA = p.stan == "ucieka" ? 0.6 : p.stan == "idzie" ? 0.38 : p.stan == "pasie" ? 0.12 : 0;
            if (szarp != 0) krokA = 0.5;
            if (!lezy && !niesiona)
            {
                noga(ctx, 0.36 * s, cy + ry * 0.55, s, Math.Sin(p.faza + Math.PI) * krokA, nogi, 0.72);
                noga(ctx, -0.36 * s, cy + ry * 0.55, s, Math.Sin(p.faza) * krokA, nogi, 0.72);
            }
            // ogonek
            ctx.fillStyle = spod;
            ctx.beginPath(); ctx.arc(-rx * 0.98, cy - ry * 0.1, s * 0.12, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            // runo: spód (cień), kłęby, światło na grzbiecie
            ctx.fillStyle = spod;
            ctx.beginPath(); ctx.ellipse(0, cy + ry * 0.1, rx * 0.97, ry * 0.92, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.fillStyle = runo;
            ctx.beginPath();
            int kleby = 7;
            for (int i = 0; i < kleby; i++)
            {
                double a = Math.PI + (i + 0.5) / kleby * Math.PI;           // od tyłu przez grzbiet do przodu
                double kx = Math.Cos(a) * rx * 0.78, ky = cy + Math.Sin(a) * ry * 0.72;
                double r = s * (0.2 + 0.05 * Math.Sin(i * 2.3 + p.wariant));
                ctx.moveTo(kx + r, ky); ctx.arc(kx, ky, r, 0, Math.PI * 2);
            }
            ctx.ellipse(0, cy, rx * 0.86, ry * 0.8, 0, 0, Math.PI * 2);
            ctx.fill();
            // obrys runa: łuki kłębów na zewnątrz
            ctx.beginPath();
            for (int i = 0; i < kleby; i++)
            {
                double a = Math.PI + (i + 0.5) / kleby * Math.PI;
                double kx = Math.Cos(a) * rx * 0.78, ky = cy + Math.Sin(a) * ry * 0.72;
                double r = s * (0.2 + 0.05 * Math.Sin(i * 2.3 + p.wariant));
                ctx.moveTo(kx + Math.Cos(a - 0.9) * r, ky + Math.Sin(a - 0.9) * r);
                ctx.arc(kx, ky, r, a - 0.9, a + 0.9);
            }
            ctx.stroke();
            // łaty (łaciata) i światło na grzbiecie
            if ((int)p.wariant == 2)
            {
                ctx.fillStyle = Barwa.Rgba(110, 86, 66, 0.95);
                ctx.beginPath(); ctx.ellipse(-rx * 0.3, cy - ry * 0.25, s * 0.2, s * 0.14, 0.3, 0, Math.PI * 2); ctx.fill();
                ctx.beginPath(); ctx.ellipse(rx * 0.32, cy + ry * 0.1, s * 0.14, s * 0.11, -0.2, 0, Math.PI * 2); ctx.fill();
            }
            ctx.fillStyle = grzbiet;
            ctx.beginPath(); ctx.ellipse(-rx * 0.1, cy - ry * 0.55, rx * 0.5, ry * 0.22, -0.05, 0, Math.PI * 2); ctx.fill();
            // bliższa para nóg
            if (!lezy && !niesiona)
            {
                noga(ctx, 0.3 * s, cy + ry * 0.6, s, Math.Sin(p.faza) * krokA, nogi, 1);
                noga(ctx, -0.42 * s, cy + ry * 0.6, s, Math.Sin(p.faza + Math.PI) * krokA, nogi, 1);
            }
            else if (lezy)
            {
                // podwinięte nogi: dwa kopytka spod runa
                ctx.fillStyle = nogi;
                ctx.beginPath(); ctx.ellipse(rx * 0.55, -s * 0.05, s * 0.1, s * 0.05, 0, 0, Math.PI * 2); ctx.fill();
                ctx.beginPath(); ctx.ellipse(-rx * 0.5, -s * 0.05, s * 0.1, s * 0.05, 0, 0, Math.PI * 2); ctx.fill();
            }
            // łeb: pasie się — przy trawie, inaczej w górze; przy beczeniu otwarty pysk
            double hx, hy, hk;
            if (p.stan == "pasie" && szarp == 0) { hx = rx * 1.02; hy = -s * 0.2 - p.zuje * s * 0.04; hk = 1.0; }
            else if (lezy) { hx = rx * 0.95; hy = cy - ry * 0.75; hk = -0.15; }
            else if (p.stan == "ucieka") { hx = rx * 1.12; hy = cy - ry * 0.6; hk = 0.15; }
            else { hx = rx * 1.04; hy = cy - ry * 1.2; hk = -0.25 + (p.beczy ? -0.25 : 0); }
            // szyja (runo)
            ctx.fillStyle = runo;
            ctx.beginPath(); ctx.moveTo(rx * 0.55, cy - ry * 0.7); ctx.quadraticCurveTo(hx * 0.95, (cy + hy) / 2 - s * 0.05, hx - s * 0.05, hy); ctx.lineTo(hx - s * 0.1, hy + s * 0.18); ctx.lineTo(rx * 0.6, cy + ry * 0.4); ctx.closePath(); ctx.fill();
            ctx.save();
            ctx.translate(hx, hy);
            ctx.rotate(hk);
            // łeb o jedną trzecią większy niż w proporcji: z daleka owca ma czytelny pysk i oko (obrys grubieje razem z nim)
            ctx.scale(1.3, 1.3);
            // ucho
            ctx.fillStyle = pysk;
            ctx.beginPath(); ctx.ellipse(-s * 0.1, -s * 0.06, s * 0.13, s * 0.05, -0.5 + (p.stan == "ucieka" ? -0.4 : 0), 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            // głowa: wydłużony pysk
            ctx.beginPath();
            ctx.moveTo(-s * 0.1, -s * 0.12);
            ctx.quadraticCurveTo(s * 0.12, -s * 0.14, s * 0.24, -s * 0.02);
            ctx.quadraticCurveTo(s * 0.27, s * 0.06, s * 0.2, s * 0.09);
            if (p.beczy) { ctx.lineTo(s * 0.08, s * 0.05); ctx.lineTo(s * 0.2, s * 0.16); ctx.lineTo(s * 0.02, s * 0.14); }
            else ctx.quadraticCurveTo(s * 0.04, s * 0.13, -s * 0.1, s * 0.08);
            ctx.closePath();
            ctx.fill(); ctx.stroke();
            // czapeczka runa na czole
            ctx.fillStyle = runo;
            ctx.beginPath(); ctx.arc(-s * 0.04, -s * 0.12, s * 0.1, 0, Math.PI * 2); ctx.arc(-s * 0.13, -s * 0.06, s * 0.08, 0, Math.PI * 2); ctx.fill();
            // oko
            bool ciemny = (int)p.wariant == 1 || (int)p.wariant == 3;
            ctx.fillStyle = ciemny ? Barwa.Rgba(230, 220, 190) : Barwa.Rgba(30, 22, 18);
            ctx.beginPath(); ctx.arc(s * 0.07, -s * 0.03, Math.Max(0.8, s * 0.035), 0, Math.PI * 2); ctx.fill();
            if (ciemny) { ctx.fillStyle = Barwa.Rgba(20, 14, 10); ctx.beginPath(); ctx.arc(s * 0.075, -s * 0.03, Math.Max(0.5, s * 0.018), 0, Math.PI * 2); ctx.fill(); }
            // w pysku źdźbło przy pasieniu
            if (p.stan == "pasie" && szarp == 0 && p.zuje > 0.3)
            {
                ctx.strokeStyle = Barwa.Rgba(96, 140, 60, 0.95); ctx.lineWidth = Math.Max(0.6, s * 0.03);
                ctx.beginPath(); ctx.moveTo(s * 0.2, s * 0.08); ctx.lineTo(s * 0.32, s * 0.2); ctx.stroke();
            }
            ctx.restore();
            ctx.restore();
        }

        /// <summary>Noga owcy: od tułowia do ziemi, wychylona o kąt `k` (rad); kopytko ciemniejsze.</summary>
        static void noga(IPlotno ctx, double x, double y0, double s, double k, Barwa barwa, double jasnosc)
        {
            double dl = -y0;                      // do ziemi (y = 0)
            double ex = x + Math.Sin(k) * dl, ey = y0 + Math.Cos(k) * dl;
            ctx.strokeStyle = Barwa.Rgba(barwa.r * 255 * jasnosc, barwa.g * 255 * jasnosc, barwa.b * 255 * jasnosc);
            ctx.lineWidth = Math.Max(1, s * 0.085);
            ctx.beginPath(); ctx.moveTo(x, y0); ctx.lineTo(ex, ey - s * 0.04); ctx.stroke();
            ctx.strokeStyle = Barwa.Rgba(30 * jasnosc, 24 * jasnosc, 20 * jasnosc);
            ctx.beginPath(); ctx.moveTo(ex, ey - s * 0.05); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.strokeStyle = TUSZ;
            ctx.lineWidth = Math.Max(0.8, s * 0.045);
        }

        /// <summary>Zabita owca: leży na boku, nogi sztywno w bok, łeb na trawie, oko zamknięte.</summary>
        static void owcaMartwa(IPlotno ctx, double s, PozaOwcy p, Barwa runo, Barwa spod, Barwa pysk, Barwa nogi)
        {
            // kałuża krwi
            ctx.fillStyle = Barwa.Rgba(120, 18, 14, 0.75);
            ctx.beginPath(); ctx.ellipse(s * 0.1, -s * 0.02, s * 0.75, s * 0.08, 0, 0, Math.PI * 2); ctx.fill();
            double cy = -s * 0.3;
            // nogi sztywno w bok (do widza — w górę i w przód)
            ctx.strokeStyle = nogi; ctx.lineWidth = Math.Max(1, s * 0.085);
            ctx.beginPath();
            ctx.moveTo(s * 0.25, cy - s * 0.12); ctx.lineTo(s * 0.55, cy - s * 0.55);
            ctx.moveTo(s * 0.05, cy - s * 0.14); ctx.lineTo(s * 0.3, cy - s * 0.6);
            ctx.moveTo(-s * 0.3, cy - s * 0.12); ctx.lineTo(-s * 0.1, cy - s * 0.58);
            ctx.moveTo(-s * 0.45, cy - s * 0.1); ctx.lineTo(-s * 0.3, cy - s * 0.55);
            ctx.stroke();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, s * 0.045);
            ctx.fillStyle = spod;
            ctx.beginPath(); ctx.ellipse(0, cy, s * 0.62, s * 0.3, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.fillStyle = runo;
            ctx.beginPath(); ctx.ellipse(-s * 0.04, cy + s * 0.04, s * 0.52, s * 0.22, 0, 0, Math.PI * 2); ctx.fill();
            // łeb na trawie
            ctx.fillStyle = pysk;
            ctx.beginPath(); ctx.ellipse(s * 0.74, -s * 0.12, s * 0.22, s * 0.1, 0.1, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.strokeStyle = (int)p.wariant == 1 ? Barwa.Rgba(220, 210, 190) : Barwa.Rgba(30, 22, 18);
            ctx.lineWidth = Math.Max(0.8, s * 0.03);
            ctx.beginPath(); ctx.moveTo(s * 0.74, -s * 0.15); ctx.lineTo(s * 0.82, -s * 0.13); ctx.stroke();
        }

        // ------------------------------------------------------------------ owce na łące

        /// <summary>Owce i jagnięta na łące (po mroku, przed ludem): dalsze (wyżej) pierwsze.</summary>
        public static void rysujOwce(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var lista = Owce.wszystkie(sim);
            if (lista.Count == 0) return;
            var z = cam.zoom;
            var tF = ZegarGry.tikZUlamkiem(sim, teraz);
            double wielk = ustawienia.wielkoscSylwetek;
            ctx.save();
            foreach (var o in lista)
            {
                double sx = cam.toScreenX(o.x), sy = cam.toScreenY(o.y + 1);
                if (sx < -z * 3 || sx > cam.vw + z * 3 || sy < -z * 3 || sy > cam.vh + z * 3) continue;
                bool mlode = o.jagnie != null;
                double wiek = mlode ? Math.Max(0, Math.Min(1, (sim.tick - o.jagnie!.Value) / Owce.DOROSNIE)) : 1;
                var p = new PozaOwcy
                {
                    kier = o.face, wariant = o.wariant, stan = o.stan, jagnie = mlode,
                    skala = (mlode ? 0.55 + 0.3 * wiek : 1.05) * Math.Max(0.8, wielk),
                    faza = o.krok * 5.2,
                    beczy = o.beczy is double b && tF - b < 80,
                };
                if (o.stan == "pasie") p.zuje = ruch ? 0.5 + 0.5 * Math.Sin(teraz * 0.012 + o.id * 2.1) : 0.5;
                if (o.stan == "trzymana") p.szarpie = ruch ? Math.Sin(teraz * 0.03 + o.id) : 0.5;
                // jagnię w podskoku
                double unies = 0;
                if (o.skok is double sk) { var f = Math.Max(0, Math.Min(1, (tF - sk) / 36)); unies = Math.Sin(f * Math.PI) * z * 0.55; p.stan = "stoi"; }
                if (o.stan == "trzymana" && ruch) sx += Math.Sin(teraz * 0.05 + o.id) * z * 0.04;
                // cień na trawie
                if (o.stan != "martwa")
                {
                    ctx.fillStyle = Barwa.Rgba(20, 30, 10, 0.22 * (1 - unies / (z * 0.9)));
                    ctx.beginPath(); ctx.ellipse(sx, sy - z * 0.02, z * 0.62 * p.skala, z * 0.08 * p.skala, 0, 0, Math.PI * 2); ctx.fill();
                }
                owca(ctx, sx, sy - unies, z, p);
                if (p.beczy && z >= 6) bee(ctx, sx + o.face * z * 0.7 * p.skala, sy - z * 1.25 * p.skala - unies, z, tF - o.beczy!.Value, mlode);
            }
            ctx.restore();
        }

        /// <summary>„Bee” nad owcą: unosi się i blednie.</summary>
        static void bee(IPlotno ctx, double x, double y, double z, double ile, bool mlode)
        {
            double f = Math.Max(0, Math.Min(1, ile / 80));
            ctx.save();
            ctx.globalAlpha = 1 - f * f;
            ctx.font = $"italic {Js.Js.S(Math.Max(11, z * (mlode ? 0.5 : 0.62)))}px {Fonts.KROJ}";
            ctx.textAlign = "center"; ctx.textBaseline = "alphabetic";
            ctx.lineWidth = Math.Max(2, z * 0.12);
            ctx.strokeStyle = "rgba(250,246,236,0.85)";
            ctx.fillStyle = "rgba(60,44,30,0.95)";
            var t = mlode ? "mee" : "bee";
            ctx.strokeText(t, x, y - f * z * 0.5);
            ctx.fillText(t, x, y - f * z * 0.5);
            ctx.restore();
        }

        /// <summary>Owca przerzucona przez kark grabarza (`wariant` z Creature.trupWariant): (sx, sy) — barki niosącego.</summary>
        public static void owcaNaPlecach(IPlotno ctx, double sx, double sy, double z, double trupWariant, double kier, double krok)
        {
            var w = trupWariant - Owce.WARIANT;
            bool mlode = w >= 4;
            var p = new PozaOwcy { kier = -kier, skala = mlode ? 0.6 : 0.9, wariant = w % 4, stan = "niesiona" };
            ctx.save();
            ctx.translate(sx, sy);
            ctx.rotate(kier * (0.15 + krok * 0.1));
            owca(ctx, 0, z * 0.55 * p.skala, z, p);
            // zwisające nogi
            var (_, _, _, _, nogi) = barwy(p.wariant);
            ctx.strokeStyle = nogi; ctx.lineWidth = Math.Max(1, z * 0.08 * p.skala);
            ctx.beginPath();
            double s = z * p.skala;
            ctx.moveTo(-kier * s * 0.4, s * 0.1); ctx.lineTo(-kier * s * 0.45, s * 0.5 + krok * s * 0.05);
            ctx.moveTo(kier * s * 0.35, s * 0.1); ctx.lineTo(kier * s * 0.42, s * 0.5 - krok * s * 0.05);
            ctx.stroke();
            ctx.restore();
        }

        /// <summary>Owca w rzeźni (`k` 0…1 — ile już poćwiartowano): z każdym kawałkiem mniej runa, obok rośnie kupka mięsa.</summary>
        public static void owcaWRzezni(IPlotno ctx, double sx, double dno, double z, double trupWariant, double k, double zwrot, double ziarno, double drga)
        {
            var w = trupWariant - Owce.WARIANT;
            bool mlode = w >= 4;
            var p = new PozaOwcy { kier = zwrot, skala = (mlode ? 0.62 : 1.0) * (1 - k * 0.45), wariant = w % 4, stan = "martwa" };
            ctx.save();
            if (k > 0.05)
            {
                ctx.save();
                ctx.translate(sx + zwrot * z * 1.0, dno);
                RysZapasy.kupkaMiesa(ctx, z * 0.36, z * (0.08 + 0.22 * k), Math.Max(1, z * 0.05), k, ziarno);
                ctx.restore();
            }
            owca(ctx, sx, dno - drga, z, p);
            ctx.restore();
        }

        // ------------------------------------------------------------------ wilk

        /// <summary>Wilk na łące (po ludzie): poza ze stanu, nad nim pasek życia, gdy ranny; przy wyciu „auuu”.</summary>
        public static void rysujWilka(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var z = cam.zoom;
            foreach (var c in sim.creatures)
            {
                if (c.dead || c.wilk != true) continue;
                double sx = cam.toScreenX(c.x), sy = cam.toScreenY(c.y + 1);
                if (sx < -z * 4 || sx > cam.vw + z * 4 || sy < -z * 4 || sy > cam.vh + z * 4) continue;
                var tF = ZegarGry.tikZUlamkiem(sim, teraz);
                var stan = c.wilkStan ?? "idzie";
                double s = z * 1.05 * Math.Max(0.85, ustawienia.wielkoscSylwetek);
                bool wypad = c.atakOd != null || (c.ciosT is double ct && tF - ct < 18);
                if (stan == "walczy" && !wypad) stan = "stoi";
                if (stan == "walczy") stan = "wypad";
                ctx.save();
                ctx.fillStyle = Barwa.Rgba(20, 30, 10, 0.25);
                ctx.beginPath(); ctx.ellipse(sx, sy - z * 0.02, s * 0.85, s * 0.09, 0, 0, Math.PI * 2); ctx.fill();
                wilk(ctx, sx, sy, s, c.face >= 0 ? 1 : -1, stan, c.x * (stan == "goni" || stan == "ucieka" ? 3.0 : 3.9), ruch ? teraz : 0, c.id);
                ctx.restore();
                if (c.hp < Wilk.HP)
                {
                    double szer = s * 1.4, f = Math.Max(0, c.hp / Wilk.HP);
                    double by = sy - s * (stan == "wyje" ? 2.2 : 1.75);
                    ctx.fillStyle = "rgba(20,12,8,0.75)"; ctx.fillRect(sx - szer / 2 - 1, by - 1, szer + 2, Math.Max(3, z * 0.16) + 2);
                    ctx.fillStyle = f > 0.3 ? "rgba(196,48,36,0.95)" : "rgba(240,160,60,0.95)";
                    ctx.fillRect(sx - szer / 2, by, szer * f, Math.Max(3, z * 0.16));
                }
                if (stan == "wyje" && z >= 6)
                {
                    var f = ((tF - (c.wilkOd ?? tF)) % 150) / 150;
                    ctx.save();
                    ctx.globalAlpha = 1 - f;
                    ctx.font = $"italic {Js.Js.S(Math.Max(12, z * 0.7))}px {Fonts.KROJ}";
                    ctx.textAlign = "center";
                    ctx.lineWidth = Math.Max(2, z * 0.12); ctx.strokeStyle = "rgba(250,246,236,0.8)"; ctx.fillStyle = "rgba(40,30,24,0.95)";
                    double tx = sx + (c.face >= 0 ? 1 : -1) * s * 0.9, ty = sy - s * 2.3 - f * z * 0.8;
                    ctx.strokeText("auuu…", tx, ty); ctx.fillText("auuu…", tx, ty);
                    ctx.restore();
                }
            }
        }

        static readonly Barwa SIERSC = Barwa.Rgba(122, 116, 108), GRZBIET = Barwa.Rgba(82, 76, 70), PIERS = Barwa.Rgba(196, 188, 172), CIEMNE = Barwa.Rgba(58, 54, 50);

        /// <summary>
        /// Wilk w układzie lokalnym: (0,0) — ziemia pod środkiem, x ku pyskowi. Stany: idzie, stoi, skrada, goni, ucieka,
        /// je, wypad (kłapnięcie w walce), wyje (siedzi z łbem w górze).
        /// </summary>
        static void wilk(IPlotno ctx, double sx, double sy, double s, double kier, string stan, double faza, double t, double id)
        {
            ctx.save();
            ctx.translate(sx, sy);
            ctx.scale(kier, 1);
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, s * 0.04);
            bool galop = stan == "goni" || stan == "ucieka";
            bool siedzi = stan == "wyje";
            double nisko = stan == "skrada" ? 0.22 : stan == "je" ? 0.05 : 0;
            double cy = -0.78 * s + nisko * s;                    // środek tułowia
            double pochyl = siedzi ? -0.42 : stan == "wypad" ? -0.12 : galop ? 0.04 * Math.Sin(faza * 2) : 0;
            ctx.save();
            if (siedzi) ctx.translate(-0.25 * s, 0);
            // ogon: zwisa; w pogoni w tył, w ucieczce podkulony, przy skradaniu nisko
            double ogX = -0.72 * s, ogY = cy - 0.08 * s;
            double koX, koY;
            if (stan == "ucieka") { koX = -0.45 * s; koY = cy + 0.5 * s; }
            else if (stan == "goni") { koX = -1.45 * s; koY = cy - 0.15 * s; }
            else if (siedzi) { koX = -0.9 * s; koY = -0.05 * s; }
            else { koX = -1.25 * s; koY = cy + 0.45 * s + (t != 0 ? Math.Sin(t * 0.004 + id) * 0.05 * s : 0); }
            ctx.fillStyle = SIERSC;
            ctx.beginPath();
            ctx.moveTo(ogX, ogY - 0.1 * s);
            ctx.quadraticCurveTo((ogX + koX) / 2, Math.Min(ogY, koY) - 0.15 * s, koX, koY);
            ctx.quadraticCurveTo((ogX + koX) / 2 + 0.05 * s, (ogY + koY) / 2 + 0.2 * s, ogX + 0.05 * s, ogY + 0.14 * s);
            ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.fillStyle = PIERS;
            ctx.beginPath(); ctx.arc(koX, koY, 0.07 * s, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
            // nogi dalsze
            double nogiY = cy + 0.22 * s;
            if (!siedzi)
            {
                lapa(ctx, 0.48 * s, nogiY, s, kat(stan, faza + Math.PI, true), stan, 0.7);
                lapa(ctx, -0.5 * s, nogiY, s, kat(stan, faza, false), stan, 0.7);
            }
            else
            {
                lapa(ctx, 0.15 * s, cy + 0.3 * s, s, 0.05, "stoi", 0.7);
            }
            // tułów: zad, pierś, grzbiet ciemniejszy, brzuch jasny
            ctx.save();
            ctx.translate(0, cy);
            ctx.rotate(pochyl);
            double rx = galop ? 0.8 * s : 0.72 * s;
            ctx.fillStyle = SIERSC;
            ctx.beginPath();
            ctx.ellipse(0, 0, rx, 0.27 * s, 0, 0, Math.PI * 2);
            ctx.moveTo(rx * 0.55 + 0.34 * s, -0.02 * s); ctx.arc(rx * 0.55, -0.02 * s, 0.34 * s, 0, Math.PI * 2);
            ctx.moveTo(-rx * 0.62 + 0.3 * s, 0); ctx.arc(-rx * 0.62, 0, 0.3 * s, 0, Math.PI * 2);
            ctx.fill();
            ctx.beginPath();
            ctx.moveTo(-rx * 0.95, -0.05 * s);
            ctx.quadraticCurveTo(-rx * 0.6, -0.36 * s, 0, -0.27 * s);
            ctx.quadraticCurveTo(rx * 0.5, -0.4 * s, rx * 0.85, -0.25 * s);
            ctx.stroke();
            ctx.fillStyle = GRZBIET;
            ctx.beginPath(); ctx.ellipse(-0.05 * s, -0.2 * s, rx * 0.7, 0.1 * s, -0.03, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = PIERS;
            ctx.beginPath(); ctx.ellipse(rx * 0.68, 0.08 * s, 0.2 * s, 0.22 * s, -0.3, 0, Math.PI * 2); ctx.fill();
            ctx.beginPath(); ctx.ellipse(0, 0.18 * s, rx * 0.5, 0.07 * s, 0, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
            // nogi bliższe
            if (!siedzi)
            {
                lapa(ctx, 0.4 * s, nogiY, s, kat(stan, faza, true), stan, 1);
                lapa(ctx, -0.58 * s, nogiY, s, kat(stan, faza + Math.PI, false), stan, 1);
            }
            else
            {
                lapa(ctx, 0.28 * s, cy + 0.3 * s, s, -0.05, "stoi", 1);
                // zad na ziemi
                ctx.fillStyle = SIERSC;
                ctx.beginPath(); ctx.ellipse(-0.55 * s, -0.22 * s, 0.32 * s, 0.22 * s, 0, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            }
            // szyja i łeb
            double hx, hy, hk; bool pysk = false;
            switch (stan)
            {
                case "skrada": hx = 1.0 * s; hy = cy - 0.02 * s; hk = 0.25; break;
                case "je": hx = 0.98 * s; hy = -0.28 * s + (t != 0 ? Math.Abs(Math.Sin(t * 0.009 + id)) * 0.12 * s : 0); hk = 0.95; break;
                case "goni": case "ucieka": hx = 1.08 * s; hy = cy - 0.28 * s; hk = 0.1; break;
                case "wypad": hx = 1.18 * s; hy = cy - 0.4 * s; hk = -0.2; pysk = true; break;
                case "wyje": hx = 0.62 * s; hy = cy - 0.95 * s; hk = -1.15; pysk = true; break;
                default: hx = 0.95 * s; hy = cy - 0.42 * s; hk = 0.05; break;
            }
            ctx.fillStyle = SIERSC;
            ctx.beginPath();
            ctx.moveTo(0.42 * s, cy - 0.22 * s + (siedzi ? -0.2 * s : 0));
            ctx.quadraticCurveTo((0.42 * s + hx) / 2, (cy + hy) / 2 - 0.25 * s, hx - 0.05 * s, hy - 0.12 * s);
            ctx.lineTo(hx + 0.02 * s, hy + 0.14 * s);
            ctx.quadraticCurveTo((0.5 * s + hx) / 2, (cy + hy) / 2 + 0.15 * s, 0.62 * s, cy + 0.15 * s + (siedzi ? -0.2 * s : 0));
            ctx.closePath(); ctx.fill(); ctx.stroke();
            ctx.save();
            ctx.translate(hx, hy);
            ctx.rotate(hk);
            bool uszyPoSobie = galop || stan == "skrada" || stan == "wypad";
            // uszy
            ctx.fillStyle = GRZBIET;
            ctx.beginPath();
            ctx.moveTo(-0.12 * s, -0.12 * s); ctx.lineTo(uszyPoSobie ? -0.32 * s : -0.16 * s, uszyPoSobie ? -0.2 * s : -0.36 * s); ctx.lineTo(0.02 * s, -0.16 * s); ctx.closePath();
            ctx.fill(); ctx.stroke();
            // czaszka i pysk (klin), żuchwa — otwarta przy kłapnięciu i wyciu
            ctx.fillStyle = SIERSC;
            ctx.beginPath(); ctx.arc(0, 0, 0.19 * s, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.fillStyle = PIERS;
            ctx.beginPath();
            ctx.moveTo(0.05 * s, -0.12 * s); ctx.lineTo(0.42 * s, -0.04 * s); ctx.quadraticCurveTo(0.46 * s, 0.01 * s, 0.42 * s, 0.03 * s); ctx.lineTo(0.08 * s, 0.08 * s); ctx.closePath();
            ctx.fill(); ctx.stroke();
            double szczeka = pysk ? 0.35 : 0;
            ctx.save();
            ctx.translate(0.08 * s, 0.07 * s);
            ctx.rotate(szczeka);
            ctx.fillStyle = PIERS;
            ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0.3 * s, -0.01 * s); ctx.lineTo(0.28 * s, 0.05 * s); ctx.lineTo(0, 0.07 * s); ctx.closePath(); ctx.fill(); ctx.stroke();
            if (pysk)
            {
                ctx.fillStyle = Barwa.Rgba(150, 40, 40);
                ctx.beginPath(); ctx.moveTo(0.02 * s, -0.01 * s); ctx.lineTo(0.27 * s, -0.02 * s); ctx.lineTo(0.02 * s, 0.03 * s); ctx.closePath(); ctx.fill();
                ctx.fillStyle = Barwa.Rgba(250, 248, 240);
                ctx.beginPath(); ctx.moveTo(0.22 * s, -0.01 * s); ctx.lineTo(0.24 * s, -0.06 * s); ctx.lineTo(0.26 * s, -0.01 * s); ctx.closePath(); ctx.fill();
            }
            ctx.restore();
            // nos i oko
            ctx.fillStyle = Barwa.Rgba(24, 18, 16);
            ctx.beginPath(); ctx.arc(0.43 * s, -0.02 * s, 0.045 * s, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = Barwa.Rgba(232, 196, 70);
            ctx.beginPath(); ctx.ellipse(0.1 * s, -0.06 * s, 0.05 * s, 0.035 * s, -0.2, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = Barwa.Rgba(20, 14, 10);
            ctx.beginPath(); ctx.arc(0.11 * s, -0.06 * s, 0.022 * s, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
            ctx.restore();
        }

        /// <summary>Kąt nogi (rad, od pionu) w danym stanie: chód — wahadło, galop — szeroki wykrok, stoi — prosto.</summary>
        static double kat(string stan, double faza, bool przod)
        {
            switch (stan)
            {
                case "idzie": return Math.Sin(faza) * 0.35;
                case "skrada": return Math.Sin(faza) * 0.25 + (przod ? 0.25 : -0.2);
                case "goni": case "ucieka": return Math.Sin(faza) * 0.75 + (przod ? 0.2 : -0.15);
                case "wypad": return przod ? -0.45 : 0.3;
                case "je": return przod ? 0.2 : -0.1;
                default: return 0;
            }
        }

        /// <summary>Łapa wilka: udo i podudzie (zgięte w stawie), stopa; `jasnosc` &lt; 1 — dalsza noga w cieniu.</summary>
        static void lapa(IPlotno ctx, double x, double y0, double s, double k, string stan, double jasnosc)
        {
            double dl = -y0;
            double kolano = stan == "skrada" ? 0.55 : stan == "goni" || stan == "ucieka" ? 0.35 : 0.15;
            double mx = x + Math.Sin(k) * dl * 0.5, my = y0 + Math.Cos(k) * dl * 0.5;
            double ex = mx + Math.Sin(k - kolano) * dl * 0.5, ey = Math.Min(0, my + Math.Cos(k - kolano) * dl * 0.5);
            var b = jasnosc < 1 ? Barwa.Rgba(SIERSC.r * 255 * jasnosc, SIERSC.g * 255 * jasnosc, SIERSC.b * 255 * jasnosc) : SIERSC;
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(2, s * 0.15);
            ctx.beginPath(); ctx.moveTo(x, y0); ctx.lineTo(mx, my); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.strokeStyle = b; ctx.lineWidth = Math.Max(1.2, s * 0.11);
            ctx.beginPath(); ctx.moveTo(x, y0); ctx.lineTo(mx, my); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.fillStyle = CIEMNE;
            ctx.beginPath(); ctx.ellipse(ex + 0.05 * s, ey - 0.02 * s, 0.09 * s, 0.045 * s, 0, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = TUSZ; ctx.lineWidth = Math.Max(0.8, s * 0.04);
        }
    }
}
