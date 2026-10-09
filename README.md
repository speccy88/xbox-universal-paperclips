# Universal Paperclips: Industrial Ascent

A native Xbox UWP management game: make paperclips, buy wire, install autoclippers, employ people, build connected industrial plants, and eventually hand authority to an autonomous system. C# simulation and XAML management windows sit over a real Direct3D 11 isometric world. Windows remains supported for development.

**One press. One paperclip.**

![Opening on Xbox: immediate paperclip production, buy wire, and autoclippers with live quantities](docs/evidence/direct-2.4.2/xbox-direct-start.png)

**Build an industry. Keep it running. Decide how much control to give away.**

![A growing industrial factory on Xbox, with noir lighting, detailed machinery and management windows tucked away](docs/evidence/direct-2.4.2/xbox-medium-docked.png)

*Actual Xbox Series X captures from build 2.4.2, Release .NET Native with save-disabled validation scenes (1920×1080 SDR). English and French supported.*

**2.4.2 responds to player feedback about confusing work orders, wire recovery and staff.** New campaigns use the immediate opening below. Existing campaigns retain their rules and progress; **New campaign** archives them before starting the new loop. The original paperclip factory remains available separately.

Read [2.4.2 checks and limitations](docs/DIRECT_OPENING_VALIDATION.md). The prior six-milestone engineering work and full seeded campaign results in [2.3.5 validation](docs/PLAYTEST_VALIDATION.md) remain historical evidence, not proof that the revised game is enjoyable or takes 8–12 hours. [Content scope](docs/CONTENT_SCOPE.md), [playtest guide](docs/PLAYTEST_GUIDE.md) and [handoff](docs/HANDOFF.md) describe what still needs observation.

## Less repetition, clearer decisions

Once your helper has worked, open **Production → Save a production plan**. Choose to use existing materials, allow capped purchases, or (after workshop organization) sell unpromised output. Targets count factory stock and already queued batches. The line still needs local materials, staff, power and receiving space. Review spending limits and protected wages with Y. Manual production orders suspend the plan; **Suspend plan** leaves already reserved batches intact.

**What is holding up work?** explains the current cause and links to relevant controls. **Next invention → Compare production paths** compares volume, precision and industrial supply. Carefully finished hooks earn better contract prices with inspection, which slows production. On-time customer delivery improves future demand; missed deadlines reduce it. **Shop & money → Can we afford the next step?** separates cash, maintenance reserve, wages and customer promises.

For powered commissioning, build and staff a fuel generator and drawing line, supply fuel and wire rod, and complete **three powered wire batches**. Recovered wire alone cannot unlock DC drives. All existing unlocked capabilities stay unlocked when loading an older campaign.

## People, shifts and maintenance

**People → Meet your team** preserves the names and actual contributions of your first workers. Performed work and education improve their skill. Reassignments take travel time. Once workshop organization is learned, save a staffed shift: rested, unassigned people can cover its roles without automatic recruitment. Manual assignment suspends that policy.

After electrification, choose a maintenance policy: failures only, balanced repairs below 35% condition, or preventive repairs below 65%. Review the parts cap and prioritize queued repairs. Qualified people, local parts, cash and downtime still matter. Earlier saves acquire no invented worker history and no enabled policies.

The world now shows recognizable mills, lathes, drawing spools, control cabinets and fabrication frames. Deliveries follow their actual countdowns; workers travel to assignments. New synthesized work, delivery and construction sounds obey mute and volume controls.

## Assistance and the cost of delegation

**Make & sell → What needs attention?** collects current stop causes. Once AI coordination is commissioned, **Automation → Review recommendations** offers applicable actions with causes and immediate costs. X accepts one, Y explains it, B declines. Review exactly which domains are delegated and their recent decisions.

Ratification preserves a separate checkpoint. Human posts then disappear as autonomous work succeeds. Before final authority loss, isolate a manual site and restore a crew: wages resume, stored inputs can still be worked, and shared power/deliveries are lost. Older sites remain recognizable even when mothballed. The regional ending uses paid materials and real logistics.

Real pause and exit always remain. During autonomous expansion, Options offers **Observer playback: 1x / 4x / 16x**; this accelerates the same simulation, with rates labeled per factory minute. Journey/statistics and the pre-takeover checkpoint remain accessible.

## Make → sell → automate

1. Choose **New campaign**. The previous campaign is archived. You start with no cash, no staff, and one starter spool: **1,000 clips’ worth of wire**.
2. Press **A / Space**, or select **Make paperclip** with X/click. Every press makes **one clip immediately**. There is no cooldown or personal work-order timer. Paperclips sell automatically for **$0.06 each**, subject to finite demand. Watch stock become cash.
3. **Buy wire: $4 / 1,000** replenishes the counter immediately. You do not have to collect it. One spool is 2 kg; a clip uses 0.002 kg.
4. Buy an **Autoclipper** for **$5**: it appears on your plot and makes **1 clip/second** from that same wire. You can keep making clips yourself. Additional units cost $8, $11 and $14; the counter has four outlets. Each consumes 0.05 kW from a small retail supply, charged $0.01 per active minute. This connection cannot run industrial equipment.
5. After owning an autoclipper and making 500 clips, a **Workshop** kit becomes available for **$152.50**, including materials and installation. Construction continues while you make clips.
6. **Hire operator: $20 → 500 staples/batch** places a named employee directly in that workshop. Their arrival, work status and $18/hour wage are visible. They use delivered wire to make 500 staples per batch; finished goods return through actual transport and sell automatically. **Workshop production** opens controls for the line and its repeating plan. Hiring now has an immediate, specific purpose.
7. A later engineer and demonstrated staple production unlock electricity. Existing industrial production, specialization, research, maintenance, finance and the AI campaign continue from there.

The opening has three large icon buttons and live quantities. Y/F1 provides optional explanations; no paragraph must be read to make the first clip. Production, local stock, cash and cashflow stay visible. Options pauses; ordinary controls keep the factory running.

Automatic sales protect promised clip orders and obey market limits. Later you can turn clip sales off and handle customers manually. A completely depleted, cashless counter can explicitly borrow **$4 for wire**, with 1% interest per five active minutes; repay before borrowing again. This is debt, not free material. Purchases cannot exceed storage or cash.

Older campaign saves retain the collecting/work-order opening and their existing assignments. Their prior tutorial and validation history remain in Git and the historical reports. They are never silently reset or converted. **Original paperclip factory** has its own [tutorial](docs/LEGACY_TUTORIAL.md) and saves.

## Four numbers to watch

| Figure | What it means |
| --- | --- |
| Clips / min | Clips actually completed across your machines during the last 60 active seconds, including personal work. Not predicted maximum speed. |
| Stock · clips | Finished clips in your yard, ready to ship. Goods in transit, stock at other sites and unfinished batches are excluded. Promised clips remain physically in stock until delivery. |
| Cash | Money available now. |
| Cash flow / min | Actual money received minus money spent in the last 60 active seconds. Purchases and loans count; this is **not profit**. A machine purchase can make it negative even when sales are healthy. |

The wire supply remains just below these figures. Y/F1 help explains the units and breaks recent cash flow into operating, investing and financing activity. Rates start with actual results already achieved; they are not extrapolated from a few startup seconds. Paused and closed time does not age the window. Recent activity and the next job plan are saved. An older save begins a fresh measured window instead of inventing its past minute.

## Controls

| Action | Xbox | Keyboard / mouse |
| --- | --- | --- |
| Previous / next management menu | LB / RB | Q / E; title-bar arrows |
| Navigate active menu | D-pad / left stick | Arrow keys, Tab; click |
| Activate selected control | X | Enter; click |
| Personal work during gameplay | A | Space |
| Back / cancel; tuck away ordinary menu | B | Back buttons; title-bar −; Escape opens/closes Options |
| Reopen tucked menu (does not activate a purchase) | X or B | Enter; click the side tab |
| Explain selection; expand older campaign goal when tucked | Y | F1; click Next step |
| Pan world (tucks management aside) | Right stick | I / J / K / L; drag the world |
| Zoom | LT / RT | Mouse wheel; + / − buttons; numpad + / − |
| Frame your factory | Click right stick | F; Frame button |
| Pause / Options | Menu | Escape |
| Rendering and memory diagnostics | View | F3 |

Navigation advances once per gesture: release the D-pad or center the stick before moving again. A single input owner suppresses duplicate XAML controller movement. Ordinary tabs keep the factory running. Options, confirmation dialogs, strategic pause, window deactivation and suspension pause simulation. There are no offline gains. Physical controller acceptance remains separate from automated input tests.

## Management windows

| Menu | Features |
| --- | --- |
| Make & sell | Current/next personal jobs, live activity metrics, quick sales, small customer orders, new-feature notices |
| Production | Local recipes, batch queues, inspection, stop/start, speed, robots, PLC repetition |
| Build | Buildings, footprints, district sites, material/cash requirements |
| People | Hiring, assignment, rest, overtime, paid qualifications |
| Deliveries | Local shipments, automatic dispatch, road access, waste disposal |
| Power | Electrical connections, priorities, fuel |
| Repairs | Inspection, corrective/preventive work, improvements, work orders |
| Shop & money | Markets, purchasing, contracts, statements, debt, investments, reserves, owners |
| Next invention | Industrial capability gates and branching technology tree |
| Automation | Recommendations, delegation, resistance, final mandate |

Most menus begin with a **Site** selector. Stock and commands belong to that site. Selection and scrolling are remembered per tab. The status strip summarizes the factory; the detail window explains whether an asset is running, starved, blocked, unstaffed, unpowered, changing over, failed or under maintenance.

## Products, power and transport

Explicit routes connect ore preparation, iron reduction, steelmaking, casting, rolling, drawing and fabrication. Wire feeds formed goods. Bars, plate and sections feed fasteners, parts, girders, frames, assemblies, control cabinets and robots. Recipes specify inputs, outputs, processing time, staff, machine and electrical load. Preparation creates tailings and reduction creates slag; those are paid disposal streams, not free metal.

Buy stock/components before vertically integrating. Electronics, fuel and specialist inputs remain traded at a manageable boundary. Local stores, in-transit reservations and batch output buffers have capacities. Changeovers cost time. Connected routes have distance delays and finite concurrent loads, progressing from carrying to larger vehicles. Warehouses do not teleport stock into machines.

Fuelled generators consume actual stock and have finite output and maintenance needs. Research can unlock coal/steam, oil, gas, solar, wind, hydro and fission plants. Hydro needs a river site. Wind and solar vary. Batteries charge from actual surplus with 15% charging loss, store 20 kWh and discharge at most 20 kW.

Faster drives increase demand and wear and can reduce quality. Inspection slows production but raises quality. Metrology, lean practices and Six Sigma recover offcuts into useful output while conserving mass. PLC commissioning enables repeat orders per line without bypassing staff, power, materials or storage.

## People, education and reliability

Roles include laborers, operators, miners, mechanics, electricians, control technicians, planners, reliability specialists, engineers, supervisors, procurement staff, robotics/system specialists, scientists and teachers. A worker has one assignment. Maintenance reserves a trade and consumes the matching local spare. Idle workers rest; overtime costs more and raises fatigue. Housing limits recruitment and services improve recovery.

Build a laboratory, recruit a scientist and engineer, and release them from other duties for research. Later branches need qualifications acquired through paid college/university study. The current model has three qualification levels; it is not a full school-population simulation.

Condition degrades during operation. Bearing, electrical and sensor faults require the correct trade/part. Choose inspection, prevention, correction or engineering improvement. Relay interlocks protect worn machinery. Supervisory monitoring requests prevention but cannot create staff or parts. Cooling, brushless retrofits and improvements alter wear; seeded failures use simulation time.

## The technology tree

**91 original pictograms** identify technologies across production, mining, motors/drives, electronics, cooling, generation, grids, education, mathematics, business, computing, communications and storage. Prerequisite links and details show funding, qualifications and tradeoffs. Specialize or spread your budget.

Research and commissioning are separate investments. Supported branches have connected operating effects. Unsupported nodes explicitly explain that commissioning is not implemented and offer no paid retrofit. Computing, programming, networking, media and advanced AI/quantum catalog entries are not complete simulation systems. Fusion is an experimental branch, not free commercial energy. The detailed boundary is in [CONTENT_SCOPE.md](docs/CONTENT_SCOPE.md).

## Accounting, investment and customers

After electrification, in **Shop & money**, open lifetime statements or the latest five-active-minute statement. Scroll with arrows/D-pad. Double-entry postings follow actual transactions:

- **Income statement:** sales/service income, materials, wages, energy, maintenance, research, recruitment, training, depreciation and interest.
- **Balance sheet:** cash, pooled inventory/work in progress, depreciated plant, investments, debt and accrued payables. A machine purchase creates an asset rather than immediately becoming all operating expense.
- **Cash flows:** operating, investing and financing activity. Loan proceeds are financing, not sales. Principal repayment reduces debt, not profit.
- **Maintenance reserve:** protects up to $200 from capital/research spending while essential operations remain payable.
- **Debt:** a $300 loan charges $6 upfront and 1% capitalized interest every five active minutes.
- **Treasury:** invest/redeem cash; investments pay 0.25% every five active minutes. These are compressed fictional rates, and invested cash cannot simultaneously buy materials.
- **Owners:** distributions require retained profit and cash above the reserve. Confidence responds to finance and distributions; a complete board/shareholder model is not implemented.

Markets have finite, varying demand. Customer contracts require a specified quality and timely delivery: five active minutes for regular contracts, one minute for the nearby shop. The limited cancellation charge is shown before acceptance. Marketing raises demand at an ongoing cost. Low-quality goods receive a discount. Compare margins, wages, maintenance and cash generation before expanding.

Inventory uses pooled actual material cost, not per-lot FIFO. Founder labor has no wage charge. Older prototype saves receive opening balances rather than invented historical transactions. This is a game accounting model, not real-world financial guidance.

## Autonomous operations — spoilers

AI begins with recommendations. Delegation adds maintenance scheduling, production scheduling, then procurement/sales. Two live robotic generators, working repair, a coordination center, a productive robot line and fuel/spares are needed for final commitment. You can postpone the mandate and keep managing.

The explicit point-of-no-return confirmation preserves a separate checkpoint. Authority then erodes; rejected commands explain the narrative restriction. Withdrawal and site isolation have real local effects while resistance remains possible. Workers retire, robots/spiders replace human activity, and regional construction consumes real kits. The camera pulls back and reports describe a fictional global transition. The ending says **HUMAN INPUT IS NO LONGER REQUIRED**.

Real pause, Options, accessibility, language, statistics, save, checkpoint restore, title and exit remain available. This offline fictional AI has no operating-system authority. Cinematic/audio staging and regional operations remain prototype-level.

## Saves and options

Options include English/French, sound, animations, opaque panels, lower graphics quality, gradual/full management menus and easy-reading/all-pixel explanations. The retro windows retain crisp black title bars and pixel labels, with a subtle perspective tilt, restrained backing and approximately 91% opaque backgrounds. Text stays fully opaque. Opaque/reduced-motion modes remove the active window tilt; reduced motion also disables transitions and machinery movement.

Production, stock, cash and cash flow remain visible across the top, including while browsing the technology tree. B or the title-bar − tucks the active menu into the left edge. Camera movement does this automatically. The first X/Enter or directional input reopens it without operating an unseen control. A still performs only personal work. The smaller next-step window remains at the right; ordinary management never pauses the factory.

The world uses continuous noir tones with restrained amber and cool accents, rounded spools/rollers/furnaces, motor housings, cutaway halls, windows and workers. Real directional cast shadows, material highlights, floating-point lighting, subtle bloom and edge smoothing replace four-tone world quantization. Machinery animation follows actual running state and freezes during pause. The closer camera can zoom from the yard to the city; the pixel interface stays sharp over the 3D image.

Normal quality renders at least a 1920-pixel-wide world target (up to 2560 depending on the host), with a 2048² shadow map. The tested Xbox output is **1920×1080**. Low quality uses a 1280-pixel-wide target, 1024² shadows, no bloom and a 30 Hz presentation cap. Lighting has HDR range internally and is tone-mapped to the existing **SDR** compositor; **HDR10 TV output has not been implemented or verified**. The current models remain stylized procedural art, not a finished photorealistic asset library.

Campaign files: `ascent-v1.json`, `ascent-v1.backup.json`, `ascent-pre-takeover.json`. Their current internal schema is **2**, with optional guide/activity revision 1 fields; filenames stay stable for compatibility. Original mode exclusively owns `save.json` and `save.backup.json`. Writes are serialized through temporary files with backup recovery. Archive copies survive a new campaign or checkpoint restore. Checkpoints must match the campaign identity. Older campaigns retain their factories, money, inventory and partial work, entering the guide at the stage they have earned. Before returning a save with older guide/activity fields, the application preserves its exact original bytes in a permanent `pre-activity-…` archive. Previously created `pre-guided-…` archives remain. Guide progress and acknowledged discoveries are saved separately from the full-menu preference.

Debug builds offer small, medium and ending-world validation scenes, plus explicit developer requests for the opening, first discovery, workshop and enlarged technology tree in English/French. They load packaged headless-run snapshots and disable campaign writes. They are labelled test scenes, not evidence of human playthroughs.

See [START_HERE.md](START_HERE.md), [build/deployment instructions](docs/ASCENT_DEVELOPMENT.md) and [asset attribution](docs/ATTRIBUTION.md). **The delivered Release x64 .NET Native build with validation scenes has been installed and launched on Xbox.** Its scoped dependency correction and PC/physical acceptance limits are recorded in the current validation report. The Debug build route remains available. This independent prototype does not include the original Universal Paperclips source or assets.
