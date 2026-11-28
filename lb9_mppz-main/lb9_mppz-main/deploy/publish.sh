#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet publish StoreSystem.csproj -c Release -o publish --self-contained false
echo "Артефакти розгортання: publish/StoreSystem.dll, publish/appsettings.json"
echo "Запуск: dotnet publish/StoreSystem.dll"
