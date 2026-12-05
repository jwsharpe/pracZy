#!/usr/bin/env bash
# pracZy local dev build — no .NET SDK needed on the host.
#
# Builds in the official .NET 10 SDK container (rootless podman) exactly like the
# "Build and Release" workflow, into .devbuild/package/ with the release zip layout:
#   addons/counterstrikesharp/plugins/MatchZy/
#   addons/counterstrikesharp/gamedata/matchzy.json
#
# Usage: scripts/dev-build.sh [--skip-tests]
# Then:  scripts/deploy-miniforum.sh
set -euo pipefail
cd "$(dirname "$0")/.."

IMAGE=mcr.microsoft.com/dotnet/sdk:10.0
OUT=.devbuild/package

run() {
    # label=disable: don't relabel the repo for SELinux; praczy-nuget: package cache between builds.
    podman run --rm --security-opt label=disable \
        -v "$PWD":/src -w /src \
        -v praczy-nuget:/root/.nuget/packages \
        -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
        "$IMAGE" "$@"
}

if [[ ${1:-} != --skip-tests ]]; then
    echo "==> Running unit tests"
    run dotnet test tests/MatchZy.Tests -c Release
fi

echo "==> Publishing plugin"
rm -rf .devbuild
mkdir -p "$OUT/addons/counterstrikesharp/gamedata"
run dotnet publish -c Release -o "$OUT/addons/counterstrikesharp/plugins/MatchZy"
cp gamedata/matchzy.json "$OUT/addons/counterstrikesharp/gamedata/"

version=$(grep -oP 'ModuleVersion\s*=>\s*"\K[^"]*' MatchZy.cs)
sha=$(git rev-parse --short HEAD)
dirty=""
git diff --quiet HEAD -- || dirty="-dirty"
echo "${version}+${sha}${dirty} built $(date -u '+%Y-%m-%d %H:%M UTC')" > .devbuild/BUILD_INFO

echo "==> Built: $(cat .devbuild/BUILD_INFO)"
echo "    Deploy with: scripts/deploy-miniforum.sh"
