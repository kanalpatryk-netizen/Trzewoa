#!/usr/bin/env python3
"""
Przyciski menu bez odręcznego oryginału (11.12: „Kontynuuj”, „Wczytaj zapis”, „Zapisz”) — w tym samym wyglądzie co
odręczne z przyciski.py: ozdobniki zdjęte z gotowego przycisku „Nowa gra”, a między nimi napis krojem Almendra
(dane/czcionki/trzewia-pismo.ttf), którym pisane są litery na odręcznych przyciskach. Wielkość pisma i linia
pisma zmierzone na gotowych przyciskach (szerokość i ilość tuszu napisu wychodzą te same co w oryginałach).

Wynik jak z przyciski.py: biała kreska na przezroczystości, ozdobniki WYSOKOSC_OZDOBNIKA px, środek ozdobników
w środku wysokości obrazka; wpis w dane/grafika/menu/przyciski/przyciski.json.

Uruchomienie: python3 narzedzia/menu/przyciski-pismem.py   (potrzebny Pillow i numpy)
"""
import json
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

TU = Path(__file__).resolve().parent
KORZEN = TU.parent.parent
KATALOG = KORZEN / 'dane/grafika/menu/przyciski'
KROJ = KORZEN / 'dane/czcionki/trzewia-pismo.ttf'
WZOR = 'nowa-gra.png'           # skąd ozdobniki
LEWY_DO, PRAWY_OD = 282, 1378   # w nowa-gra.png: lewy ozdobnik to kolumny [0, 282), prawy — [1378, koniec)
PISMO = 260                     # px — jak na odręcznych przyciskach
LINIA_PISMA = 232               # y linii pisma w obrazku wysokości 329
ODSTEP = 18                     # px między ozdobnikiem a napisem

# id pozycji menu (EkranMenu) → (plik, napis)
PRZYCISKI = {
    'wroc': ('kontynuuj', 'Kontynuuj'),
    'zapisz': ('zapisz', 'Zapisz'),
    'wczytaj': ('wczytaj-zapis', 'Wczytaj zapis'),
}


def zrob(plik: str, napis: str) -> dict:
    wzor = np.asarray(Image.open(KATALOG / WZOR).convert('RGBA'))
    alfa_wzoru = wzor[:, :, 3]
    h = alfa_wzoru.shape[0]
    lewy, prawy = alfa_wzoru[:, :LEWY_DO], alfa_wzoru[:, PRAWY_OD:]
    kroj = ImageFont.truetype(str(KROJ), PISMO)
    x0, _, x1, _ = kroj.getbbox(napis, anchor='ls')
    szer_napisu = x1 - x0
    w = lewy.shape[1] + ODSTEP + szer_napisu + ODSTEP + prawy.shape[1]
    alfa = Image.new('L', (w, h), 0)
    alfa.paste(Image.fromarray(lewy), (0, 0))
    alfa.paste(Image.fromarray(prawy), (w - prawy.shape[1], 0))
    ImageDraw.Draw(alfa).text((lewy.shape[1] + ODSTEP - x0, LINIA_PISMA), napis, font=kroj, fill=255, anchor='ls')
    rgba = np.zeros((h, w, 4), dtype=np.uint8)
    rgba[:, :, :3] = 255
    rgba[:, :, 3] = np.asarray(alfa)
    Image.fromarray(rgba, 'RGBA').save(KATALOG / f'{plik}.png', optimize=True)
    return {'plik': f'{plik}.png', 'szerokosc': w, 'wysokosc': h, 'ozdobnik': 300, 'pismem': True}


def main() -> None:
    spis_plik = KATALOG / 'przyciski.json'
    spis = json.loads(spis_plik.read_text(encoding='utf-8'))
    for id_, (plik, napis) in PRZYCISKI.items():
        spis['przyciski'][id_] = zrob(plik, napis)
        print(f'{plik}.png ← „{napis}”')
    spis_plik.write_text(json.dumps(spis, ensure_ascii=False, indent=1) + '\n', encoding='utf-8')


if __name__ == '__main__':
    main()
