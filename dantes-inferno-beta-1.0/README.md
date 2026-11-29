# TRZEWIA — Dante's Inferno beta 1.0 (komputer)

**Dante's Inferno beta 1.0** to dawny „Krąg Trzeci (beta)” — gra na bazie **Alphy 1** przeniesiona do **trzeciego kręgu
piekła Dantego**, kręgu żarłoków (Piekło, pieśń VI): film na początek, lej piekła w burzy, setki potępionych, Cerber
z trzema paskami życia (po jednym na głowę — wygrywa się, ścinając wszystkie trzy). Pod tą nazwą trafiła na `main`
(29.11, prośba użytkownika: „daj tę wersję gry na main pt. Dante's Inferno beta 1.0”); folder `krag-3-beta/` nazywa się
teraz `dantes-inferno-beta-1.0/`. `alpha-1/` zostaje bez zmian. Zapisy, ustawienia, atlas i osiągnięcia są tu osobne —
klucze zostały te same co w becie (`trzewia-krag-3-beta:`), żeby zapisane partie i ustawienia się nie zgubiły.

Do pobrania (jeden plik, bez instalacji): [**dantes-inferno-beta-1.0.html**](https://github.com/kanalpatryk-netizen/Trzewoa/releases/latest/download/dantes-inferno-beta-1.0.html)
— buduje go automat przy każdej zmianie na `main` (`.github/workflows/gra.yml`).

Uruchomienie ze źródeł: `npm ci`, potem `npm run dev` (podgląd) albo `npm run pack` (jeden plik `trzewia.html`).

## Fabuła (2. podejście, po uwagach użytkownika 15.11)
Piekło to lej wbity w ziemię aż po jej środek. Trzeci krąg należy do żarłoków: leżą tysiącami w błocie, pod wiecznym
deszczem z gradem, a nad nimi stoi Cerber, szarpie ich i obdziera ze skóry (Piekło, pieśń VI). Przeszedł tędy żywy
człowiek z przewodnikiem. Przewodnik rzucił Cerberowi garść ziemi w paszcze i obaj zeszli niżej. Sześciu żarłoków
to widziało i wstało z błota:
- trzech **grabarzy**: za życia kopali groby, więc kopią i teraz;
- dwóch **mnichów**: modlili się z pełnymi ustami, ale pamiętają modlitwy;
- **rycerz**: przejadł majątek, ale nie zapomniał miecza.

Gracz jest **trzewiami kręgu**, czyli ziemią, która trawi żarłoków. Szóstka schodzi w nią, żeby dokopać się do
zapieczętowanego zejścia do kręgu czwartego. Kosz resztek spuszczają im inni potępieni. Gdy mnisi skruszą modlitwą
pieczęć, Cerber zeskakuje za nimi. Wygrana to „Zejście do kręgu czwartego”.

## Wstęp: film i scena wejścia (`src/app/film-kregu.ts`, `src/app/wstep-kregu.ts`)
- **Film (ok. 75 s)**: jeden ciągły przerywnik jak w grach (po uwadze z 15.11 „to nie jest komiks, tylko dość brutalna
  opowieść”): kamera jedzie, najeżdża i trzęsie się przy uderzeniach, cięcia między ujęciami, kinowe napisy (narrator
  kursywą, kwestie z myślnikiem), ziarno, krwawa gradacja i winieta. Bez dymków, ramek i wyrazów dźwiękonaśladowczych.
  Niebo i ląd jak w grze (5. podejście): burzowy strop z krwawym spodem, pioruny, tarasy leja z sylwetkami potępionych,
  wicher kręgu II, łuna dna nad horyzontem, deszcz z gradem i brudnym śniegiem, w kałużach odbija się czerwień.
  Kolejne ujęcia:
  1. zjazd z nieba na krąg w deszczu;
  2. dwóch żarłoków bije się o ochłap;
  3. ziemia drży i za wzgórzem wyrastają trzy łby;
  4. rzeź: Cerber patroszy jednego i ciska trupem, drugiego rozrywa na pół (kamera najeżdża, trzewia wypadają, fontanna
     krwi), trzeciego miażdży łapą (głowa odskakuje) i połyka, czwartemu odrywa rękę;
  5. pojawiają się Dante i Wergiliusz (ciemne sylwetki w deszczu), Cerber ryczy z zakrwawionymi paszczami;
  6. trzy ujęcia: Wergiliusz schyla się, prostuje z garściami błota i ciska je w trzy gardła;
  7. pies żre, a wędrowcy schodzą w dół;
  8. żarłocy leżą twarzą w błocie — jeden unosi głowę: „Ktoś to widział”;
  9. trzy ujęcia: grabarz wyciąga łopatę, mnich się modli, rycerz wyciąga miecz;
  10. szóstka razem: „Zejdziemy i my”;
  11. kamera schodzi w trzewia: warstwy mułu, kości, wciągane ciała, żyły ziemi, pieczęć z płaskorzeźbą Cerbera;
  12. Cerber podnosi łby znad trupa, na koniec pojawia się tytuł.

  Esc pomija film.
- **Scena wejścia bez sterowania**: szóstka wstaje z błota, idzie przez krąg i schodzi po linie do sali. Dopiero po
  „Teraz ty.” gracz przejmuje kontrolę.
- **Potępieni** w filmie i w grze to ten sam nagi, ciężki żarłok z modelu 3D (`src/render/czlowiek3d.ts`), składany
  z wypieczonych części na stawach z `src/render/ludzik.ts` (`src/render/zarlok-sprite.ts`, obrazki w `obrazy/zarlok/`).
  Od 5. podejścia zbudowany jak prawdziwe ciało: ludzkie proporcje (głowa ~1/7,5 wzrostu), twarz z powiekami, gałkami
  ocznymi, nosem, wargami, zębami i uszami, kilkudniowy zarost, krótkie mokre włosy; obojczyki, piersi, żebra pod
  tłuszczem, brzuch nad łonem, pośladki, mięśnie kończyn, kolana, łokcie, dłonie z palcami i paznokciami, stopy
  z palcami. Skóra żywa (twarz, dłonie i stopy czerwieńsze, żyły, brud, krople deszczu), oświetlona po piekielnemu:
  słabe zimne światło z góry i czerwona łuna od dołu. Stawy chowają się pod rodzicem (kolano pod udem, łokieć pod
  ramieniem) — bez „kulek” manekina.
  Leży, czołga się, wyje, żre, błąka się i bije o ochłap, a da się go też trzymać w paszczy, rozerwać i zjeść. Rany są
  dosłowne: rozerwanie w pasie z poszarpanym przekrojem (tłuszcz, mięso, kręgosłup) i wywleczonymi jelitami, rozpruty
  brzuch, oderwana głowa, kikuty, kupa trzewi.

## Krąg (`src/render/krag-swiat.ts`, `src/render/potepieni.ts`)
- **Kształt leja (piekło Dantego, 5. podejście; `src/render/pieklo.ts`):** nad powierzchnią widać wnętrze leja —
  tarasy wyższych kręgów jak poszarpane urwiska (filary skały, rysy, zacieki), od dołu rozgrzane czerwoną łuną
  niższych kręgów. W Przedsionku nijacy biegną gęsiego za białą chorągwią, w Otchłani stoi zamek o siedmiu murach
  w półkuli bladego światła, nad kręgiem II huczy wicher i niesie setki koziołkujących ciał, na drugim brzegu naszego
  kręgu leżą w błocie żarłocy. Nad wszystkim burzowy strop z wymionami, podświetlony od spodu na krwawo; co kilka
  sekund (w ulewie częściej) błyskawica wybiela lej i bije piorun. Z otchłani lecą iskry. Po prawej taras kończy się
  przepaścią do kręgu czwartego: w dole żarzą się mury i wieże miasta Dis, bije łuna, kłębi się dym. Kamera sięga
  wysoko nad taras.
- **Deszcz i błoto:** wieczny deszcz w dwóch warstwach (w dole kadru krople łapią łunę), zawsze trochę gradu
  i brudnego śniegu, rozpryski na błocie, mgła smrodu przy ziemi. Taras pokrywa cuchnące błoto z tłustym połyskiem,
  kałuże odbijają czerwone niebo i drżą od kropel, w błocie leżą kości, czaszki (też wieprza — Ciacco), żebra,
  gnijące ochłapy z robactwem, skorupy dzbanów, grad, a co kilkanaście kroków szczątki rozszarpanych (ręka, głowa,
  trzewia) w kałużach krwi. Cały obraz ma krwawo-brunatną gradację.
- **Potępieni wszędzie:** ok. 200 żarłoków na tarasie i w pustkach pod nim (jaskinie, ruiny, sala, krypta przy pieczęci).
  Mają wzrost naszych postaci; to ten sam żarłok z modelu 3D co w filmie (blada, brudna, mokra skóra). Każdy ma swoją
  czynność i rytm: leży i drga w błocie, klęczy i wyje w deszcz, żre błoto, grzebie
  w nim, błąka się, dwóch szarpie się o resztki. W ścianach wykutych korytarzy tkwią twarze i ręce wciąganych przez
  ziemię żarłoków.
- **Cerber nie siedzi w lochu.** Krąży po tarasie i przy każdym postoju (co ok. 6 s gry) zabija żarłoka jednym
  z pięciu sposobów (`src/render/zabijanie.ts`): szarpie i ciska trupem, rozrywa dwiema głowami na pół, połyka w całości,
  miażdży łapą i żre we trzy łby, podrzuca i chwyta w paszczę (głowa odpada). Zostają szczątki i kałuże krwi, a po
  ok. minucie cień znów leży w błocie (`zabiciaCerbera` w `src/sim/krag.ts`).
  Gdy jest blisko szybu, kiedy kosz rusza w dół, pożera 25% porcji. W lochu na dnie jest **pieczęć zejścia**:
  kamienne koło z wyrytym trójgłowym psem, skute łańcuchami. Modlitwa ją kruszy (rysy świecą łuną kręgu czwartego),
  a gdy pęknie, Cerber zeskakuje z góry, ląduje i wyje na trzy gardła.
- **Więcej krwi przy zabijaniu (5. podejście):** tętnice biją pulsującym łukiem i rozpryskują się w błocie, przy
  rozerwaniu wybucha krwawa mgiełka, lecą strzępy mięsa, skóry z tłuszczem i jelit (lądują w błocie), między
  rozrywanymi połówkami ciągnie się sznur jelit, krople rozpłaszczają się na ziemi, kałuże są większe i otacza je
  rozbryzg. Przekroje ran wyglądają jak mięso: skóra, żółty tłuszcz w zrazikach, włókniste mięśnie, krew zbiera się
  w zagłębieniach; krew na skórze to zacieki, smugi i krople — najgęściej przy ranie.
- Wóz z resztkami ciągną zaprzęgnięci potępieni zamiast koni. Role w księdze to grabarze, mnisi i rycerz.

## Loch, w którym walczy się z Cerberem (`src/render/pieklo-lochu.ts`, `src/render/pomnik.ts`)
- Po murach spływa krew spod sklepienia (zacieki, odciski dłoni), nad koszami ognia ściany są okopcone, a ich żar
  czerwieni mury i sypie iskry pod sklepienie.
- W przęsłach wiszą na łańcuchach powieszeni za nadgarstki potępieni (kołyszą się, kapie z nich krew w kałuże), pod
  murami leżą kopce czaszek i kości, posadzkę znaczą krwawe smugi wleczonych ciał.
- Z rozbitej pieczęci (zejście do kręgu czwartego) buchają jęzory ognia, kłębi się dym, lecą iskry, a łuna oświetla
  arenę od dołu.

## Mechaniki (`src/sim/krag.ts`, liczby: `src/nastawy/krag.ts`)
- **Obżarstwo.** Gdy w koszu jest jedzenia w bród, szóstka je ponad głód. Obżarty jest wolniejszy, słabiej kuje
  i bije (zielonkawe smugi smrodu nad głową), a przejedzony pada twarzą w błoto i leży ok. 10 s.
- **Ulewa.** Leje zawsze, a co jakiś czas przychodzi ulewa z gradem, śniegiem i błyskawicami. Zimno przyspiesza
  głód (×1,15), a błoto spowalnia krok (×0,9). Ze stropów tuneli kapie woda.
- **Okup dla Cerbera.** W walce ktoś z szóstki (najczęściej rycerz) rzuca Cerberowi garść jedzenia w paszcze, jak
  przewodnik w pieśni VI. Głowy żrą i przez 2,5 s nie gryzą. Kosztuje to 2 porcje.
- **Cerber podjada kosz** na tarasie (patrz wyżej).

## Cerber (`src/render/cerber3d.ts`, `src/render/cerber-sprite.ts`, `src/render/cerber-boss.ts`)
Model 3D według obrazka referencyjnego (muskularny pies, krótka lśniąca sierść, kudły na piersi, kolce na grzbiecie,
wężowy ogon w łuskach, łapy z pazurami) i trzy różne głowy: doberman z przyciętymi uszami, wilk z kryzą, pitbull
z szeroką czaszką — z fałdami warg, dziąsłami, pełnym uzębieniem, językiem, śliną i krwią. Bryły zlewają się w jedno
ciało (pola odległości, shader WebGL2 w `src/render/gl3d.ts`: sierść z połyskiem wzdłuż włosa, krótki włos na
krawędziach, cienie, zacienienie, krew w zaciekach, przekroje ran).

Render jest za wolny, by liczyć go w grze, więc model **wypieka się raz do obrazków** (`obrazy/cerber/`, położenia
w `src/render/cerber-wypiek.ts`): klatki chodu, stania dęba, przysiadu, leżenia, odrzutu i kamienia, ogon, trzy szyje
i głowy w 4 kątach × 5 rozwarciach paszczy × 2 stopniach krwi. Gra składa z nich Cerbera według szkieletu
(`src/render/cerber-rig.ts`) — na kręgu, przy zabijaniu, na pieczęci (płaskorzeźba i posąg), w skoku, w walce
i przy konaniu.

**Walka (5. podejście, `src/render/cerber-boss.ts`, ruchy w `src/nastawy/walka.ts`):** każdy cios Cerbera ma własną
animację z tych samych tików co w symulacji — głowa cofa się, rzuca i kłapie (z rozmazaną smugą, szarpnięciem po
ugryzieniu i bryzgiem krwi z paszczy), łapa zamachuje się i wali z góry, Cerber skacze, przypada na przednie łapy,
staje dęba i uderza w ziemię (fala uderzeniowa), przyciska ofiarę łapą, zieje ogniem, smaga ogonem, wyje na trzy
gardła. Nowe klatki ciała (zamach łapą, skok, przypadnięcie) są wypieczone z modelu 3D.

**Trzy paski życia — po jednym na głowę (prośba użytkownika 16.11):** życie Cerbera dzieli się na trzy równe paski,
widoczne na górze ekranu w kolejności ścinania: pitbull, wilk, doberman (`SCIECIE_GLOW` w `src/nastawy/walka.ts`,
paski w `src/sim/walka.ts`: `glowyCerbera`, `pasekGlowy`). Rany zbijają pasek bieżącej głowy, ale nie niżej niż do
zera — **pustą głowę trzeba ściąć**: łeb zwisa bezwładnie z rozdziawioną paszczą i gasnącymi oczami (nie gryzie), pies
pada na przednie łapy, a na pasku miga „zetnij!”. Rycerz rzuca się wtedy do ciosu „Ścięcie głowy” (doskok i cięcie
z wyskoku, nie do zablokowania; wolno go użyć, gdy z paska zostało najwyżej 30%, a cios zabiera resztę paska). Gdy
rycerza nie ma już wśród żywych, pustą głowę odrąbie każdy, kto w nią trafi (walka nie utknie). Z kikuta szyi tryska krew
(przekrój: futro, mięso, kręgi), ścięta głowa spada na ziemię w kałużę, Cerber chwieje się i słabiej gryzie (−15% na
każdą głowę), a kronika to odnotowuje. Bez modlitwy wiernych pies zrasta się, ale tylko w pasku bieżącej głowy — ścięte
nie odrastają. **Wygrywa się, ścinając wszystkie trzy głowy:** po trzeciej bezgłowe cielsko wali się we własną krew
(bez dawnej złotej poświaty) i potępieni schodzą do kręgu czwartego.

Dawny rysunek 2D (`src/render/cerber.ts`) zostaje tylko na chwilę wczytywania obrazków.

**Nowy wypiek** (po zmianie modelu): `npm run dev`, potem
`node scripts/wypiek-cerbera.mjs http://localhost:5180` (Cerber) albo `... --zarlok` (żarłok i rany); drugi argument
zawęża do części o danym przedrostku (np. `glowa-1`). Podglądy w `narzedzia/`: model Cerbera i żarłoka
na żywo (`podglad-cerbera-3d.html`, `podglad-zarloka-3d.html`) i składanie z obrazków (`podglad-skladania.html`).

## Próby bota (`node scripts/proby-graczy.mjs $PWD <ziarno> rozsadny 40 plik.log`)
Ziarna 3, 5, 11 i 13 kończą się wygraną w ok. 15 minut gry, ziarno 7 przegrywa z głodu (po zmianach z 2. podejścia, z Cerberem podjadającym kosz). W Alphie 1 bot wygrywa na tych
ziarnach w 14–16 minut. Pierwsze, ostrzejsze liczby ulewy i obżarstwa przegrywały 2 z 2 partii, stąd obecne łagodniejsze.

## Czego nie ruszano (do zrobienia, jeśli wersja się przyjmie)
Ikony i ryciny w księdze, freski w atlasie, menu i samouczek mają jeszcze motywy z Alphy 1. Stary film intro
(`filmy/intro.mp4`) leci przed menu, a plansze kręgu dopiero po „Nowej grze”.
