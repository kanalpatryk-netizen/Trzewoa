# Napisy końcowe (10.12)

Prośba użytkownika (10.12):

> „napisy końcowe mają być czarne i z z czcionka Arial pogrubioną
> Inicjator - Patryk Brych
> Muzyka
> Bartosz Gąsior
> Milan Wieczorek
> Paweł Gierczyński
> Podłożenie głosu
> Mnich - Paweł Gierczyński
> Rycerz - Milan Wieczorek
> Grafika
> Robert Sadło
> Oliwia Latko
> Robert Tomala
> Obliczenia i balans
> Patryk Brych
> Martyna Sadło
> (…) Sekcja muzyka ma mieć kolor czarni biały i daj tam gdzieś lgoo tego pillow Bleach, mają być mocno wyróżnieni”

Napisy pojawiają się po wygranej w Kręgu Trzecim, między śmiercią Cerbera a kroniką. Esc, spacja, Enter albo klik
od razu przechodzą do kroniki.

## Treść

Kolejność na ekranie:

1. **TRZEWIA** i pod spodem „Dante's Inferno”.
2. **Inicjator:** Patryk Brych.
3. **Muzyka** (sekcja z białą plamą i logo Pillow Bleach, niżej): Bartosz Gąsior, Milan Wieczorek, Paweł Gierczyński.
4. **Podłożenie głosu:** Mnich — Paweł Gierczyński, Rycerz — Milan Wieczorek (rola po lewej, osoba po prawej).
5. **Grafika:** Robert Sadło, Oliwia Latko, Robert Tomala.
6. **Obliczenia i balans:** Patryk Brych, Martyna Sadło.
7. „Koniec” — zostaje na środku, potem obraz gaśnie i jest kronika.

Treść jest w `src/Trzewia.Gra/Aplikacja/NapisyKoncowe.cs`. Żeby ją zmienić, wystarczy poprawić listę `TEKST`
(kolejność na liście to kolejność na ekranie) albo nazwiska muzyków w `MUZYCY`.

## Wygląd

- **Czarne tło** bez czerwonej łuny od dołu, która była tam wcześniej.
- **Arial pogrubiony** we wszystkich napisach.
  - Na Windowsie i macOS gra bierze Ariala z systemu.
  - Ariala nie wolno dołączać do gry (jest tylko w systemie). Tam, gdzie go nie ma (zwykle Linux), gra pisze krojem
    Liberation Sans Bold. Ma te same miary co Arial i wygląda prawie tak samo.
  - Plik `dane/czcionki/LiberationSans-Bold.ttf` jest bez zmian, na licencji SIL OFL 1.1, a jej tekst leży obok
    (`LiberationSans-OFL.txt`).
- **Kolory:** nazwiska są białe, a nagłówki działów szare, wersalikami i rozstrzelone.
- **Przewijanie** jak dotąd: linijki wchodzą z dołu i znikają u góry.

## Sekcja muzyki

Sekcja muzyki jest czarno-biała i mocno wyróżniona.

Pierwsza wersja (biała plansza przez całą szerokość ekranu) użytkownikowi się nie spodobała:

> „Te białe tło dla pillowbleach jest strasznie brzydkie wygląda jakby było zrobione przez przypadek jak błąd, mają być
> małe akcenty białe np jakieś kółko plama albo coś a nie cały prostokąt na cała szerokość”

Teraz sekcja jest na czarnym tle jak reszta napisów, a biel jest tylko akcentem:

- **Plama wybielacza** (jak w nazwie zespołu) po lewej:
  - nieregularna, z kilkoma wypustkami i miękkim, jakby wsiąkniętym brzegiem;
  - w środku odrobinę jaśniejsza niż przy brzegach;
  - wokół dwa bryzgi coraz mniejszych kropli: w prawo-górę i w lewo;
  - kształt jest zawsze ten sam (`SciezkaPlamy`, `KROPLE`, `WYPUSTKI` w `EkranNapisow.cs`).
- **Logo Pillow Bleach na czarno w środku plamy.** To ten sam plik co w menu
  (`dane/grafika/menu/zespol-pillow-bleach.png`, białe kreski), przerobiony na czarno filtrem `brightness(0)`.
- **Pod plamą** nazwa zespołu białymi, rozstrzelonymi wersalikami.
- **Po prawej** nagłówek „MUZYKA” i trzy nazwiska, białe i większe niż w reszcie napisów.
- **Zwolnienie:** gdy sekcja mija środek ekranu, przewijanie płynnie zwalnia do 12% prędkości i wraca. Środek plamy jest
  w pasie ±10% wysokości wokół środka ekranu przez 5,3 s, a przy stałej prędkości byłoby to 2,7 s.
- **Czas:** całe napisy trwają ok. 34 s.
- **Wąski ekran:** gdy obie kolumny się nie mieszczą, cała sekcja się zmniejsza.

## Testy

`NapisyKoncoweTesty.CzarneTloArialIMuzykaZBialaPlamaILogo` sprawdza:

- krój napisów ma miary Ariala, a Liberation Sans z `dane/czcionki` jest wczytany;
- tło jest czarne w rogach i na dole ekranu;
- w żadnej klatce nie ma białego pasa: brzegi ekranu są zawsze czarne i żaden wiersz nie jest w połowie biały;
- biel to akcent: gdy plama jest cała na ekranie, biały jest tylko 1–8% obrazu, plama ma 20–45% wysokości ekranu,
  a w niej są czarne kreski logo;
- plama zostaje przy środku ekranu dłużej niż przy stałej prędkości (o ponad 1,2 s);
- napisy same przechodzą do kroniki.

Zrzuty zapisują się w `testy/wyniki/napisy-*.png`.
