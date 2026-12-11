// Atlas z menu: te same tablice, co w grze (OknoAtlasu) — na czarnym tle, jak Ustawienia.
using System;
using Trzewia.Atlas;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using static Trzewia.Nastawy.NastawyWygladAtlas;

namespace Trzewia.Aplikacja
{
    public sealed class EkranBestiariusza : Ekran
    {
        public override string nazwa => "bestiariusz";
        readonly OknoAtlasu okno = new OknoAtlasu { wstecz = ATLAS.wsteczMenu };
        string strona = "";
        readonly IKontekst app;

        public EkranBestiariusza(IKontekst app) { this.app = app; }

        public override void wejdz(object? dane) { okno.otworzAtlas(); strona = okno.strona; app.gesty.kartka(); }

        public override void krok(double dt, double teraz)
        {
            // zamknięte okno atlasu to powrót do menu
            if (!okno.otwarte) { app.idz("menu"); return; }
            if (okno.strona != strona) { strona = okno.strona; app.gesty.kartka(); }
        }

        public override void rysuj(IPlotno ctx, double w, double h, double teraz) => okno.rysuj(ctx, w, h, teraz, false);

        public override void kolko(Kolko e) => okno.kolko(e.deltaY);

        public override void dotyk(Wskaznik e, Faza faza)
        {
            if (faza == Faza.ruch) okno.ruch(e.clientX, e.clientY);
            else if (faza == Faza.dol) okno.dotyk(e.clientX, e.clientY);
        }

        public override void klawisz(Akcja? akcja, Klawisz e)
        {
            if (akcja == Akcja.menu && e.key != "Escape") { app.idz("menu"); return; }
            okno.klawisz(e.key);
        }
    }
}
