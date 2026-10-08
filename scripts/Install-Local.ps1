param([switch]$NoLaunch)
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$manifest=[xml](Get-Content (Join-Path $repo 'UniversalPaperclipsXbox/Package.appxmanifest'))
$version=$manifest.Package.Identity.Version
$name=$manifest.Package.Identity.Name
$package=Join-Path $repo "UniversalPaperclipsXbox/AppPackages/UniversalPaperclipsXbox_${version}_x64_Debug_Test/UniversalPaperclipsXbox_${version}_x64_Debug.msix"
$kit=Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin/10.0.26100.0/x64/MakeAppx.exe'
$layout=Join-Path $repo "artifacts/local-ascent-$version-$(Get-Date -Format yyyyMMdd-HHmmss)"
& $kit unpack /p $package /d $layout
if($LASTEXITCODE -ne 0){throw 'Package extraction failed'}
Add-AppxPackage -Register (Join-Path $layout 'AppxManifest.xml') -ForceApplicationShutdown
$installed=Get-AppxPackage $name
if($installed.Version -ne $version){throw 'Installed version does not match build'}
$installed | Select-Object Name,Version,InstallLocation
if(-not $NoLaunch){Start-Process explorer.exe "shell:AppsFolder\$($installed.PackageFamilyName)!App"}
