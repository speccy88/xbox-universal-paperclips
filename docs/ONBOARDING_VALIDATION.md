# Onboarding and readable desktop windows — 2.1.1

Execution date: **2026-10-08**. This report covers the user's request for gradual discovery, larger readable text and staggered grayscale desktop windows. Earlier campaign results remain historical in [ASCENT_VALIDATION.md](ASCENT_VALIDATION.md).

## Baseline and implemented scope

Started at **75e535f5d2952276717ef3bb25c5ca35bef79dde**, on the clean `codex/industrial-ascent` branch of the existing private repository. Kept the UWP/C# simulation, native Direct3D 11 renderer, package identity/publisher, original game, controller input owner and separate saves. No repository visibility, authentication, firewall or signing-trust settings were changed.

- Three starting actions in one management menu: collect wire, make 250 clips, sell available clips. Orders continue without repeated pressing.
- Production-based discovery: 1,250 clips plus a sale opens Build. The completed bench introduces People; an assigned helper introduces Production; demonstrated bench work introduces the next invention. Shop, deliveries, electricity, maintenance and automation follow practical milestones. A newly earned menu must be visited before another is introduced.
- A persistent plain-language goal and progress indicator. Early construction suggests a connected nearby plot and confirms the actual material/cash cost. The first production lesson offers clips before introducing other products. Sales show finite available quantity and an actual quality-adjusted price.
- Advanced financial/drive/research controls stay out of early lessons. Options can expose the full management view without erasing guide progress. Options/pause/exit remain separate from fictional takeover permissions.
- Native 1920×1080 UI coordinates; 40 px action text, 72 px key numbers and 28 px explanations. Pixel headings/actions plus easy-reading body text by default, with an all-pixel option. Black title bars, offset windows, double borders, about 94% background opacity and opaque text. Finer one-pixel world dithering; camera framing places the early workshop beside the menus. The existing lower-quality 720p world option remains available. **No 4K claim.**
- Optional versioned guide fields preserve progress. Old campaigns enter their earned stage without replacing cash, inventory, layout or workers. `CampaignStore` copies the exact old file to a permanent `pre-guided-…` archive before returning a migrated state. Original-mode files are untouched.

Implementation commit: **208db5a73dde32dd42c85d35ae1044a08ff56657**. The ZIP manifest records the exact handoff ending commit, including these evidence files.

## Checks actually executed

| Check | Result and evidence |
| --- | --- |
| `scripts/Test.ps1` | **34 original + 56 campaign = 90 passed, 0 failed**. [Full output](evidence/onboarding-2.1.1/tests-2.1.1.txt). Nine new checks cover opening actions, meaningful unlocks, one-at-a-time discovery, saved acknowledgements, earned-stage migration, deferred controls, first production selection, bounded sales, price quotes and the connected workshop route. |
| Guided UI-command policy | First feature **298 active seconds (4:58)**; completed workshop **541 seconds (9:01)**; **34 management choices**, final cash $14.79. Every used action was exposed by the relevant guided menu; no cash/material grants or hidden commands. Embedded in the test output. `--onboarding` also generated the packaged opening/workbench/workshop snapshots. |
| `scripts/Build.ps1 -Configuration Debug` | Final x64 UWP app, XAML, native D3D11 component and MSIX built successfully. [Output](evidence/onboarding-2.1.1/build-2.1.1.txt). An initial Canvas.Bottom XAML error was corrected before this final build. |
| Signing/dependencies | Existing matching development certificate signed the MSIX, no key export. All required Debug dependencies supplied. [Signing](evidence/onboarding-2.1.1/sign-2.1.1.txt), [manifest inspection](evidence/onboarding-2.1.1/package-dependencies-2.1.1.txt). Signature presence is not trusted-root verification; `/pa` was not rerun. |
| PC registration | `Install-Local.ps1 -NoLaunch` registered final **2.1.1.0** from its packaged layout. A process launched, but a fresh interactive PC scene was **not confirmed**. See limitation below. |
| Xbox installation and launch | Device Portal installed final **2.1.1.0**. Actual rendered scenes, current telemetry and visible title version confirmed launch independently of upload/install acceptance. |
| Xbox bilingual/scaled scenes | Captured and visually inspected English/French opening, first workshop, French medium factory and enlarged pictographic tree, plus endgame. The three opening actions fit together in both languages; goals, accented text and card labels are readable in the captured 1080p images. These are scripted snapshots, not human/controller playtests. |
| Save preservation | All four existing legacy/campaign primary/backup files remained byte-identical to their pre-update copies across installation and read-only tests. [Evidence](evidence/onboarding-2.1.1/xbox-install-and-preservation.json). Private backups stay in ignored local artifacts, outside Git/ZIP. |
| Normal title restored | Console left on the ordinary **2.1.1** title, with the user's French preference retained, rather than an unsaved test scene. [Title](evidence/onboarding-2.1.1/xbox-title.png). |

## Actual console captures

[English opening](evidence/onboarding-2.1.1/xbox-opening.png), [French opening](evidence/onboarding-2.1.1/xbox-opening-fr.png), [first workshop](evidence/onboarding-2.1.1/xbox-workshop.png), [French industrial scene](evidence/onboarding-2.1.1/xbox-medium-fr.png), [French technology tree](evidence/onboarding-2.1.1/xbox-technology-fr.png), [ending](evidence/onboarding-2.1.1/xbox-endgame.png).

Each validation scene loads packaged simulation data into a save-disabled session and is visibly labelled as a preview. Debug scene requests are explicitly allowlisted; arbitrary paths cannot be supplied. Temporary validation language changes do not rewrite user language preferences.

The Xbox Series X remained in Developer Mode with the same 1,024 MiB reported UWP memory limit, normal graphics and 1920×1080 screenshots. These are short 300-sample measurements, **not** sustained GPU frame-time guarantees or physical controller latency measurements.

| Scene | Assets | Mean presentation interval (ms) | CPU submission p95 (ms) | App memory (MiB) |
| --- | ---: | ---: | ---: | ---: |
| Opening English | 1 | 16.741 | 1.204 | 73.0 |
| Opening French | 1 | 16.740 | 1.168 | 72.7 |
| Workshop | 3 | 16.740 | 1.260 | 75.0 |
| Medium French | 16 | 16.684 | 1.299 | 75.5 |
| Technology French | 16 | 16.740 | 1.316 | 88.3 |
| Endgame | 23 | 16.852 | 1.379 | 75.6 |

Raw timestamped telemetry and per-scene save-protection results accompany these captures in `evidence/onboarding-2.1.1/`.

## Limits and next acceptance work

- The new guided opening has **not** been played by a first-time teen or adult tester. 4:58/9:01 describe an efficient automated policy, not guaranteed human timings or a proven enjoyable campaign.
- Physical D-pad/stick navigation, A-versus-X, reconnect, scrolling, couch-distance text, sound and save/relaunch need a human pass. Existing automated input/lifecycle checks passed; they are not substitutes for those observations.
- PC native capture/input failed with stale window bindings followed by **“foreground window did not report a process id.”** The final process existed but reported `Responding=False`; no fresh final-version telemetry was written. A prior 2.0.6 process hang was recorded during the update attempt. No current crash explanation was established. Do not label PC interaction or PC launch acceptance as passed; inspect with the user at the desktop. The displayed console evidence is unaffected.
- Codec migration is tested; the new permanent archive-on-load path was compiled, but not exercised against the user's real campaign during these read-only checks. Existing user progress was deliberately preserved for them to continue.
- Full campaign pacing, late-game onboarding, richer 3D assets, full technology effects and the broader milestone acceptance remain unfinished as described in [HANDOFF.md](HANDOFF.md). Historical accelerated completion times of 5h01–5h57 were **not rerun** for this presentation update and remain below the 8–12-hour target.
- Release .NET Native dependency/deployment mismatch and the previously recorded Xbox resume endpoint issue remain unresolved; no new Release build or resume acceptance is claimed.
