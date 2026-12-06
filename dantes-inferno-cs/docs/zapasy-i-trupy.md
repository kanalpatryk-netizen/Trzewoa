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
