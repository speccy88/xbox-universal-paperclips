# Industrial Ascent 2.3.5 — start here

This is the existing native Xbox UWP game, improved through all six playability engineering milestones and delivered for **structured human playtesting**. It is not certified release acceptance or proof of an enjoyable eight-hour campaign.

## Play on the Xbox

The current tested build is **2.3.5.0 Release x64 .NET Native with validation scenes**, using the unchanged PaperclipsXbox.Validation identity and CN=PaperclipsDevelopment publisher. Start Universal Paperclips from Dev Home. Choose **New campaign** for the empty plot, **Continue campaign** for the separate campaign save, or **Original paperclip factory** for the preserved original game.

A new campaign archives an existing campaign first. Nothing silently converts or deletes the original game. Temporary preview scenes say **progress is not saved**. Leave them via Menu → Return to title before normal play. Creating a real campaign is a separate explicit action. The pre-takeover checkpoint remains accessible from real Options.

X chooses a management action; A repeats personal work and never buys the selected machine. LB/RB changes available menus. B backs out or tucks a window away. Y explains; Menu always pauses and opens real options, even during the ending. Production, stock, cash and cashflow remain visible. Read the illustrated [game tutorial](README.md).

## What improved

- A small guided opening and production-based discovery, with useful work plans, selling and plain EN/FR objectives.
- Actual bottleneck explanations, bounded reputation-linked customers, volume/precision/integrated production choices and practical powered commissioning.
- Stock/purchasing/sales plans, saved shifts, maintenance priorities/caps, cash protection, decision finance and paid recovery work.
- Persistent named workers, earned skills/contributions, actual commuting/deliveries, distinctive machinery, original audio and state-driven activity in the floating noir world.
- Useful validated AI proposals, explicit delegated domains/history, gradual displacement, real isolation/recall/withdrawal, protected checkpoint, finite regional expansion and always-accessible real controls.
- Corrected Release dependency metadata, isolated save/recovery/relaunch checks, device recreation, final regression/policy evidence and a reproducible playtest procedure.

## Install from this ZIP elsewhere

The root `package/` contains the signed Release MSIX and its Microsoft x64 dependencies. On an authorized Xbox in Developer Mode, open its Device Portal → Apps → install/update and select the MSIX plus the three files under `package/Dependencies/x64`. Preserve existing saves; update the same identity, do not uninstall. Keep the console's existing authentication. A deployment-accepted response is not success: verify installed version, launch and the screen.

For Windows development, enable Developer Mode and use the supplied `scripts/Install-Local.ps1 -Configuration Release` from PowerShell. It extracts a fresh layout with Windows SDK MakeAppx, registers it and uses existing/supplied frameworks. `scripts/Launch-Local.ps1` activates the package identity. The current developer certificate is not a globally trusted distribution certificate; no key is provided and no script changes global trust. Keep the app visible for desktop validation. See the exact current desktop limitation in the validation report.

`package/debug-fallback/` includes the signed, freshly compiled Debug package and dependencies. The Debug route was executed on PC/Xbox in the prior 2.3.2 increment; final 2.3.5 Debug is compilation evidence only. Release is the final console-tested package. Do not install both simultaneously or treat the fallback as retail certification.

## Evidence and next step

Read [PLAYTEST_VALIDATION.md](docs/PLAYTEST_VALIDATION.md) for exact builds, 137 passing core checks, three first-hour strategies, six complete seeded campaigns with autonomous continuation, packaged observations, performance and remaining limits. Automated times are not human pacing. The broad 8–12-hour target remains unproven. Warm resume (the remote test restarted to title), physical controller/reconnect, TV/audio, desktop foreground/resize and newcomer/full-campaign observations remain separate acceptance work.

Use [PLAYTEST_GUIDE.md](docs/PLAYTEST_GUIDE.md) and its blank notes CSV. Nobody has been recruited or contacted; no human feedback is claimed. The next step is several observed newcomer sessions and physical input/display checks, then revisions based on what actually confuses or tires players.

## Contents and reproduction

- [HANDOFF.md](docs/HANDOFF.md): milestone results, known limitations and exact next work.
- [CONTENT_SCOPE.md](docs/CONTENT_SCOPE.md): supported technologies and deliberate abstractions.
- [ASCENT_DEVELOPMENT.md](docs/ASCENT_DEVELOPMENT.md): builds, save-safe deployment, validation and packaging.
- [IMPLEMENTATION_REQUEST.md](docs/IMPLEMENTATION_REQUEST.md), [PLAYABILITY_REQUEST.md](docs/PLAYABILITY_REQUEST.md), AGENTS.md and `workflow/`: original campaign request, current six-milestone scope, standing screenshot rule and the user-owned Xbox skill snapshot.
- [ATTRIBUTION.md](docs/ATTRIBUTION.md): permitted assets and provenance.

Source/content/scripts/tests and current/historical evidence are included. `reproduce/from-baseline.patch` and `reproduce/commits.txt` reproduce changes from **5b3e7469d35402e366beda3572a8ff9882ac9cd8**. `HANDOFF_MANIFEST.json` records the exact ending commit, private feature branch, package configuration and checksums of every other entry. Historical earlier baselines remain documented in Git and their reports.

The ZIP contains no private signing keys, credentials or personal saves. Original procedural/packaged test fixtures are labeled and not personal progress. Rebuilding requires Visual Studio/UWP tools, Windows SDK and NuGet restore; toolchains are not bundled. Development signing elsewhere requires your own authorized matching-publisher certificate.
