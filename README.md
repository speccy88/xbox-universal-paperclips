# Universal Paperclips for Xbox

Build a paperclip factory from a single button. Make clips, sell your inventory, buy automatic machines, and keep enough wire on hand to keep production running.

This native C#/XAML UWP game runs in Xbox Developer Mode, with Windows desktop support for development. Version **1.2** covers the opening factory and market loop. It is an independent prototype inspired by Universal Paperclips, not the complete original game.

## Paperclip Works for the browser

[Play Paperclip Works 2.2.2 on GitHub Pages](https://speccy88.github.io/xbox-universal-paperclips/) or read the [web edition guide](web/README.md).

[Preview the factory expansion](https://speccy88.github.io/xbox-universal-paperclips/#expansion) or [preview the final patrols](https://speccy88.github.io/xbox-universal-paperclips/#machines). The preview pauses the current game and includes scenes from the ending.

[Circuits](https://speccy88.github.io/xbox-universal-paperclips/#circuits) offers seven optional wiring puzzles. Completed circuits grant bonuses automatically. All upgrades install directly by default. Five circuits unlock the option to keep local control during the final sequence.

The browser edition supports touch, keyboard and gamepad controls in English and French. It includes bulk orders, industrial contracts, commissioning puzzles and a production history. Progress is stored in the current browser. Use **Settings / Save** to transfer a game between browsers. Xbox saves use a different format.

The following instructions apply to the native Xbox edition.

## Your first factory

1. **Make clips.** You start with 1,000 wire, no money, and a selling price of $0.25. Press **A** once per clip. Each clip consumes one wire and enters your unsold inventory.
2. **Let customers buy them.** Sales happen automatically while the game is running and unpaused. Sold clips leave inventory and add their selling price to your funds.
3. **Buy your first AutoClipper.** Once you have $5, select **Buy AutoClipper** and press **X**. It makes one clip per second while wire is available. Keep pressing A to add manual production.
4. **Save money for wire.** A new spool costs **$20** and supplies **1,000 wire**. Running out stops all production, but existing inventory can still sell.
5. **Balance price and demand.** Select **Lower 1¢** or **Raise 1¢** and activate it with X. Lower prices attract more demand; higher prices earn more per sale but sell more slowly. Watch inventory and sales capacity as you experiment.
6. **Expand carefully.** More AutoClippers increase production, but each new machine costs more and uses your wire faster. Reserve cash for your next spool before buying another machine.

If you run out of wire with less than $20, let your remaining inventory sell. If sales stall, lower the price. There are no emergency funds or free wire: spending everything on machines can leave your factory stuck.

## Controls

| Action | Xbox controller | Keyboard / mouse |
| --- | --- | --- |
| Make one clip during play | A | Space, or click Make Paperclip |
| Move within a control group | D-pad / left stick up or down | Up / Down, or Tab / Shift+Tab |
| Move across the dashboard | D-pad / left stick left or right | Left / Right, or click a control |
| Activate the selected control | X | Enter, or click |
| Open or close Options and pause | Menu | Escape, or Options / Resume |
| Select an option | A or X | Enter, or click |
| Back from Options | B | Escape |
| Show or hide diagnostics | View | F3 |

**A always makes a clip during gameplay**, even when a purchase button is selected. Use **X** to buy or change the price. Left and right move selection; they do not change pricing directly. B also dismisses diagnostics, or returns selection to Make Paperclip when no panel is open.

Controller navigation is designed for **one step per gesture**. Release the D-pad or center the left stick before moving again. Holding a direction does not repeat; changing direction without returning to neutral does not trigger another step. The latest navigation fix passes automated tests, but its behavior on a physical Xbox still needs confirmation.

For keyboard navigation, disconnect the controller: ordinary arrow events are suppressed while a controller is connected to prevent duplicate Xbox focus movement.

## Read the dashboard

| Display | Meaning |
| --- | --- |
| Total clips | Every clip made, including those already sold |
| Available funds | Money available for wire and machines |
| Unsold inventory | Finished clips waiting for customers |
| Wire | Raw material remaining; one wire makes one clip |
| Production rate | Automatic clips per second; zero without wire |
| Price | What each sold clip earns |
| Demand | Customer demand at the current price |
| Sales capacity | Clips the market can sell per second when inventory is available |
| AutoClippers | Installed machines; each adds one clip per second |
| Status line | Action feedback and the latest save status |

Sales capacity is not actual sales when inventory is empty. An empty inventory usually means production cannot keep up; growing inventory means production exceeds sales.

## Economy and progression

- **Wire:** $20 per 1,000 units, with a fixed price.
- **AutoClippers:** the first costs $5. Later purchases cost `5 + 1.1^n`, rounded to cents, where `n` is the number already owned. The second costs $6.10. The current limit is 200 machines.
- **Manual production:** one clip per separate A / Space press. Holding the button does not keep making clips.
- **Automatic production:** one clip per second per AutoClipper, limited by available wire.
- **Pricing:** $0.01 steps, from $0.01 to $1.00.
- **Demand:** decreases as price increases. Very high prices can reduce sales capacity to zero.
- **Sales:** deterministic over time, carrying fractional timing forward until a whole clip can sell.

There is no victory screen or late-game progression in this version. Marketing upgrades, trust, projects, investments, combat, and prestige are not implemented. The goal is to grow and manage the opening factory.

## Options

Open **Options** with Menu. Production and sales pause while it is open.

| Option | What it does |
| --- | --- |
| Resume | Returns to the factory and resumes production and sales |
| Language / Langue | Switches immediately between English and French, including feedback and number/currency formatting |
| Sound | Turns game sound effects on or off |
| Animations | Enables or disables movement animations and action feedback |
| Save Now | Saves your current factory without leaving the game |
| Reset Save · Development | Debug builds only: select twice to confirm a new factory; B backs out |

Language, sound, and animation preferences are saved separately from factory progress and survive relaunches. Changing language does not change the economy or convert the value of your money.

## Saving and taking a break

The game autosaves every **15 seconds**, and attempts to save when hidden or suspended. Use **Save Now** and check the save status before leaving to save immediately.

Progress is stored locally on the device. A previous valid save is kept as a backup and is recovered if the main save cannot be read. If neither save is usable, the game starts a new session and reports that in the status line. There is no cloud synchronization.

**There is no offline progress.** Your factory does not produce clips or earn money while closed or suspended. Pause also stops production and sales. Abrupt termination can lose progress since the last successful save.

To retain progress during updates, update the existing app with the same package identity and publisher. Do not uninstall it first.

## Look and sound

Staggered retro desktop windows, the VT323 pixel font, original pixel paperclip graphics, and ordered dithering give the factory its desktop appearance. The design uses four grayscale tones: black, dark gray, light gray, and white. Font smoothing, opacity, and display scaling can introduce intermediate shades.

The dashboard scales from a 1600 × 900 layout with TV safe margins and a visible selection outline. Movement animations accompany selection, production, purchases, and panel entrances. Five synthesized effects cover making clips, navigation, purchases, unavailable actions, and menus. Sound and animations can each be switched off.

## Diagnostics and troubleshooting

Press **View** or **F3** for UI refresh rate, controller connection, save status, and active game time. The factory title identifies version 1.2; the diagnostics header currently retains an older 1.1 label.

- **Cannot make clips:** buy wire and close Options.
- **Cannot buy:** check funds and the displayed price. Unaffordable controls remain selectable to explain the failed purchase.
- **Nothing sells:** check inventory, pause state, price, and sales capacity.
- **Selection will not move again:** release the D-pad or center the stick before the next gesture.
- **Old version after an update:** reopen from Dev Home and check the factory title. Console user registrations can retain an earlier version.

The game has launched successfully on a physical Xbox Series X. Version 1.2 passed local build and automated checks and was installed on the console. Final physical controller behavior, TV audio, and suspend/resume acceptance checks remain pending. See [the validation record](VALIDATION.md).

## Build and install

This is a source repository for an Xbox Developer Mode prototype, not a Microsoft Store release. See [the development guide](docs/DEVELOPMENT.md) for setup, tests, deployment, and the known Release dependency issue.

## Credits

Inspired by **Universal Paperclips**, credited to Frank Lantz and Bennett Foddy in the [reference mirror](https://github.com/jgmize/paperclips). The early economy was studied at commit `d1e9177d02f7460363ebc7d28fe133228db18ed5`; the native C#/XAML implementation and game graphics were written for this project.

Window styling draws on the supplied TypeSafe AI reference, and grayscale dithering on the supplied TRMNL reference. VT323 is bundled under the [SIL Open Font License](UniversalPaperclipsXbox/Assets/VT323-OFL.txt).
