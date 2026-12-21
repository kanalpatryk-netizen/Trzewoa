// (20.12, prośba użytkownika) CAŁA GRA W TRZECH WYMIARACH, JAK TARAS: każda wykuta pustka pod ziemią ma głębię.
// Przekrój zostaje przednią płaszczyzną, a za nim, GLEBIA kafli w głąb, stoi tylna ściana. Patrzymy lekko z góry (punkt
// zbiegu nad ekranem, jak na taras), więc widać posadzkę, a boczne ściany zbiegają się ku środkowi.
//  - RZUT: punkt przekroju P na głębokości d leży na ekranie w V + (P − V)·s(d), gdzie V to punkt zbiegu, a
//    s(d) = 1 / (1 + d / z0) — prawdziwa perspektywa (z0: odległość oka, rośnie, gdy kamera się oddala). Rzeczy w głębi
//    (meble, zapasy, ołtarz, pochodnie) rysują się tak samo jak na przekroju, tylko w przekształceniu „przesun(d)”.
//  - KRAWĘDZIE ZAOKRĄGLONE: pustka to nie kafle, tylko gładki kontur — pole „ile pustki” w narożnikach kafli,
//    wygładzone filtrem [1 2 1], i jego poziomica 0,5 (marching squares). Proste ściany zostają na krawędzi kafla, schodki
//    i narożniki zaokrąglają się (mniej więcej kafel promienia). Kawałki pustych kafli poza konturem zamalowuje skała.
//  - ŚCIANY: każdy odcinek konturu wyciąga się w głąb w czworokąt; widać te, które patrzą ku V (reszta jest za skałą).
//    Kolejność jak u malarza: najpierw dalsze od V, potem bliższe. Barwa z normalnej konturu (posadzka jaśniej, ściany
//    ciemniej, światło z góry z lewa) i w głąb coraz ciemniej; na posadzce płyty (w salach) albo kamyki, na ścianach słoje.
//  - TYLNA ŚCIANA: rycina (i ściany pokoi, mury lochu) narysowana jeszcze raz w przekształceniu „przesun(GLEBIA)”
//    i przycięta do konturu w głębi, z ciemnym kątem przy styku ze ścianami.
// Postacie zostają płaskie, jak na tarasie.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;

namespace Trzewia.Rysunek
{
    public static class Glebia3D
    {
        /// <summary>Włącznik (porównania przed/po).</summary>
        public static bool Wlaczona = true;
        /// <summary>Głębia wykutej pustki (kafle): od przekroju do tylnej ściany (Symulacja/Glebia.cs — tam też, gdzie stoją rzeczy).</summary>
        public const double GLEBIA = Glebia.GLEBIA;
        /// <summary>Odległość oka od przekroju w wysokościach płyty (przez zoom — w kaflach); mniejsza — mocniejsza perspektywa.</summary>
        const double OKO = 2.2;
        /// <summary>Punkt zbiegu: tyle wysokości płyty nad jej górną krawędzią (patrzymy z góry, jak na taras).</summary>
        const double ZBIEG_Y = 0.6;
        const double PROG = 0.5;

        static double los(double n) => Pieklo.los(n);

        // ---------------------------------------------------------------- rzut

        public static bool dziala(Sim sim) => Wlaczona && !sim.laka;
        /// <summary>Czy punkt świata (y) leży pod ziemią — tam, gdzie jest głębia.</summary>
        public static bool podZiemia(double wy) => wy > World.SURFACE_Y + 0.5;
        public static double vx(Camera cam) => cam.vw / 2;
        public static double vy(Camera cam) => -cam.vh * ZBIEG_Y;
        static double z0(Camera cam) => OKO * cam.vh / Math.Max(0.5, cam.zoom);
        /// <summary>Skala rysunku na głębokości d (kafle za przekrojem).</summary>
        public static double skala(Camera cam, double d) => 1 / (1 + d / z0(cam));
        /// <summary>Punkt ekranu (sx, sy) przekroju przesunięty na głębokość d.</summary>
        public static (double x, double y) rzut(Camera cam, double sx, double sy, double d)
        {
            var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            return (X + (sx - X) * s, Y + (sy - Y) * s);
        }
        /// <summary>Przekształcenie płótna: to, co narysujesz na przekroju, wyląduje na głębokości d.</summary>
        public static void przesun(IPlotno ctx, Camera cam, double d)
        {
            var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            ctx.translate(X, Y); ctx.scale(s, s); ctx.translate(-X, -Y);
        }

        /// <summary>Punkt świata (wx, wy) na głębokości d: ekran i skala. Nad ziemią (i bez głębi) — przekrój, skala 1.</summary>
        public static (double x, double y, double s) ekran(Sim sim, Camera cam, double wx, double wy, double d)
        {
            double sx = cam.toScreenX(wx), sy = cam.toScreenY(wy);
            if (d == 0 || !dziala(sim) || !podZiemia(wy)) return (sx, sy, 1);
            var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            return (X + (sx - X) * s, Y + (sy - Y) * s, s);
        }

        /// <summary>
        /// (20.12) Punkt świata (wx, wy) przy postaci — na jej głębokości pod ziemią (ChodWGlab: postać stoi w głębi), z skalą
        /// tej głębi; poza głębią — przekrój, skala 1. Do tego, co rysuje się przy postaci (niesione rzeczy, iskry, aura).
        /// </summary>
        public static (double x, double y, double s) przyPostaci(Camera cam, Creature c, double wx, double wy)
        {
            double sx = cam.toScreenX(wx), sy = cam.toScreenY(wy);
            var d = ChodWGlab.glebia(c);
            if (d == 0 || !Wlaczona || !podZiemia(wy)) return (sx, sy, 1);
            var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            return (X + (sx - X) * s, Y + (sy - Y) * s, s);
        }

        /// <summary>
        /// Odwrotność `ekran`: punkt ekranu (sx, sy) wzięty jako leżący na głębokości d → punkt świata (kafle). Do trafiania
        /// kliknięciem w rzeczy stojące w głębi (dźwignia). Nad ziemią i bez głębi — zwykłe toWorld.
        /// </summary>
        public static (double x, double y) naSwiat(Sim sim, Camera cam, double sx, double sy, double d)
        {
            double wx = cam.toWorldX(sx), wy = cam.toWorldY(sy);
            if (d == 0 || !dziala(sim) || !podZiemia(wy)) return (wx, wy);
            var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            return (cam.toWorldX(X + (sx - X) / s), cam.toWorldY(Y + (sy - Y) / s));
        }

        /// <summary>
        /// (20.12, chodzenie w głąb — Symulacja/ChodWGlab.cs) Posadzka pod punktem ekranu (sx, sy): idąc promieniem od przekroju
        /// w głąb aż trafi w skałę (od góry — posadzka, z boku — ściana; bez trafienia — tylna ściana). Wynik: kafel pustki,
        /// na którym się staje (x, y), i głębia (d). Null — pod palcem skała przekroju (albo nad ziemią, bez głębi).
        /// </summary>
        public static (double x, double y, double d)? posadzkaPod(Sim sim, Camera cam, double sx, double sy)
        {
            if (!dziala(sim)) return null;
            var w = sim.world;
            var (x0, y0) = naSwiat(sim, cam, sx, sy, 0);
            double px = Math.Floor(x0), py = Math.Floor(y0);
            if (!podZiemia(y0) || !w.inb(px, py) || w.solid(px, py)) return null;
            const double KROK = 0.05;
            for (var d = KROK; d < GLEBIA; d += KROK)
            {
                var (x, y) = naSwiat(sim, cam, sx, sy, d);
                double tx = Math.Floor(x), ty = Math.Floor(y);
                if (!w.inb(tx, ty) || w.solid(tx, ty)) return (px, py, d - KROK / 2);
                px = tx; py = ty;
            }
            return (px, py, GLEBIA);
        }

        /// <summary>
        /// Rysuj w głębi d to, co `rys` rysuje na przekroju (pod ziemią; wy — y świata rzeczy). `przytnij` — przyciąć do pustki
        /// z przodu (wysokie rzeczy, które w głębi mogłyby wyjść ponad strop przekroju).
        /// </summary>
        public static void wGlebi(IPlotno ctx, Sim sim, Camera cam, double d, double wy, Action rys, bool przytnij = false)
        {
            var b = wGlebiPoczatek(ctx, sim, cam, d, wy, przytnij);
            try { rys(); }
            finally { wGlebiKoniec(ctx, b); }
        }

        /// <summary>
        /// Początek rysowania w głębi d (jak wGlebi, bez lambdy — np. postać ze wszystkim, co przy niej). Zwraca, co oddać
        /// wGlebiKoniec; null — rysuje się na przekroju (nad ziemią, bez głębi, d = 0).
        /// </summary>
        public static double? wGlebiPoczatek(IPlotno ctx, Sim sim, Camera cam, double d, double wy, bool przytnij = false)
        {
            if (d == 0 || !dziala(sim) || !podZiemia(wy)) return null;
            ctx.save();
            if (przytnij && pustka != null) ctx.clip(pustka);
            przesun(ctx, cam, d);
            var b = biezaca; biezaca = d;
            return b;
        }

        /// <summary>Koniec rysowania w głębi zaczętego wGlebiPoczatek.</summary>
        public static void wGlebiKoniec(IPlotno ctx, double? poczatek)
        {
            if (poczatek is not double b) return;
            biezaca = b;
            ctx.restore();
        }

        /// <summary>Głębia, w której rysuje teraz wGlebi albo naTylnejScianie (0 — przekrój).</summary>
        static double biezaca;

        /// <summary>
        /// Wewnątrz wGlebi: narysuj coś jednak na przekroju (np. otwór w półce nad kryptą, przez który spada tobół z łbami —
        /// skała przekroju, a pieczęć pod nim stoi w głębi).
        /// </summary>
        public static void naPrzekroju(IPlotno ctx, Camera cam, Action rys)
        {
            if (biezaca == 0) { rys(); return; }
            var d = biezaca; var s = skala(cam, d);
            double X = vx(cam), Y = vy(cam);
            ctx.save();
            ctx.translate(X, Y); ctx.scale(1 / s, 1 / s); ctx.translate(-X, -Y);
            biezaca = 0;
            try { rys(); }
            finally { biezaca = d; ctx.restore(); }
        }

        /// <summary>
        /// Wewnątrz wGlebi: punkt ekranu przekroju (sx, sy) i długość r we współrzędnych tej głębi — narysowany tam, trafi
        /// dokładnie w to samo miejsce ekranu (np. tobół puszczony z rąk niosących, który spada na pieczęć w głębi).
        /// </summary>
        public static (double x, double y, double r) zPrzekroju(Camera cam, double sx, double sy, double r)
        {
            if (biezaca == 0) return (sx, sy, r);
            var s = skala(cam, biezaca);
            double X = vx(cam), Y = vy(cam);
            return (X + (sx - X) / s, Y + (sy - Y) / s, r / s);
        }

        /// <summary>
        /// Odwrotność zPrzekroju: punkt (sx, sy) i długość r we współrzędnych głębi, w której teraz rysuje wGlebi → ekran
        /// przekroju (np. gdzie naprawdę stoi na ekranie postać w głębi — dla tego, co rysuje się po niej, bez przekształcenia).
        /// </summary>
        public static (double x, double y, double r) zGlebi(Camera cam, double sx, double sy, double r)
        {
            if (biezaca == 0) return (sx, sy, r);
            var s = skala(cam, biezaca);
            double X = vx(cam), Y = vy(cam);
            return (X + (sx - X) * s, Y + (sy - Y) * s, r * s);
        }

        // ---------------------------------------------------------------- pustka tej klatki

        /// <summary>Gładka pustka (ekran) z ostatniego rysunku — do przycinania tego, co leży na tylnej ścianie.</summary>
        static Path2D? pustka;

        /// <summary>
        /// Rysuj na tylnej ścianie (po rysuj tej klatki): przekształcenie w głąb i przycięcie do pustki z przodu i w głębi.
        /// </summary>
        public static void naTylnejScianie(IPlotno ctx, Camera cam, Action<IPlotno> rysunek)
        {
            if (pustka == null) { rysunek(ctx); return; }
            ctx.save();
            ctx.clip(pustka);
            przesun(ctx, cam, GLEBIA);
            ctx.clip(pustka);
            var b = biezaca; biezaca = GLEBIA;
            try { rysunek(ctx); }
            finally { biezaca = b; ctx.restore(); }
        }

        // ---------------------------------------------------------------- barwy

        // posadzka (ubita ziemia, w salach płyty) i skała ścian — przód (oświetlony); w głąb ciemnieją
        static readonly double[] POSADZKA = { 118, 83, 58 }, SKALA = { 94, 65, 50 };
        const string SKALA_PRZOD = "rgb(44,27,21)";   // kawałki pustych kafli poza konturem — lico skały
        const string TYL = "rgb(30,21,18)";            // tylna ściana tam, gdzie rycina jest skałą

        struct Odcinek
        {
            public double ax, ay, bx, by;   // ekran (przekrój)
            public double nx, ny;           // normalna ku pustce
            public double wx, wy;           // środek w świecie (ziarno)
            public double klucz;            // odległość od V (kolejność malarza)
            public bool widac, budowana;    // patrzy ku V; posadzka zbudowanej sali
        }

        static readonly List<Odcinek> odcinki = new List<Odcinek>();

        /// <summary>
        /// Głębia całej pustki w widoku. `tylnaSciana` rysuje tło przekroju (rycinę, tynk, ściany pokoi) — tu jeszcze raz,
        /// w głębi. Wołane po rycinie i tarasie, przed wyposażeniem.
        /// </summary>
        public static void rysuj(IPlotno ctx, Sim sim, Camera cam, double teraz, Action<IPlotno>? tylnaSciana, Func<int, int, int>? kafelRyciny = null)
        {
            pustka = null;
            if (!dziala(sim)) return;
            var w = sim.world;
            double z = cam.zoom;
            if (z < 2) return;
            int SY = (int)World.SURFACE_Y;
            double V_x = vx(cam), V_y = vy(cam), sD = skala(cam, GLEBIA);
            // kafle, z których coś może trafić na ekran (tylna ściana zbiega ku V, więc dół i boki sięgają dalej)
            double pxMin = V_x + (0 - V_x) / sD, pxMax = V_x + (cam.vw - V_x) / sD, pyMax = V_y + (cam.vh - V_y) / sD;
            int X0 = Math.Max(0, (int)Math.Floor(cam.toWorldX(pxMin)) - 2), X1 = Math.Min((int)w.w - 1, (int)Math.Ceiling(cam.toWorldX(pxMax)) + 2);
            int Y0 = Math.Max(SY + 1, (int)Math.Floor(cam.toWorldY(0)) - 2), Y1 = Math.Min((int)w.h - 1, (int)Math.Ceiling(cam.toWorldY(pyMax)) + 2);
            if (Y0 > Y1 || X0 > X1) return;
            double yGruntu = cam.toScreenY(SY + 1);
            if (yGruntu > cam.vh) return;

            // pustka kafli z marginesem 2 (szyby nad gruntem biegną dalej w górę — taras zakrywa je sam)
            int MX = X1 - X0 + 5, MY = Y1 - Y0 + 5;
            var kafel = new byte[MX * MY];
            for (int j = 0; j < MY; j++)
            {
                int ty = Y0 - 2 + j; if (ty <= SY) ty = SY + 1;
                for (int i = 0; i < MX; i++)
                {
                    int tx = X0 - 2 + i;
                    // pustka taka, jaką rysuje rycina: nieodkryte jaskinie są skałą (poza jej oknem — prawda)
                    // (krypta z pieczęcią — jak w rysujRdzen — widać zawsze)
                    var t = kafelRyciny?.Invoke(tx, ty) ?? -1;
                    kafel[j * MX + i] = (byte)(tx >= 0 && tx < w.w && ty < w.h
                        && (t >= 0 ? Tiles.PASSABLE[t] == 1 || !w.laka && RysRdzen.wKrypcie(w, tx, ty) : w.passable(tx, ty)) ? 1 : 0);
                }
            }
            byte K(int tx, int ty) => kafel[(ty - (Y0 - 2)) * MX + (tx - (X0 - 2))];
            // narożniki: surowe (średnia 4 kafli) na [X0-1, X1+2], wygładzone na [X0, X1+1]
            int RX = X1 - X0 + 4, RY = Y1 - Y0 + 4;
            var surowe = new double[RX * RY];
            for (int j = 0; j < RY; j++)
                for (int i = 0; i < RX; i++)
                {
                    int cx = X0 - 1 + i, cy = Y0 - 1 + j;
                    surowe[j * RX + i] = (K(cx - 1, cy - 1) + K(cx, cy - 1) + K(cx - 1, cy) + K(cx, cy)) * 0.25;
                }
            int FX = X1 - X0 + 2, FY = Y1 - Y0 + 2;
            var pole = new double[FX * FY];
            for (int j = 0; j < FY; j++)
                for (int i = 0; i < FX; i++)
                {
                    double s = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                            s += surowe[(j + 1 + dj) * RX + (i + 1 + di)] * (di == 0 ? 2 : 1) * (dj == 0 ? 2 : 1);
                    pole[j * FX + i] = s / 16;
                }
            double F(int cx, int cy) => pole[(cy - Y0) * FX + (cx - X0)];

            // ---- marching squares: pustka (ścieżka), skała w pustych kaflach, odcinki konturu
            var sciezka = new Path2D();
            var lico = new Path2D();
            odcinki.Clear();
            var so = w.salaOltarza;
            var px = new double[8]; var py = new double[8]; var krzyz = new bool[8];
            var c = new double[4];
            for (int ty = Y0; ty <= Y1; ty++)
            {
                int bieg = -1; // początek biegu pełnych kafli pustki w tym wierszu
                for (int tx = X0; tx <= X1 + 1; tx++)
                {
                    double tl = 0, tr = 0, br = 0, bl = 0;
                    var pelny = false;
                    if (tx <= X1)
                    {
                        tl = F(tx, ty); tr = F(tx + 1, ty); br = F(tx + 1, ty + 1); bl = F(tx, ty + 1);
                        pelny = tl >= PROG && tr >= PROG && br >= PROG && bl >= PROG;
                    }
                    if (pelny) { if (bieg < 0) bieg = tx; continue; }
                    if (bieg >= 0)
                    {
                        double sx0 = cam.toScreenX(bieg), sx1 = cam.toScreenX(tx), sy0 = cam.toScreenY(ty), sy1 = cam.toScreenY(ty + 1);
                        sciezka.rect(sx0 - 0.3, sy0 - 0.3, sx1 - sx0 + 0.6, sy1 - sy0 + 0.6);
                        bieg = -1;
                    }
                    if (tx > X1) break;
                    if (tl < PROG && tr < PROG && br < PROG && bl < PROG) continue;
                    c[0] = tl; c[1] = tr; c[2] = br; c[3] = bl;
                    // obejście narożników zgodnie ze wskazówkami: narożnik pustki + przecięcia krawędzi
                    int n = 0;
                    for (int k = 0; k < 4; k++)
                    {
                        int k2 = (k + 1) & 3;
                        if (c[k] >= PROG) { px[n] = NX(tx, k); py[n] = NY(ty, k); krzyz[n] = false; n++; }
                        if ((c[k] >= PROG) != (c[k2] >= PROG))
                        {
                            var u = (PROG - c[k]) / (c[k2] - c[k]);
                            px[n] = NX(tx, k) + (NX(tx, k2) - NX(tx, k)) * u; py[n] = NY(ty, k) + (NY(ty, k2) - NY(ty, k)) * u; krzyz[n] = true; n++;
                        }
                    }
                    if (n < 3) continue;
                    sciezka.moveTo(cam.toScreenX(px[0]), cam.toScreenY(py[0]));
                    for (int k = 1; k < n; k++) sciezka.lineTo(cam.toScreenX(px[k]), cam.toScreenY(py[k]));
                    sciezka.closePath();
                    // odcinki konturu: kolejne dwa przecięcia na obejściu
                    for (int k = 0; k < n; k++)
                    {
                        int k2 = (k + 1) % n;
                        if (!krzyz[k] || !krzyz[k2]) continue;
                        double mx = (px[k] + px[k2]) / 2, my = (py[k] + py[k2]) / 2;
                        // normalna z gradientu pola (dwuliniowo) — gładka od kafla do kafla
                        double u = mx - tx, v = my - ty;
                        double gx = (1 - v) * (tr - tl) + v * (br - bl), gy = (1 - u) * (bl - tl) + u * (br - tr);
                        var gl = Math.Sqrt(gx * gx + gy * gy);
                        if (gl < 1e-6) continue;
                        gx /= gl; gy /= gl;
                        var o = new Odcinek
                        {
                            ax = cam.toScreenX(px[k]), ay = cam.toScreenY(py[k]), bx = cam.toScreenX(px[k2]), by = cam.toScreenY(py[k2]),
                            nx = gx, ny = gy, wx = mx, wy = my,
                        };
                        double sxm = (o.ax + o.bx) / 2, sym = (o.ay + o.by) / 2;
                        o.widac = gx * (V_x - sxm) + gy * (V_y - sym) > 0;
                        o.klucz = (sxm - V_x) * (sxm - V_x) + (sym - V_y) * (sym - V_y);
                        o.budowana = gy < -0.7 && (so.x1 >= 0 && mx >= so.x0 && mx <= so.x1 + 1 && my >= so.y0 && my <= so.y1 + 1.5
                            || w.wLochu(mx, my - 0.5, 1) || w.wKomnacie(mx, my - 0.5, 1) || wPokoju(sim, mx, my - 0.5)
                            || RysRdzen.wKrypcie(w, Math.Floor(mx), Math.Floor(my - 0.5)));
                        odcinki.Add(o);
                    }
                    // skała w pustym kaflu: obejście narożników skały
                    if (K(tx, ty) == 1)
                    {
                        int m = 0;
                        for (int k = 0; k < 4; k++)
                        {
                            int k2 = (k + 1) & 3;
                            if (c[k] < PROG) { px[m] = NX(tx, k); py[m] = NY(ty, k); m++; }
                            if ((c[k] >= PROG) != (c[k2] >= PROG))
                            {
                                var u = (PROG - c[k]) / (c[k2] - c[k]);
                                px[m] = NX(tx, k) + (NX(tx, k2) - NX(tx, k)) * u; py[m] = NY(ty, k) + (NY(ty, k2) - NY(ty, k)) * u; m++;
                            }
                        }
                        if (m >= 3)
                        {
                            lico.moveTo(cam.toScreenX(px[0]), cam.toScreenY(py[0]));
                            for (int k = 1; k < m; k++) lico.lineTo(cam.toScreenX(px[k]), cam.toScreenY(py[k]));
                            lico.closePath();
                        }
                    }
                }
            }
            if (sciezka.Pusta) return;
            pustka = sciezka;

            ctx.save();
            ctx.lineJoin = "round"; ctx.lineCap = "round";
            ctx.beginPath(); ctx.rect(-z, yGruntu, cam.vw + 2 * z, cam.vh - yGruntu + z); ctx.clip();
            // lico skały tam, gdzie kafel był pusty, a kontur go zaokrąglił (obrys ryciny pod spodem też)
            if (!lico.Pusta)
            {
                ctx.fillStyle = SKALA_PRZOD; ctx.fill(lico);
                ctx.strokeStyle = SKALA_PRZOD; ctx.lineWidth = Math.Max(1, z * 0.16); ctx.stroke(lico);
            }
            ctx.clip(sciezka);

            // ---- tylna ściana: rycina w głębi
            ctx.fillStyle = TYL; ctx.fillRect(-z, yGruntu, cam.vw + 2 * z, cam.vh - yGruntu + z);
            if (tylnaSciana != null)
            {
                ctx.save();
                przesun(ctx, cam, GLEBIA);
                ctx.clip(sciezka);
                tylnaSciana(ctx);
                ctx.restore();
            }
            // cień w kącie przy styku z bocznymi ścianami
            // (20.12, wydajność) odcinki konturu złożone w łamane: setki osobnych kresek z okrągłymi końcami to setki
            // konturów do obrysowania w każdym z pięciu obrysów konturu — łamana to jeden
            var wszystkie = lancuchy(false);
            var widoczne = lancuchy(true);
            ctx.beginPath();
            foreach (var l in wszystkie) lamana(ctx, cam, l, GLEBIA);
            ctx.strokeStyle = "rgba(8,5,4,0.34)"; ctx.lineWidth = Math.Max(2, z * 0.9 * sD); ctx.stroke();
            ctx.strokeStyle = "rgba(8,5,4,0.3)"; ctx.lineWidth = Math.Max(1, z * 0.35 * sD); ctx.stroke();

            // ---- ściany w głąb, od najdalszych od V
            odcinki.Sort((p, q) => q.klucz.CompareTo(p.klucz));
            const double LX = -0.29, LY = -0.957;
            foreach (var o in odcinki)
            {
                if (!o.widac) continue;
                var (a2x, a2y) = rzut(cam, o.ax, o.ay, GLEBIA);
                var (b2x, b2y) = rzut(cam, o.bx, o.by, GLEBIA);
                var gora = Math.Max(0, -o.ny);                   // 1 — posadzka, 0 — ściana pionowa
                var pos = Math.Min(1, Math.Max(0, (gora - 0.45) / 0.4));
                var swiatlo = 0.5 + 0.5 * Math.Max(0, o.nx * LX + o.ny * LY);
                var szum = 0.88 + 0.24 * los(Math.Floor(o.wx * 3) * 7919 + Math.Floor(o.wy * 3) * 104729);
                var k = swiatlo * szum;
                double r = (SKALA[0] + (POSADZKA[0] - SKALA[0]) * pos) * k, g = (SKALA[1] + (POSADZKA[1] - SKALA[1]) * pos) * k, b = (SKALA[2] + (POSADZKA[2] - SKALA[2]) * pos) * k;
                double mx = (o.ax + o.bx) / 2, my = (o.ay + o.by) / 2, m2x = (a2x + b2x) / 2, m2y = (a2y + b2y) / 2;
                var gr = ctx.createLinearGradient(mx, my, m2x, m2y);
                gr.addColorStop(0, Barwa.Rgba(r, g, b, 1));
                gr.addColorStop(0.55, Barwa.Rgba(r * 0.72, g * 0.7, b * 0.7, 1));
                gr.addColorStop(1, Barwa.Rgba(r * 0.46, g * 0.44, b * 0.44, 1));
                // szew między sąsiednimi ścianami (bez prześwitów): czworokąt wydłużony o 0,4 px na obu końcach odcinka
                // zamiast obrysu tą samą barwą — (20.12, wydajność) jeden rysunek na ścianę zamiast dwóch
                double ux = o.bx - o.ax, uy = o.by - o.ay, ul = Math.Sqrt(ux * ux + uy * uy);
                ux = ul > 1e-9 ? ux / ul * 0.4 : 0; uy = ul > 1e-9 ? uy / ul * 0.4 : 0;
                double u2x = b2x - a2x, u2y = b2y - a2y, u2l = Math.Sqrt(u2x * u2x + u2y * u2y);
                u2x = u2l > 1e-9 ? u2x / u2l * 0.4 : 0; u2y = u2l > 1e-9 ? u2y / u2l * 0.4 : 0;
                ctx.beginPath();
                ctx.moveTo(o.ax - ux, o.ay - uy); ctx.lineTo(o.bx + ux, o.by + uy); ctx.lineTo(b2x + u2x, b2y + u2y); ctx.lineTo(a2x - u2x, a2y - u2y); ctx.closePath();
                ctx.fillStyle = gr; ctx.fill();
                rysujFakture(ctx, cam, o, pos, z);
            }

            // ---- styk ścian z tylną ścianą (ciemny kant)
            ctx.beginPath();
            foreach (var l in widoczne) lamana(ctx, cam, l, GLEBIA);
            ctx.strokeStyle = "rgba(10,6,5,0.55)"; ctx.lineWidth = Math.Max(1, z * 0.05); ctx.stroke();
            ctx.restore();

            // lico przekroju: ciemny obrys i jasna krawędź skały wzdłuż konturu
            ctx.save();
            ctx.beginPath(); ctx.rect(-z, yGruntu, cam.vw + 2 * z, cam.vh - yGruntu + z); ctx.clip();
            ctx.lineCap = "round";
            ctx.beginPath();
            foreach (var l in wszystkie) lamana(ctx, cam, l, 0);
            ctx.strokeStyle = "rgba(20,12,9,0.85)"; ctx.lineWidth = Math.Max(1.2, z * 0.11); ctx.stroke();
            ctx.strokeStyle = "rgba(196,138,92,0.3)"; ctx.lineWidth = Math.Max(1, z * 0.045); ctx.stroke();
            ctx.restore();
        }

        static readonly Dictionary<(long, long), int> konce = new Dictionary<(long, long), int>();
        static readonly List<int> nastepny = new List<int>();

        static (long, long) Klucz(double x, double y) => ((long)Math.Round(x * 64), (long)Math.Round(y * 64));

        /// <summary>
        /// Odcinki konturu (wszystkie albo tylko widoczne) złożone w łamane — punkty przekroju po kolei. Kontur z marching
        /// squares jest zamknięty, więc odcinki łączą się końcami (koniec jednego to początek następnego, w tym samym
        /// kierunku obejścia); gdzie łańcuch się urywa (brzeg widoku, odcinek pominięty), zaczyna się nowa łamana.
        /// </summary>
        static List<List<(double x, double y)>> lancuchy(bool tylkoWidoczne)
        {
            var wynik = new List<List<(double x, double y)>>();
            int n = odcinki.Count;
            konce.Clear(); nastepny.Clear();
            var poprzedni = new bool[n];
            for (int i = 0; i < n; i++)
            {
                nastepny.Add(-1);
                if (tylkoWidoczne && !odcinki[i].widac) continue;
                konce[Klucz(odcinki[i].ax, odcinki[i].ay)] = i;
            }
            for (int i = 0; i < n; i++)
            {
                if (tylkoWidoczne && !odcinki[i].widac) continue;
                if (konce.TryGetValue(Klucz(odcinki[i].bx, odcinki[i].by), out var j) && j != i && !poprzedni[j]) { nastepny[i] = j; poprzedni[j] = true; }
            }
            var uzyty = new bool[n];
            void Idz(int start)
            {
                var l = new List<(double x, double y)> { (odcinki[start].ax, odcinki[start].ay) };
                for (int i = start; i >= 0 && !uzyty[i]; i = nastepny[i]) { uzyty[i] = true; l.Add((odcinki[i].bx, odcinki[i].by)); }
                wynik.Add(l);
            }
            // najpierw łańcuchy otwarte (od odcinka bez poprzednika), potem zamknięte pętle
            for (int i = 0; i < n; i++) if (!uzyty[i] && !poprzedni[i] && (!tylkoWidoczne || odcinki[i].widac)) Idz(i);
            for (int i = 0; i < n; i++) if (!uzyty[i] && (!tylkoWidoczne || odcinki[i].widac)) Idz(i);
            return wynik;
        }

        /// <summary>Łamana (punkty przekroju) na głębokości d dopisana do bieżącej ścieżki.</summary>
        static void lamana(IPlotno ctx, Camera cam, List<(double x, double y)> l, double d)
        {
            for (int k = 0; k < l.Count; k++)
            {
                var (x, y) = d == 0 ? l[k] : rzut(cam, l[k].x, l[k].y, d);
                if (k == 0) ctx.moveTo(x, y); else ctx.lineTo(x, y);
            }
        }

        static double NX(int tx, int k) => k == 1 || k == 2 ? tx + 1 : tx;
        static double NY(int ty, int k) => k >= 2 ? ty + 1 : ty;

        static bool wPokoju(Sim sim, double x, double y)
        {
            foreach (var p in sim.pomieszczenia)
                if (p.gotowe && Pomieszczenia.czyPokoj(p.rodzaj) && x >= p.x - 0.5 && x <= p.x + p.w + 0.5 && y >= p.y - 0.5 && y <= p.y + p.h + 0.5) return true;
            return false;
        }

        /// <summary>Faktura ściany: płyty posadzki w salach, kamyki na ubitej ziemi, słoje skały na ścianach.</summary>
        static void rysujFakture(IPlotno ctx, Camera cam, in Odcinek o, double pos, double z)
        {
            // punkt na ścianie: u — wzdłuż odcinka (0 = a), t — w głąb (0 = przekrój, 1 = tylna ściana)
            double ax = o.ax, ay = o.ay, bx = o.bx, by = o.by;
            (double x, double y) pkt(double u, double t) => rzut(cam, ax + (bx - ax) * u, ay + (by - ay) * u, GLEBIA * t);
            var ziarno = Math.Floor(o.wx * 2) * 7907 + Math.Floor(o.wy * 2) * 3571;
            if (pos > 0.5)
            {
                if (o.budowana)
                {
                    // płyty: szwy w głąb co dwa kafle, poprzeczne co ćwierć głębi, w co drugim pasie przesunięte
                    ctx.beginPath();
                    var tx = (int)Math.Floor(o.wx);
                    var lewy = Math.Min(o.ax, o.bx) <= cam.toScreenX(tx) + 0.5;
                    if ((tx & 1) == 0 && lewy)
                    {
                        var u0 = o.ax <= o.bx ? 0 : 1;
                        var (x0, y0) = pkt(u0, 0); var (x1, y1) = pkt(u0, 1);
                        ctx.moveTo(x0, y0); ctx.lineTo(x1, y1);
                    }
                    foreach (var t0 in new[] { 0.16, 0.36, 0.6, 0.86 })
                    {
                        var t = t0 + ((tx & 1) == 0 ? 0 : 0.05);
                        var (x0, y0) = pkt(0, t); var (x1, y1) = pkt(1, t);
                        ctx.moveTo(x0, y0); ctx.lineTo(x1, y1);
                    }
                    ctx.strokeStyle = "rgba(24,14,10,0.42)"; ctx.lineWidth = Math.Max(1, z * 0.045); ctx.stroke();
                }
                else
                {
                    // kamyki i grudy ziemi: mniejsze w głębi
                    for (int i = 0; i < 3; i++)
                    {
                        double u = los(ziarno + i * 13), t = 0.08 + 0.85 * los(ziarno + i * 29 + 5);
                        var (x, y) = pkt(u, t);
                        var s = skala(cam, GLEBIA * t);
                        var r = z * (0.05 + 0.07 * los(ziarno + i * 31)) * s;
                        ctx.beginPath(); ctx.ellipse(x, y, r * 1.5, r * 0.8, 0, 0, Math.PI * 2);
                        ctx.fillStyle = los(ziarno + i * 41) < 0.5 ? "rgba(30,18,12,0.5)" : "rgba(170,126,90,0.28)";
                        ctx.fill();
                    }
                }
            }
            else
            {
                // słoje skały: rysa biegnąca w głąb z losowego miejsca odcinka, czasem pęknięcie wzdłuż
                if (los(ziarno + 3) < 0.7)
                {
                    var u = los(ziarno + 7);
                    var (x0, y0) = pkt(u, 0.02); var (x1, y1) = pkt(u, 0.98);
                    ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1);
                    ctx.strokeStyle = "rgba(16,10,8,0.32)"; ctx.lineWidth = Math.Max(1, z * 0.04); ctx.stroke();
                }
                if (los(ziarno + 11) < 0.35)
                {
                    var t = 0.2 + 0.6 * los(ziarno + 17);
                    var (x0, y0) = pkt(0, t); var (x1, y1) = pkt(1, t + 0.06);
                    ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1);
                    ctx.strokeStyle = "rgba(190,140,100,0.12)"; ctx.lineWidth = Math.Max(1, z * 0.035); ctx.stroke();
                }
            }
        }
    }
}
