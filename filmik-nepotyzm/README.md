# Nepotyzm – filmik (50 s)

Krótki film edukacyjny dla szkoły średniej: **[nepotyzm.mp4](nepotyzm.mp4)** (1920×1080, 30 kl./s, 50 s, z lektorem i napisami).

## Scenariusz (tekst lektora)

| czas | scena | tekst |
|---|---|---|
| 0–10 s | boisko | Szkoła wybiera kapitana drużyny. Kasia trenuje od pięciu lat i strzela najwięcej goli. Ale kapitanem zostaje syn trenera, Bartek, który myli piłkę z arbuzem. |
| 10–20 s | definicja | To właśnie nepotyzm. Ktoś, kto ma władzę, daje pracę albo stanowisko swojej rodzinie. Nie dlatego, że ta osoba jest najlepsza, tylko dlatego, że jest swoja. |
| 20–29 s | skąd ta nazwa | Nazwa pochodzi od łacińskiego słowa nepos, czyli bratanek albo wnuk. Kilkaset lat temu niektórzy papieże robili swoich bratanków kardynałami. |
| 29–39 s | dzisiaj | Dziś to na przykład prezes, który robi szwagra dyrektorem, choć ten nie umie wysłać maila. Albo burmistrz, który zatrudnia w urzędzie całą rodzinę, od cioci po kuzyna. |
| 39–44 s | skutki | Przez to zdolni tracą szansę, a ważne sprawy prowadzą ci, którzy nie mają pojęcia. |
| 44–50 s | do zapamiętania | Zapamiętaj: nepotyzm to stołek za nazwisko, a nie za umiejętności. |

Tekst lektora jest w [`linie.txt`](linie.txt) (jedna linia = jedno zdanie napisów).

## Jak to jest zrobione

- `dzwiek.py glos` – lektor z syntezatora mowy RHVoice (głos „magda”, tempo 110%), bez internetu; zapisuje czasy zdań do `build/os_czasu.json`.
- `scena.html` – sześć scen rysowanych w SVG; każda animacja jest przypięta do czasu wypowiadanego słowa.
- `renderuj.mjs` – Playwright odtwarza stronę klatka po klatce i składa obraz przez ffmpeg (`node renderuj.mjs podglad 9.5 28` daje pojedyncze klatki do podglądu).
- `dzwiek.py miks` – muzyka i efekty (gwizdek, „plask” arbuza, pieczątka…) syntezowane w numpy, muzyka ściszana pod lektorem, głośność −16 LUFS.
- `./buduj.sh` – buduje całość od zera (ok. 2 minuty).

Żeby zmienić tekst: popraw `linie.txt` i uruchom `./buduj.sh`. Animacje same dopasują się do nowych czasów, o ile w zdaniu zostaną słowa, do których są przypięte (wywołania `at(…)` w `scena.html`).
