# TRZEWIA — Dante's Inferno beta 2.0 (C#, najnowsza wersja)

**Dante's Inferno** to gra w trzecim kręgu piekła Dantego, kręgu żarłoków (zbudowana na Alphie 1, ale samej Alphy 1
w niej nie ma): film na początek, lej piekła w burzy,
setki potępionych w błocie, Cerber z trzema paskami życia (po jednym na głowę — wygrywa się, ścinając wszystkie trzy).
W tym folderze jest ta gra przeniesiona na C# (.NET 10, SkiaSharp, SDL3) jako program na Windows i Linuksa — razem ze
wszystkim, co zrobiono w niej po przeniesieniu (etapy 1–8, 16–26.11, i dalsze zmiany do 10.12). To najnowsza wersja
Dante's Inferno: **beta 2.0** (10.12; w rogu menu „Dante's Inferno · beta 2.0”).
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

- **Głębia pod ziemią** (od 20.12): każda wykuta pustka, sala, pokój, loch i krypta ma głębię jak taras: posadzkę,
  strop i boczne ściany w perspektywie, a tylną ścianę w głębi. Krawędzie skały są gładkie i zaokrąglone, z cieniem
  i fakturą. Rzeczy stoją w różnych miejscach w głębi (ołtarz z krzyżem, zapasy, meble, pochodnie, dźwignia, pieczęć),
  a postacie chodzą po całej głębi i da się je wysłać w każde miejsce posadzki. Pochodnia świeci kulą z tej
  głębokości, na której wisi: kto stoi w mroku, pracuje wolniej i szybciej traci rozum. Szczegóły niżej,
  w „Głębia pod ziemią”.
- **Taras w trzech wymiarach, walka z Cerberem i ofiara z łbów** (od 17.12): taras jest długi i głęboki, postacie
  chodzą po nim w każdą stronę. Cerber mieszka w jaskini w tylnej ścianie i co jakiś czas wychyla z niej łeb. Kto
  podejdzie za blisko, temu otwiera się oko czujności. Gdy oko zrobi się czerwone, Cerber wybiega i atakuje. Postać
  sama sypie mu pyłem w pysk, a cała walka toczy się na tarasie. Ścięte łby trafiają do lewego górnego rogu i spadają
  na posadzkę najwyżej 5 m od Cerbera. Dwaj najsilniejsi sami wiążą je liną w tobół i zrzucają do ostatniej krypty
  (od 20.12): przerywnik ok. 20 s, potem ziemia się zapada, a po napisach jest karta „Krąg Czwarty — wkrótce”.
  Szczegóły niżej, w „Taras, Cerber i ofiara z łbów”.
- **Drzewo ulepszeń zamiast ekwipunku** (od 17.12): ekwipunek zniknął. Jest jedno drzewo ulepszeń dla całej szóstki
  (medalion przy księdze albo klawisz **U**), w trzech gałęziach po 8 węzłów: obrażenia za krew, chód za jedzenie,
  kopanie za żelazo. Okno postaci jest według rysunku: witraż roli w kolorze postaci, przed nim oddychające popiersie,
  a w 6 polach jej umiejętności.
- **Nowy samouczek na łące** (od 12.12): stary samouczek w kręgu Dantego zniknął. Nauka toczy się teraz na łące, z dala
  od piekła i kopalni: obóz pielgrzymów z kapliczką, zagroda z owcami, las po bokach, a pod trawą ziemia i skała.
  Zamiast ludu, którym się karmi, są **owce**, zamiast Cerbera — **wilk** z lasu. Kopanie i budowanie działają jak
  w grze, a izba wyznaczona na trawie staje jako dom z drewna. 23 lekcje uczą wszystkiego, co dziś jest w grze (poza
  menu, atlasem i ustawieniami). Szczegóły niżej, w „Samouczek na łące”.
- **Zapisy gry** (od 11.12): zapisów może być wiele. Każdy ma podpis, datę i miniaturę — obraz gry z chwili zapisu albo
  wyjścia z gry do menu. Menu w czasie gry (Esc) ma na górze **Kontynuuj**, a pod nim **Zapisz**: otwiera się spis
  zapisów, gdzie można dodać nowy zapis (podpis wpisuje się z klawiatury, domyślnie „Zapis N”) albo nadpisać stary.
  **Wczytaj zapis** otwiera ten sam spis z kartami zapisów (miniatura, podpis, data, czas partii, lud, polegli,
  pieczęć). Można tam też usunąć zapis, z potwierdzeniem. Bez trwającej gry „Kontynuuj” wczytuje ostatni
  nieskończony zapis. Szczegóły niżej, w „Zapis”.
- **Atlas w wyglądzie gry** (od 11.12): czarne tło jak w menu, tytuł z ozdobnikami i działy pod nim. Pośrodku jest
  otwarta księga z pergaminu (ta sama co księga ludu): po lewej spis tablic działu, po prawej tablica z ryciną w złotej
  ramce. Treść opisuje tylko obecną grę, a ryciny pokazują lud z arkuszy duszków, pieczęć, ołtarz i Cerbera.
- **Bez pozostałości po pierwszych wersjach** (od 11.12): z kodu i z gry zniknęły Alpha 1, „Krąg jak w TS” i
  wyłączniki mechanik. Zniknęła też oprawa i treść sprzed Dante's Inferno: runy skali głębokości i ramy, znaki w skale,
  relikwiarz, katedra, kartusze, stary generator góry, skorupa nad rdzeniem i dawne nazwy ról (pobożni → mnisi,
  robotnicy → grabarze). Samouczek i szkic konwoju zostały bez zmian. Symulacja liczy bit w bit to samo co przedtem.
- **Kopanie ziemi** (od 10.12): skała i ziemia nie znikają już kostkami — grabarz odłupuje je kawałek po kawałku,
  a urobek sypie mu się pod nogi. Przed kuciem przygotowuje kilof, łopatę i kosz, pochodnię osadza w żelaznym uchwycie
  na ścianie (nie świeci już z jego ręki) i przenosi ją dopiero, gdy jej światło do niego nie sięga; urobek ładuje łopatą do kosza
  i wynosi do **dołu na urobek**, który gracz wyznacza w menu budowy. Szczegóły niżej, w „Kopanie ziemi”.
- **Napisy końcowe** (od 10.12): po wygranej lecą na czarnym tle, Arialem pogrubionym (gdzie Ariala nie ma —
  Liberation Sans o tych samych miarach). Na początku logo Dollum („przedstawia”) i tytuł „na motywach Boskiej
  komedii”. Działy: Inicjator (z podpisem), Muzyka, Programowanie, Podłożenie głosu, Efekty dźwiękowe, Grafika,
  Obliczenia i balans, Testerzy, Narzędzia, Kroje pisma, Podziękowania (na razie puste). Na końcu ostatni wers „Piekła”.
  W sekcji Muzyka jedynym białym akcentem jest plama wybielacza z kroplami, a w niej czarne logo Pillow Bleach. Obok są
  duże białe nazwiska, a przewijanie przy tej sekcji zwalnia. Szczegóły: [`docs/napisy-koncowe.md`](docs/napisy-koncowe.md).
- **Ciemność, pochodnie i modlitwa o cud** (od 8.12):
  - Światło jest tylko na tarasie kręgu i w krypcie startowej (dzień wpada tam z góry przez szyb nad ołtarzem). Reszta
    trzewi jest ciemna.
  - Każda postać niesie pochodnię, która daje mały, migoczący krąg światła. Pochodnia jest w dłoni, wbita w ziemię przy
    pracy albo za pasem.
  - Siedziba, obozy, spiżarnie, ogień lochu i świecące kafle zgasły. Kuźnia, tygiel i świeca sypialni palą się tylko
    przy pracy.
  - **Minimapy nie ma** (będzie zrobiona od nowa), a płyta zajmuje całą prawą kolumnę.
  - Przy ołtarzu pobożny może się modlić o cud (za darmo, 20 s). Czy niebo go wysłucha, zależy od ukrytego szczęścia,
    które widzi tylko gra. Cudów jeszcze nie ma, więc niebo na razie milczy.

  Szczegóły: [`docs/ciemnosc-i-cuda.md`](docs/ciemnosc-i-cuda.md).
- **Księga z nadpalonego pergaminu** (od 7.12): otwarta księga w skórzanej oprawie, z widoczną grubością bloku kart
  i kartami wygiętymi w rynnę grzbietu. Karty z poniszczonego pergaminu mają poszarpane, osmalone brzegi, plamy
  i zaschniętą krew. Pismo jest atramentem i czerwienią rubryk, postacie ról narysowane wprost na karcie, odznaki
  z czerwonego wosku. Szczegóły: [`docs/racje.md`](docs/racje.md) („Księga z nadpalonego pergaminu”).
- **Racje i mózg w księdze** (od 7.12): przy liczbie jedzenia w księdze plakietka „racja 1” otwiera okno racji:
  0,25 · 0,50 · 1 (zwykła) · 1,25 · 1,50 · 2 porcji na kęs. Mniejsza racja oszczędza jedzenie (schodzi √r tyle),
  ale lud słabnie (do −20%), wolniej się goi i łatwiej traci rozum (obłęd ×2,5 przy głodowej). Większa daje odwrotny
  efekt kosztem zapasów. Zagięty róg kartki przewraca stronę księgi (z animacją). Na nowej stronie jest mały mózg ludu
  bez napisów, który z obłędem szarzeje, pęka, sinieje, zapada się, cieknie i gnije, aż wychodzą z niego robaki.
  Szczegóły: [`docs/racje.md`](docs/racje.md).
- **Mięso, rzeźnia i małe zapasy** (od 6.12): zniesionego trupa grabarz kładzie na ziemi w rzeźni w krypcie,
  ćwiartuje go (krew, trup ubywa) i wkłada mięso do worka — z człowieka 16 porcji mięsa, które syci 1,6 × bardziej niż
  jabłko (jabłek nie przybywa). Kółko „zdobądź mięso” na lewo od księgi zleca wyprawę po trupa; gdy jabłek nie ma,
  ikona jedzenia w księdze zmienia się na mięso. Wyprawy są groźniejsze (Cerber biega szybciej niż niosący trupa,
  zarzucanie trwa i słychać je dalej), obłęd narasta ok. 2–3 × wolniej. Każda postać może zrobić **mały zapas**: okno
  5/15/20/30/40% jedzenia z worów, wór na plecy (przy większym zapasie kilka osób), je z niego w drodze, upuszcza
  i bierze go gdziekolwiek. Szczegóły: [`docs/zapasy-i-trupy.md`](docs/zapasy-i-trupy.md).
- **Obłęd ludu** (od 6.12): obłęd rośnie z czasem w trzewiach, a mocno od jedzenia trupów i gdy Cerber kogoś połknie.
  Niespokojny pracuje wolniej, obłąkany ma napady (staje, krzyczy, nie słucha), w pełnym obłędzie rani się i może się
  zabić. Od 7.12 obłęd narasta o 65% wolniej, ale przy niższych progach (niepokój pod koniec zwykłej partii, obłąkanie
  i pełny obłęd dopiero w długiej grze), i **nie da się go uleczyć** (ukojenia przy ołtarzu już nie ma). W panelu
  deweloperskim: nieśmiertelność postaci i siła 4 od razu. Szczegóły: [`docs/obled.md`](docs/obled.md).
- **Trudny teren tarasu i kręgi w tle** (od 6.12): na tarasie grzęzawiska (lud idzie w nich z 0,38 swojej szybkości),
  rumowiska głazów (0,5 ×) i pokoty ciał (0,7 ×) — Cerber brodzi łatwiej niż lud, więc wyprawy po trupy są
  ryzykowniejsze (wyprawy liczą czas drogi po terenie). Kręgi w tle: posadzki półek, Acheron z łodzią Charona, zamek
  o siedmiu murach, trąby wichru w kręgu II. Przy przybliżeniu na szczyt niebo i kręgi I–II rysują się poprawnie
  (bez prostokątów chmur, rzędy nie uciekają za krawędź). Szczegóły: [`docs/zapasy-i-trupy.md`](docs/zapasy-i-trupy.md).
- **Potępieni tylko na tarasie** (od 6.12): tłum potępionych leży i błąka się już tylko na tarasie kręgu — w trzewiach
  (jaskinie, ruiny, sala, krypta) i w ich ścianach nikogo nie ma. Zostają trupy zniesione do krypty jako jedzenie
  i drobne dusze innych kręgów na półkach leja w tle.
- **Zapasy w krypcie i trupy potępionych** (od 6.12): konwoju z jedzeniem i rytu „Nakarm” już nie ma. Na start
  w krypcie stoi 6 wiader i worków z jabłkami (72 porcje), które się nie odnawiają. Gdy się kończą, grabarze wspinają
  się liną z kozła na taras kręgu, zarzucają na plecy trupy potępionych zabitych przez Cerbera i znoszą je do krypty —
  tam się je je. Cerber na tarasie jest wolniejszy (3 ×) i większy (1,6 ×); kogo z ludu zobaczy blisko, goni i połyka
  w całości. Szczegóły niżej, w „Zapasy w krypcie i trupy potępionych”.
- **Kiedy iść po jedzenie** (od 5.12): postać liczy, ile zajmie jej droga do wiadra (po prawdziwej drodze, swoim
  tempem) i ile zostało jej do głodu, i rusza z zapasem (droga × 1,5 + 10 s) — dawniej ruszała przy stałym głodzie
  i umierała w drodze. Obżarstwo: zielonkawe falki smrodu unoszą się nad głową, a nie na niej. Szczegóły niżej,
  w „Kiedy iść po jedzenie”.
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
  postać za Cerberem prześwituje przez niego na szaro, czytelniejsza minimapa (od 8.12 minimapy nie ma), bez
  systemowych emoji w napisach.
- **„Uderzenie”** (etap 3): krótkie zatrzymanie przy mocnych trafieniach i ścięciach, wstrząs kamery (suwak siły
  w ustawieniach), iskry, krew, pył, lot ściętej głowy, jedzenie, wiara i krew lecą do licznika w księdze.
- **Przerywniki** (etapy 4 i 7b): wejście Cerbera z pieczęci, osobny film przy każdym ścięciu głowy, konanie Cerbera
  bez znikania trupa w jednej klatce, miejsce na napisy końcowe po wygranej (od 10.12 z treścią).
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

### Głębia pod ziemią (20.12)

Prośba użytkownika: „chcę, żeby każde pomieszczenie i w ogóle cała gra była w takim samym stylu 3D jak aktualnie
taras, czyli pełne 3D oprócz postaci”, a po pierwszym filmie: „niech krawędzie nie będą kościste, tylko zaokrąglone
i realistyczne, rzeczy takie jak ten krzyż albo jabłka nie mają być przy samej przedniej krawędzi, tylko w różnych
miejscach w tej głębi”.

**Rysunek** (`Rysunek/Swiat/Glebia3D.cs`, wołany z `PlytaSwiata`): każda pustka pod ziemią ma 6 kafli w głąb. Kontur
pustki to gładka krzywa z wygładzonego pola narożników kafli (bez schodków), a od niego w głąb, ku punktowi zbiegu
nad ekranem (z góry, jak na tarasie), biegną posadzka, strop i boczne ściany: cieniowane światłem z lewej góry,
ciemniejsze w głębi, z fakturą (płyty w salach, pokojach, lochu i krypcie, kamyki na ubitej ziemi, słoje skały na
ścianach) i cieniem w kątach. Tylna ściana to rycina (z tynkiem i ścianami pokoi) przesunięta w głąb i przycięta do
pustki. Głębia rysuje się tak, jak rycina: nieodkryte jaskinie zostają skałą (migawka ryciny, `Rycina.kafelRyciny`);
kryptę z pieczęcią widać zawsze, jak dawniej.

**Rzeczy w głębi** (`Symulacja/Glebia.cs` — wspólne głębokości, liczone z ziarna rzeczy, bez losowania z symulacji,
więc partia idzie bit w bit tak samo): ołtarz z krzyżem i promień, który na niego pada; kosze, wory i trupy w krypcie,
każdy gdzie indziej; kupki urobku; pochodnie na ścianach (na tylnej albo przy przodzie); meble pokoi (półki
i palenisko pod tylną ścianą, kowadło i stół na środku, dwa posłania w różnej głębi); w lochu filary, łańcuchy, kosze
ognia, chorągwie, krew na murach i kopce czaszek; w komnacie nisze, złamane filary i dźwignia z liną; pieczęć na
środku posadzki krypty; w ruinach łuki, drewno, wózek i zabytek. Światła (mrok i oprawa) świecą z tej samej głębi,
a klik w ołtarz i dźwignię trafia tam, gdzie je widać (`Glebia3D.naSwiat`).

**Chodzenie w głąb** (`Symulacja/ChodWGlab.cs`, prośba użytkownika: „postacie ma się dać wysłać gdziekolwiek w tę
głębię”; decyzje: „Też rozgrywka”, „Światło i mrok”). Postać ma głębokość (`Creature.gd`, od przedniego skraju do
tylnej ściany) i chodzi po niej tą samą szybkością co w bok. Klik w posadzkę w głębi (`Glebia3D.posadzkaPod`: promień
spod palca w głąb, aż trafi w skałę) wysyła zaznaczonych na to miejsce i tę głębokość, a grupę rozstawia obok siebie
w głąb. Sama postać idzie tam, gdzie stoi rzecz, której używa (kowadło, stół, posłanie, ołtarz, pieczęć, dźwignia,
zapasy, trup w rzeźni), grabarze kują przodek każdy ze swojego pasa w głębi, w walce staje się na głębokości
przeciwnika, a bez zajęcia lud co jakiś czas przechodzi gdzie indziej, najchętniej w światło. Lina, schody i kubeł na
linie wiszą na przednim skraju, więc kto na nie wchodzi, najpierw dochodzi do przodu. Idąc w bok, w głąb idzie się po
drodze; stojąc albo tuż przy rzeczy, najpierw dochodzi się w głąb, więc droga w głąb kosztuje trochę czasu.
Rysunek: postać ze wszystkim, co przy niej (cień, znaki, pierścień, dymki, własna pochodnia), rysuje się na swojej
głębokości (mniejsza i wyżej, dalsze pod bliższymi), przycięta do pustki z przodu; rozstęp tłumu rozsuwa tylko tych,
którzy stoją blisko siebie w głębi. Klik w postać trafia tam, gdzie ją widać.

**Światło i mrok.** Pod ziemią nie ma światła (8.12: tylko taras i sala startowa) poza tym, co powiesili i rozpalili
ludzie: pochodnia grabarza na ścianie świeci kulą o promieniu 10 kafli z tej głębokości, na której wisi (na bocznej
ścianie — tam, gdzie stał grabarz, na skale za plecami — pod tylną ścianą, dokąd grabarz po to idzie), a zostawiona
przygasa; do tego ogień kuźni i świeca warsztatu przy pracy oraz żar pieczęci. Kto stoi w mroku, kuje, ćwiartuje
i modli się o 30% wolniej, a obłęd rośnie mu dwa razy szybciej (śpiący mroku nie czuje). Ma wtedy przy głowie ciemny
sierp, na karcie stan „w mroku”, a co jakiś czas mamrocze „ciemno… ciemno…”. Własna pochodnia w ręku tylko oświetla
drogę. W partii bota (ziarno 3, 12,5 min) w mroku stoi ok. 40% czasu grabarz, ćwierć mnich i 15% rycerz.

**Podgląd i film:** `TRZEWIA_PODGLAD=1 dotnet test --filter PodgladGlebi` (zrzuty `testy/wyniki/glebia-*.png`;
`TRZEWIA_GLEBIA_2D=1` dokłada płaskie do porównania, `TRZEWIA_POMIAR_GLEBI=1` mierzy czas klatki z głębią i bez),
`TRZEWIA_FILM=1 dotnet test --filter FilmGlebi` (klatki filmu, sceny `TRZEWIA_SCENY=A..F`) i `--filter FilmChoduWGlab`
(chodzenie w głąb, klik w posadzkę, pochodnia, mrok: sceny `G..J`). Bilans mroku:
`TRZEWIA_POMIAR_GLEBI=1 dotnet test --filter ChodWGlabTesty.Porownanie` (partia bota z głębią i bez, kto ile w mroku).
Koszt przy rysowaniu bez karty graficznej: +10–30% czasu klatki.

### Taras, Cerber i ofiara z łbów (17.12)

Prośba użytkownika (w skrócie): usuń ekwipunek i dodaj jedno drzewo ulepszeń, nowe okno postaci według rysunku,
taras „w 3D” z jaskinią Cerbera pośrodku tylnej ściany, oko czujności, pył w pysk, walka na tarasie (6000 życia,
1,6 raza większa ochrona, 2,3 raza większy atak), łby w lewym górnym rogu, ofiara na ołtarzu (ok. 20 s)
i zapadnięcie ziemi.

**Taras** (`Symulacja/TarasKregu.cs`, rysunek `Rysunek/Krag/Taras3D.cs`): chodzi się po nim w trzech wymiarach
(od 20.12 pod ziemią też — „Głębia pod ziemią”).
Ma 16 kroków głębokości: tylna krawędź jest wyżej i mniejsza, przednia — niżej i większa. Postać ma tu położenie
x i głębokość. Klik na tarasie wysyła tam zaznaczonych, a strzałki albo WASD przy sterowaniu postacią prowadzą ją
w każdą stronę. Jaskinia jest w tylnej ścianie, trochę na lewo od środka; lina do kopalni jest po prawej, daleko od
niej. Potępieni tłoczą się głównie przy jaskini, po prawej prawie nikogo nie ma.

**Oko czujności i Cerber** (`Symulacja/CerberTarasu.cs`, HUD `Rysunek/Interfejs/HudCerbera.cs`): co jakiś czas z
jaskini wychyla się łeb. Kto podejdzie bliżej niż 16 kroków, temu nad głową otwiera się oko, tym szybciej, im bliżej.
Otwarte do końca robi się czerwone: Cerber wybiega i goni. Nie odchodzi od jaskini dalej niż 24 kroki (smycz), więc
ucieczka na prawo działa. Gdy jest blisko, postać sama, bez gracza, sypie mu pyłem w pysk (każda raz na ok. 20 s):
Cerber odskakuje i przez ok. 3 s stoi odsłonięty. Liczby Cerbera: 6000 życia, pancerz 50 (rany × 100 / 150),
ataki głów ×2,3. Bić może każdy, najmocniej rycerz (siła roli i gałąź obrażeń w drzewie ulepszeń). Co trzecia część
życia spada łeb i ląduje w lewym górnym rogu ekranu.

**Scena wejścia na tarasie w 3D** (20.12, `Aplikacja/WstepKregu.cs`): po filmie wstępu szóstka wstaje z błota
na nowym tarasie, w różnej głębi, i idzie po posadzce do liny przy przednim skraju. Kadr obejmuje też jaskinię Cerbera
w tylnej ścianie. Wcześniej ta scena, czyli pierwsze, co widzi gracz, pokazywała jeszcze stary, płaski taras. Zgłoszenie
użytkownika: „przecież w wersji, którą mi wysłałeś, nie ma tarasu nowego”. Oko i łby Cerbera pojawiają się dopiero
po scenie. W grze taras jest nad kryptą: widać go po przewinięciu kamery w górę, a kamera sama jedzie tam, gdy
lud wychodzi na taras albo Cerber goni. (20.12, prośba użytkownika: „Cerber ma wtedy być w jaskini i nie ma wychodzić
do momentu przejęcia kontroli przez nas”) Przez całą scenę Cerber siedzi w jaskini — widać tylko oczy w ciemności;
pierwszy raz wychodzi 7,5 s po przejęciu sterowania. Wcześniej tłum potępionych i szczątki we wstępie liczyły się
jeszcze z dawnym wzorem obchodu Cerbera po kręgu: tłum rozstępował się przed niewidzialnym psem, a przy skraju leżały
szczątki jego ofiar. Szóstka staje w kolejce obok otworu liny i schodzi po kolei, gdy poprzedni zjedzie kawałek.

**Otwory w posadzce** (20.12, `Symulacja/TarasKregu.cs`: `otwory`, `omijaj`, `glebiaSkraju`, `przyLinie`; rysunek
`Rysunek/Krag/OtworyTarasu.cs`). Zgłoszenie użytkownika: „postacie przechodzą nad dziurami (ta od światła i ta od liny),
jakby tam było podłoże, w efekcie czego lewitują”. Przy przednim skraju tarasu widać teraz wyloty dwóch szybów, w ramie
z belek: szyb światła do sali (3 kroki wszerz, 1,4 w głąb) i szyb kosza z liną (1 × 0,55). Lud obchodzi je w głębi,
za nimi, a droga skrajem (wyprawy po trupy) biegnie przy otworach za nimi. Cel nad otworem przesuwa się na jego krawędź.
Na linę wchodzi się i z niej wychodzi z boku jej otworu, od strony, w którą się idzie. Trupy, spadające łby, tłum
potępionych i deski kładki przy skraju nie leżą nad otworami. W 8 minutach gry botem na dwóch światach nikt (ani lud,
ani Cerber, ani trup) nie stanął nad otworem. Testy: `OtworyTarasuTesty`; podgląd: `PodgladPoczatku`
(`TRZEWIA_PODGLAD=1`, kadry w `testy/wyniki/poczatek-*.png`, `obejscie-*.png`, z `TRZEWIA_SEKWENCJA=1` też `sekw-*.png`).

**Drabina drogi wiernych** (20.12, `BudowaSchodow.pozycjaDrabiny`, `BUDOWA_SCHODOW.drabinaKat` w `Nastawy/Loch.cs`). Zgłoszenie
użytkownika: „to samo dzieje się w kopalni, gdy chcą się dostać do drabiny drogi wiernych, to kilka kroków robią
w powietrzu”. Drabina w niezabudowanej części szybu stała przy ścianie po drugiej stronie niż wejście, więc postać
schodząca z krawędzi sali sunęła ok. 3 kroki nad pustką. Teraz stoi przy ścianie od strony wejścia (`Spirala.strona`),
tuż przy krawędzi posadzki: z sali schodzi się prosto na nią (rysunek przesuwa postać o 0,3 kroku zamiast 3,3).

**Łowy Cerbera** (18.12, balans): co 20–45 s Cerber wychodzi z jaskini i szarpie potępionego 7–26 kroków od wylotu.
Trzy łowy na cztery są po stronie liny, między jaskinią a liną (`CerberTarasu.KU_LINIE`), a czwarty po drugiej stronie.
Trupy leżą więc zwykle w zasięgu wypraw z krypty. Przy linie i za nią dalej prawie nikogo nie ma.

**Wyprawy po trupy** (`Symulacja/Zapasy.cs`): grabarz idzie skrajem tarasu, przy przedniej krawędzi, i skręca w głąb
dopiero przy trupie. Przed wyjściem liczy, jak bardzo otworzy mu się oko po drodze; jeśli za bardzo, nie idzie.

**Łby na linach** (20.12, prośba użytkownika: „głowy Cerbera mają opadać w obrębie max 5 metrów od niego, gdy każda
opadnie, 2 najsilniejsze postacie związują je wszystkie linami […] i muszą je wrzucić do ostatniej krypty”;
`Symulacja/LbyNaLinach.cs`, rysunek `Rysunek/Krag/RysLby.cs`, pozy `Rysunek/Ludzie/AnimacjeLbow.cs`). Ścięty łeb leci
z karku i ląduje 3–5 m od cielska. Gdy leżą wszystkie trzy, dwaj najsilniejsi (poziom siły, rycerz pierwszy) sami
obwiązują każdy łeb liną, wloką go po błocie na stos (krwawa smuga), oplatają stos w tobół, dźwigają go i niosą
między sobą na linach do szybu liny, spuszczają tobół na dno, schodzą, niosą go na półkę nad ostatnią kryptą, a gdy
pieczęć jest skruszona — rozhuśtują go i puszczają przez otwór w półce. Kto zginie, tego zastępuje następny
najsilniejszy; głód niosących nie rośnie ponad 35%, dopóki nie skończą. Nowe animacje w arkuszach ludzi: „wiaze”,
„wlecze”, „dzwiga”, „tobol-przod”, „tobol-tyl”, „tobol-sam”, „spuszcza”, „upuszcza” (`PiekarniaLudzi.DODATKOWE`).
Test `LbyZwiazaneIZrzuconeKonczaPartie` (ziarna 3 i 8) przechodzi całą drogę; film: test `FilmLbow`
(`TRZEWIA_FILM_LBY=katalog`, kadry: `TRZEWIA_KADRY_LBY=1`).

**Ofiara** (`Symulacja/OfiaraZGlow.cs`, przerywnik `Visual/Cutscena.cs`, rysunek `Rysunek/Krag/PomnikKregu.cs`):
tobół z łbami spada z półki na ołtarz w ostatniej krypcie. Gra pokazuje przerywnik (ok. 20 s): kamera na ołtarzu,
pasy kinowe, łby w tobole zapalają się jeden po drugim, łuna rośnie z każdym, potem 4,5 s zapadania (pęknięcia, gruz,
wstrząs) i ekran gaśnie. Wygrana to „uwolnienie”. Po napisach końcowych jest karta „Krąg Czwarty — wkrótce”
(`EkranNapisow.cs`).

**Drzewo ulepszeń** (`Symulacja/DrzewoUlepszen.cs`, okno `Rysunek/Interfejs/OknoUlepszen.cs`): jedno dla całej szóstki.
Trzy gałęzie po 8 węzłów, kupowanych po kolei:
- obrażenia za krew, +12% na węzeł;
- chód za jedzenie, +5% na węzeł;
- kopanie za żelazo, +10% na węzeł.

Bez kupionych węzłów wszystko liczy się jak dawniej.

**Pomiar botem** (`WalkaNaTarasieTesty.BotWygrywaWalkeNaTarasie`, tylko z `TRZEWIA_POMIAR=1`), na ziarnach 1, 2, 3,
5, 8 i 13, z liczbami Cerbera jak wyżej. Po zmianie łowów (18.12):
- bot wygrywa 4 partie z 6 (ziarna 1, 2, 5, 8), wygrana po 26–39 min gry;
- walka do trzeciego łba trwa 964–1483 s (16–25 min);
- ziarno 3: Cerber pożera rycerza, a bot walczy tylko rycerzem, więc dalej nie wygra; potem dwóch umiera z głodu;
- ziarno 13: po 54 min jest dopiero pierwszy łeb, dwóch umiera z głodu.

Przed 18.12 Cerber szarpał potępionych po obu stronach jaskini po równo. Trupy na lewo od jaskini były dla wypraw
z liny za daleko albo za blisko wylotu. Bot wygrywał 2 partie z 6, walka trwała 22–29 min, a przegrane były z głodu.

Test `LbyZwiazaneIZrzuconeKonczaPartie` sprawdza drogę od trzech łbów do końca gry: wiązanie, niesienie, zrzut,
ofiara przez 2400 tików (20 s) i zapadanie przez 540 tików.

### Samouczek na łące (12.12)

Prośba użytkownika: „Usuń teraz samouczek i zrób nowy. Ale będzie on kompletnie inny, nie ma być w dantes inferno.
Samouczek nawet nie ma być w kopalni tylko na łące, (kręgów będzie dużo więc nie bedzie obejmował części z walka
z cerberem zamiast tego daj jakieś zwierzę) zamiast ludu który się je mają być owce (DOPRACUJ JE), a kopanie w dół ma
działać normalnie, tak samo jak budowanie. Ale jeśli budowla jest na ziemii a nie pod powierzchnia to ma mieć inną
teksturę. Samouczek ma uczyć wszystkiego co jest do tej pory dostępne w grze (wiadomo oprócz menu atlasu i tak dalej)”.

**Świat** (`World.generujLake`, flaga `Sim.laka`, zawsze to samo ziarno): równa łąka, a na niej obóz pielgrzymów —
namioty, ognisko, worki z jabłkami, kapliczka przydrożna (ołtarz łąki), rzeźnia i zagroda owiec z ciężką bramą na
łańcuchach, którą podnosi dźwignia. Po bokach pagórki z lasem. Pod trawą darń i ziemia, niżej skała z żyłami żelaza
i złota, a pod obozem stara grota z kamieniem. Nad ziemią jest dzień (niebo, słońce, chmury, dalekie wzgórza), mrok
zaczyna się pod darnią. Zmiany kręgu (taras, potępieni, Cerber) na łące nie działają — co tik liczy się `Laka.tik`.
Krąg Dantego liczy bit w bit to samo co przedtem (odcisk partii botów jest identyczny).

**Co działa inaczej niż w kręgu:**
- **Owce zamiast ludu, którym się karmi** (`Symulacja/Owce.cs`, `WyprawaPoOwce.cs`): stado pasie się w zagrodzie,
  chodzi, leży, beczy i ucieka przed wilkiem; jagnięta rosną. Gdy zlecisz mięso (kółko z mięsem obok księgi), grabarz
  łapie owcę, zarzyna ją, niesie do rzeźni i dzieli na mięso, sytniejsze od jabłek.
- **Wilk zamiast Cerbera** (`Symulacja/Wilk.cs`): wychodzi z lasu, skrada się do stada, goni i zagryza owce, wyje.
  Rycerz rusza na niego sam, gdy wilk podejdzie, a ranny wilk ucieka do lasu. Przez płot zagrody nie przejdzie.
- **Dom na trawie stawia się z drewna** (`Symulacja/BudowaNaZiemi.cs`, `Rysunek/Swiat/RysDomy.cs`): sypialnia,
  warsztat albo kuźnia wyznaczone na trawie (nie w ziemi) to dom. Grabarze stawiają podwalinę, ściany z rusztowaniem,
  krokwie i gonty: sypialnię z bali, warsztat z desek, kuźnię na kamiennej podmurówce z kominem. Ten sam plan pod
  ziemią grabarze wykuwają w skale, jak w kręgu.
- Kopanie, szyb, korytarz, izby, dół na urobek, liny i pochodnie działają jak w kręgu. Jedna różnica: po skończonej
  robocie grabarz sprząta przodek — urobek, który został przy nim, ładuje do kosza i zanosi do dołu, a potem wraca po
  resztę (`Stworzenia.sprzatajPoRobocie`, test `LakaTesty`). W kręgu urobek wynosi się tylko przy pełnym przodku,
  jak dotąd.
- **Droga wiernych** schodzi schodami z obozu do groty, gdzie mnisi modlą się przy starym kamieniu, aż pęknie
  (`Pielgrzymka.planLaki`). Schody podcinają darń przy wejściu i zostaje jama: od obozu zejdzie się do niej łatwo, ale
  z łąki za schodami nikt nie wróci bez liny. W samouczku linę wiesza tam gracz (lekcja „Lina”); po tej lekcji
  (także pominiętej) i po wyjściu z nauki lina spada tam sama.
- Ołtarz to kapliczka w obozie (te same rytuały, napisy mówią o kapliczce), księga ma nagłówek „Twoi pielgrzymi”,
  a karta losu łąki to prośba pielgrzymów o znak.

**Lekcje** (`Aplikacja/Screens/Samouczek/Lekcje.cs`):
1. Łąka — kamera, przybliżenie, C (powrót do obozu).
2. Pielgrzymi — role, zaznaczanie klawiszami A, S, D i ramką.
3. Prowadź sam — sterowanie postacią (dotknięcie, W A S D, Q — okno postaci).
4. Rozkazy — „idźcie tam” dla zaznaczonych, odwołanie rozkazu (V).
5. Wilk — wilk wychodzi z lasu, rycerz z nim walczy.
6. Dół na urobek — menu budowy (B albo młotek), dół przy miejscu, gdzie się stoi.
7. Kopanie — ramka do wykopania, cykl grabarza: narzędzia, kucie, łopata, kosz, dół.
8. Szyb w głąb — schody w ziemię, pochodnia na ścianie.
9. Korytarz — od dna szybu w bok.
10. Ciemność — obłęd pod ziemią, druga strona księgi.
11. Izba w skale — kuźnia wykuta pod ziemią; warsztat, żyły żelaza i złota.
12. Ekwipunek — okno ekwipunku rycerza (kwadracik w jego oknie albo I), przeszywanica ze skrzyni zamiast
    kolczugi, statystyki, „Ulepsz” przy mieczu (kolejka kuźni).
13. Dom na łące — ta sama sypialnia na trawie, stawiana z drewna.
14. Księga — wiara, krew, jedzenie, racje, oddanie; chowanie księgi medalionem.
15. Jedzenie na drogę — mały zapas.
16. Siła i brama — dźwignia zagrody.
17. Owce i mięso — owca do rzeźni.
18. Kapliczka — rytuały za krew.
19. Cud.
20. Droga wiernych — wykop do groty i modlitwa przy kamieniu.
21. Lina — jama przy wejściu na schody.
22. Karta losu.
23. Czas i kronika — pauza i zapiski (K).

**Tabliczka nauki** (`EkranSamouczka.cs`, `EkranSamouczka.Rysuj.cs`): drewniana tabliczka pasterza z pergaminem
w prawym górnym rogu płyty; gdy zasłoniłaby otwarte okno gry, przenosi się w lewy górny róg. Na niej: zielona
odznaka z numerem, tytuł, płotek postępu z owcą przy bieżącej lekcji, słowo pasterza kursywą i kroki z kratkami do
odhaczenia. Kroki zaliczają się same, gdy gracz naprawdę zrobi to, o co chodzi. Kto zrobi coś szybciej, niż kazano,
nie musi tego powtarzać. Kroki stanu (zaznaczenie, wybrany plan) cofają się, gdy gracz je odwoła. Wskazania:
pole interfejsu pulsuje pod grubą strzałką; miejsce na łące — obracający się pierścień z chorągiewką, a przy
przeciąganiu palec jedzie od początku do końca. Kamera raz na krok dowozi wskazane miejsce w kadr, z dala od
tabliczki i okna postaci. W krokach czekania (grabarze kopią, rycerz walczy) czas płynie trzy razy szybciej, a po
20 s pojawia się „nie czekaj dłużej”. Na tabliczce są też „wstecz”, „pomiń lekcję” i „zwiń”, a Esc kończy naukę. Na początku
lekcja zamyka okna gry i ustawia księgę wysuniętą, na pierwszej stronie. Na końcu jest karta „Nauka skończona” ze
spisem lekcji i „Zagraj naprawdę”.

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
  przodku). Gdy przy przodku leży 48 miar urobku (wykuty kafel to jedna miara), grabarz przestaje kuć i go wynosi;
  gdy przy tym samym przodku pracuje dwóch, jeden nosi, a drugi kuje dalej. Urobek z kopania samego dołu idzie
  na wał przy jego krawędzi, a gruz, którym Cerber zasypał drogę, grabarz odkopuje bez przerw na wynoszenie.
- **Cykl pracy grabarza** (`Symulacja/KopanieZiemi.cs`): przygotowuje narzędzia (wbija pochodnię w ziemię, bierze kosz
  na plecy, kilof i łopatę) → osadza pochodnię w żelaznym uchwycie na ścianie za plecami → kuje → przy pełnym przodku łopatą ładuje
  urobek do kosza (po 6 miar na rzut, kosz mieści 48) → niesie kosz do dołu → wysypuje (strumień ziemi) → wraca. Gdy
  przodek odejdzie od pochodni dalej, niż sięga jej światło (10 kafli), wraca po nią, wyjmuje ją z uchwytu i osadza bliżej; zbyt
  daleką (albo gdy porzuci kopanie) zostawia — dopala się i gaśnie — i zapala nową. Każda faza ma swoją animację
  (`Rysunek/Ludzie/AnimacjeKopania.cs`, wypiek: nowe strony arkuszy grabarzy w `dane/grafika/duszki-ludzie`; stare
  klatki bez zmian), a kosz na plecach widać też w chodzie, wspinaczce i kuciu.
- **Światło.** Pochodnia w uchwycie na ścianie świeci jak pochodnie postaci z beta 2.0 (mapa świateł, mrok, rycina;
  w ciemności „tylko pochodnie” — tym samym promieniem i migotaniem) — grabarz, którego pochodnia tkwi na ścianie,
  nie świeci już sam; zostawiona pochodnia dopala się: płomień maleje, głowica czernieje, na ścianie osiada kopeć.
- **Dół na urobek** — nowy szablon w menu „Budowa” (i pod klawiszem B): przeciągasz go w bok od miejsca, gdzie stoi
  lud, na 2–8 kafli; ma 3 rzędy od tej wysokości w dół — w podłodze sali to dół, w ścianie szybu komora. Kują go
  wskazani grabarze (przy krawędziach wiszą liny). Gotowy dół mieści 24 miary na kafel; pełne rzędy zasypują się od dna,
  a pełny dół znika — trzeba wykopać nowy. Bez dołu grabarze nie mają gdzie wysypać urobku: stają przy przodku
  i czekają, a kronika przypomina o dole. Bot sam wyznacza dół przy drodze wiernych. Tablica atlasu „Urobek i dół”.
- **Grunt pod nogami** (uwaga użytkownika po pierwszym filmie: „Dlaczego ziemia lata w powietrzu? Ona ma mieć cały
  system swojej fizyki. I tak samo robotnicy? Dlaczego lewitują?”). W surowym szybie drogi (zanim staną stopnie)
  symulacja pozwala stać w każdym kafelku — to drabina — więc kupki i grabarze zostawali w powietrzu. Teraz:
  - urobek leży tylko na litym gruncie: z drabiny, liny i stopni szybu spada na dno, a gdy spod kupki wykuć kafel —
    zsypuje się niżej;
  - grabarz kuje, ładuje, wysypuje, szykuje narzędzia i osadza pochodnię tylko stojąc na gruncie (dno szybu, podłoga,
    postawione stopnie, kładka nad dołem — `KopanieZiemi.stanowisko`); kto wisi na drabinie albo linie (bo np. drugi
    wykuł mu kafel spod nóg), schodzi po niej na dno; stanowiska przy czole drogi i przy planach wyznacza się tylko
    na gruncie; kto w przejściu jeszcze uderzy z drabiny, rysuje się na drabinie, a nie w powietrzu z kilofem;
  - nad skrajnymi kolumnami gotowego dołu leży kładka na kołkach — z niej wysypuje się urobek, także do komory
    w ścianie szybu, pod którą szyb zszedł już w dół (wchodzi się na nią z drabiny);
  - dół zaczyna się przy gruncie; plan dołu, którego nie da się już kuć z gruntu, bot skreśla i wyznacza nowy.
- **Balans:** kucie z kilofem idzie 4 × szybciej, bo wynoszenie urobku to teraz osobna praca (dawniej „kucie”
  liczyło w sobie wszystko); łopata nabiera 6 miar na rzut, szykowanie narzędzi trwa 1 s, kosz mieści 48 miar,
  przodek jest pełny przy 48, dół mieści 24 miary na kafel (miara umowna: wykuty kafel to jedna). Te liczby ustawiono
  przy scaleniu z beta 2.0: zapasy w krypcie się kończą, więc partia nie może trwać dużo dłużej niż bez kopania.
  Z liczbami z gałęzi kopania (kilof 2,4, łopata 4, kosz i przodek 16, dół 8) bot (styl rozsądny, ziarna 1–20) kopał
  drogę wiernych średnio 15,3 min zamiast 8,3 i wygrywał 18 z 20. Teraz (ziarna 1–20, w nawiasie beta 2.0 bez
  kopania): rozsądny — droga 6,7–12,8 min, średnio 8,6 (8,3), wygrane 19 z 20 (20; przegrana na ziarnie 2 to dłoń
  z otchłani, która zabrała obu pobożnych); budowniczy — droga średnio 8,8 (8,4), partia 18,4 min (17,6), 19 z 20 (20);
  speedrun — droga 8,9 (8,3), partia 18,5 (16,9), 19 z 20 (20). Na ziarnach 21–40, których nie użyto przy strojeniu
  (rozsądny): droga 8,8 (7,8), partia 19,0 (17,6), wygrane 19 z 20 — tyle samo co beta 2.0 bez kopania. Grunt pod
  nogami (zejścia po drabinie na dno) dokłada do drogi ok. pół minuty.
- **Bot a dół na urobek:** miejsce na dół wybiera spośród do 40 najlepiej ocenionych (dawniej 8 — gdy wszystkie były
  w jaskiniach obok szybu, do których lud nie dojdzie, dół nie powstawał wcale i grabarze czekali do śmierci
  z głodu); kto kopie dół, nie zabiera miejsca przy drodze; a gdy zostanie jeden robotnik, kopie drogę sam (dotąd bot
  zawsze zostawiał jednego wolnego, więc droga stawała).
- **W beta 2.0** (scalenie 10.12, prośba użytkownika: „Dodaj ten system kopania do main do najnowszej wersji beta 2”):
  grabarz nosi pochodnię jak wszyscy, więc na ścianie zostawia pochodnię w żelaznym uchwycie (dawniej latarnię na
  haku); arkusze grabarzy wypieczone na nowo (pochodnia w zwykłych ruchach, bez niej — warianty „-kosz”). Czas drogi do
  jedzenia z dna szybu liczy już `CzasDoJedzenia` z beta 2.0 (ze wspinaczką), więc wcześniejsza poprawka z gałęzi
  kopania (`podrozDoWiadra`) odpadła.
- **Zapis** (w Kręgu ze zmianami): drogi postaci i plan drogi wiernych trafiają do zapisu, a dominacja liczy się od razu
  przy wczytaniu — wczytana partia idzie dalej tik w tik tak, jak szłaby bez zapisu (dotąd rozjeżdżała się od
  pierwszego tiku, także w samej beta 2.0). Zapis bez zmian Kręgu, zgodny z wersją TS, się nie zmienia.
- **Wyłącznik:** `--kopanie wyl` (albo `--krag-zmiany wyl`) — dawne kucie kaflami; bez zmian Kręgu nowe pola stanu
  zostają puste, więc zgodność z TS (zapis, skrót stanu, ryciny piksel w piksel) jest jak dawniej.
- Podgląd (`TRZEWIA_PODGLAD=1 dotnet test --filter PodgladKopania`): zrzuty z gry `testy/wyniki/kopanie-*.png`, bryły
  z bliska `bryly-*.png`, arkusz póz `pozy-kopania.png`, menu `menu-budowy.png`. Film z całego cyklu (kamera za
  grabarzem, podpisy faz, nudne odcinki przyspieszone): `TRZEWIA_PODGLAD=1 TRZEWIA_FILM=KATALOG dotnet test --filter
  PodgladKopania.Film`, potem `ffmpeg -framerate 30 -i KATALOG/k%05d.jpg -c:v libx264 -pix_fmt yuv420p film.mp4`.

### Zapasy w krypcie i trupy potępionych (6.12)

Prośba użytkownika: „będzie domyślnie postawione w naszej krypcie parę (około 6) wiader i worków z jabłkami, będą to
zapasy, nie będą się odnawiać, nie będzie można kupić więcej jedzenia; gdy się skończą, trzeba będzie wyjść na
powierzchnię i brać na dół potępionych, którzy nie żyją, i ich jeść. Co będzie ryzykowne, bo może nas wtedy zjeść
Cerber; dodatkowo spowolnij jego ruchy — na powierzchni jest stanowczo za szybki (oraz za mały). I usuń konwój
z jedzeniem (zapisz to roboczo)”. Notatka robocza (konwój, liczby, do decyzji): [`docs/zapasy-i-trupy.md`](docs/zapasy-i-trupy.md).

- **Zapasy** (`src/Trzewia.Symulacja/Symulacja/Zapasy.cs`): 3 wiadra po 13 i 3 worki po 11 porcji jabłek w krypcie
  z ołtarzem; z góry nic nie zjeżdża — konwój jest wyłączony roboczo (kod zostaje, `Konwoj.stan`), „Nakarm” odmawia,
  pieczęć „+” zniknęła z księgi, a karty wydarzeń nie sprzedają już jedzenia za krew („głód”, „wymiera”).
- **Cerber na tarasie ma stan:** obchodzi potępionych 3 × wolniej niż dawniej, przy każdym staje i jednego zabija —
  zostaje trup (do 9 porcji, leży 3 minuty). Kogo z ludu zobaczy na tarasie bliżej niż 20 kafli, goni (wolniej, niż
  biegnie grabarz, tak samo szybko jak grabarz z trupem) i połyka w całości. Na rysunku jest 1,6 × większy.
- **Wyprawy po trupy** (`WyprawaPoTrupa.cs`): gdy porcji jest mniej niż 3 na głowę (przed walką — 9), grabarz (bez
  grabarzy — rycerz, potem mnich) idzie do liny w szybie kosza, wspina się, wybiera trupa, przy którym według
  przewidywań Cerber będzie daleko, zarzuca go na plecy (idzie wolniej), wraca i kładzie go w krypcie — leży tam jak
  wiadro, z każdą porcją bardziej obgryziony. Zawraca, gdy Cerber idzie na niego; goniony rzuca trupa i ucieka;
  przyparty do skraju tarasu ginie.
- **Rysunek** (`Rysunek/Krag/ZapasyKrypty.cs`): wiadra i worki z jabłkami, trupy w krypcie, lina z węzłami z bloczka
  kozła do dna krypty, trup przerzucony przez ramię niosącego.
- **Boty** (36 partii, trzy style × ziarna 1–12): 36 wygranych, partia 15–21 min, 1 śmierć z głodu, Cerber pożarł
  kogoś w 6 partiach.
- Testy: `ZapasyTesty`.

### Kiedy iść po jedzenie (5.12)

Prośba użytkownika: „stwórz system przeliczenia, kiedy jednostka musi iść po jedzenie, bo teraz jest to po prostu
błędne i jednostki umierają po drodze do jedzenia (oczywiście ma być w tym margines błędu)” i o smrodzie obżarstwa:
„popraw, żeby nie wyglądało jak czupryna”.

- **Co było źle.** Postać ruszała do wiadra przy stałym głodzie (0,6), bez względu na odległość, a na drogę dostawała
  czas liczony po 14 tików na kafel. Prawdziwy chód jest wolniejszy (rycerz po schodach drogi wiernych ok. 23 tiki
  na kafel, obżarty w ulewie ponad 35), więc czas kończył się kafel czy dwa przed wiadrem. Postać uznawała, że
  „nie doszła”, odpuszczała jedzenie na 10 s, wracała do pracy i umierała z głodu. Spod krypty (200–260 kafli)
  dochodziła do wiadra przy głodzie 0,9–1,0.
- **Przeliczenie** (`src/Trzewia.Symulacja/Symulacja/CzasDoJedzenia.cs`): co pół sekundy każda postać ludu (głód od
  0,15) liczy czas drogi do najbliższego jedzenia — po prawdziwej drodze, kafel po kaflu (w bok, wspinaczka, schody,
  w dół), swoim tempem (rola, zbroja, weteran, obżarstwo, ulewa, woda) — i czas do głodu (aż głód zacznie zjadać
  życie). Musi ruszyć, gdy czas do głodu ≤ czas drogi × 1,5 + 10 s (**margines błędu**). Wtedy przerywa każde zajęcie
  poza drogą do jedzenia, niesieniem jedzenia i walką rycerza (temu jedzenie przynoszą kurierzy); mnich nie zostaje
  przy Cerberze, pielgrzym wraca z krypty.
- **Na drogę** dostaje tyle samo czasu (droga × 1,5 + 10 s, nie mniej niż dawniej), a gdy mimo to nie zdąży, szuka
  drogi znów po sekundzie, zamiast odpuszczać jedzenie na 10 s.
- **Odcięty od jedzenia** (np. w lochu za opuszczoną kratą), który musi już jeść, dostaje jedzenie od kuriera.
- **Margines z pomiaru** (boty, ziarna 1–12, 1049 dróg do wiadra): prawdziwy czas drogi / wyliczony — mediana 0,97,
  99% ≤ 1,26, najwięcej 1,32; głód w drodze / wyliczony — najwięcej 1,18 (ulewa w drodze).
- **Wynik** (boty rozsądny, budowniczy, speedrun, ziarna 1–30, 90 partii): śmierci z głodu 43 → 3, wygrane 84 → 90;
  partia dłuższa o ok. 1 min (mediana 13,5 → 14,9 min — pobożni wracają z krypty wcześniej, żeby zdążyć).
- Działa tylko w Kręgu ze zmianami (`--krag-zmiany wyl` — jak w TS). Rozkazu ze sterowania postacią nie przerywa.
- **Smród obżarstwa** (`RysKrag.rysujZarlokow`): zielonkawe falki zaczynały się na samej głowie i tam były najmocniejsze
  — wyglądały jak zielone włosy. Teraz unoszą się nad czubkiem głowy (z wysokości postaci i położenia głowy), cieńsze,
  półprzezroczyste, wyłaniają się i gasną.
- Testy: `CzasDoJedzeniaTesty`.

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
  **Z** — zapisz (od 11.12: szybki zapis do autozapisu; zapisy z podpisem — „Zapisz” w menu), **L** — klucz do ryciny i nowy **T** — atlas; budowa i odwołanie rozkazu — w medalionach (niżej)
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
- Stan zostaje do końca uruchomienia gry (także po wyjściu do menu i powrocie). Samouczek (od 12.12): chowania księgi
  medalionem uczy lekcja „Księga”, menu budowy pod młotkiem — lekcja „Dół na urobek”.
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
  („Dante's Inferno · beta 1.0”, od 10.12 „beta 2.0”), plansza tytułowa filmu, napisy końcowe i tytuł okna.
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
folder co w Alphie 1 w C#. Ustawienia i klawisze są wspólne, a partie, osiągnięcia i atlas Dante's Inferno mają własne
pliki (`zapis-*.json`, `osiagniecia-krag.json`, `atlas-krag.json`).

**Zapisy gry** (od 11.12, `Aplikacja/Zapisy.cs`, ekran `Aplikacja/Screens/EkranZapisow.cs`):

- Każdy zapis to dwa pliki: partia (`zapis-N.json`) i opis (`zapis-N.opis.json`). Opis zawiera podpis, datę, tik
  partii, lud, poległych, procent pieczęci, informację, czy partia się skończyła, i miniaturę (JPEG 384 px w base64).
  Spis zapisów czyta tylko opisy, więc nie wczytuje partii.
- **Autozapis** to dalej `zapis-krag.json` (opis w `zapis-auto.opis.json`). Gra zapisuje go co minutę, przy wyjściu
  z gry do menu (gdy autozapis jest włączony w ustawieniach) i pod klawiszem **Z**. Ręcznie się go nie nadpisuje.
  Stary `zapis-krag.json` bez opisu widać w spisie jako „Autozapis” z „datą nieznaną”.
- **Miniatura** to obraz gry przerysowany do małego płótna w chwili zapisu. Przy zapisie z menu jest to klatka
  z chwili wyjścia z gry, czyli to, co gracz widział, wciskając Esc.
- Menu: **Kontynuuj** (przerwana gra albo ostatni nieskończony zapis; wybrane od razu, gdy jest do czego wracać),
  **Nowa gra**, **Zapisz** (tylko w czasie gry), **Wczytaj zapis**, Samouczek, Atlas, Osiągnięcia, Ustawienia.
  Przyciski „Kontynuuj”, „Zapisz” i „Wczytaj zapis” są złożone z ozdobników rysunku i pisma Almendra, tego samego co
  w rysunku (`narzedzia/menu/przyciski-pismem.py`). Dawne „Graj dalej” i „Wczytaj grę” leżą w `oryginaly/`.
- Ekran zapisów: strzałki, kółko i mysz wybierają. Enter wczytuje albo zapisuje, Delete albo „usuń” na karcie usuwa
  (w oknie potwierdzenia domyślnie wybrane jest „zostaw”). Esc albo „‹ menu” wraca. Przy zapisie Enter otwiera pole
  podpisu: pierwszy znak zastępuje podpis domyślny, Backspace kasuje, Enter zapisuje, Esc anuluje.
- Treść zapisu partii (`Symulacja/Zapis.cs`) ma od 13.12 także **stan losowania** (pole `rng`). Wczytana partia
  toczy się dalej dokładnie tak samo jak ta, z której zapisano: dłoń z otchłani, ofiary Cerbera na tarasie, ciosy
  w walce wypadają tak samo, więc zapis od testera odtwarza to, co widział. Zapis sprzed 13.12 (bez tego pola)
  wczytuje się jak dawniej — losowanie zaczyna od ziarna partii. Testy: `ZapisTesty.WczytanaPartiaToczySieDalejTakSamo`
  i `ZapisTesty.StaryZapisBezStanuLosowaniaSieWczytuje`.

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
