// Ekran ładowania: etap biegnie na początku kroku po klatce, która pokazała jego nazwę — klatka pokazuje nazwę etapu,
// potem etap się wykonuje, potem następna klatka bierze kolejny.
//
// (11.12) Prośba użytkownika — wygląd obecnego UI zamiast przekroju góry z rdzeniem z pierwszych wersji: czarne tło
// i logo jak w menu, pod nim cienka kreska postępu z ozdobnikami, nazwa etapu kursywą i procent.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using static Trzewia.Nastawy.NastawyEkran;
using static Trzewia.Nastawy.NastawyWygladMenu;
using static Trzewia.Rdzen.SettingsStore;
using JS = Trzewia.Js.Js;
using JsMath = Trzewia.Js.JsMath;

namespace Trzewia.Aplikacja
{
    /// <summary>Jeden krok ładowania: napis dla gracza i robota.</summary>
    public sealed class Etap { public string nazwa = ""; public Action zrob = () => { }; }

    /// <summary>
    /// Ekran ładowania. Najpierw mierzy ekran i ustawia skalę (to robi App przy starcie),
    /// potem po jednym etapie na klatkę: kroje pisma, krąg, ekrany, ryciny, tablice. Na nic nie czeka: zwykle
    /// w ogóle go nie widać, bo przez całe ładowanie leci nad nim film intro.
    /// </summary>
    public sealed class EkranLadowania : Ekran
    {
        static string S(double x) => JS.S(x);

        public override string nazwa => "ladowanie";
        int zrobione;
        string biezacy = "";
        bool pracuje;
        Etap? oczekujacy;
        double start;
        double koniecOd;
        string blad = "";
        readonly IKontekst app;
        readonly List<Etap> etapy;
        readonly Action potem;
        readonly Func<bool>? zaslona;

        /// <summary>
        /// `zaslona` — póki zwraca true, coś zasłania ekran (film intro): ładowanie idzie pod spodem i gra
        /// nie przechodzi dalej. Gdy zasłona zniknie, a wszystko gotowe — od razu menu.
        /// </summary>
        public EkranLadowania(IKontekst app, List<Etap> etapy, Action potem, Func<bool>? zaslona = null)
        {
            this.app = app; this.etapy = etapy; this.potem = potem; this.zaslona = zaslona;
        }

        public override void wejdz(object? dane) { start = Wydajnosc.Teraz(); }

        /// <summary>Ułamek postępu 0..1.</summary>
        double postep => etapy.Count > 0 ? (double)zrobione / etapy.Count : 1;

        public override void krok(double dt, double teraz)
        {
            if (blad != "") return;
            // etap zaplanowany w poprzedniej klatce (po jej narysowaniu)
            if (oczekujacy != null)
            {
                var e0 = oczekujacy; oczekujacy = null;
                try { e0.zrob(); zrobione++; pracuje = false; }
                catch (Exception err) { blad = $"{e0.nazwa}: {err.Message}"; Dziennik.Pisz($"ładowanie — {blad}\n{err}"); return; }
                // następny etap rusza dopiero w kolejnej klatce
                return;
            }
            if (zrobione >= etapy.Count)
            {
                // gotowe: po intro prosto do menu; bez intro nie znikamy szybciej niż minimalny czas
                // i dajemy chwilę na wygaszenie
                if (zaslona != null) { if (!zaslona()) potem(); return; }
                if (koniecOd == 0) koniecOd = Math.Max(teraz, start + LADOWANIE.minCzasMs);
                if (teraz >= koniecOd + LADOWANIE.wygaszenieMs) potem();
                return;
            }
            if (pracuje) return;
            // jeden etap na klatkę: ekran zdąży się narysować, a pasek naprawdę idzie
            var e = etapy[zrobione];
            biezacy = e.nazwa;
            pracuje = true;
            oczekujacy = e;
        }

        IObraz? logo;
        IPlotno? logoBarwne;

        public override void rysuj(IPlotno ctx, double w, double h, double teraz)
        {
            var M = MENU;
            ctx.save();
            ctx.fillStyle = M.tlo;
            ctx.fillRect(0, 0, w, h);
            var wyg = koniecOd != 0 ? Math.Max(0, Math.Min(1, (teraz - koniecOd) / LADOWANIE.wygaszenieMs)) : 0;
            var alfa = 1 - wyg;
            var k = Math.Min(w, h);
            ctx.globalAlpha = alfa;

            // logo jak w menu (do wczytania — tytuł pismem)
            logo ??= Plotno.Wczytaj("grafika/menu/logo-trzewia.png");
            if (logoBarwne == null && logo.complete && logo.width > 0) logoBarwne = EkranMenu.zabarw(logo, M.logoBarwa);
            double lh = Math.Min(h * 0.42, w * 0.5 * (logo.width > 0 ? (double)logo.height / logo.width : 0.6));
            double ly = h * 0.44 - lh * 0.55;
            if (logoBarwne != null)
            {
                var lw = lh * logoBarwne.width / logoBarwne.height;
                ctx.drawImage(logoBarwne, w / 2 - lw / 2, ly, lw, lh);
            }
            else
            {
                var rt = Math.Max(26, Math.Min(96, Math.Min(w / 10, h / 7)));
                ctx.font = $"600 {S(rt)}px {Ink.SERIF_TYTUL}";
                ctx.textAlign = "center"; ctx.fillStyle = M.logoBarwa;
                ctx.fillText(LADOWANIE.tytul, w / 2, ly + lh * 0.6);
            }

            // kreska postępu z ozdobnikami na końcach
            var gotowe = zrobione >= etapy.Count;
            var plynny = Math.Min(postep + (pracuje ? 0.5 / Math.Max(1, etapy.Count) : 0), 1);
            double ky = ly + lh + Math.Max(28, k * 0.07), kw = Math.Min(w * 0.42, 460), kx = w / 2 - kw / 2;
            var oz = Math.Max(14, k * 0.03);
            Ozdobnik.ozdobnik(ctx, kx - oz * 0.5, ky, oz, -1, M.napis, 0.8);
            Ozdobnik.ozdobnik(ctx, kx + kw + oz * 0.5, ky, oz, 1, M.napis, 0.8);
            ctx.fillStyle = Paleta.rgba(M.napis, 0.22);
            ctx.fillRect(kx, ky - 0.5, kw, 1);
            ctx.fillStyle = Paleta.rgba(M.napisWybrany, 0.9);
            ctx.fillRect(kx, ky - 1, kw * plynny, 2);
            if (!gotowe)
            {
                var g = ctx.createRadialGradient(kx + kw * plynny, ky, 0, kx + kw * plynny, ky, oz * 0.6);
                g.addColorStop(0, Paleta.rgba(M.napisWybrany, 0.5 + 0.3 * JsMath.Sin(teraz * 0.01)));
                g.addColorStop(1, Paleta.rgba(M.napisWybrany, 0));
                ctx.fillStyle = g; ctx.fillRect(kx + kw * plynny - oz, ky - oz, oz * 2, oz * 2);
            }

            // napis etapu i procent
            var rozm = Math.Max(13, Math.Min(22, k / 32));
            ctx.textAlign = "center";
            ctx.font = $"italic {S(rozm)}px {Ink.SERIF}";
            ctx.fillStyle = blad != "" ? "#c8574a" : Paleta.rgba(M.napis, 0.95);
            var napis = blad != "" ? blad : (gotowe ? LADOWANIE.gotowe : $"{biezacy}…");
            ctx.fillText(napis, w / 2, ky + rozm * 2.1, w * 0.86);
            ctx.font = $"{S(rozm * 0.75)}px {Ink.SERIF}";
            ctx.fillStyle = Paleta.rgba(M.napis, 0.5);
            var skala = JS.ToFixed(ekran.skala, 2).Replace(".", ",");
            // rozmiar okna w pikselach = piksele logiczne × skala
            ctx.fillText($"{S(Math.Floor(postep * 100 + 0.5))}% · ekran {S(Math.Floor(w * ekran.skala + 0.5))}×{S(Math.Floor(h * ekran.skala + 0.5))} · skala {skala}", w / 2, ky + rozm * 3.5, w * 0.86);
            ctx.restore();
        }
    }
}
