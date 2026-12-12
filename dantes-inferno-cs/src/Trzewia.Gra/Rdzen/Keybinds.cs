// Klawisze gry. Nazywają się jak KeyboardEvent.key (' ', 'Escape', 'ArrowUp', '+', 'q'…) — tłumaczy je Okno/Klawisze.cs;
// przypisania gracza leżą w klawisze.json (Dokumenty\My Games\Trzewia).
using System;
using System.Collections.Generic;

namespace Trzewia.Rdzen
{

/// <summary>Wszystkie akcje gry z przypisanymi klawiszami (w ustawieniach jest tylko „Przywróć domyślne”).</summary>
public enum Akcja
{
    pauza, szybciej, wolniej, zapis, wczytaj, menu,
    /// <summary>Cyfry 2–3: Módl się i Cud zaznaczonego mnicha („1” — dawny Nakarm, zniknął razem ze starym samouczkiem — nic nie robi).</summary>
    zasiej, szept, znak,
    narzedzie1, narzedzie2, narzedzie3, narzedzie4,
    kamera, przyblizenie, oddalenie, odNowa, legenda, zapiski,
    robotnicy, pobozni, rycerz, kopDroge, odwolaj, planuj,
    /// <summary>1.12: samodzielne sterowanie zaznaczoną postacią albo jej okno (EkranGry.Sterowanie.cs).</summary>
    sterowanie,
    /// <summary>2.12: atlas tablic — przycisk atlasu przy księdze usunięty (EkranGry.PanelDolny.cs), został klawisz.</summary>
    atlas,
    /// <summary>12.12: okno ekwipunku zaznaczonej (albo sterowanej) postaci — to samo, co kwadracik ze skrzynią w jej oknie.</summary>
    ekwipunek,
}

public static class Keybinds
{

    /// <summary>Domyślne klawisze — w tej kolejności akcjaDlaKlawisza szuka przypisania.</summary>
    static readonly (Akcja akcja, string klawisz)[] DOMYSLNE =
    {
        (Akcja.menu, "Escape"), (Akcja.pauza, " "), (Akcja.szybciej, "+"), (Akcja.wolniej, "-"),
        (Akcja.zasiej, "1"), (Akcja.szept, "2"), (Akcja.znak, "3"),
        // 1.12: Q — sterowanie postacią i jej okno (z rytem w ręku Q dalej bierze pierwsze narzędzie — EkranGry.klawisz)
        (Akcja.sterowanie, "q"),
        (Akcja.narzedzie1, ""), (Akcja.narzedzie2, "w"), (Akcja.narzedzie3, "e"), (Akcja.narzedzie4, "r"),
        (Akcja.kamera, "c"), (Akcja.przyblizenie, "]"), (Akcja.oddalenie, "["),
        (Akcja.zapis, "z"), (Akcja.wczytaj, "x"), (Akcja.odNowa, "n"), (Akcja.legenda, "l"), (Akcja.zapiski, "k"), (Akcja.atlas, "t"),
        (Akcja.ekwipunek, "i"),
        (Akcja.robotnicy, "a"), (Akcja.pobozni, "s"), (Akcja.rycerz, "d"), (Akcja.kopDroge, "g"), (Akcja.odwolaj, "v"), (Akcja.planuj, "b"),
    };

    const string PLIK = "klawisze.json";

    /// <summary>Przypisania: akcja → klawisz (pusty — bez klawisza).</summary>
    public static readonly Dictionary<Akcja, string> klawisze = Wczytaj();

    static Dictionary<Akcja, string> Domyslne()
    {
        var d = new Dictionary<Akcja, string>();
        foreach (var (a, k) in DOMYSLNE) d[a] = k;
        return d;
    }

    static Dictionary<Akcja, string> Wczytaj()
    {
        var k = Domyslne();
        try
        {
            var raw = Gospodarz.Pliki.Czytaj(PLIK);
            if (raw == null) return k;
            if (!(Json.Czytaj(raw) is Dictionary<string, object?> z)) return k;
            foreach (var para in z)
                if (Enum.TryParse<Akcja>(para.Key, out var a) && Enum.IsDefined(typeof(Akcja), a)) k[a] = para.Value as string ?? "";
        }
        catch (Exception e) { Dziennik.Pisz($"klawisze nieczytelne, biorę domyślne: {e.Message}"); }
        return k;
    }

    static void Zapisz()
    {
        var z = new Dictionary<string, object?>();
        foreach (var (a, _) in DOMYSLNE) z[a.ToString()] = klawisze[a];
        Gospodarz.Pliki.Zapisz(PLIK, Json.Pisz(z));
    }

    public static void przywrocDomyslne()
    {
        foreach (var (a, k) in DOMYSLNE) klawisze[a] = k;
        Zapisz();
    }

    /// <summary>Nazwa klawisza do wyświetlenia na ryciny sposób.</summary>
    public static string nazwaKlawisza(string k)
    {
        if (string.IsNullOrEmpty(k)) return "—";
        if (k == " ") return "spacja";
        if (k == "Escape") return "esc";
        if (k == "ArrowUp") return "↑";
        if (k == "ArrowDown") return "↓";
        if (k == "ArrowLeft") return "←";
        if (k == "ArrowRight") return "→";
        return k.Length == 1 ? k.ToUpperInvariant() : k;
    }

    /// <summary>Klawisze, które działają zawsze, o ile gracz nie przypisał ich do czegoś innego.</summary>
    static readonly Dictionary<string, Akcja> ZAPASOWE = new Dictionary<string, Akcja> { ["Escape"] = Akcja.menu, ["p"] = Akcja.menu };

    public static Akcja? akcjaDlaKlawisza(string k)
    {
        var low = k.Length == 1 ? k.ToLowerInvariant() : k;
        foreach (var (a, _) in DOMYSLNE)
        {
            var bind = klawisze[a];
            if (string.IsNullOrEmpty(bind)) continue;
            if (bind == low || bind == k) return a;
        }
        if (ZAPASOWE.TryGetValue(low, out var zapas) || ZAPASOWE.TryGetValue(k, out zapas)) return zapas;
        return null;
    }
}
}
