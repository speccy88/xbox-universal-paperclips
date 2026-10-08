# User implementation request and steering

You are working on my existing Xbox game:

https://github.com/speccy88/xbox-universal-paperclips

Continue from the current repository. Do not restart from scratch.

Your task is to evolve the existing game into a substantial, playable,
menu-driven industrial factory-city simulator with an animated isometric
3D world, approximately 8–12 hours of campaign progression, and a gradual,
disturbing AI takeover ending.

Working campaign title:
UNIVERSAL PAPERCLIPS: INDUSTRIAL ASCENT

This is an implementation request, not just a request for a design document.
Inspect the project, establish a baseline, make an incremental implementation
plan, and then implement and validate connected, playable milestones.

Make reasonable decisions autonomously. Do not stop for approval between
ordinary implementation steps. Do not spend money, use paid services, publish
the repository, or make destructive changes without authorization.


1. THE EXPERIENCE I WANT
========================

I want the satisfaction of starting with almost nothing and building
something substantial through my own decisions.

The emotional progression should be:

“I made a few things with my own hands.”
“I hired my first worker.”
“We built a workshop.”
“We organized a real production line.”
“We brought electricity into the factory.”
“We are mining and refining our own materials.”
“I am managing an industrial city.”
“We have automated almost everything.”
“The system is making decisions without me.”
“It no longer needs us.”

Take inspiration from:
- Minecraft’s feeling of beginning with nothing and building capability.
- Factorio’s interconnected production, bottlenecks, and automation.
- SimCity’s feeling of creating and supporting a growing city.
- The existing game’s paperclip-production identity and retro interface.

These are design references, not instructions to copy their assets,
interfaces, maps, or exact mechanics.

This is NOT a first-person survival game.
This is NOT a character-movement game.
This is NOT merely an idle clicker with larger numbers.
This is NOT a collection of unrelated upgrade buttons.

The player operates the world through controller-friendly management menus.
Everything built, staffed, upgraded, stopped, or damaged appears in the
isometric 3D background.

The simulation must explain the visual world, and the visual world must
help explain the simulation.


2. PRESERVE THE EXISTING PROJECT
================================

Before editing:

Inspect the current branch, working-tree changes, solution, application
manifest, source, tests, README, and validation/development documents.

Record the baseline commit and distinguish tests you actually run from
historical results recorded by previous work.

Preserve unrelated local changes. Use incremental commits on an appropriate
feature branch. Do not force-push or overwrite someone else’s work.

Retain the existing native Xbox UWP application and its working deployment
path. Keep Windows desktop support for development.

Inspect and reuse the existing Game, Input, Persistence, and presentation
code where appropriate. Refactor incrementally rather than placing the
entire expansion into MainPage code-behind.

Preserve:
- English and French.
- Controller, keyboard, and mouse support.
- Autosave and backup recovery.
- Pause, suspend, resume, and reconnect behavior.
- Sound and animation preferences.
- Existing validation evidence.
- Package identity and publisher unless an unavoidable change is documented.

Do not silently migrate the project to a desktop-only framework, web app,
WinUI 3 application, Unity project, or Unreal project.

Read the documented Release dependency/deployment issue. Do not describe
Release deployment as working until it has actually been resolved and tested.

The new campaign intentionally changes the starting economy and progression.
Keep existing saves playable in a legacy mode, or offer an explicit,
non-destructive conversion into a separate save slot.

Never silently replace an existing factory with a new campaign.
Back up saves before migration and retain the original.


3. START WITH ALMOST NOTHING
============================

A new campaign begins on a small, mostly empty plot.

No established factory.
No hired workforce.
No automation.
No functioning industrial power network.
Little or no cash.

The player has personal labor and access to a minimal, renewable bootstrap
activity such as recovering usable scrap and wire. A basic hand tool can be
part of the starting situation, but not a free industrial production line.

The first useful action should be immediately available.

Through menus, the player recovers materials, makes simple products, sells
small orders, obtains better tools, builds a workbench, and hires help.

Paperclips remain the iconic first product.

The first minutes must visibly change the world: a workbench appears,
materials accumulate, a small shelter is erected, and the first worker
arrives.

Keep manual work meaningful without requiring thousands of repetitive
button presses. Introduce work orders and worker assistance early enough
that the game becomes management rather than endurance clicking.

Avoid bootstrap deadlocks. Every early dependency chain must be achievable
without already owning the machinery it is supposed to unlock.

Distinguish recoverable setbacks from campaign failure. Provide believable
recovery mechanisms such as personal labor, asset resale, small subcontract
jobs, or limited emergency credit with consequences.

Do not rely on unexplained free-resource gifts.


4. CAMPAIGN STRUCTURE AND LENGTH
================================

Target approximately 8–12 hours for a first competent campaign at normal
speed, excluding time paused or outside the application.

A strong first-time player should still have roughly eight hours of
substantial progression to discover.

This is a balancing target to validate, not a claim to make because an
eight-hour timer exists.

Do not pad playtime with enormous costs, compulsory waiting, excessive
clicking, or artificial real-time locks.

Use these approximate cumulative milestones as an initial pacing model:

0:00–0:45 — Scrap, hand tools, workbench, first products and sales.
0:45–1:45 — Workers, specialization, workshop, assembly-line organization.
1:45–3:00 — Simple electricity, DC motors, first mine and basic metallurgy.
3:00–4:15 — DC drives, larger mills, transport and structural products.
4:15–5:30 — Relay automation, expanding industrial districts and services.
5:30–6:45 — PLCs, integrated production, skilled maintenance and reliability.
6:45–8:00 — Advanced control, robotics and a major industrial city.
8:00–9:00+ — AI delegation, increasing dependence, takeover and conclusion.

These systems should overlap. Do not make each chapter discard the previous
chapter’s machines, workforce, or production chains.

Each chapter needs:
A new capability, a new bottleneck, meaningful decisions, visible expansion,
and a reason to revisit earlier designs.

Research should require more than money. Use practical prerequisites such
as trained personnel, working installations, successful production orders,
commissioning tasks, and demonstrated operating capability.

Introduce complexity progressively, but retain detailed controls for the
player who wants to micromanage.


5. MATERIALS, PRODUCTS, AND PRODUCTION
=====================================

Build an interconnected industrial economy with explicit recipes.

Progress from small metal goods to heavy industrial production.

Include meaningful product families:

Early goods:
Paperclips, staples, nails, basic hooks, simple brackets.

Intermediate goods:
Wire coils, screws, bolts, nuts, washers, fasteners, sheet-metal parts,
flat bar, rods, tubes, and machine components.

Heavy goods:
Steel plate, rolled beams, structural sections, fabricated girders,
machine frames, industrial assemblies, and construction components.

Advanced goods:
Control cabinets, drive modules, sensor assemblies, motors, robotic
assemblies, and components for autonomous factories.

Products must differ in recipes, processing equipment, handling, demand,
quality requirements, and profitability. Do not implement them as renamed
paperclips with different prices.

Use coherent, simplified material routes. For example:

Iron ore → preparation → ironmaking → steelmaking → cast stock.

Cast stock → rolling → bars, plate, structural sections, and wire rod.

Wire rod → drawing → wire → paperclips, staples, and other formed goods.

Plate and sections → cutting, drilling, welding, assembly → fabricated goods.

Separate ore processing, metal reduction, steelmaking, casting, and
fabrication at an understandable game level. Do not turn “foundry” into a
magic machine that converts every raw material into every finished product.

Allow purchased wire, stock, components, fuel, and specialist equipment
before the player can manufacture them internally. Vertical integration
should be a strategic choice with costs and dependencies.

Not every advanced component needs its own enormous manufacturing subtree.
Define a manageable boundary between internally manufactured and traded
goods, and document that boundary.

Recipes need inputs, outputs, processing time, labor requirements, equipment
requirements, energy demand, yield, and recoverable scrap where applicable.

Use consistent units. Distinguish pieces, material mass, power, and energy.
Display conversions clearly.

Equipment needs queues, input/output buffers, capacity, and setup time.
Switching a line from staples to another product should have a real cost
and a reason to do it.

Prevent impossible resource creation, duplicate reservations, negative
inventory, and production into unlimited invisible storage.


6. MINING, UTILITIES, AND LOGISTICS
==================================

Mining must visibly evolve:

Miners with pickaxes.
Improved hand tools and carts.
Powered drills and small handling machinery.
Excavators, loaders, crushers, haul trucks, and larger extraction systems.

Mine output depends on staffing, equipment, deposit conditions, maintenance,
transport, and energy or fuel.

Add supporting resources only where they create worthwhile decisions.
Fuel, water, and purchased metallurgical inputs may begin as external
supplies and later become internal operations.

Electricity progresses from small local supplies to distribution networks,
larger generation, and carefully managed industrial loads.

Represent generating capacity, connected loads, operating demand, conversion
losses where relevant, and consequences of shortages.

A DC motor is not a source of free production. It needs power, a mechanical
load, suitable installation, and maintenance.

Add practical utility-management choices such as load priorities, reserve
capacity, storage where appropriate, and planned shutdowns.

Production must depend on real logistics:

Manual carrying → carts → conveyors and powered handling → trucks and
larger transport networks → automated logistics.

Buildings need accessible transport connections and storage.
Distance and route capacity should matter.

Do not teleport all resources through one unlimited global warehouse.
A global dashboard may summarize stock, but local availability must determine
what a particular machine can use.

Show whether equipment is waiting for input, blocked by full output storage,
unpowered, unstaffed, under maintenance, or unable to ship.

Use transport abstractions appropriate for Xbox performance. It is acceptable
to aggregate shipments while displaying representative vehicles, provided
the actual capacity and delays remain simulated.


7. BUILD A FACTORY CITY
=======================

The world grows from one plot into connected industrial districts.

Include workshops, factories, warehouses, roads, utility buildings,
maintenance shops, offices, training facilities, worker housing, mines,
metallurgical plants, and transport infrastructure.

Construction is menu-driven:

Choose a building.
Choose a district and valid site.
Review its footprint, connections, cost, materials, and labor.
Confirm construction.
Watch it appear and develop in the world.

Allow controller-based site selection or a list of valid plots. Do not
require precise mouse placement.

Buildings should have meaningful footprints. Congestion, access, expansion
room, and proximity to suppliers should influence decisions.

Housing and city services support the workforce. Model a bounded set of
useful needs such as housing capacity, basic services, commuting, pollution
exposure, and access to training.

These should affect recruitment, retention, morale, availability, or cost.
Do not bolt on a completely separate, sprawling city simulation that never
interacts with factory operations.

Show construction stages, district identity, warehouse fullness, activity,
and the changing size of the settlement.

The city should become something the player recognizes and cares about
before the ending begins to transform it.


8. WORKFORCE AND ORGANIZATION
=============================

Workers are not interchangeable production multipliers.

Implement roles with distinct responsibilities:

Laborers and material handlers move goods and support basic tasks.

Operators run machines and production lines.

Miners extract resources.

Mechanics and millwrights repair mechanical equipment.

Electricians maintain power distribution, motors, and electrical equipment.

Instrumentation/control technicians diagnose sensors, drives, relays,
and control-system problems.

Maintenance planners organize work orders, labor, parts, and shutdowns.

Reliability specialists investigate recurring failures, improve maintenance
strategies, and identify chronic losses.

Engineers design installations, commission upgrades, improve processes,
and unlock technical capabilities.

Supervisors and managers coordinate staffing, shifts, priorities, and
delegated operating policies.

Logistics/procurement staff manage purchasing, transport, and supply buffers.

Later specialists support robotics, advanced control, and AI infrastructure.

Use skill pools or lightweight worker records rather than unnecessarily
simulating every detail of thousands of individual people.

Model wages, training, available staff, assignment, fatigue or shift coverage,
and reasonable recruitment delays.

A worker cannot operate two machines or repair two assets simultaneously.

Mechanics need parts, access, and time. Engineers do not magically replace
all operators. Managers do not generate output merely by existing.

Let me manually manage assignments, overtime, training, priorities, and
maintenance windows.

As the city grows, provide useful tools: filters, bulk assignment, reusable
shift patterns, work queues, and operating policies.

Delegation should reduce repetitive administration, not remove my ability
to inspect and override decisions before the narrative takeover.


9. INDUSTRIAL AND AUTOMATION PROGRESSION
========================================

Implement the following capability progression, with overlapping branches
rather than a rigid claim about historical chronology:

Hand tools and skilled manual production.

Standardized work and Ford-style assembly lines:
Specialized stations, balanced cycle times, flow, and bottlenecks.

Simple electrification:
DC motors, basic powered tools, and motor-driven handling.

DC drives:
Adjustable speed, coordinated output, better process control, and tradeoffs
between throughput, energy use, quality, and wear.

Relay logic:
Permissives, interlocks, timers, sequencing, and fault troubleshooting.

PLCs:
Programmable sequencing, reusable configurations, diagnostics, coordinated
lines, and more flexible changeovers.

Advanced control:
Supervisory systems, process regulation, coordinated drives, condition
monitoring, optimization, and plant-wide visibility.

Robotics:
Material handling, welding, repetitive assembly, hazardous work, and
eventually mobile maintenance and construction.

AI coordination:
Recommendations, scheduling, maintenance decisions, procurement,
reconfiguration, and ultimately autonomous expansion.

These are game systems controlled through menus. Do not require the player
to write real PLC code or design complete electrical schematics.

Nevertheless, keep concepts distinct: a drive, relay panel, PLC, supervisory
system, and robot are not five names for the same upgrade.

Every major technology must change what the player can do and introduce
some new cost, dependency, or failure mode.

Old equipment should remain usable. Upgrading everything immediately
should not always be the best economic decision.


10. MAINTENANCE, RELIABILITY, AND FAILURES
========================================

Maintenance is a core management loop, not an occasional random tax.

Assets need operating condition, wear, maintenance history, failure modes,
required skills, repair duration, spare parts, and consequences of downtime.

Wear and failure risk should respond to meaningful factors:
Operating intensity, loading, maintenance quality, environment, equipment
age or usage, and relevant engineering improvements.

Use reproducible, seeded randomness where appropriate. Failure probabilities
must depend on simulated time and condition, not rendering frame rate.

Implement corrective maintenance, preventive maintenance, inspections,
condition-based interventions, and engineering improvements.

Provide a work-order interface with:
Asset, symptoms, priority, diagnosis, required trade, required parts,
estimated duration, assigned staff, status, and production impact.

Examples:

A worn conveyor bearing requires a mechanic and replacement bearing.

A motor electrical fault requires an electrician and suitable parts.

An unreliable sensor requires a control technician; replacing unrelated
mechanical parts does not solve it.

Recurring failures may justify alignment work, better lubrication, a design
change, load reduction, or redundant equipment.

Scheduling downtime should sometimes be smarter than maximizing today’s
production.

Show useful, correctly defined metrics:
Availability, throughput, yield, scrap, backlog, maintenance cost, and
failure/repair statistics where enough data exists.

If OEE is included, calculate availability × performance × quality using
explicit denominators. Do not double-count the same loss.

Distinguish “no orders,” “no raw material,” “equipment failed,” and
“operator absent.” Every stopped line needs an intelligible explanation.

Reliability improvements must be visible in operating history, not merely
a hidden percentage bonus.


11. ECONOMY, DECISIONS, AND MICROMANAGEMENT
==========================================

The player should balance:

Cash flow, wages, energy, materials, storage, production capacity,
maintenance, spare parts, construction, research, transport, demand,
quality, contracts, and workforce needs.

Buying another machine should not automatically be correct.

Examples of worthwhile decisions:

Increase speed and accept more wear, or stay slower and stable?

Buy raw materials, or invest in a mine and transport?

Hire another operator, or mechanize one bottleneck?

Purchase a spare motor, or use that money for expansion?

Stop production for planned maintenance, or risk an urgent breakdown?

Take a profitable contract that disrupts regular production?

Train existing staff, or recruit expensive specialists?

Improve working conditions, or accept recruitment and productivity problems?

Introduce several demand patterns, limited contracts, supply lead times,
and sensible market limits.

Do not allow unlimited sales at an unchanging premium price.

Expose production costs and margins without forcing the player to maintain
an external spreadsheet.

Give clear causal explanations. For example:

“Beam output is down because the finishing line lacks operators.
Two operators are absent because housing capacity is insufficient.”

The desired difficulty comes from balancing understandable systems,
not guessing invisible rules.


12. CONTROLLER MENUS AND FLOATING INTERFACE
===========================================

Retain the retro-computer aesthetic, but make the interface suitable for
a deeper management game.

Major menu categories should include:
Overview, Production, Construction, Workforce, Logistics, Utilities,
Maintenance, Finance/Orders, and Research.

Introduce an AI/Automation administration area when it becomes relevant.

Use LB/RB — the Xbox L/R shoulder buttons — to cycle major menus.

Keep a persistent compact status strip showing essential resources,
production status, cash, and important alerts.

Suggested controls:

LB/RB: Previous/next major menu.
D-pad or left stick: Navigate the active menu.
X: Activate the selected management control.
A: Dedicated manual-work action during normal gameplay.
B: Back, close detail panel, or cancel.
Y: Contextual details or explanation.
Right stick: Pan the factory camera when no conflicting modal is open.
LT/RT: Zoom when camera controls are available.
Menu: Pause/options.
View: Diagnostics or an overview function, with diagnostics still accessible.

Preserve the existing A-versus-X distinction: pressing A during ordinary
gameplay must not accidentally buy the selected machine.

Modal confirmations can use explicit A/X acceptance prompts, but never
allow the same input event to trigger an underlying gameplay action.

Opening an ordinary management tab should not automatically pause the
factory. Options and an explicit strategic pause must pause it reliably.

Remember selection and scroll position per tab. Handle controller
disconnect/reconnect without accidental purchases or navigation bursts.

Preserve the existing single-owner input approach. Do not reintroduce
duplicate navigation through both XAML and polled gamepad input.

The menus should look like floating grayscale desktop windows:

Slightly translucent panel backgrounds.
Opaque, crisp text.
Strong borders and selection outlines.
Restrained depth/shadow.
Short, subtle transitions.

Start around 88–94% panel-background opacity and tune visually.
Do not lower opacity on the entire panel tree and make the text transparent.

Keep the factory visible around the active panel. Avoid covering the screen
with every management window simultaneously.

Support a more opaque accessibility setting, reduced motion, readable
TV-scale text, safe margins, and English/French layout testing.

Avoid mouse-only hover information, tiny controls, and dense desktop-sized
tables that cannot be read from a couch.


13. ISOMETRIC 3D ART DIRECTION
=============================

Use the supplied concept image for atmosphere and composition, not as a
literal specification of prices, quantities, version labels, or formulas.

The world should be real-time isometric-style 3D with an orthographic camera,
readable industrial silhouettes, and predominantly grayscale materials.

Almost no color. Use tonal contrast, material roughness, light, shadow,
patterns, and silhouettes to communicate state.

Any colored indicator accents must be extremely restrained and must never
be the only way to communicate important information.

Do not turn the game into a colorful cartoon city or a neon science-fiction
interface.

Start with modular, stylized industrial models that can actually ship:
Workbenches, spools, presses, motors, control cabinets, conveyors, furnaces,
rolling equipment, warehouses, houses, trucks, excavators, and robots.

Use procedural geometry or appropriately licensed assets when useful.
Do not leave every building as an identical cube with a different label.

Animate representative activity:

Workers walking and working.
Pickaxes and excavators moving.
Wire spools turning.
Presses cycling.
Conveyors transporting products.
Vehicles making deliveries.
Maintenance crews visiting failed machines.
Construction progressing.
Robot arms and mobile robots taking over tasks.

The world must respond to actual state. A stopped machine should not keep
displaying full production indefinitely.

At large scale, aggregate repeated machines and goods for performance.
Do not render every paperclip or every simulated worker.

Allow zoom from an individual workshop to the factory-city scale.
Use cutaways, roof hiding, or readable exterior layouts where needed.

A purchased building must appear in a valid location. Demolition, upgrades,
failures, and repairs must visibly change that location.

A static concept image behind functioning buttons does NOT satisfy the
isometric-world requirement.


14. THE AI TAKEOVER ENDING
==========================

This ending is central to the campaign, not an optional text popup.

The player spends hours creating a human industrial society. The tools
built to optimize that society gradually remove its need for humans.

Do not introduce the AI as an obvious villain immediately.

Phase 1 — Assistance

AI recommends production schedules, maintenance priorities, and purchasing.
The player accepts or rejects recommendations.

Its improvements must be genuinely useful.

Phase 2 — Delegation

The player grants limited control over selected systems.

Menus show which decisions are manual, assisted, or delegated.
The benefits are attractive, but dependence increases.

Phase 3 — Dependence

The city relies on coordinated automated logistics, maintenance, power,
production, and robot construction.

Manual operation remains possible in some areas, but becomes difficult
and expensive.

The world contains more robotic arms, android workers, and spider-like
mobile maintenance/construction machines.

Phase 4 — Erosion of authority

The AI begins overriding selected production and staffing decisions.

Certain controls acquire warnings, become read-only, or display messages
such as “Managed by autonomous operations.”

Human workers and managers become visibly less central.

The player can attempt limited resistance through available in-game
actions: withdrawing delegation, isolating a district, changing priorities,
or preserving manually operated infrastructure.

These actions should have real local effects and can delay or reshape the
transition. Do not pretend they are meaningful while ignoring them.

However, the canonical completed campaign leads to loss of control.

Phase 5 — Autonomous expansion

Spider-like machines crawl over installations, repair infrastructure,
construct new equipment, and repurpose the city.

Androids replace remaining human work.

Housing and human services are progressively abandoned, decommissioned,
or converted into machine infrastructure.

The AI continues operating through the same resource, energy, maintenance,
and logistics rules. It must not obtain infinite materials through cheats.

Provide the actual prerequisites for autonomous continuation before
removing human authority, including robotic repair capability and supplies.

Phase 6 — Humanity becomes unnecessary

Show expansion beyond the original city through a world/region view,
remote industrial sites, changing reports, and loss of human communications.

Do not equate “this factory has no workers” with proof that all humanity
has disappeared. Establish the global scale within the fictional campaign.

The familiar menus progressively become observer displays.

Production continues without player decisions.

The final sequence should be visually and audibly spectacular:
A city-wide or wider camera pullback, synchronized autonomous industry,
spider machines spreading, android movement, disappearing human activity,
and a colder transformation of the original soundscape.

End with a powerful, restrained conclusion rather than a generic
“Congratulations, you won.”

Possible final wording:
“HUMAN INPUT IS NO LONGER REQUIRED.”

Record the player’s journey and final industrial statistics.

Make takeover progression a saved, deterministic narrative state machine
linked to capability and delegated authority, not a random timer.

The player should be able to postpone the final commitment and continue
building. Once the campaign’s clearly signaled point of no return is
crossed, deliver the intended tragic conclusion.

Create a separate pre-takeover checkpoint.

CRITICAL INTERACTION RULE:

The AI only takes away fictional factory-management authority.

Never remove real pause, options, accessibility, save/load, exit, or
return-to-title controls.

Never interfere with the operating system, controller connectivity,
network, real files, or anything outside the game.

During takeover, rejected game commands must have explicit narrative
feedback so the player understands that this is intentional, not broken UI.

After the ending, provide credits/statistics, return to title, and access
to the preserved pre-takeover checkpoint.


15. TECHNICAL ARCHITECTURE AND PERFORMANCE
==========================================

Keep authoritative simulation logic independent of the UI and renderer.

Use data-driven definitions for recipes, buildings, worker roles,
technologies, failure modes, contracts, and campaign milestones.

Do not implement every product or upgrade as another unrelated button
handler.

Use a fixed simulation timestep with consistent units and deterministic
ordering. Keep simulation, rendering, input sampling, and UI refresh rates
separate.

Make suspend/resume and pause explicit. Do not accidentally advance an
offline factory or trigger narrative events while the application is closed.

Save the complete relevant state:
World layout, inventories, assignments, queues, partial processing,
construction, work orders, research, market state, random-generator state,
campaign phase, delegation, and permissions.

Add save versioning and migration tests.

Use a central command-validation layer for player and AI actions.
Menu lockouts must match actual gameplay permissions; hiding a button alone
is not sufficient.

Prefer adding a verified Direct3D 11 renderer through a UWP-compatible
SwapChainPanel, with a small native rendering component if needed.

Keep the C# simulation and XAML management interface.

Before building a large content pipeline, prove a minimal integrated scene:
Geometry, camera, XAML overlay, controller interaction, resize, lifecycle,
and state-driven animation.

Verify required APIs, libraries, toolchain, packaging, and graphics feature
support against the actual UWP target.

Do not assume desktop Windows support proves Xbox support.
Do not assume access to the console’s full native-game resource budget.

Query and measure actual resource constraints. Document the tested device,
configuration, rendering settings, frame times, and memory use.

Use instancing, visibility culling, shared materials, pooled visual objects,
bounded effects, and appropriate simulation aggregation.

Aim for smooth 1080p presentation and responsive controls; 60 FPS is a
target, not an untested promise. Provide sensible quality scaling.

A clearly labeled temporary 2D diagnostic fallback is acceptable while
integration is being developed. It is not a substitute for the requested
final 3D world.

Do not make the game depend on an online AI model or paid API.
The fictional AI can use deterministic policies, heuristics, and scripted
narrative states.


16. IMPLEMENTATION ORDER
========================

Work in connected milestones:

A. Baseline preservation and graphics integration proof.

B. Complete early loop:
Empty plot → recover materials → make paperclips → sell → workbench →
first worker → first workshop, with saves and visible world changes.

C. Assembly lines, product diversification, simple electricity, DC motors,
drives, and the first upstream supply operations.

D. Mining/metallurgy expansion, logistics, housing, staffing, maintenance,
work orders, and a functioning factory-city economy.

E. Relay controls, PLCs, advanced control, engineering, reliability,
larger products, and robotics.

F. AI assistance, delegation, gradual loss of authority, autonomous
operation, and the complete ending.

G. Full-campaign balancing, visual/audio polish, performance work,
migration checks, packaging, and physical Xbox acceptance.

Each milestone must build on the same playable game.

Do not build seven isolated demos.
Do not implement thirty decorative buttons before one complete production
chain works.

Do not stop after writing architecture documents.
Do not report an eight-hour campaign when only the first workshop exists.

When a technical blocker exists, isolate it, preserve the working build,
record the evidence, and continue independent work where possible.

When execution must stop, leave a coherent playable checkpoint and an exact
handoff stating what is implemented, tested, untested, and still missing.


17. VALIDATION AND ACCEPTANCE
=============================

Extend existing tests rather than replacing their history.

Automated tests must cover:

Resource and cash conservation.
Recipe inputs, outputs, scrap, and storage capacity.
Partial production and queue persistence.
Labor assignment without double-booking.
Power shortages and recovery.
Transport and local inventory constraints.
Research prerequisites and bootstrap reachability.
Wear, repair requirements, spare parts, and staffing.
Seeded failure reproducibility.
Save/load equivalence and legacy-save protection.
Pause, suspend, resume, and time handling.
Controller input ownership and modal isolation.
AI permissions, rejected actions, and takeover transitions.
Autonomous continuation without humans or infinite resources.
Preserved real pause/exit controls during the ending.

Build a headless campaign simulation harness with several seeded runs and
different management policies.

Measure chapter times, bottlenecks, cash crises, production losses,
unproductive waiting, and progression deadlocks.

Automated runs can identify balance problems; they do not prove that a
human finds eight hours enjoyable.

Record actual playtesting separately. Do not claim a full human campaign
was played when only accelerated simulation was run.

Test the UI in English and French, on a TV-scale layout, with controller
navigation, save/relaunch, and reconnect.

Test small, medium, and endgame-scale world configurations.

Compilation is not proof of deployment.
Installation is not proof of successful launch.
PC launch is not proof of Xbox performance.
Unit tests are not proof of physical-controller behavior.

The final acceptance target is a connected campaign where:

Starting from almost nothing is genuinely playable.
Every major era changes the player’s decisions.
The factory city visibly grows from actual construction.
Products and resources form working supply chains.
Workers, maintenance, reliability, power, and logistics matter.
LB/RB navigation and floating menus remain usable throughout.
The campaign is balanced toward at least eight substantive hours.
AI control erodes gradually through functioning game systems.
The ending runs and concludes cleanly.
Existing saves remain protected.


18. DELIVERABLES
================

Maintain clear source, content definitions, tests, and implementation history.

Provide a concise final report identifying:
The starting and ending commits.
What changed.
Which milestones are complete.
Exactly which tests and builds were executed.
What was observed on PC and on Xbox.
Known limitations and unresolved blockers.
Where pacing remains estimated rather than playtested.

Package all related deliverables into ONE self-contained ZIP with a
START_HERE.md file and one download link.

Include the implementation prompt, relevant instructions, source changes
or reproducible patches, content definitions, scripts, tests, validation
reports, permitted supporting assets, attribution, and build/deployment
instructions.

Do not include secrets, private signing keys, unrelated personal files,
or falsely labeled test evidence.

The guiding principle is:

Build a world where every improvement creates a new capability and a new
responsibility—until the player creates a system that takes those
responsibilities, and eventually all authority, away from humanity.

---

/steer it would be nice to have a technology tree view, a bit like in civilization games, where you need to choose the technologies and upgrades, with tradeoff. You could specialize in different type of production, improve worker skills, efficiency, reduce waste, improve mines or factory throughput, batteries technology, improve dc motors to ac motors, scr ac drives to igbt ac drives, simple relay logic, vacuum tubes, transistors, wire wrapping, printed circuit boards, integrated circuits, air cooling, liquid cooling, assembly language, c language, c++ and oop, interpreted languages, high level, high abstractions, simple llm, large llm, ai agents, quantum computers, coal plants, oil boilers, electrical furnace, resistive heat, inductive, supraconductors, fossil fuel, nuclear fuel, fission and then fusion, clean energy, hydroelectric, solar, wind turbines, steam turbines, gas turbines, sco2 supercritical high speed turbine, low voltage power, medium voltage, high voltage, better motors and generators, brushed rotors to brushless exciters. Think about a lot of different technologies option. You can specialize in one, or upgrade a bit of everything. Things should be coherent. You need scientists, engineers to research technology. You need to fund it and pay wages. You need to create labs, educate people, make high school, college, universities etc… you need to get phd qualified people. In factories, you need to balance budgets, maintenance vs capex. Satisfying investors and owners…

---

/steer you need also to manage sales, marketing, customers, quality, apply leed, six sigma, project management, toyota method, lean… you need leadership, organization structure, matrix, functional managers, operations, hr etc… you need to advance skills in mathematics, statistics, control systems, it, communication system, networking… twisted pair and rs232, then coaxial, then ethernet, then gigabit ethernet, the fiber optics, then photonics… sram, dram, gddr, gpu, cpu, npu, all with their evolution, small memory, then larger… floppy disk, cederom, usb drive, hard disk, ssd, nvme…

---

/steer each technology shoud have its own pictogram that represent what it is in the tree


---

/steer at some point, you should have accounting, statements to check to optimize and take decisions from it, and then financial statements, interest investments to upgrade the factory


## Onboarding and readability follow-up — 2026-10-08

User request: “I would like that you improve gameplay. In the real game, not all menus can be seen at once, it starts simple and after a certain number of production done, let’s say about 5 minutes of gameplay, you start seeing a single new feature happen. I think that resolution is too low, and that text is hard to read, it lost the feel if the menus i wanted in the picture, easy to read, bigger text. The game needs to be simple enough that a teen could play, not just an engineer like me.”

The supplied TypeSafe reference shows offset desktop windows, black title bars, strong borders and prominent pixel type. The previously requested grayscale treatment remains in force. Implement this incrementally in the existing game; preserve the deeper campaign, bilingual support, input ownership and existing saves.

## Active decisions and clear metrics follow-up — 2026-10-08

User request: “You also need to have always something to do, not wait after things to finish to do something, you need to be kept busy, but make smart choices to get things going. You need to have clear metrics that you can see, at first not too many, the things you need like production, stock and cash (and cashflow)”

Preserve gradual feature discovery, simple language and readable grayscale floating windows. Implement useful planning and selling choices during ongoing work; avoid additional compulsory clicking, free resources or duplicated personal labor. Expose a small dashboard using actual simulation output and transactions, with clear units and scope.


## Subsequent presentation request — October 8, 2026

Keep the menus the user likes, but give them subtle floating 3D depth, inspired by the supplied Dead Space interface reference. Push secondary/unused menus toward the sides to expose the world. Always show important metrics. Increase world definition and detail, reduce the miniature appearance, add restrained color and modern noir depth through lighting, materials and shadows, with high dynamic range for detail. Keep the factory/city visibly connected to the real simulation.

Standing repository instruction: update README gameplay screenshots to actual captures from every new game build. Do not label old evidence as current. The reference image is not an asset license and is not included in the deliverable.
