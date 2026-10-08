# Universal Paperclips: Industrial Ascent

A native Xbox UWP management game: recover scrap, make paperclips, employ people, build connected industrial plants, and eventually hand authority to an autonomous system. C# simulation and XAML management windows sit over a real Direct3D 11 isometric world. Windows remains supported for development.

**This is a connected development campaign, not the completed 8–12-hour release.** Three automated policies reach the ending in approximately 5h01–5h57 of simulated active time. No full human campaign has been playtested. Some advanced technologies are research catalog entries without operational installations. Read the exact [validation record](docs/ASCENT_VALIDATION.md) and [remaining work](docs/HANDOFF.md).

## Your first workshop

Choose **New campaign**. An existing Industrial Ascent campaign is archived first. The original game remains available through **Original paperclip factory**, with its own saves and [original tutorial](docs/LEGACY_TUTORIAL.md).

1. In **Overview**, select **Recover scrap** with X. Five short work orders recover scrap and wire using the founder's time.
2. Select **Hand-form clips**. Each batch consumes 0.1 kg of wire and makes 50 clips. Sell 50 clips for $3 when demand permits. A/Space repeats your selected personal task; it never buys the focused machine.
3. Keep 6 kg of scrap and earn $12. In **Construction**, choose **Workbench**, select a valid plot, review the requirements, and confirm. Personal construction temporarily occupies the founder. The building appears on that plot.
4. Earn the $12 recruitment fee and hire a **laborer** in **Workforce**. Wait for arrival; wages then continue. Use the site's selector to choose the workbench and assign that worker to it.
5. Queue clips in **Production**. A bench batch consumes 0.42 kg wire and makes 200 clips plus 0.02 kg recoverable scrap. Supply its local store; automatic dispatch can carry stock along connected routes.
6. In **Research**, inspect the next practical capability. The first gate needs an operating bench, 400 produced clips, an arrived laborer, two sales, and $25. Requirements are cumulative achievements, not waiting timers.
7. Add a shelter/housing, workshop and warehouse. Make staples and nails. Reserve cash for wire, recruitment and wages rather than spending it all on buildings.

The scripted bootstrap test reaches a bench in 88 seconds, first worker in 142 seconds, and workshop in 434 seconds. Those are fast automated decisions, not promised first-time player timings.

## Controls

| Action | Xbox | Keyboard / mouse |
| --- | --- | --- |
| Previous / next management menu | LB / RB | Q / E; title-bar arrows |
| Navigate active menu | D-pad / left stick | Arrow keys, Tab; click |
| Activate selected control | X | Enter; click |
| Personal work during gameplay | A | Space |
| Back / cancel | B | Back buttons; Escape opens/closes Options |
| Explain selection | Y | F1 |
| Pan world | Right stick | I / J / K / L |
| Zoom | LT / RT | Numpad + / − |
| Pause / Options | Menu | Escape |
| Rendering and memory diagnostics | View | F3 |

Navigation advances once per gesture: release the D-pad or center the stick before moving again. A single input owner suppresses duplicate XAML controller movement. Ordinary tabs keep the factory running. Options, confirmation dialogs, strategic pause, window deactivation and suspension pause simulation. There are no offline gains. Physical controller acceptance remains separate from automated input tests.

## Management windows

| Menu | Features |
| --- | --- |
| Overview | Founder tasks, early sales, strategic pause, journey |
| Production | Local recipes, batch queues, inspection, stop/start, speed, robots, PLC repetition |
| Construction | Buildings, footprints, district sites, material/cash requirements |
| Workforce | Hiring, assignment, rest, overtime, paid qualifications |
| Logistics | Local shipments, automatic dispatch, road access, waste disposal |
| Utilities | Electrical connections, priorities, fuel |
| Maintenance | Inspection, corrective/preventive work, improvements, work orders |
| Finance / Orders | Markets, purchasing, contracts, statements, debt, investments, reserves, owners |
| Research | Industrial capability gates and branching technology tree |
| AI / Automation | Recommendations, delegation, resistance, final mandate |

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

In **Finance / Orders**, open lifetime statements or the latest five-active-minute statement. Scroll with arrows/D-pad. Double-entry postings follow actual transactions:

- **Income statement:** sales/service income, materials, wages, energy, maintenance, research, recruitment, training, depreciation and interest.
- **Balance sheet:** cash, pooled inventory/work in progress, depreciated plant, investments, debt and accrued payables. A machine purchase creates an asset rather than immediately becoming all operating expense.
- **Cash flows:** operating, investing and financing activity. Loan proceeds are financing, not sales. Principal repayment reduces debt, not profit.
- **Maintenance reserve:** protects up to $200 from capital/research spending while essential operations remain payable.
- **Debt:** a $300 loan charges $6 upfront and 1% capitalized interest every five active minutes.
- **Treasury:** invest/redeem cash; investments pay 0.25% every five active minutes. These are compressed fictional rates, and invested cash cannot simultaneously buy materials.
- **Owners:** distributions require retained profit and cash above the reserve. Confidence responds to finance and distributions; a complete board/shareholder model is not implemented.

Markets have finite, varying demand. Customer contracts require a specified quality and delivery within five active minutes, with a limited cancellation charge. Marketing raises demand at an ongoing cost. Low-quality goods receive a discount. Compare margins, wages, maintenance and cash generation before expanding.

Inventory uses pooled actual material cost, not per-lot FIFO. Founder labor has no wage charge. Older prototype saves receive opening balances rather than invented historical transactions. This is a game accounting model, not real-world financial guidance.

## Autonomous operations — spoilers

AI begins with recommendations. Delegation adds maintenance scheduling, production scheduling, then procurement/sales. Two live robotic generators, working repair, a coordination center, a productive robot line and fuel/spares are needed for final commitment. You can postpone the mandate and keep managing.

The explicit point-of-no-return confirmation preserves a separate checkpoint. Authority then erodes; rejected commands explain the narrative restriction. Withdrawal and site isolation have real local effects while resistance remains possible. Workers retire, robots/spiders replace human activity, and regional construction consumes real kits. The camera pulls back and reports describe a fictional global transition. The ending says **HUMAN INPUT IS NO LONGER REQUIRED**.

Real pause, Options, accessibility, language, statistics, save, checkpoint restore, title and exit remain available. This offline fictional AI has no operating-system authority. Cinematic/audio staging and regional operations remain prototype-level.

## Saves and options

Options include English/French, sound, animations, opaque panels and lower graphics quality. Text stays opaque above translucent backgrounds. The UI uses pixel type, a 1600×900 design surface and TV safe margins. The world uses four-tone grayscale dithering and representative state-driven animation.

Campaign files: `ascent-v1.json`, `ascent-v1.backup.json`, `ascent-pre-takeover.json`. Their current internal schema is **2**; filenames stay stable for compatibility. Original mode exclusively owns `save.json` and `save.backup.json`. Writes are serialized through temporary files with backup recovery. Archive copies survive a new campaign or checkpoint restore. Checkpoints must match the campaign identity.

Debug builds offer small, medium and ending-world validation scenes. They load packaged headless-run snapshots and disable campaign writes. They are labelled test scenes, not evidence of human playthroughs.

See [START_HERE.md](START_HERE.md), [build/deployment instructions](docs/ASCENT_DEVELOPMENT.md) and [asset attribution](docs/ATTRIBUTION.md). **Debug x64 is the tested deployment route. The historical Release .NET Native dependency mismatch remains unresolved.** This independent prototype does not include the original Universal Paperclips source or assets.
