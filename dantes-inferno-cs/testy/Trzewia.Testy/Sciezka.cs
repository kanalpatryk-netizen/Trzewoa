namespace Trzewia.Testy;

static class Sciezka
{
    /// <summary>Folder testy/ (dane wzorców) — szukany w górę od folderu programu testów.</summary>
    public static readonly string Testy = Znajdz();
    static string Znajdz()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "zlote"))) d = d.Parent;
        if (d != null) return d.FullName;
        d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "testy", "zlote"))) d = d.Parent;
        return Path.Combine(d!.FullName, "testy");
    }
}
