#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
M="${MEITOU:-$HOME/.local/share/Meitou/versions/0.47.0}"
C=$(find "$HOME/.dotnet/sdk" -name csc.dll | sort -V | tail -1)
refs=()
for lib in System.Private.CoreLib System.Runtime System.Collections System.Linq MeitouClient Meitou.Core Meitou.Data Meitou.Simulation 0Harmony; do
 refs+=("-r:$M/$lib.dll")
done
D=$(mktemp -d)
mkdir -p "$D/host/fxr" "$D/shared/Microsoft.NETCore.App"
ln -s "$M" "$D/host/fxr/11.0.1"
ln -s "$M" "$D/shared/Microsoft.NETCore.App/11.0.1"
cp "$HOME/.dotnet/dotnet" "$D/"
ln -s "$M"/*.dll "$D/"
dotnet "$C" -nologo -target:exe -out:"$D/Test.dll" "${refs[@]}" -r:"$M/System.Console.dll" runtime/Inspect.cs
ln -s "$M"/*.so "$D/"
cp "$M/MeitouClient.runtimeconfig.json" "$D/Test.runtimeconfig.json"
"$D/dotnet" "$D/Test.dll" "$@"
