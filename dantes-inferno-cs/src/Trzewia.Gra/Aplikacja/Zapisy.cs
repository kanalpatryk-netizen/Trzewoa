// Zapisy partii (11.12, prośba użytkownika): wiele zapisów — każdy z podpisem, datą i miniaturą obrazu gry z chwili
// zapisu. W folderze gracza (Trzewia.exe: Dokumenty\My Games\Trzewia, na Linuksie ~/.local/share/Trzewia):
//   zapis-<id>.json       — sama partia (Zapis.serialize, Trzewia.Symulacja/Symulacja/Zapis.cs),
//   zapis-<id>.opis.json  — podpis, data, kilka liczb na kartę zapisu i miniatura (JPEG w base64).
// Autozapis to zapis o id „auto”; jego partia leży w dawnym pliku zapis-krag.json — zapis sprzed tej zmiany widać więc
// na liście jako autozapis (bez daty i bez miniatury). Zapisy gracza mają id z kolejnych liczb.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Trzewia.Plotna;
using Trzewia.Rdzen;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyCzas;
using Dziennik = Trzewia.Rdzen.Dziennik;

namespace Trzewia.Aplikacja
{
    /// <summary>Opis zapisu — wszystko, co pokazuje karta zapisu, bez wczytywania samej partii.</summary>
    public sealed class OpisZapisu
    {
        public string id = "", nazwa = "";
        /// <summary>Kiedy zapisano: milisekundy od 1970 (UTC); 0 — nie wiadomo (zapis sprzed 11.12).</summary>
        public double data;
        /// <summary>Tik partii, ilu w ludzie żyje, ilu poległo, ile procent pieczęci skruszone.</summary>
        public double tick, lud, poleglych, pieczec;
        /// <summary>Partia już się skończyła (wczytanie otwiera kronikę).</summary>
        public bool koniec;
        /// <summary>Miniatura: JPEG w base64; null — brak.</summary>
        public string? obraz;
        public bool auto => id == Zapisy.AUTO;
    }

    /// <summary>Zapisy partii w plikach gracza (patrz nagłówek pliku).</summary>
    public static class Zapisy
    {
        public const string AUTO = "auto";
        const string PLIK_AUTO = "zapis-krag.json", PRZEDROSTEK = "zapis-", OPIS = ".opis.json";
        /// <summary>Miniatura: szerokość w pikselach i jakość JPEG.</summary>
        public const int MINIATURA_W = 384, MINIATURA_JAKOSC = 80;

        static string plikPartii(string id) => id == AUTO ? PLIK_AUTO : PRZEDROSTEK + id + ".json";
        static string plikOpisu(string id) => PRZEDROSTEK + id + OPIS;

        /// <summary>Spis z ostatniego przeglądu folderu — menu pyta o niego w każdej klatce.</summary>
        static List<OpisZapisu>? pamiec;

        /// <summary>Wszystkie zapisy, od najnowszego.</summary>
        public static List<OpisZapisu> lista()
        {
            if (pamiec != null) return pamiec;
            var wynik = new List<OpisZapisu>();
            IReadOnlyList<string> pliki;
            try { pliki = Gospodarz.Pliki.Lista(); } catch { return pamiec = wynik; }
            var sa = new HashSet<string>(pliki);
            foreach (var p in pliki)
            {
                if (!p.StartsWith(PRZEDROSTEK, StringComparison.Ordinal) || !p.EndsWith(OPIS, StringComparison.Ordinal)) continue;
                var id = p.Substring(PRZEDROSTEK.Length, p.Length - PRZEDROSTEK.Length - OPIS.Length);
                if (id == "" || !sa.Contains(plikPartii(id))) continue;
                var o = czytajOpis(id);
                if (o != null) wynik.Add(o);
            }
            if (sa.Contains(PLIK_AUTO) && !wynik.Any(o => o.auto)) wynik.Add(new OpisZapisu { id = AUTO, nazwa = "Autozapis" });
            return pamiec = wynik.OrderByDescending(o => o.data).ToList();
        }

        /// <summary>Przegląd folderu przy następnym pytaniu (np. po wejściu do menu — pliki mógł zmienić ktoś inny).</summary>
        public static void odswiez() => pamiec = null;

        public static bool hasSave() => lista().Count > 0;

        public static OpisZapisu? ostatni() => lista().FirstOrDefault();

        /// <summary>Najnowszy zapis partii, która jeszcze trwa — to wczytuje „Kontynuuj” w menu bez przerwanej gry.</summary>
        public static OpisZapisu? ostatniNieskonczony() => lista().FirstOrDefault(o => !o.koniec);

        public static OpisZapisu? opis(string id) => lista().FirstOrDefault(o => o.id == id);

        static OpisZapisu? czytajOpis(string id)
        {
            try
            {
                var raw = Gospodarz.Pliki.Czytaj(plikOpisu(id));
                if (raw == null || !(Json.Czytaj(raw) is Dictionary<string, object?> d)) return null;
                double L(string k) => d.TryGetValue(k, out var v) && v is double x ? x : 0;
                string? N(string k) => d.TryGetValue(k, out var v) ? v as string : null;
                return new OpisZapisu
                {
                    id = id, nazwa = N("nazwa") ?? (id == AUTO ? "Autozapis" : "Zapis"), data = L("data"),
                    tick = L("tick"), lud = L("lud"), poleglych = L("poleglych"), pieczec = L("pieczec"),
                    koniec = d.TryGetValue("koniec", out var k) && k is bool b && b, obraz = N("obraz"),
                };
            }
            catch (Exception e) { Dziennik.Pisz($"opis zapisu {id} nieczytelny: {e.Message}"); return null; }
        }

        /// <summary>Zapisuje partię pod danym id (nadpisuje, jeśli jest) — z podpisem i miniaturą (JPEG base64 albo null).</summary>
        public static bool zapisz(Sim sim, string id, string nazwa, string? obraz)
        {
            try
            {
                if (!Gospodarz.Pliki.Zapisz(plikPartii(id), Zapis.serialize(sim))) return false;
                var o = new Dictionary<string, object?>
                {
                    ["nazwa"] = string.IsNullOrWhiteSpace(nazwa) ? domyslnaNazwa(id) : nazwa.Trim(),
                    ["data"] = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    ["tick"] = sim.tick,
                    ["lud"] = ileLudu(sim),
                    ["poleglych"] = sim.stat.ludZgonow,
                    ["pieczec"] = Rytual.procentSkorupy(sim),
                    ["koniec"] = sim.ending != null,
                    ["obraz"] = obraz,
                };
                var ok = Gospodarz.Pliki.Zapisz(plikOpisu(id), Json.Pisz(o));
                odswiez();
                return ok;
            }
            catch (Exception e) { Dziennik.Pisz($"zapis {id} nieudany: {e.Message}"); return false; }
        }

        public static Sim? wczytaj(string id)
        {
            try
            {
                var raw = Gospodarz.Pliki.Czytaj(plikPartii(id));
                return raw != null ? Zapis.restore(raw) : null;
            }
            catch (Exception e) { Dziennik.Pisz($"zapis {id} nie wczytał się: {e.Message}"); return null; }
        }

        public static bool usun(string id)
        {
            var ok = Gospodarz.Pliki.Usun(plikPartii(id)) & Gospodarz.Pliki.Usun(plikOpisu(id));
            odswiez();
            miniatury.Remove(id);
            return ok;
        }

        /// <summary>Id nowego zapisu gracza: następna liczba po największej.</summary>
        public static string nowyId()
        {
            var n = 0;
            foreach (var o in lista()) if (int.TryParse(o.id, NumberStyles.None, CultureInfo.InvariantCulture, out var k) && k > n) n = k;
            return (n + 1).ToString(CultureInfo.InvariantCulture);
        }

        public static string domyslnaNazwa(string id) => id == AUTO ? "Autozapis" : $"Zapis {id}";

        static double ileLudu(Sim sim) { var r = Lud.liczRole(sim); return r.pobozny + r.robotnik + r.rycerz; }

        // ───────────────────────────── autozapis i szybki dostęp (klawisze Z i X, wznowienie z menu)

        /// <summary>Autozapis (co minutę gry i przy wyjściu do menu) — nadpisuje zapis „auto”.</summary>
        public static bool saveToStorage(Sim sim, string? obraz = null) => zapisz(sim, AUTO, "Autozapis", obraz);

        /// <summary>Najnowszy zapis (autozapis albo zapis gracza).</summary>
        public static Sim? loadFromStorage() { var o = ostatni(); return o != null ? wczytaj(o.id) : null; }

        // ───────────────────────────── na kartę zapisu

        static readonly string[] MIESIACE = { "stycznia", "lutego", "marca", "kwietnia", "maja", "czerwca", "lipca", "sierpnia", "września", "października", "listopada", "grudnia" };

        /// <summary>„11 grudnia 2026, 14:05” (czas miejscowy); dziś i wczoraj — słowem.</summary>
        public static string data(double ms)
        {
            if (ms <= 0) return "data nieznana";
            var t = DateTimeOffset.FromUnixTimeMilliseconds((long)ms).ToLocalTime();
            var dzis = DateTimeOffset.Now.Date;
            var godz = $"{t.Hour}:{t.Minute:00}";
            if (t.Date == dzis) return $"dziś, {godz}";
            if (t.Date == dzis.AddDays(-1)) return $"wczoraj, {godz}";
            return $"{t.Day} {MIESIACE[t.Month - 1]} {t.Year}, {godz}";
        }

        /// <summary>Czas partii: „12 min”, „1 h 05 min”.</summary>
        public static string czas(double tick)
        {
            var min = (int)Math.Floor(tick / TIKOW_NA_MINUTE);
            return min < 60 ? $"{min} min" : $"{min / 60} h {min % 60:00} min";
        }

        static readonly Dictionary<string, (double data, IObraz? obraz)> miniatury = new Dictionary<string, (double, IObraz?)>();

        /// <summary>Miniatura zapisu jako obrazek (raz na zapis, potem z pamięci); null — brak albo nieczytelna.</summary>
        public static IObraz? miniatura(OpisZapisu o)
        {
            if (o.obraz == null) return null;
            if (miniatury.TryGetValue(o.id, out var m) && m.data == o.data) return m.obraz;
            IObraz? img = null;
            try
            {
                var bajty = Convert.FromBase64String(o.obraz);
                var x = Plotno.Fabryka.Obraz(bajty, $"miniatura zapisu {o.id}");
                if (x.complete && x.width > 0) img = x;
            }
            catch (FormatException) { }
            miniatury[o.id] = (o.data, img);
            return img;
        }

        /// <summary>Płótno jako miniatura do opisu (JPEG base64); null — warstwa rysunku nie umie JPEG.</summary>
        public static string? doMiniatury(IPlotno p)
        {
            var b = Plotno.Fabryka.Jpeg(p, MINIATURA_JAKOSC);
            return b != null ? Convert.ToBase64String(b) : null;
        }
    }
}
