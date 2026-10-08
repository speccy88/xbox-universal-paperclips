param(
    [Parameter(Mandatory=$true)][string]$XboxIp,
    [string]$Pin,
    [ValidateSet('Debug','Release')][string]$Configuration = 'Debug'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$kit = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin\10.0.26100.0\x64\WinAppDeployCmd.exe'
if (-not (Test-Path -LiteralPath $kit)) { throw 'Install Windows SDK 10.0.26100.0.' }
$manifest = [xml](Get-Content (Join-Path $root 'UniversalPaperclipsXbox/Package.appxmanifest'))
$version = $manifest.Package.Identity.Version
$folder = if ($Configuration -eq 'Debug') { "UniversalPaperclipsXbox_${version}_x64_Debug_Test" } else { "UniversalPaperclipsXbox_${version}_x64_Test" }
$packageFolder = Join-Path $root "UniversalPaperclipsXbox\AppPackages\$folder"
$package = Get-ChildItem -LiteralPath $packageFolder -Filter '*.msix' | Select-Object -First 1
if (-not $package) { throw 'Build the selected configuration before deploying.' }
$deployArgs = @('install','-file',$package.FullName,'-ip',$XboxIp,'-connecttimeout','20')
if ($Pin) { $deployArgs += @('-pin',$Pin) }
$dependencies = Get-ChildItem (Join-Path $packageFolder 'Dependencies\x64') -Filter '*.appx'
if ($dependencies) { $deployArgs += '-dependency'; $deployArgs += $dependencies.FullName }
& $kit @deployArgs
if ($LASTEXITCODE -ne 0) { throw 'Xbox deployment failed. Check the current Visual Studio PIN and console connection. For updates use Visual Studio Deploy Solution.' }
