# Direct opening — 2.4.2

Starting commit: **ddf3bb27341c5822517aa598e498cb33e813f014** (2.3.5). Continued the existing private `codex/industrial-ascent` branch and its native UWP/D3D11 implementation. The ending commit is recorded in the delivered ZIP manifest. No default merge, publication, force-push, identity change or personal-save conversion.

## Implemented

- New campaigns start with one explicit 2 kg spool, no cash or employees. A/click makes one clip immediately per press, with no work-order timer. New controls have original icons and short labels; optional Y help remains.
- $4 buys a 1,000-clip spool immediately at the counter. Automatic retail exchanges real goods for finite-demand sales. Four paid counter appliances add 1 clip/s each, consume local wire and incur electricity costs. Their count, throughput, empty-wire state and world mechanisms are visible.
- A workshop kit connects this opening to existing industrial progression. Hiring assigns the operator directly, starts staple orders and a saved plan, and exposes Production immediately. Arrival, completed batch counts, actual wages, local transport, inputs and processing remain simulated. A met stock target is distinguished from unconfigured work. Replacing staff preserves existing plans and reserved recipes.
- Old campaign and original-game saves remain playable with their earlier rules. The new behavior is opt-in through New campaign, which archives existing progress. Added fields default to inactive for older saves; no silent economy migration.
- The founder is positioned beside the new counter devices. Automated clipper activity no longer falsely animates the founder as its operator. Manual presses have immediate sound/flash feedback and a short work pose. Sound/motion preferences remain effective.

## Fresh tests and builds

`./scripts/Test.ps1`: **34 legacy + 113 campaign = 147 passed**. Ten added checks cover immediate 1,000-press production, cash/material conservation, wire purchase, automatic output/input exhaustion, partial-cycle save equivalence, pause, bounded retail, explicit emergency credit/repayment, old-save behavior, safe staff replacement and three seeded routes. The retained tests exercise input ownership, policies, queues, transport, energy, repair, permissions and ending controls.

Three direct-opening policies (seeds 11, 29, 103) use only 120 personal presses in the first minute and ordinary validated purchases. They reach a clipper at 42 seconds, workshop construction at 18:17, operator at 18:41 and electricity at 26:01. Seed 41 generated the packaged previews through the same route. This conservative policy stops manual clicking after one minute; these are simulated times, not human timing, enjoyment evidence or an optimal route. No debug cash/material gifts are used by that route. Earlier full-campaign runs remain historical in PLAYTEST_VALIDATION.md; they were not relabeled as new full-campaign playtests.

Both `Build.ps1 -Configuration Debug` and `Build.ps1 -Configuration Release -ValidationScenes` were executed for the final version. Release retains the scoped existing .NET Native dependency correction and original package identity/publisher. Existing certificate signing is used; private keys are excluded. Framework FTP warnings ILT0003/ILT0005 remain; the game does not use that path. Package dependency inspection and current runtime evidence are under `evidence/direct-2.4.2`.

## Console and desktop observations

Xbox Series X Dev Mode, OS 10.0.26100.9438; 1920×1080 SDR target, normal quality. Actual packaged scenes are captured through Device Portal, never mockups. Preview fixtures are save-disabled and labeled on screen. The opening fixtures came from the direct route; the developed-city fixture is a representative validation setup, not an 18-minute player achievement.

Initial 2.4.0 input checks found a first-press focus rebuild. Fixed initial guide observation; 2.4.1 passes all eight direct routing checks. Same-version replacement of changed 2.4.0 contents was rejected by Xbox (0x80073CFB); the version was incremented instead of uninstalling. Visual inspection of 2.4.1 then caught founder/machine overlap; 2.4.2 corrects that representation. Intermediate evidence retains its real version labels.

The **2.4.1** integrated suite passed 17 preview scenes, eight new direct-routing checks, 19 retained desktop/operations/ending routing checks, and eight storage/device-recreation/relaunch checks. That suite is retained under `evidence/direct-2.4.1`. It predates only the final founder placement, worker-card wording and camera-button layout adjustments. The final **2.4.2** pass completed seven scenes (immediate input checks, opening EN/FR, autoclipper, workshop EN/FR and developed/docked factory). All eight in-app direct-input checks pass, including no-tick production, stable focus, immediate wire purchase, reveal-only docking, pause, modal/detail isolation and save roundtrip. Inspected actual opening, autoclipper, workshop/French and developed captures. README uses the final opening and developed Xbox captures. Personal save hashes remained unchanged in every preview.

Windows 2.4.1 and final 2.4.2 installation/registration and activation succeeded, but its telemetry remained from 2.3.5; fresh foreground validation failed the version/scene check. This is not a successful PC launch claim. Current PC evidence is kept separately. Four personal save files were privately backed up on each device before the update; final hashes are compared without publishing their content.

## Final runtime spot check

The live autoclipper panel ran for 120.0 seconds at 1920×1080 SDR: mean presentation callback interval 17.793 ms; p95 ≤ 32 ms; p99 ≤ 33 ms. Sampled app memory ranged from 115.7 to 117.9 MiB against the reported 1,024 MiB UWP budget. These are callback/CPU and sampled memory measurements, not GPU/scanout timings or an unlimited-duration leak test. Final short developed-world capture contains 16 assets and 817 instances. Earlier 2.3.4 large-world sustained runs remain historical, not freshly rerun here.

The console is returned to its normal 2.4.2 title after previews. Both devices’ four existing personal files match the private pre-update backups. No personal data is included in the handoff.

## Reproduce the checks

```powershell
./scripts/Test.ps1
& 'C:/Program Files/dotnet/dotnet.exe' run --project Ascent.Tests -c Release -- --direct-opening artifacts/direct-reproduction
./scripts/Build.ps1 -Configuration Debug
./scripts/Build.ps1 -Configuration Release -ValidationScenes
python scripts/Validate-XboxSuite.py --host <authorized-console> --output artifacts/direct-console --opening-only
python scripts/Validate-Xbox.py --host <authorized-console> --version 2.4.2.0 --scene direct-auto --output artifacts/direct-console
python scripts/Measure-Xbox.py --host <authorized-console> --scene direct-auto --seconds 120 --output artifacts/direct-console
```

Sign/install the produced package using the documented existing workflow before requesting console scenes; never uninstall to bypass version checks. Windows checks used `Install-Local.ps1 -Configuration Release -NoLaunch` then `Validate-PC.ps1 -Scenes @('direct-controls')`; fresh foreground evidence remains blocked as recorded above. In-app routing calls exercise the page, not a physical controller.

## Limits and next observation

This is a focused opening revision prompted by actual owner criticism; it is not proof that the full game is now enjoyable. Newcomer sessions, physical controller/keyboard/mouse feel, TV-distance reading, audio listening, reconnect and full human campaign pacing remain unobserved. The prior remote warm-resume limitation remains open. Automation cannot establish those outcomes.

The counter appliances deliberately omit industrial wear/repair and use a small purchased retail supply. Later machines retain the existing industrial utility/maintenance model. Retail demand remains finite. The $4 emergency spool is an explicit loan with interest and repayment, not a free resource. Detailed industrial menus still require evaluation for novice comprehension.

Next useful step: start New campaign, try making clips, buying wire and an autoclipper without reading a guide, then assess whether the first workshop employee’s visible job and output make sense. The previous campaign is archived, not erased. Use the updated PLAYTEST_GUIDE.md to record assistance, confusion and voluntary interest. Nobody has been contacted or recruited.
