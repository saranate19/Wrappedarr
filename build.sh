#!/bin/sh
# Builds the plugin with Docker; no local .NET install needed.
set -e
cd "$(dirname "$0")"
docker run --rm -v "$PWD":/src -w /src mcr.microsoft.com/dotnet/sdk:10.0 \
  dotnet publish Jellyfin.Plugin.Wrappedarr -c Release -o /src/dist
echo "Built dist/Jellyfin.Plugin.Wrappedarr.dll"
