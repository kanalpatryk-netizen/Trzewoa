#!/usr/bin/env python3
"""Dźwięk do filmiku o nepotyzmie.

  python3 dzwiek.py glos  -> build/glos.wav + build/os_czasu.json (lektor i czasy zdań)
  python3 dzwiek.py miks  -> build/audio.wav (lektor + muzyka + efekty z build/efekty.json)

Lektor: RHVoice (głos „magda”), bez internetu. Muzyka i efekty są syntezowane tutaj.
"""
import json
import os
import subprocess
import sys
import wave

import numpy as np

SR = 44100
DLUGOSC = 50.0          # cały film w sekundach
GLOS = "magda"
TEMPO_MOWY = "110"      # procent szybkości RHVoice
START = 0.6             # cisza przed pierwszym zdaniem
PRZERWA_W_SCENIE = 0.22
PRZERWA_MIEDZY_SCENAMI = 0.5

TU = os.path.dirname(os.path.abspath(__file__))
BUILD = os.path.join(TU, "build")


def czytaj_wav(sciezka):
    with wave.open(sciezka) as w:
        a = np.frombuffer(w.readframes(w.getnframes()), dtype=np.int16).astype(np.float32) / 32768
        if w.getnchannels() == 2:
            a = a.reshape(-1, 2).mean(axis=1)
        return a, w.getframerate()


def zapisz_wav(sciezka, a, kanaly=1):
    a = np.clip(a, -1, 1)
    with wave.open(sciezka, "wb") as w:
        w.setnchannels(kanaly)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((a * 32767).astype(np.int16).tobytes())


def linie():
    wynik = []
    for l in open(os.path.join(TU, "linie.txt"), encoding="utf-8"):
        l = l.strip()
        if l and not l.startswith("#"):
            scena, tekst = l.split("|", 1)
            wynik.append((scena, tekst))
    return wynik


def glos():
    os.makedirs(BUILD, exist_ok=True)
    zdania = []
    for i, (scena, tekst) in enumerate(linie()):
        surowy = os.path.join(BUILD, f"zdanie_{i}_24k.wav")
        gotowy = os.path.join(BUILD, f"zdanie_{i}.wav")
        subprocess.run(["RHVoice-test", "-p", GLOS, "-r", TEMPO_MOWY, "-o", surowy],
                       input=tekst.encode("utf-8"), check=True, capture_output=True)
        subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", surowy, "-ar", str(SR), "-ac", "1", gotowy], check=True)
        a, _ = czytaj_wav(gotowy)
        glosne = np.where(np.abs(a) > 0.01)[0]
        a = a[max(0, glosne[0] - int(0.02 * SR)): glosne[-1] + int(0.06 * SR)]
        n = int(0.015 * SR)
        a[:n] *= np.linspace(0, 1, n)
        a[-n:] *= np.linspace(1, 0, n)
        zdania.append({"scena": scena, "tekst": tekst, "audio": a})

    t = START
    os_czasu = []
    for i, z in enumerate(zdania):
        if i > 0:
            t += PRZERWA_W_SCENIE if z["scena"] == zdania[i - 1]["scena"] else PRZERWA_MIEDZY_SCENAMI
        d = len(z["audio"]) / SR
        os_czasu.append({"scena": z["scena"], "tekst": z["tekst"], "start": round(t, 3), "koniec": round(t + d, 3)})
        z["t"] = t
        t += d
    if t > DLUGOSC - 1.5:
        sys.exit(f"Za długo: mowa kończy się w {t:.2f} s, a film ma {DLUGOSC} s")

    sciezka = np.zeros(int(DLUGOSC * SR), dtype=np.float32)
    for z in zdania:
        s = int(z["t"] * SR)
        sciezka[s:s + len(z["audio"])] += z["audio"]
    sciezka *= 0.9 / np.abs(sciezka).max()
    zapisz_wav(os.path.join(BUILD, "glos.wav"), sciezka)
    with open(os.path.join(BUILD, "os_czasu.json"), "w", encoding="utf-8") as f:
        json.dump({"dlugosc": DLUGOSC, "zdania": os_czasu}, f, ensure_ascii=False, indent=1)
    for z in os_czasu:
        print(f"{z['start']:6.2f}–{z['koniec']:6.2f}  [{z['scena']}] {z['tekst']}")
    print(f"mowa kończy się w {t:.2f} s z {DLUGOSC} s")


# ---------- muzyka ----------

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
    else:
        s = np.sin(2 * np.pi * f * t)
        env = np.exp(-t * 4)
    atak = np.minimum(1, t / 0.006)
    return (s * env * atak * glosnosc).astype(np.float32)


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
    if s >= len(cel):
        return
    e = min(len(cel), s + len(dzwiek))
    cel[s:e] += dzwiek[: e - s]


def muzyka(rng):
    out = np.zeros(int(DLUGOSC * SR) + SR * 3, dtype=np.float32)
    bpm = 104
    beat = 60 / bpm
    # C – G – Am – F (wesoło, jak w krótkich filmach szkolnych)
    akordy = [[60, 64, 67], [55, 59, 62], [57, 60, 64], [53, 57, 60]]
    basy = [36, 43, 45, 41]
    wzor = [0, 1, 2, 1, 2, 1, 0, 2]           # arpeggio na ósemkach
    melodia = [  # (takt w pętli, ósemka, nuta) – prosta zaczepna fraza
        (0, 0, 76), (0, 3, 79), (0, 6, 76), (1, 0, 74), (1, 4, 71),
        (2, 0, 72), (2, 3, 76), (2, 6, 72), (3, 0, 69), (3, 4, 72),
    ]
    takty = int(DLUGOSC / (4 * beat)) + 1
    for takt in range(takty):
        t0 = takt * 4 * beat
        a = takt % 4
        for i, w in enumerate(wzor):
            wstaw(out, nuta(hz(akordy[a][w] + 12), 0.5, 0.16, "pluck"), t0 + i * beat / 2)
        wstaw(out, nuta(hz(basy[a]), 1.3, 0.55, "bas"), t0)
        wstaw(out, nuta(hz(basy[a]), 1.0, 0.4, "bas"), t0 + 2 * beat)
        if takt >= 4:  # melodia wchodzi po pierwszej rundzie
            for (tk, osemka, m) in melodia:
                if tk == a:
                    wstaw(out, nuta(hz(m), 0.6, 0.22, "marimba"), t0 + osemka * beat / 2)
        # perkusja: miękka stopa na 1 i 3, szuranie na „i”
        for b in range(4):
            if b in (0, 2):
                tt = np.arange(int(0.18 * SR)) / SR
                stopa = np.sin(2 * np.pi * (50 + 90 * np.exp(-tt * 40)) * tt) * np.exp(-tt * 22)
                wstaw(out, (stopa * 0.5).astype(np.float32), t0 + b * beat)
            n = int(0.06 * SR)
            sz = szum(n, rng) * np.exp(-np.arange(n) / SR * 70)
            sz = sz - dolnoprzepust(sz, 0.25)   # górnoprzepust = sz - dolny
            wstaw(out, (sz * 0.12).astype(np.float32), t0 + b * beat + beat / 2)
    # akord na koniec
    t_konca = DLUGOSC - 2.2
    out[int(t_konca * SR):] *= 0
    for m in [48, 60, 64, 67, 72]:
        wstaw(out, nuta(hz(m), 2.4, 0.22, "marimba" if m > 50 else "bas"), t_konca)
    return out[: int(DLUGOSC * SR)]


# ---------- efekty ----------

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
    raise ValueError(rodzaj)


def miks():
    rng = np.random.default_rng(7)
    g, _ = czytaj_wav(os.path.join(BUILD, "glos.wav"))
    n = int(DLUGOSC * SR)
    g = np.pad(g, (0, max(0, n - len(g))))[:n]

    m = muzyka(rng)
    # przyciszanie muzyki, gdy mówi lektor
    obw = np.abs(g)
    okno = int(0.25 * SR)
    obw = np.convolve(obw, np.ones(okno) / okno, mode="same")
    duck = 1 - 0.55 * np.clip(obw / 0.04, 0, 1)
    m = m * duck * 0.33

    fx = np.zeros(n, dtype=np.float32)
    efekty = json.load(open(os.path.join(BUILD, "efekty.json"), encoding="utf-8"))
    for e in efekty:
        wstaw(fx, efekt(e["rodzaj"], rng).astype(np.float32) * e.get("glosnosc", 1.0), e["t"])

    miks = g * 1.0 + m + fx * 0.55
    # wyciszenie na samym końcu
    k = int(0.6 * SR)
    miks[-k:] *= np.linspace(1, 0, k)
    miks *= 0.95 / np.abs(miks).max()
    zapisz_wav(os.path.join(BUILD, "audio_surowe.wav"), miks)
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", os.path.join(BUILD, "audio_surowe.wav"),
                    "-af", "loudnorm=I=-16:TP=-1.5:LRA=11", "-ar", str(SR), "-ac", "2",
                    os.path.join(BUILD, "audio.wav")], check=True)
    print(f"audio gotowe, efektów: {len(efekty)}")


if __name__ == "__main__":
    {"glos": glos, "miks": miks}[sys.argv[1]]()
