# Obłęd — obrażenia psychiczne ludu (6.12, 7.12)

Prośba użytkownika: „dodaj system obrażeń psychicznych. Im dłużej się gra, a szczególnie przez jedzenie innych ludzi,
jednostki mogą popaść w obłęd. Mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie drogie (dodaj również
w panelu deweloperskim możliwość ustawienia jednostki nieśmiertelnej i ustawienia poziomu siły na 4 od razu)”.

7.12, druga prośba: „Zmniejsz jeszcze o 65% otrzymywane obrażenia psychiczne i usuń leczenie ich”. Każdy przyrost
obłędu jest teraz ×0,35 (`Obled.SLABIEJ`), a ukojenia przy ołtarzu już nie ma — obłędu nie da się uleczyć.

7.12, trzecia prośba: „popraw balans” (przy ×0,35 i dawnych progach nikt w zwykłej partii nie dochodził nawet do
niepokoju). Przyrosty zostają ×0,35, ale progi są niżej: **0,1 / 0,25 / 0,45** (było 0,3 / 0,6 / 0,95). Niepokój
przychodzi pod koniec zwykłej partii, a obłąkanie i pełny obłęd dopiero w długiej grze. Obłędu nie da się leczyć, więc
groźne stadia muszą być rzadkie.

Kod: `src/Trzewia.Symulacja/Symulacja/Obled.cs` (cała mechanika i liczby), przerwanie dawnego ukojenia w `Oltarz.cs`,
rysunek w `Rysunek/Figury.cs` (znak nad głową, drżenie), panel w `Aplikacja/PanelDewelopera.cs`.
Testy: `testy/Trzewia.Testy/ObledTesty.cs`.

Działa tylko w Kręgu ze zmianami (poza samouczkiem). Bez zmian kręgu pola obłędu zostają puste — zapis i gra jak dawniej.

## Skąd się bierze

Każda postać ludu (grabarz, mnich, rycerz) ma obłęd od 0 do 1. Nie mija i nie da się go leczyć. Przy racji 1
najgorszy z ludu ma ok. 0,1 pod koniec zwykłej partii (15–20 min) i dalej zbiera ok. 0,008 na minutę, póki lud je
trupy.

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

| Obłęd | Gracz widzi | Stan (okno postaci) | Skutek | Kiedy (racja 1, najgorszy z ludu; po 20. min — szacunek) |
|---|---|---|---|---|
| od 0,1 | od 30% | **niespokojny** — szara spirala nad głową | −8% szybkości, kopania i modlitwy; mamrocze do siebie | ok. 15.–18. minuty |
| od 0,25 | od 60% | **obłąkany** — fioletowa spirala | −25% szybkości, kopania i modlitwy, −10% siły ciosu; co 45–90 s napad | ok. 35.–40. minuty |
| od 0,45 | od 95% | **w pełnym obłędzie** — krwawa spirala | jak wyżej, napady co 18–36 s; w napadzie rani się (−4 życia), a z szansą 8% się zabija | ok. godziny |

**Skala gracza** (`Obled.Skala`): okno postaci („niespokojny (30%)”), dymek i mózg w księdze oraz panel dewelopera
pokazują stopień obłędu na dawnej skali — progi wypadają na 30%, 60% i 95%, a między nimi liczy się liniowo. Dzięki
temu mózg psuje się w tych samych miejscach co przed zmianą progów.

**Zapis sprzed zmiany progów** (pole `StanLudu.obledProgi` puste) przelicza się raz, w pierwszym kroku po wczytaniu:
każdy ma ten sam stopień i procent co przed wczytaniem (obłąkany 62% zostaje obłąkanym 62%, a nie wpada w pełny
obłęd).

Szybciej przy głodowych racjach (×2,5 za każdy przyrost), jedzeniu na surowo (kęs ×1,9 porcji z krypty) i gdy Cerber
kogoś połknie; wolniej przy racjach 1,25–2 (×0,85–×0,5).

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
- **obłęd +30%** (na skali gracza: od zera — niepokój, dwa razy — obłąkanie) i **obłęd 0** — do prób napadów (to
  jedyny sposób, by zdjąć obłęd).

W Narzędziach: **siła 4 — cały lud** i **nieśmiertelni** (cały lud; drugi raz zdejmuje).
Inspektor pokazuje obłęd (i czy trwa napad), poziom siły z postępem i „NIEŚMIERTELNY”.

## Boty

7.12 po poprawie balansu (×0,35, progi 0,1 / 0,25 / 0,45, bez ukojenia), po 24 partie (8 ziaren × rozsądny,
budowniczy, speedrun):

| Racja | Wygrane | Partie z niespokojnym na końcu | Z obłąkanym | Napady | Zgony z obłędu |
|---|---|---|---|---|---|
| 1 | 24 (14–20 min) | 13 (pierwszy w 15.–18. min) | 0 | 0 | 0 |
| 0,25 | 21 | 14 | 3 (koło 42. min) | 12 | 0 |

Przy racji 0,25 trzy partie trwały 45 minut. Nie z powodu obłędu: przy dawnych progach dwie z nich też się nie
kończyły. W nich pod koniec obłąkani mieli 63–64%, nikt nie był w pełnym obłędzie. W zwykłej partii stopnie pod koniec
to ok. 10–35%, a mózg w księdze jest „zmącony”.

Test balansu: `ObledTesty.BalansNiepokojPodKoniecPartiiAleBezObleduINapadow` (3 partie: niespokojny jest, obłąkanego
i napadów nie ma).

Czas do jedzenia (`CzasDoJedzenia.czasDrogi`) wlicza napady, które przyjdą w drodze (`Obled.CzasNapadow`): obłąkany
rusza do wiadra wcześniej, bo w drodze może stanąć na 6–10 s.
