#!/usr/bin/env bash
# Builds the site into dist/wwwroot. Cloudflare runs this; its build image has no .NET SDK, so install one if needed.
set -euo pipefail
cd "$(dirname "$0")"

if ! dotnet --list-sdks 2>/dev/null | grep -q '^8\.'; then
    curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
    bash /tmp/dotnet-install.sh --channel 8.0 --install-dir "$PWD/.dotnet"
    export DOTNET_ROOT="$PWD/.dotnet" PATH="$PWD/.dotnet:$PATH"
fi

rm -rf dist
dotnet publish "ATS Friendly CV Generator/ATS Friendly CV Generator.csproj" -c Release -o dist
