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
3. **Muzyka** (plansza, niżej): Bartosz Gąsior, Milan Wieczorek, Paweł Gierczyński, z logo Pillow Bleach.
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

## Plansza muzyki

Sekcja muzyki jest czarno-biała i mocno wyróżniona:

- **Biała plansza** przez całą szerokość ekranu, a na niej wszystko na czarno.
- **Lewa kolumna:** logo Pillow Bleach i pod nim nazwa zespołu.
  - Logo to ten sam plik co w menu (`dane/grafika/menu/zespol-pillow-bleach.png`, białe kreski). Na planszy jest
    rysowane na czarno filtrem `brightness(0)`.
- **Prawa kolumna:** nagłówek „MUZYKA” i trzy nazwiska, większe niż w reszcie napisów.
- Kolumny dzieli pionowa kreska.
- **Zwolnienie:** gdy plansza mija środek ekranu, przewijanie płynnie zwalnia do 12% prędkości i wraca.
  - Plansza zostaje na środku dłużej: przy 1280×720 przez 8,0 s zamiast 5,4 s.
  - Całe napisy trwają ok. 34 s (było ok. 25 s).
- **Wąski ekran:** gdy obie kolumny się nie mieszczą, cała plansza się zmniejsza.

## Testy

`NapisyKoncoweTesty.CzarneTloArialIPlanszaMuzykiZLogo` sprawdza:

- krój napisów ma miary Ariala, a Liberation Sans z `dane/czcionki` jest wczytany;
- tło jest czarne w rogach i na dole ekranu;
- plansza muzyki to biały pas przez całą szerokość, na 30–60% wysokości ekranu, z czarnymi kreskami logo i nazwisk;
- plansza stoi na środku ekranu dłużej niż przy stałej prędkości (o ponad 1,5 s);
- napisy same przechodzą do kroniki.

Zrzuty zapisują się w `testy/wyniki/napisy-*.png`.
