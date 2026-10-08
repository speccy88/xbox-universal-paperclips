# Engineering playtest build — 2.3.4

Date: 2026-10-08. Starting commit **5b3e7469d35402e366beda3572a8ff9882ac9cd8**, clean `codex/industrial-ascent`. Continued the existing C#/XAML Xbox UWP and D3D11 project. Incremental pushed implementations: `1c1f441`, `530df75`, `c5b3dad`; final commit is recorded by the handoff ZIP manifest and Git history. This report distinguishes engineering observations from human acceptance.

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

At this implementation commit the final UI suite, small and medium console measurements are complete; low-quality/late-world collection and final evidence packaging are still running. The final evidence appendix records completion separately.

Final evidence resides under `docs/evidence/playtest-2.3.4/`. Intermediate 2.3.3 captures are explicitly intermediate and are not the README's current screenshots. Portal update acceptance, installed identity, actual launched configuration/renderer telemetry and captures are separate evidence.

Save validation uses the real CampaignStore in a dedicated `AscentValidation` folder: two saves, rotation, intentionally corrupted test primary, recovery, archived pre-migration bytes, read-only refusal and separate relaunch with exact state/no offline advancement. It never corrupts a personal file. Console capture scripts compare four existing personal save hashes before/after every preview. Private backups are in ignored artifacts and excluded from the ZIP. Legacy slots remain separate. Explicit D3D device recreation is exercised; an actual forced driver removal was not performed.

In-app route tests invoke the actual page handlers for docking/reveal, selection, A/X/modal isolation, policies/manual overrides, pause, ending rejection, available real controls and report/credits. They are **not physical controller events**. Final platform-specific outcomes and performance are listed in the evidence appendix below after execution.

## External acceptance still required

No fresh physical controller, disconnect/reconnect, TV-distance, mouse/keyboard hand operation, audio listening, newcomer/teen session or full human campaign was observed. Actual desktop foreground/resize observation is separate from package registration or automated handlers. No claims of universal fun, balanced eight-hour play, commercial certification, HDR10, guaranteed 60 FPS or a fully simulated worldwide economy are made.

Use PLAYTEST_GUIDE.md and PLAYTEST_NOTES.csv. The next useful input is an observed newcomer session plus controller/TV/audio checks and a foreground desktop run. Revise from those findings before release acceptance.
