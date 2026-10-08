# Industrial Ascent implementation handoff

Checkpoint: native UWP Debug **2.1.1.0**, original baseline `7a22917a86bc06176b4a1a5edc43dd497c40718f`, onboarding start `75e535f5d2952276717ef3bb25c5ca35bef79dde`, branch `codex/industrial-ascent`. Source was extended in place; no framework migration, package identity change, legacy-save conversion, uninstall, force-push or repository visibility change occurred.

This is substantial working implementation but **the full requested acceptance target is unfinished**. The same saved campaign connects all current eras and the ending. The missing work below must not be relabeled as completed through documentation, a long timer or a static concept image.

The 2.1.1 update adds a production-based guided opening, one-at-a-time menu discovery, much larger 1080p floating windows, easy-reading descriptions and saved guide progress. [Fresh validation](ONBOARDING_VALIDATION.md) records **90 passing checks** and actual Xbox screenshots. The guided policy reaches its first unlock at 4:58 and a workshop at 9:01. PC interaction is currently unverified due to the window-activation failure described there.

## Milestones

| Milestone | Checkpoint status | Acceptance still needed |
| --- | --- | --- |
| A — baseline and graphics proof | Baseline preserved; native UWP D3D11/XAML scene built, installed, launched and measured on PC/Xbox; console composition-scale crop fixed | Robust graphics device-loss recovery, lifecycle/resize matrix, final physical controls |
| B — complete early loop | Playable implemented loop from empty plot through recovery, hand goods, sales, bench, recruited worker and workshop; separate saves and visible sites | Guided opening implemented and automated; first-time human/teen onboarding, controller/TV walkthrough still needed |
| C — lines, products, electricity, upstream | Connected recipes, queues/changeovers, workforce, power, motors/drives and purchased/internal supplies | Rich station balancing and per-installation technology tradeoffs beyond current aggregate effects |
| D — factory city | Connected mines, metallurgy, local buffers/shipments, housing/services, staff, wear and maintenance | Editable transport networks, commuting/pollution/catchments, larger city scale, fuller work-order diagnostics |
| E — control and robotics | Practical era gates plus pictographic research tree; paid qualifications and labs; relay/PLC/supervision effects and robotic conversions | Operational computer/network/software branches, fuller reliability statistics, nonuniform control installations |
| F — autonomy and ending | Deterministic assistance/delegation/commitment/authority loss, preserved checkpoint, real resource constraints, regional kits and observer ending | More useful explainable recommendations, gradual human displacement, full remote economies and cinematic/audio staging |
| G — acceptance/polish | 90 tests passed; three zero-start policies reached ending and survived another hour; Debug package ran on console | 8–12h human pacing, physical controller/reconnect/audio, final bilingual accessibility, scale/long-run performance, Release dependencies |

## Continue in this order

1. **Complete physical acceptance first.** On the installed console exercise neutral-to-press D-pad/stick navigation, LB/RB, A versus X, modal button isolation, reconnect while holding buttons, Menu pause and returning from the ending. Listen to both soundscapes and test mute/reduced motion. Record observed results, not assumptions from unit tests. With the user at the PC, investigate the native window-activation failure and confirm actual 2.1.1 launch/input; registration and a process alone are insufficient.
2. **Strengthen the early-to-mid campaign before lengthening it.** Play a genuine first workshop, line and mine using only the visible UI. Expose margins, input shortages, staffing causes and work-order requirements more clearly. The automated policies make thousands of rapid commands; their timings do not represent a comfortable human workload. Add work policies/bulk assignment that replace these actions, then measure again.
3. **Turn optional research into real installations and alternative strategies.** `TechnologyOperations.Implemented` currently has 48 effects among 91 nodes. Make CPU/memory/storage/network choices have capacity, energy, latency, maintenance and skills consequences; connect software and local-model research to actual control capability. Do not merely sell another global speed multiplier. Keep externally purchased electronics as the documented industrial boundary. Correct prerequisite chains when playtesting exposes unnecessary historical rigidity.
4. **Deepen business and people systems.** Reputation is recorded but does not drive customer demand yet. Add customer mix, sales/procurement staffing, quality investigations, meaningful organization/HR policies, teaching capacity and career progression. Owner confidence/distributions exist, but investor objectives and financing choices are rudimentary. Accounts currently use pooled material cost and period expense for wages; improve decision explanations before adding bookkeeping complexity.
5. **Grow a recognizable city.** Expand beyond the current 60-site grid and 23-asset benchmark. Add district road and utility capacities, commuting and bounded services/pollution. Implement route-dependent capacity and readable logistics overlays. Add distinctive meshes/materials, better construction stages, worker trades, excavators, articulated robots and repair visits. Keep visuals tied to real status.
6. **Deepen reliability and autonomy.** Build a data-driven failure-mode/diagnosis library and correct availability/performance/quality denominators before showing OEE. The current two-live-generator prerequisite and powered robot depot prevent a known repair deadlock; continue long-run stress testing with failures and cash shortages. Regional expansion currently consumes real kits but does not simulate independent regional supply chains. Stage the loss of human contact at that broader scale, then finish the pullback, robots and transformed soundscape.
7. **Balance and ship only after evidence.** Current accelerated policies finish in 5h01–5h57. Build policies for several research specializations, record utilization/losses/waiting throughout, and run actual 8–12h human campaigns. Resolve the documented Release dependency mismatch, then separately build, install, launch and test Release. Re-measure final scenes and long sessions on the real console with resource type/budget recorded.

## Architecture and constraints to preserve

- All commands pass through `CampaignEngine.Execute`; AI permissions must stay authoritative there. UI hiding is insufficient.
- Fixed 0.25s simulation steps, seeded randomness, saved partial batches and shipment reservations. No offline advancement.
- `Game/` and legacy `MainPage` remain playable. Original `save.json` is never parsed as a campaign. `CampaignStore` owns the distinct slot, atomic backup/archive and run-specific pre-takeover checkpoint.
- Input has one owner. `NavigationRepeater` requires neutral between movements; `ActionEdges` gives modal/pause/back priority. Never add a second XAML gamepad navigation path.
- Real pause, options, accessibility, save, checkpoint, title and exit must survive all fictional permissions changes.
- Use per-panel background opacity; do not fade text. Keep French/English and safe TV margins.
- The renderer is real D3D11, with an inverse swap-chain composition transform. Do not remove this based only on a desktop screenshot. API feature support was verified on this Xbox at feature level 11.0; this does not grant a native GDK resource budget.

See [validation](ASCENT_VALIDATION.md) for exact fresh evidence, and [scope](CONTENT_SCOPE.md) for the current economy/content boundary. The historical `VALIDATION.md` remains historical, not a substitute for the open checks above.
