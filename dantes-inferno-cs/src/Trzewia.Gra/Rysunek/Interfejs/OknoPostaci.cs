// Port: alpha-1/src/render/okno-postaci.ts — okno postaci. 17.12: wygląd według rysunku użytkownika — czarna tablica
// w ramie barwy roli, w lewym górnym rogu łukowy witraż roli z oddychającym popiersiem, obok nazwa roli, życie (serce)
// i sytość (wątroba), zamiar i stany; u góry „okno postaci” i X, na dole szóstka ①–⑥ (klik zaznacza). „Możliwości”
// (Cud, Módl się, Do ołtarza, Kop drogę wiernych, praca w warsztacie i kuźni, zbroja, naprawa liny…) stoją na osobnej
// kamiennej płytce nad oknem. Zwraca pola do kliknięcia. Nazwy jednoliterowe jak w źródle.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyBarwy;
using static Trzewia.Nastawy.NastawyLoch;
using SLud = Trzewia.Symulacja.Lud;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    /// <summary>Jedna możliwość w oknie: kto (`ids`), czy teraz da się (`ok`, inaczej `powod`), koszt, czy pilne (miga czerwienią).</summary>
    public sealed class Mozliwosc
    {
        /// <summary>'naprawa' | 'cud' | 'modl' | 'przerwij' | 'oltarz' | 'kociol' | 'zaInnych' | 'droga' | 'warsztat' | 'kuznia' | 'zbroja' | 'sen'
        /// | (6.12) 'tobolek' | 'upusc' | 'wezWor'</summary>
        public string akcja = "", nazwa = "", opis = "";
        public List<double> ids = new List<double>();
        public bool ok;
        public string? powod, koszt;
        public bool pilne;
    }

    /// <summary>Pole okna do kliknięcia: akcja możliwości, 'tlo' albo 'zamknij'.</summary>
    public sealed class PoleOkna { public string akcja = ""; public double x, y, w, h; }

    public static class OknoPostaci
    {

        /// <summary>Krąg Trzeci: grabarze i mnisi zamiast robotników i pobożnych.</summary>
        static readonly Dictionary<string, (string g, string B, string C)> ODMIANA_ROLI_KREGU = new Dictionary<string, (string, string, string)>
        {
            ["robotnik"] = ("grabarz", "grabarzy", "grabarze"), ["pobozny"] = ("mnich", "mnichów", "mnisi"), ["rycerz"] = ("rycerz", "rycerzy", "rycerze"),
        };
        static Dictionary<string, (string g, string B, string C)> ODMIANA_ROLI => ODMIANA_ROLI_KREGU;
        static string liczebnik(double A, string M)
        {
            var (g, B, C) = ODMIANA_ROLI[M]; double o = A % 10, E = A % 100;
            return $"{Js.Js.S(A)} {(A == 1 ? g : o >= 2 && o <= 4 && (E < 12 || E > 14) ? C : B)}";
        }

        /// <summary>Co zaznaczeni mogą teraz zrobić — lista do okna postaci.</summary>
        public static List<Mozliwosc> mozliwosciPostaci(Sim A, List<Creature> M)
        {
            List<Creature> g(string Y) => M.Where(i => SLud.rolaPostaci(i) == Y).ToList();
            var B = g("robotnik"); var C = g("pobozny"); var o = g("rycerz");
            List<double> E(IEnumerable<Creature> Y) => Y.Select(i => i.id).ToList();
            var Q = new List<Mozliwosc>();
            Pomieszczenie? I(string Y) => A.pomieszczenia.FirstOrDefault(i => i.gotowe && i.rodzaj == Y);
            if (LinaWiadra.linaPrzecieta(A) != null && M.Count > 0)
            {
                var Y = LinaWiadra.sklejajacy(A);
                Q.Add(new Mozliwosc { akcja = "naprawa", nazwa = "Napraw linę wiadra", opis = "idzie do przeciętej liny, wspina się i ją skleja — bez niej nic nie zjedzie", ids = E(M), ok = Y == null, powod = "już ktoś ją skleja", pilne = Y == null });
            }
            if (C.Count > 0)
            {
                var Y = Moce.cost("znak", "objawienie");
                Q.Add(new Mozliwosc { akcja = "cud", nazwa = "Cud", opis = A.laka ? "światło z nieba wokół mnicha — wszyscy dookoła widzą cud, a ich oddanie rośnie" : "światło z góry wokół mnicha — wszyscy dookoła widzą cud, oddanie rośnie, a dłoń z otchłani ucieka", ids = E(C.Take(1)), ok = Moce.affordable(A, "znak", "objawienie"), powod = $"trzeba {Js.Js.S(Y.wiara)} wiary", koszt = $"{Js.Js.S(Y.wiara)} wiary" });
                var i = C.Where(h => !Moce.modliSie(h)).ToList(); var w = Moce.cost("szept", "modl");
                if (i.Count > 0) Q.Add(new Mozliwosc { akcja = "modl", nazwa = "Módl się", opis = A.laka ? "szept: idzie drogą wiernych do groty i modli się przy starym kamieniu — kruszy go" : "szept: idzie do krypty i modli się pod pomnikiem — kruszy go", ids = E(i), ok = Moce.affordable(A, "szept", "modl"), powod = $"trzeba {Js.Js.S(w.wiara)} wiary", koszt = $"{Js.Js.S(w.wiara)} wiary" });
                var G = C.Where(h => Moce.modliSie(h)).ToList();
                if (G.Count > 0) Q.Add(new Mozliwosc { akcja = "przerwij", nazwa = "Przerwij modlitwę", opis = "wraca do swoich i przez minutę nie idzie się modlić", ids = E(G), ok = true });
                Q.Add(new Mozliwosc { akcja = "oltarz", nazwa = A.laka ? "Do kapliczki" : "Do ołtarza", opis = A.laka ? "idzie do kapliczki w obozie i otwiera okno rytuałów (płacisz krwią)" : "idzie do ołtarza w sali i otwiera okno rytuałów (płacisz krwią)", ids = E(C), ok = true });
                Q.AddRange(mozliwosciPoboznych6_11(A, C));
            }
            if (B.Count > 0)
            {
                var Y = Pielgrzymka.czoloDrogi(A);
                var i = A.rytual.otwarta ? (A.laka ? "stary kamień już pękł" : "pomnik już otwarty") : A.planDrogi != null ? "droga wiernych jest już wykopana" : "droga jeszcze się wyznacza — chwila";
                // 6.11: szyb wykopany, schody w budowie (sim/budowa-schodow.ts) — ten sam rozkaz posyła do budowy schodów
                var bud = Y < 0 && !A.rytual.otwarta && BudowaSchodow.trwaBudowaSchodow(A);
                Q.Add(bud ? new Mozliwosc { akcja = "droga", nazwa = "Buduj schody drogi wiernych", opis = "szyb jest wykopany — od dołu osadzają w nim kamienne stopnie: dwóch murarzy na rusztowaniu, jeden kręci kołowrotem, który opuszcza im stopnie", ids = E(B), ok = true }
                    : new Mozliwosc { akcja = "droga", nazwa = "Kop drogę wiernych", opis = A.laka ? "kopią drogę wiernych: schodami z obozu w dół, do groty ze starym kamieniem — tam modlą się mnisi" : $"kopią drogę wiernych: szyb od wnęki przy sali w dół do starej komnaty z {("dźwignią")}, a z niej drugi szyb w dół, na przedproże lochu; schody stawia się w wykopanym szybie, od dołu", ids = E(B), ok = Y >= 0, powod = i });
                if (I("warsztat") != null) Q.Add(new Mozliwosc { akcja = "warsztat", nazwa = "Pracuj w warsztacie", opis = "ze złota robią krzyże — każdy staje się wiarą", ids = E(B), ok = A.zloto > 0, powod = "nie ma złota" });
                if (I("kuznia") != null) Q.Add(new Mozliwosc { akcja = "kuznia", nazwa = "Pracuj w kuźni", opis = "z żelaza wykuwają części zbroi rycerza", ids = E(B), ok = A.zelazo > 0, powod = "nie ma żelaza" });
            }
            if (o.Count > 0 && I("kuznia") != null)
            {
                var Y = Zbroja.naWieszaku(A).Count;
                Q.Add(new Mozliwosc { akcja = "zbroja", nazwa = "Załóż zbroję", opis = "idzie do kuźni, zdejmuje część z wieszaka i ją zakłada", ids = E(o), ok = Y > 0, powod = "na wieszaku nic nie wisi", koszt = Y > 0 ? $"{Y} na wieszaku" : null });
            }
            // etap 8 (Krąg ze zmianami): dźwignia zamiast kotła — dla każdego, kogo zaznaczysz
            if (mozliwoscDzwigni(A, M) is { } dz) Q.Add(dz);
            // (6.12, prośba użytkownika) małe zapasy — każdy może wziąć wór z jedzeniem, upuścić go i wziąć znowu
            Q.AddRange(mozliwosciWora(A, M));
            if (I("sypialnia") != null) Q.Add(new Mozliwosc { akcja = "sen", nazwa = "Idź spać", opis = "sen w sypialni zdejmuje osłabienia (ok. minuty)", ids = E(M), ok = true });
            return Q;
        }

        /// <summary>
        /// (6.12) „Zrób mały zapas” (okno z procentami), „Upuść wór” i „Weź wór” — dla każdego z ludu (Symulacja/Tobolki.cs).
        /// </summary>
        static IEnumerable<Mozliwosc> mozliwosciWora(Sim sim, List<Creature> zaznaczeni)
        {
            if (!Tobolki.Aktywne(sim) || zaznaczeni.Count == 0) yield break;
            var niosa = zaznaczeni.Where(c => (c.tobolek ?? 0) > 0 || c.tobolekStan == "po" || c.tobolekStan == "pakuje").ToList();
            if (niosa.Count > 0)
                yield return new Mozliwosc
                {
                    akcja = "upusc", nazwa = "Upuść wór", ids = niosa.Select(c => c.id).ToList(), ok = true,
                    opis = "kładzie wór tam, gdzie stoi — zostaje mały zapas, z którego je każdy; pomocnicy dosypią do niego swoje",
                    koszt = $"{Tobolki.liczbaPorcji(niosa.Sum(c => c.tobolek ?? 0))} porcji",
                };
            var wolni = zaznaczeni.Where(Tobolki.wolny).ToList();
            if (wolni.Count > 0)
            {
                var jest = Tobolki.wWorach(sim);
                yield return new Mozliwosc
                {
                    akcja = "tobolek", nazwa = "Zrób mały zapas", ids = wolni.Select(c => c.id).ToList(), ok = jest > 0, powod = "w worach i wiadrach nie ma jedzenia",
                    opis = $"bierze wór i pakuje do niego jedzenie z worów i wiader (5–40%); jeden unosi {Js.Js.S(Tobolki.UDZWIG)} porcji — przy większym zapasie biorą do pomocy innych. Kto niesie wór, je z niego i nie wraca {(sim.laka ? "do obozu" : "do krypty")}",
                };
            }
            var lezy = Tobolki.lezace(sim).Any();
            var moga = zaznaczeni.Where(c => (c.tobolekStan == null || c.tobolekStan == "niesie") && (c.tobolek ?? 0) < Tobolki.UDZWIG && c.niesieTrup == null && c.poTrupa == null && c.rzeznia == null).ToList();
            if (lezy && moga.Count > 0)
                yield return new Mozliwosc
                {
                    akcja = "wezWor", nazwa = "Weź wór", ids = moga.Select(c => c.id).ToList(), ok = true,
                    opis = $"idzie do najbliższego małego zapasu na ziemi i bierze z niego, ile udźwignie ({Js.Js.S(Tobolki.UDZWIG)} porcji)",
                    koszt = $"leży {Tobolki.liczbaPorcji(Tobolki.lezace(sim).Sum(w => w.porcje))} porcji",
                };
        }

        /// <summary>Stara komnata dostępna: pierwszy odcinek drogi wiernych wykuty aż do jej sklepienia.</summary>
        static bool komnataDostepna(Sim sim)
        {
            var w = sim.world;
            // łąka: dźwignia stoi na trawie przy zagrodzie — dojdzie do niej każdy
            if (sim.laka) return true;
            var s1 = w.odcinkiDrogi.Count > 0 ? w.odcinkiDrogi[0] : null;
            if (s1 == null) return false;
            for (var y = w.salaOltarza.y1 + 1; y < w.komnata.y0; y++) if (w.solid((Js.Js.ToInt32(s1.x0) + Js.Js.ToInt32(s1.x1)) >> 1, y)) return false;
            return true;
        }

        /// <summary>
        /// Etap 8 (Krąg ze zmianami): „Do dźwigni — podnieś bramę”. Idą najsilniejsi z zaznaczonych, którzy mają siłę co
        /// najmniej Dzwignia.POTRZEBA (najwyżej dwaj — tyle się mieści); słabszych dźwignia nie przyjmie. Jeden ciągnie
        /// wolniej, dwaj — pełnym tempem.
        /// </summary>
        static Mozliwosc? mozliwoscDzwigni(Sim sim, List<Creature> zaznaczeni)
        {
            var w = sim.world;
            if (w.komnata.x1 < w.komnata.x0 || Pomnik.pomnikRozbity(sim)) return null;
            var juz = Dzwignia.doDzwigni(sim);
            var reszta = zaznaczeni.Where(c => c.polecenie?.dzwignia != true && SLud.rolaPostaci(c) != null).ToList();
            if (reszta.Count == 0) return null;
            var wolne = Math.Max(0, Dzwignia.MIEJSCA.Length - juz.Count);
            var ida = reszta.Where(Dzwignia.dosycSilny).OrderByDescending(Sila.Poziom).ThenBy(c => c.id).Take(wolne).ToList();
            var ciagnacych = juz.Count(Dzwignia.dosycSilny) + ida.Count;
            var ile = Math.Floor(Brama.stanBramy(sim).otwarcie * 100 + 0.5);
            var dostepna = komnataDostepna(sim);
            var P = Js.Js.S(Dzwignia.POTRZEBA);
            return new Mozliwosc
            {
                akcja = "dzwignia", nazwa = "Do dźwigni — podnieś bramę",
                // (łąka: brama zagrody lżejsza — podnosi się trzy razy szybciej, Brama.tikBramy)
                opis = $"ciągnie tylko ten, kto ma siłę co najmniej {P}: dwaj — brama pełna po {(sim.laka ? "13" : "40")} s, jeden sam — po {(sim.laka ? "33" : "100")} s; puszczona opada{(ile != 0 ? $" (teraz {Js.Js.S(ile)}%)" : "")}",
                ids = (ida.Count > 0 ? ida : reszta.Take(1)).Select(c => c.id).ToList(), ok = dostepna && ida.Count > 0,
                powod = !dostepna ? "droga wiernych nie sięga jeszcze komnaty z dźwignią" : wolne == 0 ? "przy dźwigni już ciągnie dwóch"
                    : $"nikt z zaznaczonych nie ma siły {P} (najsilniejszy: {Js.Js.S(reszta.Max(Sila.Poziom))})",
                koszt = ida.Count == 0 ? null : ciagnacych >= 2 ? "dwaj — pełne tempo" : "sam — wolniej",
            };
        }

        /// <summary>
        /// 6.11: „Do kotła — podnieś bramę” (zaklinanie przy kotle w starej komnacie; dwóch naraz podnosi stalową bramę lochu)
        /// i „Módl się za innych” (zostaje i modli się za tych wokół — leczy ich i błogosławi).
        /// </summary>
        static List<Mozliwosc> mozliwosciPoboznych6_11(Sim sim, List<Creature> pobozni)
        {
            var @out = new List<Mozliwosc>();
            var w = sim.world;
            // (etap 8: przy zmianach kręgu kotła nie ma — jest dźwignia, którą może ciągnąć każdy: mozliwoscDzwigni)
            if (w.komnata.x1 >= w.komnata.x0 && !Pomnik.pomnikRozbity(sim) && false)
            {
                // komnata z kotłem dostępna, gdy pierwszy odcinek drogi wiernych jest wykuty do jej sklepienia
                var wykuty = komnataDostepna(sim);
                var zaklina = pobozni.Where(c => c.polecenie?.zaklinaj == true).ToList();
                var b = Brama.stanBramy(sim);
                var ile = Math.Floor(b.otwarcie * 100 + 0.5);
                if (zaklina.Count == 0 || zaklina.Count < pobozni.Count)
                {
                    var reszta = pobozni.Where(c => c.polecenie?.zaklinaj != true).ToList();
                    @out.Add(new Mozliwosc
                    {
                        akcja = "kociol", nazwa = "Do kotła — podnieś bramę",
                        opis = $"idą do kotła w starej komnacie i rzucają zaklęcia; dwóch naraz podnosi stalową bramę lochu (40 s do pełna), a gdy przestaną — brama powoli opada{(ile != 0 ? $" (teraz otwarta w {Js.Js.S(ile)}%)" : "")}",
                        ids = reszta.Select(c => c.id).ToList(), ok = wykuty, powod = "droga wiernych nie sięga jeszcze komnaty z kotłem",
                        koszt = reszta.Count + b.zaklina < BRAMA.potrzeba ? $"potrzeba {Js.Js.S(BRAMA.potrzeba)}" : null,
                    });
                }
            }
            var nieModla = pobozni.Where(c => c.polecenie?.zaInnych != true).ToList();
            if (nieModla.Count > 0) @out.Add(new Mozliwosc
            {
                akcja = "zaInnych", nazwa = "Módl się za innych",
                opis = $"zostaje, gdzie stoi, i modli się za tych wokół ({Js.Js.S(BLOGOSLAWIENSTWO.promien)} kafli): rany się goją, rycerz bije mocniej i szybciej chodzi, {"grabarz szybciej kopie, mnich mocniej się modli"}",
                ids = nieModla.Select(c => c.id).ToList(), ok = true,
            });
            return @out;
        }

        /// <summary>Kopie postaci do portretu (stoją, patrzą w bok, bez ładunku) — żeby nie ruszać tych na mapie.</summary>
        static readonly Dictionary<double, Creature> kopie = new Dictionary<double, Creature>();
        internal static Creature kopiaDoOkna(Creature A, double M)
        {
            if (!kopie.TryGetValue(A.id, out var g)) { g = A.Kopia(); kopie[A.id] = g; }
            Druzyna.przepisz(g, A);
            g.x = 0; g.y = 0; g.vy = 0; g.face = M; g.carry = 0; g.fear = 0; g.mad = 0; g.job = Job.STOI;
            g.odmowa = null; g.naLinie = null; g.naWiadrze = null; g.wspina = null; g.ksiegaT = null;
            if (kopie.Count > 40) kopie.Clear();
            return g;
        }

        internal static void pasek(IPlotno ctx, double M, double g, double B, double C, Styl o, string E, double Q)
        {
            ctx.save(); ctx.font = $"italic {Js.Js.S(Q)}px {Ink.SERIF}"; ctx.textAlign = "left"; ctx.textBaseline = "alphabetic"; ctx.fillStyle = "rgba(214,196,160,0.85)"; ctx.fillText(E, M, g);
            double I = g + Q * 0.4, Y = Math.Max(5, Q * 0.45);
            ctx.fillStyle = "rgba(0,0,0,0.5)"; ctx.beginPath(); ctx.roundRect(M, I, B, Y, Y / 2); ctx.fill();
            ctx.fillStyle = o; ctx.beginPath(); ctx.roundRect(M, I, Math.Max(Y, B * Math.Max(0, Math.Min(1, C))), Y, Y / 2); ctx.fill();
            ctx.strokeStyle = "rgba(204,160,92,0.5)"; ctx.lineWidth = 0.8; ctx.beginPath(); ctx.roundRect(M, I, B, Y, Y / 2); ctx.stroke(); ctx.restore();
        }

        static readonly Regex OSTATNIE_SLOWO = new Regex(@"\s*\S*$");
        internal static List<string> lamLinie(IPlotno ctx, string M, double g, int B)
        {
            var C = new List<string>();
            var o = "";
            foreach (var E in M.Split(' '))
            {
                var Q = o != "" ? $"{o} {E}" : E;
                if (ctx.measureText(Q).width > g && o != "") { C.Add(o); o = E; } else o = Q;
            }
            if (o != "") C.Add(o);
            if (C.Count > B) { C.RemoveRange(B, C.Count - B); C[B - 1] = OSTATNIE_SLOWO.Replace(C[B - 1], "", 1) + "…"; }
            return C;
        }

        internal static Styl barwaRoli(string r, double a) { var b = Druzyna.BARWA_ROLI[r]; return Barwa.Rgba(b.r, b.g, b.b, a); }

        /// <summary>Etap 8: siła za nazwą roli — po kropce, w barwie złota.</summary>
        internal static void napisSily(IPlotno ctx, string tekst, double x, double y)
        {
            ctx.fillStyle = "rgba(204,160,92,0.7)"; ctx.fillText("  ·  ", x, y); x += ctx.measureText("  ·  ").width;
            ctx.fillStyle = "rgba(244,214,150,0.95)"; ctx.fillText(tekst, x, y);
        }

        // ── 17.12: okno postaci według rysunku ────────────────────────────────────────────────────────────────────────
        // Czarna tablica w ramie barwy roli. W lewym górnym rogu łukowy witraż roli (rycerz — miecz, grabarz — kilof,
        // mnich — krzyż), a przed nim popiersie postaci (od pół tułowia do czubka głowy), które oddycha. Obok nazwa roli,
        // pasek życia z sercem i pasek sytości z wątrobą; u góry „okno postaci” i X; na dole sześć pól ①–⑥ — szóstka
        // (klik zaznacza tę postać, z Shiftem dokłada). Możliwości stoją osobno, na kamiennej płytce nad oknem.

        /// <summary>Barwy okna wg roli. Na rysunku niebieski, zielony i żółty — w grze stal, mech grobowy i złoto.</summary>
        public static readonly Dictionary<string, (double r, double g, double b)> BARWA_OKNA = new Dictionary<string, (double, double, double)>
        {
            ["rycerz"] = (134, 170, 224), ["robotnik"] = (126, 168, 98), ["pobozny"] = (232, 184, 86),
        };
        /// <summary>Oddział z różnych ról: rama w złocie.</summary>
        static readonly (double r, double g, double b) BARWA_ODDZIALU = (204, 160, 92);

        /// <summary>Odcień barwy: j &gt; 0 — ku bieli, j &lt; 0 — ku czerni.</summary>
        static (double r, double g, double b) odcien((double r, double g, double b) k, double j) => j >= 0
            ? (k.r + (255 - k.r) * j, k.g + (255 - k.g) * j, k.b + (255 - k.b) * j)
            : (k.r * (1 + j), k.g * (1 + j), k.b * (1 + j));
        static Styl rgb((double r, double g, double b) k, double a) => Barwa.Rgba(Math.Round(k.r), Math.Round(k.g), Math.Round(k.b), a);

        /// <summary>Witraż roli w częściach łuku (u: 0..1 w poprzek, v: 0..1 w dół): godło z jasnego szkła i ołowiane linie.</summary>
        sealed class Witraz { public double[][] godlo = null!, olow = null!; public double su, sv; }

        // rozrysowane z rysunków (łuk 425×506 na arkuszu 2000×1500)
        static readonly Dictionary<string, Witraz> WITRAZE = new Dictionary<string, Witraz>
        {
            ["rycerz"] = new Witraz
            {
                su = 0.5, sv = 0.42,
                godlo = new[]
                {
                    new[] { 0.452, 0.184, 0.499, 0.125, 0.546, 0.184, 0.546, 0.57, 0.452, 0.57 },                     // ostrze
                    new[] { 0.271, 0.625, 0.38, 0.578, 0.499, 0.559, 0.62, 0.578, 0.734, 0.625,
                            0.734, 0.648, 0.62, 0.607, 0.499, 0.594, 0.38, 0.607, 0.271, 0.648 },                      // jelec
                    new[] { 0.48, 0.594, 0.518, 0.594, 0.518, 0.767, 0.48, 0.767 },                                    // rękojeść
                    new[] { 0.499, 0.752, 0.527, 0.785, 0.499, 0.818, 0.471, 0.785 },                                  // głowica
                },
                olow = new[]
                {
                    new[] { 0.459, 0.0, 0.499, 0.128 }, new[] { 0.536, 0.0, 0.499, 0.128 },
                    new[] { 0.259, 0.071, 0.452, 0.194 }, new[] { 0.734, 0.075, 0.546, 0.194 },
                    new[] { 0.0, 0.362, 0.452, 0.549 }, new[] { 1.0, 0.362, 0.546, 0.549 },
                    new[] { 0.0, 0.777, 0.278, 0.638 }, new[] { 1.0, 0.777, 0.725, 0.638 },
                    new[] { 0.466, 0.64, 0.224, 1.0 }, new[] { 0.532, 0.64, 0.776, 1.0 },
                    new[] { 0.482, 0.79, 0.424, 1.0 }, new[] { 0.518, 0.79, 0.569, 1.0 },
                    new[] { 0.499, 0.233, 0.499, 0.535 },
                },
            },
            ["robotnik"] = new Witraz
            {
                su = 0.493, sv = 0.36,
                godlo = new[]
                {
                    new[] { 0.452, 0.174, 0.534, 0.174, 0.534, 0.743, 0.493, 0.775, 0.452, 0.743 },                   // trzonek
                    new[] { 0.176, 0.381, 0.3, 0.262, 0.493, 0.204, 0.69, 0.262, 0.819, 0.381,
                            0.8, 0.392, 0.66, 0.305, 0.493, 0.277, 0.33, 0.305, 0.19, 0.392 },                         // grot kilofa
                },
                olow = new[]
                {
                    new[] { 0.412, 0.0, 0.452, 0.174 }, new[] { 0.584, 0.0, 0.534, 0.174 },
                    new[] { 0.452, 0.21, 0.534, 0.21 },
                    new[] { 0.122, 0.164, 0.318, 0.243 }, new[] { 0.875, 0.164, 0.682, 0.243 },
                    new[] { 0.0, 0.445, 0.176, 0.391 }, new[] { 1.0, 0.445, 0.819, 0.391 },
                    new[] { 0.452, 0.3, 0.047, 1.0 }, new[] { 0.534, 0.3, 0.953, 1.0 },
                    new[] { 0.478, 0.757, 0.412, 1.0 }, new[] { 0.512, 0.757, 0.576, 1.0 },
                },
            },
            ["pobozny"] = new Witraz
            {
                su = 0.494, sv = 0.39,
                godlo = new[]
                {
                    new[] { 0.428, 0.209, 0.56, 0.209, 0.56, 0.348, 0.776, 0.348, 0.776, 0.441, 0.56, 0.441,
                            0.56, 0.777, 0.428, 0.777, 0.428, 0.441, 0.224, 0.441, 0.224, 0.348, 0.428, 0.348 },       // krzyż
                },
                olow = new[]
                {
                    new[] { 0.341, 0.0, 0.428, 0.194 }, new[] { 0.647, 0.0, 0.56, 0.194 }, new[] { 0.428, 0.194, 0.56, 0.194 },
                    new[] { 0.165, 0.134, 0.412, 0.346 }, new[] { 0.824, 0.134, 0.569, 0.346 },
                    new[] { 0.0, 0.283, 0.224, 0.366 }, new[] { 1.0, 0.283, 0.776, 0.366 },
                    new[] { 0.0, 0.628, 0.224, 0.441 }, new[] { 1.0, 0.628, 0.776, 0.441 },
                    new[] { 0.0, 0.974, 0.419, 0.46 }, new[] { 1.0, 0.974, 0.576, 0.46 },
                    new[] { 0.358, 1.0, 0.428, 0.792 }, new[] { 0.64, 1.0, 0.56, 0.792 }, new[] { 0.428, 0.792, 0.56, 0.792 },
                },
            },
        };

        /// <summary>Łuk okna: prostokąt z półkolistym szczytem.</summary>
        static Path2D lukOkna(double x, double y, double w, double h)
        {
            var p = new Path2D(); var r = w / 2;
            p.moveTo(x, y + h); p.lineTo(x, y + r); p.arc(x + r, y + r, r, Math.PI, Math.PI * 2); p.lineTo(x + w, y + h); p.closePath();
            return p;
        }

        /// <summary>Oddech postaci w oknie: -1..1, okres ok. 3,8 s (bez ruchu, gdy gracz wyłączył animacje).</summary>
        static double oddech(Creature c, double czas) => Nastroj.wolnoRuszac() ? JsM.Sin(czas * (2 * Math.PI / 3800) + c.id * 1.7) : 0;

        /// <summary>
        /// Witraż roli i przed nim popiersie postaci: od pół tułowia do czubka głowy, oddycha (pierś wznosi się wokół pasa).
        /// Światło zza szkła drga jak płomień świec.
        /// </summary>
        static void witraz(IPlotno ctx, Sim sim, string rola, Creature? postac, double x, double y, double w, double h, (double r, double g, double b) k, double czas)
        {
            var luk = lukOkna(x, y, w, h); var wz = WITRAZE[rola];
            double U(double u) => x + u * w; double V(double v) => y + v * h;
            var migot = Nastroj.wolnoRuszac() ? 0.9 + 0.1 * JsM.Sin(czas * 1.7e-3) * JsM.Sin(czas * 0.63e-3 + 1) : 1;
            ctx.save(); ctx.clip(luk);
            ctx.fillStyle = rgb(odcien(k, -0.82), 1); ctx.fillRect(x, y, w, h);
            double sx = U(wz.su), sy = V(wz.sv);
            var sw = ctx.createRadialGradient(sx, sy, 1, sx, sy, h * 0.8);
            sw.addColorStop(0, rgb(odcien(k, 0.3), 0.8 * migot)); sw.addColorStop(0.5, rgb(odcien(k, -0.25), 0.5 * migot)); sw.addColorStop(1, rgb(odcien(k, -0.6), 0.25));
            ctx.fillStyle = sw; ctx.fillRect(x, y, w, h);
            // szyby między ołowiem: co druga przyciemniona — klinami od środka godła
            ctx.fillStyle = "rgba(0,0,0,0.16)";
            for (int i = 0; i < 12; i += 2)
            {
                double a0 = i * Math.PI / 6 + 0.2, a1 = a0 + Math.PI / 6;
                ctx.beginPath(); ctx.moveTo(sx, sy); ctx.lineTo(sx + JsM.Cos(a0) * h * 2, sy + JsM.Sin(a0) * h * 2); ctx.lineTo(sx + JsM.Cos(a1) * h * 2, sy + JsM.Sin(a1) * h * 2); ctx.closePath(); ctx.fill();
            }
            void sciezka(double[] p, bool zamknij)
            {
                ctx.beginPath(); ctx.moveTo(U(p[0]), V(p[1]));
                for (int i = 2; i < p.Length; i += 2) ctx.lineTo(U(p[i]), V(p[i + 1]));
                if (zamknij) ctx.closePath();
            }
            // godło: jasne szkło
            foreach (var p in wz.godlo)
            {
                sciezka(p, true);
                var gs = ctx.createLinearGradient(0, y, 0, y + h);
                gs.addColorStop(0, rgb(odcien(k, 0.72), 0.95 * migot)); gs.addColorStop(1, rgb(odcien(k, 0.35), 0.85 * migot));
                ctx.fillStyle = gs; ctx.fill();
            }
            // ołów: ciemna linia z wąskim odblaskiem w barwie roli
            double L = Math.Max(2, w * 0.032);
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            foreach (var (gr, styl) in new[] { (L, (Styl)"rgba(14,11,10,0.95)"), (L * 0.34, rgb(odcien(k, 0.15), 0.6)) })
            {
                ctx.lineWidth = gr; ctx.strokeStyle = styl;
                foreach (var p in wz.olow) { sciezka(p, false); ctx.stroke(); }
                foreach (var p in wz.godlo) { sciezka(p, true); ctx.stroke(); }
            }
            // popiersie przed witrażem
            if (postac != null) popiersie(ctx, sim, postac, x + w * 0.5, y + h, h, czas, w);
            // dół łuku tonie w cieniu — popiersie wyrasta z tablicy, nie wisi w powietrzu
            var cien = ctx.createLinearGradient(0, y + h * 0.72, 0, y + h);
            cien.addColorStop(0, "rgba(8,6,6,0)"); cien.addColorStop(1, "rgba(8,6,6,0.75)");
            ctx.fillStyle = cien; ctx.fillRect(x, y + h * 0.72, w, h * 0.28);
            ctx.restore();
            ctx.save();
            ctx.lineWidth = Math.Max(2.5, w * 0.03); ctx.strokeStyle = rgb(k, 0.95); ctx.stroke(luk);
            ctx.restore();
        }

        /// <summary>
        /// Popiersie: cała postać w skali, przy której dół łuku (`dol`) tnie ją w pół tułowia — nad głową zostaje witraż.
        /// Duszki są upieczone najwyżej na 80 px, więc postać nie rośnie ponad ~2,3 raza (dalej robi się z niej mydło).
        /// Oddycha: pierś i barki rosną i opadają wokół pasa.
        /// </summary>
        static void popiersie(IPlotno ctx, Sim sim, Creature c, double cx, double dol, double wysLuku, double czas, double szer)
        {
            double fh = Math.Min(wysLuku * 1.5, 185), stopy = dol + fh * 0.47, pas = stopy - fh * 0.5, b = oddech(c, czas);
            ctx.save();
            ctx.translate(cx, pas); ctx.scale(1 + 0.012 * b, 1 + 0.024 * b); ctx.translate(0, stopy - pas);
            ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = Math.Max(4, szer * 0.06);
            Figury.rysujPostac(ctx, sim, kopiaDoOkna(c, 1), fh, czas + c.id * 131, "stoi");
            ctx.restore();
        }

        /// <summary>Serce przy pasku życia (bije szybciej, gdy życia mało).</summary>
        static void serce(IPlotno ctx, double cx, double cy, double s, (double r, double g, double b) obrys, double zycie, double czas)
        {
            var tempo = zycie < 0.35 ? 2.6 : 1.1;
            var bicie = Nastroj.wolnoRuszac() ? Math.Pow(Math.Max(0, JsM.Sin(czas * 6.283e-3 * tempo)), 8) : 0;
            ctx.save(); ctx.translate(cx, cy); var sk = s * (1 + 0.07 * bicie); ctx.scale(sk, sk);
            ctx.beginPath();
            ctx.moveTo(0, 0.42);
            ctx.bezierCurveTo(-0.14, 0.3, -0.52, 0.06, -0.5, -0.18);
            ctx.bezierCurveTo(-0.48, -0.5, -0.08, -0.52, 0, -0.24);
            ctx.bezierCurveTo(0.08, -0.52, 0.48, -0.5, 0.5, -0.18);
            ctx.bezierCurveTo(0.52, 0.06, 0.14, 0.3, 0, 0.42);
            ctx.closePath();
            var gr = ctx.createLinearGradient(0, -0.5, 0, 0.45);
            gr.addColorStop(0, "rgba(222,40,30,1)"); gr.addColorStop(1, "rgba(130,10,10,1)");
            ctx.fillStyle = gr; ctx.fill();
            ctx.lineWidth = 0.09; ctx.strokeStyle = rgb(obrys, 0.95); ctx.stroke();
            ctx.fillStyle = "rgba(255,200,180,0.45)"; ctx.beginPath(); ctx.ellipse(-0.24, -0.22, 0.09, 0.05, -0.6, 0, Math.PI * 2); ctx.fill();
            ctx.restore();
        }

        /// <summary>Wątroba przy pasku sytości: dwa płaty, ostry koniec w lewo w dół.</summary>
        static void watroba(IPlotno ctx, double cx, double cy, double s, (double r, double g, double b) obrys)
        {
            ctx.save(); ctx.translate(cx, cy); ctx.scale(s, s);
            ctx.beginPath();
            ctx.moveTo(-0.42, 0.3);
            ctx.bezierCurveTo(-0.56, 0.06, -0.46, -0.28, -0.14, -0.3);
            ctx.bezierCurveTo(0.1, -0.32, 0.4, -0.36, 0.52, -0.27);
            ctx.bezierCurveTo(0.57, -0.12, 0.4, 0.02, 0.18, 0.04);
            ctx.bezierCurveTo(0.0, 0.06, -0.15, 0.12, -0.24, 0.24);
            ctx.bezierCurveTo(-0.3, 0.33, -0.37, 0.35, -0.42, 0.3);
            ctx.closePath();
            var gr = ctx.createLinearGradient(0, -0.35, 0, 0.3);
            gr.addColorStop(0, "rgba(160,52,22,1)"); gr.addColorStop(1, "rgba(98,26,10,1)");
            ctx.fillStyle = gr; ctx.fill();
            ctx.lineWidth = 0.08; ctx.strokeStyle = rgb(obrys, 0.95); ctx.stroke();
            ctx.strokeStyle = "rgba(60,14,6,0.6)"; ctx.lineWidth = 0.035; ctx.beginPath(); ctx.moveTo(0.04, -0.3); ctx.quadraticCurveTo(0.02, -0.1, -0.12, 0.08); ctx.stroke();
            ctx.restore();
        }

        /// <summary>Pasek okna: rama w barwie roli, ciemny żłób, wypełnienie z odblaskiem u góry.</summary>
        static void pasekOkna(IPlotno ctx, double x, double y, double w, double h, double v, (double r, double g, double b) wypelnienie, (double r, double g, double b) rama, bool alarm, double czas)
        {
            v = Math.Max(0, Math.Min(1, v));
            ctx.save();
            ctx.fillStyle = "rgba(0,0,0,0.6)"; ctx.fillRect(x, y, w, h);
            if (v > 0)
            {
                var gr = ctx.createLinearGradient(0, y, 0, y + h);
                gr.addColorStop(0, rgb(odcien(wypelnienie, 0.25), 1)); gr.addColorStop(0.45, rgb(wypelnienie, 1)); gr.addColorStop(1, rgb(odcien(wypelnienie, -0.35), 1));
                ctx.fillStyle = gr; ctx.fillRect(x, y, w * v, h);
            }
            var puls = alarm && Nastroj.wolnoRuszac() ? 0.5 + 0.5 * JsM.Sin(czas * 8e-3) : 0;
            ctx.lineWidth = Math.Max(1.5, h * 0.22); ctx.strokeStyle = alarm ? Barwa.Rgba(236, 80, 60, 0.6 + 0.4 * puls) : rgb(rama, 0.9);
            ctx.strokeRect(x, y, w, h);
            ctx.restore();
        }

        static string wielka(string s) => s.Length == 0 ? s : s.Substring(0, 1).ToUpperInvariant() + s.Substring(1);

        /// <summary>Szóstka do pól ①–⑥: lud z rolą, po kolei (żywi i polegli, póki ich ciało jest w świecie).</summary>
        public static List<Creature> szostka(Sim sim) => sim.creatures.Where(c => SLud.rolaPostaci(c) != null).OrderBy(c => c.id).Take(6).ToList();

        static readonly string[] CYFRY = { "1", "2", "3", "4", "5", "6" };

        /// <summary>Pole ①–⑥: popiersie członka szóstki (głowa i barki), kreska życia, numer w kółku; wybrany — jasna rama.</summary>
        static void poleSzostki(IPlotno ctx, Sim sim, Creature? c, int nr, double x, double y, double s, bool wybrany, bool nad,
            (double r, double g, double b) barwaOkna, double czas)
        {
            var rola = c != null ? SLud.rolaPostaci(c) : null;
            var k = rola != null ? BARWA_OKNA[rola] : barwaOkna;
            bool zywy = c != null && !c.dead;
            ctx.save();
            ctx.fillStyle = "rgba(8,7,6,0.95)"; ctx.fillRect(x, y, s, s);
            if (c != null)
            {
                ctx.save(); ctx.beginPath(); ctx.rect(x, y, s, s); ctx.clip();
                var tl = ctx.createRadialGradient(x + s * 0.5, y + s * 0.42, 1, x + s * 0.5, y + s * 0.5, s * 0.75);
                tl.addColorStop(0, rgb(odcien(k, -0.45), zywy ? 0.7 : 0.25)); tl.addColorStop(1, rgb(odcien(k, -0.85), 0.6));
                ctx.fillStyle = tl; ctx.fillRect(x, y, s, s);
                if (!zywy) ctx.globalAlpha = 0.35;
                double fh = s * 1.75, stopy = y + s * 0.2 + fh * 0.98;
                ctx.translate(x + s * 0.5, stopy);
                Figury.rysujPostac(ctx, sim, kopiaDoOkna(c, 1), fh, czas + c.id * 131, "stoi");
                ctx.restore();
                if (!zywy)
                {
                    ctx.strokeStyle = "rgba(200,190,170,0.7)"; ctx.lineWidth = Math.Max(2, s * 0.04); ctx.lineCap = "round";
                    ctx.beginPath(); ctx.moveTo(x + s * 0.5, y + s * 0.3); ctx.lineTo(x + s * 0.5, y + s * 0.78); ctx.moveTo(x + s * 0.36, y + s * 0.44); ctx.lineTo(x + s * 0.64, y + s * 0.44); ctx.stroke();
                }
                else
                {
                    double hh = Math.Max(3, s * 0.06), z = Math.Max(0, Math.Min(1, c.hp / SLud.maxHp(sim, c)));
                    ctx.fillStyle = "rgba(0,0,0,0.7)"; ctx.fillRect(x + s * 0.08, y + s - hh - s * 0.07, s * 0.84, hh);
                    ctx.fillStyle = z < 0.35 ? "rgba(236,70,50,1)" : "rgba(196,34,26,1)"; ctx.fillRect(x + s * 0.08, y + s - hh - s * 0.07, s * 0.84 * z, hh);
                }
            }
            // rama pola i numer w kółku
            var gr = Math.Max(2, s * 0.035);
            if (wybrany) { ctx.shadowColor = rgb(odcien(k, 0.2), 0.9); ctx.shadowBlur = s * 0.12; }
            ctx.lineWidth = wybrany ? gr * 1.5 : gr; ctx.strokeStyle = rgb(wybrany ? odcien(k, 0.35) : k, wybrany ? 1 : nad ? 0.95 : c != null ? 0.7 : 0.35);
            ctx.strokeRect(x, y, s, s); ctx.shadowBlur = 0;
            double r = s * 0.1, ox = x + s * 0.16, oy = y + s * 0.16;
            ctx.fillStyle = "rgba(8,7,6,0.75)"; ctx.beginPath(); ctx.arc(ox, oy, r, 0, Math.PI * 2); ctx.fill();
            ctx.lineWidth = Math.Max(1.2, r * 0.16); ctx.strokeStyle = rgb(k, c != null ? 0.95 : 0.45); ctx.stroke();
            ctx.font = $"{Js.Js.S(r * 1.45)}px {Ink.SERIF_PISMO}"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillStyle = rgb(k, c != null ? 1 : 0.5); ctx.fillText(CYFRY[nr], ox, oy + r * 0.08);
            ctx.restore();
        }

        /// <summary>Opis do wolnego miejsca pod paskami: dwa wiersze (zamiar albo kto pod kursorem; stany i siła).</summary>
        static void opisPostaci(IPlotno ctx, Sim sim, List<Creature> B, Creature? nadPolem, double x, double y, double szer, double f)
        {
            ctx.save(); ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            var E = nadPolem ?? (B.Count == 1 ? B[0] : null);
            if (E != null)
            {
                var rola = SLud.rolaPostaci(E);
                string w1 = nadPolem != null
                    ? $"{wielka(rola != null ? SLud.NAZWA_ROLI[rola] : "")} {Overlay.creatureName(E)}{(E.dead ? " — poległ" : $" — życie {Js.Js.S(Math.Ceiling(E.hp))} z {Js.Js.S(SLud.maxHp(sim, E))}")}"
                    : !string.IsNullOrEmpty(E.zamiar) ? $"Teraz: {E.zamiar}." : "Czeka.";
                ctx.font = $"italic {Js.Js.S(f)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(232,214,180,0.95)";
                ctx.fillText(lamLinie(ctx, w1, szer, 1)[0], x, y);
                if (E.dead) { ctx.restore(); return; }
                var stany = SLud.stanyPostaci(sim, E).Take(2).ToList();
                double xx = x, y2 = y + f * 1.45;
                ctx.font = $"{Js.Js.S(f * 0.92)}px {Ink.SERIF}";
                foreach (var st in stany)
                {
                    var t = $"• {st.nazwa}   ";
                    ctx.fillStyle = st.uspiony == true ? "rgba(190,180,160,0.85)" : st.dobry ? "rgba(250,226,150,0.98)" : "rgba(236,112,96,0.98)";
                    ctx.fillText(t, xx, y2); xx += ctx.measureText(t).width;
                }
                ctx.fillStyle = "rgba(244,214,150,0.95)";
                ctx.fillText($"siła {Js.Js.S(Sila.Poziom(E))} ({Js.Js.S(Math.Floor(Sila.Postep(E) * 100))}% do {Js.Js.S(Sila.Poziom(E) + 1)})", xx, y2, Math.Max(10, x + szer - xx));
            }
            else
            {
                var N = new[] { "rycerz", "pobozny", "robotnik" }.Select(d => (r: d, n: B.Count(c => SLud.rolaPostaci(c) == d))).Where(d => d.n > 0).ToList();
                ctx.font = $"{Js.Js.S(f)}px {Ink.SERIF}";
                double xx = x;
                for (int i = 0; i < N.Count; i++)
                {
                    var t = liczebnik(N[i].n, N[i].r) + (i < N.Count - 1 ? "  ·  " : "");
                    ctx.fillStyle = rgb(BARWA_OKNA[N[i].r], 0.95); ctx.fillText(t, xx, y); xx += ctx.measureText(t).width;
                }
                ctx.font = $"{Js.Js.S(f * 0.92)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(244,214,150,0.95)";
                ctx.fillText($"najsilniejszy: siła {Js.Js.S(B.Max(Sila.Poziom))}", x, y + f * 1.45);
            }
            ctx.restore();
        }

        /// <summary>Ile wysokości zajmie płytka możliwości przy tej szerokości.</summary>
        static double wysokoscMozliwosci(int ile, double i) => i * 0.9 + i * 1.6 + Math.Max(1, Math.Ceiling(ile / 2.0)) * (Math.Max(30, i * 2.3) + 6) + i * 2.6;

        /// <summary>Możliwości (dawniej w oknie pod niszą): kamienna płytka nad oknem postaci, dwie kolumny przycisków i opis.</summary>
        static void rysujMozliwosci(IPlotno ctx, Sim M, List<Creature> B, Creature? E, List<Mozliwosc> Q, double K, double S, double I, double U, double i,
            (double x, double y) kursor, double czas, List<PoleOkna> o)
        {
            const double h = 2, k = 6; double Y = i * 0.9, a = Math.Max(30, i * 2.3), D = Math.Ceiling(Q.Count / h);
            bool J(Obszar N) => kursor.x >= N.x && kursor.x <= N.x + N.w && kursor.y >= N.y && kursor.y <= N.y + N.h;
            Panele.panelKamien(ctx, K, S, I, U, 8);
            var p = S + Y * 0.6;
            ctx.save(); ctx.font = $"{Js.Js.S(i * 0.72)}px {Ink.SERIF}"; ctx.textAlign = "center";
            const string c = "M O Ż L I W O Ś C I"; var tt = ctx.measureText(c).width;
            ctx.strokeStyle = "rgba(204,160,92,0.4)"; ctx.lineWidth = 1; ctx.beginPath(); ctx.moveTo(K + Y, p + i * 0.55); ctx.lineTo(K + I / 2 - tt / 2 - 8, p + i * 0.55); ctx.moveTo(K + I / 2 + tt / 2 + 8, p + i * 0.55); ctx.lineTo(K + I - Y, p + i * 0.55); ctx.stroke();
            ctx.fillStyle = "rgba(224,168,96,0.85)"; ctx.fillText(c, K + I / 2, p + i * 0.8); ctx.restore();
            double j = p + i * 1.6, e = (I - Y * 2 - k) / h;
            Mozliwosc? n = null;
            if (Q.Count == 0)
            {
                ctx.save(); ctx.font = $"italic {Js.Js.S(i * 0.9)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(200,184,150,0.8)"; ctx.textAlign = "center";
                ctx.fillText("nic szczególnego — wskaż na mapie, dokąd ma iść", K + I / 2, j + a * 0.6); ctx.restore();
            }
            for (int z = 0; z < Q.Count; z++)
            {
                var N = Q[z];
                var d = new Obszar(K + Y + z % h * (e + k), j + Math.Floor(z / h) * (a + k), e, a); var dd = J(d);
                if (dd) n = N;
                ctx.save();
                if (N.pilne)
                {
                    var A2 = Nastroj.wolnoRuszac() ? 0.5 + 0.5 * JsM.Sin(czas * 6e-3) : 0.7;
                    ctx.shadowColor = Barwa.Rgba(230, 60, 40, 0.5 + 0.4 * A2); ctx.shadowBlur = 8 + 8 * A2;
                }
                ctx.beginPath(); ctx.roundRect(d.x, d.y, d.w, d.h, 5);
                var YA = ctx.createLinearGradient(0, d.y, 0, d.y + d.h);
                YA.addColorStop(0, "#090706"); YA.addColorStop(1, "#17120e"); ctx.fillStyle = YA; ctx.fill(); ctx.shadowBlur = 0;
                if (dd && N.ok)
                {
                    ctx.save(); ctx.clip();
                    var A3 = ctx.createRadialGradient(d.x + d.w * 0.3, d.y + d.h * 1.1, 2, d.x + d.w * 0.3, d.y + d.h, d.w * 0.7);
                    A3.addColorStop(0, "rgba(255,160,70,0.3)"); A3.addColorStop(1, "rgba(255,160,70,0)"); ctx.fillStyle = A3; ctx.fillRect(d.x, d.y, d.w, d.h); ctx.restore();
                }
                ctx.strokeStyle = N.pilne ? "rgba(210,80,60,0.9)" : dd && N.ok ? "rgba(222,206,172,0.6)" : "rgba(222,206,172,0.16)"; ctx.lineWidth = 1; ctx.stroke();
                double EA = d.h * 0.42, KA = d.x + 6 + EA, qA = d.y + d.h / 2;
                IkonyHud.ikonaMozliwosci(ctx, N.akcja, KA, qA, EA * 1.9, czas, N.ok ? dd ? 1 : 0.75 : 0.3);
                double GA = KA + EA + 7, PA = d.x + d.w - GA - 5;
                ctx.textAlign = "left"; ctx.textBaseline = "alphabetic"; ctx.font = $"{Js.Js.S(i * 0.95)}px {Ink.SERIF}"; ctx.fillStyle = N.ok ? "rgba(244,230,200,0.98)" : "rgba(170,156,134,0.7)"; ctx.fillText(N.nazwa, GA, d.y + d.h * 0.47, PA);
                string kto = "";
                if (E == null)
                {
                    var A4 = SLud.rolaPostaci(M.creatureById(N.ids[0])!); var gM = N.ids.Count == B.Count;
                    kto = N.akcja == "cud" ? "przy pierwszym mnichu" : gM ? "wszyscy" : A4 != null ? liczebnik(N.ids.Count, A4) : "";
                }
                var vA = string.Join(" · ", new[] { kto, N.koszt }.Where(x => !string.IsNullOrEmpty(x)));
                if (vA != "")
                {
                    ctx.font = $"italic {Js.Js.S(i * 0.76)}px {Ink.SERIF}"; ctx.fillStyle = N.ok ? "rgba(214,180,120,0.9)" : "rgba(150,130,110,0.6)"; ctx.fillText(vA, GA, d.y + d.h * 0.82, PA);
                }
                ctx.restore(); o.Add(new PoleOkna { akcja = N.akcja, x = d.x, y = d.y, w = d.w, h = d.h });
            }
            var T = j + Math.Max(1, D) * (a + k) + i * 0.2;
            ctx.save(); ctx.textAlign = "left"; ctx.font = $"italic {Js.Js.S(i * 0.82)}px {Ink.SERIF}";
            var x = n; var L = x != null ? x.ok ? x.opis : $"teraz nie: {x.powod ?? ""}" : "dotknij mapy — idą tam (w skałę: kopią) · prawy przycisk — odznacz";
            ctx.fillStyle = x != null && !x.ok ? "rgba(236,128,100,0.95)" : x != null ? "rgba(240,222,180,0.95)" : "rgba(190,172,140,0.75)";
            var ll = lamLinie(ctx, L, I - Y * 2, 2);
            for (int z = 0; z < ll.Count; z++) ctx.fillText(ll[z], K + Y, T + i * 0.9 + z * i * 1.1);
            ctx.restore();
        }

        /// <param name="miejsce">
        /// 2.12: płyta sięga do dołu ekranu, a obok leży księga — okno kończy się przed nią (`prawa`, w razie potrzeby
        /// węższe), a gdy się tam nie zmieści — stoi nad pasem z księgą (`gora`).
        /// </param>
        public static List<PoleOkna> rysujOknoPostaci(IPlotno ctx, Sim M, Plate g, List<Creature> B, (double x, double y) kursor, double czas, (double prawa, double gora)? miejsce = null)
        {
            if (B.Count == 0) return new List<PoleOkna>();
            var o = new List<PoleOkna>(); var E = B.Count == 1 ? B[0] : null; var Q = mozliwosciPostaci(M, B);
            var lider = B[0]; var rolaLidera = SLud.rolaPostaci(lider) ?? "pobozny";
            var role = new HashSet<string?>(B.Select(c => SLud.rolaPostaci(c)));
            var barwa = role.Count == 1 ? BARWA_OKNA[rolaLidera] : BARWA_ODDZIALU;
            double W = Math.Floor(Math.Max(420, Math.Min(600, g.w * 0.34)) + 0.5);
            var nadPasem = false;
            if (miejsce is { } mi && g.x + 12 + W > mi.prawa)
            {
                var wz = Math.Floor(mi.prawa - g.x - 12);
                if (wz >= 400) W = wz; else nadPasem = true;
            }
            double H = Math.Floor(W / 2.02 + 0.5), X = g.x + 12;
            double i = Math.Max(12, Math.Min(15, W * 0.026)), PH = Math.Floor(wysokoscMozliwosci(Q.Count, i) + 0.5), odstep = 8;
            double Y = nadPasem ? miejsce!.Value.gora - H : g.y + g.h - H - 12;
            Y = Math.Max(g.y + 12 + PH + odstep, Y);
            bool w(double x, double y, double ww, double hh) => kursor.x >= x && kursor.x <= x + ww && kursor.y >= y && kursor.y <= y + hh;

            // jedno tło na płytkę możliwości i okno (samouczek patrzy, gdzie się zaczyna i czy coś pod nim leży)
            o.Add(new PoleOkna { akcja = "tlo", x = X, y = Y - odstep - PH, w = W, h = PH + odstep + H });
            // możliwości — osobno, nad oknem
            rysujMozliwosci(ctx, M, B, E, Q, X, Y - odstep - PH, W, PH, i, kursor, czas, o);

            // tablica: czerń w ramie barwy roli
            ctx.save();
            ctx.beginPath(); ctx.roundRect(X, Y, W, H, 3);
            var tlo = ctx.createLinearGradient(0, Y, 0, Y + H); tlo.addColorStop(0, "rgba(17,14,13,0.97)"); tlo.addColorStop(1, "rgba(9,8,8,0.97)");
            ctx.fillStyle = tlo; ctx.shadowColor = "rgba(0,0,0,0.7)"; ctx.shadowBlur = 14; ctx.fill(); ctx.shadowBlur = 0;
            var ramka = Math.Max(2, W * 0.0055);
            ctx.lineWidth = ramka; ctx.strokeStyle = rgb(barwa, 0.95); ctx.stroke();
            ctx.lineWidth = 1; ctx.strokeStyle = "rgba(0,0,0,0.85)"; ctx.beginPath(); ctx.roundRect(X + ramka * 1.5, Y + ramka * 1.5, W - ramka * 3, H - ramka * 3, 2); ctx.stroke();
            ctx.restore();

            // witraż z popiersiem
            witraz(ctx, M, rolaLidera, lider, X + W * 0.0255, Y + H * 0.048, W * 0.217, H * 0.522, barwa, czas);

            // nazwa roli (grupa: mnoga albo „Oddział”), a za nią drobniej imię albo liczba
            double f = H * 0.078, tx = X + W * 0.268;
            ctx.save(); ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            var nazwa = E != null ? wielka(SLud.NAZWA_ROLI[rolaLidera]) : role.Count == 1 ? wielka(SLud.NAZWA_ROLI_MNOGA[rolaLidera]) : "Oddział";
            ctx.font = $"{Js.Js.S(f * 1.15)}px {Ink.SERIF_PISMO}"; ctx.fillStyle = rgb(odcien(barwa, 0.12), 1);
            ctx.shadowColor = rgb(barwa, 0.45); ctx.shadowBlur = f * 0.5;
            ctx.fillText(nazwa, tx, Y + H * 0.237); ctx.shadowBlur = 0;
            var nx = tx + ctx.measureText(nazwa).width;
            ctx.font = $"italic {Js.Js.S(f * 0.62)}px {Ink.SERIF}"; ctx.fillStyle = "rgba(214,196,160,0.75)";
            ctx.fillText(E != null ? $"  ·  {Overlay.creatureName(E)}" : $"  ·  {Js.Js.S(B.Count)}", nx, Y + H * 0.237);
            ctx.restore();

            // u góry: „Q · steruj”, „okno postaci”, X
            double px = X + W * 0.739, py = Y + H * 0.046, pw = W * 0.182, ph = H * 0.066;
            ctx.save();
            ctx.beginPath(); ctx.roundRect(px, py, pw, ph, ph / 2);
            ctx.fillStyle = "rgba(10,8,8,0.9)"; ctx.fill(); ctx.lineWidth = Math.Max(1.5, ramka * 0.8); ctx.strokeStyle = rgb(barwa, 0.9); ctx.stroke();
            ctx.font = $"{Js.Js.S(ph * 0.62)}px {Ink.SERIF_PISMO}"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = rgb(odcien(barwa, 0.1), 0.95);
            ctx.fillText("okno postaci", px + pw / 2, py + ph / 2 + 0.5, pw - ph * 0.6);
            double xs = H * 0.095, xx0 = X + W * 0.975 - xs, xy0 = Y + H * 0.031;
            var nadX = w(xx0 - 4, xy0 - 4, xs + 8, xs + 8);
            ctx.lineCap = "square"; ctx.lineWidth = Math.Max(2, ramka * 1.25); ctx.strokeStyle = nadX ? rgb(odcien(barwa, 0.45), 1) : rgb(barwa, 0.9);
            ctx.beginPath(); ctx.moveTo(xx0, xy0); ctx.lineTo(xx0 + xs, xy0 + xs); ctx.moveTo(xx0 + xs, xy0); ctx.lineTo(xx0, xy0 + xs); ctx.stroke();
            ctx.restore();
            o.Add(new PoleOkna { akcja = "zamknij", x = xx0 - 4, y = xy0 - 4, w = xs + 8, h = xs + 8 });
            // 1.12: „Q · steruj” — przejmij tę postać (z grupy: pierwszą zaznaczoną); to samo, co klawisz Q
            o.Add(PasekSterowania.przyciskPrzelacz(ctx, px - 10, py + ph / 2, Math.Max(12, f * 0.72), "steruj", "steruj", kursor));

            // paski: życie z sercem, sytość z wątrobą (grupa: średnio)
            double zycie = B.Average(c => Math.Max(0, c.hp / SLud.maxHp(M, c))), syt = B.Average(c => 1 - c.hunger);
            double by = Y + H * 0.36, bh = Math.Max(6, H * 0.046), lf = f * 0.82;
            ctx.save(); ctx.textAlign = "center"; ctx.textBaseline = "alphabetic"; ctx.font = $"{Js.Js.S(lf)}px {Ink.SERIF_PISMO}";
            ctx.fillStyle = rgb(odcien(barwa, 0.25), 0.92); ctx.fillText("życie", X + W * 0.432, by - bh * 0.55);
            var glodny = B.Any(c => c.hunger > 0.6);
            ctx.fillStyle = glodny ? (Styl)"rgba(236,112,96,0.98)" : rgb(odcien(barwa, 0.25), 0.92); ctx.fillText(glodny ? "sytość — głodny!" : "sytość", X + W * 0.754, by - bh * 0.55);
            ctx.restore();
            pasekOkna(ctx, X + W * 0.311, by, W * 0.243, bh, zycie, (200, 24, 18), barwa, zycie < 0.35, czas);
            pasekOkna(ctx, X + W * 0.625, by, W * 0.258, bh, syt, (96, 176, 58), barwa, glodny, czas);
            serce(ctx, X + W * 0.3, by + bh * 0.5, H * 0.1, barwa, zycie, czas);
            watroba(ctx, X + W * 0.626, by + bh * 0.4, H * 0.125, barwa);

            // szóstka ①–⑥
            var sz = szostka(M); var wybrani = new HashSet<double>(B.Select(c => c.id));
            double sy = Y + H * 0.639, ss = W * 0.147, sp = W * 0.1617; Creature? nadPolem = null;
            for (int n = 0; n < 6; n++)
            {
                double sx = X + W * 0.0255 + n * sp; var c = n < sz.Count ? sz[n] : null;
                var nad = c != null && w(sx, sy, ss, ss);
                if (nad) nadPolem = c;
                poleSzostki(ctx, M, c, n, sx, sy, ss, c != null && wybrani.Contains(c.id), nad, barwa, czas);
                if (c != null && !c.dead) o.Add(new PoleOkna { akcja = $"postac:{Js.Js.S(c.id)}", x = sx, y = sy, w = ss, h = ss });
            }

            // wolne miejsce pod paskami: zamiar i stany (albo kto pod kursorem na polu szóstki)
            opisPostaci(ctx, M, B, nadPolem, tx, Y + H * 0.49, X + W * 0.975 - tx, Math.Max(11, f * 0.62));
            return o;
        }
    }
}
