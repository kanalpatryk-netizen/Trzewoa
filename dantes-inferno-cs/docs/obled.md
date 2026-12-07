# Obłęd — obrażenia psychiczne ludu (6.12)

Prośba użytkownika: „dodaj system obrażeń psychicznych. Im dłużej się gra, a szczególnie przez jedzenie innych ludzi,
jednostki mogą popaść w obłęd. Mnich będzie mógł ich leczyć modlitwą przy ołtarzu, co będzie drogie (dodaj również
w panelu deweloperskim możliwość ustawienia jednostki nieśmiertelnej i ustawienia poziomu siły na 4 od razu)”.

Kod: `src/Trzewia.Symulacja/Symulacja/Obled.cs` (cała mechanika i liczby), rytuał w `Oltarz.cs`, bot w `Bot.cs`,
rysunek w `Rysunek/Figury.cs` (znak nad głową, drżenie) i `Rysunek/Swiat/RysOltarz.cs` (ukojenie), okno ołtarza
w `Rysunek/Interfejs/OknoOltarza.cs`, panel w `Aplikacja/PanelDewelopera.cs`. Testy: `testy/Trzewia.Testy/ObledTesty.cs`.

Działa tylko w Kręgu ze zmianami (poza samouczkiem). Bez zmian kręgu pola obłędu zostają puste — zapis i gra jak dawniej.

## Skąd się bierze

Każda postać ludu (grabarz, mnich, rycerz) ma obłęd od 0 do 1. Sam z siebie nie mija.

| Źródło | Ile |
|---|---|
| minuta w trzewiach | +0,005 (po kwadransie ok. 0,08) |
| porcja mięsa zjedzona w krypcie (z worka, z małego zapasu, z rąk grabarza) | +0,008 |
| kęs trupa gryziony na surowo — w błocie tarasu, z niesionego na plecach, w rzeźni | +0,015 |
| Cerber połknął kogoś z ludu (krzyk słyszą wszyscy) | +0,025 dla każdego |

(6.12, trzecia runda — użytkownik: „obłęd ma następować dużo wolniej”: było 0,014 / 0,024 / 0,04 / 0,05.)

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

W kronice: „Grabarz #12 popada w obłęd — mnich może go ukoić przy ołtarzu.”, „… w pełnym obłędzie — w napadzie może
się zabić.”; zgon z obłędu ma znacznik `obłęd`.

## Ukojenie — rytuał przy ołtarzu (drogo)

Mnich przy ołtarzu modli się za obłąkanego:

- cena: **40 krwi i 25 wiary** (krew i wiara wracają, gdy rytuał przerwany);
- trwa 20 s; od krzyża do obłąkanego płynie strużka jasnych kropel, nad nim chłodna poświata i płatki światła;
- skutek: obłęd schodzi do zera, napad mija; mnich bierze na siebie odrobinę (6% cudzego obłędu, najmniej 1,8%);
- da się ukoić od 0,15 obłędu; w oknie ołtarza osobne pole dla każdego z trzech najciężej obłąkanych
  („Ukój: grabarz #12 (obłęd 72% — może się zabić)”).

Dla porównania: wskrzeszenie kosztuje 100 krwi, modlitwa 15. Krwi przybywa głównie ze śmierci i z ofiar,
a jej górna granica to 150 — ukojenie całej drużyny to więcej, niż można mieć naraz.

**Bot** koi od razu tego w pełnym obłędzie (gdy ma 40 wolnej krwi), obłąkanego — gdy krwi starcza z zapasem (70);
dopóki ktoś czeka na ukojenie, nie wydaje wiary poniżej 25 na szepty i cuda.

## Panel dewelopera

W inspektorze (Shift+klik na postać ludu):

- **nieśmiertelny** — postać nie umiera: zamiast śmierci wstaje z pełnym życiem i syta (rany, głód, napad obłędu);
  Cerber chwyta ją na tarasie, ale wypluwa i odchodzi;
- **siła 4** — od razu 4. poziom siły (tyle trzeba do dźwigni), punkty do następnego od zera; nie obniża wyższego;
- **obłęd +30%** i **obłęd 0** — do prób napadów i ukojenia.

W Narzędziach: **siła 4 — cały lud** i **nieśmiertelni** (cały lud; drugi raz zdejmuje).
Inspektor pokazuje obłęd (i czy trwa napad), poziom siły z postępem i „NIEŚMIERTELNY”.

## Boty

Partie botów (do 45 min gry): obłąkani pojawiają się koło 12. minuty, gdy zapasy jabłek się kończą i lud je trupy.
Pod koniec partii (14–21 min) średni obłęd to 0,4–0,65; boty odprawiają 0–3 ukojenia na partię.
24 partie (8 ziaren × rozsądny, budowniczy, speedrun): **24 wygrane** (bez obłędu na tych ziarnach też 24), 35 ukojeń,
257 napadów, 1 zgon z obłędu. Partie trwają średnio ok. minutę dłużej niż bez obłędu (obłąkani są wolniejsi).

Czas do jedzenia (`CzasDoJedzenia.czasDrogi`) wlicza napady, które przyjdą w drodze (`Obled.CzasNapadow`): obłąkany
rusza do wiadra wcześniej, bo w drodze może stanąć na 6–10 s.
