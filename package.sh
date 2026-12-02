#!/usr/bin/env bash
# Build a clean release and stage it for GitHub Releases and the Steam Workshop.
#   ./package.sh    ->  dist/GameSpeed/{GameSpeed.dll,GameSpeed.json}  +  dist/GameSpeed-<version>.zip
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

VERSION="$(python3 -c 'import json,sys; print(json.load(open(sys.argv[1]))["version"])' "$HERE/GameSpeed.json")"

rm -rf "$HERE/bin" "$HERE/obj" "$HERE/dist"
dotnet build "$HERE/GameSpeed.csproj" -c Release
dotnet test "$HERE/tests/GameSpeed.Tests.csproj"

STAGE="$HERE/dist/GameSpeed"
mkdir -p "$STAGE"
cp "$HERE/bin/Release/net9.0/GameSpeed.dll" "$HERE/GameSpeed.json" "$STAGE/"

# Refuse to ship anything carrying a local path (e.g. an embedded PDB path from a non-deterministic build).
if LC_ALL=C grep -a -l -E '/Users/|/home/|C:\\Users\\' "$STAGE"/*; then
  echo "ERROR: local filesystem path found in a release file above; not packaging." >&2
  exit 1
fi

(cd "$HERE/dist" && COPYFILE_DISABLE=1 zip -q -r -X "GameSpeed-$VERSION.zip" GameSpeed)
echo "Staged $STAGE"
echo "Zipped $HERE/dist/GameSpeed-$VERSION.zip"
(cd "$HERE/dist" && unzip -l "GameSpeed-$VERSION.zip")
