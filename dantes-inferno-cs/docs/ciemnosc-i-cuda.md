# Ciemność, pochodnie i modlitwa o cud (8.12)

Prośba użytkownika (8.12):

> „Niech każda postać ma pochodnie, która daje mała ilość światła. Usuń minimapę kompletnie zrobimy ja w przyszłości od
> nowa. Światła na mapie nie ma w ogóle oprócz tarasu i startowego pomiessczenia do którego światło trafia z góry przez
> dziurę, pobożni mogą przy ołtarzu modlić o cuda, cudów dodamy dużo później. A to czy zostanie pobożny wysłuchany będzie
> zależeć od poziomu szczęścia którym też zajmiemy się później bo będzie skomplikowany i nie będzie się dało go podejrzeć,
> będzie go widzieć tylko gra”

## Minimapy nie ma

- Plik `Interfejs/Minimapa.cs` usunięty, a z nim rysowanie w rogu płyty, klik w minimapę i jej kadr w wyroku.
- Płyta świata zajmuje całą prawą kolumnę, aż do ramy (`Plyta.cs`: `right = EKRAN.ramaPlyty`).
- Dwie rzeczy, które mieszkały w tym pliku, a nie są minimapą, przeszły do `Interfejs/Znaczniki.cs`:
  - strzałka przy krawędzi kadru, gdy cel jest poza nim;
  - znacznik ludu.
- Nowa minimapa będzie zrobiona od nowa, osobno.

## Ciemność

Zasady stoją w `Rysunek/Swiat/Ciemnosc.cs`, a nie w nastawach `MROK`: te są wygenerowane z Alphy 1, a test
`NastawyTesty.JakWTs` pilnuje ich zgodności z TS. Wyłącznik `Ciemnosc.TylkoPochodnie` (domyślnie włączony) wraca do
dawnych świateł.

### Co świeci

- **Taras kręgu:** pełny dzień nad powierzchnią, z miękkim przejściem w mrok przez 2,5 kafla pod nią.
- **Krypta startowa:**
  - światło dnia z szybu nad ołtarzem („dziura” w stropie);
  - węższy snop z szybu kosza;
  - świece ołtarza.
- **Pochodnia każdej postaci:**
  - mały krąg światła o promieniu 3,3 kafla (Alpha 1 dawała grabarzowi 7,6);
  - na mapie świateł oprawy to ogień o promieniu 2,6 kafla i sile 0,8, który lekko migocze (każda postać inaczej);
  - ten sam krąg mają grabarz, mnich i rycerz;
  - sąsiad z pochodnią rozjaśnia postać obok.
- **Rzeczy krótkie albo groźne:**
  - błyski Cudu i iskry kruszcu;
  - magma i znak w skale;
  - pieczęć, pomnik i poświata Cerbera.

### Co zgasło

- **Siedziba i spiżarnie:** lampa siedziby, obozy, spiżarnie, wiadra i rdzeń.
- **Gotowe pomieszczenia:**
  - ogień kuźni, żar tygla i świeca sypialni palą się tylko wtedy, gdy ktoś tam pracuje (`Pokoje.ktosPracuje`);
  - pusta kuźnia jest ciemna.
- **Loch:**
  - świece komnaty i pochodnie przedproża;
  - kosze z ogniem i latarnia przy dźwigni;
  - ogniste piekło lochu nad komnatą.
- **Świecące kafle ryciny:** kuźnia, rdzeń, grzybnia, kryształ, kapliczka. Magma i znak świecą dalej.

### Liczby

| | | |
|---|---|---|
| krycie mroku poza światłem | 0,93 (pauza 0,75) | Alpha 1: 0,58 / 0,38 |
| otoczenie mapy świateł | 0,66 | dotąd 0,74 |

Krycie mroku dzieli się, jak dotąd, przez suwak jasności. Przy domyślnej jasności 1,25 wychodzi 0,74 w grze i 0,6
w pauzie: odkopane miejsca ledwie widać, a w pauzie widać trochę więcej, żeby dało się planować. Otoczenie nie schodzi
niżej, bo mapa świateł kładzie się też na plany, zaznaczenie i rozkazy na płycie.

## Pochodnie w rękach

Pochodnię rysuje model póz (`Ludzie/Animacje.cs` → `Pochodnia`, `Ludzie/PostacRysunek.cs` → `Pochodnia`): drzewce,
smolna głowica, trzy języki płomienia (zawsze w górę) i poświata. Wszystkie 24 arkusze ludzi są wypieczone na nowo
(`--wypiecz-ludzi`), a światło pochodni w arkuszach ma kolor 255/150/62, promień 0,5 h i siłę 0,34.

Gdzie jest pochodnia:

Mnich i rycerz:

| | gdzie pochodnia |
|---|---|
| stoi, idzie, biegnie, schody, kuca, odmawia | w dalszej (lewej) dłoni; rycerz z tarczą z kuźni — za pasem na plecach |
| modli się, je, śpi, czyta, buduje, kopie, kręci | wbita w ziemię obok |
| walka, wspinaczka i reszta | za pasem na plecach |

Grabarz niesie pochodnię tam, gdzie dawniej latarnię:

- w dalszej dłoni w drodze i w spoczynku;
- wbitą w ziemię obok przy kuciu kilofem, budowie, kręceniu, czołganiu, modlitwie, jedzeniu i śnie;
- za pasem przy wspinaczce, upadku, sklejaniu i ciągnięciu.

Na mapie płomień pochodni w arkuszu lekko migocze: jasność i promień światła wypieczonego w arkuszu oraz mały
addytywny błysk w miejscu płomienia (`Duszek.Rysuj(..., migot)`, `DuszkiLudu.MigotPochodni`). Z ustawieniem
„Ogranicz ruch” migotania nie ma.

## Modlitwa o cud

- **Okno ołtarza:** nowy rytuał „Modlitwa o cud” (`Symulacja/Cuda.cs`):
  - za darmo, trwa 20 s;
  - opis mówi tylko: „Czy zostanie wysłuchany — tego nie wie nikt”.
- **Odprawianie:** jak inne rytuały odprawia go pobożny stojący przy ołtarzu.
  - Jeśli zginie albo odejdzie, modlitwa jest przerwana. Krew nie wraca, bo modlitwa nic nie kosztowała.
- **Koniec modlitwy:** gra losuje ze szczęścia, czy niebo go wysłuchało.
  - Wysłuchany dostaje cud z listy `Cuda.CUDA` (losowanie z wagami, każdy cud ma swój skutek).
  - **Lista jest na razie pusta** („cudów dodamy dużo później”), więc i wysłuchany, i niewysłuchany słyszy w kronice
    to samo: „Mnich modlił się przy ołtarzu o cud. Niebo milczy.” Z napisu nie da się wyczytać szczęścia.
- **Liczniki w zapisie:** `StanOltarza.modlitwOCud`, `wysluchanych`, `cudow`.
- **Boty się o cud nie modlą**, więc ich partie (i losowania) są takie same jak przed zmianą.
- **Rysunek:** krąg i promienie przy ołtarzu w kolorze bladego złota (255/246/214).

### Szczęście

`Symulacja/Szczescie.cs`:

- poziom 0..1 w `StanLudu.szczescie`, na start 0,35;
- na razie szansa wysłuchania równa się poziomowi.

Szczęście jest **ukryte**:

- klasa jest `internal`, więc interfejs gry (inny projekt) w ogóle jej nie widzi;
- nie pokazuje go ani księga, ani okno ołtarza, ani panel dewelopera;
- widzi go tylko symulacja (i testy).

Jak szczęście rośnie i spada, zostaje na później — „będzie skomplikowany”.

## Testy

`CudaTesty`:

- modlitwa za darmo, 20 s, kończy się „Niebo milczy”, a liczniki rosną;
- bez pobożnego przy ołtarzu modlitwy nie ma;
- przerwana nie zwraca krwi;
- wysłuchanie zależy od szczęścia: przy 1 zawsze, przy 0 nigdy, przy 0,5 mniej więcej co drugi raz, a ten sam stan
  losowania daje ten sam wynik;
- szczęście jest ukryte (nie jest publiczne) i przetrwa zapis;
- boty się nie modlą.

`RycinaTesty`:

- `WCiemnosciSwiecaTylkoPochodnie`: na rycinie świeci tylko pochodnia każdej żywej postaci ludu (ten sam promień i moc
  u wszystkich), a dawne światła dawały więcej źródeł.
- `OdbitkaJakWTs` porównuje odbitkę z wzorcem TS piksel w piksel. Wzorzec ma dawne światła Alphy 1, więc test idzie
  z wyłącznikiem `Ciemnosc.TylkoPochodnie = false`: sprawdza wierność przeniesienia algorytmu, a nie nowy wygląd. Testy
  idą po kolei (`Usings.cs`), więc przełączenie nie wpływa na inne.

Pełny zestaw: 307 testów, wszystkie przechodzą (`DuszkiTesty` z pochodniami w arkuszach mieszczą się w progach).
