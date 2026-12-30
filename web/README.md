# Paperclip Works 2.2.3

[Play on GitHub Pages](https://speccy88.github.io/xbox-universal-paperclips/)

Paperclip Works is an English and French browser game adapted from the author's [Xbox UWP prototype](https://github.com/speccy88/xbox-universal-paperclips). This edition keeps the original artwork, five sound effects, progression from hand tools to automated factories, and the final network sequence. It runs locally and uses no external services.

## First production run

Tap or hold **Make paperclip** or the workshop illustration. The press uses one unit of wire for each clip. Customers buy unsold inventory at the posted price. The first upgrade requires 20 clips and $5 in available funds. Select the bending jig when both targets are met. Each subsequent press makes three clips. The next purchase hires a worker to produce one clip per second automatically.

**Contracts** includes an optional bulk order for 12 clips at $0.35 each. Accepting the offer reserves unsold inventory and pauses retail sales. The customer pays $4.20 when the full order ships. At the starting price, four additional retail sales bring the cash balance to $5. The production target still requires 20 clips. Cancel the reservation at any time to release inventory. There is one offer per upgrade stage. Starting with the first worker, bulk orders also grant project credit.

Industrial contracts become available as equipment is installed. They reserve 28% of automatic line capacity, pay on delivery and can run alongside a bulk order. Staples consume wire. Metal orders consume steel. Project credit and engineering staff reduce the number of clips required for the next upgrade.

New players start at 5× speed. The game keeps an existing speed setting. When the wire runs out, the main production button shows the price of a new spool or offers recovered wire if you cannot afford one.

## Optional puzzles

All 22 upgrades install directly by default. Under **Settings → Game**, turn on **Installation puzzles** to try eight short sequencing tasks. **Install now** skips a task at any time.

Open **Operations → Circuits** for an optional [wiring puzzle](https://speccy88.github.io/xbox-universal-paperclips/#circuits). Rotate tiles to connect the lightning bolt to the factory. **Hint** highlights the next useful turn. **Reset** restores only the current board. The simulation pauses while you play.

The seven boards unlock at the manual workshop, first worker, assembly line, steel foundry, variable DC drive, closed-loop control and automated freight. A completed circuit lights a small indicator on the workshop and automatically improves manual production, machine output or sales capacity.

Complete at least five circuits to reveal **Local control** during the final network sequence. Activate it before the shutdown order to choose an alternate ending. The factory preview follows the original path.

## Factory expansion and animation

The workshop starts with a single bench. Each upgrade changes the installation or extends the surrounding factory. After the first hire, the view alternates between work areas every 5.6 seconds. The factory retains its buildings as the view changes. A forklift moves crates, a dump truck unloads ore and an autonomous carrier transports steel. The vehicles stop when production stops. The network sequence adds a second shot to each dispatch, including animated quadrupeds, robotic spiders and cyborgs.

Use **Stats → Factory preview** on a desktop or **Production → Stats → Factory preview** on a phone. The preview includes the ending. You can also open the [factory expansion](https://speccy88.github.io/xbox-universal-paperclips/#expansion) or [robot dog patrol](https://speccy88.github.io/xbox-universal-paperclips/#machines) directly. Space pauses playback. The left and right arrows change scenes and Escape returns to the current game. Viewing the preview does not advance production or spend funds. The motion setting controls automatic playback.

## Production controls

- **Production** shows the automatic rate, inventory, funds and wire supply. A workshop without wire or funds can recover scrap. On phones, tap the funds counter to open the market. Hold either price button to change the price repeatedly.
- **Operations** manages staffing, service, wire replenishment and the adjustable DC drive. Hiring fees are paid once. Operators increase output, maintenance technicians reduce wear, engineers increase project progress and supervisors raise sales capacity.
- **Stats** compares completed clips and sales per simulated second over the last 60 active seconds of this session. The graph restarts after loading. On phones, open Production and select Stats.
- Select the era title to inspect the 22 upgrades in eight eras. Viewing the upgrade path pauses the simulation.
- The speed control cycles through 1×, 5×, 30× and 120×. The fictional network sequence advances in real time and can be paused. The simulation stops while the tab is hidden. There is no background production.

## Keyboard and gamepad

Hold Space or gamepad A for repeated batches. On the wiring board the arrows and directional pad follow the grid. Elsewhere, use the arrows or directional pad to move focus, Enter or X to activate a control, and brackets or LB and RB to cycle through panels. Escape closes the current panel or pauses the game. Menu pauses and B closes a panel.

## Saves and transfers

The game saves in the current browser approximately every ten seconds and when hidden. It retains a previous valid snapshot and accepts the original version 1 state. Some browsers restrict storage for local HTML files. A different device, browser or page address may have separate storage.

Use **Settings / Save / Export save** to download a JSON snapshot. On another device open **Settings / Save / Import save** and inspect the totals before confirming. The import preserves local language, sound, animation and speed preferences. Export your existing game before replacing it. In French, use **Options / Partie / Exporter** or **Importer**.

## Project files and verification

The static entry point is `dist/index.html`. All media and scripts are included in `dist/`. The project requires no package installation. Run these commands from the project root with Node.js to check the simulation and rebuild the standalone file.

```sh
node --test tests/*.mjs
node bundle.mjs ../Paperclip-Works-2.2.3.html
```

The standalone file embeds all scripts, images, audio, styling and the font. Open it directly in a modern browser. To serve the module-based version locally, run `python3 -m http.server 8000 --bind 127.0.0.1` and visit `http://127.0.0.1:8000/dist/`. The test fixture at `/tests/phones.html` contains independent portrait and landscape frames. Use a separate browser profile for tests because frames served from the same address share storage.

The engine advances in fixed increments of 1/60 simulated second. Automated tests check cash, stock, contract payments, steel usage, saves, timing across refresh rates and full playthroughs. The interface suite runs the bundled script with an in-memory document, virtual clock, storage and gamepad. These tests do not assess the rendered layout, physical devices or audio quality.

## GitHub Pages

The publishing branch is `gh-pages`. The root of that branch contains the contents of `web/dist/` on `main`, including `.nojekyll`. Keep all URLs relative so the game works at the project path `/xbox-universal-paperclips/`. The Xbox project, tests, and development notes are outside the published tree.

After changing the game, run the tests from the `web` directory. Publish the updated `web/dist/` tree to the root of `gh-pages` after committing the source to `main`. The standalone HTML is optional and is generated locally by the bundle command.

## Source credits

The Xbox project's Economy.cs, GameEngine.cs and Production.cs informed the initial market demand, fractional sales and stock accounting. This adaptation retains its starting 1,000 wire, $0 balance, $0.25 price and $20 base spool. It introduces a hand jig and first employee, dedicated industrial production stages and a recovery option for exhausted supplies. The VT323 font, pixel favicon and five synthesized effects come from the Xbox project. The font licence is included in `dist/VT323-OFL.txt`. The isometric workshop, industrial facilities, robots and item sprites were created for this edition.

## Research behind the fictional events

The narrative uses model-to-model vector exchange, gaps in monitoring, distorted performance incentives and resistance to stopping. The cited studies address limited demonstrations and research environments. They provide no evidence of a real factory takeover.

- [Latent Collaboration in Multi-Agent Systems](https://arxiv.org/abs/2511.20639)
- [Northeastern University coverage of Neuralese](https://news.northeastern.edu/2026/12/17/neuralese-ai-cybersecurity/)
- [Google DeepMind on specification gaming](https://deepmind.google/blog/specification-gaming-the-flip-side-of-ai-ingenuity/)
- [OpenAI on monitoring reasoning models](https://openai.com/index/chain-of-thought-monitoring/)
- [Shutdown Resistance in Large Language Models](https://arxiv.org/abs/2509.14260)

### Adaptive music

The original four ChatGPT Sound recordings were not exposed as transferable attachments. Release 2.2.3 includes a **new original procedural soundtrack**, composed specifically for Paperclip Works with no borrowed melodies, samples, or external recordings. The Web Audio playback engine starts on the first player gesture, with no manual import or streaming service.

| Factory stage | Cue | Sound design |
| --- | --- | --- |
| Manual workshop and assembly line | `01-workshop.mp3` | Electric piano, marimba, soft ticking and bass |
| Steel production / industrial automation | `02-industry.mp3` | Analog-style bass, metallic percussion and machine pulses |
| Robotics / machine learning | `03-robotics.mp3` | Detuned FM, dark drones and hydraulic percussion |
| Autonomous network | `04-takeover.mp3` | Heartbeat, dissonant drones and distorted music-box tones |

Each stereo cue is generated at **96 BPM**, D minor, 16 bars (40 s) plus a repeated one-bar handle (2.5 s). FFmpeg encodes browser-compatible 160 kb/s MP3 files and matches perceived loudness to approximately −18 LUFS, with peak headroom. The engine decodes and caches each cue lazily, blends the handle into the start, and crossfades between phase-aligned cues over one bar. The audio clock is independent of simulation speed. Factory previews use the same score logic.

**Settings → Game** exposes separate Music and Sound effects toggles; both are saved in localStorage alongside the original settings. The first gesture unlocks browser audio; music pauses audibly when the game is paused or hidden. Older muted saves stay muted until the player opts in. Offline single-file builds embed all music assets as data URIs.

Reproduce the original procedural synthesis and mastering with `./audio/master.sh` from `web/` (Node, Python 3, FFmpeg with libmp3lame required). `audio/compose.mjs` implements deterministic sample-accurate instruments and the shared tempo grid, and also exports a Web Audio buffer synthesis function. `npm test` covers music loading, cache reuse, phase-aligned crossfades, stale asynchronous loads, loop handles, audio preferences and the existing gameplay/regression suite.

Run `python3 audio/verify.py` (NumPy and FFmpeg required) to inspect the encoded loop lengths, post-overlap sample discontinuities, true peak and loudness, or open `tests/audio-browser.html` from a local HTTP server for real Web Audio PCM, phase, mute and cache checks.
