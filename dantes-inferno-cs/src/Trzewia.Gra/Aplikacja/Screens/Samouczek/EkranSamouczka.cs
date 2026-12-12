// (12.12, prośba użytkownika) NOWY SAMOUCZEK — logika. Nauka toczy się na łące (World.generujLake, stałe ziarno): obóz
// pielgrzymów, owce w zagrodzie, las po bokach, a pod trawą ziemia i skała do kopania. Treść lekcji — Lekcje.cs, wygląd
// tabliczki i wskazań — EkranSamouczka.Rysuj.cs.
//
// Przebieg: karta powitalna („wstep”), potem lekcje jedna po drugiej („lekcja”), na końcu karta „Nauka skończona”
// („final”). Kroki lekcji zaliczają się same, gdy gracz naprawdę zrobi to, o co chodzi — zdarzenie z ekranu gry
// (nasluch) albo stan świata sprawdzany co klatkę. Krok czekania przyspiesza czas (EkranGry.tempoNauki).
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Atlas;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using Trzewia.Symulacja;
using static Trzewia.Rdzen.SettingsStore;
using SLud = Trzewia.Symulacja.Lud;

namespace Trzewia.Aplikacja
{
    public sealed partial class EkranSamouczka : Ekran
    {
        /// <summary>Nauka zawsze toczy się na tej samej łące — lekcje wskazują jej miejsca.</summary>
        const double ZIARNO = 20261212;
        /// <summary>Tyle razy szybciej płynie czas w kroku czekania.</summary>
        const double TEMPO_CZEKANIA = 3;
        /// <summary>Po tylu ms czekania pokazuje się „nie czekaj dłużej”.</summary>
        const double CZEKAJ_POMIN_MS = 20000;

        public override string nazwa => "samouczek";
        public readonly EkranGry gra;
        readonly IKontekst app;
        /// <summary>Łąka wygenerowana z wyprzedzeniem (ekran ładowania).</summary>
        Sim? gotowaLaka;

        /// <summary>'wstep' | 'lekcja' | 'final' (test dymny czyta to pole).</summary>
        string faza = "wstep";
        /// <summary>Numer bieżącej lekcji (test dymny czyta to pole).</summary>
        int idx;
        bool[] zaliczone = Array.Empty<bool>();
        /// <summary>Wszystkie kroki lekcji zaliczone — tabliczka pokazuje zdanie na koniec i „Dalej”.</summary>
        bool zrobiona;
        /// <summary>Tabliczka zwinięta do paska (odsłania płytę).</summary>
        bool zwinieta;
        int ostatniKrok = -1;
        double blysk, odKroku, odLekcji, teraz;
        /// <summary>W trakcie przygotowania lekcji gra też coś zgłasza — to nie są ruchy gracza.</summary>
        bool ustawianie;
        /// <summary>Kamera z początku kroku — po niej poznajemy, że gracz się rozejrzał.</summary>
        (double x, double y, double zoom) kamStart;
        (double x, double y) pozStart;
        /// <summary>Kroki, przy których kamera już raz dowiozła wskazane miejsce w kadr.</summary>
        readonly Dictionary<int, int> dowiezione = new Dictionary<int, int>();
        /// <summary>Od kiedy wskazane miejsce zasłania okno (otwarte już w trakcie kroku) — po chwili kamera je odsłania.</summary>
        double? zaslonieteOd;
        /// <summary>Postać wskazana w kroku — śledzimy ją, zamiast szukać co klatkę nowej.</summary>
        double wskazanaId = -1;
        double miesoStart, zabitychStart;
        /// <summary>Wysokość ekranu (pas księgi liczy się od dołu).</summary>
        double vh = 820;

        /// <summary>Pola tabliczki z ostatniej klatki (test dymny klika w „pomiń”).</summary>
        Obszar? poleDalej, poleWstecz, polePomin, poleTabliczki, poleZwin, poleCzekaj, poleZacznij, poleGraj, poleMenu, poleStrzalki;
        /// <summary>Dotknięcie zaczęte na tabliczce nie idzie do gry (nie wydaje rozkazów na płycie pod nią).</summary>
        bool dotykNaTabliczce;

        static List<Lekcja> lekcje => Lekcje.WSZYSTKIE;
        Lekcja lekcja => lekcje[idx];

        public EkranSamouczka(IKontekst app)
        {
            this.app = app;
            gra = new EkranGry(app);
            gra.zapisujAuto = false;
            gra.nasluch = z => aktualizuj(z);
        }

        /// <summary>Łąka generowana z wyprzedzeniem (ekran ładowania) — nauka rusza bez czekania.</summary>
        public void przygotuj()
        {
            if (gotowaLaka == null || gotowaLaka.tick != 0) gotowaLaka = new Sim(ZIARNO, true);
        }

        public override void wejdz(object? dane)
        {
            var gotowa = gotowaLaka != null && gotowaLaka.tick == 0 ? gotowaLaka : null;
            gotowaLaka = null;
            gra.nowaGra(ZIARNO, zWstepem: false, laka: true, gotowaLaka: gotowa);
            gra.zapisujAuto = false;
            gra.tempoNauki = 1;
            gra.dozwolone = null;
            gra.cel = null;
            gra.wejdz("samouczek");
            // plany szybu i korytarza zapamiętane w poprzedniej nauce należą do innej łąki
            planyLekcji.Clear();
            idx = 0;
            faza = "wstep";
            zrobiona = false; zwinieta = false;
            zaliczone = Array.Empty<bool>();
            teraz = Wydajnosc.Teraz();
            odLekcji = teraz;
            // karta powitalna leży nad obozem — za nią pasą się owce
            pokazObozu(12);
        }

        public override void wyjdz()
        {
            gra.tempoNauki = 1;
            gra.cel = null;
            if (gra.sim is { laka: true } sl) Owce.stan(sl).bezLinyWejscia = null;
        }

        /// <summary>Która lekcja uczy liny przy jamie u wejścia na schody (do niej lina nie spada tam sama).</summary>
        static int lekcjaLiny => lekcje.FindIndex(l => l.linaWejscia);

        public override void rozmiar(double w, double h) { vh = h; gra.rozmiar(w, h); }

        // ================================================================== przebieg nauki

        void zacznijNauke() { app.gesty.klik(); zacznijLekcje(0); }

        void zacznijLekcje(int i)
        {
            uprzatnijKarte();
            faza = "lekcja";
            idx = Math.Max(0, Math.Min(lekcje.Count - 1, i));
            zwinieta = false;
            zrobiona = false;
            zaliczone = new bool[lekcja.kroki.Count];
            ostatniKrok = -1;
            wskazanaId = -1;
            dowiezione.Clear();
            propozycje.Clear();
            bylaPauza = false;
            odLekcji = teraz;
            zaslonieteOd = null;
            gra.zamknijOkna();
            // księga wysunięta i na pierwszej stronie: na niej ramki ról, zasoby i racje, które lekcje wskazują
            if (gra.panelDolnySchowany) gra.przelaczPanelDolny();
            Ksiega.ustawStrone(0);
            gra.cel = null;
            gra.tempoNauki = 1;
            ustawianie = true;
            lekcja.przygotuj?.Invoke(this);
            if (gra.pauza && gra.sim.wydarzenia.biezace == null) gra.ustawPauze(false);
            ustawianie = false;
            aktualizuj(null);
        }

        /// <summary>Karta losu z lekcji, na którą gracz nie odpowiedział, nie zostaje na następną lekcję.</summary>
        void uprzatnijKarte()
        {
            var st = gra.sim?.wydarzenia;
            if (st?.biezace?.rodzaj != "laka") return;
            st.biezace = null;
            gra.ustawPauze(false);
        }

        /// <summary>Numer bieżącego kroku albo -1, gdy wszystkie zaliczone.</summary>
        int biezacyKrok => Array.FindIndex(zaliczone, z => !z);

        Krok? krokBiezacy => !zrobiona && faza == "lekcja" && biezacyKrok is var k && k >= 0 ? lekcja.kroki[k] : null;

        /// <summary>
        /// Serce nauki: zalicza bieżący krok, gdy jest zrobiony; zdarzenie pasujące do dalszego kroku zalicza wszystko po
        /// drodze (kto zrobi coś szybciej, niż kazano, nie musi tego powtarzać); a gdy gracz odwołał stan, na którym stoi
        /// bieżący krok (odznaczył grabarzy, zamknął menu budowy), nauka wraca o krok.
        /// </summary>
        void aktualizuj(ZdarzenieGry? z)
        {
            if (faza != "lekcja" || zrobiona || ustawianie || zaliczone.Length == 0) return;
            var kroki = lekcja.kroki;
            var zd = z;
            for (var n = 0; n <= kroki.Count; n++)
            {
                var cur = biezacyKrok;
                if (cur < 0) break;
                if (cur != ostatniKrok) wejdzWKrok(cur);
                var k = kroki[cur];
                if (!k.rozumiem && k.gotowe != null && k.gotowe(this, zd)) { zaliczone[cur] = true; zd = null; continue; }
                if (zd != null && !k.cofa && !k.rozumiem)
                {
                    var skok = -1;
                    for (var j = cur + 1; j < kroki.Count; j++)
                    {
                        var d = kroki[j];
                        if (d.rozumiem || d.cofa || d.czekaj || d.gotowe == null) break;
                        // tylko kroki zdarzeń: stan w rodzaju „zapiski zamknięte” bywa prawdziwy od początku
                        if (d.gotowe(this, null) || !d.gotowe(this, zd)) continue;
                        skok = j;
                        break;
                    }
                    if (skok >= 0) { for (var j = cur; j <= skok; j++) zaliczone[j] = true; zd = null; continue; }
                }
                break;
            }
            var teraz1 = biezacyKrok;
            if (teraz1 < 0) { zalicz(); return; }
            // cofnięcie: krok stanu tuż przed bieżącym przestał być prawdą, a bieżący jeszcze nie zrobiony
            if (teraz1 > 0)
            {
                var poprz = kroki[teraz1 - 1];
                if (poprz.cofa && poprz.gotowe != null && !poprz.gotowe(this, null)) zaliczone[teraz1 - 1] = false;
            }
        }

        void wejdzWKrok(int cur)
        {
            ostatniKrok = cur;
            odKroku = teraz;
            kamStart = (gra.cam.x, gra.cam.y, gra.cam.zoom);
            wskazanaId = -1;
            lekcja.kroki[cur].wejdz?.Invoke(this);
        }

        void zalicz()
        {
            if (zrobiona) return;
            zrobiona = true;
            zwinieta = false;                    // „Dalej” musi być widać
            gra.cel = null;
            gra.tempoNauki = 1;
            blysk = 1;
            if (ustawienia.efekty) app.gesty.wykonanie(3, 0);
            else app.dzwiek.toll();
        }

        void rozumiem()
        {
            var cur = biezacyKrok;
            if (cur < 0 || !lekcja.kroki[cur].rozumiem) return;
            zaliczone[cur] = true;
            app.gesty.klik();
            aktualizuj(null);
        }

        /// <summary>„Nie czekaj dłużej” — krok czekania zaliczony bez czekania.</summary>
        void pominCzekanie()
        {
            var cur = biezacyKrok;
            if (cur < 0 || !lekcja.kroki[cur].czekaj) return;
            zaliczone[cur] = true;
            app.gesty.klik();
            aktualizuj(null);
        }

        void dalej()
        {
            app.gesty.klik();
            if (idx >= lekcje.Count - 1) { koniecNauki(); return; }
            zacznijLekcje(idx + 1);
        }

        void wstecz()
        {
            if (idx <= 0) return;
            app.gesty.klik();
            zacznijLekcje(idx - 1);
        }

        void koniecNauki()
        {
            uprzatnijKarte();
            ustaw(ref ustawienia.samouczekZrobiony, true);
            // co pokazała nauka, to trafia do atlasu — po cichu, bez wyskakujących tablic
            foreach (var id in new[] { "role", "rozkazy", "sila", "obled", "oltarz", "rytual-modlitwa", "ryt-znak", "ryt-szept",
                "oddanie", "krew", "wiara", "wiadro", "racje", "kuznia", "pomieszczenia", "kopanie", "sypialnia", "lina",
                "schody", "wydarzenia", "pauza", "droga", "brama" }) Odkrycia.odkrycia.odkryj(id, false);
            faza = "final";
            gra.cel = null; gra.tempoNauki = 1; gra.zapiski = false;
            gra.odznaczWszystkich();
            if (gra.pauza) gra.ustawPauze(false);
            app.dzwiek.toll();
        }

        void graj()
        {
            gra.tempoNauki = 1;
            app.idz("gra", "nowa");
        }

        void doMenu()
        {
            gra.tempoNauki = 1;
            gra.cel = null;
            app.idz("menu", faza == "final" ? new EkranMenu.Dane { komunikat = "Nauka skończona. Kręgi czekają." } : null);
        }

        // ================================================================== czas

        public override void krok(double dt, double teraz)
        {
            this.teraz = teraz;
            blysk = Math.Max(0, blysk - dt * 0.0016);
            if (faza == "lekcja" && !zrobiona)
            {
                var k = krokBiezacy;
                gra.tempoNauki = k != null && k.czekaj && !gra.pauza ? TEMPO_CZEKANIA : 1;
            }
            else gra.tempoNauki = 1;
            // jama przy wejściu na schody: do lekcji liny (włącznie) linę wiesza gracz; po niej, po pominięciu lekcji
            // i po nauce lina spada tam sama — nikt nie zostaje odcięty na łące za schodami
            if (gra.sim is { laka: true } sl) Owce.stan(sl).bezLinyWejscia = faza == "wstep" || (faza == "lekcja" && idx <= lekcjaLiny) ? true : null;
            gra.krok(dt, teraz);
            // wykuty szyb i korytarz znikają z listy planów (zostają izby i doły) — lekcje pamiętają ostatni plan
            foreach (var pl in sim.pomieszczenia) if (pl.rodzaj is "szyb" or "korytarz") planyLekcji[pl.rodzaj] = pl;
            if (faza != "lekcja") return;
            if (gra.pauza) bylaPauza = true;
            aktualizuj(null);
            // wskazane miejsce na łące: raz na krok kamera dowozi je w kadr; poza kadrem — strzałka gry przy krawędzi
            var cur = biezacyKrok;
            var karta = gra.sim.wydarzenia.biezace != null;
            var wsk = !zrobiona && cur >= 0 && !karta ? lekcja.kroki[cur].wskaz?.Invoke(this) : null;
            if (wsk != null && wsk.swiat)
            {
                double tx = wsk.x + wsk.ciagnijX / 2, ty = wsk.y + wsk.ciagnijY / 2;
                var ile = dowiezione.TryGetValue(cur, out var n) ? n : 0;
                if (ile == 0)
                {
                    dowiezione[cur] = 1;
                    if (!wKadrze(wsk.x, wsk.y, 0.12) || zasloniete(wsk.x, wsk.y)) dowiez(tx, ty);
                }
                // okno otwarte już w trakcie kroku (zaznaczeni grabarze) zasłoniło miejsce — raz jeszcze, po chwili
                else if (ile == 1 && zasloniete(wsk.x, wsk.y))
                {
                    zaslonieteOd ??= teraz;
                    if (teraz - zaslonieteOd > 450) { dowiezione[cur] = 2; zaslonieteOd = null; dowiez(tx, ty); }
                }
                else zaslonieteOd = null;
                gra.cel = new Cel { x = wsk.x, y = wsk.y, r = wsk.r, tekst = wsk.podpis };
            }
            else if (!karta) gra.cel = null;
        }

        /// <summary>Miejsce na łące na ekranie — w pikselach, jak pola interfejsu.</summary>
        (double x, double y) naEkranie(double x, double y) => (gra.plate.x + gra.cam.toScreenX(x), gra.plate.y + gra.cam.toScreenY(y));

        /// <summary>Czy miejsce na łące leży pod tabliczką nauki albo pod oknem postaci (wskazania nie byłoby widać).</summary>
        bool zasloniete(double x, double y)
        {
            var (sx, sy) = naEkranie(x, y);
            if (poleTabliczki is { } t && sx >= t.x - 16 && sx <= t.x + t.w + 16 && sy >= t.y - 16 && sy <= t.y + t.h + 16) return true;
            return gra.poleOkna("tlo") is { } o && sx >= o.x - 24 && sx <= o.x + o.w + 24 && sy >= o.y - 24 && sy <= o.y + o.h + 24;
        }

        /// <summary>Kamera dowozi miejsce w kadr — obok tabliczki, a gdy i tam coś je zasłania, w wolne miejsce płyty.</summary>
        void dowiez(double x, double y)
        {
            gra.pokazMiejsce(x, y, null, true);
            if (!zasloniete(x, y)) return;
            foreach (var (fx, fy) in new[] { (0.5, 0.3), (0.66, 0.3), (0.34, 0.26), (0.66, 0.58), (0.5, 0.18) })
            {
                gra.pokazMiejsceW(x, y, fx, fy);
                if (!zasloniete(x, y)) return;
            }
        }

        /// <summary>Czy miejsce na łące widać na płycie (z marginesem — ułamek kadru).</summary>
        bool wKadrze(double x, double y, double margines)
        {
            var c = gra.cam;
            var z = c.zoom;
            double sx = (x - (c.x - c.vw / 2 / z)) * z, sy = (y - (c.y - c.vh / 2 / z)) * z;
            return sx > c.vw * margines && sy > c.vh * margines && sx < c.vw * (1 - margines) && sy < c.vh * (1 - margines);
        }

        // ================================================================== wejście

        static bool wPolu(Obszar? p, double x, double y) => p is { } q && x >= q.x && x <= q.x + q.w && y >= q.y && y <= q.y + q.h;

        public override void dotyk(Wskaznik e, Faza f)
        {
            double x = e.clientX, y = e.clientY;
            if (faza == "wstep")
            {
                if (f != Faza.dol) return;
                if (wPolu(poleZacznij, x, y)) zacznijNauke();
                else if (wPolu(poleMenu, x, y)) doMenu();
                return;
            }
            if (faza == "final")
            {
                if (f != Faza.dol) return;
                if (wPolu(poleGraj, x, y)) graj();
                else if (wPolu(poleMenu, x, y)) doMenu();
                return;
            }
            if (f == Faza.dol)
            {
                dotykNaTabliczce = false;
                if (zwinieta && wPolu(poleTabliczki, x, y)) { zwinieta = false; app.gesty.klik(); dotykNaTabliczce = true; return; }
                if (wPolu(poleZwin, x, y)) { zwinieta = true; app.gesty.klik(); dotykNaTabliczce = true; return; }
                if (wPolu(poleDalej, x, y)) { if (zrobiona) dalej(); else rozumiem(); dotykNaTabliczce = true; return; }
                if (wPolu(poleWstecz, x, y)) { wstecz(); dotykNaTabliczce = true; return; }
                if (wPolu(polePomin, x, y)) { dalej(); dotykNaTabliczce = true; return; }
                if (wPolu(poleCzekaj, x, y)) { pominCzekanie(); dotykNaTabliczce = true; return; }
                if (wPolu(poleStrzalki, x, y) && gra.cel != null) { gra.pokazMiejsce(gra.cel.x, gra.cel.y, null, true); app.gesty.klik(); dotykNaTabliczce = true; return; }
                if (wPolu(poleTabliczki, x, y)) { dotykNaTabliczce = true; return; }
            }
            else if (dotykNaTabliczce)
            {
                if (f == Faza.gora) dotykNaTabliczce = false;
                return;
            }
            gra.dotyk(e, f);
        }

        public override void kolko(Kolko e)
        {
            if (faza != "lekcja") return;
            gra.kolko(e);
        }

        public override void klawisz(Akcja? akcja, Klawisz e)
        {
            if (faza == "wstep")
            {
                if (akcja == Akcja.menu || e.key == "Enter" || e.key == " ") zacznijNauke();
                return;
            }
            if (faza == "final")
            {
                if (e.key == "Enter") graj();
                else if (akcja == Akcja.menu) doMenu();
                return;
            }
            if (akcja == Akcja.menu)
            {
                if (!gra.escZamyka()) doMenu();
                return;
            }
            if (e.key == "Enter" && gra.sim.wydarzenia.biezace == null)
            {
                if (zrobiona) dalej(); else rozumiem();
                return;
            }
            // klawisz roli w czasie prowadzenia postaci: gdy krok go oczekuje, najpierw puszczamy postać (inaczej A i D
            // prowadzą ją w bok, zamiast zaznaczać grabarzy czy rycerza)
            if (gra.postacSterowana != null && akcja is Akcja.robotnicy or Akcja.pobozni or Akcja.rycerz
                && krokBiezacy?.klawisze.Contains(akcja.Value) == true)
                gra.odznaczWszystkich();
            gra.klawisz(akcja, e);
        }

        public override void klawiszPuszczony(Klawisz e) => gra.klawiszPuszczony(e);

        // ================================================================== świat nauki — dla lekcji

        public Sim sim => gra.sim;
        /// <summary>Środek obozu (kolumna kapliczki).</summary>
        public double cx => sim.world.salaStart.x;
        /// <summary>Rząd, w którym stoi się na trawie (nad pierwszym rzędem ziemi).</summary>
        public double nadTrawa => sim.world.salaStart.y;
        /// <summary>Czy gracz zatrzymał czas w tej lekcji (krok „puść czas”).</summary>
        public bool bylaPauza { get; private set; }

        IEnumerable<Creature> ludZywy => sim.creatures.Where(c => !c.dead && SLud.rolaPostaci(c) != null && c.straznik != true);
        IEnumerable<Creature> ludRoli(string rola) => ludZywy.Where(c => SLud.rolaPostaci(c) == rola);

        // ------------------------------------------------------------------ kamera

        public void pokazObozu(double zoom) => gra.pokazMiejsce(cx - 4, nadTrawa - 3, zoom, true);
        public void pokazMiejsce(double x, double y, double zoom) => gra.pokazMiejsce(x, y, zoom, true);
        public bool kameraOdeszla(double d) => Math.Abs(gra.cam.x - kamStart.x) + Math.Abs(gra.cam.y - kamStart.y) >= d;
        /// <summary>Skala zmieniła się o co najmniej ułamek `f` (jeden ząbek kółka to ×1,25).</summary>
        public bool zoomZmieniony(double f) => Math.Abs(gra.cam.zoom / Math.Max(1e-6, kamStart.zoom) - 1) >= f * 0.75;

        // ------------------------------------------------------------------ zaznaczenie i prowadzenie

        /// <summary>Zaznaczeni to sama ta rola (choć jedna postać).</summary>
        public bool zaznaczeniCalaRola(string rola)
        {
            if (gra.zaznaczeni.Count == 0) return false;
            var ile = 0;
            foreach (var id in gra.zaznaczeni)
            {
                var c = sim.creatureById(id);
                if (c == null || c.dead) continue;
                if (SLud.rolaPostaci(c) != rola) return false;
                ile++;
            }
            return ile > 0;
        }

        /// <summary>Środek ludu stojącego na trawie (do pokazu ramki).</summary>
        public Wskazanie? wskazLudu(string podpis)
        {
            var naTrawie = ludZywy.Where(c => c.y < nadTrawa + 1.5).ToList();
            if (naTrawie.Count == 0) return null;
            double x0 = naTrawie.Min(c => c.x), x1 = naTrawie.Max(c => c.x);
            return Wskazanie.Swiat((x0 + x1) / 2, nadTrawa, Math.Max(2.5, (x1 - x0) / 2 + 1.5), podpis);
        }

        /// <summary>Jedna postać tej roli — ta sama przez cały krok.</summary>
        public Wskazanie? wskazPostac(string rola, string podpis)
        {
            var c = sledzona(() => ludRoli(rola).OrderBy(o => Math.Abs(o.x - gra.cam.x)).FirstOrDefault(), c0 => SLud.rolaPostaci(c0) == rola);
            return c != null ? Wskazanie.Swiat(c.x, c.y - 0.6, 1.3, podpis) : null;
        }

        /// <summary>Postać śledzona w kroku: zapamiętana, póki żyje i pasuje; inaczej nowa z `szukaj`.</summary>
        Creature? sledzona(Func<Creature?> szukaj, Func<Creature, bool> pasuje)
        {
            var c = wskazanaId >= 0 ? sim.creatureById(wskazanaId) : null;
            if (c == null || c.dead || !pasuje(c)) { c = szukaj(); wskazanaId = c?.id ?? -1; }
            return c;
        }

        public void zapamietajPozycje()
        {
            var c = gra.postacSterowana;
            pozStart = c != null ? (c.x, c.y) : (double.NaN, double.NaN);
        }

        public bool sterowanaOdeszla(double d)
        {
            var c = gra.postacSterowana;
            if (c == null) return false;
            if (double.IsNaN(pozStart.x)) { pozStart = (c.x, c.y); return false; }
            return Math.Abs(c.x - pozStart.x) + Math.Abs(c.y - pozStart.y) >= d;
        }

        // ------------------------------------------------------------------ plany

        /// <summary>Najnowszy plan tego rodzaju (opcjonalnie: jaki — np. dom na trawie).</summary>
        public Pomieszczenie? planRodzaju(string rodzaj, Func<Pomieszczenie, bool>? jaki = null) =>
            sim.pomieszczenia.LastOrDefault(p => p.rodzaj == rodzaj && (jaki == null || jaki(p)));

        readonly Dictionary<string, Pomieszczenie> planyLekcji = new Dictionary<string, Pomieszczenie>();

        /// <summary>
        /// Plan szybu albo korytarza z lekcji — także już wykuty: gotowy szyb i korytarz znikają z listy planów
        /// (Pomieszczenia.tikPomieszczen), a lekcje dalej liczą od dna szybu i końca korytarza.
        /// </summary>
        public Pomieszczenie? planLekcji(string rodzaj) =>
            planRodzaju(rodzaj) ?? (planyLekcji.TryGetValue(rodzaj, out var p) ? p : null);

        /// <summary>Ktoś ma rozkaz na plan tego rodzaju (albo plan już gotowy).</summary>
        public bool ktosNaPlanie(string rodzaj, Func<Pomieszczenie, bool>? jaki = null)
        {
            foreach (var p in sim.pomieszczenia)
            {
                if (p.rodzaj != rodzaj || (jaki != null && !jaki(p))) continue;
                if (p.gotowe) return true;
                if (sim.creatures.Any(c => !c.dead && c.polecenie != null && c.polecenie.pom == p.id)) return true;
            }
            return false;
        }

        /// <summary>
        /// Propozycje miejsc liczone raz na lekcję — znak nie może skakać, gdy plan już leży. Brak miejsca (np. szyb jeszcze
        /// niedokopany) liczy się znowu co pół sekundy.
        /// </summary>
        readonly Dictionary<string, (object? v, double t)> propozycje = new Dictionary<string, (object? v, double t)>();

        T? raz<T>(string klucz, Func<T?> licz) where T : struct
        {
            if (propozycje.TryGetValue(klucz, out var v) && (v.v != null || teraz - v.t < 500)) return (T?)v.v;
            var w = licz();
            propozycje[klucz] = (w, teraz);
            return w;
        }

        /// <summary>Kolumny od `od` na przemian w obie strony, najdalej o `zasieg` (najpierw w stronę `kier`).</summary>
        static IEnumerable<double> wokol(double od, double zasieg, double kier = -1)
        {
            yield return od;
            for (var d = 1; d <= zasieg; d++) { yield return od + d * kier; yield return od - d * kier; }
        }

        // Miejsca lekcji na łące: wszystko na lewo od schodów drogi wiernych (Pielgrzymka.xWejsciaLaki), od nich w stronę
        // lasu — dół na urobek, dom, pas do kopania, szyb, a z jego dna korytarz i kuźnia. Nic nie leży pod kreską drogi
        // (tam nie wolno kopać) ani na drodze wilka do obozu (lekcja z wilkiem idzie, zanim ktokolwiek zacznie kopać).

        /// <summary>Kolumna trawy, z której schodzą schody drogi wiernych.</summary>
        public double wejscie => Pielgrzymka.xWejsciaLaki(sim.world);

        /// <summary>Kolumny od `od` w stronę lasu (w lewo), `ile` kolejnych.</summary>
        static IEnumerable<double> wLewo(double od, double ile)
        {
            for (var d = 0; d < ile; d++) yield return od - d;
        }

        /// <summary>Dół na urobek: przeciągnięcie od (x, y) — tam stoi się na trawie — w lewo do x2.</summary>
        public (double x, double y, double x2)? propozycjaDolu() => raz("dol", () =>
        {
            foreach (var x in wLewo(wejscie - 2, 14))
                if (Pomieszczenia.probaPlanu(sim, "dol", x, nadTrawa, x - 4, nadTrawa).ok) return ((double, double, double)?)(x, nadTrawa, x - 4);
            return null;
        });

        /// <summary>Pas ziemi pod trawą (jeden rząd w głąb) do obwiedzenia ramką: od x, szerokość w.</summary>
        public (double x, double y, double w)? propozycjaPasa() => raz("pas", () =>
        {
            var w = sim.world;
            var y = nadTrawa + 1;
            foreach (var x0 in wLewo(wejscie - 18, 12))
            {
                var dobre = true;
                for (var x = x0 - 1; x < x0 + 5 && dobre; x++)
                    dobre = w.solid(x, y) && w.hardness(x, y) > 0 && Pomieszczenia.pomieszczenieW(sim, x, y) == null && Pomieszczenia.pomieszczenieW(sim, x, y - 1) == null;
                if (dobre) return ((double, double, double)?)(x0, y, 4);
            }
            return null;
        });

        /// <summary>Szyb: od (x, y) — tam stoi się na trawie — w lewo i w dół do (x2, y2).</summary>
        public (double x, double y, double x2, double y2)? propozycjaSzybu() => raz("szyb", () =>
        {
            foreach (var x in wLewo(wejscie - 20, 10))
                if (Pomieszczenia.probaPlanu(sim, "szyb", x, nadTrawa, x - 8, nadTrawa + 8).ok) return ((double, double, double, double)?)(x, nadTrawa, x - 8, nadTrawa + 8);
            return null;
        });

        /// <summary>Gdzie stoi się na najniższym stopniu szybu (albo null, gdy szybu nie ma).</summary>
        public (double x, double y)? dnoSzybu()
        {
            var szyb = planLekcji("szyb");
            if (szyb == null) return null;
            var k = szyb.kier ?? -1;
            return (k < 0 ? szyb.x : szyb.x + szyb.w - 1, szyb.y + szyb.w);
        }

        /// <summary>Korytarz: od dna szybu (tam się stoi) w bok, dalej od schodów — do x2.</summary>
        public (double x, double y, double x2)? propozycjaKorytarza() => raz("korytarz", () =>
        {
            var szyb = planLekcji("szyb");
            if (szyb == null || dnoSzybu() is not { } d) return null;
            var k = szyb.kier ?? -1;
            foreach (var n in new double[] { 6, 5, 4, 7, 3 })
                if (Pomieszczenia.probaPlanu(sim, "korytarz", d.x, d.y, d.x + n * k, d.y).ok) return ((double, double, double)?)(d.x, d.y, d.x + n * k);
            return null;
        });

        /// <summary>Izba w skale: kursor (x, y — dolny rząd izby) na końcu korytarza, a bez niego — przy dnie szybu.</summary>
        public (double x, double y)? propozycjaIzby(string rodzaj) => raz("izba:" + rodzaj, () =>
        {
            var s = Pomieszczenia.szablon(rodzaj);
            var kandydaci = new List<(double x, double y)>();
            void obok(double sx, double sy, double k)
            {
                // izba tuż za miejscem, gdzie się stoi (dalej w głąb), albo — gdy tam nie wolno — po drugiej stronie
                var x0 = k < 0 ? sx - s.w : sx + 1;
                kandydaci.Add((x0 + Math.Floor((s.w - 1) / 2), sy));
                var x0b = k < 0 ? sx + 1 : sx - s.w;
                kandydaci.Add((x0b + Math.Floor((s.w - 1) / 2), sy));
            }
            var kor = planLekcji("korytarz");
            if (kor != null)
            {
                var k = kor.kier ?? -1;
                obok(k < 0 ? kor.x : kor.x + kor.w - 1, kor.y + kor.h - 1, k);
            }
            var szyb = planLekcji("szyb");
            if (szyb != null && dnoSzybu() is { } d) obok(d.x, d.y, szyb.kier ?? -1);
            // bez szybu: pod łąką, na lewo od schodów (do wykucia, gdy grabarze się tam dokopią)
            foreach (var x in wLewo(wejscie - 24, 10)) kandydaci.Add((x, nadTrawa + 8));
            foreach (var (x, y) in kandydaci)
            {
                var p = Pomieszczenia.probaPlanu(sim, rodzaj, x, y);
                if (p.ok && p.naZiemi != true) return ((double, double)?)(x, y);
            }
            return null;
        });

        /// <summary>Dom na łące: kursor na rzędzie, w którym się stoi (dom staje na trawie), między dołem a szybem.</summary>
        public (double x, double y)? propozycjaDomu() => raz("dom", () =>
        {
            foreach (var x in wokol(wejscie - 11, 14))
            {
                if (x + 3 > wejscie - 2) continue;                  // nie na samym szczycie schodów
                var p = Pomieszczenia.probaPlanu(sim, "sypialnia", x, nadTrawa);
                if (p.ok && p.naZiemi == true) return ((double, double)?)(x, nadTrawa);
            }
            return null;
        });

        /// <summary>
        /// Lina: nad lejkiem przy wejściu na schody drogi wiernych (Laka.miejsceLinyWejscia) — ściana od strony obozu jest
        /// tam za wysoka, by z niej wyjść. Bez lejka — najgłębszy uskok przy tym, co już wykopano.
        /// </summary>
        public (double x, double y)? propozycjaLiny() => raz("lina", () =>
        {
            if (Laka.miejsceLinyWejscia(sim) is { } m && Pomieszczenia.probaPlanu(sim, "lina", m.x, m.y).ok) return ((double, double)?)(m.x, m.y);
            (double x, double y)? najlepsza = null; double ile = 0;
            for (var y = nadTrawa - 1; y <= nadTrawa + 14; y++)
                foreach (var x in wokol(wejscie - 10, 30))
                {
                    var p = Pomieszczenia.probaPlanu(sim, "lina", x, y);
                    if (!p.ok || p.kafle.Count <= ile) continue;
                    najlepsza = (x, p.y); ile = p.kafle.Count;
                    if (ile >= 3) return najlepsza;
                }
            return najlepsza;
        });

        /// <summary>Szyb wykopany do dna (albo żadnego nie ma — wtedy nie ma na co czekać).</summary>
        public bool szybGotowy() => planLekcji("szyb") is not { } p || p.gotowe;

        /// <summary>Czy w jamie przy wejściu na schody wisi już lina.</summary>
        public bool linaWJamie() => Laka.miejsceLinyWejscia(sim) is { } m && sim.world.lina[sim.world.idx(m.x, m.y)] == 1;

        /// <summary>Ile lin powiesił gracz.</summary>
        public double linWiszacych() => sim.lud.liny ?? 0;

        // ------------------------------------------------------------------ kopanie

        /// <summary>Grabarz, który teraz kopie (albo nosi urobek) — ten sam przez cały krok.</summary>
        public Wskazanie? wskazKopiacego()
        {
            bool kopie(Creature c) => SLud.rolaPostaci(c) == "robotnik" && (c.job == Job.DIG || c.kosz != null || c.polecenie?.typ == "kop" || c.polecenie?.pom != null);
            var c = sledzona(() => ludRoli("robotnik").FirstOrDefault(kopie), kopie);
            return c != null ? Wskazanie.Swiat(c.x, c.y - 0.6, 1.4, "grabarz") : null;
        }

        public double urobekWDolach() => KopanieZiemi.doly(sim).Sum(p => p.urobek ?? 0);

        public Wskazanie? wskazPochodni()
        {
            var p = KopanieZiemi.stan(sim).pochodnie.LastOrDefault();
            return p != null ? Wskazanie.Swiat(p.px, p.py, 1.2, "pochodnia") : null;
        }

        public double pochodniNaScianach() => KopanieZiemi.stan(sim).pochodnie.Count;

        /// <summary>Ile kafli planu tego rodzaju już wykuto.</summary>
        public double wykutychZPlanu(string rodzaj)
        {
            var p = rodzaj is "szyb" or "korytarz" ? planLekcji(rodzaj) : planRodzaju(rodzaj);
            return p == null ? 0 : p.kafle.Count - Pomieszczenia.zostaloKafli(sim, p);
        }

        /// <summary>Czy w szybie z lekcji wisi już pochodnia na ścianie (powieszona przy kuciu schodów).</summary>
        public bool pochodniaWSzybie() => planLekcji("szyb") is { } s
            && KopanieZiemi.stan(sim).pochodnie.Any(p => p.x >= s.x - 1 && p.x <= s.x + s.w && p.y >= s.y - 1 && p.y <= s.y + s.h);

        // ------------------------------------------------------------------ interfejs

        public Obszar? poleKsiegi(string akcja) => gra.miejscePolaKsiegi(akcja) is { } p ? new Obszar(p.x, p.y, p.w, p.h) : (Obszar?)null;

        /// <summary>Prawa karta księgi — „Zasoby”.</summary>
        public Obszar? obszarZasobow()
        {
            if (gra.panelDolnySchowany) return null;
            return Przyciski.ukladKsiegi(Przyciski.ukladDolu(gra.plate, vh)).prawa;
        }

        public Obszar? polePoleOltarza(string rodzaj) => gra.poleOltarza(rodzaj) is { } p ? new Obszar(p.x, p.y, p.w, p.h) : (Obszar?)null;

        /// <summary>Przycisk pauzy (okrągłe przyciski pod płytą usunięto 2.12 — wtedy null: zostaje klawisz).</summary>
        public Wskazanie? przyciskPauzy() =>
            gra.miejscePrzycisku("pauza") is { } b ? Wskazanie.Pole(new Obszar(b.x - b.r, b.y - b.r, b.r * 2, b.r * 2)) : null;

        // ------------------------------------------------------------------ ekwipunek

        /// <summary>
        /// Pole okna ekwipunku przy rzeczy rycerza o tym wzorze: „zaloz” (karta w skrzyni) albo „ulepsz” (przycisk przy
        /// rzeczy na sobie) — null, gdy okna nie ma albo rzecz jest gdzie indziej.
        /// </summary>
        public Wskazanie? poleRzeczy(string akcja, string wzor, string? podpis = null)
        {
            var p = ludRoli("rycerz").FirstOrDefault()?.ekw?.FirstOrDefault(q => q.wzor == wzor);
            return p != null && gra.poleEkwipunku(akcja, p.nr) is { } f ? Wskazanie.Pole(new Obszar(f.x, f.y, f.w, f.h), podpis) : null;
        }

        /// <summary>Rycerz ma na sobie rzecz o tym wzorze.</summary>
        public bool rycerzNosi(string wzor) =>
            ludRoli("rycerz").FirstOrDefault() is { } r && Ekwipunek.wzor(wzor) is { } w && Ekwipunek.zalozony(r, w.slot)?.wzor == wzor;

        /// <summary>Któraś rzecz rycerza czeka na ulepszenie w kuźni (albo już jest kuta).</summary>
        public bool ulepszenieRycerza() =>
            ludRoli("rycerz").FirstOrDefault() is { } r && r.ekw != null && r.ekw.Any(p => Ekwipunek.zlecenie(sim, r, p) != null);

        // ------------------------------------------------------------------ zasoby na naukę

        public void zapewnijKrew(double n) { if (sim.krew - sim.rezerwa.krew < n) sim.krew = sim.rezerwa.krew + n; }
        public void zapewnijWiare(double n) { if (sim.wiara - sim.rezerwa.wiara < n) sim.wiara = sim.rezerwa.wiara + n; }

        /// <summary>Rycerz od razu ma siłę na dźwignię (lekcja mówi o tym wprost).</summary>
        public void silaRycerza()
        {
            foreach (var c in ludRoli("rycerz").ToList())
                if (Sila.Poziom(c) < Dzwignia.POTRZEBA) Sila.Ustaw(sim, c, Dzwignia.POTRZEBA);
        }

        // ------------------------------------------------------------------ owce i mięso

        public void zapamietajMieso()
        {
            miesoStart = Mieso.miesa(sim);
            zabitychStart = Owce.stan(sim).zabitych;
            // grabarz wejdzie do zagrody tylko przez otwartą bramę: gdy nikt jej nie trzyma, rycerz wraca do dźwigni
            if (!Brama.bramaOtwarta(sim) && Dzwignia.doDzwigni(sim).Count == 0)
            {
                silaRycerza();
                var r = ludRoli("rycerz").FirstOrDefault();
                if (r != null) Polecenia.wydajDoDzwigni(sim, new List<double> { r.id });
            }
        }

        public bool owcaZlecona() => Mieso.zlecenia(sim) > 0 || ludZywy.Any(c => c.owcaCel != null) || Owce.stan(sim).zabitych > zabitychStart;
        public bool owcaZarznieta() => Owce.stan(sim).zabitych > zabitychStart;
        public bool miesaPrzybylo() => Mieso.miesa(sim) > miesoStart + 0.01;

        /// <summary>Grabarz w drodze po owcę, z owcą na plecach albo w rzeźni.</summary>
        public Wskazanie? wskazRzeznika()
        {
            bool rzeznik(Creature c) => c.owcaCel != null || c.niesieTrup != null || c.rzeznia != null || c.poTrupa != null;
            var c = sledzona(() => ludZywy.FirstOrDefault(rzeznik), rzeznik);
            return c != null ? Wskazanie.Swiat(c.x, c.y - 0.6, 1.4, "grabarz") : null;
        }

        // ------------------------------------------------------------------ droga wiernych

        public bool drogaWykopana() => sim.rytual.otwarta || (sim.planDrogi != null && Pielgrzymka.czoloDrogi(sim) < 0);

        public Wskazanie? wskazCzolaDrogi()
        {
            var i = Pielgrzymka.czoloDrogi(sim);
            if (i < 0) return wskazKopiacego();
            var w = sim.world;
            return Wskazanie.Swiat(i % w.w + 0.5, Math.Floor(i / w.w) + 0.5, 1.6, "tu kopią");
        }

        public bool mnichPrzyKamieniu()
        {
            var k = sim.world.kamien;
            return ludRoli("pobozny").Any(c => Moce.modliSie(c) && Math.Abs(c.x - (k.x + 0.5)) <= 4 && Math.Abs(c.y - k.y) <= 3);
        }

        // ------------------------------------------------------------------ wilk

        public void przywolajWilka() => Wilk.przywolaj(sim, -1);

        public Wskazanie? wskazWilka() => Wilk.wilk(sim) is { } c ? Wskazanie.Swiat(c.x, c.y - 0.5, 1.6, "wilk") : null;

        public bool wilkNaLace() => wilkPrzegnany() || (Wilk.wilk(sim) is { } c && Wilk.naLace(sim, c));

        public bool rycerzWalczy()
        {
            var wl = Wilk.wilk(sim);
            if (wl == null) return false;
            return ludZywy.Any(c => c.job == Job.FIGHT && sim.target.getOr(c.id, -1) == wl.id);
        }

        public bool wilkPrzegnany()
        {
            var wl = Wilk.wilk(sim);
            return (wl == null && Owce.stan(sim).wilkow > 0) || wl?.wilkStan == "ucieka";
        }

        // ------------------------------------------------------------------ karta losu

        /// <summary>Karta z łąki: pielgrzymi proszą o znak (czas staje, czeka na wybór).</summary>
        public void pokazKarte()
        {
            var st = sim.wydarzenia;
            if (st.biezace != null) return;
            var lud = sim.clans.FirstOrDefault(k => !k.dead && k.race == Race.GOBLIN);
            zapewnijWiare(Wydarzenia.ZNAK_LAKI_WIARA + 5);
            st.gracz = true;
            st.biezace = new Wydarzenie
            {
                rodzaj = "laka",
                tytul = "Pielgrzymi proszą o znak",
                tekst = "Wieczorem przy ognisku pielgrzymi szepczą: czy ktoś nad nimi czuwa, czy idą na darmo? Proszą o znak — choćby mały.",
                wybory = new List<Wybor>
                {
                    new Wybor { id = "objaw", tekst = "Daj im znak", skutek = "Nad obozem rozbłyśnie światło, a oddanie ludu urośnie.", wiara = Wydarzenia.ZNAK_LAKI_WIARA },
                    new Wybor { id = "milcz", tekst = "Milcz", skutek = "Nic nie kosztuje, ale oddanie ludu trochę spadnie." },
                },
                domyslny = 1, rozsadny = 0,
                cel = new CelKarty { x = cx + 4.5, y = nadTrawa, tekst = "ognisko" },
                od = sim.tick, klan = lud?.id,
            };
        }
    }
}
