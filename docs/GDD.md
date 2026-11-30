# Write-Off - Game Design Document

Exported 2026-11-30 from the [online design doc](https://claude.ai/artifact/XviSdG9Djjjcm54V8u2E5f), which stays the master copy. Change the online doc first, then export it here again.

## Overview

**Write-Off** is a first-person ship-salvage game where you run your own breaking yard on an asteroid in a planetary ring that doubles as a ship graveyard. Each morning you fly out, pick a wreck, tow it home, and take it apart for whatever it is worth. What you earn keeps you fed, watered and breathing, and what is left builds the yard.

**One-line pitch:** Hardspace: Shipbreaker, but you own the yard, every wreck is new, and the story is something you dig out of the junk.

**Name:** Write-Off is the insurance term for a ship declared a total loss. [Graveyard Orbit](https://store.steampowered.com/app/4654120/Graveyard_Orbit/), [Dead Weight](https://store.steampowered.com/app/2646720/Dead_Weight/) and [The Previous Owner](https://gg.deals/game/the-previous-owner/) were already taken.

### How it differs from Hardspace: Shipbreaker

| Aspect | Hardspace: Shipbreaker | Write-Off |
| --- | --- | --- |
| Employer | Lynx Corporation, a company that owns you | Nobody. You own the station and choose every job |
| Pressure | A debt of over a billion credits, paid off shift by shift | Daily living costs: food, water, air, power, fuel |
| Ship supply | Handed to you in the bay each shift | You scout the ring and tow your own wreck back |
| Ship variety | A small set of hand-built classes with variants | Generated hulls from manufacturer, era, role and service history |
| Sorting | Three sinks: Furnace, Processor, Barge | About a dozen material streams, graded by purity |
| Story | A scripted union arc told over the radio | Fragments found in logs, documents and the wrecks themselves |
| Time limit | A fixed shift timer | Your need for sleep, plus fuel and air |

### Design pillars

1. **Every wreck is a stranger.** No two ships share a layout, a fit-out or a history, so you have to read each one before you cut.
2. **Sorting is the craft.** Value comes from separating materials cleanly. Speed and purity pull against each other.
3. **Upkeep, not debt.** Survival costs are the pressure, and every one of them is a choice rather than a fixed bill.
4. **The story is in the junk.** The game never tells you what happened. It leaves the evidence where it fell.
5. **Freelance means your call.** You choose the wreck, the hours, the buyer, and what you keep for yourself.

### Audience and platform

Players who liked Hardspace: Shipbreaker, Opus Magnum-style optimisation, and slow environmental-story games like Outer Wilds or Return of the Obra Dinn. Sessions are about one in-game day, 40 to 60 minutes.

### Assumptions

| Assumption or decision | Status | Why it might change |
| --- | --- | --- |
| First-person EVA in zero-g, with a cockpit view for the shuttle | Assumed, low risk | Core to the Shipbreaker feel the pitch builds on |
| Single-player only, no co-op | Decided | Co-op would double the physics and save-state work |
| PC first (Steam), mouse and keyboard plus controller | Assumed, low risk | Precision cutting suits a mouse |
| Godot 4 as the engine | Assumed, medium risk | A guess from your tooling. Heavy rigid-body counts may push toward Unity or a custom physics layer |
| Sleep sets the length of a day, not a timer or the orbit | Decided | Tiredness waves need playtesting to feel fair |
| Cut parts free at joints, or slice a single panel in two | Decided | A slice never crosses a panel edge |
| The previous owner is the central mystery | Decided | They found that the ring launders liability |

## Core loop

A day lasts as long as you can stay awake. Sleep is a need like food and water, and tiredness is the clock: push on too long and your body starts making mistakes for you. The orbit still swings the station between sunlight and the planet's shadow, which sets light, power and cold, but it does not end the day.

```mermaid
flowchart LR
  dawn["Dawn: eat and check<br/>Hab. Air, water, prices"] --> scout["Scout the ring<br/>Shuttle. Scan, pick a wreck"]
  scout --> tow["Tow it home<br/>Shuttle. Beam, brake, dock"]
  tow --> brk["Break it in the jaws<br/>EVA. Drain, cut, sort"]
  brk --> sell["Bin, store, sell<br/>Bay. Tender every 3 days"]
  sell --> night["Night: read and sleep<br/>Hab. Board, ledger, runway"]
  night -->|next day| dawn
  scout -.->|too big to tow: strip parts in the field| sell
  night -.->|big wreck still clamped: eat, then skip the flight| brk
```

The dashed arrows are the two kinds of day that break the pattern.

### The day, phase by phase

1. **Dawn (in the hab).** Eat, check air, water, power and stock. Read the ring scan and the buyers' price board.
2. **Morning (shuttle).** Fly out, scan wrecks, pick one. Judge size, condition and likely value against how far it is.
3. **Tow (shuttle).** Lock the tractor beam, haul the wreck home, and line it up with the station jaws.
4. **Break (EVA in the bay).** Clamp, depressurise, drain, cut and sort. This is most of the day.
5. **Dusk (bay and storage).** Bin what you sorted, top up tanks, and decide what to keep, sell or install.
6. **Night (in the hab).** Read what you found, cook, plan, sleep. Sleep as long as you can afford. A short night saves time but starts tomorrow tired.

### Where the day branches

- **Too big to tow.** Strip the valuable parts in the field into the shuttle's cargo net, or cut the hull into sections and make several trips.
- **Big wreck in the jaws.** It stays clamped across days. You skip scouting and keep cutting, but you still eat every day.
- **Caught by the shadow.** Fly home in the dark on instruments, with ring debris much harder to see.

### Trade cadence

A supply freighter, the Tender, calls every 3 days (starting target). It buys your sorted stock and sells you supplies. Between calls you can only hold what your storage fits, so cash flow and bin space shape what you salvage.

A price relay updates buyer prices daily. Selling early to a scrap buyer is always possible, at a discount, through a cargo pod you launch on the Tender's route.

## Shuttle and tractor beam

Getting the wreck home is half the job: picking the wrong one, or towing it badly, wastes the day before a single cut. The shuttle is a secondhand utility craft with a cockpit, a small cargo net, a docking collar and one tractor beam emitter.

### Flying the ring

The ring is a band of ice and rock grains with wrecks scattered through it. It has three zones:

| Zone | Wreck density | Hazard | Typical wrecks |
| --- | --- | --- | --- |
| Outer band | Low | Low. Clear sightlines | Recent dumps, often already picked over |
| Middle band | High | Debris strikes, poor visibility | Most of the work, every era |
| Inner band | Medium | Radiation from old reactor dumps, dense ice | The oldest wrecks and the best finds |

Wrecks drift slowly and stay where you left them across saves. A dump tug arrives every so often and pushes fresh wrecks into the outer band. You can watch it from the station.

### Scanning

- **Long range:** mass, silhouette, rough age, power signature.
- **Close pass:** material mix, sealed compartments, pressurised volumes, reactor and fuel hazards.
- **Every reading is an estimate with error bars.** Better scanners narrow them, but you only know what a ship holds once you open it.

### Towing

The beam is a spring tether with a maximum pull and a heat gauge. A heavier wreck accelerates slowly and takes just as long to stop, so you plan the braking before you start the run.

- **Tumbling wrecks** must be de-spun first, with pulsed beam shots or a salvaged thruster pack clamped to the hull.
- **Fuel** scales with distance and towed mass. Reaction mass is a living cost, so a far wreck has to be worth it.
- **Collisions** on the way home crush parts and lower the wreck's value.

### Docking into the jaws

The station has an approach corridor with guide lights. Release the wreck slowly into the capture zone, then pick the clamp point: keel, frame ring or engine mount. A weak clamp point can tear loose later, when cutting shifts the load.

### Claims

Other freelancers work the ring and tag wrecks with salvage beacons. Taking a tagged wreck is possible, and costs you standing with your neighbours.

## Breaking ships

The core decision on every part is the same: take it out whole, or cut it loose fast. Unbolting keeps value and purity but costs daylight. Cutting is quick but scorches edges, leaves fasteners behind and smashes what it hits.

### Tools

| Tool | What it does | Tradeoff |
| --- | --- | --- |
| Driver | Undoes bolts, rivets and clips, and frees components intact | Slow. Keeps parts sellable and bins pure |
| Thermal cutter, precision mode | Cuts a clean line through plate or frame | Slow, with a thin clean edge |
| Thermal cutter, lance mode | Melts through anything fast | Leaves slag that lowers the grade of the piece |
| Grapple | A hand tether that pulls, swings and throws pieces | Pull strength caps the mass you can move |
| Demo charges | Splits big sections along seams | Blast damage to anything nearby |
| Drain kit | Pumps fluids into the station tank farm | Must be done before cutting any line |
| Power cell | Boots dead computers and opens powered doors | Limited charge. Competes with suit power |
| Scanner visor | Overlays for material, structure and systems | Each overlay is a separate upgrade |

### How a wreck holds together

Every ship is a graph of frames, plates and components joined by welds, bolts and clips. The scanner's structure overlay shows those joints. Cut the last joint and the piece is free, keeping whatever spin and drift it had.

Cuts work at two scales. Sever a joint to free a whole part, or slice a single panel in two to fit it down a chute or past a frame. A slice stops at the panel's edge and never runs into the next piece, so each slice adds exactly one piece to the structure graph.

The jaws hold the keel. Everything else floats once it comes loose, so cutting order matters. A big free section can drift into the bay walls, or into you.

### Hazards

- **Pressure.** Cutting into a sealed room blows it out, with you and the loose contents in the blast. Vent it through a valve or airlock first. Certain classes of ships are able to compress their atmosphere into a canister that is worth more when filled, but also more hazardous
- **Stored power.** Batteries and capacitor banks arc when cut live. Pull the breakers or drain them.
- **Fuel and oxidiser.** Lines and tanks ignite under the cutter. Drain first.
- **Coolant.** Toxic, and it ruins the grade of any bin it splashes into.
- **Reactors.** Radiation. The core must come out whole and go to a licensed buyer, or to someone less fussy.
- **Ring ice.** Old wrecks wear a crust of ice that hides joints and hazards. Melt it to see.
- **Munitions.** Military hulls can carry live ordnance.
- **Your suit.** Oxygen, suit power and temperature all run down. The suit refills only at the station.

### Where the pieces go

The bay around the jaws holds the drop points:

- **Material bins,** one per sorted stream, each showing its live purity grade.
- **Parts rack** for intact components to sell, or to install on your own station and shuttle.
- **Tank farm** for drained fluids.
- **Hazmat locker** for reactor cores, munitions and toxic waste.
- **Recovery bay** for crew remains. The chutes refuse them.
- **Mixed chute** for anything you cannot be bothered to sort. Always accepted, always cheap.
- **Keep pile** for what you take for yourself: sealed food, water, air canisters, documents.

## Materials and sorting

There are 12 material streams plus 5 special channels, and every bin is graded by purity. A clean bin of aluminium sells for several times a bin with steel bolts and foam still stuck to it. That gap is where skill turns into money.

### Material streams

| Stream | Typical sources | What spoils it | Buyer | Value |
| --- | --- | --- | --- | --- |
| Ferrous (steel alloys) | Keel, frames, old hull plate | Very tolerant | Foundry co-op | Low |
| Light alloys (aluminium, magnesium) | Interior panels, frames, ducting | Steel fasteners, foam, paint | Smelter | Medium |
| Titanium and hot-section alloys | Engine bells, pressure hulls, gear | Lance slag, mixed alloys | Smelter | High |
| Copper | Wiring, busbars, motor windings | Insulation left on | Smelter | Medium |
| Precious and rare metals | Contacts, sensors, catalysts | Comes out of electronics | Electronics reclaimer | Very high |
| Electronics | Boards, terminals, consoles | Water damage, coolant | Electronics reclaimer | Medium |
| Polymers | Seals, fittings, furniture shells | Mixed resin types | Foundry co-op | Low |
| Composites | Modern hull skins, fairings | Metal inserts | Specialist recycler | Medium |
| Glass and ceramics | Viewports, heat tiles | Breakage (intact tiles pay best) | Parts dealer | Medium |
| Insulation and foam | Wall cavities, tank jackets | Already worthless; it spoils others | Foundry co-op | Very low |
| Textiles and organics | Bedding, seats, clothing | Mould, damp | Foundry co-op, some to collectors | Very low |
| Mixed scrap | Anything unsorted | Is the contamination | Foundry co-op | Very low |

### Special channels

| Channel | What goes in | Buyer, or use | Value |
| --- | --- | --- | --- |
| Fluids | Fuel, oxidiser, coolant, water, hydraulic oil, breathing gas | The Tender, or kept: water and oxygen go straight into your own life support | Medium |
| Intact components | Pumps, thrusters, doors, seats, displays, batteries | Parts dealer, or installed on your station and shuttle | Medium to high, by condition |
| Hazardous | Reactor cores, radioactives, munitions, toxic waste | Licensed handler pays a bounty; the broker pays more and asks nothing | High |
| Data and documents | Data cores, logs, papers, personal effects | Broker, collector, or kept for the story | Varies |
| Crew remains | Crew who never left the ship | The Reserve office pays a recovery fee, with a bonus for care and identification | Low to medium, plus morale |

### Crew remains

Some wrecks still hold their crew. They are never shown graphically: a sealed suit, a covered shape in a bunk, a name tape on a sleeve. Remains are their own channel.

- **Recover with care.** Move them slowly with the grapple, never cut or strike them, and place them in the recovery bay. Rough handling lowers the payout.
- **Identify them.** Match the crew roster, the quarters, name tapes and personal effects. The history layer always knows who they were, so the evidence is there to find.
- **Send them home.** An identified crew member returned with care earns a bonus and raises morale. Sometimes their family writes back through the Tender.

### Purity grades (starting targets)

| Grade | Purity by mass | Price multiplier |
| --- | --- | --- |
| A | 98% or more | 1.0 |
| B | 90 to 98% | 0.6 |
| C | 75 to 90% | 0.3 |
| Below C | Under 75% | Pays as mixed scrap |

The bin readout shows which piece is dragging the grade down, so you can pull it back out with the grapple. Coolant is the exception: a splash spoils everything it touches, and the bin has to be washed at a cost in water.

### Compound parts

Most real parts are several materials at once. A wall panel is aluminium skin, foam fill, copper wiring and steel fasteners. You choose:

- **Strip it** on the strip bench: slow, and every material goes to its own clean bin.
- **Bin it as the main material:** fast, and the bin's grade drops.
- **Mixed chute:** fastest, near worthless.

### Automation as progression

Early on you sort everything by hand. Later station modules take over the dull, low-value work, so your attention moves to the high-value calls.

- **Shredder with magnetic and eddy-current separators.** Turns mixed scrap into grade B and C ferrous and light-alloy streams. Uses a lot of power.
- **Wire stripper.** Turns cable runs into grade A copper.
- **Smelter.** Melts grade A scrap into ingots that sell at a premium.

### Markets

Each buyer has its own grade rules and a price that drifts daily. Prices also drop as you flood a buyer: 20 tonnes of steel in one call depresses the foundry's price for a week. Choosing which buyer gets what, and when, is part of the job.

## Procedural ships

Every wreck is generated in six layers, from who built it down to what the ring has done to it since. The goal is ships that are always different but follow learnable rules. A player who has broken ten ships from one manufacturer should know where that maker hides the fuel main.

### The six layers

1. **Lineage.** Manufacturer, era and role.
   - *Manufacturer* sets the design language: hull shape vocabulary, preferred materials, fastener style, interior palette, label typeface, and quirks.
   - *Era* sets the tech and material mix. Old hulls are steel and copper heavy; newer ones are aluminium and composite with more rare metals in the electronics.
   - *Role* sets the module list: hauler, tanker, liner, mining tug, patrol, yacht, colony transport, survey ship.
2. **Layout.** A spine graph with modules attached by grammar rules: bridge forward, drive aft, reactor beside the drive, cargo midships, quarters near the bridge, airlocks on every crewed module. The hull skin is wrapped from the manufacturer's shape vocabulary.
3. **Systems.** Power, data, fuel, coolant and life-support networks are routed from sources to consumers through the room graph. Breakers, valves and junctions sit at the routing nodes. When you open a wall, the cables run where an engineer would have put them.
4. **Fit-out.** Rooms are furnished from hand-built room kits (galley, bunks, engineering, cargo racks) chosen by role, maker and crew size, with variation in each kit.
5. **Service history.** A short simulated life: owners, refits, incidents, crew, and how the ship ended up here. This layer drives both damage and story (next part).
6. **Ring time.** Years of drift: micrometeorite pitting, an ice crust, debris strikes, leaked and frozen fluids, and parts already taken by earlier scavengers.

### History writes the evidence

The history layer is the key idea. One simulated event writes both the physical state and the documents. A fire in engineering leaves scorched panels and melted cable insulation, a damage-control log entry, and a crew message about it. The evidence always agrees with the wreck you are standing in.

```mermaid
flowchart LR
  lineage[Lineage] --> layout[Layout] --> systems[Systems] --> fitout[Fit-out] --> history[History] --> ring[Ring time]
  fragment["Hand-written fragment<br/>Needs era, maker, role, zone"] -.->|history is built to fit it| history
  history --> read["What you read<br/>Logs, mail, manifests"]
  history --> see["What you see<br/>Scorch, breaches, ice"]
  ring --> see
```

History feeds both what you see and what you read. Ring time only changes what you see, which is why old wrecks say less than they show.

History events include:

- **Refits** that swap a module for another maker's, leaving mismatched bolt patterns and adapters.
- **Incidents:** fire, hull breach, collision, boarding, quarantine, mutiny.
- **Crew:** a roster with names, roles and quarters, so personal effects belong to someone.
- **Decommissioning:** scrapped by the book, abandoned, scuttled after an incident, or dumped to dodge an inspection.

### Size classes (starting targets)

| Class | Length | Examples | Jaws needed | Break time |
| --- | --- | --- | --- | --- |
| 1 | Up to 30 m | Tugs, shuttles, lifeboats | Starting jaws | Part of a day |
| 2 | 30 to 80 m | Haulers, yachts, patrol craft | Upgrade 1 | One day |
| 3 | 80 to 200 m | Liners, tankers, survey ships | Upgrade 2 | Two to four days |
| 4 | Over 200 m | Colony transports, capital hulls | Upgrade 2 plus the field rig | A week or more |

### Guarantees

A validation pass rejects and regenerates any ship that breaks these rules:

- At least one sound clamp point.
- Every interior space reachable by cutting or a door.
- Every hazard detectable by some scanner tier.
- Total value within a band for its class and zone. The average stays predictable for the economy, while single wrecks still swing high or low.

Each wreck is stored as its seed plus a record of what you changed, so the ring stays persistent without large saves.

## Survival and upkeep

Staying alive takes a large share of what you earn, from about two thirds early on to about a third late, and it never drops below 30%. The rule that keeps this from being debt under another name: no cost is a fixed bill. Every one of them is a choice between price, quality, risk and investment.

### Upkeep share of income (starting targets)

| Phase | Days | Share of income spent on upkeep | Where the rest goes |
| --- | --- | --- | --- |
| Early | 1 to 15 | 60 to 70% | Tool repairs, the first jaws upgrade |
| Mid | 15 to 60 | 45 to 55% | Station modules, shuttle upgrades |
| Late | 60 on | 30 to 40% | Class 4 projects, story leads, comfort |

Upkeep stays significant late because bigger stations cost more to run. A smelter and a shredder draw heavy power, self-sufficiency modules need filters, membranes and seed stock, and the best food is still bought in.

### What you need

Real-world figures are approximate and only set the scale.

| Resource | Daily need | Where it comes from | How you cut the cost |
| --- | --- | --- | --- |
| Food | About 2,500 to 3,000 kcal | The Tender; sealed stores found in wrecks | Cheaper rations; a hydroponics bay for fresh food |
| Water | About 3 L to drink, more for cooking and washing | The Tender; wreck tanks; ring ice | Recycler upgrades (starting target 80% recovery, up to 95%); an ice harvester and purifier |
| Oxygen | About 0.85 kg | The Tender; wreck tanks; split from water | Electrolysis, which costs power and water |
| Sleep | About 7 to 8 hours | Your bunk | A better bed, salvaged or bought, makes each hour count for more |
| Power | Station base load plus every module you run | Solar during the sunlit arc; fuel cells in shadow | More panels; salvaged batteries; not working at night |
| Shuttle fuel | Per trip, scaled by distance and towed mass | The Tender; drained from wrecks | Closer wrecks; lighter tows; better thrusters |
| Suit and tool stock | Scrubber cartridges, suit battery, cutter tips | The Tender; parts racks in wrecks | Salvaged spares; workshop repairs |
| Medical | Only after injury or radiation | The Tender | Not getting hurt |

### The choices

- **Quality or price.** Ration bricks keep you alive for least. Standard packs are neutral. Fresh food costs most and raises morale.
- **Bulk or cash flow.** Bulk is cheaper per unit, but it ties up money and storage until the next Tender call.
- **Invest or buy.** Every self-sufficiency module shows its payback time in days. A recycler upgrade might pay for itself in 12 days, if you can afford it now.
- **Salvage or safety.** Food and water from wrecks are free, but old rations can make you ill and tank water may be contaminated.
- **Rest or push.** Stimulants from the Tender hold tiredness off for a few hours. They cost money, and the crash comes later and harder.
- **Run lean.** You can skip meals or ration water to save money. The effects pile up.

### Your condition

Three stats, each with one clear job:

- **Health:** how much damage you can take. Starvation, thirst, injury and radiation drain it.
- **Tiredness:** rises with every hour awake, and faster during hard work. Only sleep clears it.
- **Morale:** delays when tiredness starts to show. Good food, a comfortable hab and finding something meaningful raise it.

### Sleep and tiredness

Tiredness shows up as mistakes that come in waves, not as a meter running out. Each wave is short. The longer you stay up, the more often waves come and the harder they hit.

| Tiredness | What a wave does | What it can cost |
| --- | --- | --- |
| Mild | Controls go sluggish for a few seconds | A clumsy tow, a bumped panel |
| Heavy | Your hand drifts while you hold a tool or steer a part out | A thruster scraped along a fuel line, a cut that wanders off its mark |
| Severe | You doze off for a moment, mid-task | The cutter keeps going and slices open a power line or a pressurised tank |

**Waves are announced.** A few seconds before each one, the view softens, your breathing slows, you yawn. A careful player stops, lets go of the tool and waits it out. The danger is being halfway through something you cannot let go of.

Sleep is a choice too. A short night saves time but starts tomorrow already tired. One more cut at the end of a long day is the classic way to lose a wreck.

### Falling short

Running out is never an instant game over. It escalates:

1. **Hunger or thirst** makes tiredness build faster, then drains health. Thirst works faster and harder than hunger.
2. **Station air** is the hard limit. When it runs out you live on suit tanks and canisters, which buys hours, not days.
3. **Distress call.** The Tender or a neighbour comes to get you. You live, but you lose the wreck in your jaws and 10% of your stored supplies. The loss never takes you below 2 days of supplies, so you always wake up with some grace. It is a one-off loss, never a balance you owe.

An optional ironman mode turns the distress call off.

### Runway

The night screen shows one headline number: days of runway, the days you can last on current stocks and cash without a single sale. It is the freelancer's real worry, and the main thing the player watches.

## Discovered story

The game never tells you what to think. There is no narrator, no cutscene and no character who explains. There is only evidence, left where it fell, and it does not always agree with itself.

### Two layers of story

1. **Every ship's own story (procedural).** The history layer gives each wreck a crew, a past and an ending, with documents to match. A captain's log, a cargo manifest that does not match the hold, a quarantine notice taped to a hatch. Most wrecks are a small, complete story you can read in an afternoon.
2. **The ring's story (hand-written).** A few authored threads, broken into fragments and seeded into generated ships. Each fragment carries requirements: era, maker, role, owner, zone. The generator builds that ship's history around the fragment, so it sits in a wreck that fits it.

### Where story is found

- **Ship computers.** Dead until you plug in a power cell. Logs, mail, maintenance records, and nav history with real coordinates. Data cores can be pulled and read at the station.
- **Paper and personal things.** A diary in a locker, a photo, a tally scratched into a bunk frame, a note in a cupboard.
- **The wreck itself.** A door welded shut from the inside, a barricade, a breach made from outside, missing escape pods, a hold full of something the manifest calls something else.
- **Serial plates.** Hull, engine and reactor serials. Look one up on the relay's public registry, and sometimes the answer is a ship that is still flying.
- **Crew remains.** Who they were is written in the roster, their quarters and what they carried.
- **Neighbours on the radio.** Rumours and opinions, never answers.

### Read it or sell it

Sealed data cores and restricted papers pay well to the broker. Read one first and the broker pays less, or refuses, because an opened core is a risk to them. Knowing costs money, and money is air. That choice ties the story to the survival economy.

### The board

Your hab wall is a corkboard. Found items pin themselves there, grouped by ship. You can draw string between pins to link them, but the game never marks anything solved.

A fragment that names a place puts a marker on your ring map. That is how you find **anchor wrecks**: a handful of hand-placed ships that carry the key fragments of each thread.

### Pacing

- **By zone.** The outer band holds recent, small stories. The oldest truths sit in the inner band, which you can only reach with upgrades.
- **By rarity.** Early fragments are ambiguous. Later ones change what the early ones meant.
- **By seed.** A new game reshuffles which wreck carries which fragment, but the truth underneath stays the same.

Starting target: a thorough player sees the shape of the whole story around day 60 to 80.

### The central mystery: the previous owner

You bought this station at auction, cheap. Its last owner left in a hurry, or never left at all: their notes, their food and their tools are still here, and their shuttle is gone. Theirs is the thread every player starts pulling on from day one.

- **Your own station.** Their stashes hide behind panels and inside the walls. You find them as you strip and rebuild modules, so upgrading the station is also reading it.
- **Their marks in the ring.** Some wrecks still carry their old salvage beacons or their scratched tallies. Each one is a place they went, and a few are anchor wrecks.
- **The neighbours.** Each knew them differently: a friend, a rival, someone they owed. Their accounts do not agree.
- **Their shuttle.** The last anchor wreck, deep in the inner band. What you find there ends the thread.

### What they found: the ring launders liability

The ring is where ships' liabilities go to die: debts, crimes, insurance claims, wages owed to crews. Scrapping a ship here on paper closes every one of those files. The evidence that something else happened stays out here, frozen into the hulls.

The first questions the player stumbles into:

- Why is a ship that was reported lost with all hands in deep space sitting intact in the ring?
- Why does this hull wear the serial plates of a ship that is still flying?

### What the evidence looks like

- **Wrong plates.** A hull wearing another ship's serials. A player who has learned the makers can spot it: a Corvane hauler carrying Meridian plates. The relay's public registry lists the ship on those plates as active, under a new name.
- **Lost, but here.** A ship reported lost, insured and paid out, sitting in the ring with its fittings intact. Whether its crew is still aboard says what really happened.
- **Dates that do not fit.** An inspection certificate signed after the scrapping date. A dump tag older than the last log entry.
- **Edited logs.** A damage-control log with a gap where the incident should be.

The generator needs two new history events for this: re-plating, and a false loss report.

### What the player decides

The game never confirms any of these:

- Who signs the dump tags, and who pays for them.
- Whether the previous owner was part of it, tried to stop it, or tried to profit from it.
- What to do with what they found.

### Rules that keep it from being a lecture

- Every faction has mixed motives: the dumping authority, insurers, crews, and freelancers who took money to look away.
- Some documents lie. A log written to cover something up reads differently once you know.
- The game never confirms your conclusion. The only ending is a choice: sell what you found to the broker, send it to someone who will publish it, or keep it.

## Station and progression

You grow the yard two ways: buy upgrades from the Tender's catalogue, or build them from parts you pulled out of wrecks. Building from junk is cheaper and slower, and it is the most freelance thing in the game. A liner's galley becomes your kitchen. A hauler's battery bank carries you through the shadow.

### Station modules

| Area | Early | Mid | Late |
| --- | --- | --- | --- |
| Jaws | Class 1 clamps | Class 2 clamps | Class 3 clamps, plus a field rig for Class 4 |
| Bay | Hand sorting, 6 bins, floodlights | Strip bench, 12 bins | Full stream set, bin washer |
| Processing | None | Wire stripper, shredder with separators | Smelter |
| Storage | Small bins, small tank farm | Cold store for food | Large tank farm, hazmat vault |
| Life support | Basic recycler, bought oxygen | Better recycler, electrolysis | Ice harvester and purifier, hydroponics |
| Power | Small solar array, fuel cells | Salvaged battery banks | Large array; a salvaged reactor, if you dare |
| Workshop | Repairs | Install salvaged components | Build modules from salvaged parts |
| Comms | Price relay | Neighbour radio | Long-range scan of new dumps |
| Hab | A bunk and a heater | Salvaged furniture and decor | A home that raises morale every night |

### Shuttle upgrades

- Tractor beam pull and heat capacity
- Thrusters and fuel tank size
- Scanner tiers, which narrow the value and hazard estimates
- Cargo net size for field salvage
- Hull plating against debris strikes
- Floodlights and instruments for flying in shadow
- Radiation shielding for the inner band

### Tool and suit upgrades

- Cutter power, and a cleaner lance mode that leaves less slag
- Driver speed
- Grapple pull strength and tether length
- Scanner visor overlays: material, structure, systems
- Suit oxygen, battery and radiation shielding

### Standing

- **Buyers** trust you more as you deliver clean, consistent grades. Trust means better prices, and access to contracts.
- **Neighbours** are your rivals and your safety net. Standing with each one rises when you help, trade fairly and leave their tagged wrecks alone. It falls when you jump their claims or undercut them.
  - **Liked:** they share leads, gift you good wrecks by towing them toward your station or marking them on your map, and come when you call for help.
  - **Disliked:** they set traps. A compartment rigged to blow, a fuel line left open, a false beacon that draws you far out on low fuel. A careful close scan always shows the trap.

### Contracts

Contracts are offers, never assignments. Take them or ignore them.

- "An intact drive thruster from an early-era hauler."
- "200 kg of grade A titanium within 6 days."
- "Find the wreck of a named ship and bring back its data core, unread."

### Long-term goals

The game is open-ended. These are the goals that pull a player through it:

- Break your first Class 4 hull, a project that takes a week or more.
- Reach the inner band and the oldest wrecks.
- Push upkeep down to its floor and build a home you like.
- Follow the ring's story to the end and decide what to do with it.

## World and setting

The setting is small on purpose: one ring, one station, a few neighbours and a supply ship. Everything bigger, like the companies, the registry and the worlds the ships came from, arrives only as evidence. All names below are placeholders.

### The place

- **Orrin**, a gas giant far from any settled world.
- **The ring**, officially the Orrin Disposal Reserve, locally just "the Bone Ring". It is a natural ring of ice and rock, declared a disposal site decades ago. Nobody needs the orbit, and the ring's grains hide wrecks from casual tracking.
- **Your station**, bought at auction and cut into the edge of a small moonlet that orbits within the ring. You name it on day one.

### Who is out there

| Who | What they are to you |
| --- | --- |
| The Tender | The supply freighter that calls every 3 days. Its captain is the person you talk to most. |
| Neighbours | 3 to 5 other freelance stations. Each has a specialty and a temper: one only breaks tankers, one runs a still, one is a retired engineer who knows every maker's habits. |
| The Reserve office | Issues your licence, tags new dumps, and inspects now and then. Distant and procedural. |
| Dump tug crews | Push fresh wrecks into the outer band. They do not stop to talk. |
| Buyers | The foundry co-op, the smelter, the electronics reclaimer, the parts dealer, the licensed handler, the collector, and the broker. All reached through the Tender and the price relay. |

### Manufacturers (first four)

Ships span about 150 years of manufacture in three eras. Each maker is a set of rules the generator follows and the player learns.

| Maker | Era | Design language | Quirk the player learns |
| --- | --- | --- | --- |
| Halvorsen Yards | Early | Heavy steel, overbuilt frames, riveted plate | Fuel mains run under the cargo deck |
| Corvane Haulage | Early to middle | Cheap haulers, refitted again and again | Expect another maker's module bolted on somewhere |
| Meridian Kinetic | Middle | Aluminium, standard modules, labelled everything | Breakers and valves are always at module joints |
| Sato-Brandt | Late | Composite liners and yachts, hidden panels | Junction boxes hide behind ceiling trim |

## Art, audio and feel

The tone is quiet, solitary and working-class: melancholy, but warm. It is not horror. The ring is beautiful, the work is hard, and the wrecks were people's homes.

### Visual direction

- **Light.** The gas giant fills half the sky. Sunlight is low and hard, ring grains glitter, and the shadow pass is true black with only floodlights and ring-shine.
- **Materials you can read by eye.** Each stream has a clear look: grey and rust for steel, bright dented aluminium, blue-straw heat tint on titanium, orange copper runs, matte weave on composites. The scanner confirms what the eye already guessed. Sorting depends on this.
- **Makers you can read by silhouette.** From the shuttle, a Halvorsen hauler and a Sato-Brandt yacht should never be confused.
- **Lived-in interiors.** Worn, personal, frosted over in old wrecks, styled by maker and era.

### Audio

- **Vacuum is quiet.** You hear the cutter through your suit and through the hull you are touching, plus your own breathing.
- **The radio** carries the Tender, your neighbours and the relay.
- **Found music.** Music players and data cores sometimes hold songs. They become your hab's playlist, a collection that fills up over the game.

### Interface

As much as possible is in the world: a wrist display for suit stats, visor overlays for the scanner, grade readouts on the bins themselves, the corkboard on the hab wall, and the ledger on the hab terminal.

## Scope and risks

Build the breaking first and prove it is fun with one hand-built ship before any generator exists. Every other system leans on that.

### MVP slice

- One role (hauler) in Class 1 and 2, from 2 makers (Halvorsen, Meridian) and 2 eras.
- Generator layers 1 to 5, with a basic ring-time pass.
- 6 material streams, plus parts, fluids and the mixed chute. Grades A to C.
- Driver, cutter in both modes, grapple, and the material overlay.
- Shuttle with scanning, towing and docking.
- Food, water, air, sleep, power and fuel. The Tender every 3 days. One buyer per channel.
- Procedural ship documents, plus about 10 hand-written fragments of the previous-owner thread.

**The slice passes when** playtesters say 10 generated haulers in a row each felt different, and when runway is the number they check every night over a 7-day run.

### Milestones

1. **Breaking prototype.** One hand-built ship, cutting, grapple and bins. Is cutting and sorting fun on its own?
2. **Generator prototype.** Layers 1 to 3 for one role. Are generated ships readable, and do they hold together?
3. **Vertical slice.** The MVP above.
4. **Economy pass.** All resources, the choices, runway, and tuning of the upkeep share.
5. **Story systems.** History writes evidence, fragment placement, the board, anchor wrecks.
6. **Content.** More makers and roles, Classes 3 and 4, all three zones, the neighbours.
7. **Release.** Polish, onboarding, ironman mode.

### Risks

| Risk | Why it matters | Mitigation |
| --- | --- | --- |
| Upkeep feels like debt with a new name | It would undo the main change from Shipbreaker | Every cost is a choice; payback shown in days; playtest question: "did you feel taxed, or did you feel you were deciding?" |
| Generated ships feel samey or broken | Variety is the pitch | Hand-built room kits, maker rules, the validation pass, and a batch preview tool built early |
| Sorting 17 channels gets tedious | It would turn the craft into a chore | Automation as progression, the mixed chute always open, bins that show what spoils them |
| Tiredness waves or neighbour traps feel unfair | Losing a wreck to something you could not see coming feels like the game cheating | Every wave is announced seconds ahead and you can always let go; every trap shows on a careful close scan |
| Too many free physics bodies in the bay | Frame rate falls as a ship comes apart | Sleep idle pieces, merge welded clusters into one body, cap active bodies, and test Jolt physics in Godot early |
| Authored fragments clash with procedural history | Contradictions break trust in the evidence | Fragments declare requirements, the generator builds around them, and validation checks for conflicts |
| Panel slicing is hard to build | Real-time mesh slicing is expensive and fragile | A slice never crosses a panel edge, so each one is a single plane cut through a single mesh |
| Scope | Procgen, survival, story and physics are four big systems | Build in milestone order, and cut content before cutting a system |
