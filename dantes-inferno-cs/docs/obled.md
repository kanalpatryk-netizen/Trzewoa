# Obłęd — obrażenia psychiczne ludu (6.12, 7.12)

Prośba użytkownika: „dodaj system obrażeń psychicznych. Im dłużej się gra, a szczególnie przez jedzenie innych ludzi,
jednostki mogą popaść w obłęd. Mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie drogie (dodaj również
w panelu deweloperskim możliwość ustawienia jednostki nieśmiertelnej i ustawienia poziomu siły na 4 od razu)”.

7.12, druga prośba: „Zmniejsz jeszcze o 65% otrzymywane obrażenia psychiczne i usuń leczenie ich”. Każdy przyrost
obłędu jest teraz ×0,35 (`Obled.SLABIEJ`), a ukojenia przy ołtarzu już nie ma — obłędu nie da się uleczyć.

Kod: `src/Trzewia.Symulacja/Symulacja/Obled.cs` (cała mechanika i liczby), przerwanie dawnego ukojenia w `Oltarz.cs`,
rysunek w `Rysunek/Figury.cs` (znak nad głową, drżenie), panel w `Aplikacja/PanelDewelopera.cs`.
Testy: `testy/Trzewia.Testy/ObledTesty.cs`.

Działa tylko w Kręgu ze zmianami (poza samouczkiem). Bez zmian kręgu pola obłędu zostają puste — zapis i gra jak dawniej.

## Skąd się bierze

Każda postać ludu (grabarz, mnich, rycerz) ma obłęd od 0 do 1. Nie mija i nie da się go leczyć.

| Źródło | Ile (7.12) | Było (6.12) |
|---|---|---|
| minuta w trzewiach | +0,00175 (po kwadransie ok. 0,026) | +0,005 |
| porcja mięsa zjedzona w krypcie (z worka, z małego zapasu, z rąk grabarza) | +0,0028 | +0,008 |
| kęs trupa gryziony na surowo — w błocie tarasu, z niesionego na plecach, w rzeźni | +0,00525 | +0,015 |
| Cerber połknął kogoś z ludu (krzyk słyszą wszyscy) | +0,00875 dla każdego | +0,025 |

(6.12, trzecia runda — użytkownik: „obłęd ma następować dużo wolniej”: przedtem było 0,014 / 0,024 / 0,04 / 0,05.
7.12: wszystko jeszcze ×0,35.)

Jabłka z zapasów nic nie dają — obłęd idzie z czasu i z jedzenia ludzi. Kto przyniósł porcje z trupa i podał je
głodnemu, ten „zaraża” obłędem jedzącego (niesione porcje pamiętają, skąd są).

**Racje (7.12):** każdy przyrost obłędu mnoży się przez skutek racji: przy 0,25 ×2,5, przy 0,50 ×1,6, przy 1 bez
zmian, przy 1,25 ×0,85, przy 1,50 ×0,7, przy 2 ×0,5. Bez mnożnika jest tylko wstrząs z panelu dewelopera. Stan
umysłu ludu widać w księdze jako mały mózg na nowej stronie (za zagiętym rogiem kartki). Szczegóły: [`racje.md`](racje.md).

## Progi i skutki

| Obłęd | Stan (okno postaci) | Skutek |
|---|---|---|
| od 0,3 | **niespokojny** — szara spirala nad głową | −8% szybkości, kopania i modlitwy; mamrocze do siebie |
| od 0,6 | **obłąkany** — fioletowa spirala | −25% szybkości, kopania i modlitwy, −10% siły ciosu; co 45–90 s napad |
| od 0,95 | **w pełnym obłędzie** — krwawa spirala | jak wyżej, napady co 18–36 s; w napadzie rani się (−4 życia), a z szansą 8% się zabija |

**Napad** (6–10 s): postać staje tam, gdzie jest, dygocze i krzyczy („ZABIERZCIE ICH!”, „TO BYŁ CZŁOWIEK!”…),
nie słucha rozkazów. Napad zaczyna się tylko na własnych nogach — nie na linie, nie w wiadrze, nie w locie, nie
podczas snu ani rytuału. Losowość napadów idzie z własnego skrótu (numer postaci, tik), nie z losu gry.

W kronice: „Grabarz #12 popada w obłęd.”, „… w pełnym obłędzie — w napadzie może się zabić.”; zgon z obłędu ma
znacznik `obłęd`.

## Bez leczenia (7.12)

Do 7.12 mnich mógł ukoić obłąkanego przy ołtarzu (40 krwi, 25 wiary, 20 s). Ten rytuał zniknął:

- ołtarz go nie zna — w oknie ołtarza nie ma pola „Ukój”, a `Oltarz.czemuNie` i `odprawRytual` odpowiadają
  „obłędu nie da się uleczyć”;
- w oknie postaci stan obłąkanego ma dopisek „nie mija — obłędu nie da się uleczyć”, tak samo dymek mózgu w księdze;
- ukojenie trwające w zapisie sprzed zmiany przerywa się w pierwszym tiku po wczytaniu, a krew i wiara wracają
  (obłęd zostaje, jaki był);
- boty nie zbierają już krwi na ukojenie i nie trzymają wiary w rezerwie dla obłąkanych.

Pole `stat.ukojen` i stała `Obled.RYTUAL` zostały tylko dla starych zapisów.

## Panel dewelopera

W inspektorze (Shift+klik na postać ludu):

- **nieśmiertelny** — postać nie umiera: zamiast śmierci wstaje z pełnym życiem i syta (rany, głód, napad obłędu);
  Cerber chwyta ją na tarasie, ale wypluwa i odchodzi;
- **siła 4** — od razu 4. poziom siły (tyle trzeba do dźwigni), punkty do następnego od zera; nie obniża wyższego;
- **obłęd +30%** i **obłęd 0** — do prób napadów (to jedyny sposób, by zdjąć obłęd).

W Narzędziach: **siła 4 — cały lud** i **nieśmiertelni** (cały lud; drugi raz zdejmuje).
Inspektor pokazuje obłęd (i czy trwa napad), poziom siły z postępem i „NIEŚMIERTELNY”.

## Boty

7.12 (×0,35, bez ukojenia), 24 partie (8 ziaren × rozsądny, budowniczy, speedrun): **24 wygrane** w 14–20 min.
Pod koniec partii średni obłęd to 0,05–0,10, a najgorszy 0,07–0,13. Nikt nie dochodzi nawet do progu „niespokojny”
(0,3), więc nie ma napadów ani zgonów z obłędu. Z racją 0,25 (8 partii, rozsądny) jest podobnie: najgorszy 0,09–0,13.
Obłęd daje się więc we znaki dopiero w długiej grze albo przy dużo częstszym jedzeniu trupów na surowo; sam czas
wpędza w niepokój po ok. 170 min.

Czas do jedzenia (`CzasDoJedzenia.czasDrogi`) wlicza napady, które przyjdą w drodze (`Obled.CzasNapadow`): obłąkany
rusza do wiadra wcześniej, bo w drodze może stanąć na 6–10 s.
