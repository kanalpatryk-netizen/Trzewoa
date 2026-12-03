#!/usr/bin/env python3
"""Muzyka, efekty i miks do 2-minutowego filmu o nepotyzmie.

  python3 dzwiek.py  -> build/audio.wav

Bierze lektora z build/glos.wav i czasy z lektor/os_czasu.json (oba robi glos.py),
a listę efektów z build/efekty.json (zapisuje ją renderuj.mjs). Muzyka i efekty są
syntezowane tutaj, bez gotowych próbek.
"""
import json
import os
import subprocess
import wave

import numpy as np

SR = 48000
TU = os.path.dirname(os.path.abspath(__file__))
BUILD = os.path.join(TU, "build")
OS_CZASU = json.load(open(os.path.join(TU, "lektor", "os_czasu.json"), encoding="utf-8"))
DLUGOSC = OS_CZASU["dlugosc"]


def czytaj_wav(sciezka):
    with wave.open(sciezka) as w:
        assert w.getframerate() == SR, w.getframerate()
        a = np.frombuffer(w.readframes(w.getnframes()), dtype=np.int16).astype(np.float32) / 32768
        if w.getnchannels() == 2:
            a = a.reshape(-1, 2).mean(axis=1)
        return a


def zapisz_wav(sciezka, a):
    a = np.clip(a, -1, 1)
    with wave.open(sciezka, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((a * 32767).astype(np.int16).tobytes())


def granice_scen():
    """Początek każdej sceny – tak samo jak w scena.html (środek przerwy między scenami)."""
    zd = OS_CZASU["zdania"]
    wynik = {}
    for i, z in enumerate(zd):
        if z["scena"] in wynik:
            continue
        wynik[z["scena"]] = 0.0 if i == 0 else (zd[i - 1]["koniec"] + z["start"]) / 2
    return wynik


def start_zdania(id_):
    return next(z["start"] for z in OS_CZASU["zdania"] if z["id"] == id_)


# ---------- klocki syntezy ----------

def nuta(f, d, glosnosc=1.0, barwa="marimba"):
    t = np.arange(int(d * SR)) / SR
    if barwa == "marimba":
        s = np.sin(2 * np.pi * f * t) + 0.35 * np.sin(2 * np.pi * 4 * f * t) * np.exp(-t * 30)
        env = np.exp(-t * 6.0)
    elif barwa == "pluck":
        s = sum(np.sin(2 * np.pi * f * k * t) / k ** 1.3 for k in range(1, 7))
        env = np.exp(-t * 9.0)
    elif barwa == "bas":
        s = np.sin(2 * np.pi * f * t) + 0.25 * np.sin(2 * np.pi * 2 * f * t)
        env = np.exp(-t * 3.5)
    elif barwa == "dzwonek":
        s = np.sin(2 * np.pi * f * t) + 0.5 * np.sin(2 * np.pi * 2.76 * f * t) * np.exp(-t * 8)
        env = np.exp(-t * 3.0)
    else:
        s = np.sin(2 * np.pi * f * t)
        env = np.exp(-t * 4)
    atak = np.minimum(1, t / 0.006)
    return (s * env * atak * glosnosc).astype(np.float32)


def plama(midi_lista, d, glosnosc):
    """Miękki, długi akord w tle (pad): kilka lekko rozstrojonych sinusów, powolne wejście i wyjście."""
    t = np.arange(int(d * SR)) / SR
    s = np.zeros_like(t)
    for m in midi_lista:
        f = hz(m)
        for odstr in (-0.12, 0.0, 0.12):
            s += np.sin(2 * np.pi * f * 2 ** (odstr / 12) * t) + 0.2 * np.sin(2 * np.pi * 2 * f * 2 ** (odstr / 12) * t)
    env = np.minimum(1, t / 0.5) * np.minimum(1, (d - t) / 0.6)
    return (s / (3 * len(midi_lista)) * env * glosnosc).astype(np.float32)


def hz(midi):
    return 440.0 * 2 ** ((midi - 69) / 12)


def szum(n, rng):
    return rng.uniform(-1, 1, n).astype(np.float32)


def dolnoprzepust(x, alfa):
    """Jednobiegunowy filtr; alfa może być tablicą (filtr zmienny w czasie)."""
    y = np.empty_like(x)
    alfa = np.broadcast_to(np.asarray(alfa, dtype=np.float32), x.shape)
    acc = 0.0
    for i in range(len(x)):
        acc += alfa[i] * (x[i] - acc)
        y[i] = acc
    return y


def wstaw(cel, dzwiek, t):
    s = int(t * SR)
    if s >= len(cel) or s < 0:
        return
    e = min(len(cel), s + len(dzwiek))
    cel[s:e] += dzwiek[: e - s]


# ---------- muzyka ----------
# Jedno tempo przez cały film, ale nastrój zmienia się razem ze scenami:
#   wstęp (boisko, definicja, historia, dziś)  – wesoło, C–G–Am–F
#   demokracja: mecz z sędzią                   – napięcie, Am–F–C–G
#   co traci demokracja (cztery straty)         – poważnie, Am–F–Dm–E, bez melodii
#   puste boisko                                – sam wiatr i długi akord
#   jak zapobiegać, szkoła                      – znów jasno i żwawo, z klaskaniem
PROGRESJE = {
    "wesolo": ([[60, 64, 67], [55, 59, 62], [57, 60, 64], [53, 57, 60]], [36, 43, 45, 41]),
    "napiecie": ([[57, 60, 64], [53, 57, 60], [60, 64, 67], [55, 59, 62]], [45, 41, 36, 43]),
    "powaznie": ([[57, 60, 64], [53, 57, 60], [50, 53, 57], [52, 56, 59]], [45, 41, 38, 40]),
}
MELODIA = [  # (takt w pętli, ósemka, nuta)
    (0, 0, 76), (0, 3, 79), (0, 6, 76), (1, 0, 74), (1, 4, 71),
    (2, 0, 72), (2, 3, 76), (2, 6, 72), (3, 0, 69), (3, 4, 72),
]
MELODIA_NAPIECIE = [(0, 0, 76), (0, 4, 72), (1, 0, 72), (1, 4, 69), (2, 0, 67), (2, 4, 72), (3, 0, 71), (3, 4, 74)]


def plan_muzyki():
    g = granice_scen()
    t_straty = (start_zdania("szanse") + next(z["koniec"] for z in OS_CZASU["zdania"] if z["id"] == "kalosz")) / 2
    t_boisko = (start_zdania("boisko") + next(z["koniec"] for z in OS_CZASU["zdania"] if z["id"] == "zaufanie")) / 2
    return [  # (od, nastrój, perkusja, melodia, klaskanie)
        (0.0, "wesolo", True, True, False),
        (g["demokracja"], "napiecie", True, True, False),
        (t_straty, "powaznie", "lekka", False, False),
        (t_boisko, "cisza", False, False, False),
        (g["zapobieganie"], "wesolo", True, True, True),
    ]


def muzyka(rng):
    out = np.zeros(int(DLUGOSC * SR) + SR * 4, dtype=np.float32)
    bpm = 104
    beat = 60 / bpm
    takt_dl = 4 * beat
    plan = plan_muzyki()
    t_konca = DLUGOSC - 2.6
    wzor = [0, 1, 2, 1, 2, 1, 0, 2]  # arpeggio na ósemkach
    licznik = {}  # ile taktów danego nastroju już było (żeby progresja zaczynała się od początku)
    poprzedni = None
    for takt in range(int(DLUGOSC / takt_dl) + 1):
        t0 = takt * takt_dl
        if t0 >= t_konca - 0.2:
            break
        # nastrój taktu wg jego pierwszej ćwiartki (przejście najwyżej o ćwierć taktu po granicy)
        od, nastroj, perk, mel, klask = [p for p in plan if p[0] <= t0 + takt_dl * 0.25][-1]
        if nastroj != poprzedni:
            licznik[nastroj] = 0
            poprzedni = nastroj
        k = licznik[nastroj]
        licznik[nastroj] += 1
        if nastroj == "cisza":
            if k == 0:  # jeden długi, ciemny akord na całe puste boisko
                nast = [p for p in plan if p[0] > od]
                d = (nast[0][0] if nast else DLUGOSC) - t0 + 0.6
                wstaw(out, plama([45, 52, 57, 60], d, 0.22), t0)
            continue
        akordy, basy = PROGRESJE[nastroj]
        a = k % 4
        for i, w in enumerate(wzor):
            wstaw(out, nuta(hz(akordy[a][w] + 12), 0.5, 0.15, "pluck"), t0 + i * beat / 2)
        wstaw(out, nuta(hz(basy[a]), 1.3, 0.55, "bas"), t0)
        wstaw(out, nuta(hz(basy[a]), 1.0, 0.4, "bas"), t0 + 2 * beat)
        if nastroj == "powaznie":
            wstaw(out, plama([m - 12 for m in akordy[a]], takt_dl + 0.4, 0.16), t0)
        if mel and (nastroj != "wesolo" or k >= 2 or takt >= 4):
            for (tk, osemka, m) in (MELODIA if nastroj == "wesolo" else MELODIA_NAPIECIE):
                if tk == a:
                    wstaw(out, nuta(hz(m), 0.6, 0.2, "marimba"), t0 + osemka * beat / 2)
        for b in range(4):
            if perk and b in (0, 2):
                tt = np.arange(int(0.18 * SR)) / SR
                stopa = np.sin(2 * np.pi * (50 + 90 * np.exp(-tt * 40)) * tt) * np.exp(-tt * 22)
                wstaw(out, (stopa * (0.5 if perk is True else 0.35)).astype(np.float32), t0 + b * beat)
            if perk is True:
                n = int(0.06 * SR)
                sz = szum(n, rng) * np.exp(-np.arange(n) / SR * 70)
                sz = sz - dolnoprzepust(sz, 0.25)  # górnoprzepust = sygnał − dolny
                wstaw(out, (sz * 0.12).astype(np.float32), t0 + b * beat + beat / 2)
            if klask and b in (1, 3):
                wstaw(out, (klasniecie(rng) * 0.16).astype(np.float32), t0 + b * beat)
    # akord na koniec
    out[int(t_konca * SR):] *= np.linspace(1, 0, len(out) - int(t_konca * SR)) ** 4
    for m in [48, 60, 64, 67, 72, 76]:
        wstaw(out, nuta(hz(m), 2.6, 0.2, "marimba" if m > 50 else "bas"), t_konca)
    wstaw(out, nuta(hz(84), 2.4, 0.08, "dzwonek"), t_konca + 0.05)
    return out[: int(DLUGOSC * SR)]


# ---------- efekty ----------

def klasniecie(rng):
    n = int(0.09 * SR)
    t = np.arange(n) / SR
    s = szum(n, rng)
    s = s - dolnoprzepust(s, 0.12)
    env = np.exp(-t * 55) + 0.6 * np.exp(-np.maximum(0, t - 0.011) * 60) * (t > 0.011)
    return s * env


def efekt(rodzaj, rng):
    if rodzaj == "swist":  # gwizdek sędziego
        t = np.arange(int(0.55 * SR)) / SR
        f = 2900 + 180 * np.sign(np.sin(2 * np.pi * 26 * t))
        faza = 2 * np.pi * np.cumsum(f) / SR
        env = np.minimum(1, t / 0.02) * np.minimum(1, (0.55 - t) / 0.08)
        return (np.sin(faza) * 0.25 + szum(len(t), rng) * 0.03) * env
    if rodzaj == "whoosh":
        n = int(0.55 * SR)
        t = np.arange(n) / SR
        env = np.sin(np.pi * t / 0.55) ** 2
        alfa = 0.02 + 0.25 * np.sin(np.pi * t / 0.55)
        return dolnoprzepust(szum(n, rng), alfa) * env * 1.4
    if rodzaj == "pop":
        t = np.arange(int(0.12 * SR)) / SR
        f = 900 * np.exp(-t * 12) + 380
        return np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t * 30) * 0.45
    if rodzaj == "ding":
        a = nuta(hz(84), 0.8, 0.3, "marimba")
        b = np.concatenate([np.zeros(int(0.09 * SR), dtype=np.float32), nuta(hz(91), 0.71, 0.3, "marimba")])
        n = min(len(a), len(b))
        return a[:n] + b[:n]
    if rodzaj == "bzz":  # źle!
        t = np.arange(int(0.35 * SR)) / SR
        s = np.sign(np.sin(2 * np.pi * 140 * t)) * 0.12
        return dolnoprzepust(s.astype(np.float32), 0.3) * np.minimum(1, (0.35 - t) / 0.05)
    if rodzaj == "plask":  # arbuz
        n = int(0.35 * SR)
        t = np.arange(n) / SR
        s = dolnoprzepust(szum(n, rng), 0.35) * np.exp(-t * 14) * 1.2
        s += np.sin(2 * np.pi * (70 + 120 * np.exp(-t * 30)) * t) * np.exp(-t * 18) * 0.7
        return s
    if rodzaj == "kop":
        t = np.arange(int(0.12 * SR)) / SR
        return np.sin(2 * np.pi * (90 + 200 * np.exp(-t * 50)) * t) * np.exp(-t * 35) * 0.6
    if rodzaj == "pieczatka":
        n = int(0.5 * SR)
        t = np.arange(n) / SR
        s = np.sin(2 * np.pi * (48 + 60 * np.exp(-t * 25)) * t) * np.exp(-t * 9) * 0.9
        s += dolnoprzepust(szum(n, rng), 0.5) * np.exp(-t * 45) * 0.6
        return s
    if rodzaj == "dym":
        n = int(0.7 * SR)
        t = np.arange(n) / SR
        return dolnoprzepust(szum(n, rng), 0.08) * np.exp(-t * 5) * np.minimum(1, t / 0.05) * 0.9
    if rodzaj == "hau":
        t = np.arange(int(0.22 * SR)) / SR
        f = 420 * np.exp(-t * 4) + 150
        s = sum(np.sin(2 * np.pi * np.cumsum(f * k) / SR) / k for k in range(1, 5))
        return s * np.exp(-t * 9) * np.minimum(1, t / 0.01) * 0.3
    if rodzaj == "tlum":  # „oooo!” – zawód kibiców
        n = int(1.0 * SR)
        t = np.arange(n) / SR
        s = sum(np.sin(2 * np.pi * (f0 - 40 * t) * t + rng.uniform(0, 6)) for f0 in (180, 220, 260, 300, 340))
        return dolnoprzepust((s * 0.05 + szum(n, rng) * 0.05).astype(np.float32), 0.1) * np.sin(np.pi * t) * 2.0
    if rodzaj == "monety":  # brzęk kilku monet
        out = np.zeros(int(1.1 * SR), dtype=np.float32)
        for i in range(6):
            t = np.arange(int(0.4 * SR)) / SR
            f = rng.uniform(2600, 4200)
            s = (np.sin(2 * np.pi * f * t) + 0.6 * np.sin(2 * np.pi * f * 1.48 * t) + 0.4 * np.sin(2 * np.pi * f * 2.31 * t))
            s = s * np.exp(-t * rng.uniform(14, 22)) * 0.1
            wstaw(out, s.astype(np.float32), i * 0.13 + rng.uniform(0, 0.05))
        return out
    if rodzaj == "wiatr":  # pusty stadion
        n = int(3.6 * SR)
        t = np.arange(n) / SR
        alfa = 0.015 + 0.03 * (0.5 + 0.5 * np.sin(2 * np.pi * 0.45 * t + 1.0))
        s = dolnoprzepust(szum(n, rng), alfa)
        s = dolnoprzepust(s, 0.2)
        env = np.minimum(1, t / 0.8) * np.minimum(1, (3.6 - t) / 1.0)
        return s * env * 4.5
    if rodzaj == "migawka":  # aparat fotograficzny
        out = np.zeros(int(0.25 * SR), dtype=np.float32)
        for tt, g in ((0.0, 0.5), (0.07, 0.4)):
            n = int(0.03 * SR)
            k = szum(n, rng)
            k = (k - dolnoprzepust(k, 0.3)) * np.exp(-np.arange(n) / SR * 160)
            wstaw(out, k * g, tt)
        return out
    if rodzaj == "brawa":  # oklaski całej klasy
        out = np.zeros(int(2.6 * SR), dtype=np.float32)
        for _ in range(140):
            tt = rng.uniform(0, 2.2) ** 1.25
            wstaw(out, klasniecie(rng) * rng.uniform(0.15, 0.35), tt)
        t = np.arange(len(out)) / SR
        return out * np.minimum(1, t / 0.08) * np.minimum(1, (2.6 - t) / 0.9)
    raise ValueError(rodzaj)


def miks():
    rng = np.random.default_rng(7)
    g = czytaj_wav(os.path.join(BUILD, "glos.wav"))
    n = int(DLUGOSC * SR)
    g = np.pad(g, (0, max(0, n - len(g))))[:n]

    m = muzyka(rng)
    # przyciszanie muzyki, gdy mówi lektor
    obw = np.abs(g)
    okno = int(0.25 * SR)
    obw = np.convolve(obw, np.ones(okno) / okno, mode="same")
    duck = 1 - 0.6 * np.clip(obw / 0.04, 0, 1)
    m = m * duck * 0.3

    fx = np.zeros(n, dtype=np.float32)
    efekty = json.load(open(os.path.join(BUILD, "efekty.json"), encoding="utf-8"))
    for e in efekty:
        wstaw(fx, efekt(e["rodzaj"], rng).astype(np.float32) * e.get("glosnosc", 1.0), e["t"])

    miks = g * 1.0 + m + fx * 0.5
    k = int(0.6 * SR)
    miks[-k:] *= np.linspace(1, 0, k)
    miks *= 0.95 / np.abs(miks).max()
    zapisz_wav(os.path.join(BUILD, "audio_surowe.wav"), miks)
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", os.path.join(BUILD, "audio_surowe.wav"),
                    "-af", "loudnorm=I=-16:TP=-1.5:LRA=11", "-ar", str(SR), "-ac", "2",
                    os.path.join(BUILD, "audio.wav")], check=True)
    print(f"audio gotowe, efektów: {len(efekty)}")


if __name__ == "__main__":
    miks()
