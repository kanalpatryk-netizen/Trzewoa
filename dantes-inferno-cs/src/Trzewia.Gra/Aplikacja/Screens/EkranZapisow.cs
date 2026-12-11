// Ekran zapisów (11.12, prośba użytkownika): „Wczytaj zapis” z menu — spis zapisów do wybrania; „Zapisz” z menu w czasie
// gry — nowy zapis albo nadpisanie starego. Każdy zapis to karta: miniatura obrazu gry z chwili zapisu, podpis, data
// i kilka liczb (czas partii, lud, polegli, pieczęć). Wygląd jak menu i ustawienia: czarne tło, tytuł z ozdobnikami.
// Klawisze: strzałki — wybór, Enter — wczytaj / zapisz, Delete — usuń (z potwierdzeniem: domyślnie „zostaw”), Esc — wstecz.
// Przy zapisie podpis wpisuje się z klawiatury (domyślnie „Zapis N” albo stary podpis); Enter zapisuje.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Nastawy;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using static Trzewia.Nastawy.NastawyWygladUstawienia;
using static Trzewia.Rdzen.SettingsStore;
using static Trzewia.Rysunek.Ozdobnik;
using JS = Trzewia.Js.Js;

namespace Trzewia.Aplikacja
{
    public sealed class EkranZapisow : Ekran
    {
        static Typ_EKRAN_USTAWIEN U => EKRAN_USTAWIEN;
        static Styl rgba(string hex, double a) => Paleta.rgba(hex, a);
        static string S(double x) => JS.S(x);

        /// <summary>Dane wejścia: „wczytaj” albo „zapisz”.</summary>
        public sealed class Dane { public string tryb = "wczytaj"; }

        public override string nazwa => "zapisy";
        const int NAJDLUZSZY_PODPIS = 40;
        const string NOWY = "";       // id karty „Nowy zapis”

        readonly IKontekst app;
        bool zapis;                    // tryb: zapisz (true) albo wczytaj
        List<OpisZapisu> karty = new List<OpisZapisu>();
        int wybrana;
        double wejscieOd, przewin, przewinCel;
        /// <summary>Wpisywany podpis (tryb zapisu) — null, gdy nic się nie wpisuje.</summary>
        string? podpis;
        /// <summary>Pierwszy znak zastępuje cały podpis domyślny (jak zaznaczony tekst w polu).</summary>
        bool podpisZaznaczony;
        /// <summary>Zapis czekający na potwierdzenie usunięcia.</summary>
        OpisZapisu? doUsuniecia;
        /// <summary>W oknie potwierdzenia wybrane „usuń” (true) albo „zostaw” — domyślnie zostaw.</summary>
        bool usunWybrane;
        string komunikat = "";
        double komunikatOd;

        sealed class Pole { public double x, y, w, h; public int i; public string co = "karta"; }
        List<Pole> pola = new List<Pole>();
        Obszar? wstecz;

        public EkranZapisow(IKontekst app) { this.app = app; }

        EkranGry? gra => app.ekran("gra") as EkranGry;

        public override void wejdz(object? dane)
        {
            zapis = (dane as Dane)?.tryb == "zapisz";
            wejscieOd = Wydajnosc.Teraz();
            podpis = null; doUsuniecia = null; komunikat = "";
            przewin = przewinCel = 0;
            Zapisy.odswiez();
            odswiezKarty();
            wybrana = 0;
        }

        void odswiezKarty()
        {
            var lista = Zapisy.lista();
            // przy zapisie: na górze „Nowy zapis”, niżej zapisy gracza do nadpisania (autozapisu się nie nadpisuje ręcznie)
            karty = zapis
                ? new[] { new OpisZapisu { id = NOWY, nazwa = Zapisy.domyslnaNazwa(Zapisy.nowyId()), obraz = gra?.kadrWyjscia } }.Concat(lista.Where(o => !o.auto)).ToList()
                : lista;
            wybrana = Math.Max(0, Math.Min(wybrana, karty.Count - 1));
        }

        public override void krok(double dt, double teraz) { }

        // ───────────────────────────── rysunek

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            var wejscie = wygladz((teraz - wejscieOd) / U.wejscieMs);
            ctx.save();
            ctx.fillStyle = U.tlo;
            ctx.fillRect(0, 0, w, h);
            ctx.globalAlpha = wejscie;
            ctx.textBaseline = "alphabetic";
            var r = Math.Max(U.rozmiarMin, Math.Min(U.rozmiarMax, h * U.rozmiar));
            var m = Math.Max(14, h * 0.04);

            // ---- tytuł z ozdobnikami, jak w ustawieniach
            var tytul = zapis ? "Zapisz grę" : "Wczytaj zapis";
            var rt = Math.Max(U.tytulMin, Math.Min(Math.Min(U.tytulMax, h * U.tytulRozmiar), w / 9));
            var yt = Math.Max(m + rt * 0.9, h * U.tytulY);
            ctx.font = $"600 {S(rt)}px {Ink.SERIF_TYTUL}";
            ctx.textAlign = "center";
            ctx.fillStyle = U.tytulBarwa;
            ctx.fillText(tytul, w / 2, yt);
            var tw = ctx.measureText(tytul).width;
            ozdobnik(ctx, w / 2 - tw / 2 - rt * 0.3, yt - rt * 0.3, rt * 0.95, -1, U.ozdobnik, 1);
            ozdobnik(ctx, w / 2 + tw / 2 + rt * 0.3, yt - rt * 0.3, rt * 0.95, 1, U.ozdobnik, 1);

            // ---- powrót do menu
            ctx.font = $"italic {S(Math.Max(15, r * 0.75))}px {Ink.SERIF}";
            ctx.textAlign = "left";
            ctx.fillStyle = rgba(U.napis, 0.75);
            ctx.fillText(U.wstecz, m, m + r * 0.9);
            wstecz = new Obszar { x = m - 10, y = m - 8, w = ctx.measureText(U.wstecz).width + 20, h = r * 1.6 + 8 };

            // ---- karty
            pola = new List<Pole>();
            var gora = yt + rt * 0.9;
            var dol = h - m - r * 2.2;
            var kw = Math.Min(r * 30, w - 2 * m);
            var kh = Math.Max(r * 3.2, Math.Min(r * 4.6, (dol - gora) / 3.4));
            var odstep = kh + r * 0.9;
            var x0 = w / 2 - kw / 2;
            if (karty.Count == 0)
            {
                ctx.font = $"italic {S(r)}px {Ink.SERIF}";
                ctx.textAlign = "center";
                ctx.fillStyle = rgba(U.napis, 0.8);
                ctx.fillText("Nie ma jeszcze żadnego zapisu.", w / 2, (gora + dol) / 2);
            }
            else
            {
                // wybrana karta zawsze w polu widzenia; przewijanie płynne
                var wys = dol - gora;
                var yWybranej = wybrana * odstep;
                if (yWybranej - przewinCel < 0) przewinCel = yWybranej;
                if (yWybranej + kh - przewinCel > wys) przewinCel = yWybranej + kh - wys;
                przewinCel = Math.Max(0, Math.Min(przewinCel, Math.Max(0, karty.Count * odstep - r * 0.9 - wys)));
                przewin += (przewinCel - przewin) * (ustawienia.ograniczRuch ? 1 : 0.25);
                if (Math.Abs(przewinCel - przewin) < 0.5) przewin = przewinCel;
                ctx.save();
                ctx.beginPath(); ctx.rect(0, gora - 6, w, wys + 12); ctx.clip();
                for (var i = 0; i < karty.Count; i++)
                {
                    var y = gora + i * odstep - przewin;
                    if (y + kh < gora - 6 || y > dol + 6) continue;
                    rysujKarte(ctx, karty[i], i, x0, y, kw, kh, r, teraz);
                }
                ctx.restore();
                // ślad, że jest więcej niż widać
                if (przewin > 1) cien(ctx, w, gora - 6, 1);
                if (karty.Count * odstep - r * 0.9 - przewin > wys + 1) cien(ctx, w, dol + 6, -1);
            }

            // ---- podpowiedź na dole
            ctx.font = $"italic {S(Math.Max(13, r * 0.7))}px {Ink.SERIF}";
            ctx.textAlign = "center";
            ctx.fillStyle = rgba(U.napis, 0.6);
            var podp = doUsuniecia != null ? "← → — wybór · Enter — potwierdź · Esc — zostaw"
                : podpis != null ? "wpisz podpis · Enter — zapisz · Esc — anuluj"
                : zapis ? "Enter — zapisz w wybranym miejscu · Delete — usuń zapis · Esc — menu"
                : "Enter — wczytaj · Delete — usuń zapis · Esc — menu";
            ctx.fillText(podp, w / 2, h - m * 0.8);
            if (komunikat != "" && teraz - komunikatOd < 2600)
            {
                ctx.font = $"italic {S(r * 0.8)}px {Ink.SERIF}";
                ctx.fillStyle = rgba(U.napisWybrany, 0.9 * Math.Min(1, (2600 - (teraz - komunikatOd)) / 600));
                ctx.fillText(komunikat, w / 2, h - m * 0.8 - r * 1.2);
            }

            if (doUsuniecia != null) rysujPotwierdzenie(ctx, w, h, r);
            ctx.restore();
        }

        static void cien(IPlotno ctx, double w, double y, double kier)
        {
            var g = ctx.createLinearGradient(0, y, 0, y + kier * 28);
            g.addColorStop(0, "rgba(0,0,0,0.95)"); g.addColorStop(1, "rgba(0,0,0,0)");
            ctx.fillStyle = g;
            ctx.fillRect(0, Math.Min(y, y + kier * 28), w, 28);
        }

        void rysujKarte(IPlotno ctx, OpisZapisu o, int i, double x, double y, double kw, double kh, double r, double teraz)
        {
            var wybr = i == wybrana && doUsuniecia == null;
            var nowy = zapis && o.id == NOWY;
            // ramka karty: cienka kreska; wybrana — jaśniejsza, z poświatą
            ctx.save();
            if (wybr)
            {
                var puls = ustawienia.oddech && !ustawienia.ograniczRuch ? 0.8 + 0.2 * Math.Sin(teraz * 0.003) : 1;
                ctx.shadowColor = $"rgba({U.poswiata},{S(0.55 * puls)})";
                ctx.shadowBlur = r * 0.6;
            }
            ctx.fillStyle = wybr ? "rgba(255,246,232,0.06)" : "rgba(255,246,232,0.025)";
            ctx.fillRect(x, y, kw, kh);
            ctx.strokeStyle = wybr ? rgba(U.ozdobnikWybrany, 0.85) : rgba(U.ozdobnik, 0.45);
            ctx.lineWidth = wybr ? 1.4 : 1;
            ctx.strokeRect(x + 0.5, y + 0.5, kw - 1, kh - 1);
            ctx.restore();

            // miniatura: 16:9 w lewej części karty, obraz dopasowany i przycięty do okienka
            var p = Math.Max(4, r * 0.32);
            double mh = kh - 2 * p, mw = mh * 16 / 9, mx = x + p, my = y + p;
            ctx.fillStyle = "#0b0908";
            ctx.fillRect(mx, my, mw, mh);
            var img = Zapisy.miniatura(o);
            if (img != null)
            {
                double k = Math.Max(mw / img.width, mh / img.height), sw = mw / k, sh = mh / k;
                ctx.drawImage(img, (img.width - sw) / 2, (img.height - sh) / 2, sw, sh, mx, my, mw, mh);
            }
            else
            {
                ctx.font = $"italic {S(r * 0.65)}px {Ink.SERIF}";
                ctx.textAlign = "center";
                ctx.fillStyle = rgba(U.wartoscCicha, 1);
                ctx.fillText(nowy ? "obraz z chwili zapisu" : "bez obrazu", mx + mw / 2, my + mh / 2 + r * 0.2);
            }
            ctx.strokeStyle = rgba(U.ozdobnik, wybr ? 0.8 : 0.5);
            ctx.lineWidth = 1;
            ctx.strokeRect(mx + 0.5, my + 0.5, mw - 1, mh - 1);

            // podpis, data, liczby
            var tx = mx + mw + r * 0.9;
            var szer = x + kw - p - tx;
            ctx.textAlign = "left";
            var edytowana = podpis != null && i == wybrana;
            var nazwa = edytowana ? podpis! : nowy ? "Nowy zapis" : o.nazwa;
            ctx.font = $"{S(r * 1.1)}px {Ink.SERIF_TYTUL}";
            ctx.fillStyle = wybr ? U.napisWybrany : rgba(U.tytulBarwa, 0.92);
            var yN = y + p + r * 1.15;
            ctx.fillText(nazwa, tx, yN, szer);
            if (edytowana)
            {
                // pole podpisu: zaznaczony tekst domyślny pod jasnym tłem, kursor mruga
                var nw = Math.Min(szer, ctx.measureText(nazwa).width);
                if (podpisZaznaczony && nazwa != "") { ctx.fillStyle = "rgba(255,236,210,0.16)"; ctx.fillRect(tx - 2, yN - r * 1.0, nw + 4, r * 1.3); }
                if (Math.Floor(teraz / 530) % 2 == 0) { ctx.fillStyle = U.napisWybrany; ctx.fillRect(tx + nw + 2, yN - r * 0.95, Math.Max(1.2, r * 0.07), r * 1.2); }
                ctx.strokeStyle = rgba(U.ozdobnikWybrany, 0.6); ctx.lineWidth = 1;
                ctx.beginPath(); ctx.moveTo(tx, yN + r * 0.28); ctx.lineTo(tx + szer, yN + r * 0.28); ctx.stroke();
            }
            ctx.font = $"italic {S(r * 0.8)}px {Ink.SERIF}";
            ctx.fillStyle = rgba(U.napis, wybr ? 0.95 : 0.8);
            var kiedy = nowy ? (edytowana ? $"zapisze się jako: {Zapisy.domyslnaNazwa(Zapisy.nowyId())}, jeśli zostawisz puste" : "nowe miejsce na zapis")
                : edytowana ? $"nadpisze zapis z: {Zapisy.data(o.data)}"
                : (o.auto ? "autozapis · " : "") + Zapisy.data(o.data);
            ctx.fillText(kiedy, tx, yN + r * 1.25, szer);
            if (!nowy && (o.tick > 0 || o.koniec))
            {
                ctx.font = $"{S(r * 0.72)}px {Ink.SERIF}";
                ctx.fillStyle = rgba(U.wartoscCicha, 1);
                var liczby = o.koniec ? $"partia skończona · {Zapisy.czas(o.tick)}"
                    : $"{Zapisy.czas(o.tick)} gry · lud {S(o.lud)} · poległych {S(o.poleglych)} · pieczęć {S(o.pieczec)}%";
                ctx.fillStyle = rgba(U.napis, 0.62);
                ctx.fillText(liczby, tx, yN + r * 2.35, szer);
            }
            pola.Add(new Pole { x = x, y = y, w = kw, h = kh, i = i });

            // usuń — mały napis w prawym górnym rogu wybranej karty (nie przy „Nowy zapis”)
            if (wybr && !nowy && podpis == null)
            {
                ctx.font = $"italic {S(r * 0.68)}px {Ink.SERIF}";
                ctx.textAlign = "right";
                ctx.fillStyle = rgba(U.napis, 0.7);
                var uw = ctx.measureText("usuń").width;
                ctx.fillText("usuń", x + kw - p, y + p + r * 0.75);
                pola.Add(new Pole { x = x + kw - p - uw - 8, y = y + p - r * 0.2, w = uw + 16, h = r * 1.3, i = i, co = "usun" });
            }
        }

        void rysujPotwierdzenie(IPlotno ctx, double w, double h, double r)
        {
            var o = doUsuniecia!;
            ctx.fillStyle = "rgba(0,0,0,0.72)";
            ctx.fillRect(0, 0, w, h);
            var tekst = $"Usunąć zapis „{o.nazwa}”?";
            ctx.font = $"{S(r * 1.1)}px {Ink.SERIF_TYTUL}";
            var bw = Math.Max(ctx.measureText(tekst).width + r * 4, r * 18);
            double bh = r * 5, bx = w / 2 - bw / 2, by = h / 2 - bh / 2;
            ctx.fillStyle = "#0a0908";
            ctx.fillRect(bx, by, bw, bh);
            ctx.strokeStyle = rgba(U.ozdobnikWybrany, 0.7);
            ctx.lineWidth = 1.2;
            ctx.strokeRect(bx + 0.5, by + 0.5, bw - 1, bh - 1);
            ctx.textAlign = "center";
            ctx.fillStyle = U.napisWybrany;
            ctx.fillText(tekst, w / 2, by + r * 1.9);
            ctx.font = $"italic {S(r * 0.8)}px {Ink.SERIF}";
            ctx.fillStyle = rgba(U.napis, 0.85);
            ctx.fillText("Tego nie da się cofnąć.", w / 2, by + r * 2.95);
            // tak / nie
            ctx.font = $"{S(r)}px {Ink.SERIF}";
            double yo = by + r * 4.2, odst = r * 4;
            foreach (var (etykieta, dx, co) in new[] { ("usuń", -odst / 2, "tak"), ("zostaw", odst / 2, "nie") })
            {
                var sw = ctx.measureText(etykieta).width;
                var wybr = (co == "tak") == usunWybrane;
                ctx.save();
                if (wybr) { ctx.shadowColor = $"rgba({U.poswiata},0.7)"; ctx.shadowBlur = r * 0.5; }
                ctx.fillStyle = wybr ? U.napisWybrany : rgba(U.napis, 0.7);
                ctx.fillText(etykieta, w / 2 + dx, yo);
                ctx.restore();
                pola.Add(new Pole { x = w / 2 + dx - sw / 2 - 12, y = yo - r * 1.1, w = sw + 24, h = r * 1.6, co = co });
            }
        }

        // ───────────────────────────── działanie

        void wybierz(int i)
        {
            if (i < 0 || i >= karty.Count) return;
            wybrana = i;
            var o = karty[i];
            app.gesty.klik();
            if (!zapis)
            {
                // wczytanie: gra bierze ten zapis (skończona partia — od razu kronika)
                app.idz("gra", "wczytaj:" + o.id);
                return;
            }
            // zapis: najpierw podpis — domyślny zaznaczony, pierwszy znak go zastępuje
            podpis = o.id == NOWY ? Zapisy.domyslnaNazwa(Zapisy.nowyId()) : o.nazwa;
            podpisZaznaczony = true;
        }

        void zapiszTeraz()
        {
            var g = gra;
            if (g == null || !g.moznaZapisac) { podpis = null; komunikat = "Teraz nie ma czego zapisać."; komunikatOd = Wydajnosc.Teraz(); return; }
            var o = karty[wybrana];
            var id = o.id == NOWY ? Zapisy.nowyId() : o.id;
            var nazwa = string.IsNullOrWhiteSpace(podpis) ? Zapisy.domyslnaNazwa(id) : podpis!.Trim();
            podpis = null;
            if (Zapisy.zapisz(g.sim, id, nazwa, g.kadrWyjscia ?? g.miniatura()))
            {
                app.gesty.klik();
                app.idz("menu", new EkranMenu.Dane { komunikat = $"Zapisano: {nazwa}." });
            }
            else { komunikat = "Nie udało się zapisać — sprawdź miejsce na dysku."; komunikatOd = Wydajnosc.Teraz(); app.gesty.odmowa(); }
        }

        void usunTeraz()
        {
            var o = doUsuniecia;
            doUsuniecia = null;
            if (o == null) return;
            if (Zapisy.usun(o.id)) { komunikat = $"Usunięto: {o.nazwa}."; app.gesty.klik(); }
            else { komunikat = "Nie udało się usunąć zapisu."; app.gesty.odmowa(); }
            komunikatOd = Wydajnosc.Teraz();
            odswiezKarty();
        }

        void doUsuniecia_(int i)
        {
            if (i < 0 || i >= karty.Count) return;
            if (zapis && karty[i].id == NOWY) return;
            wybrana = i;
            doUsuniecia = karty[i];
            usunWybrane = false;
        }

        public override void dotyk(Wskaznik e, Faza faza)
        {
            bool w(Obszar? o) => o is { } q && e.clientX >= q.x && e.clientX <= q.x + q.w && e.clientY >= q.y && e.clientY <= q.y + q.h;
            var pole = pola.LastOrDefault(p => e.clientX >= p.x && e.clientX <= p.x + p.w && e.clientY >= p.y && e.clientY <= p.y + p.h);
            if (doUsuniecia != null)
            {
                if (faza == Faza.ruch && pole?.co is "tak" or "nie") { usunWybrane = pole.co == "tak"; return; }
                if (faza != Faza.dol) return;
                if (pole?.co == "tak") usunTeraz();
                else { doUsuniecia = null; app.gesty.klik(); }
                return;
            }
            if (faza == Faza.dol && w(wstecz)) { wroc(); return; }
            if (pole == null) return;
            if (podpis != null)
            {
                // klik w kartę z polem podpisu — zapisz; w inną — porzuć wpisywanie i wybierz ją
                if (faza == Faza.dol) { if (pole.i == wybrana) zapiszTeraz(); else { podpis = null; wybrana = pole.i; } }
                return;
            }
            if (faza == Faza.ruch) { wybrana = pole.i; return; }
            if (faza == Faza.dol)
            {
                if (pole.co == "usun") doUsuniecia_(pole.i);
                else wybierz(pole.i);
            }
        }

        public override void kolko(Kolko e)
        {
            if (karty.Count == 0 || podpis != null || doUsuniecia != null) return;
            var kier = Math.Sign(e.deltaY);
            if (kier != 0) wybrana = Math.Max(0, Math.Min(karty.Count - 1, wybrana + kier));
        }

        void wroc()
        {
            app.gesty.klik();
            app.idz("menu");
        }

        public override void klawisz(Akcja? akcja, Klawisz e)
        {
            if (doUsuniecia != null)
            {
                if (e.key is "ArrowLeft" or "ArrowRight" or "Tab") { usunWybrane = !usunWybrane; return; }
                if (e.key == "Enter" || e.key == " ") { if (usunWybrane) usunTeraz(); else doUsuniecia = null; return; }
                if (e.key is "t" or "T" or "Delete") usunTeraz();
                else if (e.key is "Escape" or "n" or "N" or "Backspace") doUsuniecia = null;
                return;
            }
            if (podpis != null)
            {
                // wpisywanie podpisu: klawisze to litery, nie skróty gry
                if (e.key == "Enter") { zapiszTeraz(); return; }
                if (e.key == "Escape") { podpis = null; return; }
                if (e.key == "Backspace") { podpis = podpisZaznaczony ? "" : podpis.Length > 0 ? podpis.Substring(0, podpis.Length - 1) : ""; podpisZaznaczony = false; return; }
                if (e.key == "Delete") { podpis = ""; podpisZaznaczony = false; return; }
                if (e.ctrlKey || e.altKey && !char.IsLetter(e.key.Length > 0 ? e.key[0] : ' ')) return;
                if (e.key.Length == 1 && !char.IsControl(e.key[0]) || e.key.Length == 2 && char.IsSurrogatePair(e.key, 0))
                {
                    if (podpisZaznaczony) { podpis = ""; podpisZaznaczony = false; }
                    if (podpis.Length < NAJDLUZSZY_PODPIS) podpis += e.key;
                }
                else if (e.key is "ArrowLeft" or "ArrowRight" or "Home" or "End") podpisZaznaczony = false;
                return;
            }
            if (e.key == "ArrowDown") { if (karty.Count > 0) wybrana = (wybrana + 1) % karty.Count; return; }
            if (e.key == "ArrowUp") { if (karty.Count > 0) wybrana = (wybrana - 1 + karty.Count) % karty.Count; return; }
            if (e.key == "PageDown") { wybrana = Math.Min(karty.Count - 1, wybrana + 3); return; }
            if (e.key == "PageUp") { wybrana = Math.Max(0, wybrana - 3); return; }
            if (e.key == "Home") { wybrana = 0; return; }
            if (e.key == "End") { wybrana = Math.Max(0, karty.Count - 1); return; }
            if (e.key == "Enter" || e.key == " ") { wybierz(wybrana); return; }
            if (e.key == "Delete") { doUsuniecia_(wybrana); return; }
            if (akcja == Akcja.menu || e.key == "Backspace") wroc();
        }
    }
}
