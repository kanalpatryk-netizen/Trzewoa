#!/usr/bin/env bash
# Buduje nepotyzm.mp4 od zera: lektor -> obraz -> muzyka i efekty -> film.
# Wymaga: ffmpeg, python3 + numpy, RHVoice z głosem polskim (apt install rhvoice rhvoice-polish), node + playwright.
set -euo pipefail
cd "$(dirname "$0")"
python3 dzwiek.py glos
node renderuj.mjs
python3 dzwiek.py miks
ffmpeg -y -v error -i build/obraz.mp4 -i build/audio.wav -map 0:v -map 1:a -c:v copy -c:a aac -b:a 192k \
  -movflags +faststart -shortest nepotyzm.mp4
echo "gotowe: nepotyzm.mp4"
