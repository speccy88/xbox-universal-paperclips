# Industrial Ascent — fresh validation record

Execution dates: **2026-10-07–08**. Final game package: **2.0.6.0, Debug x64 UWP**. The existing `VALIDATION.md` contains earlier prototype history; those entries are not counted as new executions below.

Baseline: `7a22917a86bc06176b4a1a5edc43dd497c40718f`, clean `main`. Feature branch: `codex/industrial-ascent`. Validated game implementation: `7d63b2d5b224b79977a107844c763c656e42c4d6`. Subsequent harness/report commits do not change the installed game binary. The distributed ZIP records its exact final commit and checksums in `HANDOFF_MANIFEST.json`.

## Tests and build actually executed

| Execution | Result | Evidence / limit |
| --- | --- | --- |
| Fresh baseline `scripts/Test.ps1` | 34 original tests passed | Separate from historical validation |
| Fresh baseline Debug x64 build | Successful MSIX generation | Established preserved build path |
| Final `scripts/Test.ps1` | **34 original + 47 campaign = 81 passed, 0 failed** | [Complete test output](evidence/tests-2.0.6.txt) |
| Final `scripts/Build.ps1 -Configuration Debug` | Successful native renderer, C#/XAML application and x64 MSIX | [Build output](evidence/build-debug-2.0.6.txt) |
| `dotnet run --project Ascent.Tests -c Release -- --campaign artifacts/campaign-harness` | Three zero-start policies reached phase 6; each operated another hour with retired humans, production and live robotic support | [Policy output](evidence/campaign-policies-2.0.6.txt), [CSV](evidence/campaign-runs.csv) |
| Package manifest/dependency inspection | Signature present; all requested Debug dependency identities/versions supplied | [Package inspection](evidence/package-dependencies-2.0.6.txt); presence is not trust validation |
| SignTool signing | Signed using existing matching certificate in current-user store | No private key exported |
| SignTool `/pa` verification | **Failed trusted-root validation** for self-signed development certificate | No global trust setting changed; Developer Mode Xbox accepted package |
| Release game build/deployment | **Not validated by this expansion** | Historical .NET Native 2.3.60521.0 vs bundled 2.3.60518.0 mismatch unresolved |
| Source whitespace checks | `git diff --check` passed | LF/CRLF normalization notices are not build errors |

The headless harness's `-c Release` selects the .NET console test program configuration. It does **not** build or validate the UWP game's Release/.NET Native deployment.

The 47 campaign cases exercise resource/cash conservation, recipe mass/scrap, local buffers and reservations, power loss/recovery, partial batch/shipment persistence, labor exclusivity, trade/part repair requirements, seeded failures, pause/time handling, legacy rejection, practical research/role reachability, permissions/resistance, market quotas, three bootstrap seeds, ledger balances, loan principal versus profit, material cost/partial work, depreciation/resale, treasury cent precision/reserves, education/research/pictogram DAG, campaign/checkpoint identity, version migration, corrupt state, whole components, batteries/generation, quality/contracts, finite construction storage, PLC repeat sequencing, supervision and powered robotic repair redundancy. Input tests cover neutral latching/reconnect priming and simultaneous modal edges. They do not establish actual Xbox focus routing or controller behavior.

## Campaign pacing and bottlenecks

All three policies start with the real empty campaign and obtain cash/materials through commands and production. Unit fixtures with injected resources are separate. Conservation is checked throughout; failure to reach the ending within the harness's twelve-hour limit is an error. An ending requires real purchased/manufactured conversion and expansion materials.

| Seed / policy | Active time to ending | Commands accepted | Seconds with cash below $1 | Extra clips during next autonomous hour |
| --- | ---: | ---: | ---: | ---: |
| 11 / purchased inputs | 5:01:10 | 5,174 | 68 | 35,200 |
| 29 / integrated supply | 5:57:10 | 6,907 | 128 | 35,200 |
| 103 / conservative | 5:03:20 | 5,247 | 78 | 34,600 |

The bootstrap tests reach a bench at 88s, first worker at 142s and workshop at 434s. These are automated decisions. They are not the requested 45-minute introductory pacing or evidence of a human finding the experience rewarding.

[Cumulative operating losses](evidence/campaign-losses.csv) record **configured-asset seconds**, including running, idle/no queue, stopped, unstaffed, input, setup, failed and maintenance states. These totals sum across simultaneous machines; they are neither wall-clock player waiting nor OEE. The integrated policy accumulated 114,690 stopped asset-seconds and 21,856.25 unstaffed asset-seconds. The imported-input policy accumulated 66,058.25 idle asset-seconds. These expose underused installations and policy weaknesses; they must guide further balancing rather than be hidden behind the completed-era count.

No full human campaign was played. Optional research specializations are not all exercised by these policies. The game has **not achieved the 8–12-hour substantive-progression acceptance target**, and simply raising prices/waits would not establish it.

## PC observations

- Version 2.0.6 was registered from the final extracted Debug package, then launched. D3D11 rendering and live telemetry were observed; feature level `0xB100` (11.1). [PC telemetry](evidence/pc-endgame-performance-2.0.6.json) is a short sample, not a performance guarantee.
- Earlier 2.0.2 native UI inspection recorded the [French technology tree](evidence/pc-technology-tree-fr.png) and [French financial report](evidence/pc-finance-fr.png). These images predate the final renderer fixes and are labeled here accordingly.
- Final-version native PC input testing was blocked by a Windows Security permission dialog for `winappdeploycmd`. User dismissal was requested; no answer was received during validation. No firewall/authentication changes were made to bypass it. The app rendered behind the dialog, but this does not count as a clean final keyboard/mouse/accessibility acceptance pass.
- Existing legacy and campaign save/backup hashes remained unchanged through the read-only scenes: [PC save protection](evidence/pc-save-protection.json).

## Physical Xbox observations

User-identified Xbox Series X in Developer Mode. Portal reports the Scarlett platform and UWP developer configuration. The existing package identity and publisher were retained. Original `save.json`/backup and diagnostic file were copied to a private ignored backup before updating; those personal files are excluded from the handoff.

The signed **2.0.6.0 Debug MSIX plus x64 dependencies** was uploaded through the console's existing Device Portal access. Installation completion and installed version were checked independently of HTTP request acceptance. A running `UniversalPaperclipsXbox.exe` at version 2.0.6.0 and actual game screenshots confirmed launch. [Installed version/save protection](evidence/xbox-install-and-preservation.json), [final title](evidence/xbox-2.0.6-title.png).

The native renderer reported feature level `0xB000` (11.0) and an actual app memory limit of **1,024 MiB**. We did not assume the larger resource allocation available to native games. Native graphics buffers cap at 1920-wide in normal mode; captures are 1920×1080. Low quality is available but was not acceptance-tested on the console.

| Packaged read-only scene | Actual assets | Shared geometry instances at sample | Mean CPU submission / p95 (ms) | Mean presentation interval (ms) | App usage (MiB) |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Small](evidence/xbox-small.png) | 2 | 103 | 1.061 / 1.173 | 16.740 | 72.98 |
| [Medium](evidence/xbox-medium.png) | 16 | 402 | 1.132 / 1.303 | 16.740 | 73.33 |
| [Late campaign](evidence/xbox-endgame.png) | 23 | 616 | 1.215 / 1.361 | 16.851 | 73.56 |

Each row is one 300-sample window. CPU submission surrounds scene generation, Draw and Present; it is **not GPU frame timing**. The measured presentation intervals are near 60 Hz, but do not establish sustained 60 FPS, worst-case stalls or large-city performance. The 23-asset late scene is not the requested mature-city stress test. Instance count varies with representative animated activity. JSON samples sit beside the images.

Console inspection found an incorrect swap-chain scale causing the world to crop while XAML remained correctly sized. The inverse logical/physical composition transform fixed that in 2.0.5; all final screenshots and table rows above use 2.0.6.

All existing game saves remained byte-for-byte unchanged during read-only scene tests. The benchmark state came from packaged headless snapshots and did not replace the user's factory. The Xbox was left running the normal 2.0.6 title screen.

### Suspend/resume: unresolved, not passed

Portal suspension returned HTTP 200 and telemetry stopped. The generic `state=resume` endpoint returned HTTP 500 / `Element not found`. Using the Xbox launch/activation path returned HTTP 200 but replaced the process and opened the title, leaving the prior scene telemetry stale. A fresh-scene repeat confirmed the process changed; [recorded failed lifecycle check](evidence/xbox-lifecycle.json). The original diagnostic file did not change.

This verifies neither a continuous suspended scene nor save/relaunch of a real campaign on Xbox. It may involve the console's lifecycle/Portal behavior; the cause is not established. The validation scene intentionally does not save, so a fresh process returns to title. Do not conceal this behind the passing pure simulation-clock tests. Reproduce with physical console suspend/resume and an explicitly saved campaign, preserving its prior backup.

### Still requiring physical acceptance

The user has been asked to exercise the current version, but no new physical-controller or sound result was supplied. Single-step D-pad/stick behavior, LB/RB, A/X distinction, modal isolation, disconnect/reconnect, gamepad camera, Menu pause, actual save/relaunch, TV readability in both languages, and audible sound/reduced-motion settings remain open. Earlier user photos confirmed the original paperclip prototype; they are not evidence for the expanded campaign.

## Overall acceptance

The native renderer integration, separate early playable loop and connected industrial simulation are implemented and exercised. C–F are connected development implementations with significant scope gaps. G is incomplete. [HANDOFF.md](HANDOFF.md) gives the next steps; [CONTENT_SCOPE.md](CONTENT_SCOPE.md) lists explicit simplifications. No repository publication, paid service, online AI dependency, destructive migration or private-key export was performed.
