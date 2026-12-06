# Zapasy w krypcie i trupy potępionych (6.12) — notatka robocza

Prośba użytkownika:

> beda zmiany w systemie zywienia, przygotuj juz wsyztsko pod to, bedzie domyslnie postawione w naszej krypcie pare (z
> okolo 6) wiader i workow z jablkami, beda to zapasy, nie beda sie odnawiac nie bedzie mozna kupic wiecej jedzenia tak
> jak teraz, gdy sie skoncza, bedzie trzeba wyjsc na powierzchnie i brac na dol potepionych ktorzy nie zyja i ich jesc.
> co bedzie ryzykowne bo moze nas wtedy zjesc cerber, dodatkowo spowolnij jego ruchy. na powierzchni jest stanowczo za
> szybki (oraz za maly). i usun konwoj z jedzeniem (zapsiz to roboczo)

Działa tylko w **Kręgu ze zmianami** (`ZmianyKregu.Aktywne`) i poza samouczkiem — `Zapasy.Aktywne(sim)`. Wyłącznik:
`Zapasy.Wlaczone` (testy starego wiadra). Alpha i Krąg bez zmian liczą się jak dotąd (testy zgodności z TS bez zmian).

## Konwój — wyłączony roboczo

Konwój z jedzeniem (wóz z parą koni, który co jakiś czas spuszczał wiadro z kozła) jest **wyłączony, ale kod został**:

- rysunek: `src/Trzewia.Gra/Rysunek/Swiat/Konwoj.cs` — `Konwoj.stan()` zwraca `null`, gdy `Zapasy.Aktywne(sim)`
  (wozu nie ma; kozioł nad szybem zostaje — z jego bloczka zwisa lina do krypty);
- Krąg: `src/Trzewia.Gra/Rysunek/Krag/KonwojKregu.cs` — bez zmian (rysuje się tylko, gdy jest stan konwoju);
- symulacja: `Wiadro.tikWiader` nie spuszcza kolejnych wiader (odsuwa `nastepne`), `Wiadro.wiadroNaZadanie` („Nakarm”)
  odmawia (`Zapasy.ODMOWA_NAKARM`), `Wiadro.wiadroTeraz` (karty z jedzeniem) stawia tylko zapasy na start.

Żeby konwój wrócił: `Zapasy.Wlaczone = false` (wszystko jak przed 6.12) albo usunąć warunek w `Konwoj.stan()`
i w trzech miejscach w `Wiadro.cs` (szukaj `Zapasy.Aktywne`).

## Jak działa

1. **Zapasy** (`Symulacja/Zapasy.cs`, `postawNaStart`): na start w krypcie z ołtarzem (sala z siedzibą) stoi
   `NA_START` — 3 drewniane wiadra po `PORCJI_WIADRA` (13) i 3 worki po `PORCJI_WORKA` (11) jabłek = 72 porcje.
   To `WiadroJedzenia` z polem `zapas` („wiadro” | „worek” | „trup”), faza „stoi” — każdy je z nich jak z wiadra,
   kurierzy donoszą z nich warcie. Nie odnawiają się. Zasypane — przepadają; podkopane — spadają na dno kolumny.
2. **Cerber na tarasie ma stan** (`PowierzchniaKregu`), a nie wzór z tiku (wzór został tylko dla wstępu kręgu):
   - „idzie” do celu (`Krag.celCerbera(k)`) z `V_IDZIE` = 0,03 kafla/tik — 3 × wolniej niż dawny średni chód;
   - „szarpie” — przy celu zabija potępionego (`T_SZARPIE` = 440 tików), zostaje trup;
   - „goni” — kogo z ludu zobaczy na tarasie bliżej niż `WZROK` (20 kafli; przy szarpaniu `BLISKO_PRZY_ZERZE` = 9),
     z `V_GONI` = 0,074 (grabarz biegnie 0,115, z trupem 0,075); gubi go dalej niż `PORZUCA` (32), gdy ten zejdzie do
     szybu albo po `T_POSCIG` (2400 tików) — wtedy przez `SPOKOJ` (900) nikogo nie wypatruje;
   - „zre” — dopadł (`PASZCZA` 3 kafle): połyka w całości (`sim.kill(..., "zjedzony")` — bez ciała), `T_ZRE` = 720.
   - Rysunek: `SKALA_CERBERA` = 1,6 × większy, ofiara `ODSUNIECIE_OFIARY` = 6 kafli przed nim.
3. **Trupy na tarasie** (`TrupPotepionego`): leżą `TRUP_LEZY` (3 min), porcje wg sposobu zabicia (`porcjiTrupa`:
   cały 9, na pół 8, zmiażdżony 5, połknięty 0, bez głowy 9).
4. **Wyprawa po trupa** (`Symulacja/WyprawaPoTrupa.cs`, `Zapasy.krokWyprawy`):
   - kiedy: porcji w krypcie (z niesionymi i tymi, po które idą) mniej niż `naGlowe` na każdego z ludu —
     `PORCJI_NA_GLOWE` (3), a gdy pieczęć pękła po raz ostatni (stan 3 i dalej) — więcej o `NA_WALKE` (6): po zejściu
     Cerbera na tarasie trupów nie przybywa. Gdy Cerbera nie ma na tarasie — zbierają wszystko;
   - kto: grabarze; gdy ich nie ma — rycerz; gdy i jego — mnich. Naraz 1 wyprawa, 2 — gdy brakuje ponad połowy,
     3 — bez Cerbera;
   - który trup: najkrótsza wyprawa, na której przewidziany Cerber (dojdzie do celu i tam postoi) jest dalej niż
     `ODSTEP` (25) przez całą drogę; nie dalej niż `NAJDALEJ` (55) od szybu; zdąży przed rozkładem;
   - ruch: do liny pod szybem kosza (`stopaLiny`), po linie w górę (pod wylotem czeka, gdy Cerber blisko), po tarasie
     do trupa, `BIERZE_TIKOW` (90) zarzuca go na plecy, wraca `NIESIE_WOLNIEJ` (0,65 ×), po linie w dół, kładzie
     trupa w krypcie (`miejsceNaTrupa`, na prawo od liny) — leży tam jak wiadro;
   - ryzyko: zawraca, gdy Cerber blisko i idzie na niego (`ALARM` 23); goniony z bliska (`RZUCA` 9) rzuca trupa
     (leży dalej, ktoś może po niego wrócić); odcięty od szybu ucieka tylko, gdy Cerber idzie na niego, inaczej czeka
     w błocie; odcięty i głodny je z trupa na tarasie (`JE_NA_TARASIE_DO`); przyparty do skraju tarasu — ginie.
5. **UI, karty i teksty:** bez pieczęci „Nakarm” w księdze; bez kart wydarzeń, które za krew dają jedzenie
   („głód”, „wymiera” — `Wydarzenia.cs`); atlas (`Atlas/Tablice.cs`, `zZapasami`) — „Zapasy w krypcie”
   i „Trupy potępionych” zamiast „Nakarm” i „Przeciętej liny”; podpowiedź o głodzie mówi o trupach z tarasu.
6. **Rysunek** (`Rysunek/Krag/ZapasyKrypty.cs`): wiadra i worki z jabłkami (kupka maleje z porcjami, pusty worek opada),
   trupy w krypcie (z każdą porcją bardziej obgryzione), lina z bloczka kozła do dna krypty z węzłami, trup
   przerzucony przez ramię niosącego; na tarasie postać stoi na grzbiecie (`Figury.uniesienieNaTarasie`).

## Boty (36 partii: rozsądny, budowniczy, speedrun × ziarna 1–12)

36/36 wygranych, partia 14,8–20,9 min (przed: ok. 13,5–15). Z głodu: 1 śmierć na 36 partii; pożarci przez Cerbera:
6 (w 6 partiach po jednym, ok. 0,2 na partię); pościgów 0–3 na partię; trupów zniesionych 12–24 na partię; pierwsza wyprawa po ok. 5–6 min.

## Teren tarasu (6.12, druga runda)

Użytkownik: „poruszanie się tam ma być wyzwaniem”. `Symulacja/TerenTarasu.cs`:

| odcinek | szerokość | lud | Cerber | rysunek |
|---|---|---|---|---|
| grzęzawisko | 4–8 kafli | 0,38 × | 0,7 × | rozlewisko w głąb tarasu, grzęźnie po kolana |
| rumowisko | 3–5 kafli | 0,5 × | 0,82 × | łupane głazy, kości; lud wspina się wyżej |
| pokot ciał | 3–6 kafli | 0,7 × | 0,9 × | zwał błota i ciał w trzech warstwach |

- Odcinki idą od placu przy szybach (`PLAC` = 5 kafli zapasu z każdej strony) w obie strony, co 5–11 kafli ubitego
  błota, nigdy dwa tego samego rodzaju z rzędu. Układ zależy tylko od ziarna świata (własny skrót, bez losu gry).
- Wyprawy liczą czas po terenie (`TerenTarasu.czas`, `poCzasie` — koszt drogi narastająco), tak samo przewidywanie
  Cerbera. Z głodu (porcji mniej niż jedna na głowę): odstęp od Cerbera 15 zamiast 25 i trupy do 90 kafli od liny
  zamiast 55 (tak samo, gdy Cerber zszedł do walki). Po trupy idą poniżej 4 porcji na głowę (było 3).
- Pierwsza wersja terenu bez tych poprawek: 34/36 wygranych, 16 zgonów z głodu (krypta pusta, a trupy leżały dalej
  niż 55 kafli), 15 pożartych.

Boty po zmianie (36 partii): 36/36 wygranych, partia 13,9–19,4 min, z głodu 0, pożarci 13 (w 13 partiach po jednym),
pościgów 0–3, trupów zniesionych 15–25, pierwsza wyprawa po 4,5–5,4 min.

## Do decyzji użytkownika

- liczby: zapasy na start (72 porcje), porcje w trupie, `PORCJI_NA_GLOWE`, `NA_WALKE`, prędkości Cerbera,
  `WZROK`, `SKALA_CERBERA`;
- czy lud ma też czasem iść po trupy na rozkaz gracza (dziś sami, gdy zapasy się kończą);
- kładka nad szybem ze światłem jest tylko w ruchu (lud przechodzi po tarasie nad nim), bez rysunku.

## Mięso, rzeźnia, kółko „zdobądź mięso” i małe zapasy (6.12, trzecia runda)

Prośba użytkownika:

> daj możliwość zrobienia małych zapasów, niech każda jednostka ma mieć opcję zrobienia małych zapasów, będzie wtedy okno
> wyboru wg procentów (5% 15% 20% 30% 40%), wtedy bierze wór, lub jeśli zapasy są za duże, musi wziąć parę osób, i do
> tego wora pakuje jedzenie, to jedzenie może wtedy wziąć gdziekolwiek i upuścić gdziekolwiek, dzięki temu nie będzie
> trzeba bez przerwy się wracać. Co do brania ludzi z góry na pożywienie — to ma być pełna animacja tego, jak bierze się
> go na dół, kładzie na ziemi i przyrządza. Obłęd ma następować dużo wolniej, dodatkowo po przygotowaniu człowieka do
> zjedzenia nie ma się powiększać liczba jabłek w workach, tylko w workach ma się pojawiać mięso, które syci bardziej.
> Branie ludzi ma być bardziej niebezpieczne niż jest teraz i daj też komendę (jako kółko na dole na lewo od książki),
> która nakazuje zdobyć mięso. I jeden człowiek ma dawać 16 pożywienia.

> gdy nie ma już jabłek, ikonka jedzenia w księdze też ma się zmienić na mięso

### Rzeźnia i mięso (`Symulacja/Mieso.cs`)

1. **Zniesienie i położenie.** Grabarz schodzi z trupem po linie i idzie z nim do rzeźni — kolumn krypty na prawo od
   liny (`Mieso.miejsceRzezni`). Tam **kładzie** trupa na ziemi (`T_KLADZIE` = 150 tików): na rysunku trup płynnie
   zsuwa się z ramienia, przed siebie i na ziemię (`ZapasyKrypty.kladzieTrupa`). Trup leży jako `TrupWKrypcie`
   (`PowierzchniaKregu.rzeznia`), o 1,3 × większy niż dawniej, żeby nie ginął przy postaciach.
2. **Przyrządzenie.** Grabarz klęczy przy trupie i **ćwiartuje** go (`T_CWIARTUJE` = 1800 tików przy zwykłej szybkości
   kopania — obłąkany wolniej): co `KREW_CO` bryzga krew, rośnie kałuża, trup na rysunku ubywa (najpierw kończyny),
   obok przybywa kupka mięsa. Animacja: klęczy z narzędziem (ta sama klatka co przy budowie).
3. **Do worka.** Na koniec bierze mięso w ręce, niesie do worka i **wkłada** (`T_WKLADA` = 120 tików). Mięso trafia do
   worka, w którym nie ma jabłek i jest miejsce (`W_WORKU` = 16), a gdy takiego nie ma — obok stawia się nowy worek.
   **Jabłek nie przybywa** — w workach pojawia się mięso (pole `WiadroJedzenia.mieso`; na rysunku czerwone kawałki
   z łojem i kością zamiast jabłek).
4. **Liczby.** Z człowieka jest `Z_CZLOWIEKA` = **16 porcji** (połknięty przez Cerbera — nic). Porcja mięsa syci
   `SYCI` = 1,6 × bardziej niż jabłko i daje obłęd (`Obled.ZjadlTrupa`). Z pojemnika bierze się najpierw jabłka, potem
   mięso (`MiejsceJedzenia.wzietoMiesa` mówi, ile wzięto mięsa — od tego sytość i obłęd).
5. **Głód przy trupie.** Trup w rzeźni jest też źródłem jedzenia (`Wiadro.zrodlaJedzenia`): głodni gryzą go na surowo,
   choćby nie był poćwiartowany. Głodny rzeźnik nie odchodzi — odgryza kęs i ćwiartuje dalej. (Pierwsza wersja bez
   tego: 5/24 przegranych partii — lud umierał z głodu obok 16 porcji, bo rzeźnik porzucał trupa, gdy zgłodniał.)
6. Odejść od ćwiartowania można (rozkaz gracza, napad obłędu) — trup leży dalej, a przyrządzi go pierwszy wolny.
   Kto zginie z mięsem w rękach, zostawia je w worze na ziemi.

### Kółko „zdobądź mięso” (`EkranGry.PanelDolny.cs`, `ZakladkaKsiegi.rysujMieso`)

Na dole, na lewo od księgi (obok kółka „odwołaj”), małe kółko z kawałkiem mięsa — tylko w Kręgu ze zmianami.
Dotknięcie zleca wyprawę po trupa (`Mieso.zlecMieso`), choćby zapasów było dość; naraz najwyżej `ZLECEN_NAJWIECEJ` = 3
(liczba w znaczku). Prawy przycisk albo Shift — odwołuje zlecenia. Póki ktoś jest na wyprawie, wokół kółka pulsuje
pierścień. Zlecenie spada, gdy trup leży w rzeźni.

### Ikona jedzenia w księdze

Licznik jedzenia w księdze ma ikonę **jabłka**, a gdy jabłek w worach i wiadrach już nie ma — **mięsa** (surowe udo
z łojem i kroplą krwi) — `Ksiega.ikonaJedzenia`. Poza Kręgiem ze zmianami ikona jak dawniej.

### Większe ryzyko na tarasie (`Zapasy.cs`, punkt 5 w nagłówku)

| | było | jest |
|---|---|---|
| zarzucenie trupa na plecy (`BIERZE_TIKOW`) | 90 tików | 300 tików (2,5 s) |
| hałas przy zarzucaniu (`HALAS`) | — | Cerber zwęszy z 24 + 12 kafli |
| chód z trupem (`NIESIE_WOLNIEJ`) | 0,65 × | 0,5 × |
| bieg Cerbera w pościgu (`V_GONI`) | 0,074 | 0,084 (szybciej niż niosący trupa — 0,058) |
| wzrok / gubi pościg (`WZROK`, `PORZUCA`) | 20 / 32 | 24 / 38 |
| pościg najdłużej (`T_POSCIG`) | 2400 tików | 3000 tików |

Goniony z trupem na plecach Cerberowi nie ucieknie — musi trupa rzucić. Żeby lud zdążył, po trupy idą wcześniej:
poniżej 6 porcji na głowę (`PORCJI_NA_GLOWE`, było 4; mięso liczy się × 1,6).

### Obłęd dużo wolniej (`Obled.cs`)

| źródło | było | jest |
|---|---|---|
| minuta w trzewiach | 0,014 | 0,005 |
| porcja mięsa / trupa | 0,024 | 0,008 |
| kęs na surowo | 0,04 | 0,015 |
| Cerber połknął kogoś | 0,05 | 0,025 |

### Małe zapasy — wory (`Symulacja/Tobolki.cs`, `Rysunek/Interfejs/OknoZapasu.cs`)

1. **Okno.** W oknie postaci (każdej z ludu) jest „Zrób mały zapas”. Otwiera okno „Mały zapas — wór na jedzenie”: ile
   jedzenia stoi w worach i wiadrach (jabłek, mięsa) i pięć pól — **5%, 15%, 20%, 30%, 40%** — przy każdym ile to porcji,
   ilu ludzi poniesie wory (i małe worki na rysunku) oraz ostrzeżenie, gdy wolnych rąk za mało.
2. **Pakowanie.** Jeden unosi `UDZWIG` = 10 porcji. Przy większym zapasie wybrany bierze do pomocy kolejnych (najpierw
   zaznaczonych, potem najbliższych wolnych). Każdy idzie do worów i wiader i pakuje swoją część (`T_PAKUJE` = 150 tików
   przy każdym pojemniku, najpierw jabłka, potem mięso). Pomocnicy idą potem **za** tym, kto zapas zaczął.
3. **Niesie.** Z worem na plecach (worek na rysunku, robotnik w klatkach „-niesie”) pracuje i chodzi jak zwykle. Głodny
   (od `JE_OD` = 0,4) je z wora — do krypty nie wraca (`CzasDoJedzenia` go nie posyła). Syty karmi z wora głodnego obok
   (`KARMI_W` = 2,5 kafla).
4. **Upuść wór** (okno postaci): kładzie wór tam, gdzie stoi — powstaje mały zapas (`WiadroJedzenia`, `zapas`
   „tobolek”); obok innego dosypuje do niego. Pomocnicy podchodzą i dosypują swoje. Z małego zapasu je każdy jak z wiadra.
5. **Weź wór** (okno postaci): idzie do najbliższego małego zapasu i bierze, ile udźwignie.
6. Kto zginie z worem, zostawia go na ziemi. Rozkaz gracza przerywa pakowanie (niesie, co zdążył spakować).

### Boty (24 partie: rozsądny, budowniczy, speedrun × ziarna 1–8)

**24/24 wygranych**, partia 14,4–19,5 min, **z głodu 0**, pożarci przez Cerbera 0–2 na partię (razem 11
w 24 partiach), pościgów 0–9, trupów zniesionych 8–14, pierwsza wyprawa po 3,6–4,1 min. (Boty nie robią małych
zapasów — to narzędzie gracza.)

### Poprawki przy okazji

- Martwi znikają z listy co 16 tików, przed krokiem kręgu — wór zmarłego w takim tiku przepadał. Teraz `Sim.step`
  woła `Tobolki.zostaw` przed usunięciem (też dla mięsa niesionego z rzeźni).
- „Po gruzie” (`Stworzenia6.poGruzie`): gdy kreska wiernych jest zasypana, lud idzie po wierzchu do pierwszego wolnego
  kafla kreski za gruzem. Bywał nim pojedynczy dołek w środku zasypanego odcinka — ostrożny lud do niego nie schodzi,
  więc stał w miejscu. Teraz celem jest kafel, za którym kreska jest dalej wolna.

### Testy

`MiesoTesty` (11): 16 porcji mięsa z człowieka i 1,6 × sytości; z pojemnika najpierw jabłka; trup kładzie się
w rzeźni, ćwiartuje i mięso idzie do worka (jabłek nie przybywa); głodni gryzą trupa w rzeźni; zlecenie posyła po
trupa; stałe ryzyka i obłędu; mały zapas — pakowanie w kilka osób, upuszczenie, wzięcie; jedzenie z wora i wór
zmarłego; zapis z rzeźnią i worami; okno postaci i ikona jedzenia w księdze.
