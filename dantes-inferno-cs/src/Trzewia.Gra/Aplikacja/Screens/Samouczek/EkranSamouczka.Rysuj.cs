// (12.12) NOWY SAMOUCZEK — wygląd. Zamiast ciemnej karty z rycin: drewniana tabliczka pasterza z pergaminem przybita
// gwoździami w prawym górnym rogu płyty. Na niej: zielona odznaka z numerem lekcji, tytuł, płotek postępu (słupek na
// lekcję, owca przy bieżącym), słowo pasterza kursywą z laską, lista kroków z kratkami do odhaczenia (bieżący
// podświetlony, pod nim klawisze), a na koniec lekcji — zdanie w zielonej ramce i „Dalej”.
//
// Wskazania: pole interfejsu — reszta ekranu lekko przygasa, wokół pola rozchodzą się dwa pierścienie, nad nim kiwa się
// gruba strzałka; miejsce na łące — obracający się przerywany pierścień z chorągiewką i podpisem, a gdy trzeba
// przeciągnąć, strzałka z palcem, który jedzie od początku do końca. Karta powitalna i karta „Nauka skończona” —
// ta sama tabliczka, na środku płyty, z pasem łąki, płotem i owcami.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using JS = Trzewia.Js.Js;
using JsMath = Trzewia.Js.JsMath;
using PozaOwcy = Trzewia.Rysunek.RysZwierzeta.PozaOwcy;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranSamouczka
    {
        static string S(double x) => JS.S(x);

        // ------------------------------------------------------------------ barwy pastwiska
        const string ATRAMENT = "rgba(46,30,16,0.96)";
        const string ATRAMENT_CICHY = "rgba(96,70,44,0.78)";
        const string ATRAMENT_BLADY = "rgba(96,70,44,0.5)";
        const string ZIELEN = "#4f7d2f";
        const string ZIELEN_JASNA = "rgba(200,242,128,0.98)";
        const string ZIELEN_CIEMNA = "rgba(28,46,14,0.62)";
        const double RAMKA = 9;

        static string pismo(double r, bool kursywa = false, int waga = 400) =>
            $"{(kursywa ? "italic " : "")}{(waga != 400 ? waga + " " : "")}{S(Math.Round(r * 10) / 10)}px {Ink.SERIF}";
        static string tytul(double r) => $"{S(Math.Round(r * 10) / 10)}px {Ink.SERIF_TYTUL}";

        bool nad(Obszar o) => wPolu(o, gra.ui.pointer.x, gra.ui.pointer.y);

        // ================================================================== klatka

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            vh = h;
            gra.rysuj(ctx, w, h, teraz);
            poleDalej = poleWstecz = polePomin = poleTabliczki = poleZwin = poleCzekaj = poleZacznij = poleGraj = poleMenu = poleStrzalki = null;
            ctx.save();
            ctx.textBaseline = "alphabetic";
            if (faza == "wstep") rysujWstep(ctx, w, h, teraz);
            else if (faza == "final") rysujFinal(ctx, w, h, teraz);
            // karta losu ma pierwszeństwo: tabliczka chowa się, póki gracz nie wybierze
            else if (gra.sim.wydarzenia.biezace == null)
            {
                var cur = biezacyKrok;
                var k = !zrobiona && cur >= 0 ? lekcja.kroki[cur] : null;
                var wsk = k?.wskaz?.Invoke(this);
                if (wsk != null && !wsk.swiat) wskazaniePola(ctx, w, h, wsk.o, wsk.podpis, teraz);
                else if (wsk != null) wskazanieSwiata(ctx, wsk, teraz);
                if (k?.gest != null) rysujGest(ctx, h, k.gest, teraz);
                rysujTabliczke(ctx, h, teraz, k, wsk);
            }
            ctx.restore();
        }

        // ================================================================== tabliczka lekcji

        void rysujTabliczke(IPlotno ctx, double h, double teraz, Krok? biez, Wskazanie? wsk)
        {
            var p = gra.plate;
            var telefon = p.waski || p.niski;
            double W = telefon ? Math.Min(p.w - 16, 520) : Math.Max(340, Math.Min(420, p.w * 0.28));
            double X = telefon ? p.x + (p.w - W) / 2 : p.x + p.w - W - 16, Y = p.y + (telefon ? 8 : 16);
            double R = telefon ? 13.5 : Math.Max(14, Math.Min(16, W / 26));
            double pad = telefon ? 10 : 14;
            var dostepne = h - Plyta.pasDolu(h) - 12 - Y;
            // okno gry (rytuały przy kapliczce, racje, zapas) stoi tam, gdzie zwykle tabliczka — tabliczka przechodzi na
            // drugą stronę płyty, nad okno postaci
            if (!telefon)
            {
                var okna = gra.oknaGry().ToList();
                bool koliduje(double x) => okna.Any(o => o.x < x + W && o.x + o.w > x && o.y < Y + 240 && o.y + o.h > Y);
                if (koliduje(X) && !koliduje(p.x + 16))
                {
                    X = p.x + 16;
                    if (gra.poleOkna("tlo") is { } op && op.x < X + W) dostepne = Math.Max(220, Math.Min(dostepne, op.y - 12 - Y));
                }
            }
            double x0 = X + RAMKA + pad, wew = W - 2 * (RAMKA + pad);

            if (zwinieta)
            {
                var hz = 2 * RAMKA + R * 2.5;
                ramaTabliczki(ctx, X, Y, W, hz, false);
                double rb = R * 0.82, cy = Y + hz / 2;
                odznaka(ctx, x0 + rb, cy, rb, S(idx + 1), zrobiona);
                ctx.font = tytul(R * 1.12);
                ctx.fillStyle = ATRAMENT; ctx.textAlign = "left";
                ctx.fillText(skroc(ctx, lekcja.tytul, wew - rb * 2 - 110), x0 + rb * 2 + 9, cy + R * 0.4);
                ctx.font = pismo(R * 0.82, true);
                ctx.fillStyle = ATRAMENT_CICHY; ctx.textAlign = "right";
                ctx.fillText(zrobiona ? "zrobione — rozwiń ▾" : "rozwiń ▾", x0 + wew, cy + R * 0.35);
                ctx.textAlign = "left";
                poleTabliczki = new Obszar(X, Y, W, hz);
                return;
            }

            // pomiar (bez rysowania), w razie potrzeby ściśnięty, żeby tabliczka nie weszła na księgę
            var scisk = 0;
            double H = 0;
            for (; scisk < 4; scisk++)
            {
                H = 2 * (RAMKA + pad) + trescTabliczki(ctx, false, scisk, x0, 0, wew, R, !telefon, teraz, biez, wsk);
                if (H <= dostepne) break;
            }
            scisk = Math.Min(scisk, 3);
            ramaTabliczki(ctx, X, Y, W, H, blysk > 0.02);
            trescTabliczki(ctx, true, scisk, x0, Y + RAMKA + pad, wew, R, !telefon, teraz, biez, wsk);
            poleTabliczki = new Obszar(X, Y, W, H);
        }

        /// <summary>Treść tabliczki: rysuje (albo tylko mierzy) i zwraca wysokość.</summary>
        double trescTabliczki(IPlotno ctx, bool rysuj, int scisk, double x0, double y0, double wew, double R, bool klawiatura, double teraz, Krok? biez, Wskazanie? wsk)
        {
            var L = lekcja;
            var yy = y0;
            var cur = biezacyKrok;
            ctx.textAlign = "left";

            // --- nagłówek: odznaka, tytuł, „lekcja n z m”, „zwiń”
            double rb = R * 1.08;
            double tx = x0 + rb * 2 + 10;
            if (rysuj)
            {
                odznaka(ctx, x0 + rb, yy + rb, rb, S(idx + 1), zrobiona);
                ctx.font = tytul(R * 1.34);
                ctx.fillStyle = ATRAMENT;
                ctx.fillText(skroc(ctx, L.tytul, wew - (tx - x0) - 48), tx, yy + rb * 0.92);
                ctx.font = pismo(R * 0.76, true);
                ctx.fillStyle = ATRAMENT_CICHY;
                ctx.fillText($"lekcja {S(idx + 1)} z {S(lekcje.Count)}", tx, yy + rb * 0.92 + R * 1.08);
                ctx.font = pismo(R * 0.78, true);
                var t = "zwiń ▴";
                var tw = ctx.measureText(t).width;
                var o = new Obszar(x0 + wew - tw - 6, yy - 4, tw + 12, R * 1.5);
                ctx.fillStyle = nad(o) ? ATRAMENT : ATRAMENT_BLADY;
                ctx.textAlign = "right";
                ctx.fillText(t, x0 + wew, yy + R * 0.75);
                ctx.textAlign = "left";
                poleZwin = o;
            }
            yy += Math.Max(rb * 2, rb * 0.92 + R * 1.4) + 6;

            // --- płotek postępu z owcą
            if (rysuj) plotek(ctx, x0, yy, wew, teraz);
            yy += 26;

            // --- słowo pasterza
            if (scisk < 3)
            {
                ctx.font = pismo(R * 0.94, true);
                var linie = zawin(ctx, L.slowo, wew - 24);
                var lh = R * 1.27;
                if (rysuj)
                {
                    laska(ctx, x0 + 6, yy + 1, Math.Min(R * 2.2, linie.Count * lh));
                    ctx.fillStyle = "rgba(78,54,32,0.92)";
                    for (var i = 0; i < linie.Count; i++) ctx.fillText(linie[i], x0 + 22, yy + R * 0.95 + i * lh);
                }
                yy += linie.Count * lh + 8;
            }

            // --- kreska
            if (rysuj)
            {
                ctx.strokeStyle = "rgba(150,118,74,0.5)"; ctx.lineWidth = 1;
                ctx.setLineDash(3, 4);
                ctx.beginPath(); ctx.moveTo(x0, Math.Floor(yy) + 0.5); ctx.lineTo(x0 + wew, Math.Floor(yy) + 0.5); ctx.stroke();
                ctx.setLineDash();
            }
            yy += 11;

            // --- kroki
            var cb = R * 0.98;
            for (var i = 0; i < L.kroki.Count; i++)
            {
                var k = L.kroki[i];
                var zrob = i < zaliczone.Length && zaliczone[i];
                var tenTeraz = i == cur && !zrobiona;
                var jednaLinia = !tenTeraz && (zrobiona || scisk >= 2 || (scisk >= 1 && zrob));
                ctx.font = pismo(R, false, tenTeraz ? 600 : 400);
                var tekst = k.tekst(this);
                var tw = wew - cb - 11;
                var linie = jednaLinia ? new List<string> { skroc(ctx, tekst, tw) } : zawin(ctx, tekst, tw);
                var lh = R * 1.3;
                var wys = linie.Count * lh;
                var dodatki = tenTeraz ? dodatkiKroku(ctx, false, k, x0 + cb + 11, 0, tw, R, klawiatura, teraz, wsk) : 0;
                if (rysuj)
                {
                    if (tenTeraz)
                    {
                        // podświetlenie bieżącego: jasna zieleń i pasek z lewej
                        ctx.fillStyle = "rgba(132,176,74,0.16)";
                        ctx.beginPath(); ctx.roundRect(x0 - 7, yy - 5, wew + 14, wys + dodatki + 9, 6); ctx.fill();
                        ctx.fillStyle = "rgba(95,143,62,0.85)";
                        ctx.beginPath(); ctx.roundRect(x0 - 7, yy - 5, 3, wys + dodatki + 9, 1.5); ctx.fill();
                    }
                    kratka(ctx, x0, yy + lh * 0.5 - cb * 0.62, cb, zrob, tenTeraz, teraz);
                    ctx.font = pismo(R, false, tenTeraz ? 600 : 400);
                    ctx.fillStyle = tenTeraz ? ATRAMENT : zrob ? ATRAMENT_BLADY : "rgba(96,70,44,0.62)";
                    for (var j = 0; j < linie.Count; j++) ctx.fillText(linie[j], x0 + cb + 11, yy + R * 0.98 + j * lh);
                    if (tenTeraz) dodatkiKroku(ctx, true, k, x0 + cb + 11, yy + wys, tw, R, klawiatura, teraz, wsk);
                }
                yy += wys + dodatki + (i < L.kroki.Count - 1 ? 8 : 4);
            }

            // --- koniec lekcji: zdanie w zielonej ramce
            if (zrobiona)
            {
                yy += 8;
                ctx.font = pismo(R * 0.96);
                var linie = zawin(ctx, L.koniec(this), wew - 46);
                var lh = R * 1.28;
                var hb = linie.Count * lh + 18;
                if (rysuj)
                {
                    ctx.fillStyle = $"rgba(95,143,62,{S(0.13 + 0.12 * blysk)})";
                    ctx.strokeStyle = "rgba(79,125,47,0.55)"; ctx.lineWidth = 1.2;
                    ctx.beginPath(); ctx.roundRect(x0 - 2, yy, wew + 4, hb, 7); ctx.fill(); ctx.stroke();
                    pieczec(ctx, x0 + 17, yy + 18, 11);
                    ctx.fillStyle = ATRAMENT;
                    for (var j = 0; j < linie.Count; j++) ctx.fillText(linie[j], x0 + 38, yy + 9 + R * 0.98 + j * lh);
                }
                yy += hb;
            }

            // --- przyciski
            yy += 12;
            var bh = R * 2.1;
            if (rysuj)
            {
                var prawa = x0 + wew;
                if (zrobiona) poleDalej = przyciskTabliczki(ctx, idx >= lekcje.Count - 1 ? "Zakończ naukę →" : "Dalej →", prawa, yy, R, true, true);
                else if (biez?.rozumiem == true) poleDalej = przyciskTabliczki(ctx, "Rozumiem", prawa, yy, R, true, true);
                var ty = yy + bh * 0.64;
                if (!zrobiona)
                {
                    var px = poleDalej is { } d ? d.x - 14 : prawa;
                    polePomin = odnosnik(ctx, "pomiń lekcję", px, ty, R, "right");
                }
                if (idx > 0) poleWstecz = odnosnik(ctx, "← wstecz", x0, ty, R, "left");
            }
            yy += bh;

            // --- stopka (komputer)
            if (klawiatura)
            {
                yy += 8;
                if (rysuj)
                {
                    ctx.font = pismo(R * 0.72, true);
                    ctx.fillStyle = ATRAMENT_BLADY; ctx.textAlign = "center";
                    ctx.fillText(zrobiona ? "Enter — dalej · Esc — wyjście z nauki" : "Esc — wyjście z nauki", x0 + wew / 2, yy + R * 0.7);
                    ctx.textAlign = "left";
                }
                yy += R * 0.9;
            }
            return yy - y0;
        }

        /// <summary>Pod bieżącym krokiem: klawisze i mysz, czekanie, „pokaż miejsce”. Zwraca wysokość.</summary>
        double dodatkiKroku(IPlotno ctx, bool rysuj, Krok k, double x, double y, double szer, double R, bool klawiatura, double teraz, Wskazanie? wsk)
        {
            var yy = y + 4;
            var rzad = R * 1.75;
            // klawisze i dopisek o myszy
            var klawisze = klawiatura ? k.klawisze : Array.Empty<Akcja>();
            if (klawisze.Length > 0 || k.mysz != null)
            {
                var xx = x;
                for (var i = 0; i < klawisze.Length; i++)
                {
                    if (i > 0)
                    {
                        ctx.font = pismo(R * 0.8, true);
                        if (rysuj) { ctx.fillStyle = ATRAMENT_CICHY; ctx.fillText("albo", xx + 3, yy + R * 0.98); }
                        xx += ctx.measureText("albo").width + 7;
                    }
                    xx += klawiszRys(ctx, nazwaAkcji(klawisze[i]), xx, yy, R, rysuj) + 3;
                }
                if (k.mysz != null)
                {
                    ctx.font = pismo(R * 0.82, true);
                    var t = (klawisze.Length > 0 ? "· " : "") + k.mysz;
                    var tw = ctx.measureText(t).width;
                    if (klawisze.Length > 0 && xx + 6 + tw > x + szer) { yy += rzad; xx = x; t = k.mysz; }
                    else if (klawisze.Length > 0) xx += 6;
                    if (rysuj) { ctx.fillStyle = ATRAMENT_CICHY; ctx.fillText(skroc(ctx, t, x + szer - xx), xx, yy + R * 0.98); }
                }
                yy += rzad;
            }
            // czekanie: czas płynie szybciej; po chwili — „nie czekaj dłużej”
            if (k.czekaj)
            {
                if (rysuj)
                {
                    klepsydra(ctx, x + 6, yy + R * 0.62, R * 0.62, teraz);
                    ctx.font = pismo(R * 0.82, true);
                    ctx.fillStyle = ATRAMENT_CICHY;
                    var t = gra.pauza ? "czas stoi — puść go spacją" : $"czas płynie {S(TEMPO_CZEKANIA)} razy szybciej";
                    ctx.fillText(t, x + 18, yy + R * 0.98);
                }
                yy += rzad;
                if (teraz - odKroku > CZEKAJ_POMIN_MS)
                {
                    if (rysuj) poleCzekaj = odnosnik(ctx, "nie czekaj dłużej →", x, yy + R * 0.98, R, "left");
                    yy += rzad;
                }
            }
            // wskazane miejsce poza kadrem
            if (wsk != null && wsk.swiat && !wKadrze(wsk.x, wsk.y, 0.02))
            {
                if (rysuj) poleStrzalki = odnosnik(ctx, "pokaż miejsce ➜", x, yy + R * 0.98, R, "left");
                yy += rzad;
            }
            return yy - y;
        }

        static string nazwaAkcji(Akcja a) => Keybinds.klawisze.TryGetValue(a, out var k) ? Keybinds.nazwaKlawisza(k) : "—";

        // ================================================================== części tabliczki

        /// <summary>Drewniana rama z pergaminem i czterema gwoździami.</summary>
        void ramaTabliczki(IPlotno ctx, double X, double Y, double W, double H, bool swieci)
        {
            ctx.save();
            // cień pod tabliczką
            ctx.shadowColor = "rgba(10,6,2,0.45)"; ctx.shadowBlur = 14; ctx.shadowOffsetY = 4;
            var g = ctx.createLinearGradient(X, Y, X, Y + H);
            g.addColorStop(0, "#946239"); g.addColorStop(0.5, "#7f522e"); g.addColorStop(1, "#6a4324");
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.roundRect(X, Y, W, H, 12); ctx.fill();
            ctx.shadowColor = "rgba(0,0,0,0)"; ctx.shadowBlur = 0; ctx.shadowOffsetY = 0;
            // słoje drewna na ramie
            ctx.save();
            ctx.beginPath(); ctx.roundRect(X, Y, W, H, 12); ctx.clip();
            ctx.strokeStyle = "rgba(52,30,14,0.28)"; ctx.lineWidth = 1;
            for (var i = 0; i < 6; i++)
            {
                var yy = Y + 2.5 + i * 1.4;
                ctx.beginPath(); ctx.moveTo(X, yy);
                ctx.bezierCurveTo(X + W * 0.3, yy + 1.4, X + W * 0.6, yy - 1.2, X + W, yy + 0.6); ctx.stroke();
                var yd = Y + H - 2.5 - i * 1.4;
                ctx.beginPath(); ctx.moveTo(X, yd);
                ctx.bezierCurveTo(X + W * 0.35, yd - 1.2, X + W * 0.7, yd + 1.3, X + W, yd - 0.4); ctx.stroke();
            }
            ctx.restore();
            ctx.strokeStyle = "rgba(40,22,8,0.85)"; ctx.lineWidth = 1.4;
            ctx.beginPath(); ctx.roundRect(X + 0.5, Y + 0.5, W - 1, H - 1, 12); ctx.stroke();
            // pergamin
            double px = X + RAMKA, py = Y + RAMKA, pw = W - 2 * RAMKA, ph = H - 2 * RAMKA;
            var gp = ctx.createLinearGradient(px, py, px, py + ph);
            gp.addColorStop(0, "#f8f1dc"); gp.addColorStop(1, "#ece0c2");
            ctx.fillStyle = gp;
            ctx.beginPath(); ctx.roundRect(px, py, pw, ph, 6); ctx.fill();
            var gb = ctx.createRadialGradient(px + pw / 2, py + ph / 2, Math.Min(pw, ph) * 0.3, px + pw / 2, py + ph / 2, Math.Max(pw, ph) * 0.75);
            gb.addColorStop(0, "rgba(255,250,235,0)"); gb.addColorStop(1, "rgba(160,120,70,0.16)");
            ctx.fillStyle = gb;
            ctx.beginPath(); ctx.roundRect(px, py, pw, ph, 6); ctx.fill();
            ctx.strokeStyle = "rgba(60,36,16,0.55)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.roundRect(px + 0.5, py + 0.5, pw - 1, ph - 1, 6); ctx.stroke();
            // gwoździe
            foreach (var (gx, gy) in new[] { (X + 5.5, Y + 5.5), (X + W - 5.5, Y + 5.5), (X + 5.5, Y + H - 5.5), (X + W - 5.5, Y + H - 5.5) })
                gwozdz(ctx, gx, gy, 2.7);
            // błysk po zaliczonej lekcji
            if (swieci)
            {
                ctx.strokeStyle = $"rgba(190,240,110,{S(0.85 * blysk)})"; ctx.lineWidth = 3 + 5 * blysk;
                ctx.beginPath(); ctx.roundRect(X - 2, Y - 2, W + 4, H + 4, 14); ctx.stroke();
            }
            ctx.restore();
        }

        static void gwozdz(IPlotno ctx, double x, double y, double r)
        {
            ctx.fillStyle = "rgba(20,12,4,0.5)";
            ctx.beginPath(); ctx.arc(x + 0.6, y + 0.9, r, 0, Math.PI * 2); ctx.fill();
            var g = ctx.createRadialGradient(x - r * 0.35, y - r * 0.4, r * 0.1, x, y, r);
            g.addColorStop(0, "#e6e0d4"); g.addColorStop(0.6, "#8f877a"); g.addColorStop(1, "#4d463c");
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fill();
        }

        /// <summary>Zielona odznaka z numerem (zrobiona — z ptaszkiem w rogu).</summary>
        static void odznaka(IPlotno ctx, double cx, double cy, double r, string napis, bool zrobiona)
        {
            ctx.fillStyle = "rgba(30,20,8,0.3)";
            ctx.beginPath(); ctx.arc(cx + 1, cy + 2, r, 0, Math.PI * 2); ctx.fill();
            var g = ctx.createRadialGradient(cx - r * 0.3, cy - r * 0.35, r * 0.1, cx, cy, r);
            g.addColorStop(0, "#8fc260"); g.addColorStop(1, "#3c6826");
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.arc(cx, cy, r, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "rgba(255,248,224,0.85)"; ctx.lineWidth = 1.5;
            ctx.beginPath(); ctx.arc(cx, cy, r - 2.6, 0, Math.PI * 2); ctx.stroke();
            ctx.fillStyle = "#fffbea"; ctx.textAlign = "center";
            ctx.font = tytul(r * (napis.Length > 1 ? 0.98 : 1.12));
            ctx.fillText(napis, cx, cy + r * 0.36);
            ctx.textAlign = "left";
            if (zrobiona) pieczec(ctx, cx + r * 0.72, cy + r * 0.72, r * 0.42);
        }

        /// <summary>Okrągła pieczątka z ptaszkiem.</summary>
        static void pieczec(IPlotno ctx, double cx, double cy, double r)
        {
            ctx.fillStyle = "#fffaf0";
            ctx.beginPath(); ctx.arc(cx, cy, r + 1.5, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = ZIELEN;
            ctx.beginPath(); ctx.arc(cx, cy, r, 0, Math.PI * 2); ctx.fill();
            ptaszek(ctx, cx, cy, r * 1.1, "#ffffff");
        }

        static void ptaszek(IPlotno ctx, double cx, double cy, double s, string barwa)
        {
            ctx.strokeStyle = barwa; ctx.lineWidth = Math.Max(1.6, s * 0.22); ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.beginPath();
            ctx.moveTo(cx - s * 0.42, cy + s * 0.02);
            ctx.lineTo(cx - s * 0.12, cy + s * 0.32);
            ctx.lineTo(cx + s * 0.45, cy - s * 0.34);
            ctx.stroke();
            ctx.lineCap = "butt"; ctx.lineJoin = "miter";
        }

        /// <summary>Kratka kroku: zrobiony — zielona z ptaszkiem, bieżący — oddychająca zielona ramka, dalszy — blada.</summary>
        static void kratka(IPlotno ctx, double x, double y, double s, bool zrob, bool biez, double teraz)
        {
            if (zrob)
            {
                ctx.fillStyle = ZIELEN;
                ctx.beginPath(); ctx.roundRect(x, y, s, s, 3.5); ctx.fill();
                ptaszek(ctx, x + s / 2, y + s / 2, s * 0.9, "#fffbea");
                return;
            }
            ctx.fillStyle = "rgba(255,252,240,0.9)";
            ctx.beginPath(); ctx.roundRect(x, y, s, s, 3.5); ctx.fill();
            if (biez)
            {
                var puls = 0.5 + 0.5 * JsMath.Sin(teraz * 0.006);
                ctx.strokeStyle = $"rgba(79,125,47,{S(0.65 + 0.35 * puls)})"; ctx.lineWidth = 2;
            }
            else { ctx.strokeStyle = "rgba(150,122,84,0.7)"; ctx.lineWidth = 1.2; }
            ctx.beginPath(); ctx.roundRect(x, y, s, s, 3.5); ctx.stroke();
        }

        /// <summary>Płotek postępu: słupek na lekcję (zrobione — ciemne drewno, bieżąca — zielony), owca przy bieżącym.</summary>
        void plotek(IPlotno ctx, double x, double y, double w, double teraz)
        {
            var n = lekcje.Count;
            if (n < 2) return;
            var krok = (w - 14) / (n - 1);
            double x1 = x + 4, x2 = x + 4 + krok * (n - 1);
            ctx.strokeStyle = "rgba(122,86,50,0.55)"; ctx.lineWidth = 1.6;
            foreach (var yr in new[] { y + 7.5, y + 13.5 })
            {
                ctx.beginPath(); ctx.moveTo(x1, yr); ctx.lineTo(x2, yr); ctx.stroke();
            }
            // trawa pod płotem
            ctx.strokeStyle = "rgba(96,140,58,0.55)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(x1 - 3, y + 19.5); ctx.lineTo(x2 + 3, y + 19.5); ctx.stroke();
            for (var i = 0; i < n; i++)
            {
                var px = x1 + i * krok;
                var zrob = i < idx || (i == idx && zrobiona);
                ctx.fillStyle = zrob ? "#8b5e34" : i == idx ? "#5c8c3c" : "rgba(168,140,104,0.5)";
                ctx.beginPath();
                ctx.moveTo(px - 1.7, y + 19); ctx.lineTo(px - 1.7, y + 2.2); ctx.lineTo(px, y); ctx.lineTo(px + 1.7, y + 2.2); ctx.lineTo(px + 1.7, y + 19);
                ctx.closePath(); ctx.fill();
            }
            // owca przy bieżącym słupku (po zaliczonej lekcji — idzie dalej)
            var ox = x1 + idx * krok + (idx >= n - 1 ? -7 : 7) + (zrobiona ? Math.Min(krok * 0.5, 6) : 0);
            RysZwierzeta.owca(ctx, ox, y + 19.5, 12.5, new PozaOwcy
            {
                kier = idx >= n - 1 ? -1 : 1, skala = 1, faza = teraz * 0.012, wariant = 0,
                stan = blysk > 0.05 ? "idzie" : "pasie", zuje = (teraz * 0.004) % 1,
            });
        }

        /// <summary>Laska pasterska — znak przy słowie pasterza.</summary>
        static void laska(IPlotno ctx, double x, double y, double h)
        {
            var r = Math.Max(3, h * 0.17);
            ctx.strokeStyle = "rgba(112,78,44,0.9)"; ctx.lineWidth = 2; ctx.lineCap = "round";
            ctx.beginPath();
            ctx.moveTo(x, y + h);
            ctx.lineTo(x, y + r);
            ctx.arc(x + r, y + r, r, Math.PI, Math.PI * 2);
            ctx.lineTo(x + 2 * r, y + r * 1.7);
            ctx.stroke();
            ctx.lineCap = "butt";
        }

        /// <summary>Klepsydra (krok czekania) — piasek przesypuje się w rytm czasu.</summary>
        static void klepsydra(IPlotno ctx, double cx, double cy, double r, double teraz)
        {
            var f = (teraz * 0.0005) % 1;
            ctx.strokeStyle = "rgba(96,66,38,0.9)"; ctx.lineWidth = 1.3;
            ctx.beginPath();
            ctx.moveTo(cx - r, cy - r * 1.2); ctx.lineTo(cx + r, cy - r * 1.2);
            ctx.lineTo(cx, cy); ctx.lineTo(cx + r, cy + r * 1.2); ctx.lineTo(cx - r, cy + r * 1.2); ctx.lineTo(cx, cy); ctx.closePath();
            ctx.stroke();
            ctx.fillStyle = "rgba(196,150,74,0.9)";
            var gora = (1 - f) * r;
            ctx.beginPath(); ctx.moveTo(cx - gora * 0.8, cy - gora * 0.95); ctx.lineTo(cx + gora * 0.8, cy - gora * 0.95); ctx.lineTo(cx, cy); ctx.closePath(); ctx.fill();
            var dol = f * r;
            ctx.beginPath(); ctx.moveTo(cx - dol * 0.85, cy + r * 1.15); ctx.lineTo(cx + dol * 0.85, cy + r * 1.15); ctx.lineTo(cx, cy + r * 1.15 - dol); ctx.closePath(); ctx.fill();
        }

        /// <summary>Klawisz z klawiatury (z cieniem dolnej krawędzi). Zwraca szerokość.</summary>
        static double klawiszRys(IPlotno ctx, string napis, double x, double y, double R, bool rysuj)
        {
            ctx.font = pismo(R * 0.8, false, 700);
            var tw = Math.Max(R * 1.3, ctx.measureText(napis).width + R * 0.85);
            if (!rysuj) return tw;
            var hh = R * 1.32;
            ctx.fillStyle = "rgba(96,70,44,0.6)";
            ctx.beginPath(); ctx.roundRect(x, y + 2, tw, hh, 4); ctx.fill();
            ctx.fillStyle = "#fdf9ee"; ctx.strokeStyle = "rgba(96,70,44,0.8)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.roundRect(x, y, tw, hh, 4); ctx.fill(); ctx.stroke();
            ctx.fillStyle = ATRAMENT; ctx.textAlign = "center";
            ctx.fillText(napis, x + tw / 2, y + hh * 0.72);
            ctx.textAlign = "left";
            return tw;
        }

        /// <summary>Przycisk-tabliczka z drewna (główny — zielony) z dziurką na sznurek. Zwraca pole.</summary>
        Obszar przyciskTabliczki(IPlotno ctx, string napis, double x, double y, double R, bool glowny, bool odPrawej)
        {
            ctx.font = pismo(R * 0.98, false, 700);
            var tw = ctx.measureText(napis).width;
            double bw = tw + R * 2.4, bh = R * 2.1;
            var bx = odPrawej ? x - bw : x;
            var o = new Obszar(bx, y, bw, bh);
            var naD = nad(o);
            ctx.fillStyle = "rgba(40,24,10,0.35)";
            ctx.beginPath(); ctx.roundRect(bx + 1, y + 3, bw, bh, 6); ctx.fill();
            var g = ctx.createLinearGradient(0, y, 0, y + bh);
            if (glowny) { g.addColorStop(0, naD ? "#82b752" : "#6c9e40"); g.addColorStop(1, naD ? "#55893a" : "#477529"); }
            else { g.addColorStop(0, naD ? "#b98852" : "#a5764a"); g.addColorStop(1, "#7d5432"); }
            ctx.fillStyle = g;
            ctx.beginPath(); ctx.roundRect(bx, y + (naD ? -1 : 0), bw, bh, 6); ctx.fill();
            ctx.strokeStyle = "rgba(34,24,10,0.85)"; ctx.lineWidth = 1.2;
            ctx.beginPath(); ctx.roundRect(bx + 0.5, y + 0.5 + (naD ? -1 : 0), bw - 1, bh - 1, 6); ctx.stroke();
            ctx.fillStyle = "rgba(255,255,255,0.18)";
            ctx.beginPath(); ctx.roundRect(bx + 3, y + 2 + (naD ? -1 : 0), bw - 6, bh * 0.36, 4); ctx.fill();
            ctx.fillStyle = "rgba(26,16,6,0.6)";
            ctx.beginPath(); ctx.arc(bx + R * 0.62, y + bh / 2 + (naD ? -1 : 0), R * 0.17, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "#fffaea"; ctx.textAlign = "center";
            ctx.fillText(napis, bx + bw / 2 + R * 0.28, y + bh * 0.66 + (naD ? -1 : 0));
            ctx.textAlign = "left";
            return o;
        }

        /// <summary>Odnośnik kursywą z podkreśleniem (wstecz, pomiń, nie czekaj). Zwraca pole.</summary>
        Obszar odnosnik(IPlotno ctx, string napis, double x, double y, double R, string wyrownanie)
        {
            ctx.font = pismo(R * 0.84, true);
            var tw = ctx.measureText(napis).width;
            var bx = wyrownanie == "right" ? x - tw : wyrownanie == "center" ? x - tw / 2 : x;
            var o = new Obszar(bx - 6, y - R * 1.05, tw + 12, R * 1.6);
            var naD = nad(o);
            ctx.textAlign = "left";
            ctx.fillStyle = naD ? ATRAMENT : ATRAMENT_CICHY;
            ctx.fillText(napis, bx, y);
            ctx.strokeStyle = naD ? "rgba(46,30,16,0.8)" : "rgba(96,70,44,0.35)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.moveTo(bx, Math.Floor(y + 3) + 0.5); ctx.lineTo(bx + tw, Math.Floor(y + 3) + 0.5); ctx.stroke();
            return o;
        }

        /// <summary>Podpis w ciemnozielonej pigułce, środek w (x, y).</summary>
        static void pigulka(IPlotno ctx, string napis, double x, double y, double R)
        {
            ctx.font = pismo(R * 0.86, false, 700);
            var tw = ctx.measureText(napis).width;
            double w = tw + R * 1.3, h = R * 1.6;
            ctx.fillStyle = "rgba(30,48,18,0.92)";
            ctx.beginPath(); ctx.roundRect(x - w / 2, y - h / 2, w, h, h / 2); ctx.fill();
            ctx.strokeStyle = "rgba(200,242,128,0.75)"; ctx.lineWidth = 1;
            ctx.beginPath(); ctx.roundRect(x - w / 2 + 0.5, y - h / 2 + 0.5, w - 1, h - 1, h / 2); ctx.stroke();
            ctx.fillStyle = "#f2ffe0"; ctx.textAlign = "center";
            ctx.fillText(napis, x, y + R * 0.31);
            ctx.textAlign = "left";
        }

        static List<string> zawin(IPlotno ctx, string tekst, double maxW)
        {
            var wynik = new List<string>();
            var linia = "";
            foreach (var s in tekst.Split(' '))
            {
                var test = linia.Length > 0 ? linia + " " + s : s;
                if (linia.Length > 0 && ctx.measureText(test).width > maxW) { wynik.Add(linia); linia = s; }
                else linia = test;
            }
            if (linia.Length > 0) wynik.Add(linia);
            return wynik;
        }

        static string skroc(IPlotno ctx, string tekst, double maxW)
        {
            if (ctx.measureText(tekst).width <= maxW) return tekst;
            var t = tekst;
            while (t.Length > 1 && ctx.measureText(t + "…").width > maxW) t = t.Substring(0, t.Length - 1);
            return t.TrimEnd(' ', ',', '.', ':', '—', ';') + "…";
        }

        // ================================================================== wskazania

        /// <summary>Pole interfejsu: reszta ekranu przygasa, wokół pola rozchodzą się pierścienie, nad nim kiwa się strzałka.</summary>
        void wskazaniePola(IPlotno ctx, double w, double h, Obszar o, string? podpis, double teraz)
        {
            const double m = 5;
            double hx = o.x - m, hy = o.y - m, hw = o.w + 2 * m, hh = o.h + 2 * m;
            ctx.save();
            ctx.beginPath(); ctx.rect(0, 0, w, h); ctx.roundRect(hx, hy, hw, hh, 8);
            ctx.fillStyle = "rgba(18,12,6,0.3)";
            ctx.fill("evenodd");
            for (var i = 0; i < 2; i++)
            {
                var f = (teraz * 0.0011 + i * 0.5) % 1;
                var d = f * 13;
                ctx.strokeStyle = $"rgba(200,242,128,{S(0.85 * (1 - f))})"; ctx.lineWidth = 2;
                ctx.beginPath(); ctx.roundRect(hx - d, hy - d, hw + 2 * d, hh + 2 * d, 8 + d); ctx.stroke();
            }
            ctx.strokeStyle = ZIELEN_CIEMNA; ctx.lineWidth = 4.5;
            ctx.beginPath(); ctx.roundRect(hx, hy, hw, hh, 8); ctx.stroke();
            ctx.strokeStyle = ZIELEN_JASNA; ctx.lineWidth = 2.4;
            ctx.beginPath(); ctx.roundRect(hx, hy, hw, hh, 8); ctx.stroke();
            var nadPolem = hy > gra.plate.y + 80;
            var bob = JsMath.Sin(teraz * 0.008) * 5;
            double ax = hx + hw / 2, ay = nadPolem ? hy - 8 - bob : hy + hh + 8 + bob;
            strzalkaGruba(ctx, ax, ay, nadPolem ? 1 : -1);
            if (podpis != null) pigulka(ctx, podpis, ax, nadPolem ? ay - 50 : ay + 50, 14);
            ctx.restore();
        }

        /// <summary>Gruba zielona strzałka z grotem w (x, y): kier 1 — w dół, -1 — w górę.</summary>
        static void strzalkaGruba(IPlotno ctx, double x, double y, double kier)
        {
            double d(double v) => y - v * kier;
            ctx.beginPath();
            ctx.moveTo(x, y);
            ctx.lineTo(x - 13, d(15));
            ctx.lineTo(x - 5, d(15));
            ctx.lineTo(x - 5, d(36));
            ctx.lineTo(x + 5, d(36));
            ctx.lineTo(x + 5, d(15));
            ctx.lineTo(x + 13, d(15));
            ctx.closePath();
            ctx.fillStyle = "rgba(150,212,82,0.98)";
            ctx.fill();
            ctx.strokeStyle = "rgba(24,40,12,0.9)"; ctx.lineWidth = 1.6; ctx.lineJoin = "round";
            ctx.stroke();
            ctx.lineJoin = "miter";
        }

        /// <summary>Miejsce na łące: obracający się pierścień z chorągiewką i podpisem, pokaz przeciągnięcia.</summary>
        void wskazanieSwiata(IPlotno ctx, Wskazanie wsk, double teraz)
        {
            var cam = gra.cam; var p = gra.plate; var z = cam.zoom;
            double left = cam.x - cam.vw / 2 / z, top = cam.y - cam.vh / 2 / z;
            double sx = p.x + (wsk.x - left) * z, sy = p.y + (wsk.y - top) * z;
            ctx.save();
            ctx.beginPath(); ctx.rect(p.x, p.y, p.w, p.h); ctx.clip();
            if (wsk.ciagnijX != 0 || wsk.ciagnijY != 0) rysujCiagniecie(ctx, sx, sy, sx + wsk.ciagnijX * z, sy + wsk.ciagnijY * z, teraz);
            var widac = sx > p.x && sy > p.y && sx < p.x + p.w && sy < p.y + p.h;
            if (widac)
            {
                var r = Math.Max(15, Math.Min(Math.Min(p.w, p.h) * 0.12, wsk.r * z));
                ctx.fillStyle = "rgba(210,246,150,0.13)";
                ctx.beginPath(); ctx.arc(sx, sy, r, 0, Math.PI * 2); ctx.fill();
                ctx.setLineDash(7, 6);
                ctx.lineDashOffset = -teraz * 0.025;
                ctx.strokeStyle = ZIELEN_CIEMNA; ctx.lineWidth = 4.6;
                ctx.beginPath(); ctx.arc(sx, sy, r, 0, Math.PI * 2); ctx.stroke();
                ctx.strokeStyle = ZIELEN_JASNA; ctx.lineWidth = 2.4;
                ctx.beginPath(); ctx.arc(sx, sy, r, 0, Math.PI * 2); ctx.stroke();
                ctx.setLineDash();
                // chorągiewka na tyczce
                double fx = sx + r * 0.7, fy = sy - r * 0.7;
                ctx.strokeStyle = "rgba(60,38,18,0.95)"; ctx.lineWidth = 2;
                ctx.beginPath(); ctx.moveTo(fx, fy); ctx.lineTo(fx, fy - 28); ctx.stroke();
                var fal = JsMath.Sin(teraz * 0.007) * 2.5;
                ctx.fillStyle = "#d4553a";
                ctx.beginPath();
                ctx.moveTo(fx + 1, fy - 28);
                ctx.quadraticCurveTo(fx + 9, fy - 27 + fal, fx + 18, fy - 23 + fal);
                ctx.quadraticCurveTo(fx + 9, fy - 20 - fal, fx + 1, fy - 17);
                ctx.closePath(); ctx.fill();
                ctx.strokeStyle = "rgba(60,20,10,0.8)"; ctx.lineWidth = 1; ctx.stroke();
                if (wsk.podpis != null)
                {
                    ctx.font = pismo(14 * 0.86, false, 700);
                    var tw = ctx.measureText(wsk.podpis).width + 14 * 1.3;
                    var lx = Math.Min(fx + 24 + tw / 2, p.x + p.w - tw / 2 - 6);
                    pigulka(ctx, wsk.podpis, lx, fy - 22, 14);
                }
            }
            ctx.restore();
        }

        /// <summary>Pokaz przeciągnięcia: przerywana strzałka i palec, który jedzie od początku do końca.</summary>
        static void rysujCiagniecie(IPlotno ctx, double sx, double sy, double ex, double ey, double teraz)
        {
            double dx = ex - sx, dy = ey - sy, d = Math.Sqrt(dx * dx + dy * dy);
            if (d < 6) return;
            ctx.save();
            ctx.setLineDash(6, 5);
            ctx.lineDashOffset = -teraz * 0.03;
            ctx.strokeStyle = ZIELEN_CIEMNA; ctx.lineWidth = 4.2;
            ctx.beginPath(); ctx.moveTo(sx, sy); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.strokeStyle = "rgba(240,252,214,0.96)"; ctx.lineWidth = 2;
            ctx.beginPath(); ctx.moveTo(sx, sy); ctx.lineTo(ex, ey); ctx.stroke();
            ctx.setLineDash();
            var kat = Math.Atan2(dy, dx);
            ctx.fillStyle = "rgba(240,252,214,0.98)"; ctx.strokeStyle = "rgba(24,40,12,0.85)"; ctx.lineWidth = 1.2;
            ctx.beginPath();
            ctx.moveTo(ex, ey);
            ctx.lineTo(ex - Math.Cos(kat - 0.5) * 13, ey - Math.Sin(kat - 0.5) * 13);
            ctx.lineTo(ex - Math.Cos(kat + 0.5) * 13, ey - Math.Sin(kat + 0.5) * 13);
            ctx.closePath(); ctx.fill(); ctx.stroke();
            // palec: jedzie przez 80% okresu, potem chwilę stoi na końcu
            var f = (teraz * 0.0005) % 1;
            var e = f < 0.8 ? f / 0.8 : 1;
            var ease = e * e * (3 - 2 * e);
            double px = sx + dx * ease, py = sy + dy * ease;
            ctx.fillStyle = "rgba(255,255,255,0.92)"; ctx.strokeStyle = "rgba(24,40,12,0.9)"; ctx.lineWidth = 1.5;
            ctx.beginPath(); ctx.arc(px, py, 6.5, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
            ctx.strokeStyle = $"rgba(200,242,128,{S(0.9 - 0.6 * ease)})"; ctx.lineWidth = 2;
            ctx.beginPath(); ctx.arc(px, py, 10 + 4 * ease, 0, Math.PI * 2); ctx.stroke();
            ctx.fillStyle = "rgba(24,40,12,0.85)";
            ctx.beginPath(); ctx.arc(sx, sy, 3.5, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
        }

        /// <summary>Pokaz gestu na płycie (nad księgą): przeciąganie albo kółko myszy.</summary>
        void rysujGest(IPlotno ctx, double h, string gest, double teraz)
        {
            var p = gra.plate;
            var telefon = p.waski || p.niski;
            var szerTabliczki = telefon ? 0 : Math.Max(340, Math.Min(420, p.w * 0.28)) + 16;
            double cx = p.x + (p.w - szerTabliczki) / 2, cy = h - Plyta.pasDolu(h) - 70;
            var t = (teraz - odKroku) * 0.0014;
            ctx.save();
            ctx.fillStyle = "rgba(24,16,8,0.55)";
            ctx.beginPath(); ctx.roundRect(cx - 120, cy - 40, 240, 86, 14); ctx.fill();
            ctx.strokeStyle = "rgba(240,252,214,0.95)"; ctx.fillStyle = "rgba(240,252,214,0.95)"; ctx.lineWidth = 1.8;
            ctx.font = pismo(13.5, true);
            ctx.textAlign = "center";
            if (gest == "przeciagnij")
            {
                var f = (t % 2) / 2;
                var x = cx - 70 + JsMath.Sin(f * Math.PI) * 140;
                ctx.globalAlpha = 0.4;
                ctx.beginPath(); ctx.moveTo(cx - 70, cy - 4); ctx.lineTo(x, cy - 4); ctx.stroke();
                ctx.globalAlpha = 1;
                myszka(ctx, x, cy - 4, true);
                ctx.fillText(telefon ? "przeciągnij palcem" : "prawy przycisk — przeciągnij", cx, cy + 36);
            }
            else
            {
                myszka(ctx, cx - 40, cy - 2, false, JsMath.Sin(t * 3));
                var k = JsMath.Sin(t * 3);
                var r = 11 + 8 * (0.5 + 0.5 * k);
                ctx.beginPath(); ctx.arc(cx + 42, cy - 2, r, 0, Math.PI * 2); ctx.stroke();
                ctx.font = pismo(15, false, 700);
                ctx.fillText(k > 0 ? "−" : "+", cx + 42, cy + 3);
                ctx.font = pismo(13.5, true);
                ctx.fillText(telefon ? "dwa palce — rozsuń i zsuń" : "kółko myszy", cx, cy + 36);
            }
            ctx.restore();
        }

        /// <summary>Mała myszka: z wciśniętym prawym przyciskiem albo z kręcącym się kółkiem.</summary>
        static void myszka(IPlotno ctx, double mx, double my, bool prawy, double kolko = 0)
        {
            ctx.save();
            ctx.lineWidth = 1.6;
            ctx.fillStyle = "rgba(240,252,214,0.12)";
            ctx.beginPath(); ctx.roundRect(mx - 12, my - 20, 24, 38, 12); ctx.fill(); ctx.stroke();
            ctx.beginPath(); ctx.moveTo(mx, my - 20); ctx.lineTo(mx, my - 6); ctx.moveTo(mx - 12, my - 6); ctx.lineTo(mx + 12, my - 6); ctx.stroke();
            if (prawy)
            {
                ctx.fillStyle = "rgba(200,242,128,0.85)";
                ctx.beginPath(); ctx.moveTo(mx, my - 20); ctx.arcTo(mx + 12, my - 20, mx + 12, my - 8, 12); ctx.lineTo(mx + 12, my - 6); ctx.lineTo(mx, my - 6); ctx.closePath(); ctx.fill();
            }
            else
            {
                ctx.fillStyle = "rgba(200,242,128,0.95)";
                ctx.beginPath(); ctx.roundRect(mx - 2, my - 17 + kolko * 2.5, 4, 8, 2); ctx.fill();
            }
            ctx.restore();
        }

        // ================================================================== karta powitalna i końcowa

        /// <summary>Pas łąki na karcie: trawa, płot i owce (dekoracja).</summary>
        static void pasLaki(IPlotno ctx, double x, double y, double w, double teraz)
        {
            ctx.save();
            ctx.strokeStyle = "rgba(96,140,58,0.7)"; ctx.lineWidth = 1.4;
            ctx.beginPath(); ctx.moveTo(x, y + 26);
            for (var xx = x; xx <= x + w; xx += 6) ctx.lineTo(xx, y + 26 + Math.Sin(xx * 0.3) * 0.8);
            ctx.stroke();
            ctx.strokeStyle = "rgba(122,86,50,0.6)"; ctx.lineWidth = 1.6;
            double fx0 = x + w * 0.08, fx1 = x + w * 0.92;
            foreach (var yr in new[] { y + 12.0, y + 19.0 }) { ctx.beginPath(); ctx.moveTo(fx0, yr); ctx.lineTo(fx1, yr); ctx.stroke(); }
            ctx.fillStyle = "#8b5e34";
            for (var px = fx0; px <= fx1 + 0.1; px += (fx1 - fx0) / 10)
            {
                ctx.beginPath();
                ctx.moveTo(px - 1.8, y + 26); ctx.lineTo(px - 1.8, y + 6); ctx.lineTo(px, y + 3.5); ctx.lineTo(px + 1.8, y + 6); ctx.lineTo(px + 1.8, y + 26);
                ctx.closePath(); ctx.fill();
            }
            var owce = new[] { (0.22, 1.0, 0.0, "pasie", 0.0), (0.47, -1.0, 2.0, "stoi", 1.3), (0.55, 1.0, 1.0, "pasie", 2.1), (0.78, -1.0, 3.0, "idzie", 0.7) };
            foreach (var (fxo, kier, war, stan, faza) in owce)
            {
                var jagnie = war == 3.0;
                RysZwierzeta.owca(ctx, x + w * fxo, y + 26.5, jagnie ? 13 : 17, new PozaOwcy
                {
                    kier = kier, skala = jagnie ? 0.8 : 1, faza = teraz * 0.008 + faza, wariant = jagnie ? 0 : war, stan = stan,
                    jagnie = jagnie, zuje = ((teraz * 0.003) + faza) % 1,
                });
            }
            ctx.restore();
        }

        /// <summary>Plakietki z tytułami lekcji (zrobione — z ptaszkiem). Zwraca wysokość.</summary>
        double plakietki(IPlotno ctx, bool rysuj, double x, double y, double w, double R, bool zPtaszkiem)
        {
            ctx.font = pismo(R * 0.8);
            var gap = 6.0;
            var hP = R * 1.6;
            var wiersze = new List<List<(string t, double w)>> { new List<(string, double)>() };
            double szer = 0;
            for (var i = 0; i < lekcje.Count; i++)
            {
                var t = $"{S(i + 1)} · {lekcje[i].tytul}";
                var tw = ctx.measureText(t).width + R * (zPtaszkiem ? 2.1 : 1.2);
                if (szer > 0 && szer + gap + tw > w) { wiersze.Add(new List<(string, double)>()); szer = 0; }
                wiersze[wiersze.Count - 1].Add((t, tw));
                szer += (szer > 0 ? gap : 0) + tw;
            }
            if (rysuj)
            {
                var yy = y;
                foreach (var wiersz in wiersze)
                {
                    var calosc = wiersz.Sum(q => q.w) + gap * (wiersz.Count - 1);
                    var xx = x + (w - calosc) / 2;
                    foreach (var (t, tw) in wiersz)
                    {
                        ctx.fillStyle = zPtaszkiem ? "rgba(95,143,62,0.16)" : "rgba(150,118,74,0.12)";
                        ctx.strokeStyle = zPtaszkiem ? "rgba(79,125,47,0.5)" : "rgba(150,118,74,0.45)"; ctx.lineWidth = 1;
                        ctx.beginPath(); ctx.roundRect(xx, yy, tw, hP, hP / 2); ctx.fill(); ctx.stroke();
                        if (zPtaszkiem) ptaszek(ctx, xx + R * 0.85, yy + hP / 2, R * 0.75, ZIELEN);
                        ctx.font = pismo(R * 0.8);
                        ctx.fillStyle = ATRAMENT_CICHY; ctx.textAlign = "left";
                        ctx.fillText(t, xx + R * (zPtaszkiem ? 1.5 : 0.6), yy + hP * 0.68);
                        xx += tw + gap;
                    }
                    yy += hP + gap;
                }
            }
            return wiersze.Count * (hP + gap) - gap;
        }

        void rysujWstep(IPlotno ctx, double w, double h, double teraz)
        {
            rysujKarteSrodka(ctx, w, h, teraz,
                "Nauka na łące",
                "Stary pasterz pokaże ci, jak prowadzić pielgrzymów.",
                new[]
                {
                    "To jeszcze nie krąg piekła, tylko spokojna łąka: obóz pielgrzymów, owce w zagrodzie, las dookoła, a pod trawą ziemia i skała. Lekcja po lekcji nauczysz się wszystkiego, czym rządzisz w grze.",
                    "Każdy krok odhacza się sam, gdy go zrobisz. Lekcję możesz pominąć albo wrócić do poprzedniej.",
                },
                false, "Zaczynamy →", "wróć do menu", out var g, out var m);
            poleZacznij = g; poleMenu = m;
        }

        void rysujFinal(IPlotno ctx, double w, double h, double teraz)
        {
            rysujKarteSrodka(ctx, w, h, teraz,
                "Nauka skończona",
                "Pielgrzymi są gotowi. Ty też.",
                new[]
                {
                    "Znasz już wszystko, co dziś jest w grze: kamerę, zaznaczanie i rozkazy, kopanie i budowę, księgę i jedzenie, owce i mięso, kapliczkę, cud i drogę wiernych, wilka, karty losu, pauzę i kronikę.",
                    "W kręgach wszystko działa tak samo — tylko stawka jest wyższa.",
                },
                true, "Zagraj naprawdę →", "wróć do menu", out var g, out var m);
            poleGraj = g; poleMenu = m;
        }

        /// <summary>Karta na środku płyty (powitanie albo koniec nauki): tytuł, pas łąki, akapity, plakietki lekcji, przyciski.</summary>
        void rysujKarteSrodka(IPlotno ctx, double w, double h, double teraz, string naglowek, string podtytul, string[] akapity,
            bool zPtaszkiem, string glowny, string boczny, out Obszar? poleGlowne, out Obszar? poleBoczne)
        {
            var p = gra.plate;
            var telefon = p.waski || p.niski;
            var dol = h - Plyta.pasDolu(h);
            ctx.fillStyle = "rgba(16,12,6,0.3)";
            ctx.fillRect(0, 0, w, h);
            double W = Math.Min(640, p.w - 24);
            double R = telefon ? 14 : 16;
            double pad = telefon ? 14 : 24;
            double wew = W - 2 * (RAMKA + pad);
            // pomiar
            double tresc(bool rysuj, double x0, double y0)
            {
                var yy = y0;
                ctx.textAlign = "center";
                ctx.font = tytul(R * 2.25);
                if (rysuj) { ctx.fillStyle = ATRAMENT; ctx.fillText(naglowek, x0 + wew / 2, yy + R * 2); }
                yy += R * 2.6;
                ctx.font = pismo(R * 1.02, true);
                if (rysuj) { ctx.fillStyle = ATRAMENT_CICHY; ctx.fillText(podtytul, x0 + wew / 2, yy + R); }
                yy += R * 1.6;
                if (rysuj) pasLaki(ctx, x0, yy, wew, teraz);
                yy += 36;
                ctx.font = pismo(R);
                foreach (var a in akapity)
                {
                    var linie = zawin(ctx, a, wew);
                    if (rysuj)
                    {
                        ctx.fillStyle = ATRAMENT; ctx.textAlign = "left";
                        for (var i = 0; i < linie.Count; i++) ctx.fillText(linie[i], x0, yy + R + i * R * 1.38);
                    }
                    yy += linie.Count * R * 1.38 + 8;
                }
                yy += 6;
                yy += plakietki(ctx, rysuj, x0, yy, wew, R, zPtaszkiem);
                yy += 18;
                return yy - y0 + R * 2.2;
            }
            var H = 2 * (RAMKA + pad) + tresc(false, 0, 0);
            double X = p.x + (p.w - W) / 2;
            var Y = Math.Max(p.y + 12, p.y + (dol - p.y - H) / 2);
            ramaTabliczki(ctx, X, Y, W, H, false);
            double xw = X + RAMKA + pad, yw = Y + RAMKA + pad;
            var hTresci = tresc(true, xw, yw);
            var yb = yw + hTresci - R * 2.2;
            poleGlowne = przyciskTabliczki(ctx, glowny, xw + wew, yb, R, true, true);
            poleBoczne = odnosnik(ctx, boczny, xw, yb + R * 2.1 * 0.64, R, "left");
            if (!telefon)
            {
                ctx.font = pismo(R * 0.74, true);
                ctx.fillStyle = ATRAMENT_BLADY; ctx.textAlign = "center";
                ctx.fillText(faza == "wstep" ? "Enter — zaczynamy" : "Enter — nowa gra · Esc — menu", xw + wew / 2, yb + R * 2.1 * 0.64);
                ctx.textAlign = "left";
            }
        }
    }
}
