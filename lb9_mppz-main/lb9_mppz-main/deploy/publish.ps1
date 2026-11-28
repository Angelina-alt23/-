$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")
dotnet publish StoreSystem.csproj -c Release -o publish --self-contained false
Write-Host "Артефакти розгортання: publish\StoreSystem.dll, publish\appsettings.json"
Write-Host "Запуск: dotnet publish\StoreSystem.dll"
