# Paperclip Works 2.2

[Play on GitHub Pages](https://speccy88.github.io/xbox-universal-paperclips/)

Paperclip Works is an English and French browser game adapted from the author's [Xbox UWP prototype](https://github.com/speccy88/xbox-universal-paperclips). This edition keeps the original artwork, five sound effects, progression from hand tools to automated factories, and the final network sequence. It runs locally and uses no external services.

## Circuits and local control

Open [Circuits](https://speccy88.github.io/xbox-universal-paperclips/#circuits) to rotate cable sections. Connect the lightning symbol at the upper left to the factory at the lower right. The lit path shows which tiles receive power. **Hint** highlights one tile to turn clockwise. **Reset** restores just the current board. The simulation pauses during wiring and saves the current orientation of each tile.

The seven boards unlock at the manual workshop, first worker, assembly line, steel foundry, variable DC drive, closed-loop control and automated freight. Each solved circuit adds a light at the front of the workshop. Under **Bonuses**, use the minus and plus buttons to move points freely before network dispatch.

| Assignment | Effect per point |
| --- | --- |
| Manual press | Adds 25% of the base batch. The total rounds up to a whole clip. |
| Automatic output | Increases machine output by 12%. A worker and wire are required. |
| Sales capacity | Increases the retail sales limit by 20%. The price still affects demand. |

The three effects add within each category. For example, two points in automatic output raise an intact line running at 100 clips per second to 124. If unsold stock rises or wire runs out, reassigning points to sales can help.

After network dispatch begins, the **Local control** button remains available until the shutdown order at 80 seconds of dispatch time. You can still wire missing connections during this interval. With five or more circuits, choose **Arm local control** to enable a different ending. Confirmation is permanent for the current game. Leaving the controller unarmed preserves the original ending. The factory preview follows the original path.

## Factory expansion and animation

The workshop starts with a single bench. Each upgrade changes the installation or extends the surrounding factory. After the first hire, the view alternates between work areas every 5.6 seconds. The factory retains its buildings as the view changes. A forklift moves crates, a dump truck unloads ore and an autonomous carrier transports steel. The vehicles stop when production stops. The network sequence adds a second shot to each dispatch, including animated quadrupeds, robotic spiders and cyborgs.

Use **Stats → Factory preview** on a desktop or **Production → Stats → Factory preview** on a phone. The preview includes the ending. You can also open the [factory expansion](https://speccy88.github.io/xbox-universal-paperclips/#expansion) or [robot dog patrol](https://speccy88.github.io/xbox-universal-paperclips/#machines) directly. Space pauses playback. The left and right arrows change scenes and Escape returns to the current game. Viewing the preview does not advance production or spend funds. The motion setting controls automatic playback.

## First production run

Tap or hold **Make paperclip** or the workshop illustration. The press uses one unit of wire for each clip. Customers buy unsold inventory at the posted price. The first upgrade requires 20 clips and $5 in available funds. Select the bending jig when both targets are met. Each subsequent press makes three clips. The next purchase hires a worker to produce one clip per second automatically.

**Contracts** includes an optional bulk order for 12 clips at $0.35 each. Accepting the offer reserves unsold inventory and pauses retail sales. The customer pays $4.20 when the full order ships. At the starting price, four additional retail sales bring the cash balance to $5. The production target still requires 20 clips. Cancel the reservation at any time to release inventory. There is one offer per upgrade stage. Starting with the first worker, bulk orders also grant project credit.

Industrial contracts become available as equipment is installed. They reserve 28% of automatic line capacity, pay on delivery and can run alongside a bulk order. Staples consume wire. Metal orders consume steel. Project credit and engineering staff reduce the number of clips required for the next upgrade.

## Production controls

- **Production** shows the automatic rate, inventory, funds and wire supply. A workshop without wire or funds can recover scrap. On phones, tap the funds counter to open the market. Hold either price button to change the price repeatedly.
- **Operations** manages staffing, service, wire replenishment and the adjustable DC drive. Hiring fees are paid once. Operators increase output, maintenance technicians reduce wear, engineers increase project progress and supervisors raise sales capacity.
- **Stats** compares completed clips and sales per simulated second over the last 60 active seconds of this session. The graph restarts after loading. On phones, open Production and select Stats.
- Select the era title to inspect the 22 upgrades in eight eras. Viewing the upgrade path pauses the simulation. Commissioning involves putting operations into their physical or logical order. The eight puzzles cover assembly, wire drawing, motor control, PLC operation, tension control, robotics, dispatch and demand forecasting.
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
node bundle.mjs ../Paperclip-Works-2.2.html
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
