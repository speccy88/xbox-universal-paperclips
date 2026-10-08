# Floating desktop and noir world validation — 2.2.5

Starting commit: `bd3ee15f9db5276f0a509fe49fb806632789bccd`, clean branch `codex/industrial-ascent`. Package identity/publisher remain `PaperclipsXbox.Validation` / `CN=PaperclipsDevelopment`. This increment changes presentation and input routing, not campaign recipes, balances, save schema or existing factories.

Implementation ending commit: `4cce34f3ceae7738dfb909c6e02a74679f15df7e`. A following documentation-only commit records this identity; the handoff ZIP manifest records its exact source-tree ending commit.

## Implemented

- Narrower management windows with a 4° perspective tilt, per-background translucency, restrained backing and a 180 ms reveal. B and the title-bar minus tuck management into the left edge; camera interaction also tucks it away. X/Enter/directional wake is consumed, preserving selection without issuing a purchase. A remains dedicated to personal work. Options/confirmations stay visible and retain real pause.
- Always-visible production, ready stock, cash and actual cash flow. The goal folds at the right edge; new milestones briefly expand it. Y while tucked toggles its advice. The technology tree fits below the metrics. English/French captions and opaque/reduced-motion options remain.
- Closer framing of occupied sites, 6–80 unit zoom, right-stick pan/click-to-frame, triggers, keyboard and background mouse drag/wheel. Disconnection clears camera axes. This is still a controller management game with an orthographic world.
- Shared cube and 24-segment cylinder meshes, bounded instances/culling, spools, rollers, motor fins, cabinets, cutaway industrial halls, shelving, roof equipment, window inserts and larger hard-hat workers. Stock, running machinery, crews, construction and robot activity still derive from the actual campaign state. No simulated throughput was added to make an idle machine animate.
- R16G16B16A16_FLOAT lighting, linearized albedos, cool fill/warm directional light, material roughness/specular response, 3×3 filtered cast shadows, restrained bloom and edge smoothing. The final BGRA8 SwapChainPanel is **SDR**, not HDR10 television output. Text remains a separate XAML overlay.

## Execution record

Baseline `scripts/Test.ps1` actually ran in this session: **34 original + 70 campaign checks passed**. After the changes, it ran again: **34 original + 73 campaign checks passed (107 total)**. The three added tests cover reveal-only activation, preserved manual-work/directional routing, and modal/pause access. Existing conservation, production, queues, workforce, energy, transport, research, repair, saves, input isolation and AI tests remain. The guided and three active-opening policies ran as part of that suite; the full multi-hour campaign harness was **not rerun**.

`Build.ps1 -Configuration Debug` compiled C#, XAML, native C++, five shader entry points and the x64 MSIX. One initial compile error was corrected: Page.Content shadowed the content catalog in camera framing. Subsequent builds succeeded. Each deployed increment used a higher package version and the existing certificate store key; no uninstall, identity change or private key export occurred. Dependency inspection checks the actual package identities/minimum versions against the bundled APPX files. Signing success and signature presence are recorded; trusted-root `/pa` verification was not rerun. **No Release build/deployment test was performed**; the historical .NET Native dependency mismatch remains unresolved.

Intermediate 2.2.0 proved the pipeline but looked washed out. 2.2.1 improved linear materials, cutaways and worker scale; 2.2.2 reduced excessive rough-surface specular. Intermediate 2.2.2/2.2.3 captures exposed intermittent incomplete glyphs in the compact metrics. 2.2.4 separated periodic XAML updates from CompositionTarget rendering and cached fonts, but one changing value still had an incomplete prefix in remote capture. Final **2.2.5** uses native readable metric typography and replaces each complete numeric glyph run only when its value changes. Repeated final captures show complete labels and changing values. The exact root cause of the earlier artifacts is not proven, and this is a short capture check rather than a physical TV observation.

## Final package and observed scenes

Final package: **2.2.5.0 Debug x64 UWP**, installed on Windows and the user's Xbox Series X in Developer Mode. [Build](evidence/noir-2.2.5/build.txt), [signing](evidence/noir-2.2.5/sign.txt), [dependency inspection](evidence/noir-2.2.5/dependencies.json), [console installation](evidence/noir-2.2.5/installation.json) and [107-test output](evidence/noir-2.2.5/tests.txt) are retained. The baseline and final suites were executed here; other campaign reports remain historical.

The final Xbox scene sequence was `medium-docked`, `active-work`, `medium-fr`, `customers-fr`, `technology-fr`, `medium-opaque`, `medium-low`, `endgame`, `desktop-controls`. Each request used `python scripts/Validate-Xbox.py --host <console-address> --version 2.2.5.0 --scene <scene> --output docs/evidence/noir-2.2.5`. The game was built with `scripts/Build.ps1 -Configuration Debug`; core/input checks used `scripts/Test.ps1`. Existing `scripts/Install-Local.ps1` and the scoped Device Portal client provided the established update route.

Inspected captures show complete English/French metric labels and values, a tilted active menu, a tucked menu, French customer and technology windows, and opaque/reduced-motion presentation. The ending snapshot renders observer controls and explicit real-Options feedback; this increment did not replay the whole takeover. The [normal title](evidence/noir-2.2.5/xbox-title.png) visibly identifies 2.2.5 after closing the save-disabled preview. Three additional `xbox-metrics-repeat-*.png` captures check changing cash digits. These remain brief remote observations, not a TV-distance or physical-controller test.

Both [PC](evidence/noir-2.2.5/pc-desktop-checks.json) and [Xbox](evidence/noir-2.2.5/xbox-desktop-checks.json) passed all six in-app routing checks. The installed PC process responded and emitted fresh [2.2.5 telemetry](evidence/noir-2.2.5/pc-performance.json), with its then-current 4:3 host rendering at 1920×1440. The UI was not visually inspected on PC. The [PC record](evidence/noir-2.2.5/pc-validation.json) and [Xbox record](evidence/noir-2.2.5/xbox-install-preservation.json) confirm all four existing legacy/campaign primary/backup files matched the private backups taken before the update, not merely the immediately preceding scene. Both previews were closed and the normal title launched.

## Measured final Xbox samples

| Scene | Assets / instances | Render target | Mean interval | CPU submit p95 | App memory |
| --- | ---: | --- | ---: | ---: | ---: |
| [active-work](evidence/noir-2.2.5/xbox-active-work-performance.json) | 1 / 43 | 1920×1080 | 17.85 ms | 1.51 ms | 114.0 MiB |
| [medium-docked](evidence/noir-2.2.5/xbox-medium-docked-performance.json) | 16 / 737 | 1920×1080 | 17.80 ms | 1.70 ms | 114.7 MiB |
| [medium-fr](evidence/noir-2.2.5/xbox-medium-fr-performance.json) | 16 / 737 | 1920×1080 | 17.85 ms | 1.74 ms | 114.8 MiB |
| [technology-fr](evidence/noir-2.2.5/xbox-technology-fr-performance.json) | 16 / 737 | 1920×1080 | 17.74 ms | 1.73 ms | 129.5 MiB |
| [medium-opaque](evidence/noir-2.2.5/xbox-medium-opaque-performance.json) | 16 / 731 | 1920×1080 | 17.80 ms | 1.69 ms | 114.8 MiB |
| [medium-low](evidence/noir-2.2.5/xbox-medium-low-performance.json) | 16 / 737 | 1280×720 | 33.37 ms | 1.68 ms | 78.7 MiB |
| [endgame](evidence/noir-2.2.5/xbox-endgame-performance.json) | 23 / 969 | 1920×1080 | 17.85 ms | 1.77 ms | 116.4 MiB |
| [desktop-controls](evidence/noir-2.2.5/xbox-desktop-controls-performance.json) | 1 / 43 | 1920×1080 | 17.80 ms | 1.49 ms | 115.1 MiB |

Normal scenes sampled approximately 56 presentations/second; low quality sampled approximately 30. CPU submission is not GPU frame time. The 60 FPS target is not met consistently in these short normal-quality samples. No sustained frame-time, device-loss or large-city stress acceptance is claimed.

## Evidence and limits

All captures are actual rendered Xbox Series X Developer Mode scenes. Packaged snapshots are clearly marked **PREVIEW — PROGRESS IS NOT SAVED**, and load through an allowlisted Debug path. They are neither concept art nor a claim of a human playthrough. Scene tests compare all four existing primary/backup legacy/campaign saves byte-for-byte. The initial private backup stays outside Git and the ZIP.

The `desktop-controls` scene invokes real page handlers to test reveal-without-command, selection retention, modal visibility, paused ticks, modal acceptance isolation and the metrics panel. This is **in-app routing automation**, not physical controller, keyboard, pointer or reconnect acceptance. Final PC evidence records actual installed version, responding process, fresh rendering telemetry, in-app checks and save comparison. Native PC visual/input capture is unavailable in this tool session; no PC screenshot acceptance is claimed.

Performance files contain 300 recent CPU submission/presentation samples and app memory under the Xbox-reported **1,024 MiB UWP limit**. They are short scene checks, not GPU timestamps, sustained performance traces or a 60 FPS guarantee. Low quality targets 30 Hz, 1280×720 and 1024² shadows; normal console quality uses 1920×1080 and 2048² shadows.

Remaining work: physical controller/reconnect and mouse/keyboard checks, TV-distance readability, sustained performance/device-loss/resize/lifecycle acceptance, HDR10 output, more distinct art and richer large-city/cinematic staging. No new audio content or campaign balancing was attempted in this increment. The previously documented 5h01–5h57 automated completions remain historical and below the 8–12-hour target; no full human campaign is claimed.
