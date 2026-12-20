"""Montaż trailera TRZEWIA (ujęcia liczy test FilmTrailera: TRZEWIA_TRAILER=katalog dotnet test --filter FilmTrailera): ujęcia z gry (klatki JPEG) + napisy + błyski + kasety; pisze plan dźwięku i film.
Użycie: montaz.py KATALOG_UJEC WYJSCIE.mp4 [--podglad t1,t2,...]"""
import json, subprocess, sys, os, tempfile
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

UJ = sys.argv[1]
WYJ = sys.argv[2]
PODGLAD = [float(x) for x in sys.argv[4].split(',')] if len(sys.argv) > 4 and sys.argv[3] == '--podglad' else None
W, H, FPS = 1920, 1080, 30
PAS = 112  # kaseta (pasy kinowe)
TU = os.path.dirname(os.path.abspath(__file__))
CZ = os.path.join(TU, '..', '..', 'dane', 'czcionki') + '/'
TMP = tempfile.mkdtemp(prefix='trailer-')
F_TEKST = ImageFont.truetype(CZ + 'trzewia-tekst.ttf', 58)
F_KURS = ImageFont.truetype(CZ + 'trzewia-tekst-kursywa.ttf', 50)
F_KARTA = ImageFont.truetype(CZ + 'trzewia-tekst.ttf', 92)
F_TYTUL = ImageFont.truetype(CZ + 'trzewia-tytul.ttf', 230)
F_POD = ImageFont.truetype(CZ + 'trzewia-tekst.ttf', 46)
F_MALY = ImageFont.truetype(CZ + 'trzewia-tekst-kursywa.ttf', 40)

# ── plan: (typ, ...)  ujęcie: ('u', scena, od_klatki, ile_klatek, {opcje}); karta: ('k', sekundy, {opcje})
PLAN = [
    ('k', 2.6, {'tekst': 'Trzeci krąg piekła.', 'dz': [('braam', 0.15, {'g': 0.9, 'dl': 4}), ('plik', 0.0, {'plik': 'swiat/dudnienie/glebokosc-100-glod-050-petla.mp3', 'dl': 24, 'fin': 1.5, 'fout': 3, 'g': 0.45})]}),
    ('u', 'A', 6, 108, {'tekst': 'Kara za obżarstwo.', 'z_czerni': 0.6, 'dz': [('plik', 0.0, {'plik': 'muzyka/akordy/gra-napiecie-000-petla.mp3', 'dl': 21, 'fin': 2, 'fout': 2.5, 'g': 0.5}), ('plik', 0.5, {'plik': 'muzyka/niepokoj/chor-1.mp3', 'g': 0.5, 'fin': 1})]}),
    ('u', 'A', 150, 120, {'tekst': 'Sześciu potępionych schodzi w ciemność.', 'dz': [('plik', 0.3, {'plik': 'muzyka/niepokoj/otchlan-1.mp3', 'g': 0.6})]}),
    ('u', 'B', 10, 95, {'tekst': 'Każdy metr trzeba wykuć.', 'dz': [('kucie', 0.2, {})]}),
    ('u', 'B', 110, 90, {'tekst': 'A jedzenie się kończy.', 'dz': [('plik', 0.0, {'plik': 'nagrania/pobozny/glod-02.mp3', 'g': 0.9}), ('plik', 1.2, {'plik': 'muzyka/niepokoj/szept-z-lewej-1.mp3', 'g': 0.6, 'pan': -0.6}), ('serce', 0.0, {'t1': 9.0, 'bpm0': 62, 'bpm1': 120, 'g': 0.9})]}),
    ('u', 'C', 10, 78, {'tekst': 'Po jedzenie trzeba wyjść na górę.', 'dz': [('plik', 0.2, {'plik': 'muzyka/niepokoj/szept-z-prawej-2.mp3', 'g': 0.6, 'pan': 0.6})]}),
    ('u', 'C', 90, 90, {'tekst': 'Tam, gdzie czuwa Cerber.', 'tekst_od': 0.9, 'dz': [('plik', 0.0, {'plik': 'muzyka/niepokoj/oddech-2.mp3', 'g': 0.9}), ('narastanie', 3.0, {'dl': 3.0, 'g': 0.8}), ('plik', 0.0, {'plik': 'muzyka/niepokoj/pomruk-petla.mp3', 'dl': 3.0, 'g': 0.8, 'fin': 1.5})]}),
    ('k', 0.5, {}),
    ('u', 'D', 0, 72, {'blysk': (255, 40, 20), 'dz': [('braam', 0.0, {'g': 1.0, 'dl': 3}), ('warkot', 0.05, {'dl': 1.8, 'g': 1.0}), ('bebny', 0.0, {'t1': 10.6, 'bpm': 104, 'g': 0.75}), ('plik', 0.0, {'plik': 'muzyka/akordy/gra-napiecie-100-petla.mp3', 'dl': 27.5, 'fin': 0.2, 'fout': 1.5, 'g': 0.55})]}),
    ('u', 'D', 80, 72, {'blysk': (255, 255, 255), 'ciosy': True, 'dz': [('plik', 0.1, {'plik': 'nagrania/rycerz/atak-03.mp3', 'g': 0.9}), ('uderzenie', 1.77, {'g': 1.0}), ('plik', 1.8, {'plik': 'muzyka/niepokoj/trzask-3.mp3', 'g': 0.8})]}),
    ('u', 'D', 165, 70, {'blysk': (255, 255, 255), 'ciosy': True, 'tekst': 'Sześć osób. Żadnego zastępstwa.', 'dz': [('plik', 0.3, {'plik': 'nagrania/rycerz/atak-05.mp3', 'g': 0.9}), ('uderzenie', 2.03, {'g': 1.0}), ('plik', 2.05, {'plik': 'muzyka/niepokoj/trzask-5.mp3', 'g': 0.8})]}),
    ('u', 'D', 240, 60, {'blysk': (255, 40, 20), 'tekst': 'Kogo połknie, ten nie wraca.', 'dz': [('warkot', 0.1, {'dl': 1.6, 'g': 0.9, 'f0': 48}), ('plik', 0.6, {'plik': 'muzyka/niepokoj/zabranie-1.mp3', 'g': 0.9}), ('uderzenie', 0.6, {'g': 0.8}), ('plik', 0.6, {'plik': 'nagrania/pobozny/bol-03.mp3', 'g': 0.8})]}),
    ('k', 0.9, {'tekst': 'Trzy łby.', 'duzy': True, 'dz': [('uderzenie', 0.0, {'g': 1.0})]}),
    ('u', 'D', 300, 96, {'blysk': (255, 255, 255), 'ciosy': True, 'dz': [('plik', 0.05, {'plik': 'nagrania/rycerz/atak-07.mp3', 'g': 0.9}), ('plik', 0.4, {'plik': 'zdarzenia/ostatnie-uderzenie.mp3', 'g': 1.0}), ('braam', 0.4, {'g': 0.9, 'dl': 3})]}),
    ('u', 'E', 0, 45, {'blysk': (255, 60, 30), 'tekst': 'Mnisi kruszą pieczęć.', 'tekst_dl': 4.4, 'dz': [('plik', 0.0, {'plik': 'zdarzenia/pekniecie-pomnika-1.mp3', 'g': 1.0}), ('plik', 0.0, {'plik': 'swiat/modlitwa/wiara-100-petla.mp3', 'dl': 5, 'fin': 0.3, 'fout': 1, 'g': 0.6})]}),
    ('u', 'E', 60, 45, {'blysk': (255, 60, 30), 'tekst_cd': True, 'dz': [('plik', 0.0, {'plik': 'zdarzenia/pekniecie-pomnika-2.mp3', 'g': 1.0})]}),
    ('u', 'E', 120, 45, {'blysk': (255, 60, 30), 'tekst_cd': True, 'dz': [('plik', 0.0, {'plik': 'zdarzenia/pekniecie-pomnika-1.mp3', 'g': 1.0})]}),
    ('u', 'E', 180, 75, {'dz': [('plik', 0.0, {'plik': 'zdarzenia/rozpad-pomnika-1.mp3', 'g': 1.0}), ('braam', 0.0, {'g': 0.9, 'f0': 32.7})]}),
    ('u', 'E', 270, 100, {'tekst': 'Trzy łby na ołtarz…', 'z_czerni': 0.3, 'dz': [('plik', 0.0, {'plik': 'swiat/cud.mp3', 'g': 0.8}), ('plik', 1.4, {'plik': 'muzyka/niepokoj/chor-4.mp3', 'g': 0.6})]}),
    ('u', 'E', 395, 140, {'tekst': '…i ziemia się zapada.', 'do_czerni': 0.6, 'dz': [('plik', 0.0, {'plik': 'zdarzenia/zawal-stropu-1.mp3', 'g': 1.0}), ('plik', 1.2, {'plik': 'zdarzenia/zawal-stropu-2.mp3', 'g': 1.0}), ('plik', 2.6, {'plik': 'zdarzenia/upadek-1.mp3', 'g': 1.0}), ('narastanie', 4.6, {'dl': 2.5, 'g': 0.7})]}),
    ('k', 6.0, {'tytul': True, 'dz': [('braam', 0.0, {'g': 1.0, 'dl': 5, 'f0': 30.9}), ('uderzenie', 0.0, {'g': 0.9}), ('plik', 0.3, {'plik': 'muzyka/dzwony/koniec.mp3', 'g': 0.9})]}),
]


def ladne(t):
    return t


# ── długości i czasy startu
czasy = []
t = 0.0
for el in PLAN:
    czasy.append(t)
    t += el[1] if el[0] == 'k' else el[3] / FPS
DLUGOSC = t
print(f'długość: {DLUGOSC:.2f} s')

# ── plan dźwięku
zd = []
for el, t0 in zip(PLAN, czasy):
    op = el[2] if el[0] == 'k' else el[4]
    for typ, dt, o in op.get('dz', []):
        if typ == 'kucie':
            for i, k in enumerate(np.arange(0.15, el[3] / FPS - 0.2, 0.62)):
                zd.append({'typ': 'plik', 't': t0 + dt + k, 'plik': f'swiat/kucie/stuk-{[150, 190, 170, 220, 160][i % 5]}hz.mp3', 'g': 0.8})
            continue
        e = dict(o); e['typ'] = typ; e['t'] = t0 + dt
        if typ == 'serce':
            e['t1'] = t0 + o['t1']
        zd.append(e)
json.dump({'dlugosc': DLUGOSC, 'zdarzenia': zd}, open(os.path.join(TMP, 'plan-dzwieku.json'), 'w'), ensure_ascii=False, indent=1)

# ── obraz
yy, xx = np.mgrid[0:H, 0:W]
r = np.sqrt(((xx - W / 2) / (W / 2)) ** 2 + ((yy - H / 2) / (H / 2)) ** 2)
WINIETA = np.clip(1.08 - 0.42 * r ** 2.2, 0.35, 1.0)[..., None].astype(np.float32)
del yy, xx, r


def klatka_ujecia(scena, nr):
    p = os.path.join(UJ, scena, f'k{nr:05d}.jpg')
    return Image.open(p).convert('RGB')


def grade(im):
    a = np.asarray(im).astype(np.float32)
    a = (a - 10) * 1.12  # więcej kontrastu
    a[..., 0] *= 1.04; a[..., 2] *= 0.93
    a = a * WINIETA
    return np.clip(a, 0, 255).astype(np.uint8)


def tekst_z_cieniem(im, txt, font, y, alfa, kolor=(236, 222, 196)):
    if alfa <= 0:
        return im
    warstwa = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(warstwa)
    w = d.textlength(txt, font=font)
    x = (W - w) / 2
    cien = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(cien).text((x, y + 3), txt, font=font, fill=(0, 0, 0, int(230 * alfa)))
    cien = cien.filter(ImageFilter.GaussianBlur(7))
    d.text((x, y), txt, font=font, fill=kolor + (int(255 * alfa),))
    out = Image.alpha_composite(im.convert('RGBA'), cien)
    return Image.alpha_composite(out, warstwa).convert('RGB')


def alfa_tekstu(t, dl, wej=0.45, wyj=0.45):
    if t < 0 or t > dl:
        return 0.0
    return min(1.0, t / wej, (dl - t) / wyj)


def tytul(t):
    im = Image.new('RGB', (W, H), (0, 0, 0))
    a = min(1, t / 0.25) * min(1, (6.0 - t) / 0.8)
    if a <= 0:
        return np.asarray(im)
    # łuna pod napisem
    luna = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(luna)
    txt = 'TRZEWIA'
    w = d.textlength(txt, font=F_TYTUL)
    x, y = (W - w) / 2, H / 2 - 190
    d.text((x, y), txt, font=F_TYTUL, fill=(200, 30, 10, int(255 * a * (0.75 + 0.25 * np.sin(t * 5)))))
    luna = luna.filter(ImageFilter.GaussianBlur(30))
    im = Image.alpha_composite(im.convert('RGBA'), luna)
    im = Image.alpha_composite(im, luna)
    skala = 1.0 + 0.04 * (t / 6.0)
    napis = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(napis).text((x, y), txt, font=F_TYTUL, fill=(240, 226, 200, int(255 * a)))
    napis = napis.resize((int(W * skala), int(H * skala)), Image.BICUBIC)
    ox, oy = (napis.width - W) // 2, (napis.height - H) // 2
    napis = napis.crop((ox, oy, ox + W, oy + H))
    im = Image.alpha_composite(im, napis).convert('RGB')
    im = tekst_z_cieniem(im, 'KRĄG TRZECI', F_POD, H / 2 + 90, a * min(1, max(0, (t - 0.9) / 0.5)), (200, 70, 50))
    im = tekst_z_cieniem(im, 'Zejdź niżej.', F_MALY, H / 2 + 200, a * min(1, max(0, (t - 2.2) / 0.6)))
    return np.asarray(im)


def kaseta(a):
    a[:PAS] = 0
    a[H - PAS:] = 0
    return a


def klatki():
    """Generator klatek (numpy RGB) całego filmu."""
    tekst_ciagly = None
    for el, t0 in zip(PLAN, czasy):
        if el[0] == 'k':
            dl, op = el[1], el[2]
            n = int(round(dl * FPS))
            for i in range(n):
                t = i / FPS
                if op.get('tytul'):
                    yield tytul(t); continue
                im = Image.new('RGB', (W, H), (0, 0, 0))
                if op.get('tekst'):
                    f = F_KARTA if not op.get('duzy') else ImageFont.truetype(CZ + 'trzewia-tytul.ttf', 120)
                    bb = ImageDraw.Draw(im).textbbox((0, 0), op['tekst'], font=f)
                    im = tekst_z_cieniem(im, op['tekst'], f, H / 2 - (bb[3] - bb[1]) / 2 - bb[1], alfa_tekstu(t, dl, 0.35 if not op.get('duzy') else 0.05, 0.35))
                yield np.asarray(im)
            tekst_ciagly = None
            continue
        _, scena, od, ile, op = el
        dl = ile / FPS
        if op.get('tekst'):
            tekst_ciagly = (op['tekst'], t0 + op.get('tekst_od', 0.25), op.get('tekst_dl', dl - op.get('tekst_od', 0.25) - 0.1))
        elif not op.get('tekst_cd'):
            tekst_ciagly = None
        for i in range(ile):
            t = i / FPS
            im = klatka_ujecia(scena, od + i)
            a = grade(im).astype(np.float32)
            # z czerni / do czerni
            if op.get('z_czerni') and t < op['z_czerni']:
                a *= t / op['z_czerni']
            if op.get('do_czerni') and dl - t < op['do_czerni']:
                a *= max(0, (dl - t) / op['do_czerni'])
            # błysk na cięciu
            if op.get('blysk') and i < 5:
                k = [0.85, 0.55, 0.3, 0.12, 0.04][i]
                a = a * (1 - k) + np.array(op['blysk'], np.float32) * k
            a = np.clip(a, 0, 255).astype(np.uint8)
            kaseta(a)
            im = Image.fromarray(a)
            if tekst_ciagly:
                txt, ts, td = tekst_ciagly
                im = tekst_z_cieniem(im, txt, F_KURS, H - PAS + 22, alfa_tekstu(t0 + t - ts, td))
            yield np.asarray(im)


if PODGLAD:
    want = {int(round(x * FPS)): x for x in PODGLAD}
    for i, k in enumerate(klatki()):
        if i in want:
            Image.fromarray(k).save(os.path.join(TMP, f'podglad-{want[i]:05.1f}.jpg'), quality=85)
        if i > max(want):
            break
    sys.exit()

sciezka = os.path.join(TMP, 'dzwiek.wav')
subprocess.run([sys.executable, os.path.join(TU, 'dzwiek.py'), os.path.join(TMP, 'plan-dzwieku.json'), sciezka], check=True)
ff = subprocess.Popen(['ffmpeg', '-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{W}x{H}', '-r', str(FPS), '-i', '-',
                       '-i', sciezka, '-c:v', 'libx264', '-preset', 'medium', '-crf', '19', '-pix_fmt', 'yuv420p',
                       '-c:a', 'aac', '-b:a', '192k', '-shortest', '-movflags', '+faststart', WYJ], stdin=subprocess.PIPE)
for k in klatki():
    ff.stdin.write(k.tobytes())
ff.stdin.close()
ff.wait()
print('gotowe', WYJ)
