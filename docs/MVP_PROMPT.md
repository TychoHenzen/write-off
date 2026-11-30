# Prompt: build the Write-Off MVP

Paste everything below the line into a new Claude Code session opened in this repository.

---

You are building the MVP of Write-Off, a first-person ship-salvage game, in this Godot 4.7.1 .NET (C#) project. The design is in `docs/GDD.md`. The MVP is the GDD's "MVP slice", reached through the first three milestones in its "Scope and risks" section: a breaking prototype, a generator prototype, then the vertical slice.

## Read first

1. `CLAUDE.md`: build commands, the Godot binary, the Assets submodule and the Asset Manager rules.
2. `docs/GDD.md`, all of it, once. These sections define the MVP: Core loop; Shuttle and tractor beam; Breaking ships; Materials and sorting; Procedural ships; Survival and upkeep; Discovered story (through "What the evidence looks like"); Scope and risks.

## Where the project stands

- An empty Godot project: no scenes, no game code, no tests, no main scene.
- `addons/asset_manager` is enabled. It is a synced copy of a fork, so never edit it here.
- `Assets/` is the private asset submodule and holds only its README. Graybox everything first. Pull art in through the Asset Manager only when a milestone needs it.

## How to work

- Build in milestone order. Do not start a milestone until the user has played the previous one and said go. Each milestone ends in a question only a player can answer.
- Run each milestone through the dod-guard flow in `CLAUDE.md`: the milestone is a parent PBI, and its done-when items are its child PBIs, each on its own branch and pull request. Every pull request leaves the game playable.
- Keep the rules out of nodes. Structure graphs, grading, generation, survival and the economy are plain C# with no Godot types, so they run and test without the engine. Nodes read and drive them.
- Test the rules in a plain .NET test project (`UnitTests/`), and test scenes with gdUnit4 only where a behaviour exists only in the engine. `C:\Development\Projects\cardcleaner` uses this split if you want a model.
- Everything generated is deterministic from a seed: same seed, same ship, same documents.
- The GDD's numbers are starting targets. Keep every tunable number in one data file or resource per system, never inline.
- When the GDD is silent and the choice changes the work, ask the user. Otherwise pick, write an `ASSUMPTION:` comment on the spot, and list it in the pull request.
- If building shows that a GDD rule does not work, say so and propose a change. Do not quietly build something else.

## Decisions to confirm at kickoff

The GDD's MVP list leaves these open. Put these defaults to the user before milestone 1 and wait for a yes or a change:

1. **The six material streams.** Default: ferrous, light alloys, copper, electronics, polymers, and insulation and foam. A wall panel (aluminium skin, foam fill, copper wiring, steel fasteners) then spans four bins, which is what gives the strip-or-bin choice its weight.
2. **Draining and hazards.** The MVP tool list has no drain kit and names no hazards, but the fluids channel needs a way to drain, and severe tiredness waves need something to go wrong. Default: the drain kit, fuel lines and tanks that ignite when cut live, and sealed rooms that blow out when cut. The other hazards wait.
3. **Zone.** Default: one zone, the middle band.
4. **Controls.** Default: mouse and keyboard only. Controller support waits.

## Milestone 1: breaking prototype

One hand-built ship, the bay, the jaws and the bins. No generator, no shuttle, no survival.

Done when:

1. The player moves in first-person zero-g EVA around the bay: thrust on all axes, roll, and a brake.
2. The ship is a structure graph of frames, plates and components joined by welds, bolts and clips. The structure overlay shows the joints.
3. The driver undoes a bolt or clip and keeps the part intact. The cutter's precision mode severs a weld with a clean edge. Lance mode severs anything faster and leaves slag that lowers the piece's grade.
4. Cutting across a panel slices it in two along a single plane. The cut stops at the panel's edge, and the graph gains exactly one piece.
5. When its last joint goes, a piece floats free with the spin and drift it had. The jaws hold the keel.
6. The grapple pulls, swings and throws pieces, capped by mass.
7. Pieces go to the six material bins, the parts rack, or the mixed chute, and drained fluids go to the tank farm. Each bin shows its purity by mass and its grade (A 98% or more, B 90 to 98%, C 75 to 90%, below C pays as mixed scrap), and names the piece dragging the grade down.
8. A compound part can be stripped on the strip bench into its materials, binned as its main material, or sent down the mixed chute.
9. The material overlay colours every piece by its material.
10. A stress scene breaks a ship into many free pieces with idle pieces sleeping, welded clusters moving as one body, and a cap on active bodies. The pull request reports frame time against piece count, and the count where 60 fps breaks.

Gate: the user breaks the ship and answers "is cutting and sorting fun on its own?"

## Milestone 2: generator prototype

Generator layers 1 to 3 (lineage, layout, systems) for the hauler role, plus the validation pass and a batch preview tool.

Done when:

1. A seed produces a hauler: a maker and era, a spine layout with modules attached by the GDD's grammar rules, and power, data, fuel and coolant networks routed through the rooms.
2. The output is the same structure graph milestone 1 breaks, so the same tools break every generated ship.
3. The validation pass rejects and regenerates a ship that has no sound clamp point, has an interior space that cutting or a door cannot reach, or falls outside its value band. A unit test per rule feeds it a ship built to break that rule.
4. A batch preview (an editor tool or a debug scene) shows N seeds side by side with their stats, so variety and failures can be judged at a glance.
5. A test proves the same seed gives the same ship on every run.

Gate: the user looks at a batch and breaks a few. Are generated ships readable, and do they hold together?

## Milestone 3: the vertical slice

The GDD's MVP slice, in full. Done when:

1. **Ships.** Hauler role, Class 1 and 2, two makers (Halvorsen and Meridian) and two eras. Layers 1 to 5, plus a basic ring-time pass (pitting, an ice crust, frozen leaks). Layer 4 furnishes rooms from hand-built room kits. Layer 5 simulates a short service history, and each event writes both the wreck's state and its documents.
2. **Shuttle.** Fly from the station into the ring. A long-range scan (mass, silhouette, rough age, power signature) and a close pass (material mix, sealed and pressurised compartments, hazards), each shown as an estimate with error bars. The tractor beam is a spring tether with a maximum pull and a heat gauge. Pulsed beam shots de-spin a tumbling wreck. Fuel scales with distance and towed mass. Collisions crush parts and lower value. Docking: release into the capture zone, pick a clamp point, and a weak one can tear loose later.
3. **Materials.** The six streams plus parts, fluids and the mixed chute, graded A to C.
4. **Survival.** Food, water, air, sleep, power and fuel, with the daily needs and sources in the GDD's tables, and the choices that need no station module: quality or price, bulk or cash flow, salvage or safety, rest or push, and running lean. Health, tiredness and morale as the GDD defines them. Tiredness waves at all three levels, each announced a few seconds ahead so a careful player can let go. Falling short escalates as the GDD describes and ends in the distress call: the player loses the wreck in the jaws and 10% of stored supplies, never below 2 days of supplies.
5. **Trade.** The Tender calls every 3 days, buys sorted stock and sells supplies. One buyer per channel. Prices update daily on the relay.
6. **The day.** Dawn, scout, tow, break, bin and sell, night, as in the GDD's core-loop diagram, including both branch days: stripping parts in the field, and cutting on at a wreck still clamped from yesterday. The night screen's headline number is days of runway.
7. **Story.** Procedural documents from the history layer (logs, manifests, mail, notes) that always agree with the wreck they are found in. About 10 hand-written fragments of the previous owner's thread, each with requirements the generator builds a ship around. Draft the fragments from the GDD's sections on the previous owner, on what they found (the ring launders liability), and on what the evidence looks like, and give them to the user to review before you wire them in. The story is theirs.
8. **Saves.** Each wreck is stored as its seed plus a record of what changed. Saving halfway through a break and loading restores the wreck as it was.
9. **A 7-day run plays end to end** with no crash and no dead end, and a scripted test fast-forwards through one.

Gate: the GDD's pass condition. Playtesters say 10 generated haulers in a row each felt different, and runway is the number they check every night over a 7-day run. That call is the user's. Your job ends when the build is ready for it.

## Out of scope

Everything in milestones 4 to 7: the full economy pass, the board and anchor wrecks, other roles and makers, Classes 3 and 4, the other zones, neighbours, claims and traps, crew remains, the hazardous and data channels, station modules and automation, upgrades, contracts, ironman mode, onboarding and polish. If one of them turns out to be needed early, ask first.
