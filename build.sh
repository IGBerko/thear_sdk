#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
MOD="${1:-ToyBox}"
PPG_DIR="${PPG_DIR:-$HOME/.steam/steam/steamapps/common/People Playground}"

[ -f "$PPG_DIR/ThearPPG/ThearPPG.dll" ] || { echo "ThearPPG.dll not found in $PPG_DIR. Set PPG_DIR."; exit 1; }
command -v zip >/dev/null || { echo "Install zip first"; exit 1; }
dotnet build "$MOD/$MOD.csproj" -c Release "-p:GameDir=$PPG_DIR"

mkdir -p dist "$PPG_DIR/Mods"
rm -f "dist/$MOD.tppg"
zip -j "dist/$MOD.tppg" "$MOD/manifest.json" "$MOD/bin/Release/net472/$MOD.dll"
cp "dist/$MOD.tppg" "$PPG_DIR/Mods/"
echo "OK: $MOD.tppg installed. Restart the game."
