#!/usr/bin/env python3
"""Lektor do filmiku o nepotyzmie (wersja 2-minutowa).

  python glos.py nagraj [id ...]  -> lektor/zdania/NN_id.flac + lektor/raport.json
                                     (VoxCPM2 + kontrola Whisperem; bez id = wszystkie zdania)
  python glos.py skladaj          -> lektor/os_czasu.json + build/glos.wav (bez modeli, tylko ffmpeg + numpy)

Głos: VoxCPM2 (Apache-2.0). Głos zaprojektowano opisem tekstowym (bez klonowania prawdziwej osoby),
a jego próbka lektor/wzor_glosu.wav służy jako wzór, żeby każde zdanie brzmiało tym samym głosem.
Każde zdanie sprawdza Whisper large-v3-turbo; przy błędach wymowy zdanie jest nagrywane ponownie.
Modele trzeba mieć w HF_HOME (openbmb/VoxCPM2, mobiuslabsgmbh/faster-whisper-large-v3-turbo).
"""
import difflib
import json
import os
import re
import subprocess
import sys
import time

import numpy as np

TU = os.path.dirname(os.path.abspath(__file__))
LEKTOR = os.path.join(TU, "lektor")
ZDANIA = os.path.join(LEKTOR, "zdania")
BUILD = os.path.join(TU, "build")
SR = 48000

DLUGOSC = 120.0          # cały film (s)
START = 0.5              # cisza przed pierwszym zdaniem
PRZERWA_W_SCENIE = 0.25
PRZERWA_MIEDZY_SCENAMI = 0.55
MIN_KONIEC = 2.0         # ile co najmniej trwa plansza końcowa po ostatnim zdaniu

PROBY = 4                # ile razy najwyżej nagrywać jedno zdanie
CER_OK = float(os.environ.get("CER_OK", 0.02))
# Dopuszczalne tempo mowy (znaki/s) i przesunięcie ziaren – do ponownego nagrania wybranych zdań, np.
#   TEMPO_MAX=20.5 ZIARNO_OD=10 python glos.py nagraj swoja
TEMPO_MIN = float(os.environ.get("TEMPO_MIN", 12.5))
TEMPO_MAX = float(os.environ.get("TEMPO_MAX", 23.0))
ZIARNO_OD = int(os.environ.get("ZIARNO_OD", 0))


def linie():
    wynik = []
    for l in open(os.path.join(TU, "linie.txt"), encoding="utf-8"):
        l = l.strip()
        if l and not l.startswith("#"):
            scena, ident, tekst = l.split("|", 2)
            wynik.append({"scena": scena, "id": ident, "tekst": tekst})
    return wynik


def plik_zdania(i, z):
    return os.path.join(ZDANIA, f"{i:02d}_{z['id']}.flac")


def norm(s):
    s = re.sub(r"[^\w\s]", " ", s.lower())
    return re.sub(r"\s+", " ", s).strip()


def lev(a, b):
    prev = list(range(len(b) + 1))
    for i, ca in enumerate(a, 1):
        cur = [i]
        for j, cb in enumerate(b, 1):
            cur.append(min(prev[j] + 1, cur[j - 1] + 1, prev[j - 1] + (ca != cb)))
        prev = cur
    return prev[-1]


def blad(ref_tekst, hyp_tekst):
    """Odsetek błędnych liter, liczony słowo po słowie; liczba zapisana cyframi pasuje do każdego słowa."""
    ref, hyp = norm(ref_tekst).split(), norm(hyp_tekst).split()
    INF = float("inf")
    d = [[INF] * (len(hyp) + 1) for _ in range(len(ref) + 1)]
    d[0][0] = 0
    for i in range(len(ref) + 1):
        for j in range(len(hyp) + 1):
            if i and d[i - 1][j] + len(ref[i - 1]) < d[i][j]:
                d[i][j] = d[i - 1][j] + len(ref[i - 1])
            if j and d[i][j - 1] + len(hyp[j - 1]) < d[i][j]:
                d[i][j] = d[i][j - 1] + len(hyp[j - 1])
            if i and j:
                r, h = ref[i - 1], hyp[j - 1]
                k = 0 if (r == h or h.isdigit()) else lev(r, h)
                d[i][j] = min(d[i][j], d[i - 1][j - 1] + k)
    return d[-1][-1] / max(1, sum(len(w) for w in ref))


def dekoduj(sciezka, sr):
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", sciezka, "-ac", "1", "-ar", str(sr), "-f", "f32le", "-"],
                         check=True, capture_output=True).stdout
    return np.frombuffer(raw, dtype=np.float32).copy()


def zapisz_flac(sciezka, a):
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-f", "f32le", "-ar", str(SR), "-ac", "1", "-i", "-",
                    "-c:a", "flac", "-sample_fmt", "s16", sciezka], input=a.astype(np.float32).tobytes(), check=True)


def przytnij(a):
    """Obcina ciszę z początku i końca, zostawia krótki oddech, wyrównuje głośność."""
    okno = int(0.01 * SR)
    n = len(a) // okno
    rms = np.sqrt((a[: n * okno].reshape(n, okno) ** 2).mean(axis=1))
    prog = max(rms.max() * 10 ** (-38 / 20), 1e-4)
    glosne = np.where(rms > prog)[0]
    s = max(0, glosne[0] * okno - int(0.03 * SR))
    e = min(len(a), (glosne[-1] + 1) * okno + int(0.09 * SR))
    a = a[s:e].copy()
    f = int(0.012 * SR)
    a[:f] *= np.linspace(0, 1, f)
    a[-f:] *= np.linspace(1, 0, f)
    aktywne = rms[rms > prog]
    poziom = np.sqrt((aktywne ** 2).mean())
    return a * (0.1 / poziom), s / SR


def dopasuj_slowa(tekst, rozpoznane):
    """Czasy słów skryptu na podstawie słów rozpoznanych przez Whisper (z dopasowaniem sekwencji)."""
    slowa = re.findall(r"\w+", tekst)
    ref = [norm(w) for w in slowa]
    hyp = [norm(w["w"]) for w in rozpoznane]
    czasy = [None] * len(slowa)
    sm = difflib.SequenceMatcher(a=ref, b=hyp, autojunk=False)
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == "equal" or (tag == "replace" and i2 - i1 == j2 - j1):
            for k in range(i2 - i1):
                czasy[i1 + k] = (rozpoznane[j1 + k]["t0"], rozpoznane[j1 + k]["t1"])
        elif tag == "replace" and j2 > j1:
            t0, t1 = rozpoznane[j1]["t0"], rozpoznane[j2 - 1]["t1"]
            dl = sum(len(slowa[k]) for k in range(i1, i2))
            acc = t0
            for k in range(i1, i2):
                d = (t1 - t0) * len(slowa[k]) / dl
                czasy[k] = (acc, acc + d)
                acc += d
    # luki: interpolacja między sąsiadami
    for k in range(len(slowa)):
        if czasy[k] is None:
            lewy = next((czasy[j][1] for j in range(k - 1, -1, -1) if czasy[j]), 0.0)
            prawy = next((czasy[j][0] for j in range(k + 1, len(slowa)) if czasy[j]), lewy + 0.3)
            czasy[k] = (lewy, max(lewy + 0.05, prawy))
    return [{"w": w, "t0": round(c[0], 3), "t1": round(c[1], 3)} for w, c in zip(slowa, czasy)]


def nagraj(wybrane):
    os.environ.setdefault("HF_HUB_OFFLINE", "1")
    import torch
    torch.set_num_threads(os.cpu_count() or 4)
    import librosa
    from faster_whisper import WhisperModel
    from voxcpm import VoxCPM

    os.makedirs(ZDANIA, exist_ok=True)
    wzor = os.path.join(LEKTOR, "wzor_glosu.wav")
    wzor_tekst = open(os.path.join(LEKTOR, "wzor_glosu.txt"), encoding="utf-8").read().strip()
    model = VoxCPM.from_pretrained("openbmb/VoxCPM2", load_denoiser=False)
    assert model.tts_model.sample_rate == SR, model.tts_model.sample_rate
    asr = WhisperModel("large-v3-turbo", device="cpu", compute_type="int8", cpu_threads=os.cpu_count() or 4)

    def rozpoznaj(a):
        a16 = librosa.resample(a, orig_sr=SR, target_sr=16000)
        segs, _ = asr.transcribe(a16, language="pl", beam_size=5, word_timestamps=True)
        segs = list(segs)
        slowa = [{"w": w.word.strip(), "t0": float(w.start), "t1": float(w.end), "p": float(w.probability)}
                 for s in segs for w in s.words]
        lp = sum(s.avg_logprob for s in segs) / max(1, len(segs))
        return " ".join(s.text for s in segs).strip(), slowa, lp

    raport_plik = os.path.join(LEKTOR, "raport.json")
    raport = json.load(open(raport_plik, encoding="utf-8")) if os.path.exists(raport_plik) else {}
    for i, z in enumerate(linie()):
        if wybrane and z["id"] not in wybrane:
            continue
        najlepsza = None
        for proba in range(PROBY):
            ziarno = 1000 * (i + 1) + ZIARNO_OD + proba
            torch.manual_seed(ziarno)
            np.random.seed(ziarno)
            t0 = time.time()
            a = np.asarray(model.generate(text=z["tekst"], prompt_wav_path=wzor, prompt_text=wzor_tekst,
                                          reference_wav_path=wzor, cfg_value=2.0, inference_timesteps=10),
                           dtype=np.float32)
            a, _ = przytnij(a)
            tekst_asr, slowa, lp = rozpoznaj(a)
            cer = blad(z["tekst"], tekst_asr)
            dl = len(a) / SR
            tempo = len(z["tekst"]) / dl
            # kara za podejrzane tempo (zjedzone słowa albo długie pauzy)
            kara = cer + (0.05 if not TEMPO_MIN <= tempo <= TEMPO_MAX else 0)
            print(f"[{i:02d} {z['id']}] próba {proba}: CER {cer*100:4.1f}%  tempo {tempo:4.1f} zn/s  "
                  f"dł {dl:4.1f}s  ({time.time()-t0:4.1f}s)  {tekst_asr}", flush=True)
            if najlepsza is None or kara < najlepsza["kara"]:
                najlepsza = {"kara": kara, "cer": cer, "a": a, "asr": tekst_asr, "slowa": slowa, "lp": lp,
                             "ziarno": ziarno, "tempo": tempo}
            if kara <= CER_OK:
                break
        zapisz_flac(plik_zdania(i, z), najlepsza["a"])
        raport[z["id"]] = {
            "tekst": z["tekst"], "asr": najlepsza["asr"], "cer": round(najlepsza["cer"], 4),
            "logprob": round(najlepsza["lp"], 3), "ziarno": najlepsza["ziarno"],
            "tempo": round(najlepsza["tempo"], 2), "dlugosc": round(len(najlepsza["a"]) / SR, 3),
            "slowa": dopasuj_slowa(z["tekst"], najlepsza["slowa"]),
        }
        json.dump(raport, open(raport_plik, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print("nagrane")


def skladaj():
    os.makedirs(BUILD, exist_ok=True)
    raport = json.load(open(os.path.join(LEKTOR, "raport.json"), encoding="utf-8"))
    zd = linie()
    audio = [dekoduj(plik_zdania(i, z), SR) for i, z in enumerate(zd)]
    mowa = sum(len(a) for a in audio) / SR
    przerwy = sum(PRZERWA_W_SCENIE if zd[i]["scena"] == zd[i - 1]["scena"] else PRZERWA_MIEDZY_SCENAMI
                  for i in range(1, len(zd)))
    wolne = DLUGOSC - START - przerwy - MIN_KONIEC
    tempo = 1.0
    if mowa > wolne:  # lekkie przyspieszenie bez zmiany wysokości głosu
        # atempo (WSOLA) zamiast rubberband: przy mowie brzmi czyściej (Distill-MOS 4,3–4,6 zamiast 3,9)
        tempo = mowa / wolne
        if tempo > 1.08:
            sys.exit(f"Za dużo tekstu: mowa {mowa:.1f} s, a mieści się {wolne:.1f} s (trzeba by przyspieszyć o {tempo:.3f})")
        audio = []
        for i, z in enumerate(zd):
            raw = subprocess.run(["ffmpeg", "-v", "error", "-i", plik_zdania(i, z), "-af", f"atempo={tempo:.5f}",
                                  "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"], check=True, capture_output=True).stdout
            audio.append(np.frombuffer(raw, dtype=np.float32).copy())
    t = START
    os_czasu = []
    for i, (z, a) in enumerate(zip(zd, audio)):
        if i > 0:
            t += PRZERWA_W_SCENIE if z["scena"] == zd[i - 1]["scena"] else PRZERWA_MIEDZY_SCENAMI
        d = len(a) / SR
        slowa = [{"w": s["w"], "t0": round(t + s["t0"] / tempo, 3), "t1": round(t + s["t1"] / tempo, 3)}
                 for s in raport[z["id"]]["slowa"]]
        os_czasu.append({"scena": z["scena"], "id": z["id"], "tekst": z["tekst"],
                         "start": round(t, 3), "koniec": round(t + d, 3), "slowa": slowa})
        z["t"] = t
        t += d
    sciezka = np.zeros(int(DLUGOSC * SR), dtype=np.float32)
    for z, a in zip(zd, audio):
        s = int(z["t"] * SR)
        sciezka[s:s + len(a)] += a[: len(sciezka) - s]
    sciezka *= 0.89 / np.abs(sciezka).max()
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-f", "f32le", "-ar", str(SR), "-ac", "1", "-i", "-",
                    os.path.join(BUILD, "glos.wav")], input=sciezka.tobytes(), check=True)
    dane = {"dlugosc": DLUGOSC, "tempo": round(tempo, 4), "zdania": os_czasu}
    json.dump(dane, open(os.path.join(LEKTOR, "os_czasu.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    for z in os_czasu:
        print(f"{z['start']:7.2f}–{z['koniec']:7.2f}  [{z['scena']}/{z['id']}] {z['tekst']}")
    print(f"mowa {mowa:.1f} s, tempo x{tempo:.3f}, ostatnie zdanie kończy się w {t:.2f} s z {DLUGOSC} s")


if __name__ == "__main__":
    if sys.argv[1] == "nagraj":
        nagraj(set(sys.argv[2:]))
    else:
        skladaj()
