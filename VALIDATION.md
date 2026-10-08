# Validation record

Industrial Ascent 2.0.6 has a separate [fresh validation report](docs/ASCENT_VALIDATION.md). The historical entries below are preserved and are not evidence that the expansion's remaining acceptance checks passed.

This is a chronological development record. Later version sections supersede earlier controls and styling. See README.md for the current player tutorial.

Date: 2026-10-07. Target: Visual Studio Community 2026 18.10.3, SDK 10.0.26100.0, x64 UWP.

## Verified on development PC

- Gameplay/save harness: **28 passed, 0 failed**. Tests execute the source used by the app: manual production, rapid discrete calls, resource exhaustion, AutoClipper rates/costs, purchasing guards, price bounds, demand direction, exact sales funds, pause, long/invalid clock deltas, tick-size conservation, JSON roundtrip, continued fractional progress, corrupt/version-invalid saves, and playable first automation.
- Debug solution build: **succeeded, 0 errors, 0 warnings**.
- Both projects loaded in Visual Studio; **Debug | x64 → Build Solution** also reported **Build succeeded** in the IDE. A stale unloaded test-project state was resolved by reloading after an IDE restart.
- Release .NET Native package generation: **0 errors, 2 framework warnings**. ILT0005/ILT0003 reference an unused FTP/UriBuilder path. This game has no networking capability or FTP code.
- Debug and Release x64 MSIX packages generated under `UniversalPaperclipsXbox/AppPackages/`, including dependencies.
- Windows Developer Mode is now enabled and the user accepted Visual Studio's firewall prompt.
- Native app launched locally from the extracted Debug MSIX layout. The earlier local startup failure was caused by registering the intermediate build directory instead of the final package layout; registering the extracted package fixed it.
- Mouse click produced one clip and consumed one wire; Space produced a second clip; 24 repeated mouse clicks raised the total to 26 and wire fell to 974. Sales converted the resulting inventory to $6.50.
- An AutoClipper purchase deducted $5, the next cost became $6.10, and automatic production increased the total while consuming wire. Left arrow changed the price from $0.25 to $0.24 and demand from 3.2% to 3.3%.
- Actual UWP autosave and backup files are being written in LocalState. Local save/relaunch and pause testing are still in progress.
- Dashboard rendered cleanly in a desktop window. A low-contrast primary-button hover state was found and corrected in source; the updated package is being validated.

## Pending live checks

- Full save/relaunch roundtrip, pause, remaining keyboard navigation, and local suspend/resume still require completion.
- The development Xbox was discovered as amd64, OS 10.0.26100.9438. Visual Studio and command-line PIN pairing were rejected. After the user changed Device Portal authentication settings, its API became accessible. Signed Debug MSIX and dependencies were deployed; the installed-package API confirms PaperclipsXbox.Validation_1.0.0.0_x64__g12f79srcpmaj. Remote launch returned 0x8004090A, but the user then launched the game physically and confirmed it works. The supplied TV photo confirms the game is running on Xbox. Visual Studio debugger attachment remains unverified.
- Remote debugger attachment, physical A/X/D-pad/stick input, couch readability, safe area, console suspend/resume, reconnect behavior, and performance remain to be recorded after live validation.

## Physical console acceptance pass

1. Deploy Debug | x64 and launch under F5. Record console OS version and debugger attachment.
2. Press A ten separate times. Confirm total clips increases by exactly ten and wire decreases by ten. Hold A: it should not auto-repeat. Repeat with a purchase button focused: A should still only make clips.
3. Move selection using D-pad up/down and left stick; press X to buy when affordable. Confirm focus is conspicuous and there is no double activation.
4. Adjust price with left/right D-pad. Check deliberate initial delay and 1¢ changes. Check inventory sales and funds over time.
5. Buy an AutoClipper; leave the factory running and confirm 1 clip/s per machine while wire remains.
6. Open Menu and confirm counters stop. Select Save Now; resume, leave the app, and relaunch. Confirm prior state restores without offline gains.
7. Suspend/resume on Xbox and disconnect/reconnect the controller. No burst of production or unintended input should occur.
8. Toggle View diagnostics. Check measured UI rate, controller detection, save status, and game time. Observe CPU/memory in the debugger or Device Portal.
9. Inspect 16:9 TV safe margins and all controls from couch distance. Confirm no clipping or scrolling.
10. Hit a breakpoint in `GameEngine.MakePaperclip` by pressing A on the physical controller.

Do not mark console checks passed based only on compilation or PC results.

## Device Portal deployment findings

- Unsigned packages were rejected (0x800B0100). A development code-signing certificate, CN=PaperclipsDevelopment, was created in CurrentUser/My; signed packages and the public certificate are in artifacts/. No private key was exported.
- Release deployment is blocked: generated manifest requests .NET Native Framework/Runtime 2.3.60521.0, while the 6.2.15 NuGet dependency APPX files contain 2.3.60518.0. Do not claim Release deployment passed.
- A VCLibs update attempt was rejected because Dev Home was using it; Dev Home was not terminated. Debug deployment nevertheless installed successfully.


## Confirmed physical Xbox launch

The user reported 'It works' and supplied a photo of the running game on 2026-10-07. Visible state: 1,000 total clips, zero wire, 884 unsold inventory, 8.63 dollars, four AutoClippers, price 0.36 dollars, demand 2.2 percent, sales capacity 0.22 clips/s, and a saved timestamp. The selected AutoClipper purchase control has a visible focus outline. Dashboard and footer fit within the photographed TV bounds. This confirms launch and visible gameplay progression; exact controller repeat behavior, save/relaunch restoration, suspend/resume, and debugger attachment still require specific checks.


## Version 1.1 update — 2026-10-07

- 34 automated checks passed: previous 28 economy/persistence checks plus navigation hold timing, release/repress, long-frame behavior, reconnect priming, stick hysteresis, and diagonal/D-pad priority.
- Debug x64 build and package generation succeeded.
- Locally launched final package and visually inspected English/French dashboards and options. No clipping seen at the tested desktop dimensions. Left/right moved focus from production to market without changing price; Down selected the next options item and Enter switched language.
- Closed/relaunched locally: French preference and prior factory state survived. Final screenshot verified black title bars, pink accents, dot grid, and localized Space hint.
- Five synthesized WAV assets are packaged. Audio playback calls and animations executed without observed app errors; physical TV audio and hardware navigation require user testing.
- Device Portal returned HTTP 200 for suspend and close of v1.0, accepted signed v1.1.0.0, and returned Success=true for installation. Installed package inventory confirms PaperclipsXbox.Validation_1.1.0.0_x64__g12f79srcpmaj. Xbox save format/identity are unchanged. Reopen from Dev Home for physical acceptance.

## Version 1.2 — grayscale pixel desktop

- Final requested design is four-tone grayscale, not pink. Inspected the running native app: pixel font loaded, French glyphs readable, staggered frames visible, dithered fills present, all controls fit. Options also inspected during this revision.
- 34 checks passed, including long holds producing no repeated navigation, requiring neutral before direction changes, reconnect priming, stick drift, and axis priority.
- Debug build succeeded and signed package was generated. Xbox suspend/close requests returned HTTP 200; installation returned Success=true. Inventory contains v1.2.0.0 for DefaultAccount and a prior v1.1 registration for the signed-in user, so verify the visible factory title says 1.2 after reopening. No Xbox uninstall was performed and save schema/identity remain unchanged.
- Physical Xbox no-repeat navigation is pending user confirmation. Earlier tests did not prove the previous hardware bug fixed, and no such claim is made for this revision without console testing.
