// Oprawa walki, etap 7b (docs/plan-oprawy-cerber.md; użytkownik 22.11, film 4:02): napisy końcowe. Po wygranej w Kręgu
// Trzecim (Cerber pada, scena jego śmierci) napisy płyną w górę jak w kinie — ostatnia linijka zostaje na środku, obraz
// gaśnie i jest kronika. Treść: NapisyKoncowe. Spacja / Esc / Enter / klik — od razu kronika. Przegrana idzie do kroniki
// bez napisów.
// 10.12 (prośba użytkownika: „napisy końcowe mają być czarne i z czcionką Arial pogrubioną… Sekcja muzyka ma mieć kolor
// czarno-biały i daj tam gdzieś logo tego Pillow Bleach, mają być mocno wyróżnieni”; docs/napisy-koncowe.md): czarne tło
// bez łuny, wszystko Arialem pogrubionym (Fonts.KROJ_ARIAL), białe nazwiska i szare nagłówki. Gdy sekcja muzyki mija
// środek ekranu, przewijanie zwalnia (stoi tam ok. 2,6 s dłużej).
// Ten sam dzień, poprawka (użytkownik: „te białe tło dla Pillow Bleach jest strasznie brzydkie, wygląda jakby było
// zrobione przez przypadek, jak błąd; mają być małe akcenty białe, np. jakieś kółko, plama albo coś, a nie cały
// prostokąt na całą szerokość”): sekcja muzyki jest na czarnym tle jak reszta. Jedyny biały akcent to plama wybielacza
// (jak na nazwie zespołu): nieregularna, z miękkim brzegiem i kilkoma kroplami wokół, a w niej logo na czarno. Obok
// nagłówek i nazwiska — białe, większe niż w reszcie napisów.
// Ten sam dzień, nowe sekcje (docs/napisy-koncowe.md): obrazki z menu (logo Dollum na początku, podpis Brycha pod
// Inicjatorem) w swoich barwach, małe dopiski, drobne spisy (narzędzia, kroje) i wers Dantego przed „Koniec”.
// 17.12 (prośba użytkownika: po ofierze z łbów „wchodzimy wtedy do kręgu 4, który jeszcze nie istnieje”): po napisach,
// zanim przyjdzie kronika, jest karta „Krąg Czwarty — wkrótce” — szczelina z żarem na czerni (RysujKarte). „Koniec”
// zostaje ostatnią linijką napisów (docs/napisy-koncowe.md). Pominięcie w czasie napisów skacze do karty, a na karcie
// — do kroniki.
using System;
using System.Collections.Generic;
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
        /// Sekcja muzyki na środku ekranu: przewijanie zwalnia płynnie do tej części prędkości i wraca; całe zwolnienie
        /// trwa tyle sekund, a sekcja zostaje na ekranie dłużej o połowę z tego razy głębokość zwolnienia (ok. 2,6 s).
        /// </summary>
        public const double ZWOLNIJ_DO = 0.12, ZWOLNIENIE_S = 6;

        // barwy: czarne tło, białe nazwiska, szare nagłówki; w sekcji muzyki biała plama z czarnym logo
        const string TLO = "rgb(0,0,0)", BIEL = "rgb(240,240,240)", SZAROSC = "rgb(150,150,150)";
        const string PLAMA = "rgb(242,242,240)";

        // sekcja muzyki (w „r”): margines u góry i u dołu, wysokość logo, promień plamy (ułamek wysokości logo), od dołu
        // plamy do nazwy zespołu, nazwa zespołu, nagłówek, od nagłówka do pierwszego nazwiska, nazwisko i krok między
        // nazwiskami, przerwa między kolumnami
        const double P_MARGINES = 1.0, P_LOGO = 6.3, P_PLAMA = 0.74, P_POD_PLAMA = 1.3, P_PODPIS = 0.95, P_NAGLOWEK = 1.0,
            P_DO_NAZWISK = 2.3, P_NAZWISKO = 1.75, P_KROK = 2.35, P_PRZERWA = 3.2;

        /// <summary>
        /// Krople wokół plamy wybielacza: kąt (rad, 0 — w prawo, ujemny — w górę), odległość środka i promień kropli
        /// (w promieniach plamy), wydłużenie wzdłuż kierunku bryzgu. Dwa bryzgi — w prawo-górę i w lewo — z coraz
        /// mniejszych kropli, z dala od nazwy zespołu pod plamą.
        /// </summary>
        static readonly (double kat, double odl, double r, double dl)[] KROPLE =
        {
            (-0.60, 1.21, 0.075, 1.6), (-0.52, 1.39, 0.045, 1.3), (-0.66, 1.53, 0.026, 1.0), (0.10, 1.17, 0.042, 1.2),
            (3.36, 1.16, 0.062, 1.5), (3.44, 1.33, 0.032, 1.0),
        };

        /// <summary>Wypustki brzegu plamy (kąt, wysokość w promieniach, szerokość w radianach) — w stronę kropli.</summary>
        static readonly (double kat, double wys, double szer)[] WYPUSTKI = { (-0.55, 0.11, 0.17), (3.36, 0.085, 0.15), (0.14, 0.05, 0.12) };
        /// <summary>Rozstrzelenie nagłówków (odstęp między literami w ułamkach wielkości litery).</summary>
        const double ROZSTRZEL = 0.35;

        /// <summary>Karta „Krąg Czwarty — wkrótce” po napisach: ile trwa, jak długo wchodzi i jak długo gaśnie (ms).</summary>
        public const double KARTA_MS = 5200, KARTA_WEJSCIE_MS = 1100, KARTA_GASNIE_MS = 800;

        Sim? sim;
        double od = -1, koniecMs, kartaOd = -1, zegar;
        bool poszlo;
        IObraz? logo;
        /// <summary>Obrazki z linijek Rodzaj.Obraz (plik → obrazek), wczytane przy wejściu.</summary>
        readonly Dictionary<string, IObraz> obrazki = new Dictionary<string, IObraz>();
        readonly IKontekst app;

        public EkranNapisow(IKontekst app) { this.app = app; }

        /// <summary>Czy po tej partii są napisy: wygrana w Kręgu Trzecim (ze zmianami Kręgu — bez nich Krąg jest jak w TS).</summary>
        public static bool PoPartii(Sim? sim) => sim != null && (sim.ending ?? "").StartsWith("uwolnienie");

        public override void wejdz(object? dane)
        {
            sim = dane as Sim;
            od = -1; koniecMs = 0; poszlo = false; kartaOd = -1;
            logo ??= Plotno.Wczytaj(NapisyKoncowe.LOGO_ZESPOLU);
            foreach (var wp in NapisyKoncowe.TEKST)
                if (wp.rodzaj == R.Obraz && !obrazki.ContainsKey(wp.tekst)) obrazki[wp.tekst] = Plotno.Wczytaj(wp.tekst);
            app.muzyka.ustawScene("koniec");
            app.muzyka.ustawNapiecie(0.2);
        }

        public override void krok(double dt, double teraz)
        {
            // zegar od pierwszej klatki ekranu (nie od zegara komputera — w nagraniu bez okna czas płynie inaczej)
            if (od < 0) od = teraz;
            zegar = teraz;
            if (kartaOd < 0 && koniecMs > 0 && teraz - od >= koniecMs) kartaOd = teraz;
            if (kartaOd >= 0 && teraz - kartaOd >= KARTA_MS) dalej();
        }

        /// <summary>Pominięcie: w czasie napisów — od razu karta, na karcie (po chwili, żeby nie przeskoczyć jej wtórnym klikiem) — kronika.</summary>
        void pomin()
        {
            if (kartaOd < 0) { kartaOd = zegar; return; }
            if (zegar - kartaOd >= 400) dalej();
        }

        void dalej()
        {
            if (poszlo) return;
            poszlo = true;
            app.idz("kronika", sim);
        }

        public override void dotyk(Wskaznik e, Faza faza) { if (faza == Faza.dol) pomin(); }

        public override void klawisz(Akcja? akcja, Klawisz e)
        {
            if (akcja == Akcja.menu || akcja == Akcja.pauza || e?.key == "Enter" || e?.key == " " || e?.key == "Escape") pomin();
        }

        /// <summary>Wielkość litery i odstęp do następnej linijki (w „r” — jednostce z wysokości ekranu); sekcja muzyki ma
        /// własną wysokość (Plansza).</summary>
        static (double litera, double odstep) miara(R rodzaj) => rodzaj switch
        {
            R.Tytul => (3.0, 3.6),
            R.Podtytul => (1.35, 2.2),
            R.Dopisek => (0.9, 1.6),
            R.Dzial => (0.9, 1.7),
            R.Linijka or R.Rola => (1.25, 1.9),
            R.Drobna => (0.95, 1.6),
            R.Cytat => (1.5, 2.3),
            R.Ostatnia => (1.9, 0),
            _ => (0, 2.0),
        };

        /// <summary>Arial pogrubiony tej wielkości (tam, gdzie Ariala nie ma — Liberation Sans, te same miary).</summary>
        /// <summary>Odstęp od linijki do następnej (w „r”): obrazek — jego wysokość i trochę oddechu.</summary>
        static double Odstep(NapisyKoncowe.Wpis wp) => wp.rodzaj == R.Obraz ? wp.wys + 1.5 : miara(wp.rodzaj).odstep;

        /// <summary>Obrazek linijki, gdy już jest wczytany i ma wymiary.</summary>
        IObraz? Obrazek(string plik) => obrazki.TryGetValue(plik, out var o) && o.complete && o.width > 0 && o.height > 0 ? o : null;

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

        /// <summary>Wymiary sekcji muzyki (px): zmniejszenie k (gdy ekran za wąski), wysokość, logo, plama i obie kolumny.</summary>
        readonly struct UkladPlanszy
        {
            public readonly double k, wys, logoW, logoH, plama, lewa, prawa, wysLewej, wysPrawej;
            public UkladPlanszy(double k, double wys, double logoW, double logoH, double plama, double lewa, double prawa, double wysLewej, double wysPrawej)
            {
                this.k = k; this.wys = wys; this.logoW = logoW; this.logoH = logoH; this.plama = plama;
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
            var logoH1 = P_LOGO * r;
            var logoW1 = MaLogo ? logoH1 * logo!.width / logo.height : 0;
            var plama1 = P_PLAMA * logoH1;
            var lewa1 = Math.Max(plama1 * 2.3, Szer(P_PODPIS, NapisyKoncowe.ZESPOL.ToUpperInvariant(), ROZSTRZEL));
            var prawa1 = Math.Max(Szer(P_NAGLOWEK, dzial.ToUpperInvariant(), ROZSTRZEL), NapisyKoncowe.MUZYCY.Max(m => Szer(P_NAZWISKO, m, 0)));
            var k = Math.Min(1, w * 0.9 / (lewa1 + P_PRZERWA * r + prawa1));
            var rk = r * k;
            var plama = plama1 * k;
            // lewa kolumna: plama (z wypustkami ok. 1,1 promienia w górę), pod nią nazwa zespołu
            var wysLewej = plama * 2.1 + (P_POD_PLAMA + P_PODPIS / 2) * rk;
            var wysPrawej = (P_NAGLOWEK / 2 + P_DO_NAZWISK + (NapisyKoncowe.MUZYCY.Length - 1) * P_KROK + P_NAZWISKO / 2) * rk;
            var wys = Math.Max(wysLewej, wysPrawej) + 2 * P_MARGINES * rk;
            return new UkladPlanszy(k, wys, logoW1 * k, logoH1 * k, plama, lewa1 * k, prawa1 * k, wysLewej, wysPrawej);
        }

        /// <summary>Różnica kątów sprowadzona do (−π, π].</summary>
        static double RoznicaKata(double a)
        {
            while (a > Math.PI) a -= 2 * Math.PI;
            while (a <= -Math.PI) a += 2 * Math.PI;
            return a;
        }

        /// <summary>
        /// Obrys plamy wybielacza o środku (cx, cy) i promieniu R: koło zaburzone kilkoma falami i wypustkami (zawsze to
        /// samo — plama ma jeden kształt), poprowadzone gładko łukami przez środki boków.
        /// </summary>
        static void SciezkaPlamy(IPlotno ctx, double cx, double cy, double R)
        {
            const int N = 90;
            var px = new double[N];
            var py = new double[N];
            for (int i = 0; i < N; i++)
            {
                var th = 2 * Math.PI * i / N;
                var f = 1 + 0.05 * Math.Sin(2 * th + 0.7) + 0.04 * Math.Sin(3 * th + 2.1) + 0.028 * Math.Sin(5 * th + 4.0)
                          + 0.016 * Math.Sin(8 * th + 1.3) + 0.01 * Math.Sin(13 * th + 0.4);
                foreach (var (kat, wys, szer) in WYPUSTKI) { var d = RoznicaKata(th - kat) / szer; f += wys * Math.Exp(-d * d); }
                px[i] = cx + R * f * Math.Cos(th);
                py[i] = cy + R * f * 0.95 * Math.Sin(th);
            }
            ctx.beginPath();
            ctx.moveTo((px[N - 1] + px[0]) / 2, (py[N - 1] + py[0]) / 2);
            for (int i = 0; i < N; i++)
            {
                var j = (i + 1) % N;
                ctx.quadraticCurveTo(px[i], py[i], (px[i] + px[j]) / 2, (py[i] + py[j]) / 2);
            }
            ctx.closePath();
        }

        /// <summary>
        /// Sekcja muzyki od yGora, na czarnym tle: po lewej biała plama wybielacza z kroplami i czarnym logo zespołu, pod nią
        /// nazwa zespołu; po prawej nagłówek i nazwiska. Każda część wchodzi i schodzi z ciemności przy brzegach ekranu
        /// jak zwykłe linijki.
        /// </summary>
        void RysujPlansze(IPlotno ctx, double w, double h, double yGora, double r, UkladPlanszy pl, string dzial)
        {
            var rk = r * pl.k;
            var yc = yGora + pl.wys / 2;
            var przerwa = P_PRZERWA * rk;
            var x0 = w / 2 - (pl.lewa + przerwa + pl.prawa) / 2;
            // lewa kolumna: plama (środek nieco nad środkiem kolumny), logo w niej, nazwa zespołu pod nią
            var xL = x0 + pl.lewa / 2;
            var gora = yc - pl.wysLewej / 2;
            var R = pl.plama;
            var yPlamy = gora + R * 1.1;
            ctx.globalAlpha = Wejscie(yPlamy, h);
            if (ctx.globalAlpha > 0)
            {
                // miękki brzeg, jak wsiąknięty w czarny materiał; w środku jaśniej, ku brzegom odrobinę szarzej
                ctx.shadowColor = "rgba(255,255,255,0.22)";
                ctx.shadowBlur = R * 0.25;
                var g = ctx.createRadialGradient(xL - R * 0.2, yPlamy - R * 0.25, R * 0.1, xL, yPlamy, R * 1.15);
                g.addColorStop(0, "rgb(248,248,246)"); g.addColorStop(1, "rgb(222,222,218)");
                ctx.fillStyle = g;
                SciezkaPlamy(ctx, xL, yPlamy, R);
                ctx.fill();
                ctx.fillStyle = PLAMA;
                foreach (var (kat, odl, kr, dl) in KROPLE)
                {
                    ctx.beginPath();
                    ctx.ellipse(xL + Math.Cos(kat) * odl * R, yPlamy + Math.Sin(kat) * odl * R * 0.95, kr * R * dl, kr * R, kat, 0, 2 * Math.PI);
                    ctx.fill();
                }
                ctx.shadowBlur = 0; ctx.shadowColor = "transparent";
                if (pl.logoW > 0)
                {
                    ctx.filter = "brightness(0)";   // białe kreski logo → czarne
                    ctx.drawImage(logo!, xL - pl.logoW / 2, yPlamy - pl.logoH / 2, pl.logoW, pl.logoH);
                    ctx.filter = "none";
                }
            }
            var yPodpisu = yPlamy + R + P_POD_PLAMA * rk;
            ctx.globalAlpha = Wejscie(yPodpisu, h);
            ctx.fillStyle = BIEL;
            ctx.font = Arial(P_PODPIS * rk);
            Rozstrzel(ctx, NapisyKoncowe.ZESPOL.ToUpperInvariant(), xL, yPodpisu, P_PODPIS * rk, ROZSTRZEL, true);
            // prawa kolumna: nagłówek i nazwiska — białe, większe niż w reszcie napisów
            var xP = x0 + pl.lewa + przerwa;
            var yN = yc - pl.wysPrawej / 2 + P_NAGLOWEK * rk / 2;
            ctx.globalAlpha = Wejscie(yN, h);
            ctx.font = Arial(P_NAGLOWEK * rk);
            Rozstrzel(ctx, dzial.ToUpperInvariant(), xP, yN, P_NAGLOWEK * rk, ROZSTRZEL, false);
            ctx.font = Arial(P_NAZWISKO * rk);
            ctx.textAlign = "left";
            for (int i = 0; i < NapisyKoncowe.MUZYCY.Length; i++)
            {
                var y = yN + (P_DO_NAZWISK + i * P_KROK) * rk;
                ctx.globalAlpha = Wejscie(y, h);
                ctx.fillText(NapisyKoncowe.MUZYCY[i], xP, y);
            }
            ctx.globalAlpha = 1;
        }

        /// <summary>Linijka wchodzi z ciemności u dołu i schodzi w nią u góry (16% wysokości ekranu).</summary>
        static double Wejscie(double y, double h) => Do01(Math.Min(y / (h * 0.16), (h - y) / (h * 0.16)));

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            if (od < 0) od = teraz;
            zegar = teraz;
            var t = (teraz - od) / 1000.0;
            var r = Math.Max(13, Math.Min(34, h / 38));
            if (kartaOd >= 0) { RysujKarte(ctx, w, h, r, teraz - kartaOd); return; }
            ctx.save();
            ctx.fillStyle = TLO; ctx.fillRect(0, 0, w, h);
            ctx.textBaseline = "middle";

            // układ: położenie każdej linijki od pierwszej (sekcja muzyki — jej górny brzeg); ostatnia staje na środku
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
                else y0 += Odstep(tekst[i]) * r;
            }
            if (doOstatniej < 0) doOstatniej = y0;

            // przewijanie: stała prędkość, a przy sekcji muzyki płynne zwolnienie — najwolniej, gdy jej środek mija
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
                    if (i == iPlanszy && y < h && y + pl.wys > 0) RysujPlansze(ctx, w, h, y, r, pl, wp.tekst);
                    continue;
                }
                if (wp.rodzaj == R.Obraz)
                {
                    // obrazek od pół linijki nad swoim miejscem w dół, wyśrodkowany; wchodzi z ciemności jak linijki
                    var o = Obrazek(wp.tekst);
                    var oh = wp.wys * r;
                    var yg = y - r * 0.5;
                    if (o == null || yg > h || yg + oh < 0) continue;
                    var ow = oh * o.width / o.height;
                    ctx.globalAlpha = Wejscie(yg + oh / 2, h);
                    if (ctx.globalAlpha > 0) ctx.drawImage(o, w / 2 - ow / 2, yg, ow, oh);
                    continue;
                }
                if (wp.tekst.Length == 0 || y < -r * 4 || y > h + r * 4) continue;
                // brzegi ekranu: linijki wchodzą i schodzą z ciemności
                var al = Wejscie(y, h);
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
                    case R.Dopisek:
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

        /// <summary>
        /// Karta po napisach (`ms` od jej początku): na czerni szczelina z żarem — ziemia, która się zapadła — a nad nią
        /// „KRĄG TRZECI PRZEBYTY”, „KRĄG CZWARTY” i „— wkrótce —”. Wchodzi z ciemności i w nią gaśnie.
        /// </summary>
        public static void RysujKarte(IPlotno ctx, double w, double h, double r, double ms)
        {
            var k = Do01(ms / KARTA_WEJSCIE_MS) * Do01((KARTA_MS - ms) / KARTA_GASNIE_MS);
            k = k * k * (3 - 2 * k);
            ctx.save();
            ctx.fillStyle = TLO; ctx.fillRect(0, 0, w, h);
            // szczelina: poszarpana linia w poprzek dołu ekranu, z niej łuna w górę
            double ys = h * 0.72, sek = ms / 1000;
            ctx.globalAlpha = k;
            ctx.globalCompositeOperation = "lighter";
            var g = ctx.createRadialGradient(w / 2, ys, 0, w / 2, ys, w * 0.42);
            g.addColorStop(0, Barwa.Rgba(220, 70, 24, 0.34 + 0.05 * Math.Sin(sek * 2.3)));
            g.addColorStop(0.45, "rgba(120,24,8,0.12)"); g.addColorStop(1, "rgba(60,8,2,0)");
            ctx.fillStyle = g; ctx.fillRect(0, ys - w * 0.42, w, w * 0.84);
            ctx.beginPath();
            const int N = 28;
            for (int i = 0; i <= N; i++)
            {
                var f = (double)i / N;
                var x = w * (0.18 + 0.64 * f);
                var y = ys + Math.Sin(i * 2.7) * r * 0.35 + Math.Sin(i * 1.3 + 1) * r * 0.2;
                if (i == 0) ctx.moveTo(x, y); else ctx.lineTo(x, y);
            }
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            ctx.strokeStyle = "rgba(255,110,40,0.75)"; ctx.lineWidth = r * 0.32; ctx.stroke();
            ctx.strokeStyle = "rgba(255,214,150,0.85)"; ctx.lineWidth = r * 0.09; ctx.stroke();
            ctx.globalCompositeOperation = "source-over";
            // napisy
            ctx.textBaseline = "middle";
            ctx.font = Arial(r * 0.85); ctx.fillStyle = SZAROSC;
            Rozstrzel(ctx, "KRĄG TRZECI PRZEBYTY", w / 2, h * 0.34, r * 0.85, ROZSTRZEL, true);
            ctx.font = Arial(r * 2.6); ctx.fillStyle = BIEL;
            Rozstrzel(ctx, "KRĄG CZWARTY", w / 2, h * 0.46, r * 2.6, 0.18, true);
            ctx.font = Arial(r * 1.15); ctx.fillStyle = Barwa.Rgba(214, 104, 62, 1); ctx.textAlign = "center";
            ctx.fillText("— wkrótce —", w / 2, h * 0.56);
            ctx.globalAlpha = 1;
            ctx.font = Arial(r * 0.62); ctx.fillStyle = "rgba(150,150,150,0.55)"; ctx.textAlign = "right"; ctx.textBaseline = "bottom";
            ctx.fillText("Esc — dalej", w - r, h - r * 0.6);
            ctx.restore();
        }
    }
}
