#!/usr/bin/env bash
# Builds the code part on a local disk: build.sh <out>. Gives <out>/DapperBeavers.dll and <out>/DapperBeavers.ModSettings.bin. Needs no game file: see stubs.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd); out=$1
rm -rf "$out"; mkdir -p "$out"; cd "$out"; cp -r "$here" "$out/code"
dotnet build "$out/code/DapperBeavers.csproj" -c Release -v q -nologo -o "$out/a"
dotnet build "$out/code/optional/DapperBeavers.ModSettings.csproj" -c Release -v q -nologo -o "$out/b"
cp "$out/a/DapperBeavers.dll" "$out/"; cp "$out/b/DapperBeavers.ModSettings.dll" "$out/DapperBeavers.ModSettings.bin"
