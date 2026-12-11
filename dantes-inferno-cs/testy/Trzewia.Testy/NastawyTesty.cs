using Trzewia.Nastawy;

namespace Trzewia.Testy;

/// <summary>Nastawy z pliku JSON nadpisują liczby z kodu; literówki i złe typy trafiają do ostrzeżeń i niczego nie psują.</summary>
public class NastawyTesty
{
    [Fact]
    public void NadpisanieZJson()
    {
        var stare = NastawySwiat.SWIAT.jaskinie.prog;
        var ost = NastawyJson.Wczytaj(typeof(NastawySwiat), "{ \"SWIAT\": { \"jaskinie\": { \"prog\": 0.65, \"literowka\": 1 }, \"szerokosc\": \"zle\" } }", "swiat.json");
        try
        {
            Assert.Equal(0.65, NastawySwiat.SWIAT.jaskinie.prog);
            Assert.Equal(192.0, NastawySwiat.SWIAT.szerokosc);                 // zły typ — zostaje z kodu
            Assert.Contains(ost, o => o.Contains("literowka"));
            Assert.Contains(ost, o => o.Contains("szerokosc"));
        }
        finally { NastawySwiat.SWIAT.jaskinie.prog = stare; }
    }
}
