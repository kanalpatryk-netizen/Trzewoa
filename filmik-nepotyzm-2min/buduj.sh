#!/usr/bin/env bash
# Buduje nepotyzm-2min.mp4 z nagranych zdań lektora (lektor/zdania/*.flac):
# oś czasu i ścieżka lektora -> obraz -> muzyka i efekty -> film.
# Wymaga: ffmpeg, python3 + numpy, node + playwright. Modele mowy potrzebne są tylko do `python glos.py nagraj`.
set -euo pipefail
cd "$(dirname "$0")"
python3 glos.py skladaj
node renderuj.mjs
python3 dzwiek.py
ffmpeg -y -v error -i build/obraz.mp4 -i build/audio.wav -map 0:v -map 1:a -c:v copy -c:a aac -b:a 192k \
  -movflags +faststart -shortest nepotyzm-2min.mp4
echo "gotowe: nepotyzm-2min.mp4"
