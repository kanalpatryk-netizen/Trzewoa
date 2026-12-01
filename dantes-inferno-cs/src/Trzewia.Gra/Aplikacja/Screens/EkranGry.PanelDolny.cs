// 2.12 (prośba użytkownika: „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej
// książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta
// mała ikonka książki, która może znowu cały ten panel przesunąć do góry”): dolny panel — księga, atlas, „Budowa”,
// „odwołaj rozkaz” i rząd okrągłych przycisków — chowa się w dół ekranu po kliknięciu zakładki z małą książką
// (Rysunek/Interfejs/ZakladkaKsiegi.cs) i wraca po drugim. Panel zjeżdża, a gdy zniknie, płyta wydłuża się do samego
// dołu ekranu (bez żadnego pasa pod nią — „na dole nie widać żadnego panelu nawet milimetra”, górna krawędź widoku
// stoi); przy wysuwaniu płyta najpierw wraca do swojej wysokości, a panel wjeżdża. Okrągły medalion z księgą jedzie
// razem z panelem i zostaje sam na dole, na płycie. W czasie jazdy panelu nie da się w nim nic kliknąć.
using System;
using System.Collections.Generic;
using Trzewia.Atlas;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyPomieszczenia;
using static Trzewia.Rdzen.SettingsStore;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranGry
    {
        /// <summary>Panel ma być schowany (cel — animacja może jeszcze trwać).</summary>
        bool panelSchowany;
        /// <summary>Kiedy (czas ekranu) zaczęła się ostatnia jazda panelu.</summary>
        double panelOd = -1e9;
        /// <summary>Ostatni czas ekranu z kroku albo rysunku — od niego liczy się jazda po kliknięciu.</summary>
        double terazEkranu;
        /// <summary>Pole zakładki z ostatniej klatki (null — nie rysowana, np. w przerywniku).</summary>
        Obszar? poleZakladki;
        /// <summary>Jak długo panel jedzie w dół albo w górę (ms).</summary>
        const double CZAS_PANELU = 420;

        /// <summary>Czy dolny panel jest schowany (albo właśnie się chowa) — dla testów i samouczka.</summary>
        public bool panelDolnySchowany => panelSchowany;

        /// <summary>Pole zakładki z małą książką (dla testów).</summary>
        public Obszar? zakladkaKsiegi => poleZakladki;

        /// <summary>Jak daleko zjechał panel: 0 — na miejscu, 1 — cały pod ekranem (z łagodnym ruszaniem i hamowaniem).</summary>
        double zjazdPanelu(double teraz)
        {
            var t = Math.Max(0, Math.Min(1, (teraz - panelOd) / CZAS_PANELU));
            var e = t * t * (3 - 2 * t);
            return panelSchowany ? e : 1 - e;
        }

        /// <summary>Panel stoi na miejscu i przyjmuje kliknięcia.</summary>
        bool panelNaMiejscu(double teraz) => !Przyciski.PanelSchowany && zjazdPanelu(teraz) <= 0;

        /// <summary>Klik w zakładkę: panel zjeżdża w dół albo wraca (płyta najpierw wraca do swojej wysokości).</summary>
        public void przelaczPanelDolny()
        {
            var teraz = terazEkranu;
            // w połowie jazdy — zawraca z tego miejsca, w którym jest
            var z = zjazdPanelu(teraz);
            panelSchowany = !panelSchowany;
            var t = panelSchowany ? z : 1 - z;   // ułamek drogi już przebytej w nowym kierunku
            panelOd = teraz - CZAS_PANELU * odwrotnoscWygladzenia(t);
            if (!panelSchowany && Przyciski.PanelSchowany) zmienPlytePanelu(false);
            // menu „Budowy” jedzie razem z panelem — zamyka się (wybrany szablon zostaje)
            if (panelSchowany) menuBudowy = false;
            nasluch?.Invoke(new ZdarzenieGry { typ = "panel", stoi = panelSchowany });
            dirty = true;
        }

        /// <summary>t, dla którego t²(3 − 2t) = y (bisekcja — jazda zawraca bez skoku).</summary>
        static double odwrotnoscWygladzenia(double y)
        {
            double a = 0, b = 1;
            for (int i = 0; i < 30; i++) { var m = (a + b) / 2; if (m * m * (3 - 2 * m) < y) a = m; else b = m; }
            return (a + b) / 2;
        }

        /// <summary>Co klatkę: panel zjechał do końca — płyta wydłuża się w dół.</summary>
        void krokPanelu(double teraz)
        {
            terazEkranu = teraz;
            if (panelSchowany && !Przyciski.PanelSchowany && zjazdPanelu(teraz) >= 1) zmienPlytePanelu(true);
        }

        /// <summary>Płyta z panelem albo bez — górna krawędź widoku zostaje w miejscu, przybywa (ubywa) świata u dołu.</summary>
        void zmienPlytePanelu(bool schowany)
        {
            Przyciski.PanelSchowany = schowany;
            if (szerEkranu <= 0) return;
            var bylo = cam.vh;
            rozmiar(szerEkranu, wysEkranu);
            var d = (cam.vh - bylo) / 2 / cam.zoom;
            cam.y += d; camTarget.y += d;
            cam.clamp(sim.world.w, sim.world.h);
        }

        /// <summary>
        /// Dolny panel (księga, Budowa, przyciski) — zjechany o tyle, ile każe animacja; w czasie jazdy bez pól do klikania.
        /// Zakładka z małą książką — nad środkiem księgi, na dolnej krawędzi płyty; jedzie z panelem na dół ekranu.
        /// </summary>
        void rysujPanelDolny(IPlotno ctx, double h, double teraz)
        {
            terazEkranu = teraz;
            var zjazd = zjazdPanelu(teraz);
            var naMiejscu = zjazd <= 0 && !Przyciski.PanelSchowany;
            if (!Przyciski.PanelSchowany)
            {
                var dy = zjazd * (h - (plate.y + plate.h));
                var kursor = naMiejscu ? ui.pointer : (-1e9, -1e9);
                ctx.save();
                if (dy != 0) ctx.translate(0, dy);
                var ksiega = Ksiega.rysujKsiege(ctx, sim, plate, h, zaznaczeni, kursor, teraz, urobki);
                var cena = Pomieszczenia.cenaLiny(sim);
                var budowa = Budowa.rysujBudowe(ctx, plate, h, new StanBudowy
                {
                    kursor = kursor, czas = teraz, menu = menuBudowy && naMiejscu, szablon = szablon,
                    maRozkaz = zaznaczeniZywi().Exists(c => c.polecenie != null),
                    liny = (Pomieszczenia.darmoweLiny(sim), cena != 0 ? cena : POMIESZCZENIA.linaKrew),
                });
                var prz = Przyciski.rozmiescPrzyciski(plate, h, pauza, zapiski, legenda, tempoTeraz(), ustawienia.trybDeweloperski, Odkrycia.odkrycia.niezobaczone);
                rysujRzadPrzyciskow(ctx, prz, kursor, teraz);
                ctx.restore();
                polaKsiegi = naMiejscu ? ksiega : new List<PoleKsiegi>();
                polaBudowy = naMiejscu ? budowa : new List<PoleBudowy>();
                przyciski = naMiejscu ? prz : new List<Przycisk>();
            }
            else { polaKsiegi = new List<PoleKsiegi>(); polaBudowy = new List<PoleBudowy>(); przyciski = new List<Przycisk>(); }

            // w samouczku (gra na własnej górze, bez zapisu) panel zostaje — samouczek wskazuje pola księgi
            if (!zapisujAuto) { poleZakladki = null; return; }
            // zakładka: x — środek księgi (układ z płytą z panelem, żeby nie skakała), y — od krawędzi płyty z panelem
            // do dołu ekranu, tak jak panel
            var zPanelem = Plyta.computePlate(szerEkranu > 0 ? szerEkranu : plate.x + plate.w + plate.right, h, schowany: false);
            var k = Przyciski.ukladDolu(zPanelem, h).ksiega;
            // (przy schowanym panelu płyta sięga do samego dołu ekranu — medalion leży na niej, tuż nad dolną krawędzią)
            double cx = k.x + k.w / 2, yGora = zPanelem.y + zPanelem.h + 6, yDol = h - ZakladkaKsiegi.R - 10;
            var cy = yGora + (yDol - yGora) * (Przyciski.PanelSchowany ? 1 : zjazd);
            var nad = ZakladkaKsiegi.trafia(cx, cy, ui.pointer.x, ui.pointer.y);
            ZakladkaKsiegi.rysuj(ctx, cx, cy, panelSchowany, nad, teraz);
            poleZakladki = ZakladkaKsiegi.pole(cx, cy);
        }

        /// <summary>Kamienne panele pod przyciskami i same przyciski (atlas osobno, reszta w rzędzie z przegródkami).</summary>
        static void rysujRzadPrzyciskow(IPlotno ctx, List<Przycisk> prz, (double x, double y) kursor, double teraz)
        {
            foreach (var b in prz)
            {
                if (!b.osobno) continue;
                var pad = Math.Max(6, b.r * 0.3);
                Panele.panelKamien(ctx, b.x - b.r - pad, b.y - b.r - pad, (b.r + pad) * 2, (b.r + pad) * 2, b.r + pad);
            }
            var rzad = prz.FindAll(q => !q.osobno);
            if (rzad.Count > 0)
            {
                double x0 = double.PositiveInfinity, x1 = double.NegativeInfinity, y0 = double.PositiveInfinity, y1 = double.NegativeInfinity;
                foreach (var b in rzad) { x0 = Math.Min(x0, b.x - b.r); x1 = Math.Max(x1, b.x + b.r); y0 = Math.Min(y0, b.y - b.r); y1 = Math.Max(y1, b.y + b.r); }
                var pad = Math.Max(6, rzad[0].r * 0.35);
                Panele.panelKamien(ctx, x0 - pad, y0 - pad, x1 - x0 + pad * 2, y1 - y0 + pad * 2);
                var wneki = new List<(double x, double y, double r)>();
                foreach (var b in rzad) wneki.Add((b.x, b.y, b.r));
                Panele.przegrodki(ctx, wneki);
            }
            var pod = Przyciski.przyciskPod(prz, kursor.x, kursor.y);
            Przyciski.rysujPrzyciski(ctx, prz, pod?.akcja, teraz);
        }

        /// <summary>Klik w zakładkę z małą książką — przełącza panel (true, gdy trafiono).</summary>
        bool dotykZakladki(Wskaznik e)
        {
            if (e.button == 2 || poleZakladki is not { } p) return false;
            if (!ZakladkaKsiegi.trafia(p.x + p.w / 2, p.y + p.h / 2, e.clientX, e.clientY)) return false;
            przelaczPanelDolny();
            app.gesty.klik();
            return true;
        }
    }
}
