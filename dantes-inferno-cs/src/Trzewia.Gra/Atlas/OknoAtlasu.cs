// Atlas — tablice o tym, jak działa krąg (treść: Tablice.cs). Odkrywa się je w grze, a atlas pamięta je między partiami.
//
// (11.12) Prośba użytkownika: „zajmij się atlasem, zmodernizuj go pod wygląd aktualnego UI”. Atlas wygląda jak reszta gry:
// - tło jak w menu i w Ustawieniach (czarne; nad grą — przyciemniony świat), u góry tytuł z ozdobnikami, w rogu powrót,
//   pod tytułem działy atlasu;
// - pośrodku otwarta księga z nadpalonego pergaminu w skórzanej oprawie — ta sama, co księga ludu (Ksiega.ksiegaAtlasu);
// - na lewej karcie spis tablic działu (nieodkryte przygaszone), na prawej wybrana tablica: nagłówek czerwienią rubryk,
//   łaciński podpis, rycina w ciemnym polu ze złotą ramką, opis atramentem i kursywą — kiedy z tego korzystać.
using System;
using System.Collections.Generic;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Rysunek;
using static Trzewia.Nastawy.NastawyWygladAtlas;
using static Trzewia.Rysunek.Ksiega;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Atlas
{
    /// <summary>
    /// Które tablice gracz już odkrył — pamiętane między partiami, bo atlas to wiedza gracza, nie jednej partii. Nowe
    /// odkrycia czekają w kolejce na pokazanie.
    /// </summary>
    public sealed class Odkrycia
    {
        /// <summary>Plik gracza (nazwa została po dawnych wersjach — dzięki temu odkrycia graczy przetrwały).</summary>
        readonly string PLIK;
        readonly List<string> znane = new List<string>();
        /// <summary>Odkryte w tej sesji, jeszcze niepokazane.</summary>
        public readonly List<string> kolejka = new List<string>();
        /// <summary>Odkryte po cichu, a gracz jeszcze nie zajrzał do atlasu — przycisk świeci.</summary>
        public int niezobaczone;

        public Odkrycia(string plik)
        {
            PLIK = plik;
            try
            {
                var raw = Gospodarz.Pliki.Czytaj(PLIK);
                if (raw != null && Json.Czytaj(raw) is List<object?> l) foreach (var x in l) if (x is string s && !znane.Contains(s)) znane.Add(s);
            }
            catch { /* bez plików gracza: atlas żyje tylko w tej sesji */ }
        }

        public bool zna(string id) => znane.Contains(id);

        public int ile => Tablice.TABLICE.Count(t => znane.Contains(t.id));

        /// <summary>Odkrywa tablicę; zwraca true, gdy to naprawdę nowość.</summary>
        public bool odkryj(string id, bool pokaz = true)
        {
            if (znane.Contains(id) || !Tablice.TABLICE.Any(t => t.id == id)) return false;
            znane.Add(id);
            if (pokaz) kolejka.Add(id);
            else niezobaczone++;
            zapisz();
            return true;
        }

        void zapisz()
        {
            try { Gospodarz.Pliki.Zapisz(PLIK, Json.Pisz(znane.Cast<object?>().ToList())); } catch { /* bez pamięci */ }
        }

        static Odkrycia? gracza;
        /// <summary>Odkrycia gracza.</summary>
        public static Odkrycia odkrycia => (gracza ??= new Odkrycia("atlas-krag.json"));
    }

    /// <summary>Pole okna atlasu do kliknięcia.</summary>
    public sealed class PoleTablicy
    {
        public string akcja = ""; public double x, y, w, h;
        public bool zawiera(double px, double py) => px >= x && px <= x + w && py >= y && py <= y + h;
    }

    /// <summary>Okno atlasu nad grą albo w menu. Świat pod spodem stoi, dopóki okno jest otwarte.</summary>
    public sealed class OknoAtlasu
    {
        /// <summary>Podmienia {ile} i {z} w napisie.</summary>
        public static string zLiczbami(string tekst, double ile, double z) => ZamienPierwsze(ZamienPierwsze(tekst, "{ile}", Js.Js.S(ile)), "{z}", Js.Js.S(z));
        static string ZamienPierwsze(string s, string a, string b) { var i = s.IndexOf(a, StringComparison.Ordinal); return i < 0 ? s : s.Substring(0, i) + b + s.Substring(i + a.Length); }
        static string S(double v) => Js.Js.S(v);
        static Styl rgba(string hex, double a) => Paleta.rgba(hex, a);
        static Odkrycia odkrycia => Odkrycia.odkrycia;

        /// <summary>'zamkniete' | 'tablica' (otwarty sam na jednej tablicy, np. świeżo odkrytej) | 'atlas'</summary>
        public string tryb = "zamkniete";
        /// <summary>Napis powrotu w lewym górnym rogu (w menu — „‹ menu”).</summary>
        public string wstecz = ATLAS.wsteczGra;
        string grupa = "", id = "";
        /// <summary>Atlas otworzył się sam na świeżo odkrytej tablicy.</summary>
        bool nowa;
        double kolkoSuma;
        List<PoleTablicy> pola = new List<PoleTablicy>();
        (double x, double y) kursor = (-1e9, -1e9);
        /// <summary>Prostokąt księgi (z oprawą) — dotknięcie poza nim i poza polami zamyka okno.</summary>
        PoleTablicy ksiega = new PoleTablicy();

        public bool otwarte => tryb != "zamkniete";

        /// <summary>Co teraz leży na stole — zmiana to przewrócona karta, a karta ma swój szelest.</summary>
        public string strona => otwarte ? $"tablica:{id}" : tryb;

        static List<Tablica> wGrupie(string g) => Tablice.TABLICE.Where(t => t.grupa == g).ToList();
        static string[] GRUPY => ATLAS.grupy.Where(g => Tablice.TABLICE.Any(t => t.grupa == g)).ToArray();

        void wybierz(Tablica t) { if (t.id != id) nowa = false; id = t.id; grupa = t.grupa; }

        /// <summary>Dział `g`, w nim pierwsza odkryta tablica (albo pierwsza w ogóle).</summary>
        void wybierzGrupe(string g)
        {
            var lista = wGrupie(g);
            if (lista.Count == 0) return;
            wybierz(lista.FirstOrDefault(t => odkrycia.zna(t.id)) ?? lista[0]);
        }

        static string pierwszaGrupa() => GRUPY.FirstOrDefault(g => wGrupie(g).Any(t => odkrycia.zna(t.id))) ?? GRUPY[0];

        public void otworzTablice(string idT, bool nowaT = false)
        {
            var t = Tablice.tablica(idT);
            if (t == null) return;
            wybierz(t); nowa = nowaT; tryb = "tablica";
        }

        public void otworzAtlas()
        {
            tryb = "atlas"; nowa = false; odkrycia.niezobaczone = 0;
            if (Tablice.tablica(id) == null) wybierzGrupe(pierwszaGrupa());
        }

        public void zamknij() { tryb = "zamkniete"; nowa = false; }

        /// <summary>O `krok` tablic dalej w dziale (bez zawijania).</summary>
        void przesun(int krok)
        {
            var lista = wGrupie(grupa);
            var i = lista.FindIndex(t => t.id == id);
            var j = Math.Max(0, Math.Min(lista.Count - 1, i + krok));
            if (j != i && j >= 0) wybierz(lista[j]);
        }

        /// <summary>O `krok` działów dalej (z zawijaniem).</summary>
        void przesunGrupe(int krok)
        {
            var g = GRUPY;
            var i = Array.IndexOf(g, grupa);
            wybierzGrupe(g[((i + krok) % g.Length + g.Length) % g.Length]);
        }

        // ------------------------------------------------------------------ rysunek

        public void rysuj(IPlotno ctx, double w, double h, double teraz, bool tlo = true)
        {
            var A = ATLAS;
            pola = new List<PoleTablicy>();
            if (!otwarte) return;
            if (Tablice.tablica(id) == null) wybierzGrupe(pierwszaGrupa());
            ctx.save();
            if (tlo) { ctx.fillStyle = Barwa.Rgba(0, 0, 0, A.tloAlfa); ctx.fillRect(0, 0, w, h); }
            else { ctx.fillStyle = A.tlo; ctx.fillRect(0, 0, w, h); }
            ctx.textBaseline = "alphabetic";
            var r = Math.Max(A.rozmiarMin, Math.Min(A.rozmiarMax, h * A.rozmiar));
            var m = Math.Max(12, h * 0.035);

            // ---- tytuł z ozdobnikami, jak w Ustawieniach
            var rt = Math.Max(A.tytulMin, Math.Min(Math.Min(A.tytulMax, h * A.tytulRozmiar), w / 9));
            var yt = m + rt * 0.85;
            ctx.font = $"600 {S(rt)}px {Ink.SERIF_TYTUL}";
            ctx.textAlign = "center";
            ctx.fillStyle = A.tytulBarwa;
            ctx.fillText(A.tytul, w / 2, yt);
            var tw = ctx.measureText(A.tytul).width;
            Ozdobnik.ozdobnik(ctx, w / 2 - tw / 2 - rt * 0.3, yt - rt * 0.3, rt * 0.95, -1, A.ozdobnik, 1);
            Ozdobnik.ozdobnik(ctx, w / 2 + tw / 2 + rt * 0.3, yt - rt * 0.3, rt * 0.95, 1, A.ozdobnik, 1);

            // ---- powrót
            ctx.font = $"italic {S(Math.Max(14, r * 0.75))}px {Ink.SERIF}";
            ctx.textAlign = "left";
            var ww = ctx.measureText(wstecz).width;
            var pw = new PoleTablicy { akcja = "zamknij", x = m - 10, y = m - 8, w = ww + 20, h = r * 1.6 + 8 };
            ctx.fillStyle = rgba(pw.zawiera(kursor.x, kursor.y) ? A.napisWybrany : A.napis, 0.85);
            ctx.fillText(wstecz, m, m + r * 0.9);
            pola.Add(pw);

            // ---- pod tytułem: postęp albo „nowa tablica”
            var yp = yt + rt * 0.62;
            var rp = Math.Max(12, r * 0.62);
            ctx.font = $"italic {S(rp)}px {Ink.SERIF}";
            ctx.textAlign = "center";
            if (nowa)
            {
                ctx.fillStyle = Barwa.Rgba(255, 236, 210, 0.7 + 0.3 * JsM.Sin(teraz * 0.004));
                ctx.fillText(A.nowaTablica, w / 2, yp);
            }
            else
            {
                ctx.fillStyle = rgba(A.napis, 0.8);
                ctx.fillText(zLiczbami(A.postep, odkrycia.ile, Tablice.TABLICE.Length), w / 2, yp);
            }

            // ---- działy
            var yd = yp + r * 1.75;
            rysujDzialy(ctx, w, yd, r, m);

            // ---- księga
            var waski = w < 760;
            var yh = h - m * 0.7;
            double gora = yd + r * 0.95 + A.oprawa, dol = yh - r * 1.2 - A.oprawa;
            var kh = Math.Max(120, dol - gora);
            var kw = Math.Min(Math.Min(A.ksiegaMax, w - m * 2 - A.oprawa * 2), kh * A.stronaProporcje * 2);
            // na wąskim, wysokim ekranie księga nie rośnie w słup: najwyżej trochę wyższa niż jej proporcje
            var khMax = kw / 2 / A.stronaProporcje * 1.2;
            if (kh > khMax) { gora += (kh - khMax) * 0.4; kh = khMax; }
            var k = new Obszar(Math.Round((w - kw) / 2), Math.Round(gora), Math.Round(kw), Math.Round(kh));
            ksiega = new PoleTablicy { akcja = "ksiega", x = k.x - A.oprawa, y = k.y - A.oprawa, w = k.w + A.oprawa * 2, h = k.h + A.oprawa * 2 };
            ksiegaAtlasu(ctx, k, A.oprawa);
            // wnętrze kart: z dala od nadpalonych brzegów i od grzbietu
            double pol = k.w / 2, grzbiet = Math.Max(14, k.w * 0.03), brzeg = Math.Max(16, k.w * 0.045), gk = Math.Max(12, k.h * 0.06), dk = Math.Max(12, k.h * 0.065);
            var L = new Obszar(k.x + brzeg, k.y + gk, pol - brzeg - grzbiet, k.h - gk - dk);
            var P = new Obszar(k.x + pol + grzbiet, k.y + gk, pol - brzeg - grzbiet, k.h - gk - dk);
            var nag = Math.Max(15, Math.Min(30, k.h * 0.048));
            stronaSpisu(ctx, L, nag);
            stronaTablicy(ctx, P, nag, teraz);

            // ---- podpowiedź pod księgą
            ctx.font = $"italic {S(Math.Max(12, r * 0.55))}px {Ink.SERIF}";
            ctx.textAlign = "center";
            ctx.fillStyle = rgba(A.napisCichy, 1);
            ctx.fillText(waski ? A.podpowiedzWaska : A.podpowiedz, w / 2, yh);
            ctx.restore();
        }

        /// <summary>Działy w rzędzie pod tytułem: wybrany jasny i podkreślony, pod wskaźnikiem jaśnieje.</summary>
        void rysujDzialy(IPlotno ctx, double w, double y, double r, double m)
        {
            var A = ATLAS;
            var g = GRUPY;
            var rd = r * 0.8;
            ctx.font = $"{S(rd)}px {Ink.SERIF_TYTUL}";
            var odstep = rd * 1.9;
            var szer = g.Select(x => ctx.measureText(Tablice.NAZWY_GRUP[x]).width).ToArray();
            var cala = szer.Sum() + odstep * (g.Length - 1);
            var maxW = w - m * 2;
            if (cala > maxW)
            {
                var s = maxW / cala; rd *= s; odstep *= s; cala = maxW;
                ctx.font = $"{S(rd)}px {Ink.SERIF_TYTUL}";
                szer = g.Select(x => ctx.measureText(Tablice.NAZWY_GRUP[x]).width).ToArray();
            }
            ctx.textAlign = "left";
            var x0 = w / 2 - cala / 2;
            for (int i = 0; i < g.Length; i++)
            {
                var pole = new PoleTablicy { akcja = "grupa:" + g[i], x = x0 - odstep * 0.4, y = y - rd * 1.1, w = szer[i] + odstep * 0.8, h = rd * 1.7 };
                var wyb = g[i] == grupa; var pod = pole.zawiera(kursor.x, kursor.y);
                ctx.fillStyle = wyb ? rgba(A.napisWybrany, 1) : rgba(pod ? A.napisWybrany : A.napis, pod ? 0.9 : 0.75);
                ctx.fillText(Tablice.NAZWY_GRUP[g[i]], x0, y);
                if (wyb)
                {
                    ctx.strokeStyle = rgba(A.napisWybrany, 0.7); ctx.lineWidth = 1;
                    ctx.beginPath(); ctx.moveTo(x0, y + rd * 0.38); ctx.lineTo(x0 + szer[i], y + rd * 0.38); ctx.stroke();
                }
                pola.Add(pole);
                x0 += szer[i] + odstep;
            }
        }

        /// <summary>Lewa karta: nagłówek działu, ile odkryto, i spis jego tablic.</summary>
        void stronaSpisu(IPlotno ctx, Obszar L, double nag)
        {
            var A = ATLAS;
            var lista = wGrupie(grupa);
            var cx = L.x + L.w / 2;
            naglowekKarty(ctx, Tablice.NAZWY_GRUP[grupa], cx, L.y + nag * 0.95, nag, L.w);
            napis(ctx, zLiczbami(A.wDziale, lista.Count(t => odkrycia.zna(t.id)), lista.Count), cx, L.y + nag * 2.15, Math.Max(11, nag * 0.58), rgbA(INK_SLABY, 0.95), Ink.SERIF, "center", L.w, "italic");
            var y0 = L.y + nag * 2.9;
            var wiersz = Math.Max(nag * 0.95, Math.Min(nag * 1.55, (L.y + L.h - y0) / Math.Max(1, lista.Count)));
            var f = Math.Min(nag * 0.74, wiersz * 0.62);
            var numer = f * 2.3;
            for (int i = 0; i < lista.Count; i++)
            {
                var t = lista[i];
                var y = y0 + i * wiersz;
                var zna = odkrycia.zna(t.id); var wyb = t.id == id;
                var pole = new PoleTablicy { akcja = "tab:" + t.id, x = L.x, y = y, w = L.w, h = wiersz };
                var pod = pole.zawiera(kursor.x, kursor.y);
                if (wyb || pod)
                {
                    ctx.fillStyle = Barwa.Rgba(110, 64, 26, wyb ? 0.16 : 0.08);
                    ctx.fillRect(L.x, y + 1, L.w, wiersz - 2);
                }
                var yb = y + wiersz / 2 + f * 0.34;
                if (wyb)
                {
                    // znacznik wybranej: trójkąt czerwienią rubryk
                    ctx.fillStyle = rgbA(RUBRYKA, 0.9);
                    ctx.beginPath(); ctx.moveTo(L.x + f * 0.15, yb - f * 0.62); ctx.lineTo(L.x + f * 0.65, yb - f * 0.34); ctx.lineTo(L.x + f * 0.15, yb - f * 0.06); ctx.closePath(); ctx.fill();
                }
                napis(ctx, Ozdoby.rzymska(i + 1) + ".", L.x + numer, yb, f * 0.78, rgbA(RUBRYKA, zna ? 0.8 : 0.35), Ink.SERIF, "right");
                if (zna) napis(ctx, t.nazwa, L.x + numer + f * 0.5, yb, f, rgbA(wyb ? RUBRYKA : INK, wyb ? 1 : 0.92), Ink.SERIF, maxW: L.w - numer - f * 0.7, waga: wyb ? "600" : "");
                else napis(ctx, A.nieodkryta, L.x + numer + f * 0.5, yb, f * 0.9, rgbA(INK_SLABY, 0.5), Ink.SERIF, maxW: L.w - numer - f * 0.7, waga: "italic");
                if (i < lista.Count - 1)
                {
                    ctx.strokeStyle = rgbA(LINIA_K, 0.18); ctx.lineWidth = 1;
                    ctx.beginPath(); ctx.moveTo(L.x + numer + f * 0.5, y + wiersz); ctx.lineTo(L.x + L.w, y + wiersz); ctx.stroke();
                }
                pola.Add(pole);
            }
        }

        static PlotnoRyciny plotno(IPlotno ctx, double w, double h, double t) => new PlotnoRyciny { ctx = ctx, w = w, h = h, t = t, p = 1, takt = 99, taktP = 1 };

        /// <summary>Rycina w ciemnym polu ze złotą ramką (jak medaliony w grze), z winietą; nieodkryta — puste pole.</summary>
        static void rycina(IPlotno ctx, Tablica? t, Obszar o, double teraz)
        {
            ctx.save();
            ctx.fillStyle = "rgb(16,11,9)";
            ctx.fillRect(o.x, o.y, o.w, o.h);
            ctx.beginPath(); ctx.rect(o.x, o.y, o.w, o.h); ctx.clip();
            ctx.translate(o.x, o.y);
            if (t != null) t.rycina(plotno(ctx, o.w, o.h, teraz));
            else
            {
                // nieodkryta: w ciemności tylko ozdobnik — jak zamknięta karta
                Ozdobnik.ozdobnik(ctx, o.w / 2 - 4, o.h / 2, Math.Min(o.w, o.h) * 0.16, -1, "#5a4a2c", 0.8);
                Ozdobnik.ozdobnik(ctx, o.w / 2 + 4, o.h / 2, Math.Min(o.w, o.h) * 0.16, 1, "#5a4a2c", 0.8);
            }
            var g = ctx.createRadialGradient(o.w / 2, o.h / 2, Math.Min(o.w, o.h) * 0.3, o.w / 2, o.h / 2, Math.Max(o.w, o.h) * 0.75);
            g.addColorStop(0, "rgba(0,0,0,0)");
            g.addColorStop(1, "rgba(8,5,4,0.7)");
            ctx.fillStyle = g;
            ctx.fillRect(0, 0, o.w, o.h);
            ctx.restore();
            // złota ramka: cienka zewnętrzna i jeszcze cieńsza wewnętrzna
            ctx.save();
            ctx.strokeStyle = Barwa.Rgba(150, 110, 40, 0.95); ctx.lineWidth = 1.4;
            ctx.strokeRect(o.x - 0.5, o.y - 0.5, o.w + 1, o.h + 1);
            ctx.strokeStyle = Barwa.Rgba(196, 152, 70, 0.55); ctx.lineWidth = 0.8;
            ctx.strokeRect(o.x + 3.5, o.y + 3.5, o.w - 7, o.h - 7);
            ctx.restore();
        }

        /// <summary>Prawa karta: wybrana tablica (albo nieodkryta).</summary>
        void stronaTablicy(IPlotno ctx, Obszar P, double nag, double teraz)
        {
            var A = ATLAS;
            var t = Tablice.tablica(id);
            if (t == null) return;
            var zna = odkrycia.zna(t.id);
            var cx = P.x + P.w / 2;
            naglowekKarty(ctx, zna ? t.nazwa : A.nieodkrytaTytul, cx, P.y + nag * 0.95, nag, P.w);
            var y = P.y + nag * 1.65;
            if (zna && t.lacina != "")
            {
                napis(ctx, t.lacina, cx, y + nag * 0.55, Math.Max(11, nag * 0.58), rgbA(INK_SLABY, 0.95), Ink.SERIF, "center", P.w, "italic");
                y += nag * 0.85;
            }
            y += nag * 0.35;
            var opis = zna ? t.opis : A.nieodkrytaOpis;
            var kiedy = zna ? t.kiedy : "";
            var koszt = zna ? t.koszt : null;
            // pismo i rycina: rycina maleje do rycinaMinCzesc, potem maleje pismo
            // pismo w skali karty (jak spis po lewej), w granicach nastaw. Gdy tekst się nie mieści, ustępuje po kolei:
            // rycina do rycinaMinCzesc, pismo do ~4/5, rycina do zera (sam tekst), a na końcu pismo do pismoMin.
            double fMax = Math.Max(A.pismoMin, Math.Min(A.pismoMax, nag * 0.8)), fMin = Math.Min(A.pismoMin, fMax), fSrodek = Math.Max(fMin, fMax * 0.8);
            double dostepne = P.y + P.h - y, f = fMax, rycH;
            double rycMax = Math.Min(P.w * 0.62, P.h * A.rycinaCzesc), rycMin = Math.Min(rycMax, P.h * A.rycinaMinCzesc);
            int lOpis = 0, lKiedy = 0;
            double tekstH(double ff)
            {
                ctx.font = $"{S(ff)}px {Ink.SERIF}";
                lOpis = Ink.linieAkapitu(ctx, opis, P.w);
                ctx.font = $"italic {S(ff * 0.95)}px {Ink.SERIF}";
                lKiedy = kiedy != "" ? Ink.linieAkapitu(ctx, kiedy, P.w - ff * 1.2) : 0;
                return lOpis * ff * 1.32 + (lKiedy > 0 ? ff * 0.55 + lKiedy * ff * 1.28 : 0) + (koszt != null ? ff * 1.5 : 0);
            }
            while ((rycH = Math.Min(rycMax, dostepne - f * 1.6 - tekstH(f))) < rycMin && f > fSrodek) f = Math.Max(fSrodek, f - 0.5);
            var zRycina = rycH >= P.h * 0.1;
            if (!zRycina) while (tekstH(f) + f * 1.1 > dostepne && f > fMin) f = Math.Max(fMin, f - 0.5);
            tekstH(f);
            if (zRycina)
            {
                var rw = Math.Min(P.w, rycH * 1.9);
                rycina(ctx, zna ? t : null, new Obszar(Math.Round(cx - rw / 2), Math.Round(y), Math.Round(rw), Math.Round(rycH)), teraz);
                y += rycH + f * 1.55;
            }
            else y += f * 1.1;
            ctx.save();
            ctx.font = $"{S(f)}px {Ink.SERIF}";
            ctx.fillStyle = rgbA(zna ? INK : INK_SLABY, 0.95);
            Ink.akapit(ctx, opis, P.x, y, P.w, f * 1.32);
            y += lOpis * f * 1.32;
            if (lKiedy > 0)
            {
                y += f * 0.55;
                // kiedy tego użyć — zdanie, po które gracz otwiera tablicę
                ctx.fillStyle = rgbA(RUBRYKA, 0.9);
                ctx.beginPath(); ctx.moveTo(P.x + 1, y - f * 0.62); ctx.lineTo(P.x + 1 + f * 0.55, y - f * 0.34); ctx.lineTo(P.x + 1, y - f * 0.06); ctx.closePath(); ctx.fill();
                ctx.font = $"italic {S(f * 0.95)}px {Ink.SERIF}";
                ctx.fillStyle = rgbA(INK, 0.95);
                Ink.akapit(ctx, kiedy, P.x + f * 1.2, y, P.w - f * 1.2, f * 1.28);
                y += lKiedy * f * 1.28;
            }
            if (koszt != null)
            {
                y += f * 0.5;
                napis(ctx, A.koszt + koszt, P.x, y + f * 0.6, f * 0.88, rgbA(RUBRYKA, 0.95), Ink.SERIF, maxW: P.w);
            }
            ctx.restore();
        }

        // ------------------------------------------------------------------ wejście

        public void ruch(double x, double y) { kursor = (x, y); }

        /// <summary>Dotknięcie w otwartym oknie; zwraca true, gdy okno je obsłużyło.</summary>
        public bool dotyk(double x, double y)
        {
            if (!otwarte) return false;
            kursor = (x, y);
            foreach (var p in pola)
            {
                if (!p.zawiera(x, y)) continue;
                if (p.akcja == "zamknij") { zamknij(); return true; }
                if (p.akcja.StartsWith("grupa:")) { var g = p.akcja.Substring(6); if (g != grupa) wybierzGrupe(g); return true; }
                if (p.akcja.StartsWith("tab:")) { var t = Tablice.tablica(p.akcja.Substring(4)); if (t != null) wybierz(t); return true; }
            }
            // poza księgą — zamyka
            if (!ksiega.zawiera(x, y)) zamknij();
            return true;
        }

        /// <summary>Kółko: tablica dalej albo wcześniej (co ATLAS.kolkoKrok przewinięcia).</summary>
        public void kolko(double dy)
        {
            if (!otwarte) return;
            if (Math.Sign(dy) != Math.Sign(kolkoSuma)) kolkoSuma = 0;
            kolkoSuma += dy;
            while (Math.Abs(kolkoSuma) >= ATLAS.kolkoKrok)
            {
                var krok = Math.Sign(kolkoSuma);
                przesun(krok);
                kolkoSuma -= krok * ATLAS.kolkoKrok;
            }
        }

        public bool klawisz(string k)
        {
            if (!otwarte) return false;
            switch (k)
            {
                case "Escape": case "Enter": case " ": zamknij(); break;
                case "ArrowDown": przesun(1); break;
                case "ArrowUp": przesun(-1); break;
                case "ArrowRight": case "Tab": case "PageDown": przesunGrupe(1); break;
                case "ArrowLeft": case "PageUp": przesunGrupe(-1); break;
            }
            return true;
        }
    }
}
