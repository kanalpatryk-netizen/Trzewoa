# Trailer gry (ok. 57 s)

1. Ujęcia z gry (klatki JPEG 1920×1080, 30 kl/s) liczy test `FilmTrailera` — ok. 10 min na 4 rdzeniach, sceny
   można liczyć osobno w kilku procesach (`TRZEWIA_SCENY=A`, `B`, `C` — razem z walką D — i `E`):

   ```
   TRZEWIA_TRAILER=/tmp/ujecia dotnet test testy/Trzewia.Testy -c Release --filter FilmTrailera
   ```

2. Montaż, napisy, błyski, pasy kinowe i dźwięk (dźwięki gry + syntezowane uderzenia, bębny, warkot):

   ```
   python3 narzedzia/trailer/montaz.py /tmp/ujecia trzewia-trailer.mp4
   python3 narzedzia/trailer/montaz.py /tmp/ujecia x.mp4 --podglad 4.5,30   # tylko klatki-podglądy
   ```

   Potrzebne: ffmpeg, Python 3 z numpy, scipy i Pillow. Plan (kolejność ujęć, napisy, dźwięki) jest w `PLAN`
   na górze `montaz.py`.
