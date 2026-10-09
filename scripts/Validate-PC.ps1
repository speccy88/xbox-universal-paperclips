param([string]$Output='docs/evidence/playtest-2.4.2', [string[]]$Scenes=@('persistence-write','persistence-reopen','desktop-controls','operations-controls','ending-controls'))
$ErrorActionPreference='Stop'
$app=Get-AppxPackage PaperclipsXbox.Validation
if(-not $app){throw 'Install the built game first'}
$local=Join-Path $env:LOCALAPPDATA "Packages/$($app.PackageFamilyName)/LocalState"
$allowed=@('direct-controls','direct-start','direct-start-fr','persistence-write','persistence-reopen','desktop-controls','operations-controls','ending-controls','medium-opaque','opening-fr','title')
$files=@('save.json','save.backup.json','ascent-v1.json','ascent-v1.backup.json')
New-Item -ItemType Directory -Force $Output | Out-Null
$initial=@{};foreach($name in $files){$path=Join-Path $local $name;if(Test-Path $path){$initial[$name]=(Get-FileHash $path).Hash}}
foreach($scene in $Scenes){
 if($scene -notin $allowed){throw 'Unsupported validation scene'}
 $running=Get-Process UniversalPaperclipsXbox -ErrorAction SilentlyContinue
 if($running){
  $current=Get-Content (Join-Path $local 'ascent-performance.json') -Raw | ConvertFrom-Json
  if($current.scene -eq 'campaign'){throw 'A personal campaign is running; save and return to title before validation'}
  $running | Stop-Process
 }
 if($scene -ne 'title'){[IO.File]::WriteAllText((Join-Path $local 'ascent-validation-request.txt'),$scene)}
 & (Join-Path $PSScriptRoot 'Launch-Local.ps1') -AppId "$($app.PackageFamilyName)!App"
 Start-Sleep -Seconds 24
 $telemetry=Get-Content (Join-Path $local 'ascent-performance.json') -Raw | ConvertFrom-Json
 if($telemetry.scene -ne $scene -or $telemetry.version -ne '2.4.2' -or -not $telemetry.renderer_ready){throw 'Build/scene/renderer mismatch'}
 $telemetry | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $Output "pc-$scene-performance.json")
 foreach($name in $initial.Keys){if((Get-FileHash (Join-Path $local $name)).Hash -ne $initial[$name]){throw 'Personal save changed'}}
 $checks=switch($scene){'direct-controls'{@('direct')};'persistence-write'{@('storage','renderer')};'persistence-reopen'{@('relaunch')};'desktop-controls'{@('desktop')};'operations-controls'{@('operations')};'ending-controls'{@('ending')}}
 foreach($check in $checks){
  $source=Join-Path $local "ascent-$check-checks.json";$result=Get-Content $source -Raw | ConvertFrom-Json
  if($result.version -ne '2.4.2' -or ($result.PSObject.Properties | Where-Object {$_.Value -is [bool] -and -not $_.Value})){throw "Failed $check checks"}
  Copy-Item -LiteralPath $source -Destination (Join-Path $Output "pc-$check-checks.json")
 }
 Write-Output "$scene / $($telemetry.configuration): fresh launch and read-only save protection passed"
}
@{version='2.4.2';existing_personal_files_unchanged=$true;files_checked=$initial.Count;physical_input=$false} | ConvertTo-Json | Set-Content (Join-Path $Output 'pc-save-protection.json')
