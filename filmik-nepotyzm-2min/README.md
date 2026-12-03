# Nepotyzm i demokracja – film (2 minuty)

Film edukacyjny dla szkoły średniej: **[nepotyzm-2min.mp4](nepotyzm-2min.mp4)** (1920×1080, 30 kl./s, 2:00, lektor, napisy, muzyka).
Rozwija [50-sekundową wersję](../filmik-nepotyzm/) o dwa duże tematy: **jak nepotyzm szkodzi demokracji** i **jak mu zapobiegać**.

## Plan filmu

| czas | scena | o czym |
|---|---|---|
| 0:00–0:11 | boisko | Kasia strzela najwięcej goli, a kapitanem zostaje Bartek, syn trenera. „Niesprawiedliwe? To właśnie nepotyzm.” |
| 0:11–0:20 | definicja | Ktoś, kto ma władzę, daje pracę albo stanowisko rodzinie – nie najlepszej osobie, tylko „swojej”. |
| 0:20–0:28 | skąd nazwa | Łacińskie *nepos* (wnuk, bratanek); papieże i bratankowie-kardynałowie. |
| 0:28–0:36 | dzisiaj | Burmistrz zatrudnia ciocię, wujka i kuzyna; prezes robi szwagra dyrektorem. |
| 0:36–1:13 | **demokracja** | Demokracja to mecz z uczciwym sędzią, nepotyzm – sędzia „dla swoich”. Co traci demokracja: 1. równe szanse, 2. nasze pieniądze, 3. kontrolę (układy, korupcja), 4. zaufanie (ludzie nie idą na wybory). „Demokracja bez obywateli jest jak boisko bez zawodników.” |
| 1:13–1:48 | **jak zapobiegać** | 1. otwarte konkursy, 2. jawność (wyniki naborów, pytanie urzędu), 3. nikt nie decyduje o swojej rodzinie, 4. kontrola (NIK, dziennikarze), 5. sygnaliści i ustawa, która ich chroni, 6. my – pytamy, sprawdzamy, głosujemy. |
| 1:48–1:52 | szkoła | Uczciwe głosowanie: kapitanem zostaje Kasia – za gole, nie za nazwisko taty. |
| 1:52–2:00 | do zapamiętania | „Nepotyzm to stołek za nazwisko. A demokracja to równe szanse dla każdego.” + sześć sposobów w skrócie. |

Pełny tekst lektora jest w [`linie.txt`](linie.txt) (jedna linia = jedno zdanie napisów).

Fakty, na których opiera się część o zapobieganiu (uproszczone dla ucznia):
otwarty i konkurencyjny nabór w samorządzie i służbie cywilnej, informacja o wyniku naboru w BIP,
prawo do informacji publicznej, wyłączenie urzędnika ze spraw krewnych (art. 24 KPA),
kontrole NIK, ustawa z 14 czerwca 2024 r. o ochronie sygnalistów.

## Lektor

Głos jest z syntezy mowy **VoxCPM2** (openbmb, licencja Apache-2.0). Zaprojektowano go opisem tekstowym
(spokojny, ciepły polski lektor), więc nie jest to klon żadnej prawdziwej osoby. Próbka `lektor/wzor_glosu.wav`
służy jako wzór, żeby każde zdanie brzmiało tym samym głosem.

Każde zdanie zostało sprawdzone automatycznie:
- **Whisper large-v3-turbo** porównuje usłyszany tekst ze scenariuszem; przy błędzie wymowy albo podejrzanym tempie
  zdanie jest nagrywane ponownie. Wynik: wszystkie 26 zdań bez błędów, a gotowy miks (z muzyką) Whisper przepisuje
  słowo w słowo.
- **Distill-MOS** (ocena jakości mowy 1–5): zdania w gotowej ścieżce lektora mają średnio 4,5 (od 4,3 do 4,7).
  Dla porównania stary głos RHVoice „magda” miał 3,3.

Raport z nagrania (tekst rozpoznany przez Whispera, ziarno losowania, tempo, czasy słów) jest w `lektor/raport.json`.
Żeby film zmieścił się w 2:00, mowa jest lekko przyspieszona (×1,058) filtrem `atempo`, który nie zmienia wysokości głosu.
Filtr `rubberband` wypadł gorzej (Distill-MOS spadał do 3,9).

## Jak to jest zrobione

- `glos.py nagraj [id …]` – nagrywa zdania (VoxCPM2 + kontrola Whisperem) do `lektor/zdania/` i zapisuje `lektor/raport.json`.
  Potrzebuje modeli z Hugging Face (`openbmb/VoxCPM2`, `mobiuslabsgmbh/faster-whisper-large-v3-turbo`); na 4 rdzeniach CPU
  jedna próba zdania trwa 20–50 s.
  Zmienne `TEMPO_MAX`, `ZIARNO_OD`, `CER_OK` pozwalają ponownie nagrać wybrane zdania, np. za szybkie.
- `glos.py skladaj` – składa ścieżkę lektora `build/glos.wav` i oś czasu `lektor/os_czasu.json` z czasami każdego słowa
  (tylko ffmpeg + numpy, bez modeli).
- `scena.html` – osiem scen rysowanych w SVG; każda animacja jest przypięta do chwili, w której lektor mówi dane słowo.
- `renderuj.mjs` – Playwright odtwarza stronę klatka po klatce i składa obraz przez ffmpeg
  (`node renderuj.mjs podglad 40 95.5` zapisuje pojedyncze klatki do podglądu).
- `dzwiek.py` – muzyka i efekty syntezowane w numpy. Nastrój zmienia się razem ze scenami (wesoło → napięcie →
  poważnie → wiatr na pustym stadionie → znów jasno). Muzyka jest ściszana pod lektorem (ok. 14 dB ciszej niż głos),
  całość ma −16 LUFS.
- `./buduj.sh` – buduje film z nagranych już zdań (kilka minut), bez modeli mowy.

Żeby zmienić tekst: popraw zdanie w `linie.txt` i nagraj je ponownie (`python glos.py nagraj <id>`),
a potem uruchom `./buduj.sh`. Animacje same dopasują się do nowych czasów, o ile w zdaniu zostaną słowa,
do których są przypięte (wywołania `at(…)` w `scena.html`).
