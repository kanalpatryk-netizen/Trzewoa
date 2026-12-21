# TRZEWIA — wizja gry

Ta strona mówi, czym gra jest i czym nie jest. Każdy nowy pomysł — nasz, testerów albo prośba do Claude'a — przechodzi
przez „Sito” niżej. Jeśli gra i ta strona zaczną się rozjeżdżać, poprawiamy jedno albo drugie świadomie, nie po cichu.

Stan: 20.12.2026. Najnowsza wersja: [`dantes-inferno-cs/`](dantes-inferno-cs/) (C#, Windows i Linux).

## Decyzje
- Gra nazywa się **TRZEWIA** (nie „Dante's Inferno”), na motywach Boskiej komedii.
- Robimy jedną rzecz: **Krąg Trzeci** w wersji C#. Nic nowego poza nim, dopóki nie jest skończony.
- Tylko komputer (Windows, Linux). Bez telefonu. Projekt Unity (`trzewia-unity/`) porzucony.

## W jednym zdaniu
Sześciu żarłoków z trzeciego kręgu piekła kopie się w ciemności do zapieczętowanego zejścia do kręgu czwartego,
a jedzenie się kończy i nad głowami chodzi Cerber.

Trzeci krąg to kara za obżarstwo, a gra jest o głodzie. Trzewia to wnętrzności tego kręgu: ziemia, która trawi
potępionych. Temat i mechanika mówią to samo — tego się trzymamy.

## Kogo prowadzi gracz
Szóstkę potępionych: **3 grabarzy** (kopią, noszą, chodzą po trupy), **2 mnichów** (modlą się — tylko oni kruszą
pieczęć) i **1 rycerza** (walczy, trzyma wartę). Nikt się nie rodzi i nikt nie dochodzi. Śmierć zostaje na całą
partię, chyba że ołtarz wskrzesi.

Gracz wydaje rozkazy drużynie (zaznacz, wskaż — także miejsce w głębi korytarza). Klik w postać daje bezpośrednie sterowanie nią — na chwile, gdy
trzeba czegoś dokładnie: walka, wyprawa na taras, dźwignia. Reszta szóstki żyje sama: je, śpi, modli się, trzyma wartę.

## Co gracz robi przez 80% czasu
**Kopie w dół i dzieli głód.**
- Wskazuje grabarzom, co kuć i gdzie sypać urobek; wyznacza sypialnię, kuźnię, szyby i liny.
- Pilnuje jedzenia: racje, zapasy w sali, a gdy się skończą — wyprawy na taras po trupy, pod nosem Cerbera.
- Posyła mnichów do modlitwy i patrzy, kto zaczyna wariować.
- Wydaje zasoby w jednym, wspólnym dla całej szóstki drzewie ulepszeń na dole ekranu: obrażenia (płaci się krwią),
  szybkość chodu (jedzeniem), szybkość kopania (srebrem). Ekwipunku nie ma — to był błąd.

Rytuały, wydarzenia, drzewo ulepszeń i reszta to przyprawy. Jeśli zaczynają zajmować więcej uwagi niż kopanie i głód,
coś poszło nie tak.

## Przebieg partii
1. **Zejście.** Szóstka schodzi do sali z ołtarzem. Jedzenie jest, światła prawie nie ma. Pierwsze korytarze,
   pomieszczenia, srebro.
2. **Głód.** Zapasy się kończą: mniejsze racje, trupy z tarasu, rosnący obłęd. Grabarze kopią drogę wiernych do bramy
   lochu.
3. **Pieczęć.** Mnisi modlą się w krypcie, rycerz trzyma wartę, pieczęć pęka w trzech stanach. Pod nią jest ołtarz
   na dnie (dawny posąg).
4. **Cerber.** Mieszka w jaskini w tylnej ścianie tarasu. Po tarasie, tak jak po każdej wykutej pustce pod ziemią, chodzi
   się w trzech wymiarach: jest długi i głęboki, chodzi się po nim w każdą stronę. Kto podejdzie do jaskini za blisko, temu otwiera się oko
   czujności. Gdy oko się otworzy (czerwone), Cerber wybiega i goni. Każda postać, gdy Cerber jest blisko, sama sypie
   mu pyłem w pysk (raz na ok. 20 s, odstrasza go na chwilę). Cała walka toczy się na tarasie: 6000 życia, pancerz 50,
   atak ×2,3. Walczyć może każdy, najlepiej rycerz. Ścięte łby trafiają kolejno do lewego górnego rogu ekranu.
5. **Ofiara.** Łby spadają najwyżej 5 m od Cerbera. Gdy leżą wszystkie, dwaj najsilniejsi sami obwiązują każdy liną,
   wloką na stos, wiążą w tobół, niosą go do szybu, spuszczają, na dole niosą na półkę nad ostatnią kryptą
   i (gdy pieczęć jest już skruszona) rozhuśtują go i zrzucają przez otwór w półce. Przerywnik ok. 20 s: łby w tobole
   zapalają się jeden po drugim, potem ziemia pod szóstką się zapada.

Cel na pierwszą partię człowieka: 30–45 minut (do sprawdzenia w testach; boty kończą w ok. 15–20).

## Wygrana i przegrana
- **Wygrana:** trzy łby Cerbera złożone w ofierze na ołtarzu — ziemia się zapada, szóstka spada w krąg czwarty.
  Napisy końcowe i karta „Krąg Czwarty — wkrótce”.
- **Przegrana:** nie żyje żaden mnich, więc nikt już nie skruszy pieczęci. Najczęściej przez głód.

## Trzy filary
1. **Głód.** Jedzenie jest skończone i każdy kęs coś kosztuje: mniejszą rację, wyprawę pod nos Cerbera albo kawałek
   duszy, gdy je się trupa.
2. **Kopanie w ciemności.** Każdy metr pod ziemią trzeba wykuć, wynieść i oświetlić. Światło jest tylko na tarasie,
   w sali startowej i tam, gdzie zatkniesz pochodnię (do tego ogień kuźni i świeca warsztatu przy pracy oraz żar
   pieczęci). Pochodnia świeci kulą z tej głębokości, na której wisi. Kto stoi w mroku, ten kuje, ćwiartuje i modli się
   wolniej, a obłęd rośnie mu dwa razy szybciej; własna pochodnia w ręku tylko oświetla drogę.
3. **Szóstka, która się rozpada.** Sześć osób na całą partię. Ciało słabnie od głodu, ran i ciężaru, dusza od obłędu.
   Strata boli, bo nie ma zastępstwa.

**Cerber** spina wszystkie trzy: przez niego wyprawa po jedzenie jest groźna, każdy, kogo połknie, dokłada obłędu
reszcie, a jego śmierć jest końcem drogi w dół.

## Sito na nowe pomysły
Zanim coś trafi do gry:
1. **Który filar to wzmacnia?** Żaden — nie robimy.
2. **Czy to potrzebne, żeby skończyć Krąg Trzeci?** Nie — na listę „Po Kręgu Trzecim” niżej.
3. **Czy gracz zauważy to w pierwszej partii?** Nie — pewnie zbędne.
4. **Czy to dokłada nowy zasób, ekran albo walutę?** Tak — najpierw sprawdź, czy nie da się bez tego.

Wygląd: najpierw wzór od grafików (rysunek, plansza), potem kod. Jeśli coś przerabiamy drugi raz w tym samym
tygodniu, zatrzymujemy się i ustalamy wzór.

Balans: bot sprawdza, czy da się wygrać. Czy gra jest dobra, sprawdzają ludzie.

## Czym ta gra nie jest
- Grą na telefon.
- Symulatorem bóstwa ani strategią z setkami jednostek — to sześć osób i ich przetrwanie.
- Kilkoma kręgami naraz — dopóki Krąg Trzeci nie jest skończony.

## Do sprawdzenia: czy to służy filarom?
Te rzeczy zostały z wcześniejszych wersji, kiedy gracz był górą, a nie prowadził szóstkę. Nie usuwamy ich teraz —
testy pokażą, czy coś wnoszą. Każda na końcu zostaje, bo służy filarowi, albo wylatuje.
- Trzy osobne miary wiary: **wiara, krew i oddanie** (razem z jedzeniem, srebrem i złotem to sześć liczb w księdze).
- **Karty wydarzeń**, które zatrzymują czas.
- **Dłoń anielska** i **dłoń z otchłani** (także jej pomoc Cerberowi w walce).
- **Zabytki** w ruinach („weź / zostaw”).
- **Warsztat** (złoto zamienia się w wiarę).
- **Kim jest gracz w fabule:** wstęp mówi, że trzewiami kręgu, do których lud się modli; gra pokazuje raczej
  dowódcę szóstki. Trzeba wybrać jedno.

## Kiedy Krąg Trzeci jest skończony
- Partia przechodzi od filmu do napisów bez błędu, który ją blokuje.
- Ktoś, kto nie robił gry, kończy partię bez podpowiedzi z boku; samouczek tłumaczy wszystko, czego potrzebował.
- Lista „Do sprawdzenia” jest pusta: każda rzecz ma decyzję.
- W grze, w oknie, w paczkach i na stronie głównej jest nazwa TRZEWIA.

## Po Kręgu Trzecim
Pomysły, które czekają — nie są odrzucone, tylko nie teraz:
- **Krąg Czwarty** (zaczyna się tam, gdzie zapada się ziemia po ofierze) — robimy go dopiero, gdy Krąg Trzeci osiągnie
  perfekcję;
- kolejne kręgi piekła;
- łup z bestii i bossów;
- minimapa od nowa;
- więcej cudów przy ołtarzu.
