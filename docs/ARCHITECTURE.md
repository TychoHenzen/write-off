# Architecture

Write-Off keeps its rules in a plain C# library and uses Godot as the layer that shows them and takes input. This page explains that split, how a frame flows through it, and where each kind of code lives. The rules for writing code inside each layer are in [CODING_STANDARD.md](CODING_STANDARD.md).

## Projects

```mermaid
flowchart LR
  game["WriteOff.csproj<br/>Game/: Godot nodes and scenes"] --> core["WriteOff.Core.csproj<br/>Core/: game rules"]
  tests["WriteOff.UnitTests.csproj<br/>UnitTests/"] --> core
  game -. reads .-> data["Data/*.json<br/>tunables"]
  tests -. reads .-> data
```

| Project | Folder | Engine | Built by |
| --- | --- | --- | --- |
| `WriteOff` | repository root, game code in `Game/` | Godot.NET.Sdk 4.7.1 | Godot, and `dotnet build WriteOff.sln` |
| `WriteOff.Core` | `Core/` | none | the game build, the tests, and CI |
| `WriteOff.UnitTests` | `UnitTests/` | none | `dotnet test` |

Dependencies point one way: Game to Core. Core cannot see Godot because its project has no Godot reference, so the split is checked by the compiler on every build, and `ArchitectureTests` checks it again in the test run.

`WriteOff.csproj` sits at the root, where Godot expects it, and its default glob would compile every `.cs` file below it. It removes `Core/**` and `UnitTests/**` from that glob, and both folders carry a `.gdignore` so Godot neither imports them nor writes `.uid` files for them.

## What each layer owns

**Core owns the rules and the state they act on.** That means the structure graph of a wreck, what each tool may do to a joint, how grades are computed, how the player's suit thrusters respond to input, and how many physics bodies may be awake. Core holds no positions that change every frame and makes no physics calls.

**Godot owns the frame.** It renders, runs Jolt physics, reads the mouse and keyboard, and holds every transform and velocity. When a rule needs one of those values, the node passes it in as an argument.

**Data owns the numbers.** Every tunable lives in `Data/<system>.json`. A node reads the file at startup and passes the text to Core, which parses and validates it.

## How a frame flows

```mermaid
sequenceDiagram
  participant Input as Godot input
  participant Node as Game node
  participant Core as Core rule
  Input->>Node: key, mouse, physics state
  Node->>Core: call with plain values (System.Numerics, ids, seconds)
  Core-->>Node: result: what changed
  Node->>Node: apply to nodes and bodies
```

Core returns results and never calls back. A node that cut a joint gets back the pieces that came loose and creates bodies for them. Because the rules are plain method calls with plain values, every one of them runs in a unit test with no engine.

## Folders

| Folder | Contents |
| --- | --- |
| `Core/<Area>/` | One folder per rules area, which is also its namespace (`WriteOff.Core.<Area>`) |
| `Game/<Area>/` | The nodes, scenes and scripts for that area |
| `Game/Common/` | Shared adapters: vector conversion, data-file loading, input bindings |
| `Game/Smoke/` | Scripted checks for the headless smoke run |
| `Game/Stress/` | The physics stress scene, and the breakup of the hauler it shares with the smoke run |
| `Data/` | Tunables, one JSON file per system, plus hand-built content such as ship blueprints |
| `UnitTests/<Area>/` | Tests, mirroring `Core/` |
| `UnitTests/Support/` | Shared test builders |

## Testing tiers

| Tier | Covers | Runs |
| --- | --- | --- |
| Unit tests | Every Core rule, every data file | `dotnet test`, in CI on every pull request, with the coverage gate |
| Headless smoke run | The main scene runs without errors, and each scripted check in `Game/Smoke/` drives the game and passes | `node tools/godot-smoke/smoke.mjs`, in a copy of the project, locally and in CI on every pull request |
| Physics stress | Frame time against piece count, with every piece awake and under the cap | `node tools/godot-stress/stress.mjs`, which runs `dotnet build WriteOff.csproj` first and then `Game/Stress/PhysicsStress.tscn` headless at a fixed 60 fps, by hand when physics or per-frame work changes |
| Play | Feel: is cutting and sorting fun | The owner, at each milestone gate |

gdUnit4 scene tests come in only when a behaviour exists only in the engine and carries enough risk to need one.
