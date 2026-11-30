#!/usr/bin/env bash
# Buduje Dante's Inferno w C# do wysyłki: folder jak w grach ze Steama (Trzewia.exe, biblioteki, dane/) i zip.
#   ./buduj.sh                 → publikacja/win-x64/Trzewia-Dantes-Inferno/ i publikacja/Trzewia-Dantes-Inferno-win-x64.zip
#   ./buduj.sh linux-x64       → to samo na Linuksa: publikacja/Trzewia-Dantes-Inferno-linux-x64.tar.gz (tar zachowuje
#                                prawo uruchamiania pliku Trzewia — zip na Linuksie je gubi)
#   ./buduj.sh win-x64 jeden-plik → jeden plik Trzewia.exe (na testy; dane w środku)
# Paczka ma inną nazwę niż Alpha 1 w C# (trzewia-cs/: Trzewia-win-x64.zip), żeby obu gier nie rozpakować do jednego folderu.
# Potrzebny .NET 10 SDK; biblioteki (SkiaSharp, SDL3, ANGLE) i pakiety .NET dla Windows przychodzą z NuGet.
set -euo pipefail
cd "$(dirname "$0")"
RID="${1:-win-x64}"
TRYB="${2:-folder}"
NAZWA="Trzewia-Dantes-Inferno"
CEL="publikacja/$RID"
rm -rf "$CEL"
# ten sam znacznik we wszystkich bibliotekach paczki (Program sprawdza, czy pliki gry są z jednej paczki)
ZNACZNIK="$(date -u +%Y%m%d%H%M%S)"
if [ "$TRYB" = "jeden-plik" ]; then
  dotnet publish src/Trzewia/Trzewia.csproj -c Release -r "$RID" --self-contained -p:ZnacznikBudowy=$ZNACZNIK -p:JedenPlik=true -o "$CEL/$NAZWA-jeden-plik"
  echo "Jeden plik: $CEL/$NAZWA-jeden-plik/"
  ls -la "$CEL/$NAZWA-jeden-plik/"
  exit 0
fi
dotnet publish src/Trzewia/Trzewia.csproj -c Release -r "$RID" --self-contained -p:ZnacznikBudowy=$ZNACZNIK -o "$CEL/$NAZWA"
# symbole do szukania błędów zostają obok, nie w paczce dla gracza
mkdir -p "$CEL/symbole"
find "$CEL/$NAZWA" -maxdepth 1 -name "*.pdb" -exec mv {} "$CEL/symbole/" \;
if [[ "$RID" == linux-* ]]; then
  chmod +x "$CEL/$NAZWA/Trzewia"
  PACZKA="publikacja/$NAZWA-$RID.tar.gz"
  rm -f "$PACZKA"
  tar -C "$CEL" -czf "$PACZKA" "$NAZWA"
else
  PACZKA="publikacja/$NAZWA-$RID.zip"
  ( cd "$CEL" && rm -f "../$NAZWA-$RID.zip" && zip -qr9 "../$NAZWA-$RID.zip" "$NAZWA" )
fi
echo "Folder: $CEL/$NAZWA ($(du -sh "$CEL/$NAZWA" | cut -f1)), paczka: $PACZKA ($(du -h "$PACZKA" | cut -f1))"
