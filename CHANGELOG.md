# Zmiany

## TRZEWIA: księga z obrazka użytkownika — 21.12
Gałąź `claude/project-thread-ayxy1r` (od `main` 2917f36). Prośba użytkownika, z obrazkiem otwartej księgi: „Zmień
aktualny wygląd księgi na tą”. Sam wygląd, bez nowego systemu.
- Księga ludu pod płytą to teraz rysunek użytkownika (`dane/grafika/ksiega/`, `Rysunek/Interfejs/KsiegaObraz.cs`):
  ciemnoczerwona oprawa i gładkie beżowe karty z czarnym obrysem. Obrazek jest węższy niż miejsce na księgę, więc
  rozciągają się tylko karty, a brzegi i grzbiet zostają w proporcjach.
- Lewa karta: czerwony nagłówek z klamrą, godła ról po skosie jak na obrazku (kilof, krzyż, miecz w pierścieniach
  ociekających smołą) z odznaką liczby; zaznaczona rola — złoty pierścień i złota nazwa, pusta — przygaszona.
- Prawa karta: „zasoby” i nazwy małą literą, ikony z obrazka (złoty krzyż, kropla krwi, jabłko, srebrne i złote monety,
  zielona pięść oddania) — te same ikony w lotach zasobów, oknie ulepszeń i atlasie. Udziec i mięso zostały z kreski.
- Przewracana kartka i zagięty róg w tym samym stylu (beż, czarny obrys). Księga atlasu została z pergaminu.
- **Żelazo to teraz srebro** (decyzja użytkownika, jak na obrazku: „Srebro w całej grze”): wszystkie napisy gry, atlas,
  samouczek, podpowiedzi i `WIZJA.md`. W kodzie zasób dalej nazywa się `zelazo` (zapisy gry bez zmian). Przymiotniki
  przedmiotów („żelazny uchwyt”, „Żelazne ramię”) zostały.

## TRZEWIA: chodzenie w głąb, światło i mrok — na `main` — 20.12
Gałąź `claude/project-thread-i02rag` (od `main` 272e8fa), scalona z `main` 20.12 po początku gry (prośba użytkownika:
„Scal wszystko co jeszcze scalone nie jest na main”). Prośba użytkownika: „postacie ma się dać wysłać gdziekolwiek
w tę głębię”; decyzje użytkownika z 20.12: chodzenie w głąb ma zmieniać też rozgrywkę („Też rozgrywka”), a zmianą jest
„Światło i mrok”. Wzmacnia filar 2 z `WIZJA.md` (kopanie w ciemności). Opis: `dantes-inferno-cs/README.md`,
„Głębia pod ziemią”.
- **Chodzenie w głąb** (`Symulacja/ChodWGlab.cs`, `Creature.gd`). Lud chodzi po całej głębi pustek: idzie tam, gdzie
  stoi rzecz, której używa, grabarze kują przodek każdy ze swojego pasa, w walce staje się na głębokości przeciwnika,
  bez zajęcia lud przechodzi gdzie indziej, najchętniej w światło. Lina, schody i kubeł wiszą przy przednim skraju.
  Droga w głąb kosztuje trochę czasu.
- **Rozkaz w głąb.** Klik w posadzkę w głębi (`Glebia3D.posadzkaPod`) wysyła zaznaczonych na to miejsce i tę głębokość
  (`Polecenie.gd`); grupa staje obok siebie w głąb. Klik w postać trafia tam, gdzie ją widać.
- **Światło i mrok.** Pochodnia grabarza wisi na swojej głębokości (na skale za plecami — pod tylną ścianą, dokąd grabarz
  idzie) i świeci kulą 10 kafli; do tego sala startowa, kuźnia i warsztat przy pracy, pieczęć. W mroku kucie,
  ćwiartowanie i modlitwa idą o 30% wolniej, a obłęd rośnie dwa razy szybciej; przy głowie ciemny sierp, na karcie
  „w mroku”, co jakiś czas „ciemno… ciemno…”.
- **Rysunek:** postać ze wszystkim, co przy niej (cień, znaki, pierścień zaznaczenia, proporczyk rozkazu, niesione
  rzeczy, dymki, własna pochodnia), na swojej głębokości; rozstęp tłumu tylko w obrębie tej samej głębi.
- **Testy:** `ChodWGlabTesty` (rozkaz z głębią, kula światła, mrok i obłęd, klik w posadzkę, lud rozchodzi się
  i przeżywa), klik w postać w testach sterowania liczony na jej głębokości; film `FilmChoduWGlab`. Pełny przebieg
  po scaleniu z początkiem gry: 247 z 247.

## TRZEWIA: początek gry — Cerber w jaskini, bez chodzenia nad otworami — 20.12
Gałąź `claude/project-thread-sih616`. Prośba użytkownika: „teraz sam początek gry. W pierwszej animacji po rozpoczęciu,
czyli tam, gdzie czekamy, aż przejmiemy kontrolę nad grą, po pierwsze Cerber ma wtedy być w jaskini i nie ma wychodzić
do momentu przejęcia kontroli przez nas, a po drugie postacie przechodzą nad dziurami (ta od światła i ta od liny),
jakby tam było podłoże, w efekcie czego lewitują. To samo dzieje się w kopalni: gdy chcą się dostać do drabiny drogi
wiernych, to kilka kroków robią w powietrzu […] wymyśl na to jakiś sposób”. Opis: `dantes-inferno-cs/README.md`,
„Scena wejścia na tarasie w 3D”, „Otwory w posadzce”, „Drabina drogi wiernych”.
- **Cerber w scenie wejścia** siedzi w jaskini (widać oczy w ciemności), pierwszy raz wychodzi 7,5 s po przejęciu
  sterowania. Tłum i szczątki we wstępie nie liczą się już z dawnym wzorem obchodu Cerbera (niewidzialny pies
  rozpędzał tłum i zostawiał szczątki przy skraju).
- **Otwory w posadzce tarasu:** wyloty szybu światła i szybu liny są narysowane w ramie z belek. Lud obchodzi je
  za nimi (także droga skrajem po trupy), na linę wchodzi z boku otworu. Trupy, łby, tłum i deski kładki nie leżą nad nimi.
- **Scena wejścia:** szóstka staje w kolejce obok otworu liny i schodzi po kolei (dawniej każdy przeskakiwał na linę).
- **Drabina drogi wiernych** stoi po stronie wejścia do szybu: z sali schodzi się prosto na nią (dawniej ok. 3 kroki
  w powietrzu).
- **Testy:** `OtworyTarasuTesty` (6 nowych), podgląd `PodgladPoczatku`. Pierwszy pełny przebieg złapał dwa błędy:
  grabarz z wyprawy po trupa zatrzymywał się na zawsze przy krawędzi otworu światła (lud umierał z głodu ok. 9 min)
  i scena wejścia nie kończyła się, gdy gra rysowała rzadko. Oba naprawione. Pełny przebieg po scaleniu z najnowszym
  `main` (głębia 3D pod ziemią): 240 z 240.

## TRZEWIA: głębia 3D pod ziemią — na `main` — 20.12
Gałąź `claude/project-thread-i02rag`, scalona z `main` 20.12 (prośba użytkownika: „daj ten widok 3d na main”). Prośba
użytkownika: „chcę, żeby każde pomieszczenie i w ogóle cała gra była w takim samym stylu 3D jak aktualnie taras, czyli
pełne 3D oprócz postaci”, potem „dopracuj to, niech krawędzie nie będą kościste, tylko zaokrąglone i realistyczne,
rzeczy takie jak ten krzyż albo jabłka […] w różnych miejscach w tej głębi”. Opis: `dantes-inferno-cs/README.md`,
„Głębia pod ziemią”.
- **Głębia pustek** (`Glebia3D.cs`). Każda pustka pod ziemią ma 6 kafli w głąb: posadzka, strop i boczne ściany
  w perspektywie, tylna ściana z ryciny. Krawędzie skały są gładkie i zaokrąglone, z cieniem i fakturą. Nieodkryte
  jaskinie zostają skałą jak na rycinie.
- **Rzeczy w głębi** (`Symulacja/Glebia.cs`). Ołtarz z promieniem, zapasy, trupy, urobek, pochodnie, meble pokoi,
  loch, komnata z dźwignią, krypta z pieczęcią i ruiny stoją w różnej głębi, a światła świecą z niej. Głębokości liczą
  się z ziarna rzeczy, bez losowania z symulacji.
- **Klik w dźwignię** (rozkazy kliknięciem w cel) liczy się na jej głębokości.
- **Postacie** zostają na razie na przednim skraju; chodzenie w głąb czeka na decyzję.
- **Łby na linach** (z `main`): otwór w półce nad kryptą rysuje się na przekroju, a tobół spada z rąk niosących
  na pieczęć w głębi krypty.
- **Testy:** 231 z 231 przechodzi w pełnym przebiegu po scaleniu z `main` (z rozkazami kliknięciem i łbami na linach).

## TRZEWIA: łby Cerbera na linach — na `main` — 20.12
Gałąź `claude/project-thread-sih616`, scalona z `main` 20.12 (prośba użytkownika: „scal zmiany które zrobiłeś do main”).
Prośba użytkownika: „głowy cerbera mają opadać w obrębie max 5 metrów od niego, gdy każda opadnie, 2 najsilniejsze
postacie związują je wszystkie linami (ma być tego pełna animacja) i muszą je wrzucić do ostatniej krypty
z odpowiednią animacją upuszczania ich tam”. Opis: `dantes-inferno-cs/README.md`, „Łby na linach”.
- **Łby spadają** z karku po łuku i lądują 3–5 m od cielska Cerbera.
- **Dwaj najsilniejsi** sami obwiązują każdy łeb liną, wloką go na stos, wiążą trzy w tobół, niosą go między sobą
  do szybu liny, spuszczają na dno, niosą na półkę nad ostatnią kryptą i zrzucają przez otwór w półce. Kto zginie,
  tego zastępuje następny. Głód niosących nie rośnie ponad 35%, dopóki nie skończą.
- **Animacje** (nowe klatki w arkuszach ludzi, 49 → 54 MB): wiąże, wlecze, dźwiga, niesie tobół z przodu, z tyłu
  i sam na plecach, spuszcza po linie, rozhuśtuje i puszcza.
- **Rysunek:** łby w locie i w kałuży, liny do dłoni, krwawa smuga po wleczeniu, tobół, otwór w półce, spadek tobołu
  na ołtarz; łby zapalają się w tobole.
- **Testy:** `LbyZwiazaneIZrzuconeKonczaPartie` (ziarna 3 i 8), `LbySpadajaNajwyzejPiecMetrowOdCerbera`; film `FilmLbow`.
  Pełny przebieg po scaleniu z najnowszym `main`: 228 z 229. Test napisów końcowych nie wczytał czcionki w pełnym
  przebiegu (jak 20.12 przy scenie wejścia); uruchomiony osobno przechodzi (6/6).

## TRZEWIA: scena wejścia na nowym tarasie w 3D — na `main` — 20.12
Gałąź `claude/upbeat-brown-stygoh`, scalona z `main` 20.12 (prośba użytkownika: „Scal z main”). Zgłoszenie użytkownika: „przecież w wersji, którą mi wysłałeś, nie ma tarasu nowego”.
Opis: `dantes-inferno-cs/README.md`, „Scena wejścia na tarasie w 3D”.
- **Scena wejścia** (`WstepKregu.cs`). Pokazywała stary, płaski taras, a to pierwsze, co widzi gracz. Teraz szóstka wstaje
  z błota na tarasie w 3D (w różnej głębi) i idzie po posadzce do liny. Kadr przesuwa się ku jaskini Cerbera, na ile
  pozwala szerokość ekranu (szóstka zostaje w kadrze).
- **`RysTaras.jest`** nie wyłącza już 3D we wstępie. Oko czujności i łby (`HudCerbera`) dalej czekają do końca sceny.
- **Testy:** 218 z 219 przeszło w pełnym przebiegu. Jeden test napisów końcowych nie wczytał czcionki, bo równolegle
  budowała się paczka; uruchomiony ponownie przechodzi (6/6). Scena sprawdzona na klatkach `--podglad-wstepu`.

## TRZEWIA: balans walki z Cerberem — trupy bliżej liny — na `main` — 18.12
Gałąź `claude/upbeat-brown-stygoh`, scalona z `main` 18.12 (prośba użytkownika: „Tak, scal z main”). Prośba użytkownika: „zrób zmianę balansu i nagraj nowy gameplay” (wybór: „Trupy
bliżej liny”). Opis: `dantes-inferno-cs/README.md`, „Łowy Cerbera” i „Pomiar botem”.
- **Łowy Cerbera.** Trzy łowy na cztery są po stronie liny, 7–26 kroków od jaskini (`CerberTarasu.KU_LINIE`), a czwarty
  po drugiej stronie. Wcześniej było po równo, a trupy na lewo od jaskini były dla wypraw z liny za daleko.
- **Pomiar botem** (6 ziaren; 219 testów przechodzi). Bot wygrywa 4 partie z 6, wcześniej 2 z 6. Walka do trzeciego łba trwa 16–25 min
  (wcześniej 22–29 min). Przegrane: na jednym ziarnie Cerber pożera rycerza, na drugim walka idzie za wolno i dwóch
  umiera z głodu.

## TRZEWIA: taras w 3D, walka z Cerberem, ofiara z łbów; drzewo ulepszeń zamiast ekwipunku — na `main` — 17.12
Gałąź `claude/upbeat-brown-stygoh`, scalona z `main` 18.12 (prośba użytkownika: „Tak, scal z main”). Prośba użytkownika: „usuń system ekwipunku — to był błąd, dodaj na dole ekranu
drzewo ulepszeń […] usuń podgląd postaci dotychczasowy i użyj tego, który ci wysłałem […] zmień taras, po lewej stronie
ma być jaskinia, w której jest Cerber […] cerber ma mieć 6000 punktów życia, 1,6 razy większą ochronę i 2,3 raza większy
atak […] gdy zbierzemy wszystkie 3, trzeba je zanieść do ołtarza […] a pod nami ma zapaść się ziemia”. Opis:
`dantes-inferno-cs/README.md`, „Taras, Cerber i ofiara z łbów”.
- **Ekwipunek usunięty.** Zamiast niego jest jedno drzewo ulepszeń dla całej szóstki, w trzech gałęziach po 8 węzłów:
  obrażenia za krew, chód za jedzenie, kopanie za żelazo.
- **Okno postaci według rysunku.** Witraż roli w kolorze postaci (rycerz — krew, grabarz — rdza, mnich — fiolet), przed
  nim oddychające popiersie, a w 6 polach umiejętności postaci.
- **Pieczęć.** Nowy wygląd; mnisi kruszą ją 15 razy szybciej.
- **Taras w trzech wymiarach.** Jest długi i głęboki, a postacie chodzą po nim w każdą stronę (klik albo strzałki).
  Jaskinia Cerbera jest w tylnej ścianie, potępieni tłoczą się przy niej, a lina do kopalni jest po prawej.
- **Oko czujności.** Otwiera się, gdy postać jest bliżej niż 16 kroków od jaskini. Otwarte do końca robi się czerwone
  i Cerber wybiega.
- **Walka z Cerberem.** Cała toczy się na tarasie: 6000 życia, pancerz 50, atak ×2,3, smycz 24 kroki od jaskini.
  Postać sama sypie mu pyłem w pysk (raz na 20 s, odstrasza na 3 s). Ścięte łby trafiają do lewego górnego rogu.
- **Ofiara.** Trzy łby niesie się na ołtarz na dnie. Przerywnik trwa 20 s, potem ziemia się zapada (wygrana
  „uwolnienie”). Po napisach jest karta „Krąg Czwarty — wkrótce”.
- **Wyprawy po trupy.** Idą skrajem tarasu. Grabarz liczy z góry, jak bardzo otworzy mu się oko po drodze.
- **Pomiar botem** (6 ziaren, liczby Cerbera jak wyżej): bot wygrywa 2 partie z 6. Walka do trzeciego łba trwa
  22–29 min, a przegrane to głód w długiej walce. Trupy na lewo od jaskini są dla wypraw z liny po prawej za
  daleko albo za groźne. Po pieczęci jedzenie kończy się w kilka minut, co jest do decyzji o balansie.
- **Testy dawnej walki przy pieczęci** usunięte (zastępuje je `WalkaNaTarasieTesty`). Głód, dźwignia, zapasy
  i naprawione ziarna grają do skruszenia pieczęci, a nie do wygranej. Łby i pościg Cerbera są sprawdzane na tarasie.
- **Poprawka kamery po pieczęci.** Przerywnik pęknięcia pieczęci czekał na wyjście dawnego bossa z pieca, które już nie
  następuje. Kamera stała więc na pieczęci, a HUD był schowany przez całą walkę, aż do pominięcia. Teraz scena kończy się
  2,2 s po skruszeniu, z podpisem „Pieczęć skruszona. Ołtarz czeka na trzy łby Cerbera.”. Kamera za ludem patrzy na walkę
  na tarasie, gdy Cerber goni albo gdy lud wyszedł na taras po łby. Test: `CutscenaTesty.WejscieKonczySieSamoPoSkruszeniuPieczeci`.
- **`WIZJA.md`.** Zmienione: przebieg partii (Cerber na tarasie, ofiara), wygrana i ekwipunek w „Co gracz robi”.
  Krąg Czwarty dopisany do listy „Po Kręgu Trzecim”.

## Dante's Inferno w C#: zapis pamięta stan losowania — na `main` — 13.12
Gałąź `claude/relaxed-gauss-vmmiyy`, scalona z `main` 13.12 (prośba użytkownika: „Tak”). Prośba użytkownika: „Tak, napraw to” (po wyjaśnieniu, że zapis nie pamięta
stanu losowania). Opis: `dantes-inferno-cs/README.md`, „Zapis”.
- **Błąd:** zapis miał całą partię poza stanem generatora losowania. Przy wczytaniu gra budowała świat od ziarna,
  więc losowanie zaczynało się od początku, jakby partia dopiero ruszała. Wczytana partia toczyła się inaczej niż ta,
  z której zapisano (na ziarnach 3 i 6 już po 6000 tików postacie i zasoby były w innym stanie), a zapis od testera nie
  odtwarzał tego, co widział.
- **Poprawka** (`Symulacja/Zapis.cs`): zapis ma pole `rng` ze stanem generatora (`Rng.Stan`), a wczytanie ustawia go
  na samym końcu. Zapis sprzed 13.12 nie ma tego pola i wczytuje się jak dawniej. Format zostaje w wersji 5 (gra
  w przeglądarce nieznane pole pomija).
- **Testy** (`ZapisTesty`): `WczytanaPartiaToczySieDalejTakSamo` — ziarna 1, 3 i 6, zapis w tiku 12 000, 35 000
  i 60 000, potem 6000 tików dalej w obu partiach: ten sam stan i ten sam stan losowania (przed poprawką nie
  przechodził żaden z trzech przypadków); `StaryZapisBezStanuLosowaniaSieWczytuje`.

## TRZEWIA: wizja gry na jednej stronie (`WIZJA.md`) — na `main` — 13.12
Gałąź `claude/relaxed-gauss-vmmiyy`, scalona z `main` 13.12 (prośba użytkownika: „Scal”). Prośba użytkownika: „Zostajemy w kierunku tym co jest teraz, nazwa będzie trzewia.
Czy 2 punkt możesz wykonać za mnie? […] Porzucam projekt z unity” (punkt 2: jedna strona o grze — co gracz robi przez
80% czasu, jak wygrywa, jak przegrywa, trzy filary).
- **`WIZJA.md`** — decyzje (nazwa TRZEWIA, tylko Krąg Trzeci w C#, bez telefonu, bez Unity), gra w jednym zdaniu, kogo
  prowadzi gracz, co robi przez 80% czasu, przebieg partii, wygrana i przegrana, trzy filary (głód, kopanie
  w ciemności, szóstka, która się rozpada), sito na nowe pomysły, czym gra nie jest, rzeczy do sprawdzenia, kiedy
  Krąg Trzeci jest skończony, pomysły na po Kręgu Trzecim.
- **`CLAUDE.md`** — Claude czyta `WIZJA.md` przed zmianą w grze i mówi, gdy prośba wykracza poza Krąg Trzeci albo nie
  wzmacnia żadnego filaru; decyzja zostaje u użytkownika.
- **`README.md`** — nowy opis gry w pierwszym akapicie i odnośnik do `WIZJA.md`.
- Gra bez zmian: nazwa „Dante's Inferno” w grze i folder `trzewia-unity/` czekają na osobną decyzję.

## Dante's Inferno w C#: ekwipunek postaci — rzeczy, waga, ulepszenia w kuźni, statystyki — na `main` — 12.12
Gałąź `claude/busy-davinci-fe4ngs`, scalona z `main` 12.12 (prośba użytkownika: „Scal do main”). Opis: `dantes-inferno-cs/README.md`, „Co jest w tej wersji” i „Ekwipunek postaci”.
- **Ekwipunek** — prośba użytkownika: „Dodaj p prawej stronie mały kwadracik z możliwością otwarcia ekwipunku
  postaci, każdy domyślnie ma jakieś przedmioty na 1lvl. W kuźni będzie można przedmioty ulepszać, oraz z zabitych
  postaci w przyszłości będzie wypadać loot (nie ludzi). Z bossów będą wypadać lepsze rzeczy, póki co dodaj po parę
  dodatkowych zbroi i szat dla każdego, kazda zbroja miecz kilof i laska będą zadawały inne obrażenia będą dawały inna
  ochronę ale głównie im cięższa rzecz tym wolniej się poruszamy i szybciej męczymy przez co szybciej jesteśmy głodni.
  Pod ekwipunkiem mają być statystyki postaci”.
  - Kwadracik ze skrzynią po prawej stronie okna postaci i paska sterowania, albo klawisz I, otwiera okno ekwipunku
    (`Rysunek/Interfejs/OknoEkwipunku.cs`). W oknie jest broń i strój na sobie z przyciskiem „Ulepsz”, skrzynia
    (dotknięcie zakłada, podpowiedź mówi, co się zmieni) i statystyki postaci pod spodem. Okno idzie za zaznaczoną
    postacią; zamyka je ×, kwadracik, I albo Esc.
  - Rzeczy (`Symulacja/Ekwipunek.cs`): rycerz ma 3 miecze i 4 zbroje (kolczuga, przeszywanica, brygantyna, płyta),
    grabarz 3 kilofy i 4 stroje, mnich 3 laski i 4 szaty. Każda rzecz ma inne obrażenia albo ochronę i inną wagę.
    Wszyscy zaczynają w zestawie startowym na 1. poziomie, a reszta rzeczy roli leży w skrzyni.
  - Waga ponad zestaw startowy: −1,5% szybkości i +2% głodu na kilogram (lżej — odwrotnie). Broń mnoży siłę ciosu
    (u mnicha także cios księgą), strój daje pancerz, kilof — tempo kucia.
  - Kuźnia ulepsza rzeczy z kolejki zleceń, przed częściami zbroi: 2, 4, 6 i 8 żelaza na poziomy 2–5, każdy poziom to
    +15% obrażeń, +25% ochrony albo +8% kucia. Odwołanie oddaje żelazo.
  - Ekwipunek jest w zapisie gry (stary zapis — zestaw startowy). Wskrzeszony wstaje w swoich rzeczach. Łup z bestii
    i bossów dojdzie później przez `Ekwipunek.dodaj`.
  - Samouczek ma lekcję 12 „Ekwipunek” (razem 23 lekcje; przejście wszystkich sprawdzone od początku do końca). Atlas
    pisze o ulepszeniach na tablicach „Kuźnia” i „Zbroja rycerza”.
  - Testy `EkwipunekTesty` i `OknoEkwipunkuTesty`.
- **Krąg Dantego bez zmian:** postać w zestawie startowym liczy dokładnie jak przedtem — odcisk partii botów identyczny.

## Dante's Inferno w C#: nowy samouczek na łące — owce, wilk, domy z drewna — na `main` — 12.12
Gałąź `claude/busy-davinci-fe4ngs`, scalona z `main` 12.12 (prośba użytkownika: „Scal do main”). Opis: `dantes-inferno-cs/README.md`, „Co jest w tej wersji” i „Samouczek na łące”.
- **Nowy samouczek** — prośba użytkownika: „Usuń teraz samouczek i zrób nowy. Ale będzie on kompletnie inny, nie ma
  być w dantes inferno. Samouczek nawet nie ma być w kopalni tylko na łące, (kręgów będzie dużo więc nie bedzie
  obejmował części z walka z cerberem zamiast tego daj jakieś zwierzę) zamiast ludu który się je mają być owce
  (DOPRACUJ JE), a kopanie w dół ma działać normalnie, tak samo jak budowanie. Ale jeśli budowla jest na ziemii a nie
  pod powierzchnia to ma mieć inną teksturę. Samouczek ma uczyć wszystkiego co jest do tej pory dostępne w grze
  (wiadomo oprócz menu atlasu i tak dalej)”.
  - Stary samouczek (karty z rycin w kręgu, `Samouczek/Rozdzialy.cs`) i pieczęć „Nakarm” w księdze zniknęły; klawisz
    1 nic już nie robi.
  - Łąka (`World.generujLake`, `Sim.laka`): obóz pielgrzymów z kapliczką, workami jabłek, rzeźnią i zagrodą owiec
    z bramą na dźwignię; las na pagórkach; pod trawą ziemia i skała z żyłami, pod obozem grota ze starym kamieniem.
    Dzień nad ziemią, mrok pod darnią.
  - Owce zamiast ludu, którym się karmi (stado, jagnięta, ubój w rzeźni, mięso), wilk z lasu zamiast Cerbera,
    domy z drewna na trawie (sypialnia z bali, warsztat z desek, kuźnia na podmurówce) zamiast izb w skale.
  - Kopanie i budowanie jak w grze. Na łące grabarz po skończonej robocie wynosi resztę urobku do dołu
    (`Stworzenia.sprzatajPoRobocie`, test `LakaTesty`). Droga wiernych schodzi schodami do groty, a jamę przy
    wejściu przechodzi się po linie.
  - Ołtarz to na łące kapliczka także w napisach: „Idą do kapliczki”, przycisk „Kapliczka” w pasku mnicha,
    „Do kapliczki” w oknie postaci, „odprawia rytuał przy kapliczce” i wpisy w kronice.
  - 22 lekcje (`Aplikacja/Screens/Samouczek/`): kamera, role i zaznaczanie, sterowanie postacią, rozkazy, wilk, dół na
    urobek, kopanie ramką, szyb, korytarz, ciemność i obłęd, izba w skale, dom na łące, księga (racje, oddanie,
    chowanie), mały zapas, brama, owce i mięso, kapliczka, cud, droga wiernych, lina, karta losu, pauza i kronika.
  - Tabliczka pasterza w rogu płyty: płotek postępu z owcą, kroki odhaczane, gdy gracz naprawdę coś zrobi, wskazania
    na interfejsie i na łące, kamera dowozi wskazane miejsce w kadr. W krokach czekania czas płynie 3 × szybciej.
  - Przejście wszystkich 22 lekcji sprawdzone od początku do końca (gracz klika tam, gdzie wskazuje tabliczka).
    Wskazanie kapliczki celuje w skrzynkę z figurką, ponad głowami pielgrzymów — dotknięcie przy słupie trafiało
    w stojącą tam postać zamiast w kapliczkę.
- **Poprawki przy okazji:**
  - Zapiski (K) wywracały się, gdy w kronice był wpis o pracy (zmiana racji, mały zapas) — brakowało mu barwy. Także
    w kręgu. Test `ZapiskiTesty`.
  - „Kują oznaczoną skałę (4 kafli)” — liczba kafli odmienia się teraz poprawnie („4 kafle”, „5 kafli”); na łące
    „Kopią oznaczoną ziemię”.
  - Rycina łąki: za lewym brzegiem świata, nad trawą, zamiast ciemnego pasa jest niebo.
  - Ta sama myśl kilku postaci stojących obok siebie („postawione”, „wykute”) to jeden napis zamiast stosu trzech.
- **Krąg Dantego bez zmian:** odcisk partii botów identyczny jak przed zmianami.

## Dante's Inferno w C#: zapisy gry, atlas w wyglądzie gry, bez pozostałości po pierwszych wersjach — na `main` — 11.12
Gałąź `claude/busy-davinci-fe4ngs`, scalona z `main` 11.12 (prośba użytkownika: „Scal do main”). Opis: `dantes-inferno-cs/README.md`, „Co jest w tej wersji” i „Zapis”.
- **Zapisy gry** — prośba użytkownika: „Dodaj system zapisu gry, wczytaj grę włącza zapisy gdzie można wybrać
  konkretny, a po spauzowaniu gry na górze ma być kontynuuj […] zamiast wczytaj grę ma być napis wczytaj zapis. Każdy
  zapis […] ma być podpisany i ma być jego data i ma być okienko z […] zrzutem […] W menu podczas gry ma być możliwość
  zapisu (opcja zapisz)”.
  - Zapisów może być wiele (`Aplikacja/Zapisy.cs`). Każdy to partia `zapis-N.json` i opis `zapis-N.opis.json` z podpisem,
    datą, liczbami partii i miniaturą (JPEG 384 px). Autozapis zostaje w `zapis-krag.json`; stary zapis bez opisu
    widać jako „Autozapis”.
  - Menu: na górze **Kontynuuj** (wraca do przerwanej gry; bez niej wczytuje ostatni nieskończony zapis), w czasie gry
    **Zapisz**, a zamiast „Wczytaj grę” — **Wczytaj zapis**. Nowe przyciski są złożone z ozdobników rysunku i pisma
    Almendra (`narzedzia/menu/przyciski-pismem.py`), dawne „Graj dalej” i „Wczytaj grę” leżą w `oryginaly/`.
  - Ekran zapisów (`Aplikacja/Screens/EkranZapisow.cs`) w stylu ustawień: karty z miniaturą, podpisem, datą („dziś,
    17:28”), czasem partii, ludem, poległymi i pieczęcią. Zapis: „Nowy zapis” albo nadpisanie starego, podpis
    z klawiatury. Usuwanie z potwierdzeniem (domyślnie „zostaw”). Obsługa klawiaturą, myszą i kółkiem.
  - Miniatura to obraz gry z chwili zapisu, a przy zapisie z menu — klatka z chwili wyjścia z gry. Klawisz Z zapisuje
    do autozapisu, też z miniaturą. Zapis, którego nie da się wczytać, wraca do menu z komunikatem.
  - Gospodarz: pliki gracza umieją podać spis plików i usunąć plik (`IPlikiGracza.Lista`, `Usun`), a płótno — zapisać
    się jako JPEG (`IFabrykaPlocien.Jpeg`).
  - Testy `ZapisyTesty`: podpis, data, miniatura, wczytanie wybranego zapisu, usuwanie; menu w czasie gry
    i bez gry, zapis z ekranu zapisów z wpisanym podpisem, „Kontynuuj” po uruchomieniu.
- **Atlas w wyglądzie gry** — prośba użytkownika: „zajmij się atlasem, zmodernizuj go pod wygląd aktualnego UI”. Ma
  czarne tło jak menu i ustawienia, tytuł z ozdobnikami, działy i otwartą księgę z pergaminu, tę samą co księga ludu.
  Po lewej jest spis tablic, po prawej tablica z ryciną w złotej ramce. Treść opisuje tylko obecną grę. Nowe ryciny
  (`Atlas/RycinyAtlasu3.cs`, `Rysunek/AtrapyRycin.cs`) pokazują lud z arkuszy duszków, pieczęć, ołtarz i Cerbera.
  Identyfikatory tablic się nie zmieniły, więc odkrycia graczy zostają.
- **Bez Alphy 1 i pozostałości po pierwszych wersjach** — prośba użytkownika: „usuń KAZDA pozostałość i relikwie po
  pierwszych wersjach gry (przed dantes inferno rycerzami mnichami itp) zostaw narazie samouczek”, i dalej: „Też ukryty
  kod Alphy 1”.
  - Commit `9d5d310`: z kodu zniknął tryb Alphy 1, „Krąg jak w TS”, wyłączniki mechanik i oprawy, testy porównujące
    z grą TS i ich wzorce.
  - Teraz: runy skali głębokości i znaki na ramie, powieka płyty, relikwiarz, rysunek katedry, kartusze, zwoje i rama
    ryciny, stary generator góry, skorupa nad rdzeniem i serce rdzenia. Wyłączniki świata warstwami, pomnika i mroku
    są wpisane na stałe.
  - Ekran ładowania wygląda jak menu (logo, cienka kreska postępu, nazwa etapu) zamiast przekroju góry z rdzeniem.
    Wyrok po partii, osiągnięcia i kronika mówią o mnichach, grabarzach, pieczęci i Cerberze.
  - Nazwy ról w oknach i alarmach to mnisi i grabarze, a lud to „Potępieni”.
  - Klawisz 1 („nakarm”) działa tylko w samouczku. Klawisze 2 i 3 (modlitwa i cud mnicha) zostały.
  - Samouczek i szkic konwoju zostały bez zmian.
  - Symulacja liczy bit w bit to samo: odcisk pięciu pełnych partii bota jest identyczny. Zmieniła się tylko nazwa ludu
    w zapisie końca partii („uwolnienie:Potępieni”).

## Dante's Inferno beta 2.0 z kopaniem ziemi — na `main` — 10.12
Prośba użytkownika: „Dodaj ten system kopania do main do najnowszej wersji beta 2”. Gałąź kopania
(`claude/busy-davinci-fe4ngs`) scalona z beta 2.0; opis: `dantes-inferno-cs/README.md`, „Kopanie ziemi”.
- **Pochodnia zamiast latarni:** w beta 2.0 każdy nosi pochodnię, więc grabarz osadza ją w żelaznym uchwycie na ścianie
  (drzewce odchylone od ściany, smolna głowica, płomień jak u postaci; zostawiona dopala się — płomień maleje, kopeć na
  ścianie) zamiast latarni na haku (`Rysunek/Swiat/RysKopanie.cs`). Światło pochodni na ścianie w trybie „tylko
  pochodnie” — tym samym promieniem i migotaniem co pochodnie postaci (mrok, światło oprawy, rycina, oświetlenie ludzi).
  Arkusze grabarzy wypieczone na nowo z kodem beta 2.0 (pochodnia w zwykłych ruchach, warianty „-kosz” bez niej).
- **Jedzenie:** czas drogi do jedzenia z dna szybu liczy `CzasDoJedzenia` z beta 2.0 (ze wspinaczką) — poprawka
  `podrozDoWiadra` z gałęzi kopania odpadła.
- **Balans:** z liczbami z gałęzi kopania partia trwała za długo na skończone zapasy w krypcie (bot, styl rozsądny,
  ziarna 1–20: droga wiernych średnio 15,3 min zamiast 8,3, wygrane 18 z 20 — głód przy pomniku, partie bez końca).
  Teraz kilof 4 × (było 2,4), łopata 6 miar na rzut (było 4), szykowanie narzędzi 1 s (było 1,5 s), kosz i pełny
  przodek 48 miar (było 16), dół 24 miary na kafel (było 8). Bot na ziarnach 1–20 (w nawiasie beta 2.0 bez kopania):
  rozsądny — droga średnio 8,6 min (8,3), 19 z 20 (20; przegraną na ziarnie 2 zrobiła dłoń z otchłani, zabierając obu
  pobożnych); budowniczy — 8,8 (8,4), 19 z 20; speedrun — 8,9 (8,3), 19 z 20. Na nieużytych przy strojeniu ziarnach
  21–40 (rozsądny): droga 8,8 (7,8), partia 19,0 min (17,6), 19 z 20 — jak beta 2.0 bez kopania.
- **Bot:** miejsce na dół na urobek wybiera spośród 40 najlepszych zamiast 8 (na ziarnie 6 wszystkie 8 leżały w jaskiniach
  bez dojścia — dół nie powstawał, grabarze czekali i umierali z głodu); kopiący dół nie zajmuje miejsca przy drodze;
  ostatni robotnik kopie drogę sam (przy kopaniu ziemi — bez niego bot gra jak w beta 2.0).
- **Zapis w Kręgu ze zmianami** (`Symulacja/Zapis.cs`, `Sim.przeliczPoWczytaniu`): wczytana partia rozjeżdżała się z tą,
  z której zapisano, już w pierwszym tiku — także w samej beta 2.0 (test `ZapasyTesty.ZapisIWczytanieZTrupami`
  przechodził tam przypadkiem, a po scaleniu już nie). Zapis nie miał dróg postaci (wyznaczone na nowo bywały inne)
  ani planu drogi wiernych (do najbliższego odświeżenia bot brał drogę za gotową i słał grabarza do dźwigni bramy),
  a dominacja z census() była po wczytaniu zerowa (inny dochód wiary z modlitw). Teraz zapis w Kręgu ze zmianami
  ma drogi i plan, a dominacja i pojemności liczą się przy wczytaniu — wczytana partia idzie dalej tik w tik tak samo
  (sprawdzone na 1200 tikach po 8 minutach gry). Zapis bez zmian Kręgu (zgodny z TS) bez zmian.
- **Testy:** dwa testy z beta 2.0 sprawdzają dokładny przebieg partii bota na wybranych ziarnach, a kopanie zmienia
  tempo partii, więc ziarna wybrano na nowo tak samo jak wtedy (pierwsze, na których zachodzi to, co test opisuje):
  `ZapasyTesty.GrabarzeZnosząTrupyACerberMozePozrec` — rozsądny 1, budowniczy 5, speedrun 1 zamiast 5, 2, 6 (test
  wymaga dokładnie jednego pożartego; na dawnych Cerber pożerał dwóch albo nikogo); `ObledTesty.BalansNiepokoj…` —
  budowniczy 1 i speedrun 1 zamiast 2 i 2 (na dawnych partia kończy się po ok. 16 min, a najbardziej niespokojny ma
  27–29%, tuż pod progiem niepokoju 30%). Rozsądny 4 przechodzi bez zmian.
- Strona główna i README: kopanie ziemi wśród nowości beta 2.0.

## Dante's Inferno w C#: kopanie ziemi — skała kawałkami, urobek, dół na urobek, latarnia na ścianie — 10.12
Prośba użytkownika: „Zajmij się systemem kopania, usuń system bloków — ma to być rzeczywisty system kamieni i ziemi,
który się wykopuje kawałek po kawałku, ale nie w takich kostkach jak teraz, dodatkowo dodaj cały system animacji
kopania […] pochodnię stawia na ścianie, a nie pod sobą […] gracz sam będzie musiał zbudować dół, do którego będzie się
wywoziło ziemię”. Działa przy zmianach Kręgu (wyłącznik `--kopanie wyl`); szczegóły w
`dantes-inferno-cs/README.md`, „Kopanie ziemi”.
- **Rycina:** kuty kafel nie jaśnieje kwadratem i nie pęka siatką — odpadają z niego bryły (skała kanciasta, ziemia
  krucha) od strony korytarza, z konturem świeżej ściany (`Rysunek/Swiat/Odlamki.cs`, `Engraver.cs`); bez dawnych rys
  (`Kucie.cs`) i jasnego kwadratu świeżego kafla (`SchodyRysunek.cs`).
- **Symulacja** (`Symulacja/KopanieZiemi.cs`): urobek w kupkach przy przodku; grabarz przygotowuje narzędzia, wiesza
  latarnię na ścianie (i przenosi ją, gdy światło do niego nie sięga), ładuje urobek łopatą do kosza, wynosi do dołu
  i wysypuje. Dół na urobek — nowe pomieszczenie „dol” (wał, liny, zasypywanie od dna, pełny znika); bez dołu grabarze
  czekają, a kronika przypomina. Dwóch przy jednym przodku dzieli się pracą (jeden kuje, drugi nosi). Bot wyznacza dół
  sam (a głodny grabarz nie porzuca dołu). Kilof: kucie 2,4 × szybciej; partia bota trwa ok. 15–17 min (dawniej
  13–14,5).
- **Rysunek:** kupki, doły, latarnie na hakach (światło w mroku, rycinie i mapie świateł), strumień ziemi z kosza
  (`Rysunek/Swiat/RysKopanie.cs`); grabarz z latarnią na ścianie nie świeci sam.
- **Animacje grabarza** (`Rysunek/Ludzie/AnimacjeKopania.cs`, kosz w `PostacRysunek.cs`): przygotowuje, wiesza
  i zdejmuje latarnię, ładuje łopatą, wysypuje kosz, a chód, wspinaczka i kucie z koszem na plecach — nowe strony
  arkuszy w `dane/grafika/duszki-ludzie` (stare klatki bez zmian).
- **Menu „Budowa”:** szablon „dół na urobek” z ikoną (siedem szablonów w czterech kolumnach), klawisz B, tablica
  atlasu „Urobek i dół”.
- **Grunt pod nogami** (uwaga użytkownika: „ziemia lata w powietrzu […] robotnicy lewitują”): kupki urobku leżą
  tylko na litym gruncie — z drabiny, liny i stopni szybu spadają na dno; grabarz pracuje tylko stojąc na gruncie
  (`KopanieZiemi.stanowisko`), a wiszący na drabinie surowego szybu albo linie najpierw po niej schodzi; kładka nad
  skrajną kolumną dołu (z niej wysypuje się urobek do komory w ścianie szybu); plan dołu nie do kucia z gruntu bot
  skreśla. Droga wiernych powstaje przez to średnio ok. pół minuty później.
- **Droga do wiadra po drabinie:** czas na drogę do jedzenia liczy w górę tempo wspinaczki (`podrozDoWiadra`) — grabarz
  z dna głębokiego szybu nie odpuszcza już wiadra tuż przed nim i nie umiera z głodu w drodze na dno. Bot wygrywa
  wszystkie partie na ziarnach 1–20 (przed tymi zmianami 19 z 20).
- Testy: `DuszkiTesty` — nowe animacje grabarza w arkuszach; podgląd i film z kopania
  `testy/Trzewia.Testy/PodgladKopania.cs` (z `TRZEWIA_PODGLAD=1`).

## Dante's Inferno beta 2.0 (C#) — na `main` — 10.12
Prośba użytkownika: „Wbij wszystko na main jako beta 2”.
- Cała praca z gałęzi `claude/serene-hawking-8vvvqu` (od 8.12) jest na `main`: ciemność i pochodnie, bez minimapy,
  modlitwa o cud, napisy końcowe z nowymi sekcjami i film poglądowy napisów.
- Numer wersji: w rogu menu i na planszy tytułowej filmu „Dante's Inferno · beta 2.0” (było „beta 1.0”, jak
  w przeglądarce). Test nastaw porównuje z wersją z przeglądarki wszystko poza tym numerem.
- Strona główna i [`dantes-inferno-cs/README.md`](dantes-inferno-cs/README.md): Dante's Inferno w C# to beta 2.0, z listą
  nowości. Opis nie mówi już o leczeniu obłędu przy ołtarzu (usunięte 7.12) ani o płaskiej księdze (jest pergamin).
- Paczki na Windowsa i Linuksa buduje automat po wejściu na `main` (wydanie `dantes-inferno-cs`, te same linki co dotąd).

## Dante's Inferno w C#: napisy końcowe, nowe sekcje — 10.12
Prośba użytkownika: „Dodaj sekcje te z twoich wcześniejszych propozycji. Programowani Patryk Brych. Testerzy Patryk Brych
Martyna Sadło Oliwia Latko Anastazja Shutko. Efekty dźwiękowe Patryk Brych. Podziękowania narazie zostawiamy puste ale
będą później. I punktt których tu nie wymienilem ale dałeś jako propozycje też dodaj”.
Opis: [`dantes-inferno-cs/docs/napisy-koncowe.md`](dantes-inferno-cs/docs/napisy-koncowe.md#treść).
- **Nowe działy:** Programowanie (Patryk Brych), Efekty dźwiękowe (Patryk Brych), Testerzy (Patryk Brych, Martyna
  Sadło, Oliwia Latko, Anastazja Shutko), Podziękowania (na razie sam nagłówek).
- **Dawne propozycje:**
  - na początku logo Dollum z menu i „przedstawia”;
  - pod tytułem dopisek „na motywach „Boskiej komedii” Dantego Alighieri”;
  - podpis Brycha z menu pod „Inicjatorem”;
  - Narzędzia (.NET, SkiaSharp, HarfBuzz, SDL3, ANGLE, NLayer) i Kroje pisma (EB Garamond, Cormorant Garamond,
    Almendra, Liberation Sans);
  - przed „Koniec” ostatni wers „Piekła”: „E quindi uscimmo a riveder le stelle.” z polskim przekładem.
- Napisy trwają teraz ok. 57 s (było ok. 34 s).
- Film poglądowy całych napisów z muzyką z gry (1080p, 57,6 s), na prośbę użytkownika dołączony do repozytorium:
  [`dantes-inferno-cs/docs/filmy/napisy-koncowe-podglad.mp4`](dantes-inferno-cs/docs/filmy/napisy-koncowe-podglad.mp4).
- Test: kolejność działów, osoby w nowych sekcjach, puste Podziękowania, obrazki z menu w danych, logo Dollum na ekranie.

## Dante's Inferno w C#: napisy końcowe, Muzyka bez białego pasa — 10.12
Uwaga użytkownika: „Te białe tło dla pillowbleach jest strasznie brzydkie wygląda jakby było zrobione przez przypadek jak
błąd, mają być małe akcenty białe np jakieś kółko plama albo coś a nie cały prostokąt na cała szerokość”.
Opis: [`dantes-inferno-cs/docs/napisy-koncowe.md`](dantes-inferno-cs/docs/napisy-koncowe.md#sekcja-muzyki).
- **Biały pas przez cały ekran usunięty.** Sekcja Muzyka jest na czarnym tle, jak reszta napisów.
- **Biel tylko jako akcent — plama wybielacza** (jak w nazwie zespołu):
  - nieregularna, z miękkim brzegiem i dwoma bryzgami kropel;
  - w niej logo Pillow Bleach na czarno, pod nią nazwa zespołu białymi wersalikami;
  - po prawej „MUZYKA” i trzy duże białe nazwiska.
- **Wyróżnienie zostało:** przewijanie dalej zwalnia przy tej sekcji. Plama jest przy środku ekranu przez 5,3 s, a przy
  stałej prędkości byłaby 2,7 s. Całe napisy trwają ok. 34 s.
- Test: w żadnej klatce nie ma białego pasa (brzegi ekranu zawsze czarne, żaden wiersz nie jest w połowie biały); gdy
  plama jest na ekranie, biel zajmuje 1–8% obrazu, plama ma 20–45% wysokości ekranu, a w niej są czarne kreski logo.
- Naprawiony test zależny od kolejności. `OprawaTesty.NapisPoF9` wczytywał kroje bez folderu danych, a kroje wczytują się
  raz na cały przebieg. Gdy xunit puścił go pierwszego, Liberation Sans nie wczytywał się już wcale i test napisów
  padał (3 przebiegi na 6). Teraz ten test najpierw ustawia folder `dane`.

## Dante's Inferno w C#: napisy końcowe — 10.12
Prośba użytkownika: „napisy końcowe mają być czarne i z z czcionka Arial pogrubioną. Inicjator - Patryk Brych. Muzyka:
Bartosz Gąsior, Milan Wieczorek, Paweł Gierczyński. Podłożenie głosu: Mnich - Paweł Gierczyński, Rycerz - Milan
Wieczorek. Grafika: Robert Sadło, Oliwia Latko, Robert Tomala. Obliczenia i balans: Patryk Brych, Martyna Sadło. (…)
Sekcja muzyka ma mieć kolor czarni biały i daj tam gdzieś lgoo tego pillow Bleach, mają być mocno wyróżnieni”.
Opis: [`dantes-inferno-cs/docs/napisy-koncowe.md`](dantes-inferno-cs/docs/napisy-koncowe.md).
- **Treść od użytkownika** zamiast działów „[do uzupełnienia]”:
  - Inicjator, Muzyka, Podłożenie głosu (rola po lewej, osoba po prawej), Grafika, Obliczenia i balans;
  - na początku „TRZEWIA” i „Dante's Inferno”, a na końcu „Koniec”.
- **Wygląd:**
  - czarne tło (bez czerwonej łuny);
  - wszystkie napisy Arialem pogrubionym;
  - nazwiska białe, nagłówki szare, wersalikami i rozstrzelone.
- **Arial:**
  - na Windowsie i macOS jest z systemu;
  - tam, gdzie go nie ma (Linux), gra używa Liberation Sans Bold: ten sam układ i miary, licencja SIL OFL 1.1, plik
    i licencja w `dane/czcionki`;
  - samego Ariala nie wolno dołączać do gry.
- **Muzyka — czarno-biała plansza:**
  - biały pas przez całą szerokość ekranu;
  - po lewej logo Pillow Bleach na czarno (ten sam plik co w menu) z nazwą zespołu, po prawej „MUZYKA” i trzy nazwiska,
    większe niż w reszcie napisów;
  - przewijanie zwalnia, gdy plansza mija środek ekranu, więc stoi tam 8 s zamiast 5,4 s;
  - całe napisy trwają ok. 34 s.
- Test: krój o miarach Ariala, czarne tło, plansza z czarnym logo, zwolnienie, przejście do kroniki.

## Dante's Inferno w C#: ciemność, pochodnie, bez minimapy, modlitwa o cud — 8.12
Prośba użytkownika: „Niech każda postać ma pochodnie, która daje mała ilość światła. Usuń minimapę kompletnie zrobimy ja
w przyszłości od nowa. Światła na mapie nie ma w ogóle oprócz tarasu i startowego pomiessczenia do którego światło trafia
z góry przez dziurę, pobożni mogą przy ołtarzu modlić o cuda, cudów dodamy dużo później. A to czy zostanie pobożny
wysłuchany będzie zależeć od poziomu szczęścia którym też zajmiemy się później bo będzie skomplikowany i nie będzie się
dało go podejrzeć, będzie go widzieć tylko gra”. Opis i liczby: [`dantes-inferno-cs/docs/ciemnosc-i-cuda.md`](dantes-inferno-cs/docs/ciemnosc-i-cuda.md).
- **Minimapa usunięta.** Płyta świata zajmuje całą prawą kolumnę. Strzałka do celu poza kadrem i znacznik ludu zostały
  (`Interfejs/Znaczniki.cs`).
- **Ciemność** (`Rysunek/Swiat/Ciemnosc.cs`; nastawy z Alphy 1 bez zmian). Światło jest tylko na tarasie (z miękkim
  przejściem w mrok) i w krypcie startowej: dzień z szybu nad ołtarzem, snop z szybu kosza, świece ołtarza.
  - Mrok kryje mocniej: 0,93 (było 0,58), w pauzie 0,75.
  - Zgasły:
    - siedziba, obozy, spiżarnie, wiadra i rdzeń;
    - ogień lochu (świece, pochodnie przedproża, kosze, latarnia przy dźwigni);
    - świecące kafle ryciny.
  - Kuźnia, tygiel i świeca sypialni palą się tylko przy pracy.
  - Zostały rzeczy krótkie albo groźne: błyski Cudu, iskry kruszcu, magma, znak w skale, pieczęć i Cerber.
- **Pochodnie:**
  - każda postać ma mały krąg światła (3,3 kafla; grabarz miał dotąd 7,6), który migocze;
  - sąsiad z pochodnią rozjaśnia postać obok;
  - pochodnię rysuje model póz: w dłoni, wbita w ziemię przy pracy i modlitwie albo za pasem w walce i na linie;
  - 24 arkusze ludzi wypieczone na nowo, a dawna latarnia grabarza zmieniła się w pochodnię.
- **Modlitwa o cud** (`Symulacja/Cuda.cs`):
  - nowy rytuał ołtarza, za darmo, trwa 20 s;
  - na koniec gra losuje z ukrytego **szczęścia** (`Symulacja/Szczescie.cs`, `internal`: interfejs go nie widzi; poziom
    0..1, na start 0,35), czy niebo wysłuchało;
  - lista cudów jest pusta, więc na razie zawsze: „Niebo milczy” (tak samo dla wysłuchanego i niewysłuchanego);
  - boty się nie modlą, więc ich partie się nie zmieniły.
- Testy (`CudaTesty`): koszt i czas, „Niebo milczy”, przerwanie bez zwrotu, wysłuchanie zależne od szczęścia, szczęście
  ukryte i w zapisie, boty się nie modlą.
- Testy ryciny: w ciemności świecą tylko pochodnie; porównanie z wzorcem TS idzie z dawnymi światłami (wyłącznik
  `Ciemnosc.TylkoPochodnie`). Pełny zestaw: 307 testów, wszystkie przechodzą.

## Dante's Inferno w C#: balans obłędu — niższe progi — 7.12
Prośba użytkownika: „Dobrze więc popraw balans”, po tym, jak przy przyrostach ×0,35 i dawnych progach nikt w zwykłej
partii nie dochodził nawet do niepokoju. Opis i liczby: [`dantes-inferno-cs/docs/obled.md`](dantes-inferno-cs/docs/obled.md).
- **Progi 0,1 / 0,25 / 0,45** (było 0,3 / 0,6 / 0,95). Przyrosty zostają ×0,35, leczenia dalej nie ma.
  - Niepokój przychodzi pod koniec zwykłej partii (najgorszy z ludu ok. 15.–18. minuty).
  - Obłąkanie i napady pojawiają się dopiero w długiej grze (ok. 35.–40. minuty przy racji 1).
  - Pełny obłęd przychodzi po ok. godzinie.
  - Głodowe racje i jedzenie na surowo przyspieszają obłęd, obfite go spowalniają.
- **Skala gracza** (`Obled.Skala`): okno postaci, dymek i mózg w księdze oraz panel dewelopera pokazują stopień na
  dawnej skali (niepokój od 30%, obłąkanie od 60%, pełny obłęd od 95%), więc mózg psuje się w tych samych miejscach.
  „Obłęd +30%” w panelu też liczy na tej skali.
- **Stare zapisy** (liczone na dawnych progach) przeliczają się raz po wczytaniu. Każdy ma ten sam stopień i procent, więc
  obłąkany nie wpada nagle w pełny obłęd.
- **Boty:** racja 1 — 24/24 wygrane, w 13 partiach pod koniec ktoś niespokojny, bez obłąkanych i napadów. Racja 0,25 —
  obłąkani tylko w partiach trwających 45 minut (koło 42. minuty), bez zgonów z obłędu.
- Testy: progi na skali gracza, przeliczenie starego zapisu, balans na 3 partiach botów.

## Dante's Inferno w C#: obłęd o 65% słabszy i bez leczenia — 7.12
Prośba użytkownika: „Zmniejsz jeszcze o 65% otrzymywane obrażenia psychiczne i usuń leczenie ich”.
Opis i liczby: [`dantes-inferno-cs/docs/obled.md`](dantes-inferno-cs/docs/obled.md).
- **Każdy przyrost obłędu ×0,35** (`Obled.SLABIEJ`):
  - minuta w trzewiach +0,00175 (było 0,005);
  - porcja mięsa +0,0028 (było 0,008);
  - kęs trupa na surowo +0,00525 (było 0,015);
  - połknięty przez Cerbera +0,00875 dla każdego (było 0,025).

  Mnożnik racji działa dalej, a progi i napady się nie zmieniły.
- **Obłędu nie da się uleczyć:**
  - rytuał ukojenia przy ołtarzu zniknął: nie ma go w oknie ołtarza, w rysunku ani u botów;
  - ołtarz odpowiada „obłędu nie da się uleczyć”, a ten sam dopisek mają stan postaci i dymek mózgu w księdze;
  - ukojenie trwające w zapisie sprzed zmiany przerywa się po wczytaniu, a krew i wiara wracają.
- **Boty** (24 partie: 8 ziaren × 3 style) wygrywają wszystkie. Pod koniec partii najgorszy obłęd to 0,07–0,13, więc nikt
  nie dochodzi do progu „niespokojny” (0,3).
- Testy: przyrosty ×0,35, ołtarz odmawia ukojenia i nic nie pobiera, obłęd pod botem nie spada, ukojenie ze starego
  zapisu przerywa się ze zwrotem.

## Dante's Inferno w C#: księga z nadpalonego pergaminu — 7.12
Prośba użytkownika: „Ulepsz wygląd książki. Ma wyglądać realistycznie, na poniszczoną, lekko zwęgloną, z pergaminu.
Jak najbardziej ma oddawać mroczny kontekst tej gry”. Opis: [`dantes-inferno-cs/docs/racje.md`](dantes-inferno-cs/docs/racje.md)
(„Księga z nadpalonego pergaminu”).
- **Otwarta księga leżąca na stole** (`Rysunek/Interfejs/KsiegaPergamin.cs`, nowy). Poprawka po uwadze użytkownika:
  „wygląda jakby była położona na jakiejś płycie i ma wgłębienia przy postaciach. Absolutnie nie wygląda to
  realistycznie”. Zamiast szerokiej ramki z okuciami i ściegiem spod kart wystają tylko brzegi desek w ciemnej,
  przetartej skórze. Widać grubość bloku kart (cienkie, nadpalone warstwy), a karty wyginają się w rynnę grzbietu
  (opadający górny brzeg, głęboki cień i jaśniejszy grzbiet fali). Przy grzbiecie są kapitałki, a pod księgą miękki cień.
- **Karty z pergaminu:** plamy, włókna, rdzawe kropki, pofalowanie, zaciek, zagięcie, brud od palców, zeskrobane
  pismo, zaschnięta krew na marginesie (krople, zaciek z górnego brzegu, odcisk palca). Brzegi poszarpane i nadpalone, z brązowym osmaleniem, czarną
  obwódką, sadzą i pęknięciami; przy grzbiecie prosto, z cieniem.
- **Pismo atramentem**, nagłówki czerwienią rubryk, ciemne barwy liczb. Postacie ról narysowane wprost na pergaminie,
  bez ciemnych pól (cień pod stopami, cienka podwójna ramka atramentem; zaznaczona rola — złocona). Odznaki ról
  z czerwonego wosku, plakietka racji obwiedziona atramentem. Zagięty róg to odwrotna strona pergaminu.
- **Przewracana kartka** ma te same nadpalone brzegi przez cały obrót (z tyłu jest lewą kartą nowej strony).
- **Okruchy kruszców** i loty zasobów na nowej stronie wpadają pod zagięty róg, a nie na pustą kartę.

## Dante's Inferno w C#: racje (0,25–2) i mózg w księdze — 7.12
Prośba użytkownika: „Teraz dodaj system racji, daj go gdzieś w księdze, racje od najmniejszych do największych 0,25 0,50
1 (normalne) 1,25 1,50, 2. Oraz dodaj do księgi też jakiś rysunek, najlepiej mózg, który będzie się stawał coraz bardziej
zepsuty, im gorszy jest stan psychiczny”.
Opis i liczby: [`dantes-inferno-cs/docs/racje.md`](dantes-inferno-cs/docs/racje.md).
- **Racje** (`Symulacja/Racje.cs`, nowy): ile porcji idzie na kęs.
  - Kęs racji r syci jak √r zwykłej porcji, więc jedzenia schodzi √r tyle (0,25 to połowa, 2 to ×1,41).
  - Skutki: siła, szybkość, kopanie i modlitwa od −20% do +10%; leczenie od ×0,3 do ×1,7; każdy przyrost obłędu od
    ×2,5 do ×0,5.
  - Przy racji mniejszej od 1 nikt się nie obżera. Racja 1 działa liczbowo jak dawniej.
  - Racje działają tylko w Kręgu ze zmianami z zapasami. Stan zapisuje się w `StanLudu.racja`, a każda zmiana trafia
    do kroniki.
- **W księdze**:
  - Plakietka „racja 1” przy liczbie jedzenia, z dymkiem ze skutkami. Dotknięcie otwiera **okno racji**
    (`Rysunek/Interfejs/OknoRacji.cs`): sześć wierszy, a w każdym liczba, nazwa, skutki i miska z kawałkami.
    Dotknięcie wiersza ustawia rację; Esc albo dotknięcie poza oknem zamyka okno.
  - **Nowa strona księgi** z animacją. Poprawka po uwadze użytkownika: „Mózg nie ma być w karcie potępionych…
    dodaj możliwość otwarcia nowej strony w tej księdze i dodaj animacje tego, i tam daj ten mózg — to ma być mała
    ikonka i bez napisów”.
    - Zagięty róg na dole prawej karty (na nowej stronie — lewej) przewraca kartkę. Kartka obraca się wokół
      grzbietu przez 620 ms, z cieniem i dźwiękiem kartki.
    - Na nowej stronie jest mały mózg ludu (`Rysunek/Interfejs/Mozg.cs`, nowy), bez ramki i bez napisów. Rysuje
      średnią obłędu ludu z najgorszym i psuje się od różowego do gnijącego z robakami. Dymek pod wskaźnikiem
      pokazuje, kto najgorzej, ilu jest obłąkanych i co robi racja.
    - Na karcie „Twoi potępieni” zostały trzy ramki ról, jak dawniej.
- Boty (rozsadny i speedrun, ziarna 1–4, po 8 partii na rację):
  - 0,25: 7/8 wygranych (raz śmierć z głodu przy pełnej krypcie), pierwsza wyprawa po 7–10 min, obłęd śr. 0,12–0,25;
  - 1: 8/8, wyprawa po 3,6–4,1 min, obłęd 0,08–0,11;
  - 2: 8/8, wyprawa po 2,2–2,5 min, w 6 partiach puste zapasy, obłęd 0,06–0,08.
- Testy: `RacjeTesty` (7), `KsiegaTesty` z racją, przewracaniem kartki i nową stroną.

## Dante's Inferno w C#: mięso i rzeźnia, kółko „zdobądź mięso”, małe zapasy w worach, groźniejsze wyprawy — 6.12
Prośba użytkownika: „daj możliwość zrobienia małych zapasów, niech każda jednostka ma mieć opcję zrobienia małych
zapasów, będzie wtedy okno wyboru wg procentów (5% 15% 20% 30% 40%)… co do brania ludzi z góry na pożywienie — to ma być
pełna animacja tego, jak bierze się go na dół, kładzie na ziemi i przyrządza. Obłęd ma następować dużo wolniej…
w workach ma się pojawiać mięso, które syci bardziej. Branie ludzi ma być bardziej niebezpieczne… daj też komendę (jako
kółko na dole na lewo od książki), która nakazuje zdobyć mięso. I jeden człowiek ma dawać 16 pożywienia”, potem: „gdy
nie ma już jabłek, ikonka jedzenia w księdze też ma się zmienić na mięso”.
Opis i liczby: [`dantes-inferno-cs/docs/zapasy-i-trupy.md`](dantes-inferno-cs/docs/zapasy-i-trupy.md) (ostatni rozdział).
- **Rzeźnia** (`Symulacja/Mieso.cs`, nowy): grabarz znosi trupa po linie, kładzie go na ziemi w krypcie (płynna
  animacja z ramienia na ziemię), klęczy i ćwiartuje (15 s, krew, trup ubywa, rośnie kupka mięsa), niesie mięso do
  worka i wkłada. Z człowieka 16 porcji mięsa; porcja syci 1,6 × bardziej niż jabłko. Jabłek nie przybywa — w workach
  jest mięso (na rysunku czerwone kawałki). Z pojemnika je się najpierw jabłka, potem mięso. Trup w rzeźni można gryźć
  na surowo; głodny rzeźnik nie porzuca trupa.
- **Kółko „zdobądź mięso”** na lewo od księgi: zleca wyprawę po trupa (do 3 naraz, liczba w znaczku, pierścień w czasie
  wyprawy); prawy przycisk albo Shift — odwołuje.
- **Ikona jedzenia w księdze**: jabłko, a gdy jabłek nie ma — mięso.
- **Groźniejsze wyprawy**: zarzucenie trupa 2,5 s zamiast 0,75 s i słychać je o 12 kafli dalej, z trupem 0,5 × chodu
  (było 0,65), Cerber biega 0,084 (było 0,074 — szybciej niż niosący trupa), widzi z 24 kafli (20), goni do 38 (32)
  i dłużej. Po trupy idą wcześniej — poniżej 6 porcji na głowę (było 4).
- **Obłęd wolniej**: minuta 0,005 (było 0,014), porcja mięsa 0,008 (0,024), kęs na surowo 0,015 (0,04), połknięty
  0,025 (0,05).
- **Małe zapasy** (`Symulacja/Tobolki.cs`, okno `Rysunek/Interfejs/OknoZapasu.cs`): w oknie postaci „Zrób mały zapas” —
  okno 5/15/20/30/40% jedzenia z worów i wiader (porcje, ilu poniesie). Jeden niesie 10 porcji; przy większym zapasie
  bierze do pomocy innych, idą za nim. Niosący je z wora (nie wraca do krypty) i karmi głodnych obok. „Upuść wór” kładzie
  mały zapas na ziemi gdziekolwiek (je z niego każdy), „Weź wór” podnosi go znowu. Wór zmarłego zostaje na ziemi.
- Boty (24 partie, ziarna 1–8 × 3 style): **24/24 wygranych**, z głodu 0, pożartych 11, trupów zniesionych 8–14 na partię.
- **Poprawki**: wór (i mięso z rzeźni) zmarłego nie przepada, gdy ten zginie w tiku, w którym martwi znikają z listy
  (`Tobolki.zostaw` z `Sim.step`); idąc „po gruzie” zasypanej drogi wiernych lud nie celuje już w pojedynczy dołek
  wśród gruzu (`Stworzenia6.poGruzie`) — rycerz w walce z Cerberem stał nad takim dołkiem i kręcił się w miejscu
  przez ponad dwie minuty (ziarno 11: 82 obroty na minutę, po poprawce 4).
- Testy: `MiesoTesty` (nowe, 11); nowe ziarna w `ZapasyTesty.GrabarzeZnosząTrupyACerberMozePozrec` (rozsądny 5, budowniczy 2, speedrun 6 — dokładnie jeden pożarty).

## Dante's Inferno w C#: obłęd ludu, ukojenie przy ołtarzu, nieśmiertelność i siła 4 w panelu — 6.12
Prośba użytkownika: „dodaj system obrażeń psychicznych. Im dłużej się gra, a szczególnie przez jedzenie innych ludzi,
jednostki mogą popaść w obłęd. Mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie drogie (dodaj również
w panelu deweloperskim możliwość ustawienia jednostki nieśmiertelnej i ustawienia poziomu siły na 4 od razu)”.
Opis i liczby: [`dantes-inferno-cs/docs/obled.md`](dantes-inferno-cs/docs/obled.md).
- **Obłęd** (`Symulacja/Obled.cs`, nowy): każda postać ludu ma obłęd 0…1, który sam nie mija. Rośnie z czasem
  (+0,014 na minutę), z każdą porcją trupa zjedzoną w krypcie (+0,024), z kęsem gryzionym na surowo na tarasie albo
  z pleców (+0,04) i gdy Cerber połknie kogoś z ludu (+0,05 dla wszystkich). Jabłka nic nie dają. Kto poda głodnemu
  porcje z trupa, przenosi na niego obłęd.
- **Skutki**: od 0,3 niespokojny (−8% szybkości, kopania i modlitwy), od 0,6 obłąkany (−25%, −10% siły ciosu, co 45–90 s
  napad: staje, dygocze, krzyczy, nie słucha przez 6–10 s), od 0,95 pełny obłęd (napady co 18–36 s, w napadzie −4
  życia i 8% szans, że się zabije — zgon „obłęd”). Stan w oknie postaci, nad głową spirala (szara / fioletowa /
  krwawa), wpisy w kronice.
- **Ukojenie** — nowy rytuał przy ołtarzu (`Oltarz.cs`, okno ołtarza): mnich modli się 20 s za obłąkanego; kosztuje
  **40 krwi i 25 wiary** (wracają, gdy przerwany); obłęd schodzi do zera, a mnich bierze na siebie odrobinę. W oknie
  osobne pole dla każdego z trzech najciężej obłąkanych. Na ekranie strużka światła od krzyża do leczonego i chłodna
  poświata nad nim. Bot koi tego w pełnym obłędzie od razu, obłąkanego — gdy krwi starcza z zapasem, i odkłada na to
  wiarę.
- **Panel dewelopera**: w inspektorze śledzonej postaci — „nieśmiertelny” (zamiast śmierci wstaje z pełnym życiem;
  Cerber ją wypluwa), „siła 4” (od razu 4. poziom, tyle trzeba do dźwigni), „obłęd +30%” i „obłęd 0”; w Narzędziach
  „siła 4 — cały lud” i „nieśmiertelni”. Inspektor pokazuje obłęd, siłę i nieśmiertelność.
- Boty (24 partie, 8 ziaren × 3 style): **24/24 wygranych** (bez obłędu też 24/24), 35 ukojeń, 257 napadów, 1 zgon z obłędu; obłąkani pojawiają się koło 12. minuty, pod koniec partii średni obłęd 0,4–0,65. Partie trwają średnio o ok. minutę dłużej.
- Czas do jedzenia (`CzasDoJedzenia`) wlicza w drogę napady obłąkanego (`Obled.CzasNapadow`) — obłąkany wcześniej rusza do wiadra.
- Testy: `ObledTesty` (nowe, 8). Nowe ziarna w `ZapasyTesty.GrabarzeZnosząTrupyACerberMozePozrec` (dokładnie jeden pożarty)
  i w `PrzerywnikGlowyTesty` (na ziarnie 3 rycerz po obłędzie chybia po drugim filmie). Tylko Krąg ze zmianami — bez nich
  obłędu nie ma, zapis jak dawniej.

## Dante's Inferno w C#: trudny teren tarasu, dopracowane kręgi w tle, niebo przy przybliżeniu — 6.12
Prośba użytkownika: „znacznie dopracuj wygląd planszy, poruszanie się tam ma być wyzwaniem, i dopracuj wygląd kręgów
z tyłu; dodatkowo jeśli gracz chce przybliżyć najwyższy punkt, to niebo źle się renderuje (chmury) i kręgi ten 2 i 1
też się przycinają”. Plansza = taras kręgu (powierzchnia, po której chodzą grabarze i Cerber).
- **Teren tarasu** (`Symulacja/TerenTarasu.cs`, nowy): na tarasie leżą na przemian grzęzawiska (lud idzie w nich z 0,38
  szybkości po ubitym błocie, Cerber z 0,7), rumowiska głazów (0,5 × / 0,82 ×) i pokoty ciał (0,7 × / 0,9 ×);
  między nimi 5–11 kafli ubitego błota, przy szybach równy plac. Układ zależy tylko od ziarna świata. Cerber —
  wielki — brodzi i przestępuje łatwiej niż lud, więc ucieczka przez grzęzawisko to ryzyko.
- **Wyprawy po trupy liczą teren** (`Symulacja/Zapasy.cs`): czas drogi tam i z powrotem, przewidywany ruch Cerbera
  i miejsce ludu w czasie — wszystko po prawdziwym terenie. Z głodu ryzykują więcej (odstęp od Cerbera 15 zamiast 25,
  dalej niż 55 kafli — do 90), a po trupy idą wcześniej (poniżej 4 porcji na głowę zamiast 3).
- **Rysunek terenu** (`Rysunek/Krag/TerenKregu.cs`, nowy): grzęzawisko to rozlewisko w głąb tarasu — tłusta tafla
  z odbitą łuną, daleki brzeg, opar, bąble, kręgi od deszczu, toną w nim żarłocy (głowy i ręce wynurzają się
  i znikają); kto w nie wejdzie, grzęźnie po kolana (błoto zakrywa nogi), wokół faluje. Rumowisko: łupane, mokre
  głazy oświetlone czerwonym niebem, między nimi kości i czaszki. Pokot: zwał błota i ciał w trzech warstwach, któryś
  pełznie. Przy szybach kładka z desek. Postacie, tłum i Cerber stoją na terenie (wyżej na głazach i ciałach, niżej
  w błocie); grzbiet w grzęzawiskach schodzi do poziomu (`Grzbiet.rowneW`).
- **Kręgi w tle** (`KragSwiat.rysujLej`): każdy rząd ma posadzkę półki (rząd czyta się jak taras amfiteatru);
  przy najwyższym płynie Acheron z łodzią Charona i latarnią, na brzegu tłum czeka na przewóz; w Otchłani zamek
  o siedmiu schodzących murach z basztami, wieżą, bramą i oknami, w miękkiej półkuli światła, przed nim rzeczka
  i cienie mędrców; krąg II — ciemny pas wichru, trzy trąby powietrzne z duszami krążącymi spiralą i stado ciał
  przygaszonych łuną. Wszystko przypięte do leja (jedzie z paralaksą).
- **Niebo i przycięte kręgi przy przybliżeniu na szczyt**: wygięcie misy liczone w kaflach leja (`ZAKRZYWIENIE`),
  a nie od szerokości ekranu — przy przybliżeniu rzędy I i II nie stają już dęba w strome „V” i nie uciekają za górną
  krawędź; chmury i zasłony deszczu mierzą się najwyżej do 55% ekranu (dawniej puchły z wysokością nieba), drugi pas
  chmur ma miękką górę (bez prostokątów), zasłony deszczu — miękkie brzegi.
- Boty (36 partii): 36/36 wygranych, z głodu 0, pożarci przez Cerbera 13 (w 13 partiach po jednym), partia
  13,9–19,4 min. Test `GrabarzeZnosząTrupyACerberMozePozrec`: speedrun na ziarnie 5 (na 9 nikt już nie ginie);
  nowe testy `TerenTarasuTesty`.
- Tylko Krąg ze zmianami (z zapasami) — bez zmian kręgu taras płaski, kręgi w tle jak dawniej.

## Dante's Inferno w C#: potępieni tylko na tarasie — 6.12
Prośba użytkownika: „usuń potępionych z każdego miejsca oprócz samego tarasu”.
- **Tłum potępionych** (`Rysunek/Krag/Potepieni.cs`): rysują się tylko ci z tarasu kręgu; w trzewiach (jaskinie, ruiny,
  sala, krypta, przy pieczęci na dnie) nikogo.
- **Ciała w ścianach** (`KragSwiat.rysujCialaWScianach`): bez żarłoków wciągniętych w ściany i posadzki trzewi.
- Zostają: tłum na tarasie, zabójstwa Cerbera i ich szczątki (na tarasie), trupy zniesione do krypty jako jedzenie
  (zapasy) i drobne dusze innych kręgów na półkach leja w tle.
- Czysto rysunek (symulacja bez zmian); tylko Krąg ze zmianami — bez zmian kręgu jak dawniej.

## Dante's Inferno w C#: zapasy w krypcie i trupy potępionych; wolniejszy i większy Cerber; bez konwoju — 6.12
Prośba użytkownika: „będzie domyślnie postawione w naszej krypcie parę (około 6) wiader i worków z jabłkami, będą to
zapasy, nie będą się odnawiać, nie będzie można kupić więcej jedzenia […] gdy się skończą, trzeba będzie wyjść na
powierzchnię i brać na dół potępionych, którzy nie żyją, i ich jeść. Co będzie ryzykowne, bo może nas wtedy zjeść
Cerber; dodatkowo spowolnij jego ruchy — na powierzchni jest stanowczo za szybki (oraz za mały). I usuń konwój
z jedzeniem (zapisz to roboczo)”. Notatka robocza: `dantes-inferno-cs/docs/zapasy-i-trupy.md`.
- **Zapasy** (`Symulacja/Zapasy.cs`): na start w krypcie 3 wiadra (po 13) i 3 worki (po 11) jabłek; nic się nie
  odnawia. Konwój wyłączony roboczo (kod rysunku zostaje — `Konwoj.stan`), „Nakarm” odmawia, bez pieczęci w księdze,
  bez kart wydarzeń, które za krew dają jedzenie („głód”, „wymiera”).
- **Cerber na tarasie ze stanem:** idzie 3 × wolniej, przy postoju zabija potępionego i zostawia trupa (porcje wg
  sposobu zabicia, leży 3 min); kogo z ludu zobaczy na tarasie (20 kafli), goni i połyka w całości; odpuszcza po
  20 s albo gdy ofiara zejdzie do szybu. Rysunek 1,6 × większy.
- **Wyprawy po trupy** (`WyprawaPoTrupa.cs`): poniżej 3 porcji na głowę (przed walką — 9) grabarz wspina się liną
  z kozła, wybiera trupa z dala od przewidzianej drogi Cerbera, niesie go na plecach do krypty; zawraca przed Cerberem,
  goniony rzuca trupa; odcięty i głodny je z trupa w błocie.
- **Rysunek** (`Rysunek/Krag/ZapasyKrypty.cs`): wiadra i worki z jabłkami, obgryzane trupy w krypcie, lina z węzłami
  w szybie kosza, trup przerzucony przez ramię; lud na tarasie stoi na grzbiecie.
- **Teksty:** atlas („Zapasy w krypcie”, nowa tablica „Trupy potępionych”, bez „Nakarm” i „Przeciętej liny”),
  podpowiedź o głodzie.
- **Boty (36 partii):** 36 wygranych, 15–21 min, 1 śmierć z głodu, pożarci przez Cerbera w 6 partiach.
- Tylko Krąg ze zmianami i poza samouczkiem (`Zapasy.Aktywne`); bez zmian kręgu — jak w TS (testy zgodności bez zmian).
- Testy: `ZapasyTesty`; `PanelDolnyTesty` i `KsiegaTesty` bez pieczęci „Nakarm”.

## Dante's Inferno w C#: przeliczenie, kiedy iść po jedzenie; smród obżarstwa nad głową — 5.12
Prośba użytkownika: „stwórz system przeliczenia, kiedy jednostka musi iść po jedzenie, bo teraz jest to po prostu
błędne i jednostki umierają po drodze do jedzenia (oczywiście ma być w tym margines błędu)” i „popraw, żeby nie
wyglądało jak czupryna” (zielone falki obżarstwa).
- **Przyczyna śmierci w drodze:** stały próg głodu (0,6) bez względu na odległość i czas na drogę po 14 tików na kafel,
  gdy prawdziwy chód bywa ponad 2 × wolniejszy (schody, rycerz, obżarstwo, ulewa) — czas kończył się tuż przed wiadrem,
  postać odpuszczała jedzenie na 10 s i umierała z głodu.
- **Nowe `CzasDoJedzenia.cs`:** czas drogi do najbliższego jedzenia po prawdziwej drodze i tempem postaci, czas do
  głodu; rusza, gdy czas do głodu ≤ droga × 1,5 + 10 s (margines z pomiaru 1049 dróg: 99% ≤ 1,26 ×). Przerywa zajęcie
  (poza walką rycerza i niesieniem jedzenia), mnich odchodzi od wroga, pielgrzym wraca z krypty; na drogę ma tyle samo
  czasu; gdy nie zdąży — szuka drogi znów po sekundzie; odciętemu od jedzenia niosą je kurierzy.
- **Wynik (boty, 90 partii):** śmierci z głodu 43 → 3, wygrane 84 → 90, partia dłuższa o ok. 1 min.
- Tylko Krąg ze zmianami (bez zmian — jak w TS; testy zgodności bez zmian).
- **Smród obżarstwa** (`RysKrag.cs`): falki nad czubkiem głowy zamiast na niej, cieńsze, półprzezroczyste, wyłaniają
  się i gasną.
- Testy: `CzasDoJedzeniaTesty`.

## Dante's Inferno w C#: księga prosta i czytelna — bez efektów — 2.12
Prośba użytkownika (o piekielnym grymuarze niżej): „nie, książka ma być łatwa w odczycie, prosta, bez dużej ilości
specjalnych efektów, wygląda to strasznie jak AI”. `src/Trzewia.Gra/Rysunek/Interfejs/Ksiega.cs` napisana od nowa
jeszcze raz (to samo API i te same pola do kliknięcia):
- **Oprawa i karty:** gładka ciemnobrązowa oprawa z cienką ramką, dwie gładkie karty i kreska grzbietu; bez okuć,
  żaru, przypaleń, plam, kręgów, szwów i wstążek. Pod księgą delikatny cień.
- **Pismo:** proste kroje bez przechyłu, cieni i rozstrzelenia; jasne na ciemnej karcie, nazwy zasobów większe.
- **Twoi potępieni:** proste ramki z postacią roli, odznaka z liczbą w rogu, nazwa pod spodem; zaznaczona rola —
  złota ramka. Bez nisz, ognia, iskier i kropek.
- **Zasoby:** płaskie ikony z ciemnym obrysem (w stylu młotka), nazwa i liczba; cienki pasek krwi z progiem rytuału;
  „Nakarm” — płaskie czerwone kółko z „+”. Bez gniazd i poświat.
- **Dymki i medaliony** (księga, młotek, „odwołaj rozkaz”): płaskie, z cienką ramką, bez żaru i nitów; pod kursorem
  jaśniejsze, przy otwartym menu budowy złota ramka (`ZakladkaKsiegi.cs`).
- Układ kart w `Przyciski.ukladKsiegi` (ramki ról, mniejsze ikony zasobów, „Nakarm” na rogu ikony jedzenia).
- Testy: `KsiegaTesty` (arkusz stanów `testy/wyniki/ksiega-*.png`), `PanelDolnyTesty`.

## Dante's Inferno w C#: księga jako piekielny grymuar — nowy wygląd i ikony — 2.12
Prośba użytkownika: „zmień i ulepsz dużo bardziej w klimacie gry wygląd tej głównej książki i informacji na niej,
wszystko łącznie z ikonkami zmodernizuj”. `src/Trzewia.Gra/Rysunek/Interfejs/Ksiega.cs` napisana od nowa (to samo API
i te same pola do kliknięcia):
- **Oprawa i karty:** krwawo-czarna skóra z żelaznymi okuciami-szponami, żarzący się brzeg i oddychająca poświata żaru
  od dołu; karty z ciemnego welinu z tlącymi się, zwęglonymi brzegami, kroplami krwi, kręgami leja piekła i śladami
  rytu; szwy grzbietu, dwie wstążki. Rysowane raz na rozmiar (pamięć jak dawniej).
- **Twoi potępieni:** gotyckie nisze z postaciami na tle piekielnego ognia (iskry), lakowe pieczęcie z liczbą, kropki
  ludzi (zaznaczeni złoci, ranni czerwoni), kapitaliki; pusta rola — popiół i pęknięcia.
- **Zasoby:** żelazne gniazda z poświatą barwy zasobu i nowe ikony (krzyż w aureoli, kropla krwi z poziomem, udziec,
  sztabka, samorodek, dłonie napełnione oddaniem), podpisy kapitalikami, duże liczby; pasek krwi z progiem rytuału;
  „Nakarm” — lakowa pieczęć na gnieździe jedzenia. Dymki — ciemne tabliczki (nowy dymek nad oddaniem zamiast
  dopisku pod liczbą).
- Ten sam styl: zwinięta księga z walki z bossem, ikony w locie do księgi, medaliony nad księgą (żelazo i żar).
- Układ kart w `Przyciski.ukladKsiegi` (nisze, gniazda, pieczęć); `Plyta.zlozoneDlonie` dostępne dla ikony oddania.
- Testy: nowy `KsiegaTesty` (arkusz stanów w 1366×820 i 1920×1080: `testy/wyniki/ksiega-*.png`); `WarstwyCienia`
  sprawdza cień bez dawnej ikony krzyża (ten sam ciąg rysowania wprost).

## Dante's Inferno w C#: „odwołaj rozkaz” po lewej od medalionu z księgą — 2.12
Prośba użytkownika: „ikona usunięcia rozkazu ma być po lewo od książki”. Mały medalion „odwołaj rozkaz” stoi teraz
po lewej od medalionu z księgą, młotek (menu budowy) zostaje po prawej (`EkranGry.PanelDolny.cs`; test
`PanelDolnyTesty.MlotekToMenuBudowyAObokOdwolajRozkaz`).

## Dante's Inferno w C#: młotek — menu budowy, mały „odwołaj rozkaz” obok medalionu z księgą — 2.12
Prośba użytkownika (z obrazkiem młotka): „daj tę ikonę obok tej ikony książki i ma to być menu budowy, i usuń ten
przycisk buduj. I dodaj jeszcze obok ikonkę małą z odwołaniem rozkazu i usuń ten przycisk też po prawej — odwołaj rozkaz”.
- **Medalion z młotkiem** tuż obok medalionu z księgą (`ZakladkaKsiegi.rysujMlotek`; obrazek użytkownika w
  `dane/grafika/ikony/mlotek.png`): klik otwiera i zamyka menu budowy — te same kafle pomieszczeń, teraz nad młotkiem
  (`Budowa.rysujMenuNad`); przy otwartym menu medalion świeci. Klawisz B jak dawniej.
- **Mały medalion „odwołaj rozkaz”** tuż obok młotka (`ZakladkaKsiegi.rysujOdwolaj`): chorągiewka rozkazu z czerwonym
  krzyżykiem, przygaszona, gdy nikt z zaznaczonych nie ma rozkazu. Klawisz V jak dawniej.
- Płyty „Budowa” i „odwołaj rozkaz” z prawej strony księgi usunięte. Młotek i „odwołaj” chowają się w dół razem
  z księgą — po schowaniu na dole zostaje sam medalion z księgą. Medaliony są też w samouczku (krok „Budowa” mówi
  o młotku nad księgą).
- Testy: `PanelDolnyTesty.MlotekToMenuBudowyAObokOdwolajRozkaz` (zrzut `testy/wyniki/panel-menu-budowy.png`).

## Dante's Inferno w C#: płyta do dołu ekranu, bez przycisków pod płytą, bez napisów pomocniczych — 2.12
Prośby użytkownika (ze zrzutami): „przy otwartej księdze usuń te przestrzenie, budowę zostaw na razie, potem ją gdzieś
upchniemy. Usuń każdy przycisk tam za wyjątkiem budowy i odwołania rozkazu” oraz „usuń te napisy pomocowe —
»WASD/strzałki« i tak dalej”.
- **Płyta zawsze do samego dołu ekranu** (`Plyta.computePlate`); księga i „Budowa” z „odwołaj rozkaz” leżą na niej
  w pasie u dołu (`Plyta.pasDolu`), w tym samym miejscu co dawniej — pustej ściany po bokach księgi już nie ma. Okno
  postaci i pasek sterowania kończą się przed księgą (w razie potrzeby węższe), a gdy się nie mieszczą — stoją nad
  jej pasem. Chowanie medalionem już nie zmienia płyty — zjeżdżają tylko księga i „Budowa”.
- **Bez przycisków pod płytą** poza „Budową” i „odwołaj rozkaz”: znikły okrągły przycisk atlasu i rząd (wróć do swoich,
  zapiski, zapis). Klawisze: C, K, Z, L jak dawniej i nowy **T** — atlas (`Akcja.atlas`). Samouczek: krok „dotknij oka
  pod płytą” mówi teraz „naciśnij C”.
- **Bez napisów pomocniczych sterowania:** klik w postać i Q bez komunikatu „Sterujesz… WASD albo strzałki…”, pasek
  sterowania bez wiersza z klawiszami i róży kierunków, medalion bez podpisu, okno postaci ze stopką jak przed
  sterowaniem (bez „Q — steruj”; przyciski „Q · steruj” / „Q · okno postaci” zostały). Komunikaty gry zostały.
- Testy: `PanelDolnyTesty` (3: bez przycisków i pustych miejsc, okno obok księgi, atlas pod T; chowanie i wysuwanie;
  zawracanie). Opis: `dantes-inferno-cs/README.md`, „Dół ekranu”.

## Dante's Inferno w C#: schowany panel bez śladu na dole, okrągły medalion z księgą — 2.12
Prośba użytkownika (ze zrzutem z obrysowanym pasem pod płytą): „ten panel też ma być niewidoczny, a ikonka książki ma
być okrągła i rzeczywiście wyglądać jak książka. Czyli gdy panel jest zwinięty, to na dole nie widać żadnego panelu
nawet milimetra, tylko na środku, tam prawie gdzie jest teraz, ta ikonka książki”.
- Przy schowanym panelu płyta sięga do samego dołu ekranu (`Przyciski.DOL_SCHOWANEGO` = 0): jej dolna rama i pas ściany
  pod nią wychodzą poza ekran.
- Zakładka to teraz okrągły medalion z otwartą księgą (`ZakladkaKsiegi.cs`): karty z pismem i czerwonym inicjałem,
  czerwona okładka i wstążka jak w dużej księdze; leży na środku tuż nad dolną krawędzią ekranu, na płycie. Podpis
  („schowaj księgę” / „pokaż księgę”) stoi obok medalionu, nie nad nim — nad kursorem wisi komunikat gry.
- Testy: `PanelDolnyTesty` (medalion okrągły, płyta do dołu ekranu). Zrzuty: `testy/wyniki/panel-widoczny.png`,
  `panel-schowany.png`.

## Dante's Inferno w C#: chowany dolny panel — zakładka z małą książką — 2.12
Prośba użytkownika (ze zrzutem z obrysowanym na czerwono dołem ekranu): „na wysokości krańca czerwonej linii i na
szerokości środka książki dodaj ikonkę malutkiej książki, po jej kliknięciu wszystko, co jest w tym czerwonym obrębie,
ma się schować w dół ekranu i zostać tylko ta mała ikonka książki, która może znowu cały ten panel przesunąć do góry”.
- **Zakładka z małą książką** (`src/Trzewia.Gra/Rysunek/Interfejs/ZakladkaKsiegi.cs`) na dolnej krawędzi płyty, nad
  środkiem księgi; najechana mówi „schowaj księgę” / „pokaż księgę”.
- **Klik** (`src/Trzewia.Gra/Aplikacja/Screens/EkranGry.PanelDolny.cs`): księga, atlas, „Budowa”, „odwołaj rozkaz”
  i rząd przycisków zjeżdżają w dół ekranu (ok. 0,4 s), zakładka zostaje na dole, a płyta wydłuża się w wolne miejsce
  (górna krawędź widoku stoi). Drugi klik — płyta wraca, panel wjeżdża; klik w czasie jazdy zawraca ją. W czasie jazdy
  i przy schowanym panelu nic z niego się nie klika, klawisze działają jak zawsze; klik w zakładkę nie odznacza postaci.
- Pas pod płytą przy schowanym panelu: `Przyciski.PanelSchowany`, `DOL_SCHOWANEGO`, `Plyta.computePlate(…, schowany)`.
- W samouczku zakładki nie ma — panel zostaje, bo samouczek wskazuje pola księgi.
- Testy: `PanelDolnyTesty` (2 nowe; zrzuty `testy/wyniki/panel-widoczny.png`, `panel-schowany.png`). Test dymny ekranu
  gry sprząta po sobie tryb deweloperski i pauzę dewelopera — zostawione, zamrażały czas w następnym teście ekranu
  (`KragEkranyTesty`). Opis: `dantes-inferno-cs/README.md`, „Dół ekranu”.

## Dante's Inferno w C#: sterowanie postacią i jej możliwości, Q — okno postaci — 1.12
Prośba użytkownika: „po kliknięciu w jakąś postać domyślnie ma być włączony tryb kontrolowania jej i używania wtedy
każdej z perek danej postaci. Można przełączać widok okna postaci i samodzielnego kontrolowania klikając Q”. Zrobione
w najnowszej wersji, `dantes-inferno-cs/` (wersje w przeglądarce bez zmian).
- **Klik w postać = sterowanie** (`src/Trzewia.Gra/Aplikacja/Screens/EkranGry.Sterowanie.cs`): kliknięta postać jest
  od razu pod twoim sterowaniem, kamera idzie za nią. WASD albo strzałki — idzie (podłoga, stopnie, liny i schody),
  grabarz trzymany na skałę ją kuje (z ukosem w górę — schodki, w dół — pod sobą); puszczony klawisz — staje.
  Ramka, medalion roli i Shift+klik zaznaczają jak dawniej — z oknem postaci.
- **Pasek sterowania** (`src/Trzewia.Gra/Rysunek/Interfejs/PasekSterowania.cs`) zamiast okna postaci: portret, życie,
  sytość, zamiar i możliwości postaci („perki” z okna postaci) jako pola z cyframi 1–9 — klawisz albo klik je wybiera,
  najechanie mówi, co robią albo czemu teraz nie. Nad głową sterowanej postaci złota strzałka, u stóp — kierunek ruchu.
- **Q** (nowy klawisz `sterowanie` w `Rdzen/Keybinds.cs`) przełącza pasek sterowania ↔ okno postaci; w oknie przycisk
  „Q · steruj”, na pasku „Q · okno postaci”. Przy grupie Q przejmuje pierwszą zaznaczoną postać, z rytem w ręku bierze
  pierwsze narzędzie (dawne „Narzędzie I”, które było pod Q, jest teraz bez klawisza).
- Symulacja: rozkaz „idź” może iść dokładnie na wskazany kafel (`Polecenie.dokladnie`, tylko ze sterowania — inaczej
  krok o jeden kafel nie dochodził; bez dymka „na miejscu” co kilka kafli); zwykłe rozkazy i zgodność z TS bez zmian.
  Postać potwierdza głosem tylko pierwszy krok po wciśnięciu kierunku, nie każdy następny. Puszczone klawisze trafiają
  teraz do ekranu wszystkie (`App.NaKlawiszPuszczony`), nie tylko Tab.
- Samouczek: teksty o oknie postaci mówią też o pasku sterowania. Testy (243/243): `SterowanieTesty` (5 nowych),
  `Etap1Testy` — Q to teraz sterowanie, nie „Narzędzie I”; test dymny ekranu
  gry ze strzałkami, cyframi i puszczaniem klawiszy. Opis: `dantes-inferno-cs/README.md`, „Sterowanie postacią”.

## Dante's Inferno w C# bez Alphy 1 — na `main` — 30.11
Prośba użytkownika: „usuń z gry alphę 01, zostaw tylko wersję dantes inferno, i scal to od razu z najnowszymi wersjami
i tymi z menu głównego tego repozytorium”. Najnowszej wersji Dante's Inferno w C# nie było nigdzie poza `main`
(`dantes-inferno-cs/` ma już wszystko z gałęzi `oprawa/cerber`), więc zmiana idzie prosto na `main`.
- **Menu** (`dantes-inferno-cs/src/Trzewia.Gra/Aplikacja/Screens/EkranMenu.cs`): bez ostatniej pozycji, która
  przełączała grę na Alphę 1 — spis jak w Dante's Inferno beta 1.0 (Graj dalej, Nowa gra, Wczytaj grę, Samouczek,
  Atlas, Osiągnięcia, Ustawienia).
- **Start**: gra włącza Dante's Inferno zawsze (`Program.Main`, `Start.Zbuduj`), także w grze bota; ustawienia nie
  pamiętają już trybu (pole `krag` usunięte, stare `ustawienia.json` wczytują się dalej). `--wypisz-nastawy` zapisuje
  liczby Dante's Inferno, a liczby z `dane/nastawy/*.json` nakładają się na nie.
- **Narzędzia bez okna**: `--zrzuty-walki` zawsze na Cerberze (`--krag` przyjmowany, ale niczego nie zmienia),
  `--film-pelny` od menu Dante's Inferno, bez zmiany trybu.
- Alpha 1 została w kodzie tylko jako podstawa, na której stoi Dante's Inferno (testy zgodności z TS liczą ją dalej);
  gracz do niej nie dojdzie. Nowy test `KragEkranyTesty.MenuTylkoDantesInferno`. Foldery `alpha-1/` i `trzewia-cs/`
  (Alpha 1 w przeglądarce i w C#) bez zmian.
- Opisy: README folderu i wiersz na stronie głównej, notatki wydania „Dante's Inferno w C#”, pomoc `--pomoc`,
  decyzja 1 w `dantes-inferno-cs/docs/plan-oprawy-cerber.md`.

## Dante's Inferno w C# — nowy folder `dantes-inferno-cs/` na `main` — 30.11
Prośba użytkownika: „stwórz nowy folder i odnośnik na głównej stronie z najnowszą wersją dantes inferno w c#; jeśli
trzeba dodać jakiś kod lub coś zmienić, zrób to”.
- **`dantes-inferno-cs/`** — najnowsza wersja Dante's Inferno, w C# (.NET 10, SkiaSharp, SDL3): folder `trzewia-cs/`
  z gałęzi `oprawa/cerber` (`d8f70cd`, 26.11) — tryb Kręgu Trzeciego obok Alphy 1 i cała praca po przeniesieniu,
  etapy 1–8: światło, czytelność walki, „uderzenie”, przerywniki (też przy każdym ścięciu głowy), styl ryciny, walka
  według wzorów, bez Cieni Żarłoków, ataki trzech głów, poprawki po filmie, nowi ludzie rysowani kodem, siła i dźwignia
  zamiast kotła. Plan i decyzje: `dantes-inferno-cs/docs/plan-oprawy-cerber.md`. `trzewia-cs/` (Alpha 1 w C#) bez zmian.
- Zmiany przy przenosinach: nazwa „Dante's Inferno” zamiast „Krąg Trzeci” jak w wersji TS z 29.11 (pozycja trybu
  w menu, podtytuł pod logo, napis w rogu menu, plansza tytułowa filmu, napisy końcowe, tytuł okna); gra startuje od
  Dante's Inferno, Alpha 1 jest w ostatniej pozycji menu; krój zapasowy z `dane/czcionki` (poprawka z `trzewia-cs/`
  z 29.11); paczka, zip i folder gry „Trzewia-Dantes-Inferno”. Testy: 237/237.
- **Automat** `.github/workflows/dantes-inferno-cs.yml`: przy zmianach w `dantes-inferno-cs/` testy i paczki na Windows
  (`Trzewia-Dantes-Inferno-win-x64.zip`) i Linuksa (`…-linux-x64.tar.gz`); na `main`, gdy testy przejdą, podmienia je
  w wydaniu „Dante's Inferno w C#” (`releases/download/dantes-inferno-cs/…`). Wydanie jest wstępne (prerelease), więc
  linki `releases/latest/download/…` do gier w przeglądarce działają jak dotąd.
- README: Dante's Inferno w C# na górze jako najnowsza, z linkami do paczek; Dante's Inferno beta 1.0 opisana jako
  wersja w przeglądarce.

## TRZEWIA Alpha 1 w C# i projekt Unity — na `main` — 29.11
Prośba użytkownika: „scal to na main”. Z gałęzi `claude/friendly-mayer-7sx7tn` (10–29.11):
- **`trzewia-cs/`** — Alpha 1 przeniesiona na C# (.NET 10, SkiaSharp, SDL3; warstwy przenośne w .NET Standard 2.1):
  symulacja, wszystkie ekrany, interfejs, intro, kursor-rękawica, zapis w `Dokumenty\My Games\Trzewia`
  (Linux: `~/.local/share/Trzewia`); postacie z arkuszy klatek wypieczonych z rysunku TS, dłonie z modeli 3D; cały
  dźwięk jako pliki MP3 (`trzewia-cs/dane/dzwieki/`, 329 plików) nagrane kodem gry TS i odtwarzane mikserem gry.
  Ekrany porównane z TS (najwyżej 1,3% pikseli innych), 130 testów. Paczki Windows/Linux: `trzewia-cs/buduj.sh`.
  Opis i różnice względem TS: `trzewia-cs/README.md`, `trzewia-cs/PLAN.md`.
- **`trzewia-unity/`** — ta sama gra jako gotowy projekt Unity 6 (kod i dane bez zmian, Skia na karcie graficznej we
  własnym wątku, wejście, dźwięk, kursor, scena, budowanie); opis: `trzewia-unity/README.md`.
- **`alpha-1/`** — wydajność z 8.11 (licznik F3, rycina w osobnym wątku, Ustawienia → Wydajność), na której stoi
  wersja C# (wpis niżej).

## Dante's Inferno beta 1.0 — na `main` — 29.11
Prośba użytkownika: „daj tę wersję gry na main pt. Dante's Inferno beta 1.0”. Krąg Trzeci (beta) — ze wszystkimi
pięcioma podejściami i trzema paskami życia Cerbera — trafia na `main` jako **Dante's Inferno beta 1.0**:
- folder `krag-3-beta/` → `dantes-inferno-beta-1.0/` (wcześniejsze wpisy niżej mówią jeszcze o starej nazwie);
- tytuł wersji w grze: pod logo w menu i w rogu („Dante's Inferno · beta 1.0”), w tytule okna, na planszy tytułowej
  na końcu filmu i w programie na Windows (`electron/`: `Trzewia-dantes-inferno-beta-1.0.exe`);
- automat (`.github/workflows/gra.yml`) buduje ją przy każdej zmianie na `main` i wystawia w wydaniu jako
  `dantes-inferno-beta-1.0.html`; w README jest teraz na górze jako najnowsza;
- klucze zapisów bez zmian (`trzewia-krag-3-beta:`) — partie i ustawienia z bety zostają.

## TRZEWIA — Krąg Trzeci (beta): trzy paski życia Cerbera — 16.11
Po prośbie użytkownika („niech Cerber ma trzy paski życia, każdy pasek to jedna głowa, wygrywa się, odcinając każdą
z głów”):
- **Paski głów** (`src/nastawy/walka.ts`: `SCIECIE_GLOW`, `src/sim/walka.ts`, `src/sim/straznicy.ts`, `src/sim/boss.ts`):
  życie Cerbera to trzy równe paski — pitbull, wilk, doberman. Rany nie zbijają paska bieżącej głowy poniżej zera; pustą
  głowę trzeba ściąć („Ścięcie głowy” rycerza — przy pustym pasku rycerz wybiera je prawie zawsze; bez rycerza odrąbie
  ją ktokolwiek trafi). Ścięcie trzeciej głowy to ostatnie uderzenie i Uwolnienie. Zrastanie tylko w pasku bieżącej
  głowy.
- **Na ekranie** (`src/render/straznicy.ts`, `src/render/cerber-boss.ts`): trzy paski z imionami głów, bieżący
  w złotej ramce, pusty pulsuje „zetnij!”, ścięte przekreślone; głowa z pustym paskiem zwisa i nie gryzie.
- **Test** (`scripts/test-pomnika.mjs`): walka kończy się dopiero po ścięciu trzech głów (12/12 światów).

## TRZEWIA — Krąg Trzeci (beta), 5. podejście: walka, ścięcie głowy, piekło Dantego, ludzie, gore — 16.11
Po uwadze użytkownika („animacje walki Cerbera popraw, daj rycerzowi możliwość odcięcia mu którejś głowy, całość
grafiki dużo mocniej w klimacie piekła Dantego, ludzi jeszcze bardziej realistycznych, jeszcze więcej gore”):
- **Animacje walki Cerbera** (`src/render/cerber-boss.ts`, `src/render/cerber-rig.ts`): kłapnięcia z cofnięciem, smugą,
  szarpnięciem i bryzgiem z paszczy, zamach i uderzenie łapą, skok, przypadnięcie na przednie łapy, stawanie dęba
  z falą uderzeniową, przyciśnięcie łapą; nowe klatki ciała wypieczone z modelu 3D.
- **Ścięcie głowy** (`src/sim/walka.ts`, `src/nastawy/walka.ts`, `src/render/lud/walka-rycerza.ts`,
  `src/render/cerber-sprite.ts`): cios rycerza „Ścięcie głowy” (doskok, cięcie z wyskoku) — do dwóch głów (poniżej 80%
  i 45% życia); kikut szyi z przekrojem tryska krwią, głowa spada w kałużę, Cerber słabiej gryzie. Konanie bez złotej
  poświaty: wycie, kolana, kałuża krwi.
- **Piekło Dantego** (`src/render/pieklo.ts`, `src/render/krag-swiat.ts`, `src/render/krag.ts`): burzowy strop
  z krwawym spodem, błyskawice z piorunem, tarasy leja jak urwiska rozgrzane łuną (Przedsionek z chorągwią, zamek
  Otchłani, wicher kręgu II z ciałami, żarłocy na drugim brzegu), iskry z otchłani, miasto Dis w przepaści; deszcz
  z gradem i brudnym śniegiem, rozpryski, mgła smrodu; błoto z kałużami, kośćmi, gnijącymi ochłapami i szczątkami;
  krwawo-brunatna gradacja. Ten sam wygląd w filmie (`src/app/film-kregu.ts`).
- **Loch walki** (`src/render/pieklo-lochu.ts`, `src/render/pomnik.ts`, `src/render/loch.ts`): krew na murach,
  wisielcy na łańcuchach, kopce czaszek, krwawe smugi, żar i iskry z koszy ognia, ogień i dym z rozbitej pieczęci.
- **Realistyczni ludzie** (`src/render/czlowiek3d.ts`, `src/render/gl3d.ts`, `src/render/zarlok-sprite.ts`): nowy
  model ciała (proporcje, twarz z powiekami i uszami, obojczyki, żebra, mięśnie, dłonie i stopy z palcami, mokre
  włosy), żywa skóra (koloryt, żyły, pory, krople), piekielne światło w wypieku, stawy schowane pod rodzicem.
- **Więcej gore** (`src/render/zabijanie.ts`, `src/render/gl3d.ts`): tętnice, krwawa mgiełka, latające strzępy
  i jelita, sznur jelit między połówkami, rozbryzgi na ziemi, większe kałuże; przekroje ran jak mięso; krew na
  skórze w zaciekach i kroplach, najgęściej przy ranach.

## TRZEWIA — Krąg Trzeci (beta), 4. podejście: grafika — 16.11
Po uwagach użytkownika („Cerber musi wyglądać dużo, dużo lepiej”, „wygląda jak kukiełka”, „plastelina”, „gry na PS1
wyglądały tylko trochę gorzej”, „usuń napisy grrr, gulp — to nie komiks”, „popraw ludzi i ich rany”):
- **Cerber w 3D** (`src/render/cerber3d.ts`, silnik `src/render/gl3d.ts`): model z brył zlewanych w jedno ciało (pola
  odległości, WebGL2) według obrazka referencyjnego — trzy różne głowy (doberman, wilk, pitbull) z czaszką, fałdami warg,
  dziąsłami, pełnym uzębieniem, językiem i śliną; sierść z połyskiem wzdłuż włosa i krótkim włosem na krawędziach,
  kolce na grzbiecie, wężowy ogon w łuskach, łapy z pazurami, krew w zaciekach.
- **Wypiek i składanie** (`scripts/wypiek-cerbera.mjs`, `narzedzia/wypiek-cerbera.html`, `src/render/cerber-sprite.ts`,
  szkielet `src/render/cerber-rig.ts`): model renderuje się raz do obrazków (`obrazy/cerber/`, 167 części: klatki chodu,
  stawania dęba, przysiadu, leżenia, kamienia, ogon, szyje, głowy w 4 kątach × 5 rozwarciach paszczy × 2 stopniach krwi),
  gra składa z nich Cerbera w każdej pozie (krąg, zabijanie, posąg i płaskorzeźba na pieczęci, skok, walka, konanie).
- **Potępieni w 3D** (`src/render/czlowiek3d.ts`, `src/render/zarlok-sprite.ts`, `obrazy/zarlok/`): nagi, obrzmiały
  żarłok — blada, brudna, mokra skóra, brzuch, fałdy, zlepione włosy — składany z części na stawach z `ludzik.ts`.
  **Rany duże i dosłowne:** rozerwanie w pasie (poszarpany przekrój: tłuszcz, mięso, kręgosłup, wywleczone jelita),
  rozpruty brzuch, oderwana głowa z kikutem szyi, kikuty, kupa trzewi — w zabijaniu na kręgu, w szczątkach i w filmie.
- **Film bez komiksu** (`src/app/film-kregu.ts`): bez wyrazów dźwiękonaśladowczych, dymków, ramek, rastra i linii pędu —
  kinowe napisy, ziarno, winieta, ujęcia po kolei zamiast kadrów. Rzeź brutalniejsza: wypatroszenie, rozdarcie na pół
  z najazdem kamery i fontanną krwi, zmiażdżenie z odpadającą głową, oderwana ręka.
- **Cerber stoi na posadzce** (`src/render/figury.ts`): dawny demon lewitował nad otworem pieczęci; pies, gdy nie skacze,
  rysuje się na posadzce pod swoim miejscem (symulacja bez zmian).

## TRZEWIA — Krąg Trzeci (beta), 3. podejście — 15.11
- **Film zamiast slajdów** (`src/app/film-kregu.ts`): ok. 75 s ruchomego komiksu z historią od zjazdu na krąg, przez rzeź
  Cerbera, Dantego i Wergiliusza, aż po sześciu wstających z błota i Cerbera, który zapamiętuje ich zapach. Esc pomija.
- **Żarłok ze stawami** (`src/render/ludzik.ts`) w filmie i w tłumie w grze: pozy, kikuty, rozdarcie na pół, trzewia, krew.
- **Brutalny Cerber** (`src/render/zabijanie.ts`): na kręgu zabija przy każdym postoju (co ok. 6 s gry) na jeden z pięciu
  sposobów; zostają szczątki i kałuże krwi, cienie odradzają się po ok. minucie.

## TRZEWIA — Krąg Trzeci (beta), 2. podejście — 15.11
Po uwagach użytkownika („gdzie każdy potępiony… nie ma to nic wspólnego z piekłem Dantego… Cerber nie był w żadnym
lochu zamknięty”; potem: cutscenki i scena wejścia bez sterowania; potępieni proporcjonalni, animowani, wszędzie):
- **Wstęp** (`src/app/wstep-kregu.ts`): pięć plansz fabularnych (lej, krąg żarłoków, Dante i Wergiliusz, sześciu wstaje,
  „Ty jesteś trzewiami”) i scena wejścia bez sterowania: szóstka wstaje z błota, idzie przez krąg i schodzi po linie do sali.
- **Krąg** (`src/render/krag-swiat.ts`): wnętrze leja nad tarasem (wyższe kręgi jak rzędy amfiteatru, wicher, Otchłań),
  przepaść do kręgu czwartego na skraju, twarze i ręce żarłoków w ścianach tuneli.
- **Potępieni** (`src/render/potepieni.ts`): ok. 200 żarłoków na tarasie i pod nim, wzrostu szóstki, rysowani rysunkiem
  postaci gry, każdy z własną czynnością (leży, wyje, żre błoto, grzebie, błąka się, szarpie się o resztki).
- **Cerber krąży po kręgu** i szarpie potępionych, podjada kosz nad szybem; w lochu zamiast posągu **pieczęć zejścia** —
  gdy pęknie, Cerber zeskakuje z góry. Wóz ciągną potępieni zamiast koni. Role: grabarze, mnisi, rycerz.

## TRZEWIA — Krąg Trzeci (beta, komputer) — 15.11
Folder `krag-3-beta/`: Alpha 1 przeniesiona do trzeciego kręgu piekła Dantego (krąg żarłoków). Osobne zapisy
(`trzewia-krag-3-beta:`), `alpha-1/` bez zmian. Opis: `krag-3-beta/README.md`.
- **Fabuła:** lud to potępieni, prolog na początku partii, zakończenia „Zejście do kręgu czwartego” i „Błoto”.
- **Boss — Cerber** (`src/render/cerber.ts`, `src/render/cerber-boss.ts`): kamienny posąg w lochu budzi się głowa po głowie,
  wstaje z gruzu, walczy ruchami dawnego demona (kłapnięcia głów, stawanie dęba, ogień, ogon jak bicz), kona w złotym świetle.
- **Mechaniki** (`src/sim/krag.ts`, `src/nastawy/krag.ts`): obżarstwo (obżarty wolniejszy, przejedzony pada w błoto),
  ulewa (głód i błoto), okup dla Cerbera (garść jedzenia w paszczę — Cerber żre i nie gryzie).
- **Wygląd** (`src/render/krag.ts`): brzeg kręgu z turniami i szczeliną światła zamiast katedry, wieczny deszcz, grad,
  śnieg, błyskawice, krople ze stropów, żarłocy w błocie, zgniła zieleń zamiast sepii, Cienie Żarłoków zamiast Strażników Snu.

## TRZEWIA Alpha 1 (komputer) — 5.11
Folder `alpha-1/`: Propozycja 1 (wszystkie propozycje Pawła z 24.10) + nowe menu i ustawienia z Alphy 0.2 + funkcje
z pliku `trzewia6.html` (build „Propozycji 1” z nowym dołem ekranu; źródło odtworzone z builda — każda nazwa
zminifikowana dopasowana do kodu Propozycji 1). Osobne zapisy (`trzewia-alpha-1:`). `alpha-0.2/` i `propozycja-1/` bez zmian.
- **Księga pod płytą** (`src/render/ksiega.ts`, krój „Trzewia Pismo” w `fonts.ts`): „Twój lud” (medaliony ról) i „Zasoby” (wiara, krew, jedzenie, żelazo, złoto, oddanie), pieczęć „+” — Nakarm.
- **Okno postaci** (`src/render/okno-postaci.ts`): portret, paski, zamiar, stany i możliwości (Cud, Módl się, Do ołtarza, Kop drogę, warsztat, kuźnia, zbroja, sen, naprawa liny) — zamiast rytów po lewej.
- **„Budowa”** (`src/render/budowa.ts`, ikony `src/render/ikony-hud.ts`): menu kafli pomieszczeń z opisami, „odwołaj rozkaz”; atlas jako osobny przycisk przy księdze.
- **Płyta prawie do krawędzi** (`computePlate`, `EKRAN.ramaPlyty`, `dolMin/dolMax/dolCzesc`): bez paska zasobów, rad nad płytą, kroniki, przycisku menu i klepsydry na komputerze.
- **Cud jako objawienie** (`objawienie()` w `src/render/efekty.ts`, `GORA.efektObjawienie` 360 → 540).
- **Samouczek** pod nowy interfejs (etapy `tylko: 'komputer' | 'telefon'`).
- **Nowy Wielki Pomnik i boss według wzoru grafika** (`src/render/demon-wzor.ts`, `obrazy/pomnik/`): stojący demon z wzniesionymi rękami i płomienną aureolą; rysy z rysunku pękniętego, żar w stanie 3; boss — ta sama postać ożywiona.
- **Wydajność (8.11): licznik F3, rycina w osobnym wątku, Ustawienia → Wydajność, karta graficzna w .exe** (`src/core/wydajnosc.ts`, `src/render/licznik-wydajnosci.ts`, `src/render/rycina.ts`, `src/render/rycina-watek.ts`, `electron/main.js`, `electron/preload.js`): rycina świata — najdroższa część klatki, przy ruchu kamery do 50 ms — liczy się w osobnym wątku, a płyta pokazuje ostatni obraz przełożony pod bieżącą kamerę (przesuwanie i kółko bez szarpnięć); poświata rozmywa się raz na odbitkę (dawniej dwa razy w każdej klatce), cień księgi raz na układ, ściana krypty tylko wokół płyty. F3 — licznik klatek, czasu każdej części klatki i karty graficznej. Ustawienia → Wydajność: rozdzielczość obrazu, limit klatek, rycina w wątku, licznik. Program .exe: mocniejsza karta w laptopie z dwiema; prawdziwa karta odrzucona przez Chromium — wymuszona od następnego uruchomienia. JS na klatkę 8–9,5 ms zamiast 13,6–26,5 ms; obraz bez zmian.
- **Budowa schodów: wykop, drabina, rusztowanie, kołowrót** (`src/sim/budowa-schodow.ts`, `src/render/budowa-schodow.ts`, `BUDOWA_SCHODOW` w `src/nastawy/loch.ts`): stopnie nie wyłaniają się już z wykuwanych kafli. Szyb kuje się jako surową studnię z drabiną (rośnie za kopaczami) i kołowrotem nad wylotem (kubeł urobku, hałda). Po wykopaniu odcinka do dna robotnicy stawiają schody od dołu: kołowrót opuszcza palety po 4 ciosane stopnie (każdy z bębnem słupa), murarze z rusztowania osadzają je jeden po drugim, rusztowanie i drabina idą w górę; na koniec rozbiera się rusztowanie, drabinę i kołowrót. Szybem chodzi się od razu po drabinie (pielgrzymka nie czeka). Buduje rozkaz „Buduj schody drogi wiernych” albo robotnik, który od 30 s nie ma co robić (o ile inny wolny zostaje do noszenia jedzenia). Przy okazji: praca na posterunku nie liczy się już jako zakleszczenie, schody rysują się po lochu (komnata je zasłaniała), płótno schodów kawałkami. Bot: 92 z 96 partii (bez budowy 90).
- **Chód po schodach bez lewitowania, cienie postaci, znikanie za słupem** (`src/render/schody.ts`, `src/render/figury.ts`, `src/render/mrok.ts`): na niższy stopień postać przenosi się przy nosie stopnia, a pięta uderza w takt (dawniej ciało opadało w połowie stopnicy i stopy zapadały się w płytę); pod górę krok idzie do przodu; cień na stopnicy pod stopami; słup i stopnie bliżej widza rysują się na postaci (przyciemnione mrokiem), więc postać znika za słupem; cień kontaktowy wszystkich postaci ciemniejszy i szerszy.
- **Schody kręcone w szybie drogi wiernych** (`src/render/schody.ts`, `SCHODY` w `src/nastawy/loch.ts`): zamiast zygzaka z poręczami — kamienne schody kręcone wokół słupa w okrągłej klatce z ciosów, z liną na żelaznych pierścieniach; widać je tylko w wykutych kaflach (wykuty kafel odsłania stopnie, sypie okruchami i pyłem); postacie idą po spirali, stopa po stopniu (krok w takt stopni, pod górę wysokie kolano, w dół uginająca się noga) i obracają się z nią; po schodach w pionie wolniej niż dawniej szybem (0,5 w górę, 0,55 w dół prędkości chodu; bot
  63 z 64 partii, dawniej 64 z 64). Przy okazji poprawki lochu: jedzenie podawane przez kratę do kosza (robotnicy
  krążyli z porcjami między wiadrem a obozem, rycerz w lochu umierał z głodu), przejście po gruzie z uderzenia demona
  (rycerz czekał przed nim do końca gry), bot dosyła drugiego pobożnego do kotła i odsyła bezbronnych na drugi koniec
  lochu, gdy demon wychodzi z pomnika.
- **Droga wiernych z zakrętem, komnata z kotłem, loch za stalową bramą, modlitwa za innych** (`src/nastawy/loch.ts`, `src/sim/brama.ts`, `src/sim/blogoslawienstwo.ts`, `src/render/loch.ts`, `src/sim/world.ts`): szyb w dół do starej komnaty z pajęczynami i kotłem, komnatą w bok, drugi szyb w dół na przedproże; nowy loch (sklepienie łukami, nawa, mur nie do ruszenia) z jedynym wejściem przez stalową bramę — podnoszą ją zaklęcia dwóch pobożnych przy kotle (40 s do pełna), potem powoli opada, pod nisko zawieszoną kratą się czołga; pobożni modlą się za innych w promieniu 8 kafli (leczą, dar roli); mrok gęstszy, światło tylko z ognia.
- **Ramka do wykucia bez limitu, w kaflach** (`src/render/druzyna.ts`, `src/app/screens/game.ts`, `src/sim/polecenia.ts`): ramka trzyma się siatki bloków, przy ciągnięciu podświetla każdy kafel do wykucia z liczbą przy rogu; robotnicy rozchodzą się po kaflach i pomijają nieosiągalne zamiast porzucać rozkaz.
- **Walka ruchami: 25 ruchów rycerza, 19 ruchów demona** (`src/nastawy/walka.ts`, `src/sim/walka.ts`, `src/render/lud/walka-rycerza.ts`, `src/render/demon-boss.ts`): każdy ruch jest w symulacji (długość, chwile trafień, siła), a rysunek go odgrywa — rana pada, gdy spada ostrze. Rycerz: 6 ciosów podstawowych, 5 tylko dla weterana, 6 tylko w częściach zbroi (tarcza, nakolanniki, naramienniki, hełm, napierśnik), obrony (blok, parowanie, unik, kontra) i reakcje (lekkie, mocne trafienie, powalenie), garda i podejście. Demon: 12 ataków (zwarcie, obszar, ogień, łańcuch, szarża, przygniecenie; skok usunięty na polecenie użytkownika), uderzenie w ziemię, ryk, 3 rozkazy, blok i zachwianie/klęknięcie. Efekty rosną z zadaną raną. Siła średnio jak dawniej. Atlas: „Walka rycerza”, „Walka demona”. Przy demonie rycerz bierze Strażników tylko z bliska (gonił ich w skale, a demon czekał nietknięty).
- **Boss — kukiełka z rysunku pomnika** (`scripts/pomnik/czesci.py`, `src/render/demon-kukla.ts`, `src/render/demon-boss.ts`, `obrazy/pomnik/kukla-*`): ten sam rysunek co posąg pocięty po liniach na 18 części ze szkieletem i IK, skóra żywa (bazalt z żarem) i kamienna; animacje: oddech, rozglądanie, chód z tupnięciami, lot i przenikanie skały, postawa do walki, 3 ciosy (zamach przed uderzeniem, trafienie w tik ciosu), uderzenie w ziemię, ryk, rozkazy dla dłoni z otchłani (rzut, tarcza, zawał), bicie w pierś, modlitwa (kuli się, złoty pył), zrastanie, rany w 4 stopniach pęknięć, szał, oberwanie; pełne wstawanie z gruzu i pełne konanie (kamienieje i rozpada się w pył). Kajdany z zerwanymi łańcuchami. Symulacja bez zmian.
- **Walka z demonem nie utyka:** rycerz zawsze widzi demona (`straznicy.ts`); zawał dłoni tylko przy demonie i nigdy w szybie drogi wiernych (`dlon-demona.ts`, `DLON_DEMONA.zawal.maxRoznicaWys`).
- **Obserwatorium na jednego bota** (`scripts/obserwatorium/szablon.html`): duże okno gry i panel — postęp (droga, pomnik, fale, demon), wykres zasobów, dziennik bota, oś zdarzeń, kronika, statystyki partii z CSV, zatrzymywanie czasu przy zdarzeniach; `wyslijStan` dosyła postęp, fale, demona i zgony.

## Propozycja 1 (komputer, próbna — na bazie Alphy 0.2)
Folder `propozycja-1/`: kopia Alphy 0.2 z `main` (po PR #30) z propozycjami Pawła z 24.10 — `alpha-0.2/` bez zmian.
Osobne zapisy (klucze `trzewia-propozycja-1:`), gra w `propozycja-1/trzewia.html`. Opis, decyzje, dalsze kroki
i pytania: `handoff.md`, sekcja 0.
- **Blok pod wiadrem** (`blokWiadra` w `src/sim/droga.ts`): robotnicy go nie kują, dopóki rozkaz „kop” (albo ramka) nie wskaże go wprost — wtedy kolumna szybu wiadra jest wolna do końca partii. Pobożny i rycerz nie kują, idąc na przełaj.
- **Droga wiernych jako szyb ze schodami** (`planSzybu`, `schodyDrogi` w `src/sim/pielgrzymka.ts`, `world.szybDrogi`, `world.schody`, `src/render/pielgrzymka.ts`): szyb 5 kafli przy lewej ścianie sali do krypty, wnęka „tu zacznij”, schody w każdym wykutym kaflu (w obie strony), plan zawsze widoczny, kucie 2,5× szybsze; pomnik pęka dopiero przy wykopanej drodze. Zapis `VERSION` 5.
- **Zaznaczanie ramką** (`zaznaczRamka` w `game.ts`, `wydajObszar` w `src/sim/polecenia.ts`): lewy przycisk myszy — postacie albo skała do wykucia; widok myszą — prawy/środkowy przycisk.
- **Pomieszczenia gdziekolwiek** (`probaPlanu`): także w litej skale i nad pustką; podłogę lud układa po wykuciu.
- **Interfejs (placeholdery)** (`src/render/panele.ts`, `rysujZasoby`, `drawChronicle`): zasoby w dwóch ramkach z ikonami, krew tylko w ramce (ampułka, dymek po najechaniu; relikwiarz pod płytą usunięty), kamienne tła, płótno pod medalionami, kronika jako księga, panel przycisków z przegródkami.
- Testy: świat 100/100, pomnik 12/12, nakładanie interfejsu (11 rozmiarów) czysto; bot 4/5 wygranych w ok. 12,4 min.

## Alpha 0.2 (komputer)
Dalszy ciąg Alphy 0.1 w folderze `alpha-0.2/` (etap 5 planu). Alpha 0.1 zostaje bez zmian. Zapisy, ustawienia, atlas i osiągnięcia Alphy 0.2 są osobne (klucze `trzewia-alpha-0.2:`).
- **Płynna gra w głębi — koniec zacinania po kwadransie** (`src/sim/droga.ts`, `src/sim/creatures.ts`, `src/sim/sim.ts`, `src/sim/world.ts`, `src/sim/pielgrzymka.ts`, `src/core/save.ts`, `src/app/screens/game.ts`, liczby `LUD.wkopDoSpizarni` w `src/nastawy/lud.ts` i `TEMPO.budzetKlatkiMs` w `src/nastawy/sterowanie.ts`). Użytkownik (24.10): „gra ekstremalnie się zacina im niżej się schodzi (po około 15 minutach gry już nie da się grać)”. Przyczyna (pomiary: profil symulacji, klatki w przeglądarce, 30 partii bota): rysowanie nie rośnie ani z głębokością, ani z czasem — rośnie szukanie drogi z kopaniem (`szukajKopiac`). Głodny robotnik odcięty w kieszeni na dnie co pół sekundy szukał drogi przez skałę do wiadra; to się udaje tylko tuż przy wiadrze, a nieudane szukanie przeglądało prawie całą górę (36 tys. kafli, 60–130 ms w jednym tiku). To samo przy każdym rozkazie „kop/idź tam” w miejsce, do którego nie da się dokopać (raz na każdego zaznaczonego robotnika). Do tego pętla klatki nadrabiała zaległe tiki, więc wolna klatka robiła następną jeszcze wolniejszą. Zmiany: (1) szukanie z kopaniem 3–6× szybsze przy tym samym wyniku — płynów (woda, magma) szuka się wokół kafla tylko wtedy, gdy w świecie w ogóle są (w Alphie nie ma ich wcale), podłoga drogi wiernych to maska zamiast zbioru, a łańcuch poprzedników sprawdza się tylko dla kafli, do których szukanie już doszło; (2) ucieczka z kieszeni do wiadra przegląda najwyżej 8000 kafli (w 30 partiach udane potrzebowały najwyżej 64, nieudane — do 36 tysięcy); (3) symulacja w jednej klatce najwyżej 8 ms — gdy świat nie nadąża, zwalnia, zamiast zatrzymać obraz; (4) co tik siatka stworzeń opróżnia tylko zajęte komórki (zamiast 720), a osypywanie ziemi przegląda górę po cztery kafle naraz; (5) autozapis 6× szybszy (base64 wprost do bajtów — zapis ten sam znak w znak). Przebieg gry bez zmian: 30 partii bota (10 ziaren × 3 style, po 30 minut) kończy się bit w bit tym samym stanem świata co przed zmianą. Czas symulacji −41%, tików dłuższych niż 33 ms 359 → 56 (zostało sprawdzanie rozkazów bota i pierwszy plan drogi wiernych), najdłuższa klatka symulacji w oknie fali Strażników 102 → 41 ms, autozapis 31 → 5 ms.
- **Głos pobożnego — potwierdzenie, ból, głód; niższy głos** (nagrania w `gra222/dzwieki/jednostki/*P/`, liczby `GLOSY_LUDU` w `src/nastawy/dzwiek.ts`). Użytkownik (24.10): „dodałem dźwięki dla pobożnego (potwierdzenieP, glodP itp.), pomiń na razie atak, ponieważ nie zrobiłem jeszcze mechaniki ataku dla pobożnego; pomoduluj trochę głosem, żeby był troszeczkę niższy (to samo tyczy się odmów)”. Litera P na końcu folderu to pobożny (`koncowki`); pobożny mówi w tych samych chwilach co rycerz — przyjęty rozkaz, cios, głód od 60%. `atakP` nie wczytuje się wcale (`pomin`). Głos pobożnego — kwestie i odmowy — gra o półtora półtonu niżej (`wysokosc.pobozny: -150` centów; wolniejsze odtwarzanie, o ok. 9% dłużej). Potwierdzenie ma teraz wspólny odstęp dla wszystkich (1,5 s) — na rozkaz dla grupy odpowiada jeden głos, nie kilka naraz ucinających się nawzajem.
- **Głos rycerza — potwierdzenie, atak, ból, głód** (nagrania w `gra222/dzwieki/jednostki/`, kod `src/core/glosy-ludu.ts`, `src/core/nagrania.ts`, `Gesty.glosLudu` w `src/core/gesty.ts`, `glosyLudu` w `src/app/screens/game.ts`, liczby `GLOSY_LUDU` w `src/nastawy/dzwiek.ts`). Użytkownik (22.10): „w potwierdzeniach są rzeczy pokroju »Ruszamy!«, »no to w drogę!«, w ból jest »Argg«, »ała«, atak — »do boju«, »zniszczę cię, paskudo«; końcówka R przy nazwie folderu znaczy, że są to dźwięki wyłącznie dla żołnierza; w ból jest plik rzadkie.mp3 — w tych samych momentach co inne z folderu ból, ale z szansą 0,5%”, a po planie (23.10): „wszystkie nagrania długie (powyżej 6 sekund) usuń, zostały dodane przypadkiem”. Usunięte: `atakR` part-20 (23 s), `potwierdzenieR` part-12 (9,8 s), `glodR` part-08 (11,5 s) i part-02 (6,5 s) oraz pusty plik `jednostki/test`; `bolR/rzadkie.mp3` (8,5 s) zostaje, bo jest wprost opisany. Rycerz mówi: **potwierdzenie**, gdy przyjmie rozkaz (najwyżej co 1,5 s, nowy ucina poprzedni); **atak**, gdy rusza do walki ze Strażnikami (najwyżej co 15 s, kolejny Strażnik w tej samej walce — co trzeci raz), a na demona zawsze; **ból**, gdy oberwie — mocny cios (demon, rzut dłonią z otchłani o strop i o ziemię, bolesny upadek) i cios, od którego ginie, zawsze, cios Strażnika najwyżej co 3 s i co drugi raz, głód nie boli; `rzadkie.mp3` — 0,5% przy każdym jęku, reszta po równo; **głód** od 60% (wtedy sam idzie jeść), potem co 25 s, od 85% co 10 s, aż zje — nie w walce i nie przy zatrzymanym czasie. Naraz mówi jeden (wagi: ból > atak > potwierdzenie = odmowa > głód; ważniejsza kwestia ucina tę, która trwa), ta sama kwestia nie pada dwa razy z rzędu, nowy plik w folderze trafia do gry sam. Żeby ból wiedział, jak mocny był cios, postać zapamiętuje ostatni cios (`oberwal` — tylko dla głosu, symulacji to nie zmienia: test pomnika daje wynik co do tiku taki sam jak przedtem). Część nagrań miała po słowach sekundę ciszy i stuk na samym końcu (np. `bolR` part-21, part-24) — postać „mówiła” wtedy ciszą i następny jęk przepadał; kwestie ludu kończą się teraz najpóźniej na pierwszej ciszy dłuższej niż 1 s (`przerwaKonczy`), krótsze przerwy w środku kwestii zostają. Odmowy brzmią jak dawniej, tylko ból i okrzyk mogą je uciąć.
- **Katedra na powierzchni, promień z jej rozety i konwój z jedzeniem** (`src/render/katedra.ts`, `promien.ts`, `konwoj.ts`, `grzbiet.ts`; liczby: `KATEDRA` i `PROMIEN` w `src/nastawy/katedra.ts`, `KONWOJ` w `src/nastawy/wiadro.ts`). Użytkownik (23.10): „popraw to jeszcze, sam widzisz, że nie wygląda to zbyt dobrze; miałem taką wizję, że na samej górze jest jakaś katedra i z jej górnej szyby pada światło do nas; poza tym ten promień światła wygląda niebotycznie sztucznie”, a potem: „a co do zrzutów jedzenia — zrób tak, że przyjeżdża jakiś konwój z końmi z przyczepą i zarzuca nam to jedzenie po linie”. Nad szybem ze światłem stoi katedra w przekroju, jak cała góra pod nią: na zachodzie wieża z przyporami, portalem, dzwonnicą i iglicą, dalej nawa z arkadami do ciemnej nawy bocznej, tryforium, oknami górnymi i żebrami sklepienia pod dachem, na wschodzie wysokie skrzyżowanie z sygnaturką na kalenicy. Na tylnej ścianie skrzyżowania, w wielkim łuku nad trzema ostrołukami, jarzy się rozeta z witrażami i ołowiem — z niej pada promień: przez skrzyżowanie, przez otwór w posadzce (balustrada, dwa kandelabry ze świecami), szybem do sali i na ołtarz. Zamiast dwóch płaskich trapezów promień jest liczony piksel po pikselu w małym buforze: brzeg ma miękki i tym bardziej rozmyty, im dalej od otworu, przez który światło przeszło; w środku biegną smugi od maswerku (pod rozetą w barwach witraży), przez całą długość mgła i pył powoli spływają w dół, w szybie środek jest jaśniejszy niż przy ścianach, a w sali na posadzce leży plama światła i blask na krzyżu. Nad szybem wiadra stoi drewniany kozioł z bloczkiem. Przed każdą dostawą z prawej przyjeżdża wóz z parą koni (kłus, koła i kopyta na garbach grzbietu, latarnia na tyczce, która świeci w mroku), zawraca przy koźle, pomocnik zeskakuje i spuszcza wiadro na linie, ręka za ręką — a gdy wiadro jeszcze stoi na dnie, zsyła do niego po linie worek — potem wskakuje na wóz i konwój odjeżdża. Między dostawami puste wiadro wisi pod bloczkiem, a wolny koniec liny jest uwiązany do nogi kozła. Konwój liczy się z tiku i z najbliższej dostawy (`sim.lud.wiadra.nastepne`), więc pauza, tempo i wczytany zapis zgadzają się same; symulacja wiadra się nie zmienia. Przy okazji: garby ziemi nad powierzchnią liczą się teraz z jednego, stałego szumu (`render/grzbiet.ts`), żeby rycina i wóz widziały tę samą ziemię — pod katedrą i na placu przy koźle jest równo, a na drodze konwoju drobne nierówności są wygładzone; kamera sięga 9 kafli ponad górę (`KAMERA.niebo`, dawniej 6), żeby zmieściła się iglica z krzyżem. Kamień katedry rysuje się raz na przybliżenie do osobnego płótna. Atlas (wiadro, warstwy góry, ołtarz) i README opisują katedrę i konwój.
- **Światło na ołtarz pada z nieba szybem, wiadro zjeżdża otwartym szybem** (`odWidoku` w `src/render/shafts.ts`, `src/render/engrave.ts`, `src/render/mrok.ts`, `smugaDnia` w `src/render/oltarz.ts`, `src/render/tajemnica.ts`, `MROK.swiatlo.szybWiadra` w `src/nastawy/mrok.ts`). Użytkownik (22.10, ze zrzutem): „światło na ołtarz pada właściwie nie wiadomo skąd, między innymi dlatego, że światło, które powinno iść z góry, przysłania kamień, który zaznaczyłem — popraw to, żeby było to spójne”, a potem: „i to samo tyczy się zjazdu jedzenia”. Rycina rysowała oba szyby w czapie skały jak nieznaną skałę — kamieniem: nad salą widać było tylko krótki otwór przy powierzchni i kawałek szybu tuż nad stropem (to, co lud pamiętał ze startu, a i to gasło po ok. 75 s), smuga dnia zaczynała się dopiero u stropu sali, a wiadro zjeżdżało przez lity kamień. Teraz oba szyby — szerszy nad ołtarzem i węższy, którym zjeżdża wiadro — są zawsze na widoku tak jak sala, z tym samym łagodnym wygaszaniem dookoła. Smuga dnia wpada z nieba wylotem szybu, idzie nim w jego szerokości (z pyłem) i dopiero od stropu sali rozchodzi się na ołtarz; mrok jest wycięty wzdłuż całego szybu. Węższym szybem wiadra wpada słabsze światło. Ogólne smugi z powierzchni (`smugiSwiatla`) omijają oba szyby — w wąskim szybie wiadra rozlewały się stożkiem na skałę — a znaki w nieznanej skale omijają salę i szyby (jeden wypadał 2 kafle obok szybu wiadra). Symulacja bez zmian (pamięć ludu, Otchłań, zapisy) — zmienia się tylko rysunek; rycina ołtarza w atlasie wygląda jak dawniej.
- **Bez ludzi schodzących z powierzchni** (`src/sim/wydarzenia.ts`, `src/sim/sim.ts`, `src/sim/creatures.ts`, `src/core/save.ts`). Użytkownik (22.10): „usuń z gry ludzi schodzących z powierzchni, całkiem ich usuń i wszystko, co z nimi związane — może kiedyś wrócimy do tej mechaniki, ale póki co jest zbyt niezbalansowana”. Nie ma już karty „Ludzie schodzą z powierzchni” (zawal wejście / wpuść / poprowadź), zejścia najazdu (`humanRaid`), zachowania najeźdźców (szukanie rudy, walka, powrót na powierzchnię — `doRaid`, `leaveWorld`) ani ich liczb (`PRZYPLYWY.ludzieIlu/ludzieRozrzut/ludzieWracajaPo`, `WYDARZENIA.najazdZawal/najazdProwadz/najazdOdSiedziby`, `STWORZENIA.wzrokLudzi/wrogZasiegLudzi/najazdTikow/ludzie*`) i fresku karty. Wzmianki o najeździe zniknęły z samouczka, atlasu (tablice „Krew” i „Karty wydarzeń”), rady w wyroku i plansz „Rasy” i „Przypływ”. Ludzie ze starego zapisu nie wracają do góry. Zostają dane rasy (`Race.HUMAN` w tablicach ras i rysunku) i puste miejsce zajęcia `Job.RAID`, żeby numery w zapisach się nie przesunęły — mechanikę da się przywrócić z historii gita. Testy 12/12
- **Poprawka: atlas wywracał ładowanie gry** (`przykucniecie` w `src/render/postacie.ts`). Kucanie w niskim korytarzu pytało o skałę nad głową, a ryciny postaci w atlasie rysują się bez świata — gdy w zapisie był już stan atlasu (po pierwszym otwarciu), ekran ładowania stawał na 73% z błędem „Kreślę tablice atlasu: Cannot read properties of undefined (reading 'solid')”. Bez świata postać już nie kuca.
- **Odmowa bez słów — czerwony krzyżyk** (`src/render/druzyna.ts`, `krzyzykPodKursorem` w `src/app/screens/game.ts`). Użytkownik (22.10, ze zrzutem): „usuń »tam jest lita skała« i jako dymek obok postaci, i jako napis nad miejscem, do którego mieliśmy się udać; zamiast tego tam, gdzie jest kursor, niech chwilowo pokaże się czerwony krzyżyk, i usuń animację mówienia postaci”. Nie ma już dymka z powodem odmowy nad postacią ani napisu z powodem przy kursorze (także przy „kop drogę wiernych”, naprawie liny i ołtarzu), ani unoszącego się tekstu, gdy postać podda się w drodze. Zamiast tego w miejscu kliknięcia na 0,9 s wskakuje czerwony krzyżyk (`KRZYZYK_MS`). Zniknęły też fale głosu przed twarzą, gdy postać mówi odmowę. Głos, głuchy stuk i kręcenie głową zostają.
- **Bez napisów na mapie** (`src/render/znaczniki.ts`, `pomnik.ts`, `rdzen.ts`, `pielgrzymka.ts`, `lud.ts`, `ruiny.ts`, `wiadro.ts`). Użytkownik (22.10, ze zrzutami): „usuń wszystkie te wskaźniki tekstowe — siedziba w wiadrze 14 itp., żelazo, Wielki Pomnik, przedsionek — psuje to vibe”. Zniknęły: podpis siedziby („siedziba · w wiadrze N · następne za N s”) razem z kreską i ramką, podpisy przy kółkach i strzałkach podpowiedzi i alarmów („przedsionek”, „żelazo”, „tu sięgnie dłoń”…), podpis Wielkiego Pomnika, rdzenia, obozów, zabytków („— weź albo zostaw”), końców drogi wiernych („przedsionek”, „gniazdo”) i liczby porcji przy wiadrach. Kółka i strzałki zostają, bez słów. Zostają za to słowa postaci (dymki odmów, myśli) i podpowiedzi przy wyznaczaniu pomieszczeń.
- **Bez Tego, który patrzy** (usunięte `src/sim/mrok.ts`, część `src/render/mrok.ts` i `src/nastawy/mrok.ts`). Użytkownik (22.10): „usuń całkowicie patrzącego — nie tylko tekst, całego patrzącego i jego system i mechanikę, jest zbędna”. Nie ma już krążenia w skale, wypatrywania samotnych, zabierania, przygasającej lampki, alarmu „Coś patrzy z ciemności”, cechy na karcie postaci, odpędzania Cudem, napięcia muzyki, tablicy atlasu, kroku samouczka, osiągnięcia „Światło w ciemności” i narzędzi w panelu dewelopera. Ciemność poza światłem lampek zostaje (`MROK` — już tylko ona). Miecz krzyżowca miał za karę częstszego Patrzącego — teraz rycerz z mieczem chodzi o 20% wolniej (`ZABYTKI.skutki.miecz.szybkoscRycerza`).
- **Robotnik kopie z kilofem przez całą drogę przez skałę** (`src/render/figury.ts`, `digTile` w `src/sim/creatures.ts`). Użytkownik (22.10): „robotnik gubi animację kopania, włącza się ona w rzadkich przypadkach, prawie w ogóle”. Animacja kopania włączała się tylko przy zajęciu „kop” i tuż przy jego celu — przy rozkazie „kop tam” w głąb skały, przejściu na przełaj i kuciu planu robotnik kuł kolejne kafle drogi, stojąc z pustymi rękami. Teraz postać zapamiętuje, kiedy i który kafel kuje (`kujeT`, `kujeX`, `kujeY` — tylko dla rysunku, symulacji to nie zmienia), a rysunek pokazuje kopanie, póki kuje, twarzą do kutego kafla.
- **Lud kuca w niskim korytarzu** (`src/render/postacie.ts`). Użytkownik (22.10, ze zrzutem): „jeśli jednostka stoi w miejscu, gdzie nie ma 2 bloków, tylko jeden, to jej tekstura się kurczy — dodaj im wszystkim animację kucania”. Gdy nad głową jest lita skała już w następnym kaflu, robotnik, pobożny i rycerz płynnie (ok. 0,2 s) przechodzą w przysiad: uda do przodu, kolana zgięte, tułów pochylony, głowa uniesiona — chodzą i pracują w kucki i wstają, gdy wyjdą spod niskiego stropu. Dawniej rysunek postaci był zgniatany w pionie. Krzyż procesyjny pobożnego pochyla się do przodu, a płaszcz i pochwa rycerza kończą się nad posadzką.
- **Grafika rozgrywki — przegląd i poprawki (bez zmian interfejsu).** Użytkownik (20.10): wersja „idealna” grafiki, potem raport krytyki od najpoważniejszych punktów i ich wdrożenie; tu tylko świat, postacie, efekty i dłonie — HUD, menu i okna bez zmian. **Skała i światło:** skała rysowana jak kamień (bloki i ciosy zamiast słojów drewna), jedna paleta dla całej góry, czerwień tylko przy pomniku, lżejsza winieta, światło pomieszczeń nie przechodzi przez strop, rycina w pełnej rozdzielczości (`src/render/engrave.ts`, `src/nastawy/wyglad/rycina.ts`, `src/core/settings-store.ts`). **Lud:** napisy siedziby i celu nad głowami, nie na postaciach, z omijaniem się (`src/render/znaczniki.ts`); postacie przy siedzibie rozstawione obok siebie (`src/render/lud/rozstep.ts`); kamera idzie za grupą, w której coś się dzieje, płynnie (`ogniskoKamery` w `game.ts`, `KAMERA.grupaX/grupaY` w `src/nastawy/sterowanie.ts`); znaki stanu (szewron, płomień, krople) zamiast aureoli przy każdym wzmocnieniu — aureola tylko nad modlącym się pobożnym; postać schyla się w niskim korytarzu; jaśniejsza zbroja rycerza. **Krypta i pomnik:** łukowa nisza z klińców zamiast ceglanego zikkuratu (`src/render/rdzen.ts`); posąg tej samej wielkości co demon, rysy od pierwszego stanu, ubytki w sylwetce, rozpad na bryły, wyłom w sklepieniu, którym wychodzi demon; demon ciemniejszy, mniej komiksowy (`src/render/pomnik.ts`, `src/render/demon.ts`). **Rudy:** matowe żelazo i cienkie żyły złota (`src/render/zyly.ts`). **Efekty i moce:** słup światła Cudu, nić szeptu, aura szału, dusza ofiary, struga krwi do misy, rozprysk krwi i ciało w kałuży przy śmierci, ciemność wciągająca zabranego przez Patrzącego (zostaje lampka), Strażnicy Snu jako kamienne posągi tuszem, Patrzący jako mgła z oczami (`efekty.ts`, `oltarz.ts`, `trupy.ts`, `mrok.ts`, `straznicy.ts`); ruiny z wykruszonych murów, droga wiernych jako ryte znaki, liny w kolorze konopi. **Dłonie 3D:** palce o ~20% krótsze, rogowe ciemne szpony, wnętrze dłoni w tonie grzbietu, poza „hak” bez plątaniny, dłoń anielska z ciepłą skórą zamiast gipsu — wszystkie pięć arkuszy wyrenderowane od nowa (`scripts/dlon/model.html`, `renderuj.mjs`); dłoń z otchłani przebija posadzkę, anielska schodzi świecącą szczeliną, krew kapie na ołtarz, słabsza poświata. **Walka z demonem:** demon czeka na ziemi, gdy dłoń ciska rycerza (dawniej szybował za nim pod strop), kamera obejmuje lot, rycerz widoczny przed tarczą z dłoni, tarcza jako czerwona łuna, ściana gruzu z kamieni, bruzdy szponów w stropie (`src/sim/boss.ts`, `src/render/dlon-demona.ts`). Testy 12/12
- **Głos odmowy bez opóźnienia** (`src/core/glos-odmowy.ts`, nowe liczby `mowaOd` i `pustePonizej` w `GLOS_RYCERZA` i `GLOS_POBOZNEGO`). Użytkownik (21.10): „przy niektórych kwestiach jest delay, zanim coś powie jednostka (mimo że nagrania delayu nie posiadają), często się to zacina i czasami zwyczajnie nie działa”. Pomiar nagrań pobożnego: przed słowami siedzi 0,5–0,7 s cichego szumu, stuków i oddechu (w `part-02` ponad 2 s), a gra odcinała tylko to, co cichsze niż −45 dBFS, więc grała ten szum, zanim padło słowo. Teraz początek jest odcinany aż do pierwszego fragmentu nie cichszego niż 30 dB pod najgłośniejszym miejscem nagrania (`mowaOd: -30`) — postać odzywa się od razu (rycerz też, o kilka setnych sekundy szybciej). `part-01.mp3` pobożnego jest pusty (najgłośniejsze miejsce −68 dBFS, sama cisza): grał milczenie przez 2,2 s i przez ten czas nikt inny nie mógł odmówić na głos — nagranie cichsze niż −50 dBFS (`pustePonizej`) jest teraz pomijane.
- **Pobożny odmawia na głos** (`src/core/glos-odmowy.ts`, `Gesty.glosOdmowy`, liczby `GLOS_POBOZNEGO` w `src/nastawy/dzwiek.ts`). Użytkownik (21.10) wgrał 11 nagrań do `gra222/dzwieki/odmowy/pobozny/`: „zaimplementuj je w analogiczny sposób jak są zrobione do rycerza”. Pobożny mówi je przy tych samych odmowach co rycerz (powód zaczyna się od „nie dojdę” albo „tam ”), z tym samym wyrównaniem głośności, odcinaniem ciszy i falami przy dymku. Wszystkie 11 nagrań jest na razie tak samo częstych (9,09% każde) — rzadsze to numer pliku przeniesiony do nowej grupy w `GLOS_POBOZNEGO.rzadkosc`. Naraz mówi jeden: pobożny nie wchodzi w słowo rycerzowi i odwrotnie. Głos rycerza przeszedł z `glos-rycerza.ts` do wspólnego `glos-odmowy.ts` (`Gesty.glosRycerza` → `Gesty.glosOdmowy('rycerz' | 'pobozny')`); brzmi tak samo jak wcześniej.
- **Kursor większy i drugi przy kliknięciu** (`src/core/kursor.ts`, `KURSOR` w `src/nastawy/ekran.ts`). Użytkownik (19.10): „powiększ subtelnie kursor, dodatkowo dodałem drugi kursor kursor2, który ma być widoczny przy kliknięciu”. Rękawica ma teraz 40 px zamiast 32, a póki przycisk myszy jest wciśnięty, widać `obrazy/kursor2.png` (palec wciska; nawet najkrótsze kliknięcie pokazuje ją przez 120 ms). Kursora przeglądarki większego niż 32 px Chrome i Firefox nie pokazują przy krawędzi okna (zamieniają na strzałkę — na dole gry są medaliony i przyciski), więc rękawicę rysuje teraz sama gra: obrazek w osobnej warstwie nad wszystkim, przesuwany za myszką, a systemowa strzałka chowa się dopiero, gdy rękawica stoi pod myszką (na dotyku jej nie ma). Oba obrazki gra sama przycina do rękawicy i zmniejsza do tej samej wielkości; czubek palca każdego trafia w punkt myszy, więc przy kliknięciu palec nie skacze.
- **Kursor — stalowa rękawica** (`src/core/kursor.ts`, liczby `KURSOR` w `src/nastawy/ekran.ts`). Użytkownik (19.10) wgrał `obrazy/kursor1.png`: „dodaj go jako kursor do gry, póki co jedyny kursor”. Przy starcie gra zmniejsza obrazek (357×383) do 32 px na dłuższym boku i do podwójnej gęstości na ekrany o gęstych pikselach (przeglądarka sama wybiera wersję), a punkt kliknięcia to czubek palca. Kursor jest założony na cały dokument, więc ma go każdy ekran, płótno gry i film intro; przedtem gra żadnego kursora nie ustawiała (była zwykła strzałka). Więcej niż 32 px nie ma sensu: Chrome większy kursor chowa przy krawędzi okna. Obrazek jest wbudowany w plik HTML jako data:. Panel dewelopera i strona obserwatorium (poza oknami gry) zostają przy swoich kursorach.
- **Usunięte „dotknij, aby się obudzić”** (`src/app/screens/ladowanie.ts`). Użytkownik (19.10): „usuń stary system, w którym trzeba kliknąć spację, żeby przejść do menu, i zastąp to intrem”. Ekran ładowania na nic już nie czeka — nie ma `LADOWANIE.czekajNaDotyk` ani napisu „dotknij, aby się obudzić”; po ładowaniu i intro gra sama idzie do menu, także gdy filmu nie da się odtworzyć. Pełny ekran (dawniej przy „obudzeniu”) włącza się przy pierwszym klawiszu albo kliknięciu w ogóle (`App.obudzDzwiek`), razem z dźwiękiem; okna obserwatorium pełnego ekranu nie włączają. Film startuje od razu wyciszony (jest bez dźwięku), więc żadna przeglądarka nie każe na niego czekać.
- **Intro rusza od razu** (`src/app/screens/intro.ts`). Użytkownik (19.10, z nagraniem): „intro nie uruchamia się od razu, pierwsze trzeba kliknąć spację, a intro ma wejść momentalnie”. Film startuje teraz w chwili otwarcia gry, bez „dotknij, aby się obudzić” — leży nad płótnem jako osobna warstwa strony (przeglądarka gra go sama, więc ładowanie pod spodem go nie zacina), a ekran ładowania robi swoje pod nim. Po końcu filmu albo spacji/Esc gra idzie prosto do menu (jeśli coś jeszcze się ładuje — najpierw dokończy). Film bez dźwięku przeglądarka puszcza bez gestu gracza; muzyka rusza przy pierwszym klawiszu albo kliknięciu, a spacja pomijająca intro włącza też pełny ekran, jak dawne „dotknij, aby się obudzić”.
- **Intro przed menu** (`src/app/screens/intro.ts`, liczby `INTRO` w `src/nastawy/ekran.ts`). Po ekranie ładowania leci film `filmy/intro.mp4` (wgrany przez użytkownika), dopiero po nim menu. Klatki filmu idą na płótno gry w jego proporcjach (reszta czarna), a na dole przez cały film stoi mały znaczek „spacja – pomiń”; spacja albo Esc (na telefonie „wstecz”) pomija intro z krótkim wygaszeniem. Film jest wbudowany w plik HTML jako data: (`scripts/inline.mjs` przerywa teraz budowę także, gdy nagranie albo film wyjdzie jako osobny plik). Gdy przeglądarka nie umie filmu odtworzyć (błąd, brak kodeka) albo nie ruszy w 4 s — gra sama przechodzi do menu. Okno obserwatorium intro nie puszcza.
- **Etap 5b — dłoń z otchłani pomaga demonowi** (`src/sim/dlon-demona.ts`, rysunek `src/render/dlon-demona.ts`, liczby `DLON.demon` w `src/nastawy/dlon.ts`). Decyzje użytkownika (18.10): dłoń chwyta rycerza i podrzuca go wysoko, zasłania demona i może zawalić szyb, żeby na chwilę odciąć demona od ludu; „każda akcja tej ręki ma mieć inną animację, nie opierać się na zaciskaniu pięści”. W walce z demonem dłoń co kilka sekund robi jedną z trzech rzeczy (tę, która ma sens, nie tę samą dwa razy z rzędu). Każda ma **własne klatki z modelu 3D** — model dłoni dostał osobne zgięcie każdego stawu, przeprost do tyłu, rozstaw palców i obrót (`scripts/dlon/model.html`, `scripts/dlon/renderuj.mjs rzut | tarcza | zawal` → `src/grafiki/dlon/dlon-rzut.webp`, `dlon-tarcza.webp`, `dlon-zawal.webp`). **Rzut:** obok rycerza pęka podłoga, z rysy bije czerwień, wyrasta dłoń, obejmuje go palcami jak naczynie (nie pięścią), podnosi, bierze zamach w tył i ciska nim w górę i w bok — palce rozwierają się gwałtownie, odgięte do tyłu (świst). Rycerz koziołkuje ze smugami pędu, uderza o strop (pył, odłamki), spada (głuchy łoskot) — traci 10% życia i leży ogłuszony 2,5 s, a nad głową krążą gwiazdki. **Tarcza:** przed demonem wyrasta z podłogi otwarta dłoń, wnętrzem do widza, palce rozczapierzone jak mur, drży z wysiłku; przez 5 s demona nic nie rani — cios odbija się od dłoni (iskry, fala na wnętrzu dłoni, palce drgają, tępe plaśnięcie) i odrzuca rycerza; demon czeka za nią. **Zawał:** gdy rycerz idzie na demona z daleka, strop między nimi pęka (pył, odłamki), przebijają się szpony zagięte w hak (dłoń od wnętrza), drą skałę szarpnięciami, płaskie uderzenie — i kolumna stropu spada lawiną głazów (łoskot); zostaje ściana gruzu z żarzącymi się szczelinami. Rycerz staje, gdy przed nim sypie się strop; demon za ścianą nie przechodzi na drugą stronę i zrasta się 3 razy szybciej. Po 15 s gruz pęka i osypuje się sam (robotnicy mogą go rozkuć wcześniej). Dłoń wychodzi z podłogi albo ze stropu cała — w skale znika tylko przedramię, a przez wyłom widać poszarpaną krawędź skały. Gdy demon kona, dłoń puszcza i zapada się. Tablice atlasu „Rzut rycerzem”, „Tarcza z dłoni” i „Zawał stropu” z animowanymi rycinami (te same klatki co w grze). Narzędzia dewelopera: wiersz „Dłoń przy demonie” — rzut, tarcza, zawał. Zwykła dłoń z otchłani (po ludzi i po linę) w czasie walki z demonem nie przychodzi. W próbie bez przeglądarki bot wygrywa 8 z 8 w 13,8–15,7 min, nikt nie umiera z głodu; walka z demonem trwa 18–31 s (dawniej 12–14 s), a dłoń robi w niej 1–2 akcje
- **Lepsze wnętrze i grzbiet dłoni z otchłani** (prośba użytkownika: „przód i rewers ręki wyglądają słabo i nierealistycznie” — kiedyś wnętrza dłoni nie było widać, teraz pokazuje je tarcza i zawał). Model 3D (`scripts/dlon/model.html`): **wnętrze** — linie dłoni (serca, głowy, życia) lekko falujące, dwie bransolety na nadgarstku, mięsiste poduszki pod palcami i na członach palców, podwójne bruzdy zgięć przy każdym stawie, płytkie zagłębienie pośrodku, ścięgna na nadgarstku; skóra wnętrza jaśniejsza i cieplejsza niż grzbiet, bez plam, z brudem w liniach, a w zagłębieniu półmrok zamiast czerni. **Grzbiet** — żyły ciągłe i sine (wcześniej wyglądały jak przerywane kreski), kostki i stawy palców ciemniejsze, sinoczerwone, ze zmarszczkami skóry, wyraźniejsze ścięgna, fałdy skóry nad nadgarstkiem. Wszystkie arkusze dłoni wyrenderowane od nowa (`dlon-z-otchlani`, `dlon-rzut`, `dlon-tarcza`, `dlon-zawal`, `dlon-anielska`).
- **Etap 5a — Wielki Pomnik demona i wygrana po pokonaniu demona** (`src/sim/pomnik.ts`, rysunek `src/render/pomnik.ts` i `src/render/demon.ts`, liczby `src/nastawy/pomnik.ts`). Decyzje użytkownika (18.10): pomnik przedstawia demona; 3 stany pękania; koniec gry to pokonanie bossa ze stosowną animacją przy ostatnim uderzeniu (w przyszłości przerywnik filmowy). Na dnie, w komorze pod kryptą — tam, gdzie był rdzeń (kafli rdzenia już nie ma) — na cokole z wyrytymi znakami kuca olbrzymi kamienny demon zakuty w łańcuchy: rogi, skrzydła złożone jak płaszcz, łapy na kolanach. Widać go zawsze, także w ciemności, z czerwoną poświatą w piersi. Modlitwa pobożnych w krypcie kruszy go tym samym rytuałem co dawniej skorupę (5 pełnych odmodleń = 100%), a skorupa już się nie otwiera i nikt nie schodzi „do rdzenia”. **Stany:** przy 20% biegną po nim rysy, przy 45% odpadają kawałki (utrącony róg, wyszczerbione skrzydło, bark i udo, odłamki u stóp), przy 70% rysy żarzą się czerwono od środka, a oczy się tlą; każde pęknięcie to błysk, drgnięcie, sypiący się pył i spadające odłamki, głuchy trzask kamienia — i wychodzi fala Strażników Snu (20, 45, 70%). **Rozpad (100%):** posąg drży coraz mocniej, rysy płoną, łańcuchy pękają, kamień rozlatuje się na kawałki w błysku i obłoku pyłu (łoskot spadających kamieni), zostaje kopiec gruzu z żarem w szczelinach — kamera jedzie tam sama. **Demon:** z gruzu wstaje żywy demon (skóra jak żar pod popiołem, płonące oczy, rozpostarte skrzydła, ryk z czerwonym błyskiem), a z nim ostatni Strażnicy; przenika skałę i idzie do krypty. Walczy jak Śniący Kamień (500 życia, rani go tylko rycerz, zasypuje drogę wiernych, słabnie przy modlitwie), na pasku fali „pokonaj demona — będziesz wolny”. **Ostatnie uderzenie:** demon nie pada od razu — czas na ekranie zwalnia do ¼, kamera jedzie do niego, błysk ciosu, brzęk ostrza i dzwony; demona odrzuca w tył, po ciele rozchodzą się rysy złotego światła, pada na kolana, a potem rozsadza go od środka: rozbłysk na cały ekran, fala światła po krypcie, kawałki rozlatują się w popiół i gasnące iskry. Dopiero wtedy koniec gry — Uwolnienie („Uwolnili cię: skruszyli Wielki Pomnik, a demon, który w nim spał, padł”). Teksty gry, ostrzeżenia, podpowiedzi, wyrok i atlas mówią o krypcie i pomniku zamiast o rdzeniu i skorupie; tablice atlasu „Wielki Pomnik” (posąg przechodzi kolejne stany), „Demon z pomnika” (wstaje z gruzu) i „Ostatnie uderzenie” (rozpada się w świetle). Narzędzia dewelopera: „pęknij pomnik” i „rozbij pomnik”. Test `alpha-0.2/scripts/test-pomnika.mjs` (zamiast testu skorupy): 12/12 — trzy stany, rozpad, demon na gruzach, ostatnie uderzenie i Uwolnienie. W próbie bez przeglądarki bot wygrywa 8 z 8 w 13,6–15,6 min, nikt nie umiera z głodu; demon pada po 12–14 s walki (dłoń z otchłani pomoże mu w 5b)
- **Bez wstęgi „Droga do wolności”** (decyzja użytkownika: „jest bez sensu”) — zniknęła z rogu płyty razem z linią „teraz:”; tablica atlasu „Droga do wolności” zostaje i opisuje nowy cel

## Alpha 0.1 (komputer)
- **Rycerz odmawia na głos** (prośba użytkownika — nagrania w `alpha-0.1/gra222/dzwieki/odmowy/rycerz/`, kod `src/core/glos-rycerza.ts` i `Gesty.glosRycerza`, szanse `GLOS_RYCERZA` w `src/nastawy/dzwiek.ts`). Gdy rycerzowi każesz iść tam, gdzie nie dojdzie („nie dojdę tam — nie ma drogi”, „tam nie ma na czym stanąć”, „tam jest lita skała”…), od razu przy rozkazie albo gdy zrezygnuje w drodze, mówi jedno z 11 nagrań, tuż po głuchym stuku odmowy. Nagranie losuje się według rzadkości: **pospolite** 02, 04, 06, 08 — po 17%; **rzadsze** 10, 12, 14 — po 8%; **bardzo rzadkie** 15, 17, 19 — po 2,5%; **ekstremalnie rzadkie** 20 — 0,5%. Gra sama odcina ciszę z brzegów nagrań (rycerz odpowiada od razu) i wyrównuje ich głośność (ciche nagrania były do 14 dB cichsze od głośnych). Głos słychać z tej strony ekranu, po której stoi rycerz, z odrobiną pogłosu jaskini; naraz mówi jeden, a póki mówi, następna odmowa idzie bez głosu. Wyłącza go przełącznik efektów, a ścisza suwak głośności; po odsłuchu (prośba użytkownika) głos jest odrobinę cichszy — `GLOS_RYCERZA.glosnosc` 0,7 zamiast 0,9. **Animacja:** póki mówi, przed jego twarzą, pod dymkiem odmowy, biją trzy złote łuki fal, jaśniejsze w głośniejszych miejscach nagrania. Nowy plik .mp3 dorzucony do folderu sam trafia do gry (jako pospolity)
- **Tryb deweloperski: „+10 żelaza” i „+10 złota”** w narzędziach panelu (prośba użytkownika — do prób kuźni i warsztatu); w podsumowaniu panelu widać też, ile jest żelaza i złota
- **Etap 4 — dwie dłonie.** Decyzje użytkownika (18.10): przecięcie liny tylko w Koszmarze (w Alphie Koszmar jest zawsze, więc w praktyce w każdej grze); dłoń anielska przychodzi sama i daje dar za darmo, który sama wybiera; podkop wykuwa kawałek drogi wiernych; relikwiarz krwi przeniesiony z Remake v2
- **Dłoń z otchłani tnie linę wiadra** (`src/sim/lina-wiadra.ts`, `src/sim/dlon.ts`, rysunek `src/render/wiadro.ts` i `src/render/dlon.ts`, liczby `DLON.lina` i `WIADRO.ciecie`, `WIADRO.naprawa`). Najwcześniej po 5 minutach, najwyżej 3 razy w partii, z ciszą 6 minut po każdym razie. Spod podłogi sali, tuż przy wiadrze, wznosi się dłoń obok liny i czeka z rozwartymi szponami, aż wiadro zjedzie do sali. Potem jednym zamachem przecina linę pazurem, nie chwyta jej (uwaga użytkownika): szpony lekko zakrzywione, w miejscu cięcia trzy jasne smugi pazurów, błysk i fruwające włókna; dłoń cofa się otwarta. Zjeżdżające wiadro spada, koziołkując, i roztrzaskuje się: rozrzucone klepki, obręcze, rozsypane bochny i pył. Połowa jedzenia przepada, reszta leży i da się ją zjeść. Stojące wiadro zostaje bez liny. Górny kawałek liny podskakuje i dynda ze strzępami na końcu, dolny leży zwinięty na dnie. Póki lina jest przecięta, nic nie zjeżdża, także Nakarm. Cud rzucony przy wiadrze, zanim pazur przetnie linę, odpędza dłoń. Chwytanie samotnych zostaje, jak było
- **„Napraw linę wiadra”** — przycisk przy medalionach (czerwona poświata pulsuje, póki nikt nie idzie) i na karcie postaci; kółko podpowiedzi wskazuje przeciętą linę. Zaznaczony (a gdy nikogo nie zaznaczono — najbliższy, który dojdzie) idzie pod szyb, chwyta zwisający koniec i wspina się po nim. Potem wisi i skleja linę: dalszą ręką trzyma się nad głową, nogą oplata linę, bliższą owija i wiąże oba kawałki, a pod dłonią rośnie supeł. Lina się napina, drży i uspokaja, a on zsuwa się na dno. Zaraz z góry zjeżdża nowe wiadro z resztkami rozsypanego jedzenia. Skleja jeden naraz. Bot posyła najbliższego kilka sekund po cięciu
- **Dłoń anielska** (`src/sim/aniol.ts`, `src/render/aniol.ts`, liczby `src/nastawy/aniol.ts`). Przychodzi sama, najwcześniej po 4 minutach, najwyżej 4 razy w partii, z ciszą 5 minut. Z górnego brzegu płyty, przez skałę, sączy się słup złotego światła z pyłem, a w nim schodzi jasna dłoń palcami w dół. To ten sam model 3D co dłoń z otchłani, w jasnej wersji: ciepła skóra bez żył, krótkie paznokcie zamiast szponów, złota poświata, ramię roztapia się w świetle (`scripts/dlon/renderuj.mjs aniol` → `src/grafiki/dlon/dlon-anielska.webp`). Dar wybiera sama, za darmo. **Podkop:** opuszki suną po drodze wiernych i kruszą 14 kolejnych kafli, każdy w złotym błysku; droga idzie schodami, więc nikt nie utknie, a ruda trafia do liczników. **Dar ludzi:** w złożonych palcach niesie nowego robotnika, opuszcza go przy ołtarzu, otwiera dłoń, rozbłysk — robotnik stoi; póki ludu jest mniej niż 9. Od 7 głów poluje Ten, który patrzy, więc dar ma swoją cenę. **Dar krwi:** dłoń otwiera się nad ołtarzem, a z niej struga krwi płynie łukiem do ampułki relikwiarza (45 krwi). Potem dłoń wraca w światło
- **Relikwiarz krwi z Remake v2** (`src/render/relikwiarz.ts`) zamiast czerwonej rysy pod płytą: złota gotycka oprawa, szklana ampułka z krwią, granaty żarzą się, gdy krwi przybywa, pełna ampułka pulsuje. Obok napis „krew 80 z 150”, pod nim „płynie z każdej śmierci”, „za mało na rytuał (15)” albo „pełna — nadmiar przepada”. Atlas: rycina relikwiarza na tablicy „Krew” (gdy nie wczyta się fresk)
- Atlas: tablice „Przecięta lina” (dłoń tnie, wiadro spada, robotnik wspina się i skleja) i „Dłoń anielska” (słup światła, dłoń schodzi nad robotnikiem). Narzędzia dewelopera: dłoń „po linę” i „anielska”. W próbie bez przeglądarki bot wygrywa 8 z 8 w 13,5–15,1 min, nikt nie umiera z głodu; linę przecięto w 5 partiach i za każdym razem bot ją skleił. Etap 4 jest skończony
- **Etap 3f — zbroja na rycerzu** (`src/sim/zbroja.ts`, liczby w `src/nastawy/zbroja.ts`; rysunek: `src/render/lud/rycerz.ts`, `helm.ts`, `ruch.ts`, `src/render/pomieszczenia.ts`). Decyzje użytkownika: **rycerz zaczyna w kolczudze, z mieczem i w płaszczu** — życie i siła jak dotąd, a każda założona część coś dokłada; **po części idzie sam, gdy nie ma fali** Strażników. Kuźnia wykuwa części i odkłada je na wieszak (na wieszaku wisi to, czego nikt nie nosi). Gdy coś tam wisi, nie trwa fala, rycerz nie ma rozkazu i jest syty, idzie do kuźni, staje pod wieszakiem i zakłada część po części; potem wraca na wartę. Można go też posłać: zaznacz rycerza i wskaż kuźnię („załóż zbroję z wieszaka (2 części)”; gdy nic nie wisi — odmowa „nie ma części na wieszaku”). **Premie** (tylko rycerz): hełm — życie +15%, naramienniki — siła +15%, napierśnik — życie +25%, nakolanniki — szybkość +10%, tarcza — rany od Strażników, bossa i w walce −20%. Po założeniu części, która daje życie, rana się nie powiększa — życie rośnie o tyle, o ile urosło największe. **Animacja:** miecz idzie do pochwy, rycerz sięga po część na wieszaku przed sobą, zdejmuje ją oburącz, niesie na miejsce (hełm na głowę, naramienniki na barki, napierśnik na pierś, nakolanniki zapina klęcząc, tarczę wsuwa na ramię) i dopasowuje drobnymi szarpnięciami; gdy siądzie — błysk z promieniami i złoty podpis „hełm: życie +15%”, a w kronice „Rycerz założył hełm — życie +15%.”. **Rysunek:** bez hełmu rycerz chodzi w kolczym kapturze z odsłoniętą twarzą; dochodzą hełm (garnczkowy albo z nosalem), naramienniki (czasza i dwie lamy z nitami), napierśnik na wapenroku (z krzyżem malowanym na blasze, lamami u dołu i rzemieniem przez bark), nakolanniki i tarcza. Na karcie postaci wiersz „zbroja z kuźni” (bez aureoli — zbroję widać). Co nosi, idzie do zapisu (`VERSION` bez zmian — starszy zapis wczytuje rycerza bez części, a wykute czekają na wieszaku)
- **Atlas:** nowe tablice „Zbroja rycerza” (rycerz zakłada części z wieszaka po kolei, każda błyska) i „Warstwy góry” (przekrój: dwa otwory — światło i wiadro — sala z ołtarzem, czapa skały, trzy warstwy z żelazem, jaskiniami ze złotem i ruiną, rama, krypta, pulsujący rdzeń). Tablice „Kuźnia”, „Role ludu”, „Drużyna i rozkazy” i rozdział samouczka „Pomieszczenia” mówią o zbroi. Złoto to też żółte znaczki „Ag” ze szkicu. **Etap 3 jest skończony**
- **Etap 3e — ruiny z zabytkami** (`src/sim/ruiny.ts`, `src/sim/zabytki.ts`, `src/render/ruiny.ts`, liczby w `src/nastawy/zabytki.ts`). W środkowej warstwie góry leżą 1–2 zawalone budowle, zamurowane w skale: **kaplica** (mury z ciosów, półkoliste sklepienie z wyłomem, arkada z filarami i łukami, zamurowany portal, gruz i zwalona belka), **stara kopalnia** (chodnik z odrzwiami z belek, szyny, porzucony wózek, zawał w środku) albo **kawałek miasta** (dwa kamienne domy z dachami, ulica pod łukiem bramy, jeden dom z zawalonym dachem). Mur z ciosów kuje się jak skała; wykuty znika z rysunku. W każdej ruinie leży **zabytek** — w ciemności czasem błyśnie. Kto z ludu przy nim stanie, odkrywa go: ze sklepienia sypie się kurz, zabytek rozbłyskuje, z wnętrza bije światło i zabytek unosi się nad posadzką; po chwili świat staje i pokazuje kartę **„Weź” albo „Zostaw”** (kamera jedzie do zabytku). **Weź** — premia i kara dla całego ludu, na zawsze, a sen w sypialni kary nie zdejmuje (decyzje użytkownika): zabytek leci łukiem do rąk odkrywcy, ten unosi go nad głowę, błysk — i od niego rozchodzi się fala światła, iskry lecą do każdego z ludu, a na głowach zapalają się aureole (jasna — premia, czerwona — kara; opis na karcie postaci). **Zostaw** — zabytek opada na posadzkę, światło gaśnie, idzie szary dym, zostaje szary, zgaszony kształt. Zabytki (cztery z planu): **relikwiarz świętego** — modlitwa o 35% mocniejsza, kucie o 25% wolniejsze; **miecz krzyżowca** — rycerz bije o 45% mocniej, ale Ten, który patrzy, wraca prawie dwa razy szybciej i poluje też na małą drużynę; **kielich** — rany goją się o 80% szybciej, głód rośnie o 22% szybciej; **księga** — modlitwa daje o 30% więcej wiary, szaleństwo głębi przychodzi 2,5 raza częściej i mija dwa razy wolniej. Tablice atlasu „Ruiny” i „Zabytki” z rycinami. Test świata sprawdza ruiny na 100 mapach. Nowa góra — `VERSION = 4`, stare zapisy się nie wczytają. Bot zabytki na razie zostawia (z mieczem Patrzący zabierał mu robotników) — ważyć je nauczy się w etapie 5
- **Lina musi być uczepiona skały — i to jedyny warunek** (decyzje użytkownika 18.10: „lina zawsze musi w końcowym punkcie do czegoś przylegać, nie może się trzymać powietrza” i „to ma być jedyny warunek stawiania liny, każdy inny usuń”). Dotykasz miejsca, gdzie ma wisieć hak (albo przeciągasz w górę). Jeśli przy nim jest skała — strop tuż nad, krawędź półki obok albo ściana — lina spada z haka aż do podłogi; jeśli nie, obrys jest czerwony („lina nie ma się czego uczepić”). Wskazana skała to strop — lina zawiśnie tuż pod nią. Zniknęły dawne warunki: „tylko tam, gdzie inaczej się nie wejdzie”, start tam, gdzie stoi lud, półka u góry i długość 2–16. Zostało tylko to, że lina nie przechodzi przez skałę, i cena (5 za darmo, potem 10 krwi). **Rysunek:** hak jest wbity w skałę tam, gdzie lina się uczepiła — przy krawędzi półki to kołek w półce tuż przy brzegu, a lina idzie przez brzeg i zwisa wzdłuż jej ściany; pod stropem płytka w stropie; przy ścianie kołek w ścianie. Liny na zakrętach drogi wiernych też: odcinek, którego górny koniec nie ma się czego uczepić, rośnie w górę, aż sięgnie skały (na 12 mapach każda lina uczepiona i z dna da się wrócić do sali)
- **Lina zamiast drabiny** (decyzja użytkownika 18.10: „zmień drabinę na linę, usuń możliwość stawiania jej jednostkom, niech gracz ma możliwość stawiania jej, ma ona być darmowa przez pierwsze 5 użyć, potem kosztować krew”). Szablon „lina” (dawniej „drabina”) przeciągasz jak dotąd: w górę od miejsca, gdzie stoi lud, do półki, i tylko tam, gdzie inaczej się nie wejdzie. Po puszczeniu lina wisi od razu — robotnicy jej nie budują (zniknął rozkaz „buduj drabinę”). **5 pierwszych lin jest za darmo, każda następna kosztuje 10 krwi**; podpis pod liną mówi, ile zostało darmowych albo ile kosztuje, a gdy krwi nie starczy, obrys jest czerwony. **Animacja:** z żelaznego haka wbitego w skałę spada zwój i rozwija się w dół, spod haka sypie się pył, przy podłodze wzbija się obłoczek, a lina chwilę się kołysze i uspokaja; na dole leży zwój. Lina jest skręcona z konopi, z węzłami na chwyt co kafel. Kto jest na linie (nie na podłodze pod nią), wspina się ręka za ręką. **Na zakrętach drogi wiernych lina spada sama** (decyzja użytkownika), gdy zakręt jest wykopany — za darmo i bez robotników (dawniej dobijali tam szczeble). Tablica atlasu „Lina” z nową ryciną; atlas, samouczek i podpowiedzi mówią o linie. Stare zapisy: szczeble wczytują się jako liny
- **Jedno wiadro** (decyzja użytkownika: „wiadro ma mieć tylko jeden punkt, w którym spada”; wiadra nie mają się pojawiać losowo, np. w jaskiniach). Wiadro zjeżdża już tylko węższym otworem, na dno kolumny pod nim — do sali. Nie zjeżdża do grup w głębi ani do odciętych (zniknęły limit wiader, pierwszeństwo dla odciętych i wiadra „zapomniane”). Pod wiadrem podłoga sali nie jest z kamienia: kto wykopie tam dziurę, sprowadzi wiadro niżej (zjeżdża dalej, gdy pod nim zniknie dno). Ryt **Nakarm** dosypuje jedzenie do tego samego wiadra, szybem — miejsce dotknięcia nie ma znaczenia. Złota kreska drogi wiernych omija kolumnę pod wiadrem
- **Szczeble na zakrętach drogi wiernych** (`src/sim/pielgrzymka.ts`: `szczebleDrogi`, `dobijajSzczeble`). Skoro jedzenie jest tylko w sali, z głębi trzeba móc wrócić. Plan drogi liczy na wykopanej „w wyobraźni” drodze, gdzie pod górę nie da się wejść (zakręt — dwa stopnie naraz), i tam wyznacza szczeble (18–71 na mapę). Robotnik, który stanie przy wykopanym zakręcie, dobija szczebel — ta sama drabina, błysk i pył co przy drabinach z planu. Kopacze, warta i pobożni wracają drogą wiernych do wiadra
- **Podłogi pod drogą wiernych nikt z ludu nie kuje** (`podDroga` w `src/sim/droga.ts`; kucie, szukanie drogi z kopaniem i rozkaz „kop tam” — odmowa „to podłoga drogi wiernych”). Rycerz, idąc na przełaj, wykuł złoto spod stopnia, droga się urwała i cała drużyna umarła z głodu w krypcie
- **Kurier najada się przed drogą.** Robotnik, który bierze z wiadra jedzenie dla warty, najpierw sam je do syta (`LUD.kurierNajadaOd`) — z jedzeniem pod rdzeń i z powrotem idzie się kilkaset kafli, a wracał głodny i padał kilka kafli przed wiadrem
- W próbie bez przeglądarki bot wygrywa 8 z 8 w 12,7–17,0 min, nikt nie umiera z głodu (z ludu ginie jeden pobożny, od Strażnika). Na dodatkowych ziarnach 5–12: 14 z 16, bez głodu; dwie przegrane to boss, który zgniata obu pobożnych pod rdzeniem — dawniej bił najpierw robotników stojących w krypcie przy wiadrach, a teraz robotników tam nie ma (do etapu 5: rycerz musi bronić modlących się)
- **Etap 3d — ołtarz, rytuały i drabiny** (`src/sim/oltarz.ts`, `src/render/oltarz.ts`, `src/render/okno-oltarza.ts`, liczby w `src/nastawy/oltarz.ts`). **Mapa według szkicu Pawła:** z powierzchni do sali prowadzą dwa otwory — szerszy nad środkiem sali, przez który pada smuga światła dziennego (z pyłem w powietrzu, widać ją też w mroku), i węższy, 7 kafli na prawo, którym zjeżdża wiadro z jedzeniem; siedziba stoi teraz pod nim. Pod smugą światła od początku stoi **ołtarz**: kamienny kopczyk, mensa z misą i dwiema świecami, drewniany krzyż. Pod ołtarzem jest kamienny kopczyk (8 kafli w głąb), a podłoga sali jest z kamienia — nikt go nie podkopie ani nie przetnie dołem drogi do niego; w sali pobożni nie stawiają kapliczek, a zawał z karty wydarzenia jej nie zasypie. Wyjścia w głąb zostają na obu końcach sali. Stare zapisy Alphy się nie wczytają (nowa góra)
- **Okno ołtarza:** dotknięcie ołtarza otwiera kartę z rytuałami, ich ceną we krwi i jednym zdaniem skutku; czego nie da się teraz odprawić, jest przygaszone, z powodem na czerwono. Okno staje z boku, tak żeby nie zasłaniać ołtarza; czas biegnie dalej. Zaznaczeni, którym wskażesz ołtarz, idą do niego i zostają (pobożny modli się tuż przy nim); w oknie jest też „przywołaj pobożnego”. Rytuał odprawia pobożny stojący przy ołtarzu: klęczy (albo unosi księgę), aż skończy — gdy odejdzie albo zginie, rytuał przepada, a krew wraca. Krew zapłacona za rytuał spływa kroplą z licznika do misy, a krew z ofiary leci kroplą z misy do licznika; początek i koniec rytuału mają ciche akcenty dźwiękowe
- **Rytuały** (krew to paliwo — decyzja użytkownika), każdy z własną animacją: **modlitwa** (15 krwi, 15 s — od krzyża biją promienie, złote iskry płyną od klęczącego do krzyża, +30 wiary), **szał krwi** (30 krwi — krew spływa po krzyżu do misy, wokół ołtarza zapala się krąg czerwonych znaków, na koniec czerwona smuga leci do rycerza: przez minutę bije 1,6 raza mocniej i żarzy się czerwoną aurą; gdy rycerza brak — robotnik w hełmie), **wskrzeszenie** (100 krwi — wybierasz z listy poległych, których ciała jeszcze leżą; ciało blednie i rozsypuje się w iskry płynące do ołtarza, nad mensą unosi się ta sama postać, staje do pionu i odzyskuje barwę, a na koniec rozbłysk i stoi obok ołtarza), **ofiara krwi** (+25 krwi — krople z ręki pobożnego do misy; okaleczony, póki nie wyśpi się w sypialni) i **ofiara życia** (+40 krwi — krąg ciemnoczerwonych znaków i słup czerwonego światła; ostatniego pobożnego ołtarz nie przyjmie). „Okalecz się” i „ofiaruj” zniknęły z szeptów — są tylko przy ołtarzu
- **Drabiny** (decyzja użytkownika: tylko tam, gdzie inaczej się nie wejdzie). Nowy szablon „drabina”: przeciągasz w górę od miejsca, gdzie stoi lud, do półki (2–16 szczebli). Gdy na półkę da się dojść stopniami albo inną drabiną, obrys jest czerwony („tu da się wejść bez drabiny”). Budują ją zaznaczeni robotnicy, którym ją wskażesz: od dołu, szczebel po szczeblu, stojąc na tym, co już zbudowali — w takt młotka lecą wióry, a dobity szczebel sypie pyłem. Po gotowej drabinie każdy z ludu wchodzi i schodzi w obie strony (szukanie drogi i ruch ludu znają szczeble; na szczeblu się nie spada). Szczeble idą do zapisu
- **Sen w sypialni trwa ok. 60 s** (było 15 s) — decyzja użytkownika, żeby ofiara krwi nie była darmową pętlą krwi
- **Strażnicy i boss przy nowej mapie:** Strażnik nie wyłania się bliżej niż 8 kafli od kogoś z ludu, kto nie walczy, a Śniący Kamień wychodzi ze ściany po tej stronie, po której stoi rycerz — na nowej mapie wychodzili tuż przy pobożnych i bot przegrał 2 z 8 prób
- Tablice atlasu „Ołtarz”, „Modlitwa przy ołtarzu”, „Szał krwi”, „Wskrzeszenie”, „Ofiara krwi”, „Ofiara życia” i „Drabina” (ryciny z tym samym ołtarzem co w grze); rozdział samouczka „Ołtarz” (zaznacz pobożnych, dotknij ołtarza, wybierz modlitwę). Test świata sprawdza ołtarz, kamienny kopczyk, podłogę i oba otwory na 100 mapach. Bot rytuałów nie odprawia (etap 5); w próbie bez przeglądarki wygrywa 8 z 8 w 12,4–16,8 min, nikt nie umiera z głodu (na dodatkowych ziarnach 5–12: 16 z 16)
- **Głodny czeka na wiadro, które do niego zjeżdża.** Kto nie dojdzie do żadnego stojącego wiadra, a jedno właśnie zjeżdża tam, dokąd dojdzie, idzie pod nie i czeka, zamiast kuć dalej w dół. Na nowej mapie kopacz drogi wiernych schodził za zeskok, oddalał się od wiadra, które jechało właśnie do niego, i umierał z głodu kilka kafli niżej (na dodatkowych ziarnach 5 takich zgonów w 16 partiach, teraz żadnego)
- **Etap 3c — pomieszczenia** (`src/sim/pomieszczenia.ts`, `src/render/pomieszczenia.ts`, liczby w `src/nastawy/pomieszczenia.ts`). Pod płytą przycisk „wyznacz pomieszczenie” (klawisz B — drugi raz następny szablon), a u dołu płyty listwa szablonów: sypialnia (5×3), warsztat (4×3), kuźnia (4×3), korytarz i szyb. Pod kursorem widać obrys: złoty — wolno, czerwony — nie, z powodem („podłoga musi być płaska i lita”, „brak wejścia — z boku, na poziomie podłogi”, „pod złotą kreską drogi wiernych”, „tej skały nie da się ruszyć”). Pokój stoi na płaskiej, litej podłodze i ma wejście z boku, na poziomie podłogi albo o kafel wyżej lub niżej. Korytarz (2 kafle wysokości) i szyb (proste schody w dół — da się nimi wrócić) ciągnie się palcem od miejsca, gdzie stoi lud. Plan to podwójny, przerywany kontur z przekreślonymi kaflami, nazwą i licznikiem („plan: warsztat · 3/12”); prawy przycisk na planie go skreśla, Esc kończy planowanie
- **Plan kują tylko zaznaczeni robotnicy, którym go wskażesz** (decyzja użytkownika). Wolni robotnicy sami nic nie biorą, tylko jak dotąd noszą jedzenie. Kafel po kaflu, od wejścia w głąb; kując plan, robotnik sięga też nad głowę (wnętrze ma 3 kafle wysokości). Pobożny i rycerz wskazani na plan odmawiają („kują tylko robotnicy”). Najechanie kursorem z zaznaczonymi rozjaśnia plan albo pomieszczenie i mówi, co zrobią („kujcie ten plan”, „pracuj: krzyże ze złota”, „idźcie spać — sen zdejmie osłabienia”). Gotowe pomieszczenie wypełnia obłok pyłu, a wyposażenie opada na swoje miejsce
- **Warsztat:** robotnik wskazany na warsztat klęczy przy stole z młotkiem. Złoto topi się w tyglu (świeci), krzyż na stole złoci się z postępem, a w takt młotka sypią się złote iskry. Gotowy krzyż (1 złota, 10 s) rozbłyskuje i leci do licznika wiary (+12 wiary); licznik podbija liczbę po dolocie. Na półce stają gotowe krzyże. Bez złota nad warsztatem stoi „brak złota”
- **Kuźnia:** palenisko pod lewą ścianą (tli się, przy pracy bucha), kowadło na pniu z rozżarzoną częścią zbroi, iskry w takt młota. Kolejne części rycerza: hełm (3 żelaza), naramienniki (3), napierśnik (6), nakolanniki (3), tarcza (5). Gotowa błyska i unosi się nad kowadłem („hełm dla rycerza”), potem wisi na wieszaku. Części trafiają do zapisu; rycerz włoży je w etapie 3f
- **Sypialnia** (decyzja użytkownika: usuwa osłabienia). Każdy z ludu wskazany na sypialnię kładzie się na jednym z dwóch posłań, nad nim „z z z”, obok płonie świeca. Po 15 s snu (w 3d: 60 s) znika okaleczenie (po „okalecz się” — dotąd na zawsze) i zatrucie; czerwona aureola rozpływa się, a postać wstaje „wypoczęta”
- Tablice atlasu „Pomieszczenia”, „Warsztat”, „Kuźnia” i „Sypialnia” z rycinami; rozdział samouczka „Pomieszczenia” (palec wskazuje przycisk, miejsce na warsztat i każe wskazać plan robotnikom). Postęp pomieszczeń i zbroja idą do zapisu (starszy zapis — pusto). Bot ich jeszcze nie stawia (etap 5); próby botów bez zmian
- **Etap 3b — liczniki kruszców** (`src/sim/kruszce.ts`, `src/render/kruszce.ts`, liczby w `src/nastawy/kruszce.ts`). Nad płytą, obok wiary, krwi i jedzenia, stoją dwa nowe liczniki: żelazo (znaczek sztabki) i złoto (znaczek samorodka). Bez ekwipunku i bez noszenia: gdy ktoś z ludu rozbije kafel rudy, licznik od razu rośnie o 1. **Animacja:** w miejscu rozbitego kafla przy żelazie sypią się iskry, a przy złocie rozbłyska złota gwiazdka; z kafla wyskakuje okruch rudy i leci łukiem, ze smugą, do swojego licznika. Licznik podbija liczbę dopiero, gdy okruch doleci: liczba podskakuje i żarzy się, przy złocie błyska gwiazdka, z żelaza sypią się iskry, a do tego cichy brzęk (złoto dźwięczy jaśniej). Animacja idzie zegarem ekranu, więc pauza i tempo gry jej nie szarpią; przy „mniej ruchu” licznik rośnie od razu, bez lotu. Kronika sumuje urobek w jeden wpis („Robotnicy wykuli kruszec: +3 żelaza.”). Liczniki trafiają do zapisu, a starszy zapis Alphy wczytuje się z zerami. Kruszec idzie w 3c: żelazo na zbroję w kuźni, złoto na dewocjonalia w warsztacie
- **Kop żyłę.** Gdy zaznaczonemu robotnikowi wskażesz rudę, nie wykuwa jednego kafla, tylko całą kępę: po każdym kaflu bierze najbliższy odsłonięty kafel tej samej rudy, najdalej 10 kafli od wskazanego i najwyżej 40 kafli jednym rozkazem (`POLECENIA.zylaZasieg`, `zylaKafli`). W dół schodzi stopniami, najwyżej kafel niżej, niż stoi albo niż kafel dopiero co wykuty, a podłogi pod złotą kreską drogi wiernych nie rusza, żeby nie odciąć pobożnych. Gdy kępa się skończy, nad robotnikiem pojawia się „żyła wykuta” i zostaje na miejscu jak po „kop tam”. Bot jeszcze nie kopie rud (to etap 5)
- **Tablica atlasu „Kruszce”** (grupa „Czym płacisz i czym żyją”): skąd żelazo i złoto, jak je wykuć i na co pójdą. Odkrywa się przy pierwszej wykutej rudzie. Dopóki żelaza nie ma, a jakiś robotnik stoi bez rozkazu, podpowiedź zaznacza na mapie kółkiem najbliższą kępę rudy pod salą („żelazo”)
- **Podpowiedzi (kółka na mapie) po porządkach.** Z Alphy zniknęła stara rada „Pobożni biorą górę — szepnij »prorokuj«” z czasów wielu nacji: w Alphie lud jest jeden, szeptu „prorokuj” nie ma, a ta rada zasłaniała wszystkie inne, więc kółko zawsze stało na siedzibie. Teraz, póki lud nie uwierzy dość mocno, kółko na siedzibie mówi „zrób Cud przy siedzibie albo szepnij pobożnym »módl się«” (ta rada działała dotąd tylko dla nacji od 8 głów). Zniknęła też rada „spuść wiadro nad przedsionek rytem Nakarm”, bo w Alphie kto zszedł w głąb, dostaje wiadro tam, gdzie stoi
- Kronika: wpisy z tym samym kluczem znów się sumują. Wcześniej drugi identyczny wpis tylko odświeżał pierwszy, więc „postawili ci ołtarz”, „złożyli w ofierze” i szepty liczyły się do jednego
- **Etap 3a — góra według szkicu** (`src/sim/world.ts`: `generujWarstwy`, liczby `SWIAT.warstwy` w `src/nastawy/swiat.ts`). Góra jest odrobinę szersza (192 kafle zamiast 176). Pod powierzchnią leży czapa kamienia nie do ruszenia, a przez nią prowadzi szyb, którym z góry zjeżdża wiadro z jedzeniem, do jasnej sali z siedzibą na środku u góry. Niżej trzy warstwy: płytka (miękka skała, żyły żelaza), środkowa (zwykła skała, małe jaskinie, a pod ich dnem złoto) i głęboka (twarda skała). Dookoła stoi gruba rama nie do ruszenia. Rdzeń jest zawsze na środku u dołu, a nad nim krypta — szeroki, niski pas z płaską podłogą (na szkicu „pole” z rdzeniem). W krypcie modlą się pobożni, obok trzyma wartę rycerz, a przed falą Strażników jest dokąd odejść, bo końce krypty leżą poza ich zasięgiem. Wielkich sal i galerii nie ma: drogę w dół trzeba wykuć. Nowe kafle to miękka skała, twarda skała i złoto (ruda to teraz żelazo). Złoto oznacza też żółte znaczki „Ag” ze szkicu. Stare zapisy Alphy się nie wczytają
- **Kucie trwa** (`SWIAT.warstwy.kucie`). Lud kuje skałę 8 razy wolniej niż w Remake v2, gdzie robotnik wybijał kafel skały w 0,2 s, a droga do rdzenia była gotowa w minutę. Teraz miękka skała zajmuje ok. 0,8 s na kafel, zwykła 1,4 s, twarda 2,3 s, a droga pod rdzeń dwóm robotnikom — ok. 4,5 min. Postęp zostaje w kaflu (`world.kucie`), nie w kopaczu: odświeżony rozkaz, nowy zamiar ani drugi robotnik go nie zerują, a dwóch kuje jeden kafel razem. **Skała pęka pod kilofem** (`src/render/kucie.ts`): napoczęty kafel dostaje rysy biegnące od krawędzi ku środkowi, pod koniec odpryskują z niego okruchy, a tuż przed pęknięciem kafel drży
- **Jedzenie szybem i do odciętych** (`src/sim/wiadro.ts`). Zwykłe wiadro zjeżdża szybem do sali dla każdego, kto do niej dojdzie; gdy poprzednie jeszcze tam stoi, z góry do niego dosypują (najwyżej 40 porcji). Kto zszedł drogą wiernych w głąb, ten do sali już nie wróci, bo lud wchodzi pod górę najwyżej o stopień. Dlatego dostaje wiadro tam, gdzie stoi — także ponad limit pełnych wiader, gdy odcięci głodują. Wiadro, do którego nikt już nie dojdzie (zostało nad zejściem), po 20 s odjeżdża i nie zajmuje miejsca w limicie. Kto doszedł do wiadra, je do syta (do 4 porcji naraz). Wcześniej kopacz zjadał jedną porcję, wracał na czoło, schodził niżej i do tego wiadra już nie wracał
- **Droga wiernych stała** (`src/sim/pielgrzymka.ts`). Raz wyznaczona zostaje, póki da się nią iść i ją wykuć — także wtedy, gdy pielgrzymi są już w drodze. Wcześniej ich wyprawa przeliczała plan od zera i gotowa droga zamieniała się w nową, niewykopaną. Droga kończy się na dnie przedsionka, a nie na jego stropie z boku: wcześniej potrafiła się skończyć w kieszeni nad kryptą, za jednym kaflem skały, i rycerz nie miał gdzie stanąć na warcie. Sprostowanie do etapu 2: schody bez zeskoków nie wszędzie dadzą się przejść pod górę. Na zakręcie, gdzie zmieniają kierunek, trzeba by wejść o dwa kafle, a lud wchodzi o jeden — dlatego jedzenie zjeżdża do tych na dole
- W próbie bez przeglądarki bot wygrywa 8 z 8 partii w 12,2–16,4 min (na starej mapie 4 z 8). Nikt nie umiera z głodu. W trzech partiach Strażnicy zabijają w krypcie razem pięciu robotników
- **Etap 2 — rozkazy i odstępy.** Zamiast wstęgi ludu pod płytą stoją trzy medaliony z miniaturami robotnika, pobożnego i rycerza i z liczbą żywych (`src/render/druzyna.ts`). Dotknięcie medalionu zaznacza wszystkich z tej roli (drugie wiezie do nich kamerę), dotknięcie postaci na mapie zaznacza ją (Shift dokłada albo zdejmuje). Zaznaczeni mają złoty pierścień pod stopami i znak roli nad głową. Gdy ktoś jest zaznaczony, dotknięcie mapy to rozkaz „idź tam” (`src/sim/polecenia.ts`): postać idzie i trzyma tam posterunek (pobożny modli się, rycerz pilnuje), aż rozkaz odwołasz; grupa staje w szeregu co dwa kafle. Pobożny i rycerz idą tylko tam, dokąd prowadzi droga — inaczej odmawiają: kręcą głową, machają dłonią „nie” i rozkładają ręce (`src/render/lud/ruch.ts`), a w dymku nad głową mówią dlaczego („nie dojdę tam — nie ma drogi”, „tam jest lita skała”). Robotnik przekopuje się sam, a wskazana mu skała to „kop tam”. Obok medalionów: „kop drogę wiernych” (robotnicy kopią złotą kreskę — także dalszy jej kawałek, gdy do czoła nie dojdą), „odwołaj rozkaz”, „odznacz”. Cel rozkazu oznacza proporczyk (skałę — kilof, czoło drogi — złote strzałki), od zaznaczonych biegnie do niego przerywana nić, a w miejscu rozkazu rozchodzi się fala. Klawisze: A/S/D — role, G — kop drogę, V — odwołaj, Esc i prawy przycisk — odznacz. Robotnicy nie kopią już sami: bez rozkazu noszą jedzenie i odpoczywają przy obozie. Stojący z ludu rozstawiają się (nie stoją jeden w drugim), idący tuż za kimś dopasowują do niego krok, a szybszy go wyprzedza. Tablica atlasu „Drużyna i rozkazy”
- **Pobożni i rycerz nie kopią.** Pobożny nie schodzi pod rdzeń, póki droga wiernych nie jest wykopana (czeka przy obozie) — wcześniej wykuwał sobie szyby w dół, a rycerz i robotnicy z jedzeniem nie mieli jak za nim zejść ani wrócić. Pielgrzym, który spadnie z kreski do dołka bez wyjścia, wykuwa stopnie z powrotem na nią. Lud trzyma się krawędzi, przechodząc nad jednokaflową dziurą (wcześniej w nią wpadał)
- **Rycerz walczy z falą.** Rycerz idzie z pobożnymi na wartę pod rdzeń; bot posyła go pod rdzeń rozkazem, gdy fala Strażników trwa, a on stoi daleko
- **Skorupa pęka od środka** (`src/sim/rytual.ts`): kafel podłogi przedsionka puszcza dopiero z ostatnim pęknięciem. Wcześniej rysa była otwartym dołem pod modlącymi się — rycerz i robotnicy wpadali do niej i umierali z głodu
- **Wiadra tam, gdzie lud do nich dojdzie** (`src/sim/wiadro.ts`): wiadro zjeżdża tam, dokąd dojdzie najgłodniejszy z grupy, a grupa, która do żadnego wiadra nie dojdzie, dostaje pierwszeństwo. Wiadro zapomniane (stoi 2 minuty, nikogo w pobliżu) odjeżdża i zwalnia miejsce następnemu. Robotnik nie bierze już jedzenia dla kogoś, do kogo nie dojdzie, i nie niesie go na przełaj (schodził z półek na dno jaskini i nie wracał)
- **Bez starości** — stała drużyna się nie starzeje (wcześniej wszyscy umierali ze starości w 15.–17. minucie)
- **Droga wiernych w obie strony** (`PLAN_DROGI.dwukierunkowa`): plan drogi liczy się schodami — nigdzie nie zeskakuje się wyżej niż o kafel, więc kto zejdzie, ten wróci. Na obecnych mapach z wielkimi jaskiniami często się nie da (w pustej jaskini nie wykuje się schodów) — wtedy droga idzie jak dawniej, w dół; w pełni zadziała z nową mapą w etapie 3
- Rozkaz „kop drogę wiernych” sprawdza od razu, czy robotnik dojdzie do kreski (inaczej odmawia), a bot nie ponawia rozkazu temu, kto przed chwilą odmówił. W próbie bez przeglądarki bot wygrywa 4 z 8 partii (11,5–13,6 min); w pozostałych droga staje na czole, do którego robotnicy z dołu nie dochodzą — to naprawi droga schodami na nowej mapie
- **Etap 1 — stała drużyna.** Gra zaczyna się z 3 robotnikami, 2 pobożnymi i 1 rycerzem — i to cały lud na całą partię: skała nie wydaje już nowych postaci (zniknął przełącznik „ze skały” u góry ekranu, wydawanie co 15–20 s i osłabienie świeżo wyszłych), a w skale nie ma gniazd kamiennych rycerzy (ani żaru gniazd, ani szeptów „Przemyśl i kop” i „Kop losowo”, ani tuneli ku znakowi). Z talii zniknęły karty „Spisek rycerzy” (z buntem) i „Sen o kamiennych rycerzach”. Rycerz jest jeden, ale dużo silniejszy: życie ×12 i siła ×11 roli (dawniej ×4 i ×5), szybszy (×0,75 zamiast ×0,6). Na bossa idzie sam (`rycerzyNaBossa` = 1), a boss nie zapada już w ścianę i nie zdradza gniazd; bez walczących razą go pobożni księgami. Skorupa pęka już od modlitwy jednego pobożnego (tempo „normalne” przy dwóch), pod rdzeń idą obaj pobożni, a boss słabnie, gdy modlą się obaj. Przegrywasz, gdy zginie ostatni pobożny
- **Bez zawału od góry** (`src/sim/zawal.ts` usunięty). Góra nie zamyka się już za ludem: mapa się nie skraca, kamera widzi całą górę, wiadra zjeżdżają z samego szczytu, a ludzie z powierzchni schodzą normalnie. Zniknęła tablica atlasu „Zawał” i osiągnięcie „Bez powrotu”
- Atlas, samouczek, podpowiedzi i ekran końcowy mówią o stałej drużynie; osiągnięcia: zamiast „Kamiennej drużyny” — „Cała drużyna” (wygrana bez strat), „Mało grobów” to najwyżej jedna strata, „Ludna góra” — 8 postaci naraz. Rysunek zdrajcy (dawny bunt) został jako szał krwi rycerza — przyda się przy ołtarzu
- Test skorupy sam wykuwa drogę do przedsionka (drogę kopie się teraz na rozkaz gracza), wartę bierze najpierw spośród pobożnych i rycerza
- **Alpha 0.1 — nowa wersja do pobrania** (folder `alpha-0.1/`, pliki `trzewia-alpha-0.1.html` i `trzewia-alpha-0.1-obserwatorium.html`, w menu „Alpha 0.1”). Wychodzi od Remake v2 i przebudowuje go według wspólnego planu (stała drużyna, rozkazy dla wybranych postaci, pomieszczenia i rudy, ołtarz z rytuałami, dwie dłonie, Wielki Pomnik); plan i stan prac w `alpha-0.1/README.md`. Zapisy, ustawienia, atlas i osiągnięcia Alphy są osobne (klucze `trzewia-alpha:…`), więc nie mieszają się z Remake v2. Remake v2 wraca do stanu sprzed zmiany z linami — ta zmiana idzie dalej w Alphie
- **Bez lin** (`src/sim/creatures.ts`, `src/sim/droga.ts`). Lud nie ma lin ani klamer: wchodzi najwyżej o jeden kafel i tylko z miejsca, na którym stoi, a potem przechodzi w bok na półkę. Wyżej nie wejdzie — robotnik kuje sobie schody w skale (droga liczona tak, by kuć jak najmniej). W dół zsuwa się po ścianie albo zeskakuje, ale nie z wysokości większej niż 4 kafle. Lina została tylko przy wiadrze z jedzeniem. Tablica atlasu „Schody” zamiast „Klamry”

## Remake v2 (komputer)
- **Krew w relikwiarzu** (`src/render/relikwiarz.ts`). Zamiast czerwonej rysy pod płytą stoi gotycki relikwiarz ze złota. Ma wimpergę z żabkami, rozetą z granatem i kwiatonem z krzyżykiem, przypory z niszami i figurkami świętych, fiale, ostrołuk z trójliściem, cokół z fryzem arkadek i kaboszonem, trzon z węzłem wysadzanym granatami i stopę z perełkami. W środku, na aksamicie, stoi szklana ampułka, a w niej krew z lustrem, kreskowaniem ryciny i odblaskami szkła. Złoto jaśnieje z ilością krwi, a granaty żarzą się od środka. Gdy krwi przybywa, kamienie rozbłyskują i w szkle wzbierają bąbelki; gdy ubywa, oprawa na chwilę gaśnie. Najwyższy poziom zostaje na szkle jako zaschnięta obwódka z zaciekami. Pełna ampułka pulsuje czerwonym blaskiem, bo więcej się nie zmieści. Obok napis: „krew 96 z 150”, a pod nim „płynie z każdej śmierci”, „za mało na robotnika (20)” albo „pełna — nadmiar przepada”. Na komputerze relikwiarz sięga od dołu marginesu pod przyciski (ok. 90 px), na telefonie ma wysokość dłoni oddania, a z daleka zostaje sama bryła. Przy „ogranicz ruch” stoi nieruchomo. Naprawione przy okazji: rysa liczyła pełną przy 300 krwi, choć mieści się najwyżej 150, więc nigdy nie była pełniejsza niż do połowy. Atlas: nowy opis krwi i rycina relikwiarza (gdy nie wczyta się fresk)
- **Pobożny — diakon z krypty, malowany tuszem jak rycerz i robotnik** (`src/render/lud/pobozny.ts`, wspólna twarz `twarz.ts`, barwy `stroj.ts`). Zamiast czystego diakona z fresku — ten sam twardy światłocień i kontur tuszem co u reszty ludu. Nie nosi lampki: jego światłem jest modlitwa. Nimb to już nie złota tarcza, tylko światło — łuna, jasny pierścień, drugi bledszy i cienkie promienie, które wolno się obracają, z bliska drobiny światła na obwodzie; nimb obrysowuje go od tyłu złotą krawędzią (głowa, barki, wzniesione ręce), świeca wotywna grzeje klęczącego od dołu, a otwarta księga świeci mu w twarz. Długa alba z grubego lnu, dawno nie biała: zżółkła jak kość, szara od sadzy i dymu świec, z zaciekami wosku, ubłocona i postrzępiona tam, gdzie wlecze się po ziemi, w plisach od pasa, z ciemnoczerwonym haftowanym pasem nad rąbkiem; klęczącemu układa się na udzie i zwisa łukami między kolanem a biodrem. Przez ramię stuła z ciemnego karmazynu z wypłowiałymi złotymi krzyżykami i strzępiastymi frędzlami, w pasie sznur pokutny z trzema węzłami, u boku drewniany różaniec z krzyżykiem, szerokie rękawy z czerwonym mankietem, bose stopy w sandałach. Ponad połowa nosi ciężką czarną kapę z kapturem opuszczonym na plecy, spiętą pod szyją (jak dominikanin), pozostali — lniany kołnierz. Twarz ascety: blada, z tonsurą (wianek włosów i wygolone, lśniące ciemię), z uchem, starzy siwi, z brodą i zmarszczkami; u wielu na czole krzyż z popiołu. Okaleczony (krew dla góry) ma przegub w przesiąkniętym bandażu, z którego kapie krew, a plecy alby w krwawych pręgach spod bicza; szaleniec ma puste oczy i płacze krwią. Krzyż procesyjny z pociemniałego brązu, z pierścieniem za skrzyżowaniem, matowym czerwonym kamieniem i patyną, na wyślizganym drzewcu z rzemieniem w chwycie i żelaznym okuciem; ewangeliarz w ciemnej skórze z mosiężnymi narożnikami; ołtarz z nierównego bloku skały z wyrytym krzyżem. Wspólna twarz ma teraz ucho (widać je też u robotnika bez kaptura). Te same trzy stopnie szczegółów co u rycerza i robotnika. Przy okazji usunięty kod fresku, z którego nic już nie korzysta (twarz ikony, złoty nimb, dawna laska, dawne włosy i broda)
- **Robotnik — kopacz w kapturze, malowany tuszem jak rycerz** (`src/render/lud/robotnik.ts`, wspólna twarz `twarz.ts`, dolabra `uzbrojenie.ts`, barwy `stroj.ts`). Ten sam twardy światłocień co u rycerza (sierp cienia wzdłuż pleców i tyłu kończyn, kontur grubszy w cieniu), a do tego ciepłe światło własnej lampki: kładzie się na nim od strony płomienia i drga razem z nim. Jak górnik z drzeworytów: wełniany kaptur z pelerynką na barkach — naciągnięty na głowę (twarz w cieniu) albo zsunięty na kark jak kołnierz, czasem z długim ogonem, który kołysze się w marszu i odlatuje w biegu; szorstka tunika do kolan z fakturą wełny, bluzująca nad sznurem, w plisach z podartym rąbkiem, łatana ze ściegiem, przepocona pod pachą, z kurzem na barkach i błotem u dołu; skórzany fartuch z tyłu (do siadania w chodnikach), sznur z węzłem i sakwa u pasa; nogawice z owijkami nawiniętymi spiralnie na goleniach, łapcie; gołe, żylaste ręce w krótkich rękawach, brudne ku dłoniom, z owijkami na przegubach. Twarz wychudzona, szara od pyłu, z sadzą i zarostem, oko z ciepłym błyskiem lampki; włosy zmierzwione, przyprószone kurzem (u starych brudnosiwe). Dolabra z żelaznym grotem na ramieniu albo za sznurem, gliniana lampka oliwna na łańcuszkach w dłoni (przy pracy stoi na ziemi); worek z jedzeniem z wiadra na plecach, ściągnięty sznurkiem, z bochnem i rzepą. Hełm robotnika (gdy brak rycerzy) w tym samym stylu: poobijany, rdzawy garnek z nitowaną obręczą. Barwy jaśniejsze niż u rycerza (ugier, rdza, brąz), żeby kopacze nie ginęli w mroku. Twarz spod hełmu rycerza i twarz robotnika rysuje teraz jeden moduł (`twarz.ts`). Zamiast grzyba lud je kęs ciemnego chleba z wiadra. Dla wydajności trzy stopnie szczegółów: z daleka gradienty, w średnim przybliżeniu (postać poniżej 150 px) bez obcięć i wzorów, a pełne sierpy, faktury i rzucane cienie dopiero z bliska — także u rycerza, który w typowym przybliżeniu rysuje się teraz ok. 1,7× szybciej niż dotąd
- **Rycerz — krzyżowiec po bitwie, malowany jak mroczna ilustracja tuszem** (`src/render/lud/rycerz.ts`, głowa `helm.ts`, tarcza i miecz `uzbrojenie.ts`, warsztat cieniowania `tusz.ts`, barwy `stroj.ts`, poza `ruch.ts`). Druga, mocniejsza przeróbka. Zamiast miękkich gradientów twardy światłocień: każda bryła rzuca cień na siebie (sierp cienia biegnie wzdłuż pleców i tyłu kończyn, z drugiej strony blask), kontur tuszem jest grubszy po stronie cienia, zimne kontrświatło na krawędziach odcina ciemną sylwetkę od skały, ręka, głowa i tarcza rzucają cień na wapenrok, a światło lampki słabnie ku stopom; aura przygaszona, paleta ciemna. Kolczuga z ciemnej stali, której oczka lśnią tylko od strony światła; ręce i nogi to jedna bryła od barku po nadgarstek i od biodra po kostkę (bez „robotycznego” szwu w stawach), w łokciu kolczuga się marszczy. Wapenrok do kolan, rozkloszowany w plisy, które rozchodzą się spod pasa i kończą zaokrąglonym, podartym rąbkiem (wydarte kliny, zwisające strzępy); w kroku rozcięty z przodu — płótno idzie za nogami. Krzyż patée na piersi wysunięty przed ramię, błoto od rąbka, krew wsiąknięta w płótno z rany w boku i ściekająca strużkami, rozbryzgi, cięcie z widoczną kolczugą. Kolczy kaptur z pelerynką na barkach. Hełm mniejszy: garnczkowy „głowa cukru” z płaskim przodem albo beczkowy z płaskim wierzchem i wieńcem nitów — wypolerowany (blask na krzywiźnie, odbicie otoczenia), z wizjerem, listwami w krzyż, otworami oddechowymi w kształcie krzyża, wgnieceniami, rysami i zaschniętą krwią; albo otwarty z nosalem, a pod nim wymizerowana twarz: oko w cieniu ronda, zaszyta blizna przez brew i policzek, krew spod hełmu, kilkudniowy zarost. Tarcza w kształcie żelazka (czerwona z krzyżem z kości albo brudnobiała z krwawym krzyżem) z wyszczerbieniami, odpryskami farby, cięciami, krwawym śladem dłoni i utkwioną strzałą; miecz z ciemnym żelaznym jelcem i tarczową głowicą, wyszczerbiony, we krwi. Ciężki płaszcz w strzępach, z fałdami. Zmęczona poza: w spoczynku garbi się i ciężko oddycha, głowa opuszczona, sztych oparty o ziemię, tarcza zwisa przy boku; w marszu miecz i tarcza nisko. Z daleka tańsze cieniowanie (gradienty zamiast obcięć), więc gra nie zwalnia. Zdrajca: poczerniały, krzyż żarzy się, w wizjerze czerwone oko
- **Tylko Koszmar.** Zniknął wybór trudności (okno „Nowa gra”, ustawienie „Góra”, pole w obserwatorium). Każda nowa gra — także z ekranu końcowego i po samouczku — od razu jest Koszmarem: 80 krwi na start (było 120 na surowej), skorupa pęka w tempie ×0,7, dług u głębi boli ×1,5, a z otchłani może przyjść dłoń. Stare zapisy z łaskawej i surowej góry wczytują się jako Koszmar. W próbie bez przeglądarki bot wygrywa 8 z 8 partii na Koszmarze (9–10 min, raz 22 min); bez gracza 3 z 4
- **Bez świata dnia.** Zniknął z menu, z ekranu osiągnięć (wynik dnia i „Zagraj świat dnia”), z ekranu końcowego („jeszcze raz”, linijka z rekordem) i z zapisu (`src/core/swiat-dnia.ts` usunięty)
- **Samouczek od nowa** (`src/app/screens/samouczek/rozdzialy.ts`): 14 lekcji zgodnych z tą wersją — rozejrzyj się, czym płacisz, lud i role (z wyborem „ze skały: pobożny”), jedzenie z góry (wiadro i ryt Nakarm), Cud, szept „módl się” (do pobożnego), pauza, wydarzenia, rycerze w skale, góra się zamyka (zawał, hełmy, trupy), ciemność (Patrzący i dłoń), Strażnicy Snu, droga do wolności, jak przegrać. Nowe plansze wstępu (jeden lud, wiadra, Koszmar). Liczby w lekcjach biorą się z nastaw. Na koniec samouczek odkrywa w atlasie tablice tego, co pokazał. Sprawdzony w przeglądarce prawdziwymi kliknięciami: wszystkie 14 rozdziałów zalicza się za pierwszym razem
- **Atlas od nowa** (`src/atlas/tablice.ts`): bez ras, których w tej wersji nie ma (Żużlowcy, Trole, Prządki, Grzybnia) i bez ludzi z powierzchni, bez proroka i cech nacji; tablice ludu, trzech rytów (Szepnij ze wszystkimi szeptami i ich ceną, Cud z przeganianiem Patrzącego i dłoni), krwi i wiary (z limitami i startem na Koszmarze), wiadra z jedzeniem, warty pod rdzeniem, wydarzeń tej wersji, zawału, hełmów i trupów; liczby z nastaw. Postacie na tablicach w strojach ról (robotnik z kilofem, robotnik w hełmie, rycerz). Rama atlasu „tablice ludu, rytów i praw góry”, w menu zamiast spiżarni z grzybem — wiadro zjeżdżające na linie
- **Osiągnięcia od nowa** (`src/core/osiagniecia.ts`, progi `src/nastawy/cele.ts`): Przebudzenie, Jak kamień w studnię (wygrana w < 10 min), Pełne wiadra (nikt nie umarł z głodu), Mało grobów (najwyżej 3 zgony), Bez jałmużny (bez rytu Nakarm), Ostatkiem sił (wspinaczka do wiadra), Kamienna drużyna (3 gniazda), Kilofy zamiast mieczy (wygrana z hełmami), Stara gwardia (6 weteranów), Ludna góra (18 z ludu), Światło w ciemności (przegnany Patrzący), Wyrwani z dłoni (odepchnięta dłoń), Bez powrotu (wygrana po zawale do dna), Dłużnik. Gra liczy do nich zgony ludu i z głodu, wspinaczki, hełmy, Nakarm, przegnania i najwięcej ludu i weteranów naraz. Osiągnięcia z dawnych wersji nie liczą się do „zdobyte x z 14”
- **Zawał od góry — mapa skraca się za ludem** (`src/sim/zawal.ts`, liczby `src/nastawy/zawal.ts`). Gdy przez 20 s nikogo z ludu nie ma wysoko nad najwyżej stojącym (14 kafli zapasu), góra nad nim zawala się skokami po 16 rzędów: wszystko wyżej staje się litą skałą — razem z gniazdami kamiennych rycerzy, którzy tam spali (przepadają), obozami, wiadrami i trupami; kto (spoza ludu) został nad stropem, ginie pod gruzem. Kamera nie wjeżdża ponad gruz (widać 3 kafle rumowiska), więc mapa robi się krótsza; lud nie ucieknie już w górę i musi walczyć. Pierwszy zawał najwcześniej po minucie, najniżej 40 kafli nad przedsionkiem rdzenia; siedziba nad stropem przenosi się do ludu, najazdy z powierzchni schodzą (i wracają) szczeliną tuż pod gruzem. Huk, pył wzdłuż stropu, wpis w kronice, tablica atlasu „Zawał”
- **Wiadro z jedzeniem zamiast grzyba i spiżarni** (`src/sim/wiadro.ts`, rysunek `src/render/wiadro.ts`, liczby `src/nastawy/wiadro.ts`). Grzyba, grzybni, spiżarni i zapasów siedziby już nie ma. Co 40 s z góry, na linie, zjeżdża drewniane wiadro w żelaznych obręczach pełne jedzenia (1,6 porcji na każdego z ludu, 6–28) — do pierwszego odkrytego, pustego miejsca, do którego lud dojdzie, przy grupie, która najbardziej głoduje (także do warty pod rdzeniem). Przed zjazdem ze stropu sypie się pył, słychać skrzyp kołowrotu; wiadro świeci w mroku, a z bliska widać, ile porcji zostało. Każdy może z niego jeść, robotnicy donoszą z niego jedzenie stojącym na warcie; puste odjeżdża w górę. Najwyżej 5 pełnych naraz. **Kto umiera z głodu** (głód ≥ 85%), a wiadro jeszcze jedzie, biegnie pod linę, wspina się po luźnym końcu liny zwisającym spod wiadra, wsiada do niego i je w drodze w dół. Ryt **Nakarm** spuszcza dodatkowe wiadro (8 porcji, 30 krwi) tam, gdzie dotkniesz. Liczba „jedzenie” nad płytą to porcje we wszystkich wiadrach. Karta „Zatrute plony” jest teraz „Zgniłe jedzenie w wiadrze”, bunt „oddaj zapasy” zabiera 12 porcji z wiader. Tablica atlasu „Wiadro z jedzeniem”, nowe teksty w samouczku, podpowiedziach i atlasie
- **Hełmy robotników.** Gdy nie zostanie ani jeden rycerz, robotnicy zakładają żelazne hełmy (okrągły garnek z nitowaną obręczą — inny niż rycerski) i biorą kilofy do walki: +80% życia, siła jak u rycerza; trzymają wartę, bronią przed obcymi i walczą ze Strażnikami Snu (także w czasie fali zamiast kopać). Gdy wrócą rycerze, zdejmują hełmy. Wpis w kronice, stan „w hełmie” na karcie postaci, tablica atlasu „Hełmy robotników”
- **Trupy zostają** (`src/sim/trupy.ts`, rysunek `src/render/trupy.ts`). Kto z ludu umrze, nie znika: jego ciało — ta sama postać, ten sam strój — leży tam, gdzie padł (spada na najbliższą podłogę), wyblakłe, z zamkniętymi oczami i ciemną plamą pod sobą. Nie ma ciał zabranych przez ciemność i przez dłoń z otchłani. Najwięcej 40 trupów; najstarsze rozsypują się w kości. Tablica atlasu „Trupy”
- Bot, obserwatorium i okienko dewelopera liczą jedzenie w wiadrach („+ wiadro” zamiast „+100 jedzenia”, w stanie świata porcje, czas do następnego wiadra i strop zawału). W próbie bez przeglądarki bot (rozsądny i budowniczy) wygrywa 8 z 8 partii w 7–9,5 min gry
- **Nowy znak oddania** (`src/render/modlitwa.ts`). Złożone dłonie są teraz narysowane jak na rycinie: pochylone, palce ku górze w lewo, z opuszkami drugiej dłoni, kciukiem, paznokciami i stawami. Przy nadgarstku jest marszczony mankiet koszuli i rękaw, który wychodzi poza kadr, a wokół promienie z kresek i kropek. Złoto wzbiera od mankietu po czubki palców (rękaw i mankiet się nie złocą), kreska w poprzek to dalej próg pielgrzymki. Promienie jaśnieją razem z oddaniem, a gdy wierni idą pod rdzeń, złocą się i pulsują. Z daleka (telefon, mały ekran) bez drobiazgów: same kreski promieni
- **Kamera nie jeździ sama do wydarzeń.** Karta wydarzenia (sen o kamiennych rycerzach, zatrute plony, zawał…) i karta sytuacji (dłoń z otchłani, Patrzący, fale Strażników…) nie przenoszą już kamery ani jej nie przybliżają — miejsce jest tylko zaznaczone celownikiem, a gdy leży poza ekranem, przy krawędzi stoi strzałka z podpisem. Dotknięcie strzałki albo „pokaż miejsce ›” na karcie wiezie tam kamerę (skala zostaje, karta zostaje otwarta). Dawne zachowanie: ustawienia → „Kamera do wydarzeń”; w samouczku kamera dalej prowadzi sama. Przy okazji: karty sytuacji przychodziły zawodnie — były sprawdzane tylko w tikach podzielnych przez 30, a przy dwóch tikach na klatkę (ekran 60 Hz) i nieparzystym tiku nie przychodziły wcale; teraz raz na każde 30 tików
- **Remake v2 — nowa wersja do pobrania** (folder `remake-v2/`, pliki `trzewia-remake-v2.html` i `trzewia-remake-v2-obserwatorium.html`). Wychodzi od najnowszego stanu Remake v1 (z dłonią z otchłani); Remake v1 zostaje bez zmian. W menu „remake v2”
- **Obserwatorium** (`trzewia-remake-v2-obserwatorium.html`, strona `scripts/obserwatorium/szablon.html`, budowa `npm run obserwatorium`). Cztery okna gry na jednej stronie, w każdym gra bot, a ty patrzysz na żywo. Każde okno osobno: tempo (×¼ … ×20), pauza, styl bota (rozsądny, budowniczy, speedrun, bierny), trudność, ziarno świata, nowa partia, sama następna partia po końcu (za 6 s) i dźwięk (tylko z jednego okna naraz); nad oknem czas gry, partia, ziarno i wynik, pod nim lud, wiara, krew, jedzenie, ostatni wpis kroniki i historia partii. Kliknięte okno powiększa się na cały ekran, pozostałe grają dalej w miniaturach z boku (kliknięcie przełącza); Esc albo „Wszystkie okna” wraca, klawisze 1–4 przełączają; u góry tempo, zatrzymanie, puszczenie i nowe partie dla wszystkich naraz. Okna niczego nie zapisują w przeglądarce (zapisy, ustawienia i atlas gracza zostają nietknięte)
- **Bot w grze** (`src/app/bot.ts`, tryb okna `src/app/obserwowany.ts`): gra jak próbni gracze z testów — odpowiada na karty od razu (czas nie staje), wybiera, kogo wydaje skała, karmi głodnych grzybem, szepcze „przemyśl i kop” ku gniazdom rycerzy, stawia Cud i posyła pobożnych pod rdzeń. W próbie bez przeglądarki rozsądny, budowniczy i speedrun wygrywają (uwolnienie) w ok. 8 minut gry; bierny nic nie robi

## Remake v1 (komputer) — poprawki po etapie 4
- **Krew w relikwiarzu** — tak samo jak w Remake v2 (`src/render/relikwiarz.ts`): gotycki relikwiarz ze szklaną ampułką krwi zamiast rysy, granaty żarzą się, gdy krwi przybywa, a pełna ampułka pulsuje (nadmiar przepada). Przy okazji naprawiona skala: rysa była pełna dopiero przy 300 krwi, choć mieści się 150
- **Nowy znak oddania** — ten sam co w Remake v2 (`src/render/modlitwa.ts`): pochylone dłonie złożone do modlitwy, z mankietem, rękawem i promieniami. Złoto wzbiera od mankietu po czubki palców, a promienie jaśnieją z oddaniem
- **Dłoń z otchłani — bez oczu, zawsze z dołu.** Oczy zniknęły. Gdy dłoń przychodzi, pod ofiarą (pod jej stopami, w nieznanym) zaczyna się żarzyć i pulsować czerwona łuna, a z głębi — zawsze od dołu, najwyżej lekko pochylona w stronę, gdzie otchłani więcej — powoli, zrywami wznosi się ogromna dłoń. To, co jest jeszcze pod brzegiem otchłani, tonie w ciemności, a od brzegu bije na dłoń czerwień. Potem sięga w górę, zaciska się na ofiarach (nad kłykciami widać głowy i wyrzucone w górę ręce zabranych) i zapada się z nimi w dół; łuna gaśnie. Cud przy ofiarach albo przy brzegu otchłani pod nimi, zanim dłoń chwyci, spycha ją z powrotem w dół (także w trakcie wznoszenia). Karta „Coś wznosi się z otchłani”, stan na karcie postaci „spod niego wznosi się dłoń z otchłani”, nowa rycina w atlasie (dłoń wznosi się z łuny ku postaci na półce skalnej). Zapisy z fazą „oczy” wczytują się jako wznoszenie
- **Dłoń z otchłani — realistyczna.** Zamiast płaskiego rysunku z kresek: klatki wyrenderowane z trójwymiarowego modelu dłoni (`scripts/dlon/`, ray marching w WebGL) — kości śródręcza i guzowate kostki, ścięgna i nabrzmiałe żyły na grzbiecie, trzy człony palców ze zmarszczkami na stawach, przeciwstawny kciuk, wystająca kość nadgarstka, długie, zakrzywione szpony ze starego rogu wyrastające z płytek paznokci; popielata, martwa skóra z plamami i brudem w bruzdach, cienie, okluzja, czerwona łuna oczu zza dłoni i ciepłe światło lampek ofiar na palcach, a ramię tonie w ciemności. 10 klatek od otwartej, szponiastej dłoni do pięści (arkusz WebP, 150 kB w pliku gry): palce drgają, gdy dłoń się zbliża, zaciskają się klatka po klatce dokładnie na ofiarach, a zabrani zwisają z pięści. Także na tablicy atlasu. Zdarzenie nie wypada już przy samej krawędzi świata (kamera by go nie pokazała)
- **Koszmar: dłoń z otchłani** (`src/sim/dlon.ts`, rysunek `src/render/dlon.ts`, liczby `src/nastawy/dlon.ts`). Rzadkie wydarzenie tylko na górze „koszmar”: gdy ktoś z ludu stoi daleko od obozu na samym brzegu otchłani (nieznanego — tego, czego nikt nie widział albo o czym zapomniano), w ciemności otwierają się wielkie czerwone oczy z pionowymi źrenicami, a ofiara (czasem dwoje naraz) staje jak wryta; słychać niski, narastający pomruk. Gra staje z kartą „Otchłań otworzyła oczy”. Potem z ciemności wysuwa się ogromna, szponiasta dłoń (kilka razy większa od człowieka), zaciska się na nich i cofa z nimi w otchłań — znikają bez kości (krew i tak spływa do ciebie), a oczy gasną. Cud przy oczach albo przy ofiarach, zanim dłoń chwyci, odpycha ją z powrotem. Najwcześniej po 6 minutach, potem co 30 s los 3,5%, najwyżej 2 razy na partię i nie przy ludzie mniejszym niż 8. Na karcie postaci stan „patrzą na niego oczy z otchłani”; nowa tablica atlasu „Dłoń z otchłani”; w trybie deweloperskim przycisk „wywołaj” (działa też poza Koszmarem) i stan wydarzenia w okienku
- **Liny wyglądają jak liny.** Zamiast cienkiej kreski przez środek szybu: skręcany konopny sznur z węzłami co kilka kafli, przypięty żelaznymi klamrami do skały i przylegający do najbliższej ściany (lekko odstaje między klamrami, rzuca cień na skałę), u góry kołek w stropie, na dole zwój na podłodze albo węzeł z rozstrzępionym końcem. Liny są teraz widoczne także w wąskich szybach, które lud wykopał w dół (dawniej rysowały się tylko w otwartej pustce), kilka kolumn wspinaczki przy tej samej ścianie to jedna lina, a poza światłem lampek toną w mroku razem ze skałą (`src/render/lud.ts`)
- **Jeden, zwykły czas.** Z gry zniknęło przyspieszanie i zwalnianie (przyciski ‹ ›, klawisze + −, „×2” przy klepsydrze i suwak „Tempo czasu” w ustawieniach). Czas płynie zawsze tak samo: 120 tików świata na sekundę (tak, jak gra startowała domyślnie), liczone od zegara, a nie od klatek — dawniej na ekranie 120 Hz świat biegł dwa razy szybciej, a na wolnym komputerze zwalniał. Pauza zostaje. Przyspieszanie jest tylko w trybie deweloperskim: przyciski ‹ ›, klawisze + − i okienko dewelopera (×¼ do ×20)
- **Tryb deweloperski odświeżony.** Okienko ma na górze stan świata: czas gry, tik, prawdziwe tiki na sekundę, klatki, lud w rolach, jedzenie, wiarę, krew, oddanie, sen, pęknięcia i to, co robi Patrzący (kiedy wróci, na kogo patrzy, ile mu zostało). Nowe narzędzia: +100 jedzenia, przywołanie robotnika, pobożnego albo rycerza przy siedzibie (bez krwi), odkrycie całej mapy, wywołanie i cofnięcie Patrzącego, „bez ciemności”, a na płycie — „pokaż ukryte” (Patrzący w każdej fazie z celem i punktem krążenia, gniazda rycerzy z liczbą śpiących) i „drogi wszystkich”. Lista kart do wymuszenia to już tylko karty, które mogą wypaść w grze (z nazwami; bez powodzi i innych z dawnej wersji). Inspektor pokazuje rolę, zamiar z odliczaniem, stany postaci i to, czy patrzy na nią Patrzący (zniknęły woda i magma). Liczby na płycie mają czas gry i mnożnik czasu. Okienko pamięta położenie i zwinięcie, a eksport do .txt zaczyna się od stanu świata
- **Interfejs mroczniejszy i bardziej tajemniczy, z lekkimi animacjami** (`src/render/nastroj.ts`, liczby w `src/nastawy/wyglad/nastroj.ts`). Ściana krypty prawie czarna, rama płyty w kolorze zaschniętej krwi z przygasłym złotem, krążki rytów i przycisków jak kamień w cieniu — wycinki fresków są w spoczynku przyciemnione i odbarwione, a pod kursorem płynnie wracają do światła (ciepła poświata, po obrzeżu krąży błysk; ryty po lewej też reagują na kursor). W świetle lampki unosi się pył; przy brzegu ekranu niewidzialna ręka co kilka sekund wydrapuje w tynku znaki nieznanego pisma, które żarzą się chwilę i gasną; pismo na ramie płyty żarzy się jak węgle. Oko w ramie wodzi źrenicą za kursorem i mruga nieregularnie. Nowa linijka kroniki pisze się od lewej z żarem na końcu pióra, a wiara, krew i jedzenie przy zmianie żarzą się chwilę (złotem, gdy rosną, krwią, gdy maleją). Wstęga ludu i przełącznik „ze skały” przygaszone, po wstędze powoli przesuwa się blask lampki. Wszystko staje przy „ogranicz ruch”
- **Świat bez wody i lawy — rozległe jaskinie zamiast nich** (`src/sim/world.ts`, liczby w `src/nastawy/swiat.ts`). Nie ma już jezior, kieszeni magmy ani spływania płynów (w starych zapisach woda i magma znikają przy wczytaniu). Zamiast nich góra jest pełna jaskiń: 13 wielkich sal z płaską podłogą, zębatym stropem, naciekami i kamiennymi filarami, kręte galerie łączące sale (część rozwidla się), pionowe kominy i niskie groty w głębi, przy rdzeniu; pustki jest mniej więcej tyle co dawniej (27–33% świata). Z talii zniknęły „Powódź” i „Woda nad obozem”, z atlasu i legendy — woda i magma; w menu w miejscu kieszeni magmy czarna grota z naciekami. Bot: 8/8 wygranych na starym i nowym świecie, długość partii bez zmian (średnio ok. 8,5 min); testy światów 12/12
- **Rozgrywka: mrok i Ten, który patrzy** (`src/sim/mrok.ts`, nastawy w `src/nastawy/mrok.ts`). Góra jest ciemna: świat widać w pełni tylko w świetle — lampki robotników, aureole pobożnych (jaśniejsze przy modlitwie), siedziba, obozy, rdzeń i Cud; poza nim to, co lud zna, tonie w mroku (suwak jasności rozjaśnia też mrok). A w ciemności coś jest: po 3 minutach zaczyna krążyć w skale wokół siedziby i wypatruje kogoś, kto został sam — nikt z ludu bliżej niż 5 kafli, daleko od obozów i rdzenia (rycerzy nie rusza, przy ludzie mniejszym niż 7 nie poluje). Wtedy podchodzi i patrzy: samotny staje jak wryty, w skale świecą oczy, lampka samotnego przygasa, płyną ku niemu znaki nieznanego pisma, wokół niego zamyka się czerwone koło, a w tle majaczy cień diabła z fresku; słychać szept z jednej strony. Gra staje (kryzys) i mówi, co możesz: Cud tuż przy nim przegania Patrzącego na 3 minuty, a ktoś z ludu, kto podejdzie do samotnego, płoszy go na 2 minuty. Po 15 sekundach zabiera samotnego („poszedł w ciemność i nie wrócił”) — krew zostaje dla ciebie — i cichnie na 4 minuty. Na karcie postaci stan „patrzy na niego coś z ciemności” z odliczaniem; nowa tablica atlasu „Ten, który patrzy” (z diabłem z fresku); muzyka gęstnieje, gdy podchodzi i gdy patrzy
- Freski w grze (makiety z wcześniejszej rozmowy): karta wydarzenia to jasna tablica tynku z fryzem tancerzy i zwierząt (Arlanza) u góry i wycinkiem malowidła po lewej, dobranym do wydarzenia (diabeł przy „Głębia proponuje układ” i spisku, lew przy „Śnie o kamiennych rycerzach”, smok przy wodzie i zawale, wielbłąd przy najeździe, święci przy głodzie i proroku, archanioł przy znaku i warcie); na wąskiej karcie bez wycinka, na niskiej płycie bez fryzu. Karta mieszkańca: postać stoi w łukowej niszy na złocie z perełkami, jak na ikonie. Atlas: 16 tablic ma fresk na jasnym tynku zamiast ryciny (biskup przy Pobożnych, ryty z wycinków, święci przy Proroku i Oddaniu, wielbłąd przy Pielgrzymce, lew przy Strażnikach Snu, smok przy Śniącym Kamieniu, archanioł przy Kamiennych rycerzach, diabły przy Krwi, Wydarzeniach i Tym, który patrzy, św. Anna przy Piśmie w skale). Osiągnięcia: medaliony z fresków zamiast gwiazdek (niezdobyte szare i wyblakłe). Koniec gry: smutny święty przy przegranej, archanioł Michał z kulą przy wygranej — pod wyrokiem, obok kroniki albo blado za tytułem, zależnie od miejsca. Wszystko (ok. 330 kB) siedzi w jednym pliku gry; co gdzie stoi — `src/nastawy/wyglad/freski.ts`
- Grafiki z fresków w pobieranej grze: tynk, złoto i wycinki fresków na rytach i przyciskach nie trafiały do jednego pliku HTML (Vite wydawał je jako osobne pliki obok, więc po pobraniu samej gry znikały — zostawały puste krążki). Teraz każdy obrazek jest w środku pliku, a `npm run pack` przerywa budowę, jeśli jakiś obrazek wyszedłby osobno
- Oddanie: zamiast kwadratu, który się wypełniał — złożone do modlitwy dłonie, które napełniają się złotem od rękawów po czubki palców; kreska w poprzek to próg pielgrzymki, a gdy wierni idą pod rdzeń, za dłońmi tli się blask
- Telefon pionowo: wiersz „ze skały” (robotnik / pobożny, odliczanie i cena) wchodził na rysę krwi i na oddanie — dolny margines ma jeden wiersz więcej; test nakładania sprawdza też ten wiersz
- Interfejs jak ściana krypty (`src/render/fresk.ts`): zamiast czarnego tła i cienkich linii ryciny — ciemny tynk w świetle lampki (faktura ze zdjęcia fresku z Faras), ciemność w kątach oddycha z rdzeniem i drga z płomieniem; ramy malowane pasami czerwieni ziemi, bieli wapiennej i ugru, z perełkami, a z czerwonego pasa co jakiś czas wychodzi nieznane pismo i gaśnie; w lewej ramie płyty namalowane oko, które oddycha i mruga. Ryty i przyciski to krążki tynku z wycinkami fresków (palec na ustach św. Anny, kula archanioła, kiełkująca roślina, oko, greckie litery, księga biskupa); karty i okna to tablice tynku; wstęga ludu w pigmentach (biel wapienna, ugier, lapis); rycina świata w ugrze. Menu: bez podtytułu, tytuł malowany bielą z cieniem sinopii, a zamiast szkicu góry z dawnymi pojęciami (kuźnia, jezioro) góra malowana jak na ikonie: siedziba ludu z lampką, spiżarnia z grzybem, zamurowane gniazdo kamiennego rycerza (czasem otwiera oczy), droga wiernych z pielgrzymami, Strażnicy Snu w skale i czarna jaskinia rdzenia w skorupie. Muzyka: pod akordami pomruk góry (dwa dudniące niskie tony), oddech z głębi, odległe trzaski skały, chór bez słów z jednym fałszującym głosem, a przy dużym napięciu ciche dzwonienie w uszach — wszystko gęstnieje z napięciem
- Lud zaprojektowany od nowa w stylu fresków z krypt (`src/render/lud/`). Robotnik to fossor — kopacz katakumb w krótkiej, przepasanej tunice z ciemnymi pasami (clavi), z dolabrą na ramieniu i glinianą lampką oliwną w dłoni (przy pracy stawia ją na ziemi). Pobożny to diakon w jasnej szacie z czerwoną stułą wyszywaną złotymi krzyżykami, z tonsurą i krzyżem procesyjnym; modli się jak orant ze złotym nimbem, w walce kieruje krzyż ku wrogowi. Rycerz to święty wojownik z ikon: zbroja łuskowa, skórzane pteryges, czerwona chlamida ze złotą fibulą, stożkowy hełm z nosalem i kolczym czepcem, długa migdałowa tarcza z krzyżem, spatha; zdrajca ma poczerniałą zbroję i żarzący się czerwony znak. Malowane jak fresk: matowe tony z twardo odciętym światłem i barwnym cieniem (skóra cieniowana zielonkawo jak verdaccio), kontur sinopią, jasna aura tynku wokół sylwetki, faktura tynku; twarze jak na portretach fajumskich (duże migdałowe oczy), wydłużone proporcje ikon. Mrok daje otoczenie, nie stroje: światło lampek, strach (drżenie, skulenie), szaleństwo z głębokości (puste oczy, szarpnięcia głową), krew na bandażu
- Próby z dwoma graczami (budowniczy i speedrunner, `scripts/proby-graczy.mjs`) — poprawione to, co wyszło w logach:
  - postać „stojąca” przy obozie na linie bez podłogi trzyma chwyt — jeździła w górę i w dół po kilkaset kafli na minutę; zgubiona droga liczy się od nowa zamiast iść na przełaj
  - tunel ku gniazdu najpierw dochodzi zwykłą drogą jak najbliżej celu, potem kopie wyliczoną trasą — tunele odbijały się od pierwszej jaskini (30 „przemyśl i kop” dało jedno gniazdo); napis „ogień zagrodził” tylko przy ogniu
  - głodny rycerz nie jest ciągnięty do walki ze Strażnikiem w skale — dziesięciu rycerzy umarło z głodu przy pełnej spiżarni
  - przy pustych spiżarniach robotnicy idą po grzyb poza strefę pracy, zamiast odpoczywać przy pustej spiżarni
  - omijanie stojącego czoła liczy tylko kopacza tuż przy czole i nie bierze objazdu dużo dłuższego (plan skakał z 16 na 146 kafli)
  - kronika podaje prawdziwą przyczynę śmierci (utonął, ze starości, z głodu, przysypany…) zamiast zawsze „z wycieńczenia”
- Postacie ludu narysowane od nowa (`src/render/lud/`): zamiast „kapsułek” — kończyny z mięśniami, dłonie, buty, głowy z profilu; dużo więcej detali stroju (lampka ze snopem światła, chusta, kamizelka, łata; szkaplerz z haftem, sznur z frędzlem, krzyżyk, wstążka przy lasce; hełm z nitami i wizjerem, naramiennik, nakolanniki, kolczuga, tarcza z okuciem, pochwa), warianty wyglądu (skóra, włosy, brody, koszule, chusty). Nowe animacje z klatek kluczowych: kopanie ma wreszcie prawdziwy zamach (dawniej ręce opadały powoli i podskakiwały przed ciosem), uderzenie z odpryskami w chwili trafienia, rycerz przeplata cięcie i pchnięcie ze smugą ostrza, chód z przetaczaniem stopy i krokiem dopasowanym do drogi (stopy nie ślizgają się), bieg z fazą lotu, lądowanie po upadku, wzdrygnięcie przy trafieniu, drobne gesty w miejscu; przejścia między czynnościami płynne, a ciosy ostre (dawniej poza „goniła” cel z opóźnieniem). Kilof na plecach robotnika wisi za plecami (dawniej obuch sterczał przed twarzą), tarcza przy wspinaczce idzie na plecy. Cieńsza obwódka; szczegółowość zależy od przybliżenia i jakości
- Rycerze przy bossie: gdy jest ich za mało, nie uciekają już do dalekiej spiżarni jak pobożni — stają tuż za skrajem strefy i bronią się przed Strażnikiem albo bossem, który podejdzie bliżej niż 4 kafle; na karcie „czeka na skraju (2/3)”
- Nowy szept tylko dla rycerza: „kop losowo” (4 wiary) — wykopuje ~10 połączonych kafli skały obok siebie (w bok i w dół, tempem robotnika); trafi blisko śpiącego gniazda, to je budzi. Kafel, do którego nie da się podejść albo który nie daje się ruszyć, odpada
- Kopacz drogi przy czole na linie albo przy ścianie trzyma chwyt, dopóki kuje — zsuwał się po chwili poza zasięg, wspinał z powrotem i kuł ułamek sekundy (pętla w górę i w dół po linie pod czołem drogi)
- Menu główne: wersja gry („Remake v1”) małym drukiem w prawym dolnym rogu
- Droga do rdzenia: czoło przy samej magmie (robotnicy tam nie kopią — wszyscy „odpoczywali przy spiżarni”) albo takie, które stoi 2 minuty mimo wysłanych kopaczy (wisiało nad szybem bez podłogi — zjeżdżali po linie i wracali w kółko), plan drogi omija przez 6 minut i liczy trasę od nowa; kopacz wybiera miejsce z podłogą albo ścianą. Bot na 64 światach: postoje drogi ponad 3 min z 5 światów (do 14 min) do 1 (3,5 min), 64/64 wygranych, średnio 10,4 min. Na ekranie liny tylko w pustce, jedną kreską (bez klamer przy ścianach). (Wcześniejsza próba — mniej lin w symulacji, zakaz przepaści, zakaz pól bez oparcia — odcinała lud od jedzenia i została cofnięta)
- Nowe postacie ludu (`src/render/postacie.ts`): cieniowane bryły, twarze (mrugają), jasna obwódka roli; robotnik w czapce z lampką i kamizelce, pobożny w szacie z kapturem, laską i krzyżem, rycerz w zbroi z tuniką, peleryną, pióropuszem, tarczą i mieczem. Animacje: cykl chodu i biegu z kołysaniem, zamach kilofem z wyczekaniem i odpryskami, klęczenie w modlitwie (co jakiś czas wznosi ręce, iskry z dłoni), cięcie mieczem ze śladem, wspinaczka ręka za ręką, spadanie, jedzenie, księga, worek na plecach tragarza; peleryna, pióropusz, kaptur i szata mają bezwładność, a zmiana czynności przechodzi płynnie. Dawny rysunek zostaje — przełącznik „Nowe postacie” w ustawieniach
- Rycerze ruszają na bossa dopiero we trzech: mniej czeka z dala od rdzenia (boss tymczasem zasypia i zdradza kolejne gniazdo); gdy gniazd już nie ma, idą, ilu jest — pojedynczo ginęli od razu i partia stała w miejscu. Wstęga drogi mówi, ilu rycerzy brakuje
- Robotnik zbiera grzyb i „wraca do siedziby” także przy spiżarni obozu — przy siedzibie na jałowej półce wszyscy robotnicy (również kopacze drogi) wracali do pustej siedziby, utykali na jej skraju, a rycerze pod rdzeniem umierali z głodu
- Tunel ku gniazdu w górę: kopacz trzyma się ścian szybu i nie zsuwa się co chwilę; zsunięcie się i powrót na ten sam kafel nie zużywa limitu kroków — tory do pokazanych gniazd kończyły się „ogień zagrodził” kilkanaście kafli przed celem, choć ognia nie było (boss usypiał po kilka razy, a gniazdo zostawało w skale)
- Spisek rycerzy rzadszy: mniejsza waga w losowaniu i najwyżej jeden na 5 minut
- Pobożni z księgą: gdy w ostatniej fali nie ma już gniazd ani rycerzy, pobożni unoszą księgi i razią Strażników z dystansu (cofają się, gdy wróg podejdzie); boss i słudzy biją ich — boss nie zasypia w tej sytuacji
- Uprawa: przy spiżarni, przy której pracuje robotnik, grzyb sam odrasta (do 8 sztuk) — grzyb wokół
  siedziby kończył się po kilku minutach i lud wymierał z głodu
- Przy małej liczbie robotników mniej z nich kopie drogę do rdzenia (zawsze ktoś zbiera jedzenie)
- Siedziba nie przenosi się pod rdzeń (w strefę Strażników); stojący tam nie ciągną jej za sobą
- Karta buntownika pokazuje jego zamiar
- Posterunki wart i miejsca przy obozie omijają magmę (wolni rycerze płonęli); stacjonujący jedzą sami od 60% głodu
- Magma przy drodze wiernych zastyga w kamień (wlewała się do korytarza i paliła kopaczy); robotnicy nie kopią czoła drogi tuż przy ogniu
- Ucieczka od ognia prawdziwą drogą do bezpiecznego miejsca (lud utykał w kieszeni przy magmie)
- Lud nie przebija się do magmy nawet w obłędzie (pięciu robotników otworzyło kieszeń magmy nad szybem)
- „Wraca do siedziby” idzie wyliczoną drogą — wcześniej na przełaj wpadał w ślepy szyb i ginął z głodu
- Najazd ludzi schodzi ≥55 kafli od siedziby; bez „poprowadź ich na” własny lud; bot zawala wejście, gdy ma krew
- Naprawiony skrypt testu balansu (znak ` w szablonie)
- Tragarz, który słabnie z głodu, zjada niesione jedzenie (sześciu padło z pełnymi rękami)
- Lud nad samą magmą wisi na klamrze zamiast zjeżdżać w ogień
- Głodny przerywa długi spacer i najpierw szuka jedzenia
- Pod rdzeniem szaleństwo głębi nie łapie nikogo z ludu (warta rycerzy głodowała przez nie o połowę szybciej)
- Głodny uwięziony w odciętej kieszeni (żadna droga do spiżarni) wkopuje się do najbliższej spiżarni
- Woda wsiąka w pęknięcia skorupy — zalany szyb nad rdzeniem blokował wygraną mimo 12 pęknięć
- Śniący Kamień bez rycerzy przez 2 min wraca do ściany na 4 min (skorupa wtedy nie pęka) i zdradza jedno gniazdo — koniec pata, w którym lud wymierał z głodu
- Karta „Pobożni chcą zejść pod rdzeń” wysyła tylko pobożnych (zabierała robotnika z torem ku gniazdu — tor nie kończył się nigdy i blokował nowe próby); idący się modlić porzuca tor
- Gniazdo pokazane (karta snu, uśpiony boss): „Przemyśl i kop” trafia w nie bez zgadywania
- Głodny w płytkiej wodzie najpierw idzie jeść; głodny „czekający z dala od ognia” w odciętej kieszeni wkopuje się do spiżarni
- Głodny, do którego żaden Strażnik nie jest blisko (12 kafli), nie ucieka przed falą, tylko idzie jeść (na skraju strefy uciekali w kółko i umierali z głodu)
- Idący wyliczoną drogą przechodzi obok magmy bez ucieczki, jeśli następny kafel jest wolny od ognia (droga szybem przy magmie była przerywana co sekundę i robotnicy dreptali w kółko do śmierci)
- Samouczek i README opisują sen bossa i trafianie w pokazane gniazdo
- Wskazówka przy śpiącym bossie nie odsyła do „Przemyśl i kop”, gdy wszystkie gniazda są już odkopane
- Pasek „Śniący Kamień śpi w ścianie · wróci za m:ss · zbierz rycerzy” i wskazówka „teraz:” prowadząca do świecącego gniazda; w czasie fali wstęga mówi, że skorupa nie pęka
- Uprawa przy spiżarni liczy tylko grzyb na podłodze w swoim pasie (wiszący nad siedzibą grzyb blokował ją i siedziba głodowała)
- Nawrócony buntownik przestaje być celem — rycerze gonili go dalej i dobijali wiernych towarzyszy z warty; lud nie bije swoich (poza buntem)
- Uprawa: gdy przy spiżarni nie ma podłogi (siedziba w pustej jaskini), sadzi szerzej (±14 kafli w bok, ±6 w pionie)
- „Przemyśl i kop” do pokazanego gniazda: robotnik dochodzi zwykłą drogą jak najbliżej gniazda i stamtąd kopie wyliczoną trasą (BFS przez skałę z ominięciem ognia, wody i przepaści; gdy coś ją zagrodzi — liczy od nowa). Wcześniej w niektórych światach żadne gniazdo nie dawało się odkopać i rycerzy nie było wcale
- Skrajnie głodny w drodze do spiżarni zjada grzyb rosnący tuż przy nim (padali z głodu kilka kafli od grzybni)
- Tunel zagrodzony (ogień, woda) najdalej 6 kafli od gniazda: rycerze słyszą kopanie, przebijają się sami i wychodzą przy kopaczu — gniazda przy magmie nie dawały się odkopać wcale
- Bot: przy pokazanym gnieździe wysyła jednego robotnika (wystarczy 6 wiary)
- Najazd ludzi wraca na powierzchnię po 1,5 min (wcześniej błąkał się, aż trafił na siedzibę)
- Karta „Woda nad obozem” → „Odwróć wodę”: woda naprawdę spływa daleko od siedziby i obozów (losowa powódź potrafiła trafić prosto nad obóz i utopić kilku)
- Ołtarzy nie stawia się przy rdzeniu ani na drodze wiernych, a ołtarz w szybie pęknięcia kamień wypycha (zagrodzone jedyne wejście: skorupa pękała 8 razy i wygranej nie było)
- W czasie fali głodny nie-rycerz nie idzie jeść do spiżarni ani po grzyb w strefie Strażników (boss wybijał ich tam po kolei)
- Wynik bota (ostatni pomiar, 64 światy): 61 wygranych, 0 porażek, 3 partie trwają po 25 min; mediana partii ok. 9 min.
  Przebiegi są chaotyczne — jedna inna karta zmienia całą partię; wersja tuż przed ostatnią poprawką miała 61/64.
  Zgonów z głodu na 16 pierwszych światach: z ~37 na początku poprawek do kilku; w magmie 0

## Remake v1 (komputer) — etap 4
- Nowa talia kart ludu: spisek rycerzy → bunt (zbuntowani rycerze w czerwonym obrysie, osobny klan,
  wierni rycerze walczą z nimi sami), zatrute plony (zatrucie: czerwona aureola, −40% na minutę),
  woda nad obozem, zawał nad drogą wiernych, sen o kamiennych rycerzach (gniazdo świeci na stałe)
- Klamry rysowane w grze; Strażnicy z głową i nogami, boss z koroną
- Samouczek i atlas pod nowe zasady: role ludu, rycerze w skale, weterani i aureole, Strażnicy Snu,
  Śniący Kamień, klamry, nowa przegrana; nowe tablice odkrywają się w grze
- Balans: obóz frontowy zaopatruje do 3 nosicieli po 12 jedzenia; grzyb przy obozie zbierany także
  pod rdzeniem; w czasie fali robotnicy nie biorą zadań w strefie Strażników, uciekający i czekający idą
  do spiżarni poza strefą, nowi ze skały wychodzą przy siedzibie; Strażnicy nie gonią uciekających;
  zwykła fala bez walki przez 3 min wraca do snu (skorupa się zrasta); przy bossie bez rycerzy lud się
  wycofuje; po wygranej fali rycerze wracają do pełni sił; Strażnicy nieco słabsi
- Film z rozgrywki: remake-v1/film/remake-v1-etap4.webm

## Remake v1 (komputer) — etap 3
- Strażnicy Snu: fale przy 20/45/70% skorupy (2/3/4 Strażników, każda fala silniejsza), przy 90% boss
  z dwoma Strażnikami; podczas fali skorupa nie pęka i nikt nie wchodzi do rdzenia; za falę +15 wiary
- Strażnicy przenikają skałę, nie odchodzą dalej niż 30 kafli od rdzenia, biją najpierw rycerzy;
  rycerze w zasięgu ruszają do walki (cios co pół sekundy), reszta ludu oddaje słaby cios
- Podczas zwykłej fali pobożni i robotnicy odchodzą spod rdzenia, wysłani pobożni czekają z dala;
  przy fali z bossem pobożni modlą się dalej — ich modlitwa osłabia bossa
- Boss Śniący Kamień (src/nastawy/boss.ts + src/sim/boss.ts, wymienny przez AKTYWNY_BOSS): rani go
  tylko rycerz, zasypuje drogę wiernych, słabnie od modlitwy trzech pobożnych, bez niej się zrasta
- Pasek fali nad polem gry (która fala, ilu zostało, życie bossa), alarm z radą przy każdej fali,
  kamienne sylwetki Strażników i bossa (widoczne także w skale), karta Strażnika
- Fale i boss przeżywają zapis gry

## Remake v1 (komputer) — etap 2
- Kamienni rycerze w 5 gniazdach w skale (po 2–3, z boku osi siedziba–rdzeń, z dala od magmy i wody);
  słaby żar, gdy ktoś jest blisko; dokopanie budzi ich jako weteranów (najedzonych), z przejściem do tunelu
- Szept „Przemyśl i kop” (robotnik, 6 wiary): klęczy i prosi o znak, potem kopie tunel ku gniazdu
  wzdłuż prostej, obchodzi ogień, wodę i przepaści; trzy tory — jeden kopacz trafia ~1/3, trzech na pewno
  (w testach 19/20 światów); kopacz ku znakowi czeka na dostawę jedzenia jak kopacze drogi
- Weterani: po 4 min, póki najedzeni i lud wierny — +30% siły, szybkości, kopania, modlitwy; jasna aureola;
  na karcie „póki najedzony” albo „weteran bez premii” z powodem
- Rycerze poza wartą pilnują obozu z jedzeniem (stały posterunek); wartę pod rdzeniem trzymają, gdy jest
  tam obóz z jedzeniem; głodnieją wolniej (×0,35)
- Poprawka ruchu: po klamrach w bok postać się trzyma (wcześniej zjeżdżała szybem i wspinała się w kółko)
- Pobożni wysłani pod rdzeń czekają przy obozie frontowym (modląc się), aż robotnicy dokopią drogę —
  nie stoją już przy czole między kopaczami; gdy droga gotowa, schodzą razem
- Rycerze idą z wyprawą: do obozu frontowego, a gdy pobożni modlą się pod rdzeniem — na wartę

## Remake v1 (komputer) — etap 1
- Jeden lud: pobożni, robotnicy, rycerze (zamiast wielu ras)
- Bez narodzin: co 15 s skała wydaje wybraną rolę za krew (osłabiony przez minutę)
- Krew jako zasób: zapas, śmierci, ofiara, samookaleczenie pobożnego
- Spiżarnia w siedzibie; robotnicy znoszą jedzenie; bez rudy
- Wędrowna siedziba i obozy odciętych; ołtarz nie zamurowuje już nikogo
- Bez snu góry: przegrana, gdy nie da się już wygrać
- Poprawki po grze: mniej postaci (start 3/3/1, limit 14, skała co 20 s); nowi wychodzą przy największej grupie
- Robotnicy kopią w poziomie wokół siedziby, nie przebijają się do jaskiń i trzymają się z dala od rdzenia
- Lud nie wchodzi w przepaści, a tam, którędy przeszedł, wbija klamry — każdą drogą w dół da się wrócić
- Spiżarnia w każdym obozie; robotnicy donoszą jedzenie pobożnym i rycerzom tam, gdzie stoją
  (z najbliższego obozu z jedzeniem, a gdy tam pusto — z poprzedniego), sami jedzą z najbliższej spiżarni
- Pod rdzeniem porządek: pobożni w szeregu co dwa kafle, rycerze na warcie po bokach przedsionka
- Szept „przerwij modlitwę” (za darmo, na minutę); czytelne podpisy siedziby i obozów
- Zamiary: każda postać ma cel (np. „przekopuje korytarz na wschód”, „niesie jedzenie: pobożny #4”,
  „modli się przy obozie”, „pilnuje obozu”) i trzyma się go ~10 s albo do osiągnięcia — zamiast
  losować zajęcie co ułamek sekundy; zamiar widać na karcie postaci
- Pielgrzym wysłany pod rdzeń wraca do wyprawy po każdym przerwaniu, idzie drogą wiernych
  i nie spada z niej w magmę
- Aureola: jasna przy wzmocnieniu, czerwona przy osłabieniu; na karcie nazwa stanu, skutek i kiedy minie
- Drogę do rdzenia kopią robotnicy (do 3 naraz) — góra tylko osusza kreskę i drąży sama, gdy nikt nie kopie;
  pielgrzymi idą wykopaną drogą, nie kują jej sami; modlitwa już nie karmi — karmią dostawy
- Lud nie spada: nad pustką schodzi po klamrach, a którędy zszedł, tamtędy wróci (koniec z uwięzieniem na półce)
- Pobożni i rycerze stacjonują przy obozie frontowym (najbliżej rdzenia); nowi idą za postępem
- Grzyb posadzony przy obozie robotnicy znoszą do jego spiżarni; podpis obozu pokazuje też grzyb obok
- Ucieczka przed wodą, zalana siedziba przenosi się na suche miejsce
- Obozy i siedziba (także na starcie) stają na płaskich półkach szerokich na ≥5 kafli i wysokich na ≥3 (najchętniej przy grzybie); bez takiego miejsca obóz nie powstaje; nowy obóz najwyżej co minutę
- Koniec lewitowania: schodzący po klamrach nie zatrzymuje się w powietrzu
- Głodny przy pełnej spiżarni: pobożni i rycerze z jedzeniem w zasięgu ~10 kafli jedzą sami, nie czekają na dostawę;
  kopacze drogi przerywają pracę, by nakarmić pilnie głodnych; robotnicy zaopatrują obóz frontowy;
  kurier bez jedzenia nie blokuje już dostawy

## v4.2 beta (komputer)
- Płatny wybór na karcie drożeje o 50% za każde wcześniejsze kupno w tej partii (karta to pokazuje)
- Limit krwi 150 zamiast 250; karty „pierwszej krwi” rzadziej
- Ustawienie „Jasność świata” (domyślnie 125%) — korytarze i mieszkańców widać od razu
- Balans (automat, 16 światów, surowa): 16/16 wygranych, mediana 9,8 min, partie 6–19 min

## v4.1 beta (komputer)
- Cechy nacji: pobożni, płodni, wojowniczy, kopacze, długowieczni, skromni — zaleta i wada
- Łańcuchy kart: heretyk, proroctwo, wdzięczni, ozdrowieńcy, pomsta — wybory wracają po czasie
- Świat dnia: ta sama góra dla każdego przez cały dzień, najlepszy czas zapamiętany
- Osiągnięcia: 11 celów dodatkowych, lista w menu i nowe zdobycze na ekranie końcowym
- Skutki odroczone przeżywają zapis gry
- „Nowa gra” otwiera okno wyboru trudności: łaskawa, surowa, koszmar (też z ekranu końcowego i po samouczku)

## v3 — poprawka
- Płynniej przy dużej liczbie jednostek (APK i v3 remake)

## v4 beta (komputer)
- Tryb deweloperski: okienko z logami świata i narzędziami
- Karty z odroczonym skutkiem: układ z głębią, przysięga dwóch nacji
- Trudność „Koszmar”
- Statystyki partii na ekranie końcowym
- Dziennik: inspektor postaci i kafla, pauza z krokami, wyszukiwarka, zapis do .txt, ziarno świata, licznik klatek
- Płynniej przy tłumie: postacie rysowane z gotowych szkiców (3–6× szybciej przy setkach jednostek)

## Android v3
- Karty wydarzeń z wyborem — główny sposób grania
- Tylko 3 ryty: Nakarm, Szepnij, Cud
- Wierni sami docierają pod rdzeń — wygrana w ok. 10 minut
- Wiara, krew, oddanie i sen jako liczby u góry ekranu
- Zawsze poziomo

## Android v2
- Bez Skazy, Otchłani i trucizny
- Szept „módl się” posyła wiernego pod rdzeń
- Łatwiejsza i lepiej wytłumaczona wiara

## Android v1
- Osobna wersja na telefon: dotyk, pełny ekran, przycisk „wstecz”
- Aplikacja APK do pobrania

## PC
- Grywalna partia, samouczek, atlas, pauza z planem
