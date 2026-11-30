# Buduje Dante's Inferno w C# do wysyłki (Windows, PowerShell): folder jak w grach ze Steama (Trzewia.exe, biblioteki, dane/) i zip.
#   .\buduj.ps1                      → publikacja\win-x64\Trzewia-Dantes-Inferno\ i publikacja\Trzewia-Dantes-Inferno-win-x64.zip
#   .\buduj.ps1 -JedenPlik           → jeden plik Trzewia.exe (na testy; dane w środku)
# Paczka ma inną nazwę niż Alpha 1 w C# (trzewia-cs\: Trzewia-win-x64.zip), żeby obu gier nie rozpakować do jednego folderu.
# Potrzebny .NET 10 SDK (https://dotnet.microsoft.com/download).
param([string]$Rid = "win-x64", [switch]$JedenPlik)
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$nazwa = "Trzewia-Dantes-Inferno"
$cel = "publikacja\$Rid"
if (Test-Path $cel) { Remove-Item -Recurse -Force $cel }
# ten sam znacznik we wszystkich bibliotekach paczki (Program sprawdza, czy pliki gry są z jednej paczki)
$znacznik = (Get-Date).ToUniversalTime().ToString("yyyyMMddHHmmss")
if ($JedenPlik) {
  dotnet publish src\Trzewia\Trzewia.csproj -c Release -r $Rid --self-contained -p:ZnacznikBudowy=$znacznik -p:JedenPlik=true -o "$cel\${nazwa}-jeden-plik"
  Write-Host "Jeden plik: $cel\${nazwa}-jeden-plik\Trzewia.exe"
  exit 0
}
dotnet publish src\Trzewia\Trzewia.csproj -c Release -r $Rid --self-contained -p:ZnacznikBudowy=$znacznik -o "$cel\${nazwa}"
New-Item -ItemType Directory -Force "$cel\symbole" | Out-Null
Get-ChildItem "$cel\${nazwa}\*.pdb" | Move-Item -Destination "$cel\symbole"
$zip = "publikacja\${nazwa}-$Rid.zip"
if (Test-Path $zip) { Remove-Item $zip }
Compress-Archive -Path "$cel\${nazwa}" -DestinationPath $zip -CompressionLevel Optimal
Write-Host "Folder: $cel\${nazwa}, zip: $zip"
