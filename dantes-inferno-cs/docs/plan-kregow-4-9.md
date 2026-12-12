# Plan: kręgi IV–IX (Dante's Inferno, C#)

Plan rozbudowy Dante's Inferno beta 2.0 (`dantes-inferno-cs/`) o pozostałe kręgi piekła: od czwartego (chciwi
i rozrzutni) do dziewiątego (zdrajcy w lodzie Kocytu). Spisany 12.12 na prośbę użytkownika: „Przygotuj plan rozbudowy
gry o pozostałe kręgi piekła (od 4 do 9)”.

To plan do zatwierdzenia — nic z niego nie jest jeszcze zrobione. Pytania, na które potrzebna jest odpowiedź przed
etapem 0, są w punkcie 10.

## W skrócie

- Gra staje się **kampanią**: szóstka żarłoków schodzi krąg po kręgu, od III do IX. Kronika po wygranej już dziś mówi,
  że „droga w dół to jedyna droga z piekła”. Na końcu, jak u Dantego, drużyna schodzi po Lucyferze przez środek ziemi
  i wychodzi „znów oglądać gwiazdy”. Napisy końcowe przechodzą na koniec kręgu IX.
- **Każdy krąg to osobna partia na nowym świecie**, z tą samą pętlą co dziś: taras → trzewia → droga wiernych →
  zejście → strażnik kręgu. Do następnego kręgu przechodzą żywi z drużyny, z ekwipunkiem, siłą i obłędem.
- Każdy krąg dokłada to samo, co ma krąg III:
  - **grzech**, który działa na lud (jak obżarstwo),
  - **karę**, czyli żywioł (jak ulewa),
  - **taras** z potępionymi i zagrożeniem (jak Cerber na tarasie),
  - **jedzenie**, czyli skąd je brać (jak trupy),
  - **strażnika**, czyli bossa z łupem,
  - **zejście** — w każdym kręgu inne (jak pieczęć),
  - **oprawę**: film wejścia, tło leja, dźwięk, atlas, osiągnięcia.
- Strażnicy według poematu: IV **Pluton**, V **Erynie i Meduza** przy bramie Dis, VI **Minotaur**, VII **Gerion**,
  VIII **Giganci** przy studni, IX **Lucyfer**.
- Najpierw **etap 0 — fundament**. Dziś krąg III jest wpisany na sztywno w ok. 10 tys. linii (symulacja Cerbera, taras,
  film, rysunek kręgu). Trzeba go schować za wspólny opis kręgu (`KragDef`) tak, żeby krąg III liczył bit w bit to samo
  (odcisk partii botów). Do tego przenoszenie drużyny, zapis z numerem kręgu i przejścia między kręgami.
- Potem **krąg IV jako pełny plaster** (symulacja, bot, oprawa, przerywniki), żeby sprawdzić cały tok na jednym kręgu,
  zanim ruszą następne. Dalej kręgi V–IX, każdy w tych samych podetapach, z raportem i czekaniem na „dalej”.

## 1. Skąd zaczynamy

Stan na gałęzi `claude/practical-meitner-j0pgfw` po scaleniu z `main` (commit `9bf34f4`).

**Co jest dziś na sztywno kręgiem III** (ścieżki względem `src/Trzewia.Symulacja/` i `src/Trzewia.Gra/`):

| Co | Gdzie |
|---|---|
| Mechaniki kręgu: obżarstwo, ulewa, okup, Cerber podjada kosz | `Symulacja/Krag.cs`, liczby w `Nastawy/Krag.cs` (`KRAG`) |
| Cerber na tarasie, trupy potępionych, zapasy w krypcie | `Symulacja/Zapasy.cs`, `WyprawaPoTrupa.cs`, `ZmianyKregu.cs` |
| Teren tarasu: grzęzawiska, głazy, pokoty ciał | `Symulacja/TerenTarasu.cs`, rysunek `Rysunek/Krag/TerenKregu.cs` |
| Trzy paski Cerbera, ścinanie głów, ataki głów | `Symulacja/GlowyCerbera.cs`, `Walka.cs`, `SCIECIE_GLOW` |
| Rejestr bossów: `bossowie(id) => id == "demon" ? Demon : SniacyKamien` | `Symulacja/Boss.cs`, `Nastawy/Boss.cs` |
| Pieczęć zejścia: modlitwa kruszy ją w trzech stanach | `Symulacja/Pomnik.cs`, rysunek `Rysunek/Krag/PomnikKregu.cs` |
| Lej w tle (kręgi I–II nad nami, Dis w dole), taras, żarłocy | `Rysunek/Krag/Pieklo.cs`, `KragSwiat.cs`, `Potepieni.cs`, `Zabijanie.cs` |
| Film na początek, scena wejścia, przerywniki ścięć | `Aplikacja/FilmKregu.cs`, `WstepKregu.cs`, `FilmGlowy.cs` |
| Koniec: „Zejście do kręgu czwartego” → napisy → kronika | `Pomnik.cs` (`ending = "uwolnienie:…"`), `EkranNapisow.cs`, `EkranKroniki.cs` |
| Atlas i osiągnięcia | `Atlas/Tablice.cs`, `RycinyAtlasu*.cs`, `EkranOsiagniec.cs`, `Nastawy/Cele.cs` |

Razem to ok. 10 tys. linii samego kręgu III. Tyle mniej więcej może zająć jeden nowy krąg z pełną oprawą.

**Na czym można się oprzeć:**

- **Łąka samouczka** pokazała już, jak zrobić inny świat na tych samych polach: `World(seed, laka)` i `WorldLaka.cs`.
  Ołtarz, sala, brama i droga wiernych znaczą tam to samo, tylko świat jest inaczej wygenerowany. Kręgi IV–IX pójdą tą
  samą drogą.
- **Rejestr bossów** (`BossDef`: `pojaw`, `tik`, `przyjmij`): „reszta gry pyta tylko o aktywnego bossa”.
- **Trzy paski życia i ścinanie.** Erynie (trzy siostry), Giganci (trzech) i Lucyfer (trzy twarze) mogą użyć tego samego.
- **Płyny w świecie.** `water`, `magma` i `tickFluids` działają co tik: bagno Styksu, Flegeton, smoła.
- **Ekwipunek.** `Ekwipunek.dodaj(postać, wzór, poziom)` czeka na „łup z bestii i lepsze rzeczy z bossów” (prośba
  użytkownika z 12.12).
- **Mały zapas w worze** — naturalny sposób, żeby jedzenie przeszło z kręgu do kręgu.
- **Modlitwa o cud** ma pustą listę cudów. Pierwszy cud fabularny może przyjść w kręgu V: posłaniec niebios otwiera
  bramę Dis.
- **Wyprawy po trupy** z przewidywaniem Cerbera i terenem — wzór dla wypraw w każdym kręgu.
- **Odcisk partii botów** i 36 partii bota (3 style × 12 ziaren) — tak sprawdzano dotąd, że zmiana nie zepsuła balansu.

## 2. Zasady

Te, które obowiązywały dotąd, i kilka nowych:

1. Praca etapami: raport po każdym etapie, dalej po „dalej”. Gałąź robocza, nic do `main` bez zgody, PR tylko na prośbę.
2. **Krąg III liczy bit w bit to samo** przez cały czas. Odcisk partii botów porównuje się przed i po każdym etapie, tak
   jak przy ekwipunku i łące.
3. Każda nowa mechanika ma swoje animacje (wymóg użytkownika). Bez napisów na mapie (decyzja z 22.10).
4. Liczby każdego kręgu są w nastawach (`Nastawy/KragN.cs`), z nadpisaniem bez kompilacji w `dane/nastawy/kragN.json`.
   Wszystkie są oznaczone „do akceptacji”.
5. Każdy krąg przechodzi partie bota (36 partii), zanim dostanie oprawę. W raporcie: wygrane, czas partii, zgony i ich
   przyczyny.
6. Symulacja zostaje deterministyczna. Nowe losowania biorą się tylko z `sim.rng`. To, co wynika z ziarna (teren, układ
   tarasu), liczy się bez zużywania losu, jak w `TerenTarasu`.
7. Treść idzie za „Boską komedią” (pieśni VII–XXXIV). Napisy w filmach piszemy własnymi słowami, jak dotąd, bez cytatów
   z przekładów, których nie mamy sprawdzonych.
8. Tylko komputer (Windows, Linux).

## 3. Kampania: jak łączą się kręgi

Każdy punkt to propozycja do zatwierdzenia (pytania w punkcie 10).

- **Nowa gra** zaczyna się w kręgu III, jak dziś. Po pokonaniu strażnika: kronika kręgu → przerywnik zejścia → wstęp
  nowego kręgu → nowy świat.
- **Co przechodzi** do następnego kręgu:
  - żywi z drużyny: rola, numer, siła, obłęd, błogosławieństwa; życie wraca do pełna;
  - ekwipunek z poziomami, skrzynia i łup z bossów;
  - żelazo i złoto w całości, bo pomieszczenia i tak trzeba stawiać od nowa;
  - jedzenie tylko to, co niosą w worach (mały zapas). Zapasy krypty zostają w starym kręgu.
- **Co nie przechodzi:** pomieszczenia, plany, droga wiernych, dół na urobek, wiadra i worki krypty. Każdy krąg buduje
  się od nowa. Na start w każdym kręgu jest ten sam układ: sala z ołtarzem, krypta, lina na taras.
- **Obżarstwo zostaje** w każdym kręgu, bo to własny grzech drużyny. Każdy krąg dokłada do niego swój.
- **Polegli nie wracają.** Żeby kampania nie skończyła się po trzech kręgach, propozycja: w każdym kręgu można przyjąć
  do drużyny 1–2 potępionych tego kręgu, np. ratując ich na tarasie. Przychodzą bez ekwipunku i z grzechem swojego
  kręgu (chciwy grabarz, gniewny rycerz…).
- **Przegrana** w kręgu N: przy wejściu do kręgu gra robi zapis „u progu”. Krąg można zacząć od nowa z tą samą drużyną,
  bez cofania całej kampanii.
- **Napisy końcowe** lecą dopiero po kręgu IX. Po kręgach III–VIII jest krótka plansza zejścia.
- **Trudność rośnie** z kręgiem: strażnicy silniejsi, mniej jedzenia, twardsza skała. Drużyna ma za to lepszy
  ekwipunek i łup.
- **Wybór kręgu:** w panelu deweloperskim od razu (skok do kręgu N z drużyną startową i ekwipunkiem na poziomie tego
  kręgu — potrzebne do prób). Dla gracza dopiero po pierwszym przejściu danego kręgu, np. w atlasie.
- **Długość:** dziś partia bota trwa 15–21 min, więc siedem kręgów to ok. 2–2,5 h kampanii.

## 4. Etap 0 — fundament

Etap nie dodaje nowych kręgów do treści gry. Po nim gra wygląda i liczy tak samo jak dziś, ale da się do niej dopisać
krąg.

### 4.1 Numer kręgu i opis kręgu

- `Sim.krag` (3–9) i `World.krag`; konstruktor `Sim(seed, krag, druzyna)` obok dzisiejszego `Sim(seed, laka)`.
- `Symulacja/Kregi/KragDef.cs` — rejestr kręgów. Każdy krąg podaje:
  - `generuj(World)` — świat: taras, warstwy, kruszce, jaskinie, sala, krypta, loch, zejście (krąg III — dzisiejsze
    `generujWarstwy`);
  - `tik(Sim)` — mechaniki kręgu (dziś `Krag.tikKregu`);
  - `mnoznik(Sim, Creature, co)` — wpływ kary i grzechu na szybkość, głód, kucie i siłę (dziś `mnoznikKregu`);
  - `posilek(...)` — co się dzieje przy jedzeniu (dziś `zarloczy`);
  - `jedzenieNaStart` i `zrodlaJedzenia` — zapasy i wyprawy;
  - `zagrozenieTarasu` — kto chodzi po tarasie (dziś Cerber);
  - `straznik` — id bossa z rejestru;
  - `zejscie` — rodzaj zejścia: pieczęć, brama, osuwisko, przepaść, studnia, środek ziemi;
  - teksty: nazwa, wpisy kroniki, zakończenia.
- Krąg III dostaje swój `KragDef`, który woła dzisiejszy kod. Liczby się nie zmieniają.

### 4.2 Świat

- Rozmiar świata zostaje 192 × 240 we wszystkich kręgach. `W` i `H` są `static readonly` i używane wszędzie; zmiana
  rozmiaru to osobna, duża praca bez wartości dla gracza.
- Każdy krąg generuje się w osobnym pliku (`WorldKrag4.cs` …), jak łąka w `WorldLaka.cs`.
- Nowe kafle tylko tam, gdzie są potrzebne (lód, smoła, wrząca krew, błoto Styksu — punkt 6). Dopisuje się je na koniec
  `Tiles`: `TILE_COUNT` rośnie, a stare numery zostają, żeby zapisy i odcisk się zgadzały.

### 4.3 Przenoszenie drużyny

- Nowy plik `Druzyna`: zrzut żywych postaci z kończącego się kręgu (rola, siła, obłęd, ekwipunek, skrzynia,
  błogosławieństwa, liczniki) i wprowadzenie ich do nowego świata w miejscu startu, zamiast `LUD.start`.
- Zrzut drużyny trafia do zapisu kampanii.

### 4.4 Zapis

- `Zapis.VERSION` 5 → 6: pola `krag`, `druzyna` (do zapisu „u progu”) i `kampania` (przebyte kręgi, statystyki).
- Dziś `v != VERSION` odrzuca zapis. Trzeba dopisać przejście: zapis v5 wczytuje się jako krąg III bez kampanii.
- Opisy zapisów (`zapis-N.opis.json`) dostają numer kręgu; na karcie zapisu widać „Krąg IV”.

### 4.5 Przepływ ekranów

- Wygrana w kręgu niższym niż IX: kronika kręgu → plansza albo przerywnik zejścia → wstęp kręgu N+1 → gra.
- Wygrana w kręgu IX: przerywnik wyjścia → napisy końcowe → kronika kampanii.
- `FilmKregu` i `WstepKregu` przechodzą do rejestru filmów: każdy krąg podaje swój film wejścia i scenę wejścia.
- Tło leja (`Pieklo`, `KragSwiat`) dostaje numer kręgu. Nad kręgiem N widać tarasy I…N−1 (krąg III z żarłokami
  w deszczu staje się tłem dla IV), a w dole łunę kręgu N+1.

### 4.6 Wspólne kawałki wydzielone z kręgu III (bit w bit)

- **Boss z paskami** — uogólnione `GlowyCerbera` i `SCIECIE_GLOW`: N pasków, kolejność, dobicie pustego paska (u Cerbera
  to ścięcie głowy), słabnięcie po każdym pasku, przerywnik przy każdym pasku.
- **Zagrożenie tarasu** — Cerber na tarasie (`Zapasy.tikPowierzchni`, przewidywanie dla wypraw) jako przypadek
  ogólnego „kto chodzi po tarasie i kogo zabija”.
- **Wyprawa po jedzenie** — `WyprawaPoTrupa` z rodzajem źródła (trup na tarasie, ciało z wody, z grobu, z lodu)
  i z przewidywaniem dowolnego zagrożenia.
- **Grzech postaci** — `c.obzarstwo` jako jeden z grzechów: wartość 0…1 na postać, wpływ na mnożniki, animacje, wpis
  w księdze.
- **Zejście** — `Pomnik` (stany 0…3, modlitwa) jako jeden z rodzajów zejścia.
- **Łup** — `Ekwipunek.dodaj` wołane po śmierci bossa. Łup z Cerbera w kręgu III (np. kieł albo obroża) do decyzji.

### 4.7 Narzędzia i testy

- Panel deweloperski: „skok do kręgu N” (drużyna startowa, ekwipunek na poziomie kręgu) i „wygraj krąg”.
- Bot gra kampanię krąg po kręgu. Każdy krąg dopisuje mu swoje zachowania w `Bot.cs` (punkt 7).
- Przełącznik `--krag N` (dziś „niczego nie zmienia”) zaczyna od kręgu N; `--zrzuty-walki` dostaje numer kręgu.
- Testy: zapis i odczyt z numerem kręgu, przejście zapisu v5, przeniesienie drużyny (ekwipunek, siła, obłęd), przejście
  III → IV → … na pustych kręgach, odcisk kręgu III.

### 4.8 Szkielet kręgu IV

Na koniec etapu 0 powstaje „pusty” krąg IV: świat jak w III, inna nazwa, bez nowych mechanik. Sprawdza cały tok:
krąg III → kronika → zejście → krąg IV → napisy.

## 5. Kręgi IV–IX

| Krąg | Pieśni | Potępieni | Grzech (na lud) | Kara | Jedzenie | Zagrożenie na tarasie | Strażnik | Zejście |
|---|---|---|---|---|---|---|---|---|
| IV | VII | chciwi i rozrzutni | chciwość ↔ rozrzutność | zderzenia głazów (wstrząsy) | zmiażdżeni między głazami | toczone głazy | Pluton | pieczęć skarbca: ofiara złota i modlitwa |
| V | VII–IX | gniewni i gnuśni | gniew ↔ gnuśność | Styks: woda i mgła | ciała z bagna | Flegias w łodzi, gniewni w błocie | Erynie i Meduza | brama Dis; otwiera ją posłaniec niebios |
| VI | IX–XI | heretycy | zwątpienie (oddanie mnichów) | żar otwartych grobów | prawie nic: racje i to, co przyniesione | ogień z grobów | Minotaur | osuwisko do kręgu VII |
| VII | XII–XVII | gwałtownicy (trzy pierścienie) | przemoc: szał, samobójstwo, bluźnierstwo | wrząca krew, deszcz ognia | ciała z Flegetonu | centaury z łukami, harpie, czarne suki | Gerion | rzucony sznur przyzywa Geriona |
| VIII | XVIII–XXXI | oszuści (Malebolge) | kłamstwo: fałszywe oferty i drogi | smoła, wyziewy | ciała ze smoły | Malebranche z hakami | Giganci: Nimrod, Efialtes, Anteusz | studnia; Anteusz opuszcza drużynę |
| IX | XXXII–XXXIV | zdrajcy w lodzie | zdrada (wierność drużynie) | mróz od skrzydeł Lucyfera | zamrożeni, trzeba ich wykuć z lodu | wicher i zarywający się lód | Lucyfer | środek ziemi; wyjście do gwiazd |

### 5.1 Krąg IV — chciwi i rozrzutni (pieśń VII), strażnik: Pluton

- **Taras.** Dwa półkola potępionych pchają piersiami wielkie głazy naprzeciw siebie. W dwóch miejscach kręgu zderzają
  się z hukiem, krzyczą do siebie („czemu trzymasz?” — „czemu trwonisz?”) i zawracają. Wielu ma tonsury (duchowni).
  Twarzy nie da się rozpoznać — grzech zatarł je wszystkim jednakowo.
- **Trzewia.** Mało żelaza, dużo złota i płycej niż w III. Zamiast ruin — zapomniane skarbce ze skrzyniami monet:
  weź albo zostaw, jak dziś zabytki.
- **Grzech — chciwość i rozrzutność.** Każda postać ma oś od rozrzutności do chciwości.
  - Kto kopie i nosi złoto, staje się chciwy: chowa część urobku do sakwy, zamiast oddać go do licznika. Złoto w sakwie
    waży, więc działa na nie waga z ekwipunku (wolniejszy chód, szybszy głód). Bardzo chciwy kłóci się o złoto i nie
    chce go oddać na ulepszenia.
  - Gdy gracz wydaje dużo naraz (ulepszenia, rytuały), drużyna staje się rozrzutna: rozrzutny je ponad rację i gubi
    porcje i monety.
  - Najlepiej jest pośrodku. Animacje: sakwa rośnie, a postać się garbi; rozrzutny rozsypuje monety.
  - Złoto może być walutą kręgu (kuźnia ulepsza za złoto i żelazo) — do decyzji.
- **Kara — zderzenia.** Co jakiś czas (jak ulewa) półkola zderzają się nad trzewiami. Wstrząs zrzuca ze stropów pył
  i kamienie; kto stoi w świeżym korytarzu, może oberwać; świeżo podkopana ziemia się osypuje.
- **Jedzenie.** Wory przyniesione z kręgu III i zmiażdżeni między głazami. Wyprawa po trupa to wejście w szczelinę
  między nadjeżdżającymi głazami: trzeba zdążyć przed następnym zderzeniem. Wyprawa przewiduje ruch głazów tak, jak
  dziś przewiduje Cerbera.
- **Zagrożenie na tarasie.** Toczone głazy (stały rytm, zmiażdżenie na miejscu) i Pluton przy zejściu na krąg: kto
  podejdzie, słyszy krzyk i ucieka w strachu.
- **Strażnik — Pluton.** Wzdęty, wilczy demon bogactwa; woła „Pape Satàn, pape Satàn aleppe!”.
  - Krzyk: kto stoi blisko, pada w strachu i ucieka (jak wycie wilczej głowy Cerbera, ale z większym zasięgiem).
  - Żywi się chciwością: ile złota zostanie w liczniku i w sakwach po ofierze przy pieczęci, tyle ma siły.
  - Mnisi modlący się w krypcie uciszają go („milcz, przeklęty wilku”). Póki trwa modlitwa, nie krzyczy.
  - Jeden pasek z trzema progami. Na koniec pada „jak żagle, gdy maszt pęknie” — długa animacja zapadania się.
  - Łup: złota kolczuga (bardzo wysoka ochrona, bardzo ciężka — chciwość ma swoją cenę).
- **Zejście — pieczęć skarbca.** Złota płyta z wilkiem. Najpierw trzeba złożyć na niej ofiarę złota, potem kruszy ją
  modlitwa jak w III. To jest wybór gracza: złoto wydane na ulepszenia daje silniejszą drużynę, ale trzeba zostawić
  dość na ofiarę, a każda moneta ponad nią wzmacnia Plutona.
- **Wstęp.** Dante i Wergiliusz schodzą z kręgu III. Pluton krzyczy, Wergiliusz go ucisza, demon pada, a obaj idą
  dalej. Szóstka schodzi przez rozbitą pieczęć kręgu III (ciągłość z końcem kręgu III), Pluton wstaje.
- **Tło leja.** Nad nami kręgi I–III (w III deszcz, żarłocy i Cerber w oddali). W dole czarny strumień spływa do bagna
  Styksu, a w mgle stoi wieża z dwoma płomykami (sygnał z pieśni VIII).
- **Nowe w kodzie:** głazy na tarasie (stan, przewidywanie), sakwa i oś chciwości, skarbce, Pluton (boss, rysunek,
  animacje, przerywniki), pieczęć z ofiarą.

### 5.2 Krąg V — gniewni i gnuśni (pieśni VII–IX), strażnicy: Erynie i Meduza

- **Taras.** Bagno Styksu. Gniewni, nadzy i umazani błotem, biją się głowami, piersiami i nogami, rozszarpują się
  zębami. Gnuśni leżą pod wodą: widać tylko bąble, a z dna dochodzi bulgot. Na drugim brzegu stoją żelazne mury Dis
  i rozpalone meczety, a na wieży trzy Erynie.
- **Trzewia.** Podmokłe: w skale są kieszenie wody, a przekucie do kieszeni zalewa korytarz (płyny już są w świecie).
  Do decyzji nowy pokój: studnia albo rów, którym odprowadza się wodę.
- **Grzech — gniew i gnuśność.**
  - Gniew rośnie od głodu, ran, obłędu, tłoku i odwołanych rozkazów. Gniewny bije towarzysza (bójka z animacjami),
    nie słucha, a w pełnym gniewie może zabić.
  - Gnuśność rośnie od bezczynności i ciemności. Gnuśny siada w błocie, nie słucha i powoli tonie — trzeba go
    wyciągnąć.
  - Najlepiej jest pośrodku: sypialnia uspokaja gniew, praca odpędza gnuśność.
- **Kara — Styks.** Mgła nad bagnem zmniejsza światło pochodni. Woda w trzewiach podnosi się i opada.
- **Jedzenie.** Ciała gniewnych, którzy się rozszarpali, wyciągane z bagna. Lud brnie w nim bardzo wolno.
- **Zagrożenie na tarasie.** Gniewni rzucają się na każdego, kto podejdzie. Flegias w łodzi krąży po bagnie i porywa
  tych, którzy brodzą (jak Cerber na tarasie). Karta wydarzenia: Filippo Argenti chwyta się łodzi.
- **Strażnicy — Erynie i Meduza przy bramie Dis.**
  - Trzy siostry: Megera (po lewej), Alekto (po prawej), Tyzyfone (pośrodku). Trzy paski, jak głowy Cerbera; każda
    ma swój atak (szpony, węże, krzyk).
  - Gdy padnie pierwsza, wołają Meduzę. Kto patrzy w jej stronę, kamienieje (na czas albo na zawsze — do decyzji).
    Nowy rozkaz „odwróć wzrok”, jak Wergiliusz, który zasłania Dantemu oczy: postać staje plecami i wtedy nie walczy.
  - Łup: wężowy bicz Erynii (broń).
- **Zejście — brama Dis.** Upadli aniołowie zatrzaskują bramę i pierwszy raz modlitwa nie wystarcza. Po walce
  z Eryniami przychodzi posłaniec niebios: idzie po Styksie suchą stopą i otwiera bramę różdżką. Do decyzji, czy to
  zdarzenie fabularne, czy cud z modlitwy o cud i szczęścia (te miały przyjść „dużo później”). Propozycja: zdarzenie
  fabularne, a modlitwa o cud przy bramie je przyspiesza.
- **Wstęp.** Sygnał na wieży (dwa płomyki), Flegias przewozi Dantego i Wergiliusza, aniołowie zamykają bramę. Szóstka
  zostaje na brzegu i schodzi pod bagno.
- **Tło leja.** Nad nami kręgi I–IV (z głazami chciwych), przed nami mury Dis z ogniem.
- **Nowe w kodzie:** woda w trzewiach (płyny i odprowadzanie), gniew i gnuśność, Flegias na bagnie, Erynie (trzy
  paski), Meduza i kamienienie, rozkaz „odwróć wzrok”, posłaniec niebios (pierwszy cud).

### 5.3 Krąg VI — heretycy (pieśni IX–XI), strażnik: Minotaur

- **Taras.** Wnętrze miasta Dis: równina otwartych grobowców, z których bije ogień. Wieka leżą obok, a z grobów
  wychylają się heretycy (Farinata wstaje, jakby piekło miał w pogardzie). Jest grób papieża Anastazego, z głębi bije
  smród.
- **Trzewia.** Stare katakumby pod miastem: gotowe korytarze jak labirynt, więc mniej kopania, a więcej szukania drogi.
  Kości w niszach, ciepło od grobów.
- **Grzech — zwątpienie.** Szepty z grobów obniżają oddanie mnichów. W grobach leżą zakazane księgi: weź (mocniejszy
  rytuał, więcej wiary) albo zostaw, jak zabytki. Mnich, którego oddanie spadnie do zera, odwraca się od ołtarza: nie
  modli się, a jego modlitwa cofa postęp zejścia. Oddanie wraca przy ołtarzu.
- **Kara — żar.** Szybszy głód. Przy grobach jest jasno, więc pochodnie są tam niepotrzebne (odwrotnie niż w ciemności
  trzewi), ale kto stanie za blisko, zapala się.
- **Jedzenie.** Prawie nic: drużyna żyje z tego, co przyniosła, i z racji (tu przydaje się okno racji). Spalone ciała
  z otwartych grobów mało sycą, a podniesienie wieka parzy.
- **Zagrożenie na tarasie.** Ogień buchający z grobów, w stałym rytmie.
- **Strażnik — Minotaur.** „Hańba Krety” leży na krawędzi osuwiska.
  - Szarża w wąskich korytarzach (kto stoi na drodze, zostaje stratowany) i uderzenie rogami.
  - Gdy jest bardzo ranny albo wyszydzony, wpada w szał i gryzie sam siebie. Wtedy przez chwilę nie walczy — to okno
    na atak i na przejście obok niego, jak w pieśni XII.
  - Jeden pasek. Łup: labrys, topór obosieczny (broń rycerza, ciężka).
- **Zejście — osuwisko.** Nie pieczęć, tylko rumowisko po trzęsieniu ziemi z chwili, gdy Chrystus zstąpił do piekieł.
  Grabarze przekopują je, a ono się osypuje: zejście kruszy praca zamiast modlitwy (czy mnisi pomagają wiarą — do
  decyzji).
- **Wstęp.** Posłaniec odchodzi, Dante i Wergiliusz idą między grobami, Farinata wstaje. Szóstka wchodzi przez otwartą
  bramę.
- **Tło leja.** Nad nami mury Dis od środka i bagno, w dole czerwona wstęga Flegetonu.
- **Nowe w kodzie:** katakumby w generatorze świata, oddanie i zwątpienie, zakazane księgi, groby z ogniem (światło
  i parzenie), Minotaur, osuwisko.

### 5.4 Krąg VII — gwałtownicy (pieśni XII–XVII), strażnik: Gerion

Krąg ma trzy pierścienie. Propozycja: taras dzieli się na trzy części i każda daje coś innego.

- **Taras.**
  1. Flegeton — rzeka wrzącej krwi. Gwałtownicy wobec bliźnich są zanurzeni po brwi albo po szyję. Na brzegu centaury
     (Chiron, Nessos, Folos) strzelają do każdego, kto wynurzy się wyżej, niż mu wolno.
  2. Las samobójców — poskręcane, czarne drzewa, w gałęziach harpie. Złamana gałąź krwawi i mówi. Przez las czarne
     suki gonią rozrzutników.
  3. Pustynia — piasek, na który spadają płaty ognia jak śnieg. Bluźniercy leżą, sodomici biegną, lichwiarze siedzą
     z sakwami (echo kręgu IV).
- **Trzewia.** Gorąca skała i żyły wrzącej krwi: płyn jak magma, więc przekucie zalewa korytarz wrzątkiem. Dużo żelaza
  — dobre ulepszenia przed ostatnimi kręgami.
- **Grzech — przemoc.**
  - Wobec innych: rycerz po każdym zabiciu wpada w szał krwi — jest silniejszy, ale bije też swoich.
  - Wobec siebie: obłęd rośnie tu szybciej, a pełny obłęd kończy się samobójstwem. Samobójca staje się drzewem w lesie
    i zostaje na tarasie na zawsze (animacja przemiany).
  - Wobec Boga: głodny i ranny przeklina niebo, a wiara spada.
- **Kara.** Deszcz ognia na pustyni pali na tarasie, wrzątek z żył parzy w trzewiach.
- **Jedzenie.** Ciała ugotowane we Flegetonie, wyławiane pod strzałami centaurów. Krew z gałęzi lasu daje krew do
  rytuałów, ale harpie atakują.
- **Zagrożenie na tarasie.** Centaury z łukami (strzelają z daleka — nowy rodzaj zagrożenia), harpie w lesie, suki,
  ogień na pustyni.
- **Strażnik — Gerion.** Twarz uczciwego człowieka, ciało węża w węzłach i kołach, owłosione łapy, ogon skorpiona —
  obraz oszustwa.
  - Pokazuje jeden atak, a wykonuje inny: zapowiedź kłamie, więc gracz uczy się czytać ogon, a nie twarz.
  - Jad ogona zatruwa (pole `zatrutyDo` już jest).
  - Nie ginie: gdy pasek spadnie do zera, zostaje ujarzmiony i znosi drużynę w dół, spiralą nad przepaścią (przerywnik
    lotu).
  - Łup: łuska Geriona (strój — lekki, z dobrą ochroną).
- **Zejście — przepaść.** Na skraju pustyni trzeba wykuć występ nad przepaścią i rzucić w dół sznur, jak Dante swój pas.
  To przyzywa Geriona.
- **Wstęp.** Minotaur w szale, Dante i Wergiliusz zbiegają osuwiskiem, Chiron daje im Nessosa za przewodnika przez bród.
- **Nowe w kodzie:** trzy części tarasu, centaury (strzały), harpie, drzewa z samobójców, deszcz ognia, wrzątek
  w trzewiach, szał krwi, Gerion (fałszywe zapowiedzi, ujarzmienie), lot w dół.

### 5.5 Krąg VIII — oszuści, Malebolge (pieśni XVIII–XXXI), strażnicy: Giganci

- **Taras.** Dziesięć kamiennych rowów jeden w drugim, nad nimi skalne mosty. Wszystkich dziesięciu nie da się czytelnie
  pokazać na jednym tarasie, więc propozycja: w grze widać 3–4 rowy, a reszta jest w tle leja. Proponowany wybór:
  - rów 1 — stręczyciele i uwodziciele biegną dwoma szeregami, rogate diabły smagają ich biczami;
  - rów 3 — świętokupcy wbici głową w dół w otwory w skale, ze stopami w ogniu;
  - rów 5 — przekupnie we wrzącej smole, nad nimi Malebranche z hakami;
  - rów 6 — obłudnicy w złoconych kapach z ołowiu idą bardzo powoli.

  Zamiast któregoś można wziąć rów 7 (złodzieje i węże, przemiany) albo rów 9 (siewcy niezgody rozcinani mieczem
  diabła). Mosty nad rowem 6 są zawalone, a Malakoda kłamie, że dalej jest cały.
- **Trzewia.** Twarde, zimne i ciemne, mało jaskiń. Żyły smoły: przekucie zalewa korytarz smołą, która lepi i spowalnia.
- **Grzech — kłamstwo.** Malebranche proponują układy (karty wydarzeń). Jedna z możliwości w karcie kłamie: wygląda na
  zysk, a jest stratą. Drogi, które wskazują, okazują się zawalone. Gracz uczy się nie ufać ofertom. Do rozważenia:
  fałszywe żyły złota, które po przekuciu okazują się zwykłą skałą.
- **Kara.** Wyziewy ze smoły i z rowów: obłęd rośnie szybciej przy dłuższym pobycie na tarasie.
- **Jedzenie.** Ciała wyciągane ze smoły w rowie 5, pod hakami Malebranche.
- **Zagrożenie na tarasie.** Malebranche z hakami (grupa, kilku naraz — gonią i ściągają do smoły) i bicze diabłów
  z rowu 1.
- **Strażnicy — Giganci przy studni.** Trzy fazy, trzy paski:
  - Nimrod bełkocze („Raphèl maí amècche zabí almi”) i dmie w róg. Jego bełkot miesza rozkazy: wydany rozkaz trafia do
    innej postaci albo zmienia się w inny.
  - Efialtes, skuty łańcuchami, szarpie się, a ziemia drży: zawały stropu i rumowiska na arenie.
  - Anteusz jest wolny: chwyta postacie i ciska nimi. Na końcu nie ginie, tylko opuszcza drużynę na dno (przerywnik).
  - Łup: łańcuch Efialtesa albo róg Nimroda (do decyzji: róg jako rzecz dla mnicha, która zwołuje drużynę).
- **Zejście — studnia gigantów.** Anteusz opuszcza drużynę na lód Kocytu.
- **Wstęp.** Gerion ląduje i odlatuje. Malebranche „eskortują” Dantego i Wergiliusza, a Malakoda kłamie o moście.
  Szóstka zostaje na brzegu rowu.
- **Nowe w kodzie:** rowy i mosty na tarasie, smoła (płyn i kafel), Malebranche (grupa), karty z kłamstwem, Giganci
  (trzy fazy), mieszanie rozkazów.

### 5.6 Krąg IX — zdrajcy, Kocyt (pieśni XXXII–XXXIV), strażnik: Lucyfer

- **Taras.** Zamarznięte jezioro Kocytu w czterech strefach:
  - Kaina — zdrajcy krewnych, po szyję w lodzie, z twarzami w dół;
  - Antenora — zdrajcy ojczyzny; Ugolino gryzie czaszkę Ruggieriego;
  - Ptolomea — zdrajcy gości, twarzami do góry, łzy zamarzają im w oczach;
  - Judeka — zdrajcy dobroczyńców, całkiem pod lodem, jak źdźbła w szkle.

  Na środku Lucyfer, widoczny od pasa w górę.
- **Trzewia.** Lód zamiast skały. Nowy kafel: kuje się szybko, ale jest śliski i pęka, a lód nad wodą się zarywa. Pod
  lodem skała, bez żył złota.
- **Grzech — zdrada.** Każda postać ma wierność drużynie. Spada od skąpych racji, wysyłania na ryzykowne wyprawy,
  odwoływanych rozkazów i obłędu. Niewierny kradnie jedzenie z worów, ucieka z walki, zostawia rannych. Zdrajcę bierze
  lód: przymarza (czy na zawsze — do decyzji). Tego grzechu gracz nie uniknie całkiem; może go tylko pilnować.
- **Kara — mróz.** Wicher ze skrzydeł Lucyfera: szybki głód, pochodnie gasną na wietrze, kto stoi za długo, przymarza.
  Ogień w pomieszczeniach (kuźnia, sypialnia) ogrzewa.
- **Jedzenie.** Zamrożeni w lodzie — grabarze muszą ich wykuć. W Antenorze echo Ugolina: jedzenie trupów podnosi obłęd
  mocniej niż gdzie indziej.
- **Zagrożenie na tarasie.** Wicher, który przewraca i pcha po lodzie, i zarywający się lód.
- **Strażnik — Lucyfer.** Olbrzym uwięziony w lodzie od pasa w dół. Trzy twarze (czerwona, żółtobiała, czarna),
  w paszczach Judasz, Brutus i Kasjusz, sześć skrzydeł nietoperza. Do decyzji, jak się z nim kończy:
  - **A. Walka:** trzy twarze to trzy paski; każda ma swój atak (gryzie, płacze lodowatymi łzami, wicher z pary
    skrzydeł).
  - **B. Ucieczka jak u Dantego (propozycja):** nie da się go zabić, trzeba się po nim wspiąć. Grabarze rozkuwają lód
    przy jego boku, drużyna schodzi po sierści (lina i wspinanie), a twarze i skrzydła próbują ich strącić i zamrozić;
    rycerz i mnisi osłaniają. W środku ziemi świat się obraca — u Dantego nogi są nagle w górze — więc obraz odwraca się
    do góry nogami. Dalej korytarzem strumienia w górę, do gwiazd.
  - Łupu nie ma — to koniec.
- **Zejście — środek ziemi.** Wyjście do gwiazd → przerywnik → napisy końcowe (ostatni wers „Piekła” już w nich jest)
  → kronika kampanii.
- **Wstęp.** Anteusz opuszcza wszystkich na lód, Dante potrąca nogą głowę w lodzie (Bocca degli Abati). Szóstka idzie
  po lodzie.
- **Nowe w kodzie:** kafel lodu i zarywanie się, mróz i przymarzanie, wierność i zdrada, Lucyfer (walka albo
  wspinaczka), obrót świata, finał kampanii.

## 6. Wspólne systemy

Budowane raz, używane w wielu kręgach:

| System | Skąd | Kręgi |
|---|---|---|
| Boss z paskami | uogólnione `GlowyCerbera` | III, V (Erynie), VIII (Giganci), IX (Lucyfer, wariant A) |
| Zagrożenie tarasu z przewidywaniem | uogólniony Cerber z `Zapasy` | wszystkie |
| Wyprawa po jedzenie z różnych źródeł | uogólnione `WyprawaPoTrupa` | wszystkie |
| Grzech postaci: oś, mnożniki, animacje, strona w księdze | uogólnione obżarstwo | wszystkie |
| Płyny w trzewiach: woda, wrząca krew, smoła | `World.water`, `World.magma` i nowe | V, VII, VIII |
| Nowe kafle: błoto Styksu, wrząca krew, smoła, lód | `Tiles` | V, VII, VIII, IX |
| Łup z bossów i bestii | `Ekwipunek.dodaj` | III–VIII |
| Zagrożenia strzelające z daleka | nowe | VII (centaury) |
| Nowe rozkazy: „odwróć wzrok”, „wyciągnij tonącego” | `Polecenia` | V |
| Przyjmowanie potępionych do drużyny | nowe | IV–IX |
| Tło leja z numerem kręgu | `Pieklo`, `KragSwiat` | wszystkie |
| Filmy wejścia i plansze zejścia | rejestr filmów | wszystkie |
| Strona grzechu w księdze (jak mózg ludu) | `Ksiega` | wszystkie |

## 7. Każdy krąg w tych samych podetapach

1. **Symulacja i liczby:** świat, grzech, kara, jedzenie, zagrożenie, strażnik, zejście. Rysunek zastępczy (proste
   kształty), za przełącznikiem.
2. **Bot i balans:** bot zna mechaniki kręgu; 36 partii (3 style × 12 ziaren): wygrane, czas, zgony; poprawki liczb.
   Krąg III bez zmian.
3. **Taras, trzewia i potępieni** — rysunek.
4. **Strażnik:** wygląd, wszystkie ruchy i animacje, pasek, przerywniki (wejście, każdy pasek, śmierć albo ujarzmienie).
5. **Przerywniki kręgu:** film wejścia, scena wejścia, plansza zejścia.
6. **Tło leja, dźwięk** (otoczenie, strażnik, motyw), **atlas** (dział kręgu), **osiągnięcia**.
7. **Testy, README, CHANGELOG, raport** → „dalej”.

Grafika: strażnicy mogą być rysowani kodem (jak nowi ludzie) albo z modelu 3D (jak Cerber i żarłok) — do decyzji. Dla
grafika przy każdym strażniku zlecenie jak [`art-brief-cerber.md`](art-brief-cerber.md).

## 8. Kolejność i wielkość

| Etap | Co | Wielkość |
|---|---|---|
| 0 | Fundament: `KragDef`, numer kręgu, zapis v6, drużyna, przejścia, rejestr filmów, tło z numerem, panel dewelopera, bot kampanii, wspólne systemy wydzielone z kręgu III, pusty krąg IV | duży |
| 1 | Krąg IV — pełny plaster (podetapy 1–7) | duży |
| 2 | Krąg V | bardzo duży (woda, Erynie, Meduza, posłaniec) |
| 3 | Krąg VI | duży |
| 4 | Krąg VII | bardzo duży (trzy pierścienie, strzały) |
| 5 | Krąg VIII | bardzo duży (rowy, Malebranche, Giganci) |
| 6 | Krąg IX i finał kampanii | duży |
| 7 | Kampania jako całość: balans całego zejścia (bot gra od III do IX), lekcje nowych rzeczy w samouczku (np. „odwróć wzrok”, sakwa), README, CHANGELOG, wydanie | średni |

Miara: krąg III to dziś ok. 10 tys. linii własnego kodu i powstawał od 15.11. Każdy nowy krąg z pełną oprawą będzie
podobnej wielkości. Fundament z etapu 0 zdejmuje część pracy (przejścia, zapis, wyprawy, paski, tło), ale treść
(taras, strażnik, filmy) jest za każdym razem nowa.

Alternatywa: najpierw wszystkie kręgi w samej symulacji z rysunkiem zastępczym (podetapy 1–2 dla IV–IX), żeby od razu
grać i stroić całą kampanię, a dopiero potem oprawa krąg po kręgu. Wtedy szybciej widać całość, ale długo gra wygląda
na „w budowie”. Propozycja: krąg IV w całości, potem decyzja.

## 9. Ryzyka

- **Krąg III jest rozproszony po wielu plikach** i refaktor może coś zmienić niezauważenie. Zabezpieczenie: odcisk
  partii botów i testy zgodności przed i po każdym kroku etapu 0.
- **Zapisy.** Dziś inna wersja zapisu znaczy brak zapisu. Bez przejścia v5 → v6 gracze stracą partie, więc przejście
  jest częścią etapu 0.
- **Kampania może się rozjechać:** drużyna, która straci rycerza w III, nie wygra w V. Zabezpieczenie: przyjmowanie
  potępionych do drużyny, zapis u progu kręgu i partie bota przez całą kampanię.
- **Wydajność.** Tło leja ma coraz więcej kręgów, a na tarasie jest więcej postaci. Tekstury tła liczone raz (jak dziś
  chmury), licznik F3 w raportach.
- **Czytelność.** Każdy krąg dokłada nową oś grzechu i nowe zagrożenie, a gracz musi je rozumieć bez napisów na mapie.
  Potrzebne są animacje, strona w księdze, tablice w atlasie i lekcje w samouczku.
- **Treść drastyczna.** Gra jest już brutalna, a kręgi VII–IX dokładają samobójców, kanibalizm Ugolina i rowy Malebolge
  (w tym rów pochlebców w nieczystościach — propozycja: pominąć). Do decyzji, czego nie pokazywać.
- **Bot musi umieć każdy krąg**, bo bez tego nie ma sprawdzania balansu. To stała część pracy przy każdym kręgu.

## 10. Pytania do decyzji (przed etapem 0)

1. Kampania z przenoszeniem drużyny (propozycja) czy osobne kręgi do wyboru z menu?
2. Co przechodzi do następnego kręgu: żywi z ekwipunkiem, siłą i obłędem, żelazo i złoto, jedzenie tylko z worów —
   zgoda? Czy obłęd zeruje się między kręgami?
3. Przyjmowanie potępionych do drużyny w każdym kręgu — tak czy nie, a jeśli tak, to ilu?
4. Przegrana: od progu kręgu (propozycja) czy od początku kampanii?
5. Strażnicy: Pluton, Erynie z Meduzą, Minotaur, Gerion, Giganci, Lucyfer — zgoda? Lucyfer: walka (A) czy wspinaczka
   jak u Dantego (B, propozycja)?
6. Posłaniec niebios w kręgu V: zdarzenie fabularne (propozycja) czy cud z modlitwy o cud i szczęścia?
7. Malebolge: które rowy (propozycja: 1, 3, 5, 6)?
8. Grzech na lud w każdym kręgu (propozycja) czy tylko w niektórych? Czy zdrada w kręgu IX — tak?
9. Kolejność: krąg IV w całości, potem reszta (propozycja), czy najpierw wszystkie kręgi w symulacji?
10. Strażnicy: rysowani kodem, z modelu 3D czy przez grafika (zlecenie)?
11. Dźwięk: kto robi otoczenie i motywy kręgów?
12. Łup z Cerbera w kręgu III (np. kieł albo obroża) — tak?
13. Długość partii w kręgu: jak dziś (15–21 min) czy dłużej?
