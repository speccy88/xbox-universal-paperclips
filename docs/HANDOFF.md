# Opening update — 2.4.2

Current request starts at ddf3bb27341c5822517aa598e498cb33e813f014, private feature branch codex/industrial-ascent. The final ending commit is in the handoff ZIP manifest. New campaigns use immediate make/buy-wire/automatic-sales/autoclipper rules; old saves keep the old rules. See [DIRECT_OPENING_VALIDATION.md](DIRECT_OPENING_VALIDATION.md) and [DIRECT_OPENING_REQUEST.md](DIRECT_OPENING_REQUEST.md). No personal campaign was replaced during deployment/validation.

Next useful observation: start a **New campaign** (archives existing), try immediate A presses, buy wire, buy an autoclipper, then see whether the workshop hire’s visible output makes sense. Observe this without explaining the intended steps. Physical input and enjoyment are not inferred from the automated route.

The earlier handoff below is preserved as history. Its counts and completion claims refer to 2.3.5, not fresh full-campaign testing of 2.4.2.

---

# Industrial Ascent — 2.3.5 handoff

Continue the existing private `codex/industrial-ascent` branch. Starting commit for this request: **5b3e7469d35402e366beda3572a8ff9882ac9cd8**. Incremental pushed game commits: 1c1f441 (guided decisions/plans/customers), 530df75 (people/policies/world/audio), c5b3dad (AI/resistance/ending), 8bebc3c (native Release, regional-kit protection, final engineering checks). The final source/evidence commit is recorded in the ZIP manifest. No framework migration, identity change, repository publication, default-branch merge or force-push occurred.

All six milestone areas now have integrated engineering results and available checks documented in [PLAYTEST_VALIDATION.md](PLAYTEST_VALIDATION.md). This is a playable build for structured human evaluation, not proof of enjoyment or full original-wishlist completion. Earlier handoff claims/limitations are preserved in [HANDOFF_2.2.5_HISTORY.md](HANDOFF_2.2.5_HISTORY.md); do not treat them as current results.

## Current source boundaries

The pure C# engine still owns fixed steps, deterministic randomness, local stocks, shipments, partial batches, maintenance and all manual/AI permissions. New system partials include Diagnosis, OperatingPlans, PeopleAndPolicies and AuthorityAndAdvice. Game/ and legacy MainPage remain independent and playable. Schema-2 optional revisions archive original bytes and preserve existing earned capabilities; they do not invent past histories or silently enable policies.

The renderer remains native D3D11 through SwapChainPanel, with shared cube/cylinder instances, shadow pass, floating-point lighting resolved to SDR, state-driven procedural machinery and pooled bounded visuals. Readable XAML remains above it. Report/ordinary menu/confirmation/pause behavior stays distinct. Input retains a single owner with neutral-between-navigation and modal event isolation. Both UWP pages use TryCancel for focus cancellation; bounded validation lifecycle diagnostics distinguish termination from warm resume.

Release corrects only the exact observed native dependency metadata mismatch after reading signed archive identities. Unknown mismatches fail. Debug remains buildable. Instrumented Release uses an explicit build switch; preview fixtures never write personal campaign slots. Reproduction and package-install instructions are in ASCENT_DEVELOPMENT.md and START_HERE.md.

## Remaining defects, simplifications and uncertainty

- Human fun, first-time comprehension, the emotional ending and 8–12-hour pacing are unmeasured. Efficient scripted runs vary substantially and cannot establish these outcomes. Precision working-capital pressure and integrated administration deserve observation before balancing further.
- Remote suspend stops telemetry but activation has replaced the actual process and returned to title. Warm resume is not accepted; repeat with physical console suspension and a saved campaign. Save-disabled preview cold restart is separate from real-store save/relaunch, which passed.
- Actual controller/TV/reconnect, listening quality, mouse/keyboard hand use and full desktop foreground/resize acceptance need a person. The current PC Release registration succeeded but an automatically suspended background process prevented fresh desktop observations; older PC results are historical. Do not mark that gate passed.
- World art is stylized/procedural. Roads use capacity/distance abstractions and representative traffic, not editable pathfinding. City catchments/pollution and independent global regional economies are not implemented. Remote kits obey resource rules but represent three aggregate sites.
- Forty-eight tree nodes have commissioned effects; other catalog nodes remain marked unsupported for installation. Computing/memory/network/software subtrees are not complete industrial simulations. See CONTENT_SCOPE.md.
- Reliability uses simplified trades, spares, wear and seeded failures; no falsely defined OEE is shown. Broad HR/investor/corporate structures remain bounded abstractions.
- .NET Native emits framework FTP-related warnings. Current tested game paths do not use FTP. The development signature is not a trusted retail distribution chain.
- Sustained measurements cover the packaged small/medium/late fixtures and recorded device settings, not unlimited city scale or multi-hour physical play. GPU/scanout timing is unmeasured. No 60-FPS guarantee or HDR10 claim.

## Next useful work

1. Keep the Windows game visible and confirm its foreground behavior; rerun Validate-PC.ps1. Distinguish a suspended/occluded app from a rendered active window. Do not weaken pause-on-inactivity just to make a test pass.
2. With the owner's authorization, run PLAYTEST_GUIDE.md with several newcomers; nobody has been contacted. Gather real controller/TV/audio/reconnect and EN/FR observations.
3. Revise the most frequent first-hour confusion and repeated chores, then repeat with a newcomer. Do not add technologies to compensate for unclear production or lengthen waits to hit a timer.
4. Observe complete campaigns and meaningful resistance/commitment before accepting pacing or emotional payoff. Use observer acceleration separately from normal active-time reporting.

Save and back up before migration/deployment. Never remove real options, accessibility, saves, checkpoint, title or exit in the fiction. Every future game change must refresh actual README screenshots from the updated running build.
