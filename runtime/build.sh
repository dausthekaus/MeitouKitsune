#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
M="${MEITOU:-$HOME/.local/share/Meitou/versions/0.53.0}"
C=$(find "$HOME/.dotnet/sdk" -name csc.dll | sort -V | tail -1)
# Bind to the oldest supported client when available; run checks against M.
baseline="${MEITOU_BASE:-$HOME/.local/share/Meitou/versions/0.47.0}"
[[ -f "$baseline/MeitouClient.dll" ]] || baseline="$M"
refs=()
build_refs=()
for lib in System.Private.CoreLib System.Runtime System.Collections System.Collections.Concurrent System.Numerics.Vectors System.Linq MeitouClient Meitou.Core Meitou.Data Meitou.Simulation 0Harmony; do
 refs+=("-r:$M/$lib.dll")
 build_refs+=("-r:$baseline/$lib.dll")
done
if [[ -z ${TEST_ONLY:-} ]]; then dotnet "$C" -nologo -target:library -out:"mod/Meitou Kitsune/KitsuneTraits.dll" "${build_refs[@]}" runtime/Traits.cs runtime/Blessing.cs runtime/Tail.cs runtime/Escort.cs runtime/RoadTalk.cs runtime/HolyPatrol.cs RoadLines.cs; fi
cp runtime/meitou.json 'mod/Meitou Kitsune/'
D=$(mktemp -d)
mkdir -p "$D/host/fxr" "$D/shared/Microsoft.NETCore.App"
ln -s "$M" "$D/host/fxr/11.0.1"
ln -s "$M" "$D/shared/Microsoft.NETCore.App/11.0.1"
cp "$HOME/.dotnet/dotnet" "$D/"
ln -s "$M"/*.dll "$D/"
dotnet "$C" -nologo -target:exe -out:"$D/Test.dll" "${refs[@]}" -r:"$M/System.Console.dll" -r:"mod/Meitou Kitsune/KitsuneTraits.dll" runtime/Verify.cs runtime/PatrolTest.cs runtime/RoadTest.cs runtime/BlessingTest.cs runtime/MovementTest.cs runtime/SinoriaTest.cs
cp "mod/Meitou Kitsune/KitsuneTraits.dll" "$D/"
ln -s "$M"/*.so "$D/"
cp "$M/MeitouClient.runtimeconfig.json" "$D/Test.runtimeconfig.json"
"$D/dotnet" "$D/Test.dll"
