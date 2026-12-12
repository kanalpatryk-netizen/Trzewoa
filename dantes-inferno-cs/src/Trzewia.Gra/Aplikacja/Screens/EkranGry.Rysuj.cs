// Port: alpha-1/src/app/screens/game.ts — obraz ekranu gry (render) i miejsca pól dla samouczka. Świat na płycie rysuje
// PlytaSwiata (ta sama kolejność warstw co w game.ts), a ten ekran wplata w nią swoje warstwy sterowania
// (IWarstwySterowania: podgląd planu, zaznaczenie, rozkazy, ramka, znaczniki, szkice w pauzie, cel).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Atlas;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawySterowanie;
using static Trzewia.Nastawy.NastawyPomieszczenia;
using static Trzewia.Rdzen.SettingsStore;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranGry
    {
        // ------------------------------------------------------------------ warstwy wplecione w świat

        double? IWarstwySterowania.wybrany => ui.selected?.id;

        void IWarstwySterowania.podglad(IPlotno ctx, Camera c, double teraz)
        {
            var proba = probaPodKursorem();
            if (proba != null) pokoje.podglad(ctx, sim, c, proba, teraz, szablon == "lina" ? cenaLinyPodpis(ciagniecie == null)
                : ciagniecie != null ? null : szablon != null && !Pomieszczenia.czyPokoj(szablon) ? $"{NAZWA_POMIESZCZENIA[szablon]} — przeciągnij" : null);
        }

        void IWarstwySterowania.zaznaczenie(IPlotno ctx, Camera c, double teraz)
        {
            oczyscZaznaczenie();
            Druzyna.rysujZaznaczenie(ctx, sim, c, teraz, zaznaczeni);
        }

        void IWarstwySterowania.polecenia(IPlotno ctx, Camera c, double teraz)
        {
            Druzyna.rysujPoleceniaNaMapie(ctx, sim, c, teraz, zaznaczeni, falaRozkazu);
            // 1.12: postać pod twoim sterowaniem — strzałka nad głową i kierunek ruchu
            if (sterowanaPostac() is { } st) Druzyna.rysujSterowanego(ctx, sim, c, teraz, st.id, kierunekRuchu());
            if (ramka != null) Druzyna.rysujRamke(ctx, c, ramka, teraz, sim.world.w, sim.world.h, podgladRamki());
            if (panelDev != null && ustawienia.trybDeweloperski && nasluch == null) RysDev.rysujDev(ctx, sim, c, teraz);
        }

        void IWarstwySterowania.znacznikiLudu(IPlotno ctx, Camera c, double teraz) => Znaczniki.rysujZnacznikiLudu(ctx, sim, c);

        void IWarstwySterowania.rozkazy(IPlotno ctx, Camera c, double teraz) => RysRozkazy.rysujRozkazy(ctx, sim, c, rozkazy.lista, teraz);

        void IWarstwySterowania.cel(IPlotno ctx, Camera c, double teraz)
        {
            if (cel?.klan is { } kl)
            {
                // pierścień siedziby idzie za siedzibą — po przeprowadzce strzałka wskazywała stare miejsce
                var k = kl >= 0 && kl < sim.clans.Count ? sim.clans[(int)kl] : null;
                if (k != null && !k.dead) { cel.x = k.hx; cel.y = k.hy; }
            }
            if (cel != null) Znaczniki.podswietlCel(ctx, c, cel, teraz);
        }

        // ------------------------------------------------------------------ obraz

        /// <summary>Scena wejścia (Krąg Trzeci) idzie naprzód przy rysunku klatki: szóstka i kamera według czasu sceny.
        /// Narzędzia, które liczą klatki bez rysunku (film pełnej gry w odcinkach), wołają to samo tutaj.</summary>
        public void krokWstepu(double teraz)
        {
            recznaKamera = true;
            if (wstep.krok(sim, cam, teraz)) { recznaKamera = false; camTarget.x = cam.x; camTarget.y = cam.y; }
            dirty = true;
        }

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            // Krąg Trzeci: film zamiast gry; potem scena wejścia (kamera i szóstka w rękach sceny)
            if (wstep.plansze()) { wstep.rysujPlansze(ctx, sim, w, h, teraz); return; }
            // oprawa (etap 7b): przerywnik ścięcia głowy — film na całym ekranie, gra stoi
            if (Visual.PrzerywnikGlowy.Trwa) { FilmKregu.rysujPrzerywnikGlowy(ctx, w, h, teraz); return; }
            if (wstep.trwa()) krokWstepu(teraz);
            // licznik wydajności (F3): kolejne odcinki klatki doliczane do swoich części
            var L = Wydajnosc.licznik;
            var t = Wydajnosc.Teraz();
            if (ustawienia.jakosc == "auto" && !jakoscAuto.taniej && eng.scale == 1 && straz.klatka(teraz))
            {
                jakoscAuto.taniej = true;
                eng.resize(plate.w, plate.h);
                dirty = true;
            }
            // Rycina jest najdroższa w klatce. Ruch kamery przerysowuje ją od razu, a zmiany samego świata wystarczą
            // trzydzieści razy na sekundę.
            var kameraRuszona = cam.x != rysKam[0] || cam.y != rysKam[1] || cam.zoom != rysKam[2];
            var chce = kameraRuszona || eng.niedokonczona || (dirty && teraz - lastInk > 30) || teraz - lastInk > 150;
            eng.fresk = ustawienia.swiat != "rycina";
            if (eng.klatka(sim, cam, teraz, chce))
            {
                lastInk = teraz; dirty = false;
                rysKam[0] = cam.x; rysKam[1] = cam.y; rysKam[2] = cam.zoom;
            }
            t = L.znacz(Czesc.rycina, t);

            var ruch = ustawienia.oddech && !ustawienia.ograniczRuch;
            // rdzeń oddycha tym samym rytmem, którym dudni skała (bez dźwięku — oddech z zegara, jak w TS bez dźwięku)
            var oddech = ruch ? Tajemnica.oddechRdzenia(sim, teraz, app.dzwiek.oddech(sim.sen)) : 0.5;

            // ściana krypty pod płytą: płyta zakrywa ścianę w całości, więc ściana rysuje się tylko wokół niej
            ctx.save();
            ctx.beginPath();
            ctx.rect(0, 0, w, h);
            ctx.rect(plate.x + 2, plate.y + 2, Math.Max(0, plate.w - 4), Math.Max(0, plate.h - 4));
            ctx.clip("evenodd");
            Fresk.scianaKrypty(ctx, w, h, ruch ? teraz : 0, oddech, (plate.x + plate.w / 2) / w, (plate.y + plate.h / 2) / h);
            ctx.restore();
            t = L.znacz(Czesc.interfejs, t);

            ctx.save();
            ctx.beginPath();
            ctx.rect(plate.x, plate.y, plate.w, plate.h);
            ctx.clip();
            ctx.translate(plate.x, plate.y);
            // oprawa (etap 2): wielkości napisów i znaków w px @1080p — skala z wysokości ekranu
            Visual.Czytelnosc.SkalaUi = h / 1080; Visual.Czytelnosc.PlytaX = plate.x; Visual.Czytelnosc.PlytaY = plate.y;
            // oprawa (etap 3): wstrząs kamery — świat na płycie drga i lekko się obraca wokół środka płyty, powiększony
            // o tyle, by brzegi nie odsłaniały tła; interfejs stoi
            if (Visual.Uderzenie.Wstrzas(teraz, out var wdx, out var wdy, out var wkat))
            {
                double scx = plate.w / 2, scy = plate.h / 2;
                var pow = 1 + (2 * Math.Max(Math.Abs(wdx), Math.Abs(wdy)) + Math.Abs(Math.Sin(wkat)) * Math.Max(plate.w, plate.h)) / Math.Min(plate.w, plate.h);
                ctx.translate(scx + wdx, scy + wdy); ctx.rotate(wkat); ctx.scale(pow, pow); ctx.translate(-scx, -scy);
            }
            t = plyta.Rysuj(ctx, sim, cam, teraz, pauza, oddech, pomieszczeniePodKursorem(), oltarzPodKursorem(), t, this);
            ctx.restore();
            // oprawa (etap 3): zmiany zasobów bez lotu z Urobków (jedzenie, wiara z modlitwy i za Cud, krew z zabijania) → loty
            Visual.LotyZasobow.Krok(sim, urobki, teraz);
            // oprawa (etap 4): w przerywniku (wejście/śmierć bossa) chowa się cały HUD — zamiast niego pasy kinowe
            var ukryjHud = Visual.Cutscena.UkryjHud(teraz);
            if (!ukryjHud)
                // etap 3: fala Strażników Snu — pasek nad polem gry
                RysStraznicy.rysujPasekFali(ctx, sim, plate.x + plate.w * 0.42, plate.y + 10, plate.w * 0.46);
            if (pauza)
            {
                // wstrzymany oddech: złota, pulsująca rama wewnątrz płyty
                var puls = 0.5 + 0.5 * Math.Sin(teraz * 0.0025);
                ctx.save();
                ctx.strokeStyle = Barwa.Rgba(224, 176, 104, 0.28 + 0.22 * puls);
                ctx.lineWidth = 2;
                ctx.strokeRect(plate.x + 4, plate.y + 4, plate.w - 8, plate.h - 8);
                ctx.restore();
            }

            // rycina ma brzeg, nie ekran: rytowana ciemność i patyna odbitki
            var pr = new ProstokatPlyty(plate.x, plate.y, plate.w, plate.h);
            tajemnica.brzegi(ctx, pr, oddech);

            Plyta.drawSmoke(ctx, plate, sim, teraz);
            Plyta.drawFrame(ctx, plate, teraz, oddech, ui.pointer);
            // (8.12: minimapa usunięta — „zrobimy ją w przyszłości od nowa”; płyta zajęła jej kolumnę)
            // pod płytą księga (lud i zasoby), okno postaci w rogu płyty, „Budowa” obok księgi
            // oprawa (etap 4): w przerywniku cały HUD pod płytą (i przyciski, i karty) chowa się za pasami kinowymi —
            // klikom i tak odcina drogę Cutscena.Trwa (EkranGry.Wejscie.cs), więc puste listy pól są tylko porządkiem
            polaDruzyny.Clear();
            if (!ukryjHud)
            {
                // 1.12: sterujesz postacią — pasek sterowania z jej możliwościami zamiast okna postaci (Q przełącza)
                var sterowana = sim.ending == null && !zapiski && !atlas.otwarte ? sterowanaPostac() : null;
                // (2.12: płyta sięga do dołu ekranu — okno i pasek kończą się przed księgą albo stoją nad jej pasem)
                var miejsce = miejsceOkna(h);
                // (12.12) okno ekwipunku idzie za postacią: sterowaną albo jedyną zaznaczoną (bez niej — zamyka się)
                var doEkwipunku = sim.ending == null && !zapiski && !atlas.otwarte ? postacEkwipunku() : null;
                if (doEkwipunku == null) oknoEkwipunku = false;
                polaOkna = sterowana != null ? PasekSterowania.rysujPasekSterowania(ctx, sim, plate, sterowana, ui.pointer, teraz, miejsce, oknoEkwipunku)
                    : sim.ending == null && !zapiski && !atlas.otwarte
                    ? OknoPostaci.rysujOknoPostaci(ctx, sim, plate, zaznaczeniZywi(), ui.pointer, teraz, miejsce, oknoEkwipunku) : new List<PoleOkna>();
                if (sim.ending != null) menuBudowy = false;
                // księga, „Budowa” (z „odwołaj”), atlas i rząd przycisków — a nad środkiem księgi zakładka z małą książką,
                // która chowa to wszystko w dół ekranu (2.12, EkranGry.PanelDolny.cs). Atlas stoi osobno, przy księdze;
                // panel przycisków z przegródkami (rysunek Pawła). (Alpha 1: kroniki na dole już nie ma — wszystko w zapiskach.)
                rysujPanelDolny(ctx, h, teraz);
                // (12.12) okno ekwipunku — obok okna postaci (karta wydarzenia ma pierwszeństwo — okno czeka pod nią)
                var tloOkna = polaOkna.FirstOrDefault(p => p.akcja == "tlo");
                polaEkwipunku = oknoEkwipunku && doEkwipunku != null && sim.wydarzenia.biezace == null
                    ? OknoEkwipunku.rysuj(ctx, plate, sim, doEkwipunku, tloOkna != null ? new Obszar(tloOkna.x, tloOkna.y, tloOkna.w, tloOkna.h) : (Obszar?)null, miejsce, ui.pointer, teraz,
                        Wydajnosc.Teraz() - wiadomoscEkwipunkuOd < 3500 ? wiadomoscEkwipunku : null)
                    : new List<PoleEkwipunku>();
                ui.draw(ctx, sim, teraz);
            }
            else { polaKsiegi = new List<PoleKsiegi>(); polaOkna = new List<PoleOkna>(); polaBudowy = new List<PoleBudowy>(); przyciski = new List<Przycisk>(); poleZakladki = null; polaEkwipunku = new List<PoleEkwipunku>(); }
            ui.plan = pauza ? rozkazy : null;
            const double nadPrzyciskami = 0;
            var wyd = sim.wydarzenia.biezace;
            if (!ukryjHud)
            {
                polaBanera = pauza && !zapiski && sim.ending == null && wyd == null
                    ? RysRozkazy.rysujBanerPauzy(ctx, plate, sim, rozkazy.ile, teraz, nadPrzyciskami) : new List<PoleBanera>();
                polaAlarmu = alarm != null && pauza && !zapiski && wyd == null ? RysRozkazy.rysujAlarm(ctx, plate, alarm, teraz) : new List<PoleAlarmu>();
                polaWydarzenia = wyd != null && !zapiski && sim.ending == null ? RysWydarzenie.rysujWydarzenie(ctx, plate, sim, wyd, teraz) : new List<PoleWyboru>();
            }
            else { polaBanera = new List<PoleBanera>(); polaAlarmu = new List<PoleAlarmu>(); polaWydarzenia = new List<PoleWyboru>(); }
            // etap 3d: okno ołtarza (karta wydarzenia ma pierwszeństwo — okno czeka pod nią)
            if (sim.ending != null) oknoOltarza = false;
            polaOltarza = oknoOltarza && wyd == null && !zapiski && !ukryjHud
                ? OknoOltarza.rysujOknoOltarza(ctx, plate, sim, teraz, ui.pointer, (plate.x + cam.toScreenX(sim.world.oltarz.x + 0.5), cam.zoom * 2.6)) : new List<PoleOltarza>();
            // (6.12) okno małego zapasu: procent jedzenia z worów i wiader do wora
            if (sim.ending != null || !Tobolki.Aktywne(sim)) oknoZapasu = false;
            polaZapasu = oknoZapasu && !oknoOltarza && wyd == null && !zapiski && !ukryjHud
                ? OknoZapasu.rysujOknoZapasu(ctx, plate, sim, teraz, ui.pointer, zapasDla) : new List<PoleZapasu>();
            // (7.12) okno racji: ile porcji na kęs
            if (sim.ending != null || !Racje.Aktywne(sim)) oknoRacji = false;
            polaRacji = oknoRacji && !oknoZapasu && !oknoOltarza && wyd == null && !zapiski && !ukryjHud
                ? OknoRacji.rysujOknoRacji(ctx, plate, sim, teraz, ui.pointer) : new List<PoleRacji>();
            // (na komputerze bez przycisku menu w rogu — Esc)
            if ((liczby || ustawienia.trybDeweloperski) && !ukryjHud)
            {
                ctx.save();
                ctx.font = $"{Js.Js.S(Math.Max(14, w / 74))}px \"Trzewia Tekst\", Georgia, serif";
                ctx.textAlign = "right";
                ctx.fillStyle = "rgba(236,222,190,0.95)";
                var sek = Math.Floor(sim.tick / TEMPO.tikowNaSekunde);
                var linie = new[]
                {
                    $"wiara {Js.Js.S(Math.Floor(sim.wiara + 0.5))}",
                    $"krew {Js.Js.S(Math.Floor(sim.krew + 0.5))}",
                    $"oddanie {Js.Js.S(Math.Floor((Pielgrzymka.najwierniejsza(sim)?.devotion ?? 0) * 100 + 0.5))}%",
                    $"żywych {sim.creatures.Count(c => !c.dead)}",
                    $"{Js.Js.S(Math.Floor(sek / 60))}:{Js.Js.S(sek % 60).PadLeft(2, '0')} · tik {Js.Js.S(sim.tick)}{(tempoTeraz() != 1 ? $" · ×{Przyciski.mnoznikNapis(tempoTeraz())}" : "")}",
                };
                // na dole płyty po prawej — u góry stoją dziennik dewelopera i podpis Cudu
                for (int i = 0; i < linie.Length; i++) ctx.fillText(linie[i], plate.x + plate.w - 12, plate.y + plate.h - 14 - (linie.Length - 1 - i) * 20);
                ctx.restore();
            }
            if (!ukryjHud)
            {
                // okruchy rudy lecą nad wszystkim, aż do liczników
                urobki.rysujLoty(ctx, plate, cam, teraz);
                Visual.LotyZasobow.Rysuj(ctx, plate, cam, urobki, teraz);
                if (legenda) Legenda.rysujLegende(ctx, plate, w);
            }
            if (painting) rysujKoszt(ctx, w);
            // (klepsydra tylko na telefonie — na komputerze pauza to spacja, a rama płyty płonie złotem)
            if (zapiski)
            {
                var r = Zapiski.rysujZapiski(ctx, plate, sim, w, h, przewinZapiskow);
                trafieniaZapiskow = r.trafienia;
                maxPrzewin = r.maxPrzewin;
            }
            atlas.rysuj(ctx, w, h, teraz);
            panelDev?.rysuj(ctx, w, h, teraz);
            // Krąg Trzeci: napisy sceny wejścia (bez sterowania)
            wstep.rysujNapisy(ctx, plate.x, plate.y, plate.w, plate.h, teraz);
            // oprawa (etap 4): pasy kinowe, napisy i karta tytułu przerywnika — na samej górze, nad wszystkim
            Visual.Cutscena.Rysuj(ctx, sim, plate, teraz);
            L.znacz(Czesc.interfejs, t);
        }

        /// <summary>Ile już kosztuje trzymane pociągnięcie — rysowane przy kursorze, póki malujesz.</summary>
        void rysujKoszt(IPlotno ctx, double w)
        {
            var k = kosztPociagniecia;
            var czesci = new List<string>();
            if (k.krew > 0) czesci.Add($"{Js.Js.S(Math.Floor(k.krew + 0.5))} krwi");
            if (k.wiara > 0) czesci.Add($"{Js.Js.S(Math.Floor(k.wiara + 0.5))} wiary");
            if (k.otchlan > 0) czesci.Add($"{Js.Js.S(Math.Floor(k.otchlan + 0.5))} otchłani");
            if (czesci.Count == 0) return;
            var rozmiar = Math.Max(14, Math.Min(19, w / 68));
            ctx.save();
            ctx.font = $"{Js.Js.S(rozmiar)}px \"Trzewia Tekst\", Georgia, serif";
            ctx.textAlign = "center";
            var x = Math.Max(plate.x + 60, Math.Min(plate.x + plate.w - 60, ui.pointer.x));
            var y = Math.Max(plate.y + 24, ui.pointer.y - rozmiar * 2.2);
            ctx.lineWidth = 3;
            ctx.strokeStyle = "rgba(10,7,6,0.85)";
            ctx.strokeText(string.Join(" · ", czesci), x, y);
            ctx.fillStyle = "rgba(232,196,168,0.95)";
            ctx.fillText(string.Join(" · ", czesci), x, y);
            ctx.restore();
        }

        /// <summary>Gdzie leży pole „drużyny” (medalion roli, „wyznacz pomieszczenie”) — samouczek je wskazuje.</summary>
        public Obszar? miejscePolaDruzyny(string akcja, string? rola = null)
        {
            var p = polaDruzyny.FirstOrDefault(q => q.akcja == akcja && (rola == null || q.rola == rola));
            if (p != null) return new Obszar(p.x, p.y, p.w, p.h);
            // Alpha 1 (komputer): medaliony są w księdze, „wyznacz pomieszczenie” to płyta „Budowa”
            if (akcja == "rola") { var k = polaKsiegi.FirstOrDefault(q => q.akcja == "rola" && (rola == null || q.rola == rola)); return k != null ? new Obszar(k.x, k.y, k.w, k.h) : (Obszar?)null; }
            if (akcja == "pomieszczenia") { var b = polaBudowy.FirstOrDefault(q => q.akcja == "buduj"); return b != null ? new Obszar(b.x, b.y, b.w, b.h) : (Obszar?)null; }
            return null;
        }

        /// <summary>Pole księgi (np. plakietka „racje”, róg kartki) — samouczek je wskazuje.</summary>
        public PoleKsiegi? miejscePolaKsiegi(string akcja) => polaKsiegi.FirstOrDefault(p => p.akcja == akcja);

        /// <summary>Alpha 1: pole w oknie postaci (np. „modl”, „cud”) — samouczek je wskazuje.</summary>
        public PoleOkna? poleOkna(string akcja) => polaOkna.FirstOrDefault(p => p.akcja == akcja);

        /// <summary>(12.12) Pole okna ekwipunku: „zaloz”, „ulepsz”, „odwolaj” (z numerem rzeczy) albo „zamknij” — samouczek je wskazuje.</summary>
        public PoleEkwipunku? poleEkwipunku(string akcja, double? nr = null) =>
            polaEkwipunku.FirstOrDefault(p => p.akcja == akcja && (nr == null || p.nr == nr));

        /// <summary>Etap 3d: ilu zaznaczonych ma tę rolę (samouczek ołtarza).</summary>
        public int zaznaczeniRoli(string rola) => zaznaczeniZywi().Count(c => SLud.rolaPostaci(c) == rola);

        /// <summary>Etap 3d: gdzie w otwartym oknie ołtarza leży pole rytuału — samouczek je wskazuje (albo null, gdy okno zamknięte).</summary>
        public PoleOltarza? poleOltarza(string rodzaj) => polaOltarza.FirstOrDefault(p => p.akcja == "rytual" && p.rodzaj == rodzaj);

        /// <summary>(12.12) Samouczek: obrys przycisków w otwartym oknie racji ('racje') albo małego zapasu ('zapas') — albo null.</summary>
        public Obszar? obszarWyborow(string okno)
        {
            var pola = okno == "racje" ? polaRacji.Where(p => p.akcja == "racja").Select(p => (p.x, p.y, p.w, p.h))
                : polaZapasu.Where(p => p.akcja == "procent").Select(p => (p.x, p.y, p.w, p.h));
            var l = pola.ToList();
            if (l.Count == 0) return null;
            double x0 = l.Min(q => q.x), y0 = l.Min(q => q.y), x1 = l.Max(q => q.x + q.w), y1 = l.Max(q => q.y + q.h);
            return new Obszar(x0, y0, x1 - x0, y1 - y0);
        }

        /// <summary>Gdzie leży przycisk pod płytą — samouczek go wskazuje.</summary>
        public Przycisk? miejscePrzycisku(string akcja) => przyciski.FirstOrDefault(b => b.akcja == akcja);

    }
}
