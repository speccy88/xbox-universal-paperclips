# Active decisions and clear metrics — 2.1.4

Execution date: **2026-10-08**. This update implements the request to keep the player making useful choices while work runs and show production, stock, cash and cash flow without overwhelming the opening. The full 8–12-hour campaign acceptance target remains unfinished; see [HANDOFF.md](HANDOFF.md).

## Baseline and implementation

Started from clean commit **27b63f1972b84c9ff0488e718ced569f3988c0b7**, continuing `codex/industrial-ascent` in the same private GitHub repository. Original campaign baseline remains **7a22917a86bc06176b4a1a5edc43dd497c40718f**. No framework, package identity/publisher, security setting, repository visibility or legacy save changed.

- **9c44b178ca445db64432c3ac6f4639e45c426e3b**: core planning, measured activity, customer choices and automated checks.
- **e42015c5cc086344680740655f9526d993c4b720**: integrated bilingual dashboard/customer presentation and intermediate 2.1.2 package.
- **b19df0f412de0e074e910cf0e759b5d7dbbaba2a**: intermediate 2.1.3 observer instructions. The first width limit did not cure the clipping seen on Xbox.
- **d8d2474d57da8a0bd7b64548e7a324bb93a64b8f**: final **2.1.4.0**, explicit finite text width and disabled horizontal scrolling. The actual final Xbox ending capture shows the complete labels.
- Documentation/evidence commit and exact handoff ending commit are recorded by `HANDOFF_MANIFEST.json` in the ZIP. No force-push or history overwrite.

The opening still has three choices and one tab. Personal jobs now accept a next plan while working: preserve the current reserved batch, its inputs, cost and elapsed work; finish it; replace only unstarted work. Repeated planning cannot create a second founder or extra resources. Subcontract labor also finishes its earned interval before switching. Construction continues to occupy personal labor.

**Sell / customers** opens ordinary management choices while simulation continues. Quick sales provide cash immediately; the nearby shop and distributor pay premiums for bounded orders with deadlines. No customer pays upfront. Early quick sales retain promised stock, and a delivery control shows available/required quantity, payment and remaining time. A short contract can recur only after its saved demand cooldown; ordinary contracts retain the existing market-window limit. Confirmation dialogs pause normally.

The dashboard shows four figures: completed clips in the last 60 active seconds, ready yard stock, cash available, and actual money-in minus money-out over the last 60 active seconds. It never estimates output from nominal machine speed. Cash flow includes operating, investing and financing flows; it is explicitly distinguished from profit in Y/F1 help. State stores a bounded quarter-second sample history and next personal plan. Pause/offline time produces no samples. Old campaign saves retain their world, partial jobs, cash and identity while starting an honest empty measurement window. Permanent pre-upgrade archives and the original mode's separate files are retained.

## Executed tests and builds

| Check | Observation |
| --- | --- |
| Baseline `scripts/Test.ps1` before editing | **34 original + 56 campaign = 90 passed** in this session, consistent with the separately retained historical evidence. |
| Updated `scripts/Test.ps1` | **34 original + 70 campaign = 104 passed, 0 failed**. [Full output](evidence/active-play-2.1.2/tests.txt). Executed against the final core; the subsequent 2.1.4 change was presentation text/wrapping and versioning only. |
| New coverage | Replanning with reserved output and exact save/load continuation; subcontract boundaries; one founder during construction; actual output/stock/cash; 60-second expiry; pause; loans versus profit; bounded history; old-save migration; invalid state rejection; customer cooldown, deadline, quality and stock protection; AI authority; three active opening policies. Existing input, physics/economy, workforce, power, logistics, research, maintenance, accounting and autonomy tests remain. |
| Guided workshop policy | Unchanged practical route: first feature 298 s, workshop 541 s, 34 management commands, ending cash $14.79. No grants or hidden commands. |
| Active opening policies, seeds 17/29/103 | Each reached first feature at **290 s (4:50)** with **34 useful commands**, **17.75 s** longest gap between commands, cash $73.92 and 2.4 kg sold. The early deterministic recipes naturally give equal results; this is not a broad balance survey. |
| Snapshot generation | `dotnet run --project Ascent.Tests -c Release -- --active-opening artifacts/active-opening` generated the packaged `active-work.json`. It is a scripted zero-start campaign, never a personal save. |
| Debug builds | `scripts/Build.ps1 -Configuration Debug` succeeded for intermediate 2.1.2, intermediate 2.1.3 and final 2.1.4, including C#, XAML, native D3D11 DLL and x64 MSIX. [Final output](evidence/active-play-2.1.4/build.txt). No Release build/deployment run. |
| Signing/dependencies | Final package signed with the existing matching development certificate, without key export. [Signing](evidence/active-play-2.1.4/sign.txt), [dependency manifests](evidence/active-play-2.1.4/dependencies.txt). All declared Debug dependencies are supplied. Signature presence does not prove trusted-root validation; `/pa` was not rerun. |

The first policy assertion exposed a longer initial gap when a customer was booked before any stock existed. The policy was changed to book at 50 ready clips, a meaningful choice already offered by the game; it does not grant resources or shorten recipe times. The final bound is measured, not forced through a timer. There is no claim that a human has played or enjoyed this loop, or that every later chapter is free of waiting.

## PC and console observations

Intermediate 2.1.2 was registered from the packaged layout, launched on PC, reported **Responding=True**, and wrote fresh active-work rendering telemetry. [PC evidence](evidence/active-play-2.1.2/pc-validation.json), [telemetry](evidence/active-play-2.1.2/pc-performance.json). This differs from the prior 2.1.1 unresponsive process. Native window capture still failed after fresh selection with **“foreground window did not report a process id.”** No root cause was established and no interactive PC validation is claimed.

Final 2.1.4 was also registered and launched through the existing app identity. Final PC telemetry and preservation results accompany the final console evidence. A responding process/render loop is not proof of a correct visible PC layout or keyboard/mouse behavior.

On the user's **Xbox Series X in Developer Mode**, the intermediate and final Debug updates installed through the established Device Portal route without uninstalling. Actual rendered screenshots, versioned telemetry and the normal title independently verify launch. Tests use explicitly read-only packaged scenes; language overrides do not modify the user's preference. Primary/backup original and campaign files are compared byte-for-byte with private pre-update copies. The private backups are excluded from Git and the ZIP.

Intermediate captures: [active opening](evidence/active-play-2.1.2/xbox-active-work.png), [French customer delivery](evidence/active-play-2.1.2/xbox-customers-fr.png), [French empty opening](evidence/active-play-2.1.2/xbox-opening-fr.png), [French medium factory](evidence/active-play-2.1.2/xbox-medium-fr.png), [endgame before the label fix](evidence/active-play-2.1.2/xbox-endgame.png). Final screenshots and telemetry are in `evidence/active-play-2.1.4/`; the final endgame supersedes the clipped intermediate capture.

Final captures: [active opening](evidence/active-play-2.1.4/xbox-active-work.png), [French customer menu](evidence/active-play-2.1.4/xbox-customers-fr.png), [observer ending](evidence/active-play-2.1.4/xbox-endgame.png), [normal title](evidence/active-play-2.1.4/xbox-title.png). [Installation/save protection](evidence/active-play-2.1.4/xbox-install-preservation.json) records all four existing files unchanged after the final update and scenes. The console is left on the normal title with the stored French preference. Final [PC results](evidence/active-play-2.1.4/pc-validation.json) likewise show all four saved files unchanged, but the PC remains in the clearly marked unsaved preview because native interaction could not be verified.

The four headline metrics and all three opening controls fit in the inspected English/French views. Customer stock versus surplus and deadline text are readable in the captured 1080p layout. The final observer screen explains fictional loss of authority while retaining the real Menu/Options controls. These are visual inspections of running software, not physical-controller or couch-distance observations.

Measurements use 300 presentation samples at normal Xbox quality with a **1,024 MiB reported UWP memory limit**. Intermediate small/medium/endgame scenes used roughly 73–76 MiB and mean presentation intervals of 16.74–16.85 ms. These short CPU/submission and presentation samples are not sustained GPU timing or a guaranteed 60 FPS claim. Final measurements are reported verbatim in their versioned JSON files.

| Final Xbox scene | Assets | Mean presentation interval | CPU submission p95 | App memory |
| --- | ---: | ---: | ---: | ---: |
| Active opening | 1 | 16.740 ms | 1.136 ms | 73.1 MiB |
| Customers, French | 1 | 16.796 ms | 1.168 ms | 72.8 MiB |
| Ending | 23 | 16.795 ms | 1.374 ms | 76.7 MiB |

## Remaining acceptance work

- A person still needs to test controller navigation/reconnect, A versus X, customer confirmations, menu scrolling, save/relaunch, sound and TV-distance readability. Existing automated input checks are not physical input acceptance.
- The new archive-on-load path compiles; codec migration/partial-state tests pass. Read-only console tests intentionally did not migrate or overwrite the user's real save, so actual permanent archive creation on that real save remains unobserved.
- Full-campaign policies were not rerun. Historical 5h01–5h57 simulated completions remain below the 8–12-hour target. Human/teen pacing, late-game workload, deeper city systems, technology effects and cinematic polish remain open in the milestone handoff.
- The Release .NET Native dependency mismatch and historical Xbox generic resume-endpoint failure remain unresolved. No new Release or resume acceptance is claimed.
- Current production/stock headline metrics focus on the iconic paperclip line; other products use their site menus and financial reports. A later configurable dashboard can extend this without making the opening denser.

This completes the requested active-opening/dashboard increment within the existing playable campaign. It does not complete milestones A–G's broader release acceptance.
