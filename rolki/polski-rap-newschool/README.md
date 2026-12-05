# Rolka: 5 ciekawostek o nowej szkole polskiego rapu

[**rolka-polski-rap-newschool.mp4**](rolka-polski-rap-newschool.mp4): pion 1080×1920, 30 kl./s, **49,2 s**,
głośność −14 LUFS (pod Instagram, TikTok i YouTube Shorts), lektor, własny bit boom-bap w tle,
napisy z podświetleniem czytanego słowa.

## Scenariusz (lektor)

| # | Na ekranie | Lektor |
|---|---|---|
| — | 5 CIEKAWOSTEK O NOWEJ SZKOLE POLSKIEGO RAPU | 5 ciekawostek o nowej szkole polskiego rapu, o których mogłeś nie wiedzieć. |
| 1 | TACO HEMINGWAY URODZIŁ SIĘ W KAIRZE | Po pierwsze. Taco Hemingway urodził się w Kairze, a jego „Trójkąt warszawski” z 2014 roku można było pobrać za darmo. |
| 2 | „SOMA 0,5 MG” TO NARKOTYK Z KSIĄŻKI | Po drugie. Tytuł płyty Taconafide, „Soma 0,5 mg”, to nawiązanie do narkotyku szczęścia z powieści Huxleya „Nowy wspaniały świat”. |
| 3 | QUEBONAFIDE TO KUBA GRABOWSKI | Po trzecie. Quebonafide to Kuba Grabowski, a w jego ksywce kryje się łacińskie „bona fide”, czyli „w dobrej wierze”. |
| 4 | MATA WYDAŁ HIT JAKO LICEALISTA | Po czwarte. Mata wydał „Patointeligencję” jako licealista z warszawskiego Batorego, a płytę nazwał po prostu „100 dni do matury”. |
| 5 | OJCIEC MATY NAPISAŁ KSIĄŻKĘ „JAK WYCHOWAĆ RAPERA” | I na koniec. Ojciec Maty, profesor prawa Marcin Matczak, napisał książkę „Jak wychować rapera”. |
| — | KTÓRA CIĘ ZASKOCZYŁA? | Która ciekawostka cię zaskoczyła? Napisz w komentarzu! |

## Opis do posta

> 5 ciekawostek o nowej szkole polskiego rapu 🔥 Która cię zaskoczyła? 👇
>
> #polskirap #rap #hiphop #tacohemingway #quebonafide #taconafide #mata #ciekawostki #newschool

## Skąd fakty

- **Taco Hemingway, Kair i darmowy „Trójkąt warszawski”**: [Wikipedia: Trójkąt warszawski](https://www.wikipedia.com/wiki/Tr%C3%B3jk%C4%85t_warszawski),
  [Wikipedia: Taco Hemingway / Taconafide](https://wikipedia.com/wiki/Taconafide), [ebilet.pl](https://www.ebilet.pl/now/taco-hemingway-odswiezony-remaster-trojkata-warszawskiego-i-fizyczna-reedycja-juz-dostepne/)
- **„Soma” i Huxley**: [Groove.pl: Soma, tekst i interpretacja](https://www.groove.pl/taconafide/soma/piosenka/936901),
  [Last.fm: SOMA 0,5 mg](https://www.last.fm/music/TACONAFIDE/SOMA+0,5+mg), [Wikipedia: Soma (Brave New World)](https://en.wikipedia.org/wiki/Soma_(Brave_New_World))
- **Quebonafide = Jakub Grabowski, „bona fide”**: [Wikiwand: Quebonafide](https://www.wikiwand.com/en/articles/Quebonafide), [Last.fm](https://last.fm/music/Quebonafide/+wiki).
  Celowo **nie** piszę, że to „gra słów Kuba + bona fide”. Tak to tłumaczą fani, ale nie znalazłem wypowiedzi samego artysty.
- **Mata, Batory, klip w swetrach z logo szkoły**: [se.pl](https://www.se.pl/warszawa/to-skandal-dyrektor-warszawskiego-liceum-oburzony-teledyskiem-patointeligencji-aa-8FuV-KAYA-d7t6.html),
  [eska.pl](https://www.eska.pl/rozrywka/hotplota/mata-ma-problem-patointeligencja-bez-zgody-wladz-liceum-na-wykorzystanie-wizerunku-aa-UXsr-CJDj-oTWM.html), [Wikipedia: Mata](https://Www.wikipedia.org/wiki/Mata_(rapper))
- **Marcin Matczak, „Jak wychować rapera”, #Hot16Challenge2**: [Wprost: książka](https://www.wprost.pl/10468648),
  [Wprost: Hot16Challenge2](https://www.wprost.pl/10323441), [Spider's Web](https://rozrywka.spidersweb.pl/jak-wychowac-rapera-mata-marcin-matczak)

## Głos

Lektor to **Piper** (model VITS, polski głos `pl_PL-darkman-medium`). To najlepszy model mowy, jaki dało się uruchomić
w tej sesji bez klucza do płatnej usługi. Każdą kwestię wygenerowałem 10 razy, a model rozpoznawania mowy
**Whisper turbo** wybrał najwyraźniejszą wersję. Obce nazwy lektor czyta z pisowni fonetycznej („Tako Hemingłej”,
„Takonafide”, „Kłebonafide”, „Haksleja”), a napisy pokazują pisownię prawdziwą. Najsłabiej brzmi „Quebonafide”.

Jeśli masz klucz do **ElevenLabs** (najlepszy polski TTS), mogę podmienić lektora. Tekst wystarczy wkleić do
ElevenLabs (model *Eleven v3* albo *Multilingual v2*) i wymienić ścieżkę audio.

## Jak wygenerować ponownie

W folderze [`generator/`](generator):

1. `pip install piper-tts sherpa-onnx soundfile scipy numpy pillow` i ffmpeg w systemie.
2. Głos do `generator/models/` (z wydań `k2-fsa/sherpa-onnx`, tag `tts-models`: `vits-piper-pl_PL-darkman-medium.tar.bz2`),
   Whisper do `generator/asr/` (tag `asr-models`: `sherpa-onnx-whisper-turbo.tar.bz2`, wystarczą pliki `int8` i `tokens`).
3. `mkdir glos && python3 glos.py darkman-medium glos 0.9 10`: lektor, 10 prób na kwestię, wybór najwyraźniejszej.
4. `python3 wideo.py glos rolka.mp4`: bit, miks, napisy i wideo.

Tekst, tytuły i podpisy są w `script.json`. W polu `text` zapis `Taco{Tako}` znaczy: na napisie „Taco”, lektor czyta „Tako”.
