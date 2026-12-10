// 8.12 (prośba użytkownika): „Niech każda postać ma pochodnię, która daje małą ilość światła. Światła na mapie nie ma
// w ogóle oprócz tarasu i startowego pomieszczenia, do którego światło trafia z góry przez dziurę.”
//
// Nastawy MROK (Nastawy/Mrok.cs) są wygenerowane z Alphy 1 i test pilnuje ich zgodności z TS — dlatego zasady tej
// ciemności stoją tu, po stronie C#. Co świeci, gdy `TylkoPochodnie`:
//  - taras (powierzchnia nad SURFACE_Y) — pełny dzień, z miękkim przejściem w mrok pod powierzchnią;
//  - krypta startowa (jasna sala z ołtarzem): dzień z szybu nad ołtarzem (i węższym szybem kosza), świece ołtarza;
//  - pochodnie ludu — mały krąg wokół każdej postaci (ten sam dla grabarza, mnicha i rycerza);
//  - to, co i tak trwa chwilę albo jest zagrożeniem lub wrogiem: błyski Cudu, iskry kruszcu, magma, pieczęć (boss).
// Gasną: lampa siedziby, obozy, spiżarnie, wiadra, rdzeń, gotowe pomieszczenia (kuźnia, warsztat, sypialnia — ich ogień
// i świeca palą się tylko przy pracy), ogień lochu (świece komnaty, pochodnie przedproża, kosze, latarnia przy dźwigni)
// i świecące kafle ryciny (kuźnia, rdzeń, grzybnia, kryształ, kapliczka).
namespace Trzewia.Rysunek
{
    public static class Ciemnosc
    {
        /// <summary>Wyłącznik: false — dawne światła Alphy 1 (lampki, siedziba, obozy, pomieszczenia, ogień lochu…).</summary>
        public static bool TylkoPochodnie = true;

        /// <summary>
        /// Krycie mroku poza światłem (Alpha 1: 0,58; w pauzie 0,38) — dzielone jak dotąd przez suwak jasności
        /// (domyślnie 1,25 → 0,74 i 0,6): to, co już odkopane, ledwie majaczy; w pauzie trochę jaśniej, bo planujesz.
        /// </summary>
        public static double Krycie = 0.93, KryciePauza = 0.75;

        /// <summary>Promień światła pochodni w mroku (kafle) — mały; Alpha 1 dawała grabarzowi 7,6.</summary>
        public static double Pochodnia = 3.3;

        /// <summary>Pochodnia na mapie świateł oprawy (Visual/SwiatloOprawy): promień (kafle) i siła ognia.</summary>
        public static double PochodniaOprawy = 2.6, MocPochodni = 0.8;

        /// <summary>Pochodnia na rycinie (światło ludu wpisane w kreskę): promień (kafle) i moc.</summary>
        public static double PochodniaRyciny = 3.4, MocPochodniRyciny = 0.36;

        /// <summary>
        /// Otoczenie mapy świateł oprawy: tyle jasności zostaje tam, gdzie nie sięga żadne światło (dotąd 0,74). Nie niżej —
        /// mapa świateł kładzie się też na plany, zaznaczenie i rozkazy na płycie.
        /// </summary>
        public static double Otoczenie = 0.66;

        /// <summary>Ile kafli pod powierzchnią dzień z tarasu gaśnie w mrok.</summary>
        public static double PrzejscieTarasu = 2.5;
    }
}
