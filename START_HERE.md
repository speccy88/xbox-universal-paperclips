# Industrial Ascent — development handoff 2.1.4

This is an incremental, playable expansion of the existing native Xbox UWP game. It is **not the completed 8–12-hour campaign** described in the implementation request. It preserves the original game and saves, adds an independent campaign, and has been installed and launched on the user's Xbox Series X.

## Play

The tested Debug package is version **2.1.4.0**, with the existing `PaperclipsXbox.Validation` identity and `CN=PaperclipsDevelopment` publisher. On the title screen choose **New campaign** to begin with no cash, staff or factory, or **Original paperclip factory** for the preserved game. **Continue campaign** opens the separate campaign save. Debug validation scenes are labeled unsaved and never replace a campaign.

Read [README.md](README.md) for the controls, first workshop, research, technology pictograms, accounting, finance, maintenance and takeover tutorial. LB/RB changes tabs; X operates the selected control; A performs personal work. Menu always opens real pause/options, including during the ending.

## What changed in 2.1.4

Keep making decisions while work runs. Plan your next personal task without losing the current batch; choose immediate sales or better-paying customer orders with deadlines. Four large figures show actual production, yard stock, cash and cash flow. Y/F1 explains each metric and cash-flow breakdown. Gradual menus, readable grayscale windows and all existing saves remain.

All **104 checks pass**. Three scripted openings discover the workbench in **4:50**, with 34 choices and a longest decision gap of 17.75 seconds. The existing guided route still reaches a workshop in 9:01. These are automated measurements, not human pacing acceptance. The package runs on Xbox; bilingual screenshots and save hashes are recorded. PC 2.1.4 writes fresh rendering telemetry and reports responding, but native capture/input still fails. See [ACTIVE_PLAY_VALIDATION.md](docs/ACTIVE_PLAY_VALIDATION.md).

## What is delivered

- C#/XAML UWP game plus native D3D11 orthographic renderer, procedural grayscale industrial world and state-driven activity.
- Connected early production, construction, workforce, local transport, power, metallurgy, maintenance, research, contracts and deterministic autonomy.
- A 91-node technology tree with unique original pictograms; 48 commissioned technologies have operating effects. Other nodes currently provide prerequisite knowledge/catalog content, not finished computing or communications simulations.
- Management accounts, income statement, balance sheet, operating/investing/financing cash flows, wages payable, material costs, depreciation, loans/interest, treasury investments, maintenance reserves and owner distributions.
- English/French menus, options, separate versioned saves, backup recovery and preserved pre-takeover checkpoint.
- Tests, zero-start campaign policies, generators, build/deployment scripts, source, implementation prompt and candid validation evidence.

## Read before treating this as a release

1. [ACTIVE_PLAY_VALIDATION.md](docs/ACTIVE_PLAY_VALIDATION.md): fresh 2.1.4 checks and limitations. [ONBOARDING_VALIDATION.md](docs/ONBOARDING_VALIDATION.md) and [ASCENT_VALIDATION.md](docs/ASCENT_VALIDATION.md) preserve earlier evidence.
2. [HANDOFF.md](docs/HANDOFF.md): milestone status and exact remaining work.
3. [CONTENT_SCOPE.md](docs/CONTENT_SCOPE.md): implemented effects and simplifications.
4. [ASCENT_DEVELOPMENT.md](docs/ASCENT_DEVELOPMENT.md): toolchain, package signing, save-safe deployment and validation commands.
5. [IMPLEMENTATION_REQUEST.md](docs/IMPLEMENTATION_REQUEST.md): the full campaign request and subsequent steers.
6. [ATTRIBUTION.md](docs/ATTRIBUTION.md): asset provenance and licenses.

The original validation/development records remain available separately. Release .NET Native deployment remains unresolved. Do not equate a Debug build, installed package, short console sample or accelerated campaign with physical-controller acceptance or a human-tested eight-hour campaign.

## Source history and ZIP contents

Starting commit: `7a22917a86bc06176b4a1a5edc43dd497c40718f`.
Onboarding update starting commit: `75e535f5d2952276717ef3bb25c5ca35bef79dde`.
Validated 2.1.1 implementation commit: `208db5a73dde32dd42c85d35ae1044a08ff56657`.
Active-play update starting commit: `27b63f1972b84c9ff0488e718ced569f3988c0b7`.
Active-play core commit: `9c44b178ca445db64432c3ac6f4639e45c426e3b`.
Validated 2.1.4 UI/package implementation commit: `d8d2474d57da8a0bd7b64548e7a324bb93a64b8f`.
The exact ending commit is recorded in the ZIP manifest; the earlier 2.0.6 implementation remains in Git history.
Branch: `codex/industrial-ascent` in the existing private repository. Later commits add handoff evidence/scripts/documentation; the ZIP's `HANDOFF_MANIFEST.json` records its exact ending commit and file checksums.

The self-contained handoff ZIP contains this source tree, a reproducible binary patch from the baseline, validation reports/screenshots, the signed Debug MSIX with its x64 runtime dependencies, and the reusable Xbox workflow. Build toolchains and NuGet restore remain external prerequisites. No private signing key, personal game save, access cookie, credential or unrelated attachment is included. The package can be installed on an authorized Developer Mode console; rebuilding/signing elsewhere requires an appropriate development certificate.
