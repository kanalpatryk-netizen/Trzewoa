// 2.12 — dolny panel. Prośby użytkownika po kolei:
// 1. „na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej książki, po jej kliknięciu
//    wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta mała ikonka książki, która
//    może znowu cały ten panel przesunąć do góry”;
// 2. „gdy panel jest zwinięty, to na dole nie widać żadnego panelu nawet milimetra, tylko na środku ikonka książki”
//    (okrągła, „rzeczywiście wyglądająca jak książka” — Rysunek/Interfejs/ZakladkaKsiegi.cs);
// 3. „przy otwartej księdze usuń te przestrzenie, budowę zostaw na razie, potem ją gdzieś upchniemy; usuń każdy przycisk
//    tam za wyjątkiem budowy i odwołania rozkazu”.
// Płyta sięga więc zawsze do samego dołu ekranu (Plyta.computePlate), a w pasie u dołu (Plyta.pasDolu) leżą na niej tylko
// księga i „Budowa” z „odwołaj rozkaz” — bez atlasu i rzędu okrągłych przycisków (ich czynności zostały pod klawiszami:
// C, K, Z, T, L). Medalion z księgą na górnej krawędzi księgi chowa ją razem z „Budową” w dół ekranu (ok. 0,4 s) i sam
// zostaje na środku tuż nad dolną krawędzią; drugi klik wysuwa je z powrotem. W czasie jazdy i po schowaniu nic z nich
// się nie klika. W samouczku medalionu nie ma — samouczek wskazuje pola księgi.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyPomieszczenia;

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
        /// <summary>Pole medalionu z ostatniej klatki (null — nie rysowany: przerywnik, samouczek).</summary>
        Obszar? poleZakladki;
        /// <summary>Jak długo panel jedzie w dół albo w górę (ms).</summary>
        const double CZAS_PANELU = 420;

        /// <summary>Czy dolny panel jest schowany (albo właśnie się chowa) — dla testów.</summary>
        public bool panelDolnySchowany => panelSchowany;

        /// <summary>Pole medalionu z księgą (dla testów).</summary>
        public Obszar? zakladkaKsiegi => poleZakladki;

        /// <summary>Jak daleko zjechał panel: 0 — na miejscu, 1 — cały pod ekranem (z łagodnym ruszaniem i hamowaniem).</summary>
        double zjazdPanelu(double teraz)
        {
            var t = Math.Max(0, Math.Min(1, (teraz - panelOd) / CZAS_PANELU));
            var e = t * t * (3 - 2 * t);
            return panelSchowany ? e : 1 - e;
        }

        /// <summary>Klik w medalion: panel zjeżdża w dół albo wraca; klik w czasie jazdy zawraca ją z miejsca, w którym jest.</summary>
        public void przelaczPanelDolny()
        {
            var teraz = terazEkranu;
            var z = zjazdPanelu(teraz);
            panelSchowany = !panelSchowany;
            var t = panelSchowany ? z : 1 - z;   // ułamek drogi już przebytej w nowym kierunku
            panelOd = teraz - CZAS_PANELU * odwrotnoscWygladzenia(t);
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

        /// <summary>Co klatkę: zegar ekranu dla kliknięć w medalion.</summary>
        void krokPanelu(double teraz) => terazEkranu = teraz;

        /// <summary>
        /// Miejsce na okno postaci albo pasek sterowania w lewym dolnym rogu płyty: do lewej krawędzi okładki księgi
        /// (`prawa`) — a gdy się tam nie zmieszczą, nad pasem z księgą (`gora` — ich dolna krawędź).
        /// </summary>
        (double prawa, double gora) miejsceOkna(double h)
        {
            var u = Przyciski.ukladDolu(plate, h);
            return (u.ksiega.x - u.oprawa - 12, u.ksiega.y - u.oprawa - 10);
        }

        /// <summary>
        /// Księga i „Budowa” (z „odwołaj rozkaz”) w pasie u dołu, zjechane o tyle, ile każe animacja; w czasie jazdy bez
        /// pól do klikania. Medalion z księgą — na górnej krawędzi księgi, nad jej środkiem; jedzie z panelem na dół ekranu.
        /// </summary>
        void rysujPanelDolny(IPlotno ctx, double h, double teraz)
        {
            terazEkranu = teraz;
            var zjazd = zjazdPanelu(teraz);
            var naMiejscu = zjazd <= 0;
            var gornaPasa = h - Plyta.pasDolu(h);
            // przyciski pod płytą (atlas, wróć do swoich, zapiski, zapis) usunięte na prośbę użytkownika — zostały klawisze
            przyciski = new List<Przycisk>();
            if (zjazd < 1)
            {
                var dy = zjazd * (h - gornaPasa);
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
                ctx.restore();
                polaKsiegi = naMiejscu ? ksiega : new List<PoleKsiegi>();
                polaBudowy = naMiejscu ? budowa : new List<PoleBudowy>();
            }
            else { polaKsiegi = new List<PoleKsiegi>(); polaBudowy = new List<PoleBudowy>(); }

            // w samouczku (gra na własnej górze, bez zapisu) panel zostaje — samouczek wskazuje pola księgi
            if (!zapisujAuto) { poleZakladki = null; return; }
            // medalion: x — środek księgi, y — od górnej krawędzi księgi do dołu ekranu, tak jak panel
            var k = Przyciski.ukladDolu(plate, h).ksiega;
            double cx = k.x + k.w / 2, yGora = gornaPasa + 6, yDol = h - ZakladkaKsiegi.R - 10;
            var cy = yGora + (yDol - yGora) * zjazd;
            var nad = ZakladkaKsiegi.trafia(cx, cy, ui.pointer.x, ui.pointer.y);
            ZakladkaKsiegi.rysuj(ctx, cx, cy, nad, teraz);
            poleZakladki = ZakladkaKsiegi.pole(cx, cy);
        }

        /// <summary>Klik w medalion z księgą — przełącza panel (true, gdy trafiono).</summary>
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
