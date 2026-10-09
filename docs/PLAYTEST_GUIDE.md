# Structured playtest — Industrial Ascent 2.4.2

**Status: owner feedback about the previous opening is recorded in DIRECT_OPENING_REQUEST.md. No structured newcomer sessions have been completed or participants recruited.** Use this to discover confusion, chores and loss of interest. Passing automated checks is not proof that someone enjoys the game. This is an exploratory study, not a statistically representative survey.

## Participants and setup

With the owner's authorization, arrange several separate sessions with newcomers, ideally including teens and people unfamiliar with factory games. Obtain appropriate permission for minors and any recording. Use anonymous participant codes; do not put personal contact details in this repository. Do not show a tutorial or explain the economy before the first attempt.

Allow 45–60 minutes for the first session, including breaks. Record platform, build/configuration, display/resolution, sitting distance, input device, language, accessibility settings and prior factory-game experience. The delivered build uses native Xbox UWP and SDR output. It is not HDR10.

Use **New campaign**, not a developer preview. Creating a new campaign archives the previous campaign; use a dedicated tester profile if personal progress should not move slots. Do not delete existing saves. Start with guided menus. Preview scenes on the development title screen are labeled unsaved; they are useful for later feature inspection, not first-hour progression evidence.

Tell the participant: “Build something from this empty plot. Play as you normally would. Say what you think is happening if you are comfortable doing so. You can pause or stop whenever you want.” The observer should not teach the intended solution. Record the first time help is requested; give one small hint only after documenting the difficulty. Paused time and observer playback are excluded from normal active-time comparisons.

## First-hour observations

| Observation | Record |
|---|---|
| Starts useful personal work | Time to first action, mistaken controls, explanation in their own words |
| Buys wire and notices automatic clip sales | Time, whether stock versus production versus cashflow is understood |
| Buys an autoclipper and understands its output | Active time and production when noticed; can they explain why it appeared? |
| Hires and establishes workshop production | Do they understand the automatic assignment, output and wages without a paragraph of instruction? |
| Notices a stopped line | Their initial hypothesis; does the diagnosis match what they observe? |
| Chooses a solution | Alternatives considered, expected cost/consequence, actual result |
| Reaches a workshop/powered line | Record actual milestone reached; do not force completion in an hour |
| Compares production paths | Can they explain volume, precision or integration without technical vocabulary? |
| Recovers from a setback | Uses personal work, changes orders, obtains inputs or repairs; no injected gifts |
| Wants to continue | Ask neutrally at the end: “Would you choose to play more? Why or why not?” |

Record each repeated chore, unexplained wait and abandoned attempt. A running machine does not mean the player has a worthwhile decision. Ask “What would you do next?” without listing possibilities. Distinguish “I wanted to watch” from “I could not find anything useful to do.” Never interpret a timer, button count or continued politeness as enjoyment.

At a natural point, invite a reversible challenge: stop a line or pause automatic deliveries, then ask the participant to identify and recover from it. Agree on this before changing their game. Record normal play separately from the challenge. Do not fabricate random breakdowns or remove resources from a real save.

## Controller, language and accessibility pass

Run in both English and French, preferably with readers of each language. Read labels from normal TV distance. Check no clipping, understandable wording, readable numbers/units and selection outlines. Try readable text, opaque panels, reduced motion, low graphics quality, mute and several volume levels. Listen to construction, deliveries and transitions; this listening assessment remains unperformed by the agent.

Use the actual controller: one D-pad/stick movement should move one item; return to neutral before the next. LB/RB cycles available tabs and remembers selection/scroll. A immediately makes one clip in a new campaign during normal play; X operates the selection. A must not buy a highlighted building. The first X on a docked menu reveals it without spending. B backs out/docks; Y explains. Test right-stick pan and triggers to zoom with no modal conflict. Test keyboard and mouse separately.

Open a confirmation and press combinations of A/X, Back and Menu. Confirm only the intended modal action occurs. Disconnect while holding an input, reconnect neutral, then press again: no purchase or navigation burst. Open Options during construction, a shipment and an ending transition; simulation and narrative must stop. Save first, then suspend the app for a minute and resume; no offline progress. The remote Portal test currently restarts to title rather than proving warm resume. Record whether physical resume preserves the running screen or requires Continue, and verify the saved partial job in either case. Save, exit and relaunch; inspect the same partial job, inventories and worker assignment. Automated counterparts are documented separately and do not count as these physical observations.

## Middle game and ending sessions

After first-hour feedback, arrange longer sessions on each player's own campaign. Observe an affordable specialization investment, a quality/delivery promise, a maintenance-versus-capital decision and a policy override. Ask players to read a simple decision-finance explanation before opening detailed statements. Record whether stock plans and saved shifts reduce chores or obscure causes. Include at least one poor choice and recovery without coaching.

Warn about ending spoilers before later-stage inspection. Have players review a real AI proposal, identify delegated domains, withdraw authority and isolate/recall a manual crew. Verify local effects, wage/transport consequences and explicit rejected-command messages. Confirm the final commitment is understood and that the separate checkpoint can be restored. During observer mode, confirm real pause/settings/save/checkpoint/title/exit still work. Compare the original landmarks, worker histories and soundscape with the ending. Ask what the ending meant to them; do not tell them what emotion to report.

For pacing, record normal active time by chapter, useful decisions, idle stretches and voluntary stopping points. An 8–12-hour target remains a hypothesis. Do not stretch prices or waits to meet it. Complete several full human campaigns before drawing conclusions about length or emotional payoff.

## Feedback and revision loop

Use [PLAYTEST_NOTES.csv](PLAYTEST_NOTES.csv), one row per observation. Keep facts, participant words and interpretation separate. Classify severity: blocker, repeated confusion, unnecessary chore, presentation issue or preference. Include an exact reproduction and save/build provenance without publishing personal saves. Prioritize repeated problems in the opening and causal feedback, make a small connected change, run regression checks, then repeat the task with a newcomer. Refresh README captures after any game change.

Release acceptance remains open until controller/TV/audio checks and human feedback exist. A small sample can identify problems; it cannot establish universal enjoyment.
