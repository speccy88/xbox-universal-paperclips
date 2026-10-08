param([switch]$NoLaunch,[ValidateSet('Debug','Release')][string]$Configuration='Debug')
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot -Parent
$manifest=[xml](Get-Content (Join-Path $repo 'UniversalPaperclipsXbox/Package.appxmanifest'))
$version=$manifest.Package.Identity.Version
$name=$manifest.Package.Identity.Name
$suffix=if($Configuration -eq 'Debug'){'_Debug'}else{''}
$package=Join-Path $repo "UniversalPaperclipsXbox/AppPackages/UniversalPaperclipsXbox_${version}_x64${suffix}_Test/UniversalPaperclipsXbox_${version}_x64${suffix}.msix"
if(-not (Test-Path -LiteralPath $package)){
 $folder=if($Configuration -eq 'Debug'){'package/debug-fallback'}else{'package'}
 $package=Join-Path $repo "$folder/UniversalPaperclipsXbox_${version}_x64${suffix}.msix"
 if(-not (Test-Path -LiteralPath $package)){throw 'Build the selected configuration or extract the complete handoff ZIP first'}
}
$kit=Join-Path ${env:ProgramFiles(x86)} 'Windows Kits/10/bin/10.0.26100.0/x64/MakeAppx.exe'
$layout=Join-Path $repo "artifacts/local-ascent-$version-$(Get-Date -Format yyyyMMdd-HHmmss)"
& $kit unpack /p $package /d $layout
if($LASTEXITCODE -ne 0){throw 'Package extraction failed'}
# Register the exact tested layout; dependencies retain their Microsoft signatures.
foreach($dependency in Get-ChildItem (Join-Path (Split-Path $package) 'Dependencies/x64') -Filter *.appx){
    $zip=[IO.Compression.ZipFile]::OpenRead($dependency.FullName)
    try { $reader=[IO.StreamReader]::new($zip.GetEntry('AppxManifest.xml').Open());try{$identity=([xml]$reader.ReadToEnd()).Package.Identity}finally{$reader.Dispose()} }finally{$zip.Dispose()}
    $satisfied=Get-AppxPackage $identity.Name | Where-Object { $_.Architecture -eq 'X64' -and [version]$_.Version -ge [version]$identity.Version }
    if($satisfied){continue}
    try { Add-AppxPackage -Path $dependency.FullName -ErrorAction Stop }
    catch { if($_.Exception.Message -notmatch '0x80073D06'){throw} } # A newer installed framework is valid.
}
Add-AppxPackage -Register (Join-Path $layout 'AppxManifest.xml') -ForceApplicationShutdown
$installed=Get-AppxPackage $name
if($installed.Version -ne $version){throw 'Installed version does not match build'}
$installed | Select-Object Name,Version,InstallLocation
if(-not $NoLaunch){Start-Process explorer.exe "shell:AppsFolder\$($installed.PackageFamilyName)!App"}
