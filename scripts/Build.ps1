param([ValidateSet('Debug','Release')][string]$Configuration = 'Debug', [switch]$ValidationScenes)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$vs = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
if (-not $vs) { throw 'Visual Studio with MSBuild is required.' }
$dotnet = Join-Path $env:ProgramFiles 'dotnet'
$env:PATH = "$dotnet;$env:PATH"
$env:DOTNET_ROOT = $dotnet
$msbuild = Join-Path $vs 'MSBuild\Current\Bin\amd64\MSBuild.exe'
New-Item -ItemType Directory -Force (Join-Path $root 'artifacts') | Out-Null
& $msbuild (Join-Path $root 'UniversalPaperclipsXbox.sln') /restore /m /v:minimal "/p:Configuration=$Configuration" /p:Platform=x64 "/p:EnableValidationScenes=$($ValidationScenes.IsPresent)" /fl "/flp:logfile=$root\artifacts\build-$Configuration.log"
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)." }
