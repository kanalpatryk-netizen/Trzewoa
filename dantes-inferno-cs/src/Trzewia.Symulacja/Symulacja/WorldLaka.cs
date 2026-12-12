// (11.12, prośba użytkownika) ŁĄKA — świat nowego samouczka: „nie ma być w Dante's Inferno. Samouczek nawet nie ma być
// w kopalni, tylko na łące… kopanie w dół ma działać normalnie, tak samo jak budowanie”.
//
// Na powierzchni równa łąka z obozem ludu: kapliczka (ołtarz), worki i wiadra z jabłkami, rzeźnia i zagroda owiec, której
// ciężką bramę podnosi dźwignia (siła 4). Za zagrodą pastwisko, po bokach pagórki porośnięte lasem — stamtąd przychodzi
// wilk. Pod trawą darń, ziemia i skała jak w kręgu (żelazo, małe jaskinie ze złotem): kopie się i buduje normalnie.
// Pod obozem stara grota z kamieniem — do niej grabarze kopią drogę wiernych, w niej modlą się mnisi.
//
// Pola świata, z których korzysta reszta gry, znaczą tu to samo co w kręgu: salaStart — środek obozu, oltarz — kapliczka,
// salaOltarza — obóz (nad trawą), kociol — dźwignia, brama — brama zagrody, komnata — miejsce przy dźwigni,
// coreX/przedsionekY — grota z kamieniem (modlitwa), odcinków drogi wiernych nie ma (drogę wyznacza planer z obozu do groty).
// Szybów (światła i kosza) nie ma: ich dno to trawa obozu.
using System;
using System.Collections.Generic;
using Trzewia.Js;
using static Trzewia.Nastawy.NastawySwiat;
using static Trzewia.Symulacja.Tiles;
using JS = Trzewia.Js.Js;

namespace Trzewia.Symulacja
{
    /// <summary>Układ łąki (kolumny względem środka obozu, rzędy względem powierzchni).</summary>
    public static class UkladLaki
    {
        /// <summary>Równo od tylu kafli na lewo do tylu na prawo od środka obozu (obóz, zagroda, pastwisko).</summary>
        public const double ROWNO_OD = -52, ROWNO_DO = 50;
        /// <summary>Pagórki z lasem: tyle kolumn od brzegu świata, tyle kafli najwyżej nad łąką.</summary>
        public const double PAGORKI = 26, PAGORKI_WYS = 8;
        /// <summary>Kapliczka (ołtarz) — tyle kolumn od środka obozu.</summary>
        public const double KAPLICZKA = 0;
        /// <summary>Siedziba ludu (ognisko obozu) — tyle kolumn od środka.</summary>
        public const double OGNISKO = 4;
        /// <summary>Dźwignia przy zagrodzie, brama zagrody, płot po drugiej stronie (kolumny od środka obozu); wysokość płotu.</summary>
        public const double DZWIGNIA = 18, BRAMA = 26, PLOT = 40, WYS_PLOTU = 3;
        /// <summary>Grota ze starym kamieniem: kolumna środka od środka obozu, rzędy środka pod powierzchnią, promienie.</summary>
        public const double GROTA_X = -8, GROTA_GLEB = 13, GROTA_RX = 7.5, GROTA_RY = 3.2;
        /// <summary>Darń (sypka ziemia) pod trawą — tyle rzędów; niżej miękka skała.</summary>
        public const double DARN = 2;
    }

    public sealed partial class World
    {
        /// <summary>Świat samouczka: łąka zamiast kręgu (patrz wyżej).</summary>
        public readonly bool laka;
        /// <summary>Łąka: wnętrze zagrody owiec (kafle od–do) i płot po jej prawej stronie (kolumna słupów — kafle stali).</summary>
        public Prost zagroda = Prost.Pusty();
        public Prost plot = Prost.Pusty();
        /// <summary>Łąka: wnętrze groty ze starym kamieniem i kafel, na którym kamień stoi (rząd nad dnem groty).</summary>
        public Prost grota = Prost.Pusty();
        public XY kamien = new XY(0, 0);
        /// <summary>Łąka: kolumny, od których zaczyna się las (po lewej — do tej, po prawej — od tej).</summary>
        public double lasL = -1, lasP = 1e9;

        /// <summary>Czy kafel leży we wnętrzu zagrody owiec.</summary>
        public bool wZagrodzie(double x, double y) => laka && wProst(zagroda, Math.Floor(x), Math.Floor(y));

        /// <summary>Czy kafel to płot zagrody albo jej brama (łąka) — rysunek kafli pomija, płot rysuje się osobno.</summary>
        public bool wPlocie(double x, double y) => laka && (wProst(plot, x, y) || wProst(brama, x, y));

        /// <summary>Łąka: pierwszy lity rząd kolumny (od góry) — gdzie teraz jest grunt (po kopaniu niżej).</summary>
        public double gruntKolumny(double x)
        {
            if (x < 0 || x >= w) return SURFACE_Y;
            for (double y = 0; y < h; y++) if (PASSABLE[tile[y * w + x]] != 1 && !wPlocie(x, y)) return y;
            return h;
        }

        /// <summary>
        /// Łąka (samouczek): obóz na równej trawie pośrodku, zagroda owiec na prawo od niego, pagórki z lasem po bokach;
        /// pod trawą darń, miękka skała, skała i twarda skała z żelazem i złotem; pod obozem grota ze starym kamieniem.
        /// </summary>
        void generujLake()
        {
            var S = SWIAT.warstwy;
            double cx = JS.ToInt32(w / 2), G = SURFACE_Y;
            // 1. linia trawy: równo przy obozie, łagodne fale na łące, pagórki z lasem przy brzegach
            var gr = new double[(int)w];
            for (double x = 0; x < w; x++)
            {
                var d = x - cx;
                double y = G;
                if (d < UkladLaki.ROWNO_OD || d > UkladLaki.ROWNO_DO)
                {
                    var fal = noise.fbm(x * 0.07 + 3.1, 17.3, 2) - 0.45;
                    y = G - Math.Max(0, Math.Round(fal * 5));
                }
                var brzeg = Math.Min(x, w - 1 - x);
                if (brzeg < UkladLaki.PAGORKI)
                {
                    var u = (UkladLaki.PAGORKI - brzeg) / UkladLaki.PAGORKI;
                    var gora = UkladLaki.PAGORKI_WYS * u * u * (3 - 2 * u) + (noise.fbm(x * 0.21, 41.7, 2) - 0.5) * 2;
                    y = Math.Min(y, G - Math.Round(Math.Max(0, gora)));
                }
                gr[(int)x] = Math.Min(G, y);
            }
            // najwyżej kafel różnicy między sąsiednimi kolumnami — lud wchodzi pod górę stopień po stopniu
            for (var k = 0; k < 2; k++)
            {
                for (var x = 1; x < w; x++) gr[x] = Math.Max(gr[x], gr[x - 1] - 1);
                for (var x = (int)w - 2; x >= 0; x--) gr[x] = Math.Max(gr[x], gr[x + 1] - 1);
            }
            lasL = UkladLaki.PAGORKI - 4; lasP = w - UkladLaki.PAGORKI + 3;
            // 2. kolumny: niebo, darń, warstwy skały (granice falują jak w kręgu)
            var g1 = new double[(int)w]; var g2 = new double[(int)w];
            for (double x = 0; x < w; x++)
            {
                var g = gr[(int)x];
                surface[x] = g;
                g1[(int)x] = granica(x, S.plytkaDo, 11); g2[(int)x] = granica(x, S.srodkowaDo, 37);
                for (double y = 0; y < h; y++)
                {
                    var i = y * w + x;
                    tile[i] = y < g ? T.SKY : y < g + UkladLaki.DARN ? T.SOIL : y < g1[(int)x] ? T.MIEKKA : y < g2[(int)x] ? T.ROCK : T.TWARDA;
                }
            }
            bool wolno(double x, double y) => x >= S.rama + 2 && x < w - S.rama - 2 && y >= G + UkladLaki.DARN + 1 && y < h - S.rama - 2;
            // grota ze starym kamieniem — najpierw miejsce (żyły i jaskinie stają z dala od niej)
            double kx = cx + UkladLaki.GROTA_X, ky = G + UkladLaki.GROTA_GLEB;
            var dnoGroty = ky + Math.Ceiling(UkladLaki.GROTA_RY);          // pierwszy lity rząd pod grotą
            grota = new Prost(kx - Math.Floor(UkladLaki.GROTA_RX), kx + Math.Floor(UkladLaki.GROTA_RX), ky - Math.Ceiling(UkladLaki.GROTA_RY), dnoGroty - 1);
            bool przyGrocie(double x, double y, double zapas) => wProst(grota, x, y, zapas);
            // 3. żyły żelaza (kępy rudy) — dwie płytko pod obozem (samouczek: kuźnia), reszta losowo w miękkiej i zwykłej skale
            void kepa(double x0, double y0, double r)
            {
                for (var y = Math.Floor(y0 - r - 1); y <= y0 + r + 1; y++) for (var x = Math.Floor(x0 - r - 1); x <= x0 + r + 1; x++)
                {
                    if (!wolno(x, y) || przyGrocie(x, y, 2)) continue;
                    var i = y * w + x;
                    if (tile[i] != T.MIEKKA && tile[i] != T.ROCK) continue;
                    var brzeg = r * (0.75 + 0.5 * noise.fbm(900 + x * 0.4, 400 + y * 0.4, 2));
                    if (JS.Hypot(x - x0, (y - y0) * 1.3) <= brzeg) tile[i] = T.ORE;
                }
            }
            kepa(cx + 9, G + 6, 1.8);
            kepa(cx - 21, G + 8, 2.1);
            for (var k = 0; k < S.zelazo.plytka + S.zelazo.srodkowa; k++)
            {
                double x = S.rama + 4 + rng.@int(w - 2 * S.rama - 8);
                double y = G + 8 + rng.@int(Math.Max(1, g2[(int)x] - G - 10));
                if (przyGrocie(x, y, 5)) continue;
                kepa(x, y, rng.range(S.zelazo.promienOd, S.zelazo.promienDo));
            }
            // 4. jaskinie i kieszenie: nieregularna elipsa z płaskim dnem; pod dnem bywa złoto
            double jaskinia(double x0, double y0, double rx, double ry)
            {
                var dno = JS.Round(y0 + ry * 0.6);
                for (var y = Math.Floor(y0 - ry - 1); y < dno; y++) for (var x = Math.Floor(x0 - rx - 2); x <= x0 + rx + 2; x++)
                {
                    if (!wolno(x, y)) continue;
                    var brzeg = 1 + (noise.fbm(300 + x * 0.17, 700 + y * 0.21, 2) - 0.5) * 0.5;
                    double dx = (x - x0) / rx, dy = (y - y0) / ry;
                    if (dx * dx + dy * dy <= brzeg * brzeg) tile[y * w + x] = T.AIR;
                }
                return dno;
            }
            void zloto(double x0, double dno, double szer)
            {
                for (var x = x0; x < x0 + szer; x++)
                {
                    var y = dno - 2;
                    while (y < dno + 4 && wolno(x, y) && PASSABLE[tile[y * w + x]] == 1) y++;
                    if (!wolno(x, y)) continue;
                    if (tile[y * w + x] == T.ROCK || tile[y * w + x] == T.MIEKKA) tile[y * w + x] = T.ZLOTO;
                    if (rng.chance(0.45) && wolno(x, y + 1) && (tile[(y + 1) * w + x] == T.ROCK || tile[(y + 1) * w + x] == T.MIEKKA)) tile[(y + 1) * w + x] = T.ZLOTO;
                }
            }
            // mała kieszeń ze złotem płytko pod obozem (samouczek: warsztat) — po prawej, z dala od groty
            {
                var dno = jaskinia(cx + 14, G + 9, 3.2, 1.6);
                zloto(cx + 12, dno, 5);
            }
            var J = S.jaskinie; var K = S.kieszenie;
            for (var k = 0; k < J.ile + K.plytka; k++)
            {
                var duza = k < J.ile;
                double rx = duza ? rng.range(J.rxOd, J.rxDo) : rng.range(K.rxOd, K.rxDo), ry = duza ? rng.range(J.ryOd, J.ryDo) : rng.range(K.ryOd, K.ryDo);
                double x = JS.Round(S.rama + 3 + rx + rng.next() * (w - 2 * (S.rama + 3 + rx)));
                double y = JS.Round(G + 16 + rng.next() * (h * 0.6));
                if (przyGrocie(x, y, rx + 8) || Math.Abs(x - cx) < rx + 20 && y < G + 24) continue;
                var dno = jaskinia(x, y, rx, ry);
                if (duza && rng.chance(J.zlotoSzansa)) zloto(JS.Round(x - 2 - rng.@int(3)), dno, J.zlotoOd + rng.@int(J.zlotoDo - J.zlotoOd + 1));
            }
            // 5. grota ze starym kamieniem: elipsa z płaskim dnem w miękkiej skale, posadzka z kamienia pod kamieniem
            for (var y = grota.y0 - 1; y <= grota.y1; y++) for (var x = grota.x0 - 2; x <= grota.x1 + 2; x++)
            {
                if (!inb(x, y)) continue;
                double dx = (x - kx) / UkladLaki.GROTA_RX, dy = (y - ky) / UkladLaki.GROTA_RY;
                var brzeg = 1 + (noise.fbm(510 + x * 0.3, 90 + y * 0.3, 2) - 0.5) * 0.25;
                if (y >= ky || dx * dx + dy * dy <= brzeg * brzeg) { if (Math.Abs(x - kx) <= UkladLaki.GROTA_RX - (y >= ky ? 1 : 0)) tile[y * w + x] = T.AIR; }
            }
            for (var x = grota.x0 - 1; x <= grota.x1 + 1; x++) if (tile[dnoGroty * w + x] != T.STONE) tile[dnoGroty * w + x] = T.MIEKKA;
            for (var x = kx - 1; x <= kx + 1; x++) tile[dnoGroty * w + x] = T.STONE;
            kamien = new XY(kx, dnoGroty - 1);
            // modlitwa: przedsionek (rząd, przy którym liczy rytuał) w grocie, nad kamieniem — rdzeń „pod nim”, w skale
            coreX = kx; coreY = ky - 1 + RDZEN.przedsionekNad;
            // 6. rama nie do ruszenia: boki (pod pagórkami, niżej niż sięga las) i dno
            for (double x = 0; x < w; x++) for (double y = 0; y < h; y++)
            {
                if ((x < S.rama || x >= w - S.rama) && y >= gr[(int)x] + 5 || y >= h - S.rama) tile[y * w + x] = T.STONE;
            }
            // 7. obóz: środek, kapliczka (ołtarz), ognisko (siedziba), szyby bez otworu — ich dno to trawa
            salaStart = new XY(cx, G - 1);
            oltarz = new XY(cx + UkladLaki.KAPLICZKA, G - 1);
            szybX = cx; szybDol = G - 1;
            szybWiadraX = cx + UkladLaki.OGNISKO; szybWiadraDol = G - 1;
            salaOltarza = new Prost(cx - 22, cx + 15, G - 6, G - 1);
            // 8. zagroda owiec: brama (kafle stali, póki opuszczona — Brama.tikBramy), wnętrze, płot po drugiej stronie;
            //    dźwignia na prawo od rzeźni, ciągnie się ją, stojąc dwa i trzy kafle dalej
            double bx = cx + UkladLaki.BRAMA, px = cx + UkladLaki.PLOT, W3 = UkladLaki.WYS_PLOTU;
            brama = new Prost(bx, bx, G - W3, G - 1);
            plot = new Prost(px, px, G - W3, G - 1);
            zagroda = new Prost(bx + 1, px - 1, G - W3, G - 1);
            for (var y = G - W3; y < G; y++) { tile[y * w + bx] = T.STONE; tile[y * w + px] = T.STONE; }
            kociol = new XY(cx + UkladLaki.DZWIGNIA, G - 1);
            komnata = new Prost(kociol.x - 2, kociol.x + 4, G - 5, G - 1);
            // (lochu, przedproża ani odcinków drogi wiernych na łące nie ma)
            loch = Prost.Pusty(); przedproze = Prost.Pusty();
            odcinkiDrogi = new List<Prost>(); szybDrogi = Prost.Pusty();
            ruiny = new List<Ruina>();
            unknown = w * h;
        }
    }
}
