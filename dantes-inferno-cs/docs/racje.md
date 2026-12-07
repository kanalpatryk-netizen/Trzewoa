# Racje i mózg w księdze (7.12)

Prośba użytkownika: „Teraz dodaj system racji, daj go gdzieś w księdze, racje od najmniejszych do największych 0,25 0,50
1 (normalne) 1,25 1,50, 2. Oraz dodaj do księgi też jakiś rysunek, najlepiej mózg, który będzie się stawał coraz bardziej
zepsuty, im gorszy jest stan psychiczny”.

Racje działają tylko tam, gdzie jedzenie jest policzone, czyli w Kręgu ze zmianami z zapasami w krypcie
(`Zapasy.Aktywne`). Poza nim racja jest zawsze 1, a zapis wygląda jak dawniej. Mózg widać wszędzie, gdzie jest obłęd
(`Obled.Aktywny`).

## Racje (`Symulacja/Racje.cs`)

Racja to liczba porcji na jeden kęs. Posiłek je się kęs po kęsie, aż postać się naje. Mniejszy kęs syci mniej, ale
nie proporcjonalnie: kęs racji *r* zdejmuje tyle głodu co √*r* zwykłej porcji. W efekcie:

- jedzenia schodzi √*r* tyle co przy racji 1;
- przy małych racjach głód wraca szybciej, więc postacie częściej chodzą jeść i mniej pracują; przy dużych odwrotnie.

| racja | nazwa | jedzenia schodzi | siła, szybkość, kopanie, modlitwa | leczenie | każdy przyrost obłędu |
|---|---|---|---|---|---|
| 0,25 | głodowa | ×0,5 | −20% | ×0,3 | ×2,5 |
| 0,50 | skąpa | ×0,71 | −10% | ×0,6 | ×1,6 |
| **1** | zwykła | ×1 | — | ×1 | ×1 |
| 1,25 | suta | ×1,12 | +4% | ×1,2 | ×0,85 |
| 1,50 | suta | ×1,22 | +7% | ×1,4 | ×0,7 |
| 2 | podwójna | ×1,41 | +10% | ×1,7 | ×0,5 |

- **Siła i praca** działają przez `Lud.mnoznik` (szybkość, kopanie, modlitwa, siła). Przy racji innej niż 1 w stanach
  postaci widać „racja 0,25 (głodowa)”.
- **Leczenie** obejmuje leczenie kęsem i gojenie najedzonego z czasem.
- **Obłęd**: mnożnik działa na każdy przyrost (`Obled.Dodaj`): z upływu czasu, z jedzenia trupów i z krzyku pożartego.
  Nie działa tylko na wstrząs z panelu dewelopera. Głód szkodzi umysłowi bardziej, niż mniejszy kęs mięsa go oszczędza.
  W pierwszej wersji mnożnik działał tylko na upływ czasu i boty pokazały, że głodowa racja wtedy *zmniejszała* obłęd,
  bo jadło się mniej trupów.
- **Obżarstwo** (`Krag.zarloczy`): przy racji mniejszej od 1 nikt się nie obżera.
- Każdy pojemnik je się kęsami racji: wiadro, worek, wór niesiony i leżący, taras, niesiony trup, rzeźnia
  (`Stworzenia1/6`, `Tobolki`, `Zapasy`, `Mieso`). Przy racji 1 rachunek jest liczbowo taki sam jak dawniej, więc
  dawne testy i boty się nie zmieniają.
- Stan zapisuje się w `StanLudu.racja`; brak pola (null) oznacza rację 1. Każda zmiana trafia do kroniki (klucz
  „racje”).

**Ryzyko głodowej racji:** postać może umrzeć z głodu przy pełnej krypcie. Kęs syci za mało, a posiłek ma najwyżej
cztery kęsy. W botach zdarzyło się to w 1 partii na 8.

## W księdze

- **Plakietka „racja 1”** stoi przy liczbie jedzenia, w prawej kolumnie „Zasoby”. Przy racjach mniejszych od 1 jest
  czerwona, przy większych złota. Dymek po najechaniu podaje skutki, a dotknięcie otwiera okno racji.
- **Okno racji** (`Rysunek/Interfejs/OknoRacji.cs`) to jasna tablica, jak okno małego zapasu. Zawiera krótkie
  objaśnienie, liczbę porcji w worach i wiadrach oraz sześć wierszy od 0,25 do 2. Każdy wiersz pokazuje liczbę,
  nazwę, skutki i miskę z tyloma kawałkami, ile ćwiartek porcji ma racja. Bieżąca racja ma złotą ramkę.
  - Dotknięcie racji ją ustawia, wypisuje komunikat i zamyka okno.
  - Okno zamyka też dotknięcie poza nim, krzyżyk albo Esc. Czas biegnie dalej.
- **Nowa strona księgi** (`Ksiega.cs`, sekcja „strony księgi”). Użytkownik poprawił pierwszą wersję: „Mózg nie ma
  być w karcie potępionych… Dodaj możliwość otwarcia nowej strony w tej księdze i dodaj animacje tego, i tam daj ten
  mózg — to ma być mała ikonka i bez napisów”.
  - **Róg kartki:** na dole prawej karty jest zagięty róg. Pod wskaźnikiem zagina się mocniej i lekko faluje.
    Kliknięcie przewraca kartkę, a na nowej stronie róg na dole lewej karty przewraca ją z powrotem. Rogu nie ma
    tam, gdzie nie ma obłędu (`Obled.Aktywny`); wtedy księga zawsze jest na pierwszej stronie.
  - **Animacja (620 ms, z dźwiękiem kartki):** kartka obraca się wokół grzbietu. Z przodu ma „Zasoby”, z tyłu nową
    stronę. Z boku widać ją coraz węższą, w pół obrotu ciemnieje i lekko się unosi, a na karty pod spodem rzuca
    cień. W trakcie ruchu księga nie reaguje na mysz.
  - **Nowa strona:** na środku lewej karty jest mały mózg ludu (`Rysunek/Interfejs/Mozg.cs`, najwyżej 64 px
    szerokości), bez ramki i bez napisów. Prawa karta jest na razie pusta.
  - **Co rysuje mózg:** średnią obłędu żywych z obłędem najgorszego, więc jeden obłąkany też psuje obraz. Obraz
    zmienia się płynnie, więc nie przeskakuje z obrazu na obraz (np. gdy obłąkany zginie). Pod mózgiem w pergamin
    wsiąka plama: ledwie rdzawa, gdy mózg jest zdrowy, a brunatnozielona, gdy gnije.
  - **Dymek** (tylko pod wskaźnikiem): stan, obłęd średnio i najgorzej (kto), liczba obłąkanych z dopiskiem, że
    obłędu nie da się uleczyć (7.12), oraz to, jak bieżąca racja zmienia obłęd.
  - Nowa gra zawsze zaczyna na pierwszej stronie (`Ksiega.ustawStrone(0)`).
  - **Okruchy kruszców i loty zasobów** na nowej stronie wpadają pod zagięty róg (do strony z zasobami), a nie na
    pustą prawą kartę.

### Księga z nadpalonego pergaminu (7.12)

Prośba użytkownika: „Ulepsz wygląd książki. Ma wyglądać realistycznie, na poniszczoną, lekko zwęgloną, z pergaminu.
Jak najbardziej ma oddawać mroczny kontekst tej gry” (`Rysunek/Interfejs/KsiegaPergamin.cs`, nowy).
- **Otwarta księga leżąca na stole.** Pierwsza wersja miała szeroką skórzaną ramkę z okuciami i ściegiem oraz ciemne
  pola pod postaciami. Użytkownik: „wygląda jakby była położona na jakiejś płycie i ma wgłębienia przy postaciach.
  Absolutnie nie wygląda to realistycznie”. Teraz:
  - spod kart wystają tylko brzegi desek okładki obciągniętych ciemną, przetartą i osmaloną skórą (z dołu widać
    grubość deski);
  - pod wierzchnimi kartami widać grubość bloku kart: dziesięć cienkich warstw z nadpalonymi brzegami, przesuniętych
    na zewnątrz i w dół (patrzymy lekko z przodu);
  - karty wyginają się w rynnę grzbietu: górny brzeg opada ku grzbietowi, a dolny się podnosi. Przy grzbiecie jest
    głęboki cień, kawałek dalej jaśniejszy grzbiet fali, a przy zewnętrznym brzegu karta lekko ciemnieje. W szczelinie
    przy grzbiecie, u góry i u dołu, widać kapitałki z pasków nici;
  - pod księgą leży miękki cień na podłoże;
  - postacie ról są narysowane wprost na pergaminie, bez ciemnego tła: z cieniem pod stopami i kreskami ziemi,
    w cienkiej podwójnej ramce atramentem. Pod wskaźnikiem ramka jest mocniejsza, a zaznaczona rola ma złoconą ramkę.
- **Karty:** pergamin z plamami, włóknami, rdzawymi kropkami (foxing), pofalowaniem, zaciekiem, zagięciem, brudem
  od palców przy dolnym rogu i ledwie widocznym zeskrobanym pismem (palimpsest). Do tego zaschnięta krew na
  zewnętrznym marginesie (żeby nie zasłaniała pisma): krople z bryzgami, na pierwszej stronie zaciek z górnego brzegu
  lewej karty i krwawy odcisk palca na prawej.
- **Nadpalone brzegi:** górny, zewnętrzny i dolny brzeg jest poszarpany i wyżarty, z nierównym brązowym osmaleniem,
  czarną obwódką, sadzą i pęknięciami w głąb. Przy grzbiecie brzeg jest prosty, a w rynnie cień. Pod wierzchnimi
  kartami leży stos kart, też osmalonych, widoczny tam, gdzie ogień wgryzł się głębiej. Zagięty róg kartki to
  odwrotna strona pergaminu z jasnym zgięciem i zwęglonymi brzegami.
- **Pismo:** atrament, nagłówki czerwienią rubryk, liczby zasobów w ciemnych barwach (złoto, krew, żelazo), żeby
  księga dalej czytała się łatwo. Odznaki ról i pieczęć Nakarm to czerwony wosk (pusta rola — szary).
  Plakietka racji jest obwiedziona atramentem (głodowa — czerwienią, obfita — złotem). Dymki zostały ciemne.
- **Kartka przewracana** to ta sama nadpalona kartka przez cały obrót: prawa karta pierwszej strony jest z tyłu
  lewą kartą nowej strony (odbitą).
- Wszystko ma stałe ziarno. Karty rysują się raz na rozmiar jako obrazy, a okładka z cieniem i kartami rozkładówki
  leży w pamięci w pikselach ekranu, więc klatka ją tylko kopiuje. Zwinięta księga (walka z bossem) jest bez zmian.

### Jak psuje się mózg (z: 0…1)

`z` to średnia ze średniego i najgorszego stopnia obłędu na skali gracza (`Obled.Skala`: niepokój od 0,3, obłąkanie od
0,6, pełny obłęd od 0,95 — tak samo po obniżeniu progów obłędu w 7.12).

| z | wygląd |
|---|---|
| 0 | różowy, gładko pofałdowany, ledwie pulsuje |
| 0,2+ | szarzeje, wychodzą czerwone żyłki, bruzdy ciemnieją i się wyginają |
| 0,3+ | pęknięcia od brzegu do środka |
| 0,4+ | sine plamy z żółtozieloną obwódką |
| 0,55+ | obrys się marszczy i zapada, z dołu cieknie czarna posoka |
| 0,6+ | drga nierówno (napady) |
| 0,75+ | w płacie czołowym wygniła dziura, kolor brunatnoczarny |
| 0,85+ | z dziury wychodzą białe robaki |

Wszystko ma stałe ziarno: ten sam stan wygląda zawsze tak samo, poza ruchem w czasie.

## Boty

Style rozsadny i speedrun, ziarna 1–4: po 8 partii na rację. Bot nie zmienia racji, tylko gra przy ustawionej
(zmienna `RACJA`).

| racja | wygrane | czas (min) | z głodu | pożarci | 1. wyprawa (min) | zapasy puste | trupów zniesiono | obłęd śr. |
|---|---|---|---|---|---|---|---|---|
| 0,25 | 7/8 | 17,2–20,2 | 3 (jedna partia) | 0 | 6,9–9,9 | 0 partii | 5–10 | 0,12–0,25 |
| 0,50 | 8/8 | 15,3–18,5 | 0 | 2 | 4,8–6,2 | 0 | 5–11 | 0,07–0,11 |
| 1 | 8/8 | 16,2–19,2 | 0 | 0 | 3,6–4,1 | 0 | 10–14 | 0,08–0,11 |
| 2 | 8/8 | 13,9–17,2 | 0 | 3 | 2,2–2,5 | 6 partii | 12–20 | 0,06–0,08 |

Małe racje odsuwają pierwszą wyprawę po trupy (zapasy topnieją wolniej) kosztem pracy i umysłu. Podwójna racja
szybko opróżnia krypty: częściej trzeba iść po trupy i częściej ktoś wpada w paszczę Cerbera, ale lud jest silniejszy
i najspokojniejszy.

## Testy

- `RacjeTesty`:
  - poziomy, napisy i odmiana;
  - poza kręgiem racji nie ma;
  - ustawienie trafia do kroniki i zapisu (racja 1 to null);
  - kęs syci jak √*r*;
  - skutki na siłę, leczenie i obłęd (wstrząs bez mnożnika);
  - ten sam świat przez 3 minuty: przy 0,25 zjadają 10 porcji, przy 1 — 25, przy 2 — 29;
  - stany mózgu słowem.
- `KsiegaTesty`: arkusz z dymkiem nad głodową racją oraz z kartką przewróconą kliknięciem w róg na nową stronę
  (mózg w obłędzie, dymek) i z powrotem.
  - Po 1,8 s zegara kartka leży.
  - Na nowej stronie nie ma ról ani racji.
  - Róg kartki jest tylko przy obłędzie, a plakietka „racje” tylko tam, gdzie są racje.
