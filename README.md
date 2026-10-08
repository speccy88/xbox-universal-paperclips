# Universal Paperclips: Industrial Ascent

A native Xbox UWP management game: recover scrap, make paperclips, employ people, build connected industrial plants, and eventually hand authority to an autonomous system. C# simulation and XAML management windows sit over a real Direct3D 11 isometric world. Windows remains supported for development.

**Start with scrap. Make your first sale.**

![Early gameplay on Xbox: a small plot, paperclip work orders, and clear production, stock, cash, and cashflow displays](docs/evidence/playtest-2.3.5/xbox-active-work.png)

**Build an industry. Keep it running. Decide how much control to give away.**

![A growing industrial factory on Xbox, with noir lighting, detailed machinery and management windows tucked away](docs/evidence/playtest-2.3.5/xbox-medium-docked.png)

*Actual Xbox Series X captures from build 2.3.5, Release .NET Native with save-disabled validation scenes (1920×1080 SDR). English and French supported.*

**Ready for structured human playtesting; enjoyment and full release acceptance remain unverified.** All six improvement areas are connected in the playable campaign. The final automated checks pass, with different seeded strategies reaching the ending in about 4h56–10h54 of simulated time and surviving another autonomous hour. This does not establish an enjoyable 8–12-hour human campaign. Some advanced technologies remain clearly labeled catalog content. Read the [current engineering evidence](docs/PLAYTEST_VALIDATION.md), [playtest guide](docs/PLAYTEST_GUIDE.md), [content boundary](docs/CONTENT_SCOPE.md) and [handoff](docs/HANDOFF.md). Earlier [2.3.2](docs/AUTHORITY_VALIDATION.md), [2.3.1](docs/PEOPLE_VALIDATION.md), [2.3.0](docs/PLAYABILITY_VALIDATION.md) and [2.2.5](docs/NOIR_PRESENTATION_VALIDATION.md) reports remain historical evidence.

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

## Your first workshop

Choose **New campaign**. An existing Industrial Ascent campaign is archived first. The original game remains available through **Original paperclip factory**, with its own saves and [original tutorial](docs/LEGACY_TUTORIAL.md).

1. Start in **Make & sell** with just three choices: **Collect wire**, **Make paperclips**, and **Sell / customers**. X/Enter starts a work order. Choose your next job while working: the current small batch finishes before switching, with no lost materials or progress. A/Space repeats the last personal plan; it never buys the highlighted machine. There is no need to mash buttons.
2. Make **1,250 paperclips** and complete a sale. The **Build** menu appears with a clear new-feature notice. Waiting alone does not unlock it. There is no price control or engineering dashboard to learn first.
3. Choose **Workbench**. Keep $12 and 6 kg of recovered metal. The game offers an available nearby plot and asks you to confirm before spending anything. Construction occupies your personal labor briefly.
4. When the workbench is finished, **People** opens. Hire a helper for $12, wait for arrival, and send them to the bench. Keep money aside for wages ($12 per active hour).
5. **Production** then opens with **Make 1,000 paperclips** as the first choice. Collect wire while the helper works. Deliveries to the connected bench and finished clips returning to your yard are automatic.
6. After the helper has worked four bench cycles, **Next invention** introduces the workshop capability. It requires $25 and the demonstrated work, personnel and sales shown in its details.
7. **Shop & money** opens next. Buy 15 kg of metal stock, earn $90, and build the first workshop. Then discover deliveries, an operator and staples. Later inventions bring electricity, repairs and automation.

The **Next step** window keeps the immediate goal visible at the right edge. Click its title, or tuck the management menu away with B and press Y, to expand the advice. Each newly earned menu must be visited before another is introduced. The first production lesson focuses on clips; other products, financial reports, drive controls, research branches and specialist systems appear later. Options → **Management menus: show all** restores the detailed view whenever you want it.

The guided-menu automated run opens the first feature after **298 active seconds (4:58)** and completes a workshop after **561 seconds (9:21)** using **35 management choices**, without injected cash/materials or hidden commands. These are efficient scripted decisions, not a human playtest or a compulsory five-minute timer. Read instructions at your own pace; Menu/Escape pauses.

## Keep work moving

Each recovery trip takes **8 seconds** and finds 0.5 kg wire plus 1.5 kg reusable metal. Each hand-production batch takes **10 seconds**, using 0.1 kg wire for 50 clips. You can leave a five-batch order running, or plan a different task after the current batch. One founder still performs one task at a time, including construction. Planning replaces unstarted work; it does not cancel a half-made batch or duplicate labor.

While a job runs, open **Sell / customers**. Take immediate cash from finished stock, or book a better-paying order. The nearby shop pays **$6.48 for 100 clips within 60 active seconds**, with another offer at most once per minute. The distributor pays **$34.50 for 500 clips within five active minutes**, once per market window. Review the deadline before accepting; there is no upfront payment. Missed deadlines cost 5% of the order price (limited to available cash) and reputation. In the opening, handle one clip customer at a time. These are finite customers, not an unlimited premium-price outlet.

The quick-sale option keeps enough stock for accepted clip orders and sells only the surplus. Choose **Deliver** when the order is ready to receive payment. More detailed site sales later let you override that stock preference deliberately. Reading sales choices does not pause production; acceptance confirmations and Options do.

The next-step window points out ready deliveries, available sales and wire shortages. In three seeded automated opening runs, choosing when to recover, produce, book customers and sell unlocked Build in **4:50**, with **34 decisions** and a **17.75-second longest gap between decisions**. This measures one scripted policy, not human enjoyment or a guarantee that every part of the campaign is free of waiting.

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
| Explain selection; expand goal when tucked | Y | F1; click Next step |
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
