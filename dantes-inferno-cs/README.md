# TRZEWIA — Dante's Inferno w C# (najnowsza wersja)

**Dante's Inferno** to gra w trzecim kręgu piekła Dantego, kręgu żarłoków (zbudowana na Alphie 1, ale samej Alphy 1
w niej nie ma): film na początek, lej piekła w burzy,
setki potępionych w błocie, Cerber z trzema paskami życia (po jednym na głowę — wygrywa się, ścinając wszystkie trzy).
W tym folderze jest ta gra przeniesiona na C# (.NET 10, SkiaSharp, SDL3) jako program na Windows i Linuksa — razem ze
wszystkim, co zrobiono w niej po przeniesieniu (etapy 1–8, 16–26.11). To najnowsza wersja Dante's Inferno.
Wersja w przeglądarce (TypeScript), od której wszystko się zaczęło: [`../dantes-inferno-beta-1.0/`](../dantes-inferno-beta-1.0/).

Skąd: gałąź `oprawa/cerber` (commit `d8f70cd`, 26.11), folder `trzewia-cs/` — przeniesiony tu 30.11 (prośba
użytkownika: „stwórz nowy folder i odnośnik na głównej stronie z najnowszą wersją dantes inferno w c#”). Folder
[`../trzewia-cs/`](../trzewia-cs/) (sama Alpha 1 w C#) zostaje bez zmian.

## Do pobrania

| | |
|---|---|
| Windows | [**Trzewia-Dantes-Inferno-win-x64.zip**](https://github.com/kanalpatryk-netizen/Trzewoa/releases/download/dantes-inferno-cs/Trzewia-Dantes-Inferno-win-x64.zip) — rozpakuj i uruchom `Trzewia-Dantes-Inferno\Trzewia.exe` |
| Linux | [**Trzewia-Dantes-Inferno-linux-x64.tar.gz**](https://github.com/kanalpatryk-netizen/Trzewoa/releases/download/dantes-inferno-cs/Trzewia-Dantes-Inferno-linux-x64.tar.gz) — `tar -xzf Trzewia-Dantes-Inferno-linux-x64.tar.gz`, potem `./Trzewia-Dantes-Inferno/Trzewia` |

Paczki buduje automat (`.github/workflows/dantes-inferno-cs.yml`) po każdej zmianie w tym folderze na `main` i podmienia
je w wydaniu [„Dante's Inferno w C#”](https://github.com/kanalpatryk-netizen/Trzewoa/releases/tag/dantes-inferno-cs).
Nową paczkę rozpakuj do pustego folderu (nie na starą) — gra sprawdza przy starcie, czy wszystkie pliki są z jednej paczki.

## Co jest w tej wersji

Względem Dante's Inferno beta 1.0 w przeglądarce (szczegóły, pomiary i decyzje: [`docs/plan-oprawy-cerber.md`](docs/plan-oprawy-cerber.md)):

- **Kopanie ziemi** (od 10.12): skała i ziemia nie znikają już kostkami — grabarz odłupuje je kawałek po kawałku,
  a urobek sypie mu się pod nogi. Przed kuciem przygotowuje kilof, łopatę i kosz, latarnię wiesza na ścianie (nie
  świeci już z jego ręki) i przenosi ją dopiero, gdy jej światło do niego nie sięga; urobek ładuje łopatą do kosza
  i wynosi do **dołu na urobek**, który gracz wyznacza w menu budowy. Szczegóły niżej, w „Kopanie ziemi”.
- **Księga — prosta i czytelna** (od 2.12): płaska ciemna oprawa, dwie gładkie karty i wyraźne pismo, bez poświat
  i efektów; role w prostych ramkach z liczbą w rogu, zasoby jako płaska ikona, nazwa i liczba, pod krwią pasek
  z progiem rytuału. Szczegóły niżej, w „Księga”.
- **Dół ekranu** (od 2.12): płyta sięga do samego dołu ekranu, księga leży na niej — bez pustych miejsc po bokach
  i bez przycisków pod płytą (atlas pod klawiszem T). Na górnej krawędzi księgi trzy okrągłe medaliony: mały „odwołaj
  rozkaz” po lewej, z księgą pośrodku (chowa ją w dół ekranu i wysuwa — po schowaniu na dole jest tylko on) i z młotkiem
  po prawej (menu budowy). Szczegóły niżej, w „Dół ekranu”.
- **Sterowanie postacią** (od 1.12): kliknięta postać jest od razu pod twoim sterowaniem — WASD albo strzałki ją
  prowadzą (grabarz w skałę kuje), cyfry 1–9 wybierają jej możliwości z paska sterowania; **Q** przełącza na okno
  postaci i z powrotem (bez napisów pomocniczych na ekranie — od 2.12). Szczegóły niżej, w „Sterowanie postacią”.
- **Tylko Dante's Inferno** (od 30.11): w menu nie ma przełącznika na Alphę 1 — gra zawsze jest Dante's Inferno.
  Alpha 1 w C# to osobna gra w [`../trzewia-cs/`](../trzewia-cs/).
- **Światło** (etap 1): mapa świateł, błyski zdarzeń, jasna krawędź postaci od ognia; w ustawieniach „Mniej błysków”.
- **Czytelność walki** (etap 2): etykiety nad postaciami nie nachodzą na siebie, kamera bliżej w walce z Cerberem,
  postać za Cerberem prześwituje przez niego na szaro, czytelniejsza minimapa, bez systemowych emoji w napisach.
- **„Uderzenie”** (etap 3): krótkie zatrzymanie przy mocnych trafieniach i ścięciach, wstrząs kamery (suwak siły
  w ustawieniach), iskry, krew, pył, lot ściętej głowy, jedzenie, wiara i krew lecą do licznika w księdze.
- **Przerywniki** (etapy 4 i 7b): wejście Cerbera z pieczęci, osobny film przy każdym ścięciu głowy, konanie Cerbera
  bez znikania trupa w jednej klatce, miejsce na napisy końcowe po wygranej.
- **Styl „rycina”** (etap 5, ryciny Doré): Cerber i ludzie przez narzędzie `tools/ink-pipeline`; zlecenie dla grafika
  w `docs/art-brief-cerber.md`.
- **Walka** (etapy 6a–7b): obrażenia według wzorów użytkownika (`docs/walka/wzory.md`), bez Cieni Żarłoków — walczy się
  tylko z Cerberem, każda głowa ma swój atak (pitbull gryzie, wilk wyje, doberman zieje ogniem), Cerber ma 2,9 × tyle
  życia, rycerz i Cerber walczą naprzeciw siebie (bez kręcenia się), naprawione błędy znalezione w partiach bota.
- **Nowi ludzie** (etap 7d): grabarze, mnisi, rycerz, żarłoki, Dante i Wergiliusz rysowani od nowa kodem, z nowymi
  animacjami; poprawiony film na początek i scena wejścia (etap 7c).
- **Siła i dźwignia** (etap 8): każdy ma poziom siły (rośnie od chodzenia, kopania i walki); zamiast kotła w starej
  komnacie stoi dźwignia, która podnosi bramę lochu — ciągnąć może tylko ktoś z siłą co najmniej 4 (dwaj — szybko,
  jeden — dużo wolniej).

Nową oprawę (światło, czytelność, „uderzenie”, przerywniki, rycina, nowi ludzie) włącza i wyłącza naraz klawisz **F9**
(na starcie: `--oprawa wl|wyl`). Zasady Dante's Inferno jak w wersji TS — symulacja bit w bit, bez zmian z etapów 6–8 —
przywracają razem przełączniki `--krag-zmiany wyl` i `--walka stara`.

### Kopanie ziemi (10.12)

Prośba użytkownika: „Zajmij się systemem kopania, usuń system bloków — ma to być rzeczywisty system kamieni i ziemi,
który się wykopuje kawałek po kawałku, ale nie w takich kostkach jak teraz. Dodatkowo dodaj cały system animacji
kopania, czyli kopacz idący kopać pierwsze przygotowuje sobie łopatę, kilof, rzeczy, żeby zbierać tę ziemię i wywozić
ją na górę, a pochodnię stawia na ścianie, a nie pod sobą, i ta pochodnia wtedy nie ma być częścią jego postaci — bierze
ją i stawia gdzie indziej dopiero, gdy światło do niego nie sięga. Ziemię będzie trzeba gdzieś wynosić, gracz sam
będzie musiał zbudować dół, do którego będzie się wywoziło ziemię”.

- **Skała bez kostek.** Kuty kafel nie jaśnieje już kwadratem i nie pęka siatką rys — rycina odłupuje z niego bryły
  (w skale kanciaste, w ziemi kruche, grudkowate) od strony korytarza, w miarę postępu kucia; świeża ściana dostaje
  kontur tam, gdzie bryła odpadła, a stary kontur nad wykutą wnęką znika (`Rysunek/Swiat/Odlamki.cs`, `Engraver.cs`).
- **Urobek.** To, co odpadło, nie znika: sypie się pod nogi kopiącego w kupki ziemi i kamieni (rysowane przy
  przodku). Gdy przy przodku leży 16 miar urobku (wykuty kafel to jedna miara), grabarz przestaje kuć i go wynosi;
  gdy przy tym samym przodku pracuje dwóch, jeden nosi, a drugi kuje dalej. Urobek z kopania samego dołu idzie
  na wał przy jego krawędzi, a gruz, którym Cerber zasypał drogę, grabarz odkopuje bez przerw na wynoszenie.
- **Cykl pracy grabarza** (`Symulacja/KopanieZiemi.cs`): przygotowuje narzędzia (kładzie latarnię, bierze kosz na
  plecy, kilof i łopatę) → wiesza latarnię na haku w ścianie za plecami → kuje → przy pełnym przodku łopatą ładuje
  urobek do kosza (po 4 miary na rzut, kosz mieści 16) → niesie kosz do dołu → wysypuje (strumień ziemi) → wraca. Gdy
  przodek odejdzie od latarni dalej, niż sięga jej światło (10 kafli), wraca po nią, zdejmuje ją i wiesza bliżej; zbyt
  daleką (albo gdy porzuci kopanie) zostawia — dopala się i gaśnie — i zapala nową. Każda faza ma swoją animację
  (`Rysunek/Ludzie/AnimacjeKopania.cs`, wypiek: nowe strony arkuszy grabarzy w `dane/grafika/duszki-ludzie`; stare
  klatki bez zmian), a kosz na plecach widać też w chodzie, wspinaczce i kuciu.
- **Światło.** Latarnia wisi na ścianie i to ona świeci (mapa świateł, mrok, rycina) — grabarz z latarnią na haku
  nie świeci już sam; dopalająca się latarnia słabnie.
- **Dół na urobek** — nowy szablon w menu „Budowa” (i pod klawiszem B): przeciągasz go w bok od miejsca, gdzie stoi
  lud, na 2–8 kafli; ma 3 rzędy od tej wysokości w dół — w podłodze sali to dół, w ścianie szybu komora. Kują go
  wskazani grabarze (przy krawędziach wiszą liny). Gotowy dół mieści 8 miar na kafel; pełne rzędy zasypują się od dna,
  a pełny dół znika — trzeba wykopać nowy. Bez dołu grabarze nie mają gdzie wysypać urobku: stają przy przodku
  i czekają, a kronika przypomina o dole. Bot sam wyznacza dół przy drodze wiernych. Tablica atlasu „Urobek i dół”.
- **Grunt pod nogami** (uwaga użytkownika po pierwszym filmie: „Dlaczego ziemia lata w powietrzu? Ona ma mieć cały
  system swojej fizyki. I tak samo robotnicy? Dlaczego lewitują?”). W surowym szybie drogi (zanim staną stopnie)
  symulacja pozwala stać w każdym kafelku — to drabina — więc kupki i grabarze zostawali w powietrzu. Teraz:
  - urobek leży tylko na litym gruncie: z drabiny, liny i stopni szybu spada na dno, a gdy spod kupki wykuć kafel —
    zsypuje się niżej;
  - grabarz kuje, ładuje, wysypuje, szykuje narzędzia i wiesza latarnię tylko stojąc na gruncie (dno szybu, podłoga,
    postawione stopnie, kładka nad dołem — `KopanieZiemi.stanowisko`); kto wisi na drabinie albo linie (bo np. drugi
    wykuł mu kafel spod nóg), schodzi po niej na dno; stanowiska przy czole drogi i przy planach wyznacza się tylko
    na gruncie; kto w przejściu jeszcze uderzy z drabiny, rysuje się na drabinie, a nie w powietrzu z kilofem;
  - nad skrajnymi kolumnami gotowego dołu leży kładka na kołkach — z niej wysypuje się urobek, także do komory
    w ścianie szybu, pod którą szyb zszedł już w dół (wchodzi się na nią z drabiny);
  - dół zaczyna się przy gruncie; plan dołu, którego nie da się już kuć z gruntu, bot skreśla i wyznacza nowy.
- **Balans:** kucie z kilofem idzie 2,4 × szybciej, bo wynoszenie urobku to teraz osobna praca (dawniej „kucie”
  liczyło w sobie wszystko). Partia bota i tak trwa dłużej niż dawniej (13–14,5 minuty): na ziarnach 1–20 droga
  wiernych jest gotowa po 8,3–11,2 minutach, a partia kończy się po 15–19 minutach — bot wygrywa wszystkie 20. Grunt
  pod nogami (zejścia po drabinie na dno) dokłada do drogi średnio ok. pół minuty.
- **Droga do wiadra po drabinie:** z dna głębokiego szybu do wiadra pnie się po drabinie, a wspina się wolniej, niż
  chodzi (`K.wspinanie`). Czas na tę drogę liczy się więc kafel po kaflu — w górę w tempie wspinaczki
  (`Stworzenia3`: `podrozDoWiadra`). Dawniej czas kończył się kilkadziesiąt kafli przed wiadrem, grabarz odpuszczał
  wiadro i wracał głodny na dno (ziarno 13: dwaj grabarze i rycerz umierali z głodu przed walką z Cerberem).
- **Wyłącznik:** `--kopanie wyl` (albo `--krag-zmiany wyl`) — dawne kucie kaflami; bez zmian Kręgu nowe pola stanu
  zostają puste, więc zgodność z TS (zapis, skrót stanu, ryciny piksel w piksel) jest jak dawniej.
- Podgląd (`TRZEWIA_PODGLAD=1 dotnet test --filter PodgladKopania`): zrzuty z gry `testy/wyniki/kopanie-*.png`, bryły
  z bliska `bryly-*.png`, arkusz póz `pozy-kopania.png`, menu `menu-budowy.png`. Film z całego cyklu (kamera za
  grabarzem, podpisy faz, nudne odcinki przyspieszone): `TRZEWIA_PODGLAD=1 TRZEWIA_FILM=KATALOG dotnet test --filter
  PodgladKopania.Film`, potem `ffmpeg -framerate 30 -i KATALOG/k%05d.jpg -c:v libx264 -pix_fmt yuv420p film.mp4`.

### Sterowanie postacią (1.12)

Prośba użytkownika: „po kliknięciu w jakąś postać domyślnie ma być włączony tryb kontrolowania jej i używania wtedy
każdej z perek danej postaci; można przełączać widok okna postaci i samodzielnego kontrolowania klikając Q”.

- **Klik w postać na mapie** zaznacza ją i od razu oddaje ci ją w ręce. Zamiast okna postaci w lewym dolnym rogu płyty
  stoi **pasek sterowania**: portret, imię, rola i siła, życie i sytość, zamiar, a pod spodem jej **możliwości** („perki”
  z okna postaci: Cud, Módl się, Do ołtarza, Za innych, Kop drogę wiernych, Do dźwigni, warsztat, kuźnia, zbroja, sen,
  naprawa liny — każda postać ma swoje) jako pola z cyframi. Najechanie na pole mówi, co robi albo czemu teraz nie;
  nad głową postaci świeci złota strzałka, a u stóp — strona, w którą ją prowadzisz. Kamera idzie za nią.
- **Klawisze w czasie sterowania:** WASD albo strzałki — idzie (po podłodze, stopień w górę i do dwóch w dół, po linie
  i schodach w górę i w dół); grabarz trzymany na skałę ją kuje (z ukosem w górę — wykuwa schodki, w dół — kuje pod
  sobą). Puszczony klawisz — staje i czeka. **1–9** — możliwość z paska (to samo, co klik w pole). **Q** — okno postaci
  (dawne: rozkazy myszą, pełne opisy możliwości) i z powrotem; w oknie jest też przycisk „Q · steruj”, a na pasku
  „Q · okno postaci”. Klik na mapie dalej daje rozkaz „idź tam”, prawy przycisk i Esc odznaczają (koniec sterowania).
- W czasie sterowania WASD to ruch, a cyfry to możliwości postaci — medaliony ról (A/S/D) i „Nakarm” (1) działają, gdy
  nikim nie sterujesz (Q albo Esc). Ramka, medalion roli w księdze i Shift+klik zaznaczają jak dawniej — z oknem
  postaci; Q przy grupie przejmuje pierwszą zaznaczoną postać. Z rytem w ręku Q dalej bierze pierwsze narzędzie.
- Sterowanie nie zmienia zasad gry: ruch to zwykłe rozkazy „idź tam” / „kop tam” wydawane co kilka kafli w stronę,
  którą trzymasz, więc postać chodzi tymi samymi drogami co na rozkaz myszą, sama je, gdy jest głodna, i sama walczy
  z Cerberem. Jedyna zmiana w symulacji: rozkaz ze sterowania może iść „dokładnie na ten kafel” (`Polecenie.dokladnie`)
  — inaczej krok o jeden kafel (pod ścianę, pod linę) by nie doszedł; zwykłe rozkazy bez zmian, zgodność z TS też.
- Kod: `src/Trzewia.Gra/Aplikacja/Screens/EkranGry.Sterowanie.cs` (tryb, klawisze, ruch),
  `src/Trzewia.Gra/Rysunek/Interfejs/PasekSterowania.cs` (pasek), `Druzyna.rysujSterowanego` (strzałka nad głową),
  klawisz `sterowanie` w `src/Trzewia.Gra/Rdzen/Keybinds.cs` (Q; dawne „Narzędzie I” bez klawisza). Testy:
  `testy/Trzewia.Testy/SterowanieTesty.cs` (zrzut paska: `testy/wyniki/sterowanie.png`).

### Księga — prosta i czytelna (2.12)

Prośby użytkownika: najpierw „zmień i ulepsz dużo bardziej w klimacie gry wygląd tej głównej książki i informacji na
niej, wszystko łącznie z ikonkami zmodernizuj” — powstał piekielny grymuar (żelazne okucia, żar, przypalone karty,
iskry, poświaty) — a potem: „nie, książka ma być łatwa w odczycie, prosta, bez dużej ilości specjalnych efektów,
wygląda to strasznie jak AI”. Została więc ciemna jak reszta gry, ale płaska i spokojna
(`src/Trzewia.Gra/Rysunek/Interfejs/Ksiega.cs`):

- **Oprawa i karty:** gładka ciemnobrązowa oprawa z cienką ramką, dwie gładkie karty, kreska grzbietu. Bez tekstur,
  przypaleń, wstążek i żaru; pod księgą tylko delikatny cień.
- **Pismo:** proste kroje (Tytuł w nagłówkach, Tekst w reszcie), bez przechyłu, cieni i rozstrzelenia; jasny kolor kości
  na ciemnej karcie. Nagłówki „Twoi potępieni” i „Zasoby” z cienką kreską pod spodem.
- **„Twoi potępieni”:** trzy proste ramki z postacią roli; w prawym górnym rogu odznaka z liczbą (czerwona, przy zerze
  szara), pod ramką nazwa. Zaznaczona rola ma złotą ramkę i złotą nazwę, ramka pod kursorem jaśnieje, pusta rola jest
  przygaszona.
- **„Zasoby”:** w dwóch kolumnach płaska ikona z ciemnym obrysem (w stylu młotka obok księgi: krzyż, kropla
  napełniona do poziomu krwi, udziec, sztabka, samorodek, złożone dłonie napełnione oddaniem), obok nazwa i duża
  liczba; przy zmianie liczba na chwilę rośnie, a obok wznosi się „+N”. Pod krwią cienki pasek do pełna z kreską progu
  najtańszego rytuału; za mało krwi — liczba czerwona. „Nakarm” to płaskie czerwone kółko z „+” na rogu ikony
  jedzenia (szare, gdy nie stać).
- **Dymki** (Nakarm, krew, oddanie) — ciemne tabliczki z cienką ramką.
- **Medaliony nad księgą** (księga, młotek, „odwołaj rozkaz”) — płaskie ciemne kółka z cienką ramką: pod kursorem
  jaśniejsze, przy otwartym menu budowy złota ramka; w medalionie płaska otwarta księga (`ZakladkaKsiegi.cs`).
- Ten sam styl mają zwinięta księga z walki z bossem i ikony lecące do księgi (wiara, krew, jedzenie).
- Oprawa i karty rysują się raz na rozmiar i leżą w pamięci. Arkusz stanów do oglądania:
  `testy/Trzewia.Testy/KsiegaTesty.cs` → `testy/wyniki/ksiega-1366x820.png`, `ksiega-1920x1080.png`, `ksiega-ekran-*.png`.

### Dół ekranu: księga na płycie, chowany panel (2.12)

Prośby użytkownika (ze zrzutami z obrysowanymi na czerwono miejscami), po kolei:
1. „Na wysokości krańca czerwonej linii i na szerokości środka książki dodaj ikonkę malutkiej książki, po jej kliknięciu
   wszystko, co jest w tym czerwonym obrębie, ma się schować w dół ekranu i zostać tylko ta mała ikonka książki, która
   może znowu cały ten panel przesunąć do góry.”
2. „Gdy panel jest zwinięty, to na dole nie widać żadnego panelu nawet milimetra, tylko na środku ta ikonka książki”
   — okrągła i „rzeczywiście wyglądająca jak książka”.
3. „Przy otwartej księdze usuń te przestrzenie, budowę zostaw na razie, potem ją gdzieś upchniemy. Usuń każdy przycisk
   tam za wyjątkiem budowy i odwołania rozkazu.”
4. „Usuń te napisy pomocowe — »WASD/strzałki« i tak dalej.”
5. (z obrazkiem młotka) „Daj tę ikonę obok tej ikony książki i ma to być menu budowy, i usuń ten przycisk buduj. I dodaj
   jeszcze obok ikonkę małą z odwołaniem rozkazu i usuń ten przycisk też po prawej — odwołaj rozkaz.”

Jak jest teraz:
- **Płyta sięga zawsze do samego dołu ekranu.** Księga leży na niej w pasie u dołu, w tym samym miejscu co dawniej —
  pustej ściany po bokach księgi już nie ma. Okno postaci i pasek sterowania w lewym
  dolnym rogu płyty kończą się przed księgą (w razie potrzeby są trochę węższe), a gdy się tam nie mieszczą (wąski
  ekran) — stoją nad pasem z księgą.
- **Bez przycisków pod płytą:** okrągły przycisk atlasu, rząd przycisków (wróć do swoich, zapiski, zapis) i płyty
  „Budowa” i „odwołaj rozkaz” zniknęły. Atlas i reszta są pod klawiszami: **C** — wróć do swoich, **K** — zapiski,
  **Z** — zapisz, **L** — klucz do ryciny i nowy **T** — atlas; budowa i odwołanie rozkazu — w medalionach (niżej)
  i jak dawniej pod **B** i **V**.
- **Medalion z księgą** na górnej krawędzi księgi, nad jej środkiem: płaskie ciemne kółko z cienką ramką, a w nim
  płaska otwarta księga — jasne karty z wierszami pisma na czerwonej okładce. Najechany jaśnieje (bez podpisu).
- **Medalion z młotkiem** tuż obok (po prawej): ten sam okrągły medalion, a w nim młotek z obrazka od użytkownika
  (`dane/grafika/ikony/mlotek.png`). Klik otwiera menu budowy — kafle pomieszczeń nad młotkiem (sypialnia, warsztat,
  kuźnia, korytarz, szyb, lina) — i zamyka je; przy otwartym menu medalion ma złotą ramkę.
- **Mały medalion „odwołaj rozkaz”** po lewej od medalionu z księgą (prośba użytkownika: „ikona usunięcia rozkazu ma być
  po lewo od książki”): chorągiewka rozkazu z czerwonym krzyżykiem. Klik — zaznaczeni
  wracają do swoich zajęć; gdy nikt z zaznaczonych nie ma rozkazu, jest przygaszony.
- **Klik w medalion z księgą:** księga z młotkiem i „odwołaj” zjeżdżają w dół ekranu (ok. 0,4 s), medalion z księgą
  jedzie razem z nimi i zostaje sam
  na środku, tuż nad dolną krawędzią — poza nim na dole nie ma nic. Drugi klik wysuwa je z powrotem; klik w czasie
  jazdy zawraca ją z miejsca, w którym jest. W czasie jazdy i po schowaniu nic z nich się nie klika, klawisze działają
  jak zawsze. Klik w medalion nie jest kliknięciem w mapę — nie odznacza postaci i nie kończy sterowania.
- Stan zostaje do końca uruchomienia gry (także po wyjściu do menu i powrocie). Samouczek: krok z „okiem pod płytą”
  mówi o klawiszu C, krok z „Budową” — o młotku nad księgą.
- **Bez napisów pomocniczych sterowania:** klik w postać i Q nie wypisują już „Sterujesz… WASD albo strzałki…”,
  na pasku sterowania nie ma wiersza z klawiszami, w oknie postaci — dopisku „Q — steruj” (przycisk „Q · steruj”
  został). Komunikaty gry (np. czemu postać tam nie przejdzie) zostały.
- Kod: `src/Trzewia.Gra/Aplikacja/Screens/EkranGry.PanelDolny.cs` (panel, jazda, medalion, miejsce na okno),
  `src/Trzewia.Gra/Rysunek/Interfejs/ZakladkaKsiegi.cs` (medaliony: księga, młotek, „odwołaj”), `Budowa.rysujMenuNad`
  (menu budowy nad młotkiem), `Plyta.computePlate` (płyta do dołu) i `Plyta.pasDolu` (pas z księgą). Testy:
  `testy/Trzewia.Testy/PanelDolnyTesty.cs` (zrzuty: `testy/wyniki/panel-widoczny.png`, `panel-schowany.png`,
  `panel-okno-grupy.png`, `panel-menu-budowy.png`).

### Zmiany przy przenosinach do tego folderu (30.11)

- Nazwa jak w wersji TS z 29.11: „Krąg Trzeci” → „Dante's Inferno” — podtytuł pod logo, napis w rogu menu
  („Dante's Inferno · beta 1.0”), plansza tytułowa filmu, napisy końcowe i tytuł okna.
- Gra startuje od Dante's Inferno (wcześniej od Alphy 1).
- Krój zapasowy z `dane/czcionki`, gdy system nie ma pliku domyślnego kroju (poprawka z `trzewia-cs/` na `main`, 29.11).
- Paczka, zip i folder gry nazywają się `Trzewia-Dantes-Inferno`, żeby nie mieszały się z Alphą 1 w C#.
- Plan oprawy leży w `docs/plan-oprawy-cerber.md` (na gałęzi był w `docs/` na górze repozytorium).

### Bez Alphy 1 (30.11)

Prośba użytkownika: „usuń z gry alphę, zostaw tylko wersję Dante's Inferno”.

- Z menu zniknęła ostatnia pozycja, która przełączała grę na Alphę 1. Spis jest taki jak w Dante's Inferno beta 1.0:
  Graj dalej, Nowa gra, Wczytaj grę, Samouczek, Atlas, Osiągnięcia, Ustawienia.
- Gra włącza Dante's Inferno przy każdym starcie — nie pamięta już trybu w ustawieniach (pole `krag` zniknęło;
  stare `ustawienia.json` wczytują się dalej). To samo w grze bota i w narzędziach bez okna: `--zrzuty-walki` jest
  zawsze na Cerberze (`--krag` niczego już nie zmienia), `--film-pelny` zaczyna od menu Dante's Inferno.
- `--wypisz-nastawy` zapisuje liczby Dante's Inferno, a liczby z `dane/nastawy/*.json` nakładają się na nie.
- W kodzie Alpha 1 została jako podstawa, na której stoi Dante's Inferno — testy zgodności z grą TS liczą ją dalej,
  ale gracz do niej nie dojdzie.

## Zapis

Rzeczy gracza trafiają do `Dokumenty\My Games\Trzewia\` (Windows) albo `~/.local/share/Trzewia/` (Linux) — to ten sam
folder co w Alphie 1 w C#. Ustawienia i klawisze są wspólne, a partia, osiągnięcia i atlas Dante's Inferno mają własne
pliki (`zapis-krag.json`, `osiagniecia-krag.json`, `atlas-krag.json`).

## Budowa (dla twórców)

Potrzebny .NET 10 SDK.

```bash
./buduj.sh                      # publikacja/win-x64/Trzewia-Dantes-Inferno/ i publikacja/Trzewia-Dantes-Inferno-win-x64.zip
./buduj.sh linux-x64            # wersja na Linuksa: publikacja/Trzewia-Dantes-Inferno-linux-x64.tar.gz
./buduj.sh win-x64 jeden-plik   # jeden Trzewia.exe na testy
dotnet test                     # testy
```

Na Windows: `.\buduj.ps1` (albo `.\buduj.ps1 -JedenPlik`).

Folder gry:

```
Trzewia-Dantes-Inferno/
├── Trzewia.exe
├── *.dll          (gra, .NET, SkiaSharp, SDL3, ANGLE, HarfBuzz)
└── dane/
    ├── czcionki/  (kroje pisma, TTF)
    ├── dzwieki/   (cały dźwięk gry w MP3 i spis — SPIS.md)
    ├── grafika/   (duszki, nowi ludzie, Cerber i żarłok z wypieku modelu 3D, rycina, freski, menu, kursor)
    └── filmy/     (intro.klatki — film intro jako klatki WebP)
```

## Przełączniki (dla twórców i testów)

`Trzewia.exe --pomoc` wypisuje wszystkie. Najważniejsze: `--dev` (tryb deweloperski), `--okno`, `--rozmiar 1920x1080`,
`--licznik` (F3 od startu), `--oprawa wl|wyl`, `--krag-zmiany wl|wyl`, `--walka stara|wzory`, `--ludzie wl|wyl`,
`--rycina wl|wyl`, `--kopanie wl|wyl`. Bez okna: `--zrzuty-walki KATALOG` (bot gra do walki z Cerberem i zapisuje klatki),
`--film-pelny KATALOG` (cała partia od menu do kroniki, z dźwiękiem), `--podglad-ludzi KATALOG`.

## Pliki

- `src/` — gra w warstwach jak w `trzewia-cs/` (`Trzewia.Symulacja`, `Trzewia.Gra`, `Trzewia.Skia`, `Trzewia` — program).
  Dante's Inferno: `src/Trzewia.Symulacja/Symulacja/Krag.cs`, `ZmianyKregu.cs`, `WalkaWzor.cs`, `GlowyCerbera.cs`,
  `Sila.cs`, `Dzwignia.cs`; film i wstęp: `src/Trzewia.Gra/Aplikacja/FilmKregu.cs`, `WstepKregu.cs`; oprawa walki:
  `src/Trzewia.Gra/Visual/` (flagi w `VisualConfig.cs`).
- `testy/` — testy xUnit; wzorce z gry TS w `testy/zlote/` (Dante's Inferno: `testy/zlote/krag/`, `ekrany-krag/`).
- `docs/` — plan oprawy, zlecenie dla grafika, wzory i warianty walki.
- `tools/` — narzędzia oprawy (rycina, balans walki); `narzedzia/` — narzędzia portu (porównania z TS, wypieki, nastawy).
- `PLAN.md` — plan przeniesienia Alphy 1 na C# (historia portu, zasady warstw).
