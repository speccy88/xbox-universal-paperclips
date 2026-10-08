# Engineering playtest build — 2.3.5

Date: 2026-10-08. Starting commit **5b3e7469d35402e366beda3572a8ff9882ac9cd8**, clean `codex/industrial-ascent`. Continued the existing C#/XAML Xbox UWP and D3D11 project. Incremental pushed implementations: `1c1f441`, `530df75`, `c5b3dad`; connected simulation/Release implementation commit is `8bebc3c`; the final focus-only follow-up is recorded in the ending commit; ending delivery commit is recorded by the handoff ZIP manifest and Git history. This report distinguishes engineering observations from human acceptance.

## Implemented milestones

| Milestone | Connected result | Remaining human evidence |
|---|---|---|
| 1 — First hour | Guided three-choice opening, production-based discovery, visible production/stock/cash/cashflow, first helper/workshop/power proof, safe work planning and EN/FR objectives | Newcomer comprehension, TV/controller comfort and rewarding pacing |
| 2 — Real choices | State-derived diagnosis/routes, volume/precision/integrated supply, quality inspection tradeoff, bounded reputation-linked business, actual research commissioning | Whether alternatives feel worthwhile and explanations are understood |
| 3 — Growth | Saved stock/purchasing/sales plans, wage/reserve protection, shift coverage, maintenance caps/priorities, financial explanations and paid recovery | Whether chores decrease without hiding causes |
| 4 — Living city | Distinct machinery, actual commuting/deliveries/repair activity, construction/fullness, named workers and earned skills/history, layered original audio, floating/docked noir interface | Physical TV readability, audio listening and emotional attachment |
| 5 — Ending | Costed/revalidated assistance, domain permissions/history, gradual work-linked displacement, effective isolation/recall/withdrawal, preserved checkpoint, finite regional kits, android/spider activity, changing ambience and observer controls | Emotional impact, understandable final commitment and desire to revisit |
| 6 — Validation | Regression suites, six complete seeded policies plus autonomous continuations, three first-hour policies, deliberate setbacks, Release dependency correction, packaged checks, captures, measured console session and playtest materials | Physical input/reconnect, sustained human sessions, full human campaign/enjoyment |

These are implemented and integrated engineering results, not a claim that every feature in the much broader original wishlist is finished. CONTENT_SCOPE.md records the remaining abstractions/catalog boundary. No testers were contacted and no human feedback was invented.

## Fresh automated execution

- Baseline `scripts/Test.ps1`: 34 legacy + 73 campaign checks passed on the starting commit. Historical reports were not counted as reruns.
- Final `scripts/Test.ps1`: **34 legacy + 103 campaign = 137 checks passed**, zero failures. New coverage spans plans, caps, reservations, overrides, customer effects, decision finance, staffing/travel, repairs, worker histories, migration, recommendations, authority, resistance, deterministic saves/playback and preserved pause. Two final regressions cover local expansion-kit protection and dispatch of warehouse robots. Existing input, resource, research, legacy protection and lifecycle tests remain.
- `dotnet run --project Ascent.Tests -c Release -- --first-hour artifacts/playtest-first-hour`: all three strategies pass from the guided start. First substantial unlock 298 active seconds, workshop 561 seconds/35 choices. No money/material injections. At one hour: volume cash $1,945.54 / 123 accepted post-workshop policy commands / 18 delivered contracts; precision $1,358.88 / 134 / 15; integrated $304.95 / 220 / 6. All reach era 3 and powered production. This efficient script is not a newcomer.
- `--playtest-policies artifacts/playtest-policies`: stock plans used through the whole campaign, with one minute of stopped generation and disabled dispatch via real commands. Volume seed17 ends at **6:40:10**, precision29 **10:53:30**, integrated103 **5:00:30**. All recover and pass another autonomous hour with conservation and live support. After the workshop they issue 1,172 / 1,467 / 3,516 accepted policy commands; cash below $1 for 0 / 30 / 0 seconds. These figures expose remaining potential administration and pacing differences; a scripted action is not a human button press. Long action gaps include observer operation. See raw CSV/method definitions, not an invented “no useful action” metric.
- `--campaign artifacts/playtest-campaign`: retained broader import11 **4:55:50**, integrated29 **5:52:00**, conservative103 **5:00:50**; each reaches phase 6 and survives another autonomous hour with 35,800 / 35,600 / 35,400 additional clips, no active humans, finite costs and mass/cash conservation.

No compulsory delay/cost inflation was introduced to turn these numbers into an eight-hour claim. The **8–12-hour human pacing target is unestablished**. Automated runs accept contracts only with suitable available stock, so late/missed delivery consequences are tested in unit scenarios rather than represented as natural novice behavior. Useful decisions and voluntary interest require observation; no universal absence-of-actions assertion is made.

## Problems found, not hidden

The precision script repeatedly switched the same lathe between commissioning parts and screws. It now completes the practical proof before returning to customer work. The integrated script sold upstream stock rather than retaining it for its own lines; its explicit plan choice now retains intermediate goods. Recruit logic waits for an assigned commuter instead of booking more people while that worker travels. These are policy corrections, not weakened resource checks or grants.

A genuine autonomous bug sold a locally delivered regional robot when another existed in a warehouse, causing a costly buy/sell loop. Sales now respect the local reservation as well as total reserves. Warehouses can dispatch their single robot; a blocked local transfer waits for capacity instead of importing a duplicate. Full reruns above verify the connected ending after the fix. Observer-tail length is not counted as substantive decisions.

The report pane initially jumped to its last text because focus moved to a Back button beneath the report. Back is now above the body, programmatic bring-into-view is suppressed for reports, and packaged checks inspect the initial scroll offset. Reports retain normal manual scrolling.

## Build and Release dependency evidence

Executed `scripts/Build.ps1 -Configuration Debug` and `scripts/Build.ps1 -Configuration Release -ValidationScenes`, x64, Visual Studio 2026 MSBuild 18.10, SDK 10.0.26100.0, existing UWP 6.2.15/.NET Native toolchain. Both compiled and packaged successfully. Release is **.NET Native**, not a renamed Debug/JIT build. `ASCENT_VALIDATION` explicitly enables the allowlisted, save-disabled previews and instrumentation; ordinary Release leaves those entry points disabled. The delivered package is the tested instrumented Release configuration.

The documented mismatch was reproduced from installed package artifacts: targets for `runtime.win10-x64.microsoft.net.native.compiler` 2.2.15-rel-2605-2102 and `microsoft.net.native.sharedlibrary-x64` 2.3.15-rel-2605-2102 declare 2.3.60521.0 while their bundled signed APPX identities are 2.3.60518.0. `Build/NativePackageIdentity.targets` reads those archives and corrects registration metadata only for that exact known mismatch. Unknown mismatches fail the build. NuGet cache, signed vendor packages and generated final manifests are not edited. The final manifest requests the supplied identities and `inspect_package.py` reports no unsatisfied bundled dependencies.

Native compiler warnings ILT0005/ILT0003 refer to `FtpControlStream`/`UriBuilder` in framework libraries. No game FTP path is used in these checks; warnings remain recorded, not silently suppressed. This is a scoped compatibility correction verified on this machine/console, not a general claim about other toolchains.

Existing package name/publisher remain `PaperclipsXbox.Validation` / `CN=PaperclipsDevelopment`. MSIX files were signed using the existing certificate store; no private key was exported. `signtool verify /pa` reports an untrusted development-certificate root on PC. No global trust setting was changed. Xbox Dev Mode accepts the signed update; PC uses the documented unpacked development registration. Vendor dependency signatures remain intact.

## Packaged observations

The 2.3.4 integrated UI suite and all four sustained measurements completed. A final 2.3.5 focus/lifecycle follow-up is described separately below. Version labels in raw evidence are authoritative.

Campaign and sustained evidence resides under `docs/evidence/playtest-2.3.4/`; the final focus-build reruns reside under `docs/evidence/playtest-2.3.5/`. Intermediate 2.3.3 captures are explicitly intermediate and are not the README's current screenshots. Portal update acceptance, installed identity, actual launched configuration/renderer telemetry and captures are separate evidence.

Save validation uses the real CampaignStore in a dedicated `AscentValidation` folder: two saves, rotation, intentionally corrupted test primary, recovery, archived pre-migration bytes, read-only refusal and separate relaunch with exact state/no offline advancement. It never corrupts a personal file. Console capture scripts compare four existing personal save hashes before/after every preview. Private backups are in ignored artifacts and excluded from the ZIP. Legacy slots remain separate. Explicit D3D device recreation is exercised; an actual forced driver removal was not performed.

In-app route tests invoke the actual page handlers for docking/reveal, selection, A/X/modal isolation, policies/manual overrides, pause, ending rejection, available real controls and report/credits. They are **not physical controller events**. Final platform-specific outcomes and performance are listed in the evidence appendix below after execution.

## External acceptance still required

No fresh physical controller, disconnect/reconnect, TV-distance, mouse/keyboard hand operation, audio listening, newcomer/teen session or full human campaign was observed. Actual desktop foreground/resize observation is separate from package registration or automated handlers. No claims of universal fun, balanced eight-hour play, commercial certification, HDR10, guaranteed 60 FPS or a fully simulated worldwide economy are made.

Use PLAYTEST_GUIDE.md and PLAYTEST_NOTES.csv. The next useful input is an observed newcomer session plus controller/TV/audio checks and a foreground desktop run. Revise from those findings before release acceptance.

## Final packaged evidence appendix

The final Xbox UI suite passed all 19 real-page checks: six desktop/docking routes, seven operating-policy routes and six ending routes including the initial report scroll position. Six real-store checks plus renderer recreation and separate-process save/relaunch also passed. Eleven prepared scenes were installed-package launches/captures, including English/French, opaque/reduced-motion, docking, assistance and the ending. Existing four personal save hashes remained unchanged for each preview. These tests invoke real handlers and inspect actual XAML/renderer state, but do not count as physical input.

PC 2.3.4 Release was freshly extracted and registered at the expected version/location. Activation returned a process; Windows subsequently suspended its threads and final scene checks failed the fresh telemetry gate. This is recorded as **current desktop foreground/UI acceptance unavailable**, not a passed launch. An intermediate 2.3.3 foreground interval generated passing PC storage/device-recreation results; those remain explicitly intermediate. No global lifecycle setting was weakened to manufacture a pass.

| Stage | Windows PC | Xbox Series X |
|---|---|---|
| Debug 2.3.4 compile/package | Passed | Same x64 package; final Debug not redeployed |
| Release 2.3.4 native compile/package | Passed | Same x64 package |
| Release installation/registration | Passed, extracted development layout | Passed, signed MSIX update |
| Release fresh foreground/render launch | Current run unverified (automatic suspension) | Passed, current-version/configuration telemetry and actual captures |
| In-app routing/storage/relaunch | Final run unavailable; intermediate evidence labeled | Passed |
| Physical input / TV / audio listening | Not observed | Not observed |
| Human gameplay / enjoyment | Not observed | Not observed |

Device: Xbox Series X UWP Dev Mode, OS `26100.9438.amd64fre.xb_flt_2608ge.260902-1030`, observed app-memory limit **1,073,741,824 bytes (1 GiB)**. Windows host: Windows 11 Pro 10.0.26300 x64. These are observations of the actual tested hosts; no assumption of a retail/native-game resource budget.

## Sustained Xbox performance — measured 2.3.4 Release

The renderer and simulation are unchanged by the subsequent 2.3.5 focus/lifecycle instrumentation patch. These measurements remain labeled **2.3.4**; they are not a claim that a different package underwent the same long run. Each preview was warmed before cumulative histogram differences were recorded.

| Scene | Measured seconds | Assets / instances | Render size | Mean interval ms | p50 / p95 / p99 upper ms | CPU submission p95 upper ms | Peak MiB |
|---|---:|---:|---|---:|---|---:|---:|
| small | 120.12 | 2 / 65 | 1920×1080 | 17.798 | 17 / 33 / 33 | 2.0 | 114.34 |
| medium | 180.18 | 16 / 793 | 1920×1080 | 17.797 | 17 / 32 / 32 | 2.0 | 115.61 |
| medium-low | 120.19 | 16 / 793 | 1280×720 | 33.498 | 34 / 34 / 36 | 2.0 | 78.42 |
| endgame | 600.62 | 25 / 1094 | 1920×1080 | 17.790 | 17 / 33 / 33 | 2.25 | 114.60 |

Intervals measure callbacks that submit a frame, not GPU timestamps or display scanout. Submission measures scene generation/draw/Present wall duration on the CPU. Histograms use 1ms interval bins and 0.25ms submission bins. Normal mode aims at 60Hz but these measurements average about 56 submissions/s with some 32–33ms intervals; no locked-60 claim. Low mode deliberately targets 30Hz at 720p. All output is SDR. The ten-minute late fixture had 25 assets and 1,094 representative instances, not a maximum-scale city or multi-hour playthrough. Raw samples, exact counts, configuration, memory limit and histograms are retained.

## Lifecycle investigation and final focus correction

The 2.3.4 remote suspend attempts stopped telemetry, then application activation created a **new game process** and returned to title. The original checker had selected RuntimeBroker; it now requires the actual game executable and page-session identity. Both the original record and corrected five-second retry are retained. A save-disabled preview has no saved scene to restore after termination. This does not establish warm resume, and no personal save was replaced. Real CampaignStore save/relaunch in an isolated folder is a separate passing check.

An undated console error log named an exception from the legacy screen setting GettingFocusEventArgs.Cancel. Both legacy and campaign handlers now use TryCancel, which returns false for an uncancellable transition. This API is supported below the project minimum OS; see [Microsoft TryCancel documentation](https://learn.microsoft.com/en-us/uwp/api/windows.ui.xaml.input.gettingfocuseventargs.trycancel). This removes the unsafe call while retaining one input owner; the old log does not prove the cause of the current remote lifecycle behavior. Validation builds now keep a bounded 32-event lifecycle trace, and newly recorded unhandled exceptions have UTC/package identity. No diagnostic file contains a personal campaign.

## Final 2.3.5 rerun

Executed `scripts/Test.ps1` again: **137 passed, zero failed**. Both `Build.ps1 -Configuration Debug` and `Build.ps1 -Configuration Release -ValidationScenes` compiled/package successfully. Both signed MSIX files have matching bundled dependencies (inspection output and exact hashes retained). The focus/lifecycle-only patch leaves campaign definitions, simulations, renderer and audio unchanged from the six complete 2.3.4 policy runs and sustained measurements above. Those expensive runs were not falsely relabeled as 2.3.5 reruns.

The 2.3.5 Xbox Release update was installed and launched. `Validate-XboxSuite.py --host 192.168.1.183` passed all eleven scenes, 19 actual page-routing checks and eight persistence/relaunch/renderer checks. Every preview retained four personal save hashes. Actual opening, French opening and developed docked screenshots were visually inspected; README now uses the updated 2.3.5 opening/developed captures. English/French, opaque panels, reduced motion, advice and ending variants are retained in this version's evidence directory.

PC 2.3.5 Release extraction/registration also succeeded. `Validate-PC.ps1` failed its fresh-version/scene gate: the current process was suspended while telemetry remained from 2.3.3. The exact thread states and dated lifecycle record are retained. Four personal save files match the private pre-update backup byte hashes. The validation request was cleared and a normal title activation requested, but no current PC foreground/render acceptance is claimed.

The final lifecycle trace confirms that OnSuspending executes and its deferral completes, with no change to the managed error log. Portal activation then reports `PreviousExecutionState=Terminated`, creates a new PID/session and displays title. Therefore **warm-resume acceptance still fails through this remote route**; its cause is not established as an app crash. The first attempt's negative tick difference crosses different sessions and is invalid as elapsed simulation time; the checker now emits null timing comparisons for a restart. Physical suspend/resume with a saved campaign is the exact remaining observation, alongside the desktop foreground check.

A final **2.3.5** late-scene spot measurement ran 60.06s at 1920×1080 SDR: 25 assets / 1095 instances, mean interval 17.812ms, p50/p95/p99 upper bounds 17/33/33ms, peak 114.68MiB. This is a one-minute follow-up, separate from the ten-minute 2.3.4 run.

Final remote lifecycle repeat after the 2.3.5 late measurement again returned to a new title process (PID 5348 to 6588), no new managed error, completed suspend deferral, no elapsed-time comparison across sessions. The checker intentionally exits 1; this unresolved gate remains visible. The Xbox is left running the normal **2.3.5 title**, ready for New/Continue/legacy play. Its four existing personal saves match the private pre-update copies. The PC also has a normal-title activation requested with no pending validation request; foreground acceptance remains unavailable.
