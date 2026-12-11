// Ozdoby wspólne dla ekranów: zwoje, przerywniki, znaki pozycji menu, liczebniki rzymskie, rama karty w grze
// i etykieta marginesu. Rysowane jak frontyspis starej księgi — cienka kreska, zwoje, kropki.
using System;
using System.Globalization;
using System.Linq;
using Trzewia.Plotna;
using static Trzewia.Nastawy.NastawyBarwy;
using static Trzewia.Nastawy.NastawyWygladOzdoby;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class Ozdoby
    {
        static string S(double v) => Js.Js.S(v);

        /// <summary>Znaki tekstu jak [...tekst] w JS (punkty kodowe, nie połówki UTF-16).</summary>
        public static string[] Litery(string tekst)
        {
            var e = StringInfo.GetTextElementEnumerator(tekst);
            var l = new System.Collections.Generic.List<string>();
            while (e.MoveNext()) l.Add((string)e.Current);
            return l.ToArray();
        }

        /// <summary>Tekst rozstrzelony litera po literze. Zwraca szerokość całości.</summary>
        public static double rozstrzel(IPlotno ctx, string tekst, double x, double y, double odstep)
        {
            var litery = Litery(tekst);
            var szer = litery.Select(l => ctx.measureText(l).width).ToArray();
            var calosc = szer.Sum() + odstep * (litery.Length - 1);
            var wyr = ctx.textAlign;
            var lx = wyr == "center" ? x - calosc / 2 : wyr == "right" ? x - calosc : x;
            ctx.save();
            ctx.textAlign = "left";
            for (int i = 0; i < litery.Length; i++) { ctx.fillText(litery[i], lx, y); lx += szer[i] + odstep; }
            ctx.restore();
            return calosc;
        }

        /// <summary>Liczebnik rzymski — numery plansz, pozycji i tablic.</summary>
        public static string rzymska(double n)
        {
            var t = new (double v, string z)[] { (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I") };
            var s = "";
            foreach (var (v, z) in t) while (n >= v) { s += z; n -= v; }
            return s;
        }

        /// <summary>
        /// Rama karty w grze: tablica ciemnego tynku z malowanym brzegiem i — jeśli podany — tytuł rozstrzelonymi
        /// kapitalikami na wstędze czerwieni ziemi przerzuconej przez górny brzeg.
        /// </summary>
        public static void ramaKarty(IPlotno ctx, double x, double y, double w, double h, double alfa = 1, string tytul = "", bool akcent = false)
        {
            var K = KARTA;
            ctx.save();
            Fresk.tablica(ctx, x, y, w, h, false, alfa);
            if (akcent)
            {
                ctx.strokeStyle = Paleta.rgba(BARWA.zarBlady, 0.55 * alfa);
                ctx.lineWidth = 1;
                ctx.strokeRect(x - 2.5, y - 2.5, w + 5, h + 5);
            }
            if (tytul != "")
            {
                var r = K.tytulRozmiar;
                ctx.font = $"{S(r)}px {Ink.SERIF}";
                ctx.textAlign = "center";
                ctx.textBaseline = "middle";
                var t = tytul.ToUpperInvariant();
                var odst = r * 0.32;
                var lit = Litery(t);
                var tw = lit.Sum(l => ctx.measureText(l).width) + odst * (lit.Length - 1);
                var pol = Math.Min(tw / 2 + r, w / 2 - 12);
                var wst = new Path2D();
                wst.rect(x + w / 2 - pol, y - r * 0.75, pol * 2, r * 1.5);
                ctx.globalAlpha *= alfa;
                Fresk.pigment(ctx, wst, FRESK.czerwien);
                ctx.strokeStyle = FRESK.sinopia; ctx.lineWidth = 1; ctx.stroke(wst);
                ctx.fillStyle = FRESK.tekst;
                rozstrzel(ctx, t, x + w / 2, y + 0.5, odst);
            }
            ctx.restore();
        }

    }

    /// <summary>
    /// Port: alpha-1/src/render/freski.ts — duże freski (wycinki prawdziwych malowideł z dane/grafika/freski/): ilustracje
    /// kart, tablic atlasu i ekranu końca, fryz nad kartą, medaliony osiągnięć, złota nisza postaci.
    /// </summary>
    public static class Freski
    {
        static readonly System.Collections.Generic.Dictionary<string, IObraz?> obrazy = new System.Collections.Generic.Dictionary<string, IObraz?>();

        static string? plik(string nazwa)
        {
            foreach (var r in new[] { ".webp", ".jpg" })
                if (Rdzen.Zasoby.Istnieje("grafika/freski/" + nazwa + r)) return "grafika/freski/" + nazwa + r;
            return null;
        }

        /// <summary>Obraz fresku albo null, gdy takiego nie ma.</summary>
        public static IObraz? obrazFresku(string nazwa)
        {
            if (!obrazy.TryGetValue(nazwa, out var o))
            {
                var p = plik(nazwa);
                o = p != null ? Plotno.Wczytaj(p) : null;
                obrazy[nazwa] = o;
            }
            return o != null && o.complete && o.width > 0 ? o : null;
        }

        /// <summary>Wpisuje cały fresk w prostokąt, bez przycinania; `dol` stawia go na dolnej krawędzi.</summary>
        public static (double x, double y, double w, double h)? wpiszFresk(IPlotno ctx, string nazwa, double x, double y, double w, double h, bool dol = false, double alfa = 1)
        {
            var o = obrazFresku(nazwa);
            if (o == null || w <= 0 || h <= 0) return null;
            var s = Math.Min(w / o.width, h / o.height);
            double fw = o.width * s, fh = o.height * s;
            double fx = x + (w - fw) / 2, fy = dol ? y + h - fh : y + (h - fh) / 2;
            ctx.save();
            ctx.globalAlpha *= alfa;
            ctx.drawImage(o, fx, fy, fw, fh);
            ctx.restore();
            return (fx, fy, fw, fh);
        }

        /// <summary>Fryz z tancerzami i zwierzętami w poprzek pasa: kafel powtarzany, co drugi odbity.</summary>
        public static void fryz(IPlotno ctx, double x, double y, double w, double h)
        {
            var o = obrazFresku("fryz-tancerze");
            ctx.save();
            var pas = new Path2D(); pas.rect(x, y, w, h);
            ctx.clip(pas);
            if (o != null)
            {
                var kw = o.width * (h / o.height);
                // od środka na boki: postacie na środku karty zawsze te same
                var start = x + w / 2 - kw / 2 - Math.Ceiling((w / 2) / kw) * kw;
                int i = 0;
                for (var kx = start; kx < x + w; i++, kx += kw)
                {
                    ctx.save();
                    if (i % 2 != 0) { ctx.translate(kx + kw, y); ctx.scale(-1, 1); ctx.drawImage(o, 0, 0, kw, h); }
                    else ctx.drawImage(o, kx, y, kw, h);
                    ctx.restore();
                }
                // światło lampki z góry: dół fryzu ciemnieje
                var g = ctx.createLinearGradient(0, y, 0, y + h);
                g.addColorStop(0, "rgba(255,230,190,0.06)"); g.addColorStop(1, "rgba(20,10,6,0.35)");
                ctx.fillStyle = g; ctx.fill(pas);
            }
            else Fresk.pigment(ctx, pas, FRESK.tablicaCiemna);
            ctx.restore();
            ctx.save();
            ctx.fillStyle = FRESK.czerwien;
            ctx.fillRect(x, y + h, w, Math.Max(2, h * 0.06));
            ctx.fillStyle = "rgba(227,214,182,0.55)";
            ctx.fillRect(x, y + h + Math.Max(2, h * 0.06), w, 1);
            ctx.restore();
        }

        /// <summary>Nisza z łukiem na złotym tle, jak na ikonie. Zwraca ścieżkę wnętrza (w niej rysuje się postać).</summary>
        public static Path2D zlotaNisza(IPlotno ctx, double x, double y, double w, double h, double teraz = 0)
        {
            var r = w / 2;
            var nisza = new Path2D();
            nisza.moveTo(x, y + h);
            nisza.lineTo(x, y + r);
            nisza.arc(x + r, y + r, r, Math.PI, 0);
            nisza.lineTo(x + w, y + h);
            nisza.closePath();
            ctx.save();
            Fresk.pigment(ctx, nisza, FRESK.zloto, 0.9, "zloto");
            // blask lampki na złocie: przesuwa się z płomieniem
            var m = 0.5 + 0.5 * JsM.Sin(teraz * 0.0013);
            var g = ctx.createRadialGradient(x + w * (0.4 + 0.2 * m), y + h * 0.35, 1, x + w / 2, y + h * 0.45, h * 0.75);
            g.addColorStop(0, "rgba(255,236,170,0.32)");
            g.addColorStop(1, "rgba(60,30,8,0.38)");
            ctx.fillStyle = g;
            ctx.fill(nisza);
            ctx.restore();
            return nisza;
        }

        /// <summary>Obrzeże niszy: czerwień ziemi, cienka biel i perełki na łuku. Rysowane na postaci.</summary>
        public static void brzegNiszy(IPlotno ctx, Path2D nisza, double x, double y, double w)
        {
            var r = w / 2;
            ctx.save();
            ctx.lineWidth = Math.Max(2.5, w * 0.045);
            ctx.strokeStyle = FRESK.czerwien;
            ctx.stroke(nisza);
            ctx.lineWidth = 1;
            ctx.strokeStyle = "rgba(227,214,182,0.7)";
            ctx.stroke(nisza);
            ctx.fillStyle = "rgba(236,224,196,0.9)";
            for (int i = 1; i < 10; i++)
            {
                var a = Math.PI + (i / 10.0) * Math.PI;
                ctx.beginPath(); ctx.arc(x + r + JsM.Cos(a) * (r - w * 0.07), y + r + JsM.Sin(a) * (r - w * 0.07), Math.Max(1, w * 0.018), 0, Math.PI * 2); ctx.fill();
            }
            ctx.restore();
        }

        /// <summary>Medalion osiągnięcia: okrągły wycinek fresku w obwódce ugru; niezdobyty — wyblakły i szary.</summary>
        public static void medalion(IPlotno ctx, string nazwa, double x, double y, double r, bool zdobyty, double alfa = 1)
        {
            var o = obrazFresku("medal-" + nazwa);
            ctx.save();
            ctx.globalAlpha *= alfa;
            ctx.fillStyle = "rgba(0,0,0,0.45)";
            ctx.beginPath(); ctx.arc(x + 1, y + 2, r + 1.5, 0, Math.PI * 2); ctx.fill();
            ctx.save();
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.clip();
            if (o != null)
            {
                if (!zdobyty) ctx.filter = "grayscale(1) brightness(0.85)";
                ctx.globalAlpha *= zdobyty ? 1 : 0.6;
                ctx.drawImage(o, x - r, y - r, r * 2, r * 2);
                ctx.filter = "none";
            }
            else { ctx.fillStyle = FRESK.tablicaCiemna; ctx.fillRect(x - r, y - r, r * 2, r * 2); }
            var g = ctx.createRadialGradient(x - r * 0.3, y - r * 0.35, r * 0.2, x, y, r);
            g.addColorStop(0, zdobyty ? "rgba(255,236,200,0.12)" : "rgba(0,0,0,0)");
            g.addColorStop(1, "rgba(20,10,6,0.5)");
            ctx.fillStyle = g;
            ctx.fillRect(x - r, y - r, r * 2, r * 2);
            ctx.restore();
            ctx.lineWidth = Math.Max(1.5, r * 0.1);
            ctx.strokeStyle = zdobyty ? FRESK.ugier : "rgba(110,92,72,0.8)";
            ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.stroke();
            ctx.lineWidth = 1;
            ctx.strokeStyle = zdobyty ? "rgba(240,214,150,0.8)" : "rgba(160,140,116,0.35)";
            ctx.beginPath(); ctx.arc(x, y, r + ctx.lineWidth + r * 0.05, 0, Math.PI * 2); ctx.stroke();
            ctx.restore();
        }
    }
}
