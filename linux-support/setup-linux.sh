#!/usr/bin/env bash
# Met en place le fork givre pour compiler et tester sous Linux (.NET 10).
#
# GivreCore (proxy MITM + codec protobuf + injection) n'est pas publié dans le
# dépôt. Ce script installe à sa place un GivreCore de remplacement, open source :
#   - un codec protobuf générique (Protobuf.cs) ;
#   - un transport INERTE (Transport.cs) qui refuse toute connexion.
# Aucune connexion au jeu n'est ajoutée ni rendue possible : ce fork ne parle pas
# au serveur. Le script est idempotent.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"

echo ">> installation des shims GivreCore"
mkdir -p shims/GivreCore
cp linux-support/GivreCore.csproj.txt shims/GivreCore/GivreCore.csproj
cp linux-support/Protobuf.cs           shims/GivreCore/Protobuf.cs
cp linux-support/Transport.cs          shims/GivreCore/Transport.cs

echo ">> redirection des références GivreCore vers les shims"
for proj in GivreClone.Protocol/GivreClone.Protocol.csproj GivreClone.Engine/GivreClone.Engine.csproj; do
  if grep -q 'GivreProxy[\\/]GivreCore' "$proj"; then
    sed -i 's#\.\.[\\/]\.\.[\\/]GivreProxy[\\/]GivreCore[\\/]GivreCore\.csproj#..\\shims\\GivreCore\\GivreCore.csproj#' "$proj"
    echo "   patché : $proj"
  else
    echo "   déjà patché : $proj"
  fi
done

echo ">> build + tests (cœur compilable sous Linux)"
dotnet build GivreClone.Protocol/GivreClone.Protocol.csproj -c Release
dotnet build GivreClone.Engine/GivreClone.Engine.csproj   -c Release
dotnet test  GivreClone.PureTests/GivreClone.PureTests.csproj -c Release
dotnet test  GivreClone.CoreTests/GivreClone.CoreTests.csproj -c Release

echo ">> OK : Protocol et Engine compilent, PureTests + CoreTests passent."
