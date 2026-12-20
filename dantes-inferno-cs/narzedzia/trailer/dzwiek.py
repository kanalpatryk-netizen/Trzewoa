"""Ścieżka dźwiękowa trailera: dźwięki gry + syntezowane uderzenia. Użycie: dzwiek.py plan.json wynik.wav"""
import json, os, subprocess, sys
import numpy as np

SR = 48000
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'dane', 'dzwieki') + '/'
plan = json.load(open(sys.argv[1]))
DL = plan['dlugosc']
mix = np.zeros((int(SR * (DL + 1)), 2), np.float32)
_cache = {}


def wczytaj(nazwa):
    if nazwa not in _cache:
        raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', D + nazwa, '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-'],
                             capture_output=True, check=True).stdout
        x = np.frombuffer(raw, np.float32).reshape(-1, 2)
        _cache[nazwa] = x / (np.max(np.abs(x)) + 1e-9) * 0.9
    return _cache[nazwa]


def wstaw(syg, t, g=1.0, fin=0.0, fout=0.0, dl=None, pan=0.0):
    if syg.ndim == 1:
        syg = np.stack([syg, syg], 1)
    if dl is not None:
        n = int(dl * SR)
        if len(syg) < n:  # pętla
            syg = np.tile(syg, (n // len(syg) + 1, 1))
        syg = syg[:n]
    syg = syg.astype(np.float32) * g
    n = len(syg)
    env = np.ones(n, np.float32)
    if fin > 0:
        k = min(n, int(fin * SR)); env[:k] = np.linspace(0, 1, k) ** 2
    if fout > 0:
        k = min(n, int(fout * SR)); env[n - k:] *= np.linspace(1, 0, k) ** 2
    syg = syg * env[:, None]
    if pan:
        syg = syg * np.array([1 - max(0, pan), 1 + min(0, pan)], np.float32)
    a = int(t * SR)
    b = min(len(mix), a + n)
    mix[a:b] += syg[:b - a]


def lp(x, fc):
    """Prosty filtr dolnoprzepustowy (jednobiegunowy, dwa razy)."""
    a = np.exp(-2 * np.pi * fc / SR)
    from scipy.signal import lfilter
    for _ in range(2):
        x = lfilter([1 - a], [1, -a], x)
    return x


def braam(dl=3.5, f0=36.7, g=1.0):
    t = np.arange(int(dl * SR)) / SR
    env = np.exp(-t / (dl * 0.35)) * np.minimum(1, t / 0.015)
    x = np.zeros_like(t)
    for f, a in ((f0, 1), (f0 * 1.5, 0.6), (f0 * 2, 0.7), (f0 * 3, 0.25), (f0 * 2.02, 0.5)):
        ph = 2 * np.pi * f * t + 0.3 * np.sin(2 * np.pi * 5.5 * t)
        x += a * (2 * ((ph / (2 * np.pi)) % 1) - 1)  # piła
    x = lp(x, 520) * env
    sub = np.sin(2 * np.pi * f0 * t * (1 - 0.15 * t / dl)) * np.exp(-t / (dl * 0.5))
    rng = np.random.default_rng(1)
    szum = lp(rng.standard_normal(len(t)), 900) * np.exp(-t / 0.12) * 0.6
    y = 0.55 * x + 0.8 * sub + szum
    return (np.tanh(y * 1.6) * g).astype(np.float32)


def uderzenie(g=1.0):
    t = np.arange(int(1.8 * SR)) / SR
    f = 30 + 90 * np.exp(-t / 0.08)
    sub = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.45)
    rng = np.random.default_rng(2)
    trzask = lp(rng.standard_normal(len(t)), 2500) * np.exp(-t / 0.05)
    return (np.tanh((sub * 1.2 + trzask * 0.8) * 1.4) * g).astype(np.float32)


def narastanie(dl=2.0, g=1.0):
    t = np.arange(int(dl * SR)) / SR
    u = t / dl
    rng = np.random.default_rng(3)
    szum = rng.standard_normal(len(t))
    from scipy.signal import lfilter
    out = np.zeros_like(t)
    # szum coraz jaśniejszy: mieszanka dwóch filtrów
    ciemny, jasny = lp(szum, 300), lp(szum, 4000)
    out = ciemny * (1 - u) + jasny * u
    ton = np.sin(2 * np.pi * np.cumsum(60 + 400 * u ** 2) / SR) * 0.3
    return ((out * 0.7 + ton) * u ** 2.2 * g).astype(np.float32)


def warkot(dl=1.6, g=1.0, f0=55):
    t = np.arange(int(dl * SR)) / SR
    rng = np.random.default_rng(4)
    szum = lp(rng.standard_normal(len(t)), 380)
    trem = 0.55 + 0.45 * np.sin(2 * np.pi * 23 * t + 2 * np.sin(2 * np.pi * 3 * t))
    f = f0 * (1 + 0.25 * np.sin(2 * np.pi * 1.3 * t))
    pila = 2 * ((np.cumsum(f) / SR) % 1) - 1
    env = np.minimum(1, t / 0.08) * np.minimum(1, (dl - t) / 0.5)
    y = (szum * 2.5 + lp(pila, 700) * 0.8) * trem * env
    return (np.tanh(y * 2) * g).astype(np.float32)


def serce(t0, t1, bpm0, bpm1, g=1.0):
    t = t0
    while t < t1:
        u = (t - t0) / max(0.01, t1 - t0)
        bpm = bpm0 + (bpm1 - bpm0) * u
        for dt, a in ((0, 1), (0.16, 0.7)):
            tt = np.arange(int(0.35 * SR)) / SR
            s = np.sin(2 * np.pi * (48 + 40 * np.exp(-tt / 0.03)) * tt) * np.exp(-tt / 0.09)
            wstaw(np.tanh(s * 2) * a * g * (0.6 + 0.4 * u), t + dt)
        t += 60 / bpm


for z in plan['zdarzenia']:
    typ = z['typ']
    t = z['t']
    g = z.get('g', 1.0)
    if typ == 'plik':
        wstaw(wczytaj(z['plik']), t, g, z.get('fin', 0), z.get('fout', 0.05), z.get('dl'), z.get('pan', 0))
    elif typ == 'braam':
        wstaw(braam(z.get('dl', 3.5), z.get('f0', 36.7)), t, g, 0, 0.3)
    elif typ == 'uderzenie':
        wstaw(uderzenie(), t, g)
    elif typ == 'narastanie':
        dl = z.get('dl', 2.0)
        wstaw(narastanie(dl), t - dl, g)
    elif typ == 'warkot':
        wstaw(warkot(z.get('dl', 1.6), 1.0, z.get('f0', 55)), t, g)
    elif typ == 'bebny':
        tt = np.arange(int(0.5 * SR)) / SR
        tom = np.sin(2 * np.pi * np.cumsum(52 + 60 * np.exp(-tt / 0.04)) / SR) * np.exp(-tt / 0.18)
        klik = np.random.default_rng(5).standard_normal(len(tt)) * np.exp(-tt / 0.008) * 0.3
        tom = np.tanh((tom + klik) * 1.8).astype(np.float32)
        k, n = t, 0
        while k < z['t1']:
            wstaw(tom, k, g * (1.0 if n % 4 == 0 else 0.65))
            if n % 2 == 1:
                wstaw(tom, k + 60 / z['bpm'] / 2, g * 0.4)
            k += 60 / z['bpm']; n += 1
    elif typ == 'serce':
        serce(t, z['t1'], z['bpm0'], z['bpm1'], g)

mix = mix[:int(SR * DL)]
# kompresja/ogranicznik miękki i normalizacja
szczyt = np.max(np.abs(mix)) + 1e-9
mix = mix / szczyt * 1.6
mix = np.tanh(mix) * 0.92
# wyciszenie na samym końcu
k = int(0.6 * SR)
mix[-k:] *= np.linspace(1, 0, k)[:, None]
import wave
pcm = (np.clip(mix, -1, 1) * 32767).astype(np.int16)
with wave.open(sys.argv[2], 'wb') as w:
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes(pcm.tobytes())
print('ok', sys.argv[2], len(mix) / SR)
