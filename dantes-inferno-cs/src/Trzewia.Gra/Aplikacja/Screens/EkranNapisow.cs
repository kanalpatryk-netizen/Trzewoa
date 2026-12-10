// Oprawa walki, etap 7b (docs/plan-oprawy-cerber.md; użytkownik 22.11, film 4:02): napisy końcowe. Po wygranej w Kręgu
// Trzecim (Cerber pada, scena jego śmierci) napisy płyną w górę jak w kinie — ostatnia linijka zostaje na środku, obraz
// gaśnie i jest kronika. Treść: NapisyKoncowe. Spacja / Esc / Enter / klik — od razu kronika. Przegrana idzie do kroniki
// bez napisów.
// 10.12 (prośba użytkownika: „napisy końcowe mają być czarne i z czcionką Arial pogrubioną… Sekcja muzyka ma mieć kolor
// czarno-biały i daj tam gdzieś logo tego Pillow Bleach, mają być mocno wyróżnieni”; docs/napisy-koncowe.md): czarne tło
// bez łuny, wszystko Arialem pogrubionym (Fonts.KROJ_ARIAL), białe nazwiska i szare nagłówki. Muzyka to biała plansza
// przez całą szerokość ekranu: po lewej logo zespołu na czarno z nazwą, po prawej nagłówek i nazwiska — większe niż
// w reszcie napisów; gdy plansza mija środek ekranu, przewijanie zwalnia (stoi tam ok. 2,6 s dłużej).
using System;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using R = Trzewia.Aplikacja.NapisyKoncowe.Rodzaj;
using JS = Trzewia.Js.Js;

namespace Trzewia.Aplikacja
{
    public sealed class EkranNapisow : Ekran
    {
        public override string nazwa => "napisy";

        /// <summary>Przewijanie: tyle wysokości ekranu na sekundę.</summary>
        const double PREDKOSC = 0.075;
        /// <summary>Ostatnia linijka stoi na środku tyle ms, potem obraz gaśnie przez tyle ms.</summary>
        const double STOI_MS = 2600, GASNIE_MS = 900;
        /// <summary>
        /// Plansza muzyki na środku ekranu: przewijanie zwalnia płynnie do tej części prędkości i wraca; całe zwolnienie
        /// trwa tyle sekund, a plansza zostaje na ekranie dłużej o połowę z tego razy głębokość zwolnienia (ok. 2,6 s).
        /// </summary>
        public const double ZWOLNIJ_DO = 0.12, ZWOLNIENIE_S = 6;

        // barwy: czarne tło, białe nazwiska, szare nagłówki; plansza muzyki odwrotnie — czarne na białym
        const string TLO = "rgb(0,0,0)", BIEL = "rgb(240,240,240)", SZAROSC = "rgb(150,150,150)";
        const string PLANSZA = "rgb(244,244,244)", CZERN = "rgb(8,8,8)";

        // plansza muzyki (w „r”): margines u góry i u dołu, wysokość logo, przerwa pod logo, nazwa zespołu, nagłówek,
        // od nagłówka do pierwszego nazwiska, nazwisko i krok między nazwiskami, przerwa między kolumnami
        const double P_MARGINES = 2.4, P_LOGO = 8.6, P_POD_LOGO = 0.9, P_PODPIS = 0.95, P_NAGLOWEK = 1.0,
            P_DO_NAZWISK = 2.3, P_NAZWISKO = 1.75, P_KROK = 2.35, P_PRZERWA = 3.0;
        /// <summary>Rozstrzelenie nagłówków (odstęp między literami w ułamkach wielkości litery).</summary>
        const double ROZSTRZEL = 0.35;

        Sim? sim;
        double od = -1, koniecMs;
        bool poszlo;
        IObraz? logo;
        readonly IKontekst app;

        public EkranNapisow(IKontekst app) { this.app = app; }

        /// <summary>Czy po tej partii są napisy: wygrana w Kręgu Trzecim (ze zmianami Kręgu — bez nich Krąg jest jak w TS).</summary>
        public static bool PoPartii(Sim? sim) => sim != null && ZmianyKregu.Aktywne && (sim.ending ?? "").StartsWith("uwolnienie");

        public override void wejdz(object? dane)
        {
            sim = dane as Sim;
            od = -1; koniecMs = 0; poszlo = false;
            logo ??= Plotno.Wczytaj(NapisyKoncowe.LOGO_ZESPOLU);
            app.muzyka.ustawScene("koniec");
            app.muzyka.ustawNapiecie(0.2);
        }

        public override void krok(double dt, double teraz)
        {
            // zegar od pierwszej klatki ekranu (nie od zegara komputera — w nagraniu bez okna czas płynie inaczej)
            if (od < 0) od = teraz;
            if (koniecMs > 0 && teraz - od >= koniecMs) dalej();
        }

        void dalej()
        {
            if (poszlo) return;
            poszlo = true;
            app.idz("kronika", sim);
        }

        public override void dotyk(Wskaznik e, Faza faza) { if (faza == Faza.dol) dalej(); }

        public override void klawisz(Akcja? akcja, Klawisz e)
        {
            if (akcja == Akcja.menu || akcja == Akcja.pauza || e?.key == "Enter" || e?.key == " " || e?.key == "Escape") dalej();
        }

        /// <summary>Wielkość litery i odstęp do następnej linijki (w „r” — jednostce z wysokości ekranu); plansza muzyki ma
        /// własną wysokość (Plansza).</summary>
        static (double litera, double odstep) miara(R rodzaj) => rodzaj switch
        {
            R.Tytul => (3.0, 3.6),
            R.Podtytul => (1.35, 3.2),
            R.Dzial => (0.9, 1.7),
            R.Linijka or R.Rola => (1.25, 1.9),
            R.Ostatnia => (1.9, 0),
            _ => (0, 2.0),
        };

        /// <summary>Arial pogrubiony tej wielkości (tam, gdzie Ariala nie ma — Liberation Sans, te same miary).</summary>
        static string Arial(double px) => $"bold {JS.S(px)}px {Fonts.KROJ_ARIAL}";

        static double Do01(double v) => Math.Max(0, Math.Min(1, v));

        /// <summary>
        /// Napis rozstrzelony: odstęp między literami = rozstaw × wielkość litery (px). x — środek (srodek) albo lewy brzeg.
        /// Zwraca szerokość; rysuj = false — tylko mierzy. Krój ustawia wołający.
        /// </summary>
        static double Rozstrzel(IPlotno ctx, string napis, double x, double y, double px, double rozstaw, bool srodek, bool rysuj = true)
        {
            var odst = px * rozstaw;
            double szer = 0;
            foreach (var ch in napis) szer += ctx.measureText(ch.ToString()).width + odst;
            if (napis.Length > 0) szer -= odst;
            if (!rysuj) return szer;
            ctx.textAlign = "left";
            var cx = srodek ? x - szer / 2 : x;
            foreach (var ch in napis)
            {
                var z = ch.ToString();
                ctx.fillText(z, cx, y);
                cx += ctx.measureText(z).width + odst;
            }
            return szer;
        }

        /// <summary>Wymiary planszy muzyki (px): zmniejszenie k (gdy ekran za wąski), wysokość, logo i obie kolumny.</summary>
        readonly struct UkladPlanszy
        {
            public readonly double k, wys, logoW, logoH, lewa, prawa, wysLewej, wysPrawej;
            public UkladPlanszy(double k, double wys, double logoW, double logoH, double lewa, double prawa, double wysLewej, double wysPrawej)
            {
                this.k = k; this.wys = wys; this.logoW = logoW; this.logoH = logoH;
                this.lewa = lewa; this.prawa = prawa; this.wysLewej = wysLewej; this.wysPrawej = wysPrawej;
            }
        }

        bool MaLogo => logo != null && logo.complete && logo.width > 0 && logo.height > 0;

        UkladPlanszy Plansza(IPlotno ctx, double r, double w, string dzial)
        {
            double Szer(double litera, string napis, double rozstaw)
            {
                ctx.font = Arial(litera * r);
                return rozstaw > 0 ? Rozstrzel(ctx, napis, 0, 0, litera * r, rozstaw, true, false) : ctx.measureText(napis).width;
            }
            // szerokości przy pełnej wielkości; za szerokie (wąski ekran) — wszystko mniejsze o k
            var logoH1 = MaLogo ? P_LOGO * r : 0;
            var logoW1 = MaLogo ? logoH1 * logo!.width / logo.height : 0;
            var lewa1 = Math.Max(logoW1, Szer(P_PODPIS, NapisyKoncowe.ZESPOL.ToUpperInvariant(), ROZSTRZEL));
            var prawa1 = Math.Max(Szer(P_NAGLOWEK, dzial.ToUpperInvariant(), ROZSTRZEL), NapisyKoncowe.MUZYCY.Max(m => Szer(P_NAZWISKO, m, 0)));
            var k = Math.Min(1, w * 0.9 / (lewa1 + P_PRZERWA * r + prawa1));
            var rk = r * k;
            var wysLewej = ((MaLogo ? P_LOGO + P_POD_LOGO : 0) + P_PODPIS) * rk;
            var wysPrawej = (P_NAGLOWEK / 2 + P_DO_NAZWISK + (NapisyKoncowe.MUZYCY.Length - 1) * P_KROK + P_NAZWISKO / 2) * rk;
            var wys = Math.Max(wysLewej, wysPrawej) + 2 * P_MARGINES * rk;
            return new UkladPlanszy(k, wys, logoW1 * k, logoH1 * k, lewa1 * k, prawa1 * k, wysLewej, wysPrawej);
        }

        /// <summary>Biała plansza muzyki przez całą szerokość ekranu, od yGora: logo na czarno z nazwą zespołu, kreska, nazwiska.</summary>
        void RysujPlansze(IPlotno ctx, double w, double yGora, double r, UkladPlanszy pl, string dzial)
        {
            ctx.globalAlpha = 1;
            ctx.fillStyle = PLANSZA; ctx.fillRect(0, yGora, w, pl.wys);
            var rk = r * pl.k;
            var yc = yGora + pl.wys / 2;
            var przerwa = P_PRZERWA * rk;
            var x0 = w / 2 - (pl.lewa + przerwa + pl.prawa) / 2;
            ctx.fillStyle = CZERN;
            // lewa kolumna: logo zespołu (białe kreski → czarne) i pod nim nazwa
            var gora = yc - pl.wysLewej / 2;
            var xL = x0 + pl.lewa / 2;
            if (pl.logoW > 0)
            {
                ctx.filter = "brightness(0)";
                ctx.drawImage(logo!, xL - pl.logoW / 2, gora, pl.logoW, pl.logoH);
                ctx.filter = "none";
                gora += pl.logoH + P_POD_LOGO * rk;
            }
            ctx.font = Arial(P_PODPIS * rk);
            Rozstrzel(ctx, NapisyKoncowe.ZESPOL.ToUpperInvariant(), xL, gora + P_PODPIS * rk / 2, P_PODPIS * rk, ROZSTRZEL, true);
            // kreska między kolumnami
            var gp = yc - pl.wysPrawej / 2;
            var gr = Math.Max(2, rk * 0.12);
            ctx.fillRect(x0 + pl.lewa + przerwa / 2 - gr / 2, gp, gr, pl.wysPrawej);
            // prawa kolumna: nagłówek i nazwiska
            var xP = x0 + pl.lewa + przerwa;
            var yN = gp + P_NAGLOWEK * rk / 2;
            ctx.font = Arial(P_NAGLOWEK * rk);
            Rozstrzel(ctx, dzial.ToUpperInvariant(), xP, yN, P_NAGLOWEK * rk, ROZSTRZEL, false);
            ctx.font = Arial(P_NAZWISKO * rk);
            ctx.textAlign = "left";
            for (int i = 0; i < NapisyKoncowe.MUZYCY.Length; i++)
                ctx.fillText(NapisyKoncowe.MUZYCY[i], xP, yN + (P_DO_NAZWISK + i * P_KROK) * rk);
        }

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            if (od < 0) od = teraz;
            var t = (teraz - od) / 1000.0;
            var r = Math.Max(13, Math.Min(34, h / 38));
            ctx.save();
            ctx.fillStyle = TLO; ctx.fillRect(0, 0, w, h);
            ctx.textBaseline = "middle";

            // układ: położenie każdej linijki od pierwszej (plansza muzyki — jej górny brzeg); ostatnia staje na środku
            var tekst = NapisyKoncowe.TEKST;
            var poz = new double[tekst.Length];
            double y0 = 0, doOstatniej = -1, doPlanszy = -1;
            int iPlanszy = -1;
            UkladPlanszy pl = default;
            for (int i = 0; i < tekst.Length; i++)
            {
                poz[i] = y0;
                var rodzaj = tekst[i].rodzaj;
                if (rodzaj == R.Ostatnia && doOstatniej < 0) doOstatniej = y0;
                if (rodzaj == R.Muzyka && iPlanszy < 0)
                {
                    pl = Plansza(ctx, r, w, tekst[i].tekst);
                    doPlanszy = y0; iPlanszy = i;
                    y0 += pl.wys + 1.2 * r;
                }
                else y0 += miara(rodzaj).odstep * r;
            }
            if (doOstatniej < 0) doOstatniej = y0;

            // przewijanie: stała prędkość, a przy planszy muzyki płynne zwolnienie — najwolniej, gdy jej środek mija
            // środek ekranu (prędkość v·(1 − a·(1 − cos)/2) w oknie ZWOLNIENIE_S; droga to całka z niej)
            var v = PREDKOSC * h;
            var start = h * 1.05;                                   // pierwsza linijka startuje tuż pod ekranem
            var sKoniec = start + doOstatniej - h / 2;              // aż ostatnia stanie na środku
            double a = 0, t1 = 0;
            const double D = ZWOLNIENIE_S;
            if (iPlanszy >= 0)
            {
                a = 1 - ZWOLNIJ_DO;
                var sPlanszy = start + doPlanszy + pl.wys / 2 - h / 2;
                t1 = sPlanszy / v - D / 2 + a * D / 4;
            }
            double Droga(double czas)
            {
                if (a <= 0 || czas <= t1) return v * czas;
                var u = Math.Min(czas - t1, D);
                return v * (czas - a / 2 * (u - D / (2 * Math.PI) * Math.Sin(2 * Math.PI * u / D)));
            }
            // kiedy ostatnia linijka staje na środku (droga rośnie zawsze — szukanie połowieniem)
            double lo = 0, hi = sKoniec / v + a * D / 2 + 1;
            for (int i = 0; i < 60; i++) { var m = (lo + hi) / 2; if (Droga(m) < sKoniec) lo = m; else hi = m; }
            var drogaS = hi;
            koniecMs = drogaS * 1000 + STOI_MS + GASNIE_MS;
            var s = t >= drogaS ? sKoniec : Math.Min(sKoniec, Droga(t));

            for (int i = 0; i < tekst.Length; i++)
            {
                var wp = tekst[i];
                var y = start + poz[i] - s;
                if (wp.rodzaj == R.Muzyka)
                {
                    if (i == iPlanszy && y < h && y + pl.wys > 0) RysujPlansze(ctx, w, y, r, pl, wp.tekst);
                    continue;
                }
                if (wp.tekst.Length == 0 || y < -r * 4 || y > h + r * 4) continue;
                // brzegi ekranu: linijki wchodzą i schodzą z ciemności
                var al = Do01(Math.Min(y / (h * 0.16), (h - y) / (h * 0.16)));
                if (wp.rodzaj == R.Ostatnia) al = Math.Max(al, Do01((t - drogaS + 1.2) / 1.2));
                if (al <= 0) continue;
                ctx.globalAlpha = al;
                var px = r * miara(wp.rodzaj).litera;
                ctx.font = Arial(px);
                switch (wp.rodzaj)
                {
                    case R.Tytul:
                        ctx.fillStyle = BIEL;
                        Rozstrzel(ctx, wp.tekst, w / 2, y, px, 0.22, true);
                        break;
                    case R.Dzial:
                        // nagłówki działów: wersaliki, rozstrzelone
                        ctx.fillStyle = SZAROSC;
                        Rozstrzel(ctx, wp.tekst.ToUpperInvariant(), w / 2, y, px, ROZSTRZEL, true);
                        break;
                    case R.Podtytul:
                        ctx.fillStyle = SZAROSC; ctx.textAlign = "center";
                        ctx.fillText(wp.tekst, w / 2, y);
                        break;
                    case R.Rola:
                        // rola po lewej (szara), osoba po prawej (biała)
                        ctx.fillStyle = SZAROSC; ctx.textAlign = "right";
                        ctx.fillText(wp.tekst, w / 2 - r * 0.7, y);
                        ctx.fillStyle = BIEL; ctx.textAlign = "left";
                        ctx.fillText(wp.osoba, w / 2 + r * 0.7, y);
                        break;
                    default:
                        ctx.fillStyle = BIEL; ctx.textAlign = "center";
                        ctx.fillText(wp.tekst, w / 2, y);
                        break;
                }
            }
            ctx.globalAlpha = 1;
            // koniec: obraz gaśnie, potem kronika
            var gasnie = (t * 1000 - (drogaS * 1000 + STOI_MS)) / GASNIE_MS;
            if (gasnie > 0) { ctx.fillStyle = Barwa.Rgba(0, 0, 0, Math.Min(1, gasnie)); ctx.fillRect(0, 0, w, h); }
            ctx.font = Arial(r * 0.62); ctx.fillStyle = "rgba(150,150,150,0.55)"; ctx.textAlign = "right"; ctx.textBaseline = "bottom";
            ctx.fillText("Esc — pomiń", w - r, h - r * 0.6);
            ctx.restore();
        }
    }
}
