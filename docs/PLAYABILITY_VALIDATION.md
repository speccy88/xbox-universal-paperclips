# Playability checkpoint 2.3.0 — 2026-10-08

This is the first connected engineering increment toward the six-milestone playability goal. It is not completion of that goal or evidence of human enjoyment.

Starting commit: `5b3e7469d35402e366beda3572a8ff9882ac9cd8`, clean `codex/industrial-ascent` tree. Package identity and publisher are unchanged. Commit containing this report identifies the checkpoint.

## Implemented

- Preserve the three-choice opening and the first paperclip lesson. After starting production, an explanation distinguishes missing supply, incoming delivery, transport congestion, disconnected road, staffing, power, full buffers, repairs and paused work. Available menu routes preserve gradual discovery.
- Optional saved stock plans after the first assisted work: existing materials, bounded purchasing, then automatic sales after workshop organization. Factory-wide stock plus queued batches sets the target; processing still requires local inputs, capacity, workers and power. Manual orders suspend the plan; stopping a machine keeps it stopped.
- Per-site purchasing caps persist across edits. Plans protect maintenance cash plus at least $5 or five minutes of current wages. They retain customer promises and cannot bypass isolation or takeover permissions. PLC repeat and stock plans are mutually exclusive.
- Dispatch protects active input buffers, generator fuel and queued repair parts instead of stealing them for another line.
- Precision hook contracts require quality 94; inspection adds quality at a processing-speed cost. An industrial wire-mill customer buys rod. Reputation now affects bounded market demand (70–120% at reputation 0–100, before existing variation). Accepted contracts retain their agreed terms.
- Bilingual production-path comparisons and simple finance explanation separate paid incoming inventory, expected wages, reserve and unearned customer promises.
- Commissioning DC drives now requires three completed **powered drawing** batches. Recovered wire cannot masquerade as industrial production.
- Optional playability revision 2 retains campaign version 2, old unlocked eras and factory contents. Missing historical batch/customer counts start at zero, not invented totals. Original bytes are archived before migration. Existing saves receive no enabled plans. An unfinished DC-drive milestone needs a fresh powered demonstration if its earlier history was not recorded.

## Fresh executions

`scripts/Test.ps1`: **34 legacy + 84 campaign checks passed, zero failures**. Eleven added checks cover stock targets, partial processing/load equivalence, purchasing caps and reserve, manual override, pause, promise protection, central permissions, migration, input-buffer protection, diagnosis, reputation, inspection and powered commissioning. Baseline was 34 + 73; earlier reports remain historical.

`scripts/Build.ps1 -Configuration Debug`: native renderer and C#/XAML x64 UWP build succeeded. Signed using the existing current-user development certificate; no key exported.

`dotnet run --project Ascent.Tests -c Release -- --first-hour artifacts/playability-first-hour`: three seeded, one-hour engineering routes completed. All begin with the visible guided workshop route, without injected resources. Thereafter a command policy uses stock plans and selects production. The harness is not a novice and accepts contracts only when delivery stock is already available.

| Seed / route | DC-drive capability | Cash at one hour | Customer deliveries | Accepted policy commands after workshop |
|---|---:|---:|---:|---:|
| 17 / volume | 24:06 | $2,153.42 | 6 | 94 |
| 29 / precision | 30:00 | $1,744.19 | 16 | 133 |
| 103 / integrated | 24:06 | $131.47 | 6 | 173 |

Guided first feature: 4:58. Workshop: 9:21, 35 accepted management choices. The earlier active-opening policy also still passes at 4:50. These are capability-based outcomes, not forced timers. First-hour commands exclude plan-generated actions; configured-line idle time is not player boredom. See the raw CSV and method in `evidence/playability-2.3.0/`.

`dotnet run --project Ascent.Tests -c Release -- --campaign artifacts/playability-campaign`: existing import (seed 11), integrated (29), conservative (103) policies reached phase 6 at **5:02:00, 5:57:30, 5:04:10** respectively. Each continued autonomously for another hour, with retired human workers, live robotic repair and additional paperclip output (35,200 / 35,400 / 36,000). Conservation assertions passed. These harnesses do not enforce guided tab discovery and are distinct from the guided opening. The **8–12-hour target is not established**; costs and waits were not inflated to fake it.

## Devices and integrated UI

- Four existing Xbox files and four existing PC files were copied into ignored private backup folders before replacement. Xbox was suspended to flush the existing session before backup. PC backup covers the saved files on disk. Personal files are excluded from source and deliverables.
- **Installation:** 2.3.0.0 Debug installed on the Xbox Series X through the existing Device Portal route. PC package registration succeeded using `Install-Local.ps1`.
- **Launch:** current-version Xbox telemetry and actual captures demonstrate launch. PC wrote current-version in-app routing results after launch. PC performance telemetry was stale and was excluded from this checkpoint's evidence.
- **Automated UI:** six existing in-app PC routing checks passed: docked activation consumption, selection preservation, visible modals, options pause, modal acceptance isolation and persistent metrics. These call the real routing methods, not a physical controller.
- **Visual inspection:** actual 1920×1080 Xbox opening, developed docked factory French plan-menu and English diagnosis captures. The new menu fits the floating panel with crisp opaque text and readable controls. Save-disabled previews are visibly labeled. Each capture runner compared the four existing saves before/after; unchanged.
- Short Xbox medium samples: approximately 17.7 ms mean presentation interval, 1.5 ms mean CPU submission, 1.7 ms submission p95, approximately 115 MiB app memory under a 1 GiB reported budget. These are short samples, not sustained console acceptance or GPU timing. Output remains SDR.

## Still required for the active goal

Complete staffing/maintenance presets, richer exception handling and investment consequences; deliberate setback policies and middle-game tradeoff assessment; persistent early-worker histories, rewarding event feedback, state-driven world/audio improvements; actionable AI assistance and stronger displacement/ending staging. Exercise all new controls through packaged interaction, lifecycle, save/relaunch, accessibility, small/medium/late sustained performance, and investigate the Release dependency mismatch. Complete newcomer playtest materials and the final self-contained ZIP.

Physical controller/TV behavior, listening feedback, newcomer comprehension, voluntary continuation and an 8–12-hour human campaign remain unobserved. No human testers were contacted or recruited.
