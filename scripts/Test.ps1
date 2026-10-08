$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
& (Join-Path $env:ProgramFiles 'dotnet\dotnet.exe') run --project (Join-Path $root 'Paperclips.Tests') -c Release
if ($LASTEXITCODE -ne 0) { throw "Tests failed ($LASTEXITCODE)." }
& (Join-Path $env:ProgramFiles 'dotnet\dotnet.exe') run --project (Join-Path $root 'Ascent.Tests') -c Release
if ($LASTEXITCODE -ne 0) { throw "Industrial Ascent tests failed ($LASTEXITCODE)." }
