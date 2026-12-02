# Coding standard

This standard covers every C# file in `Core/`, `Game/` and `UnitTests/`, and section 2 also covers the scripts under `tools/`. `addons/` is a synced copy of another repository and is exempt. The layer split itself is described in [ARCHITECTURE.md](ARCHITECTURE.md).

Most rules below are enforced by a CI gate. The rest are checked in review with the checklist at the end.

## 1. Where code goes

| Layer | Folder | Holds | May reference |
| --- | --- | --- | --- |
| Rules | `Core/` (`WriteOff.Core.csproj`) | Every game rule: structure graphs, tools, grading, motion, budgets | The .NET base library only |
| GUI | `Game/` (`WriteOff.csproj`) | Godot nodes and scenes: input, rendering, physics bodies, sound | Core and Godot |
| Data | `Data/*.json` | Every tunable number, one file per system | Nothing |
| Tests | `UnitTests/` | Tests of Core | Core only |

The test for where a line belongs: if it decides something about the game and can be written without a Godot type, it goes in Core. A node reads input and engine state, asks Core what happens, and shows the answer.

## 2. Limits the CI gates enforce

CI fails a pull request on any of these. Run the local checks (section 8) before pushing.

| Gate | Limit |
| --- | --- |
| Build | No warnings. CI builds with `-warnaserror`, analyzers at `8.0-recommended`, code style enforced in the build. |
| Format | `dotnet format` reports no changes. |
| Coverage | Core keeps 95% line and 90% branch coverage. |
| quality-guard | A pull request adds no medium or high finding. When the files it changes already hold findings, it also removes at least one medium or high one, or three low ones. |

The quality-guard limits for C#, so code is written to them from the start:

- A line is at most 120 characters.
- A file is at most 99 lines by `wc -l`, test files included, because the gate counts the empty line after the final newline toward its limit of 100. Split along a real responsibility, never into `partial` files.
- A method is at most 30 lines, with cyclomatic complexity at most 5 and nesting at most 3.
- A method takes at most 3 parameters. Bundle values that travel together into a record.
- One top-level type per file, named like the file. Nested private types are fine.
- No `else` after an `if`. Return early with a guard clause, or use a ternary or a switch expression.
- No boolean parameter that switches behaviour. Split the method or pass a named enum.
- No unnamed tuple in a signature. Declare a `readonly record struct`.
- No public member that nothing uses, and none that only tests use. Add a member together with its first production caller.
- No instance method that never touches instance state. Make it `static`.
- No six-line block repeated in two places.
- No commented-out code, no comment that restates the code, no bare `TODO`.

The gate scans the `.mjs` scripts under `tools/` as well. It holds each non-C# source file it scans, here those scripts, to 80 characters a line, not 120. A script keeps the file length, function length, complexity, nesting, parameter and `else` limits above, with the same numbers.

## 3. Core rules

- **No engine.** Core has no Godot reference, so engine types cannot compile there. `ArchitectureTests` also fails if one appears.
- **Math.** Use `System.Numerics` (`Vector2`, `Vector3`, `Quaternion`) for geometry and motion, in `float`. Accumulate mass and value in `double`.
- **Units.** All quantities are SI: metres, kilograms, seconds, newtons, radians. A doc comment names the unit of every public quantity whose name does not.
- **Time.** Time comes in as a `deltaSeconds` argument. Core never reads a clock.
- **Determinism.** The same inputs give the same outputs. Randomness takes a seed. Output order never depends on hash order: sort by id.
- **State.** Values are immutable records or `readonly record struct`s. A mutable aggregate (such as a structure graph) owns its state privately and changes only through its own methods. Collections go out as `IReadOnlyList` or `IReadOnlyDictionary`.
- **No static mutable state.** Static members are constants or pure functions.
- **Results, not callbacks.** A Core method returns what changed. It raises no events and calls back into no node. The node applies the result.
- **Ids.** Entities are referred to by typed ids (`readonly record struct PieceId(int Value)`), never by bare integers.
- **Errors.** An expected game outcome, such as a tool that cannot work a joint, is a return value. A bad data file throws `InvalidDataException` naming the file and the value. A programmer error throws `ArgumentException` or `InvalidOperationException`.

## 4. Tunables

- Every number a designer might change lives in `Data/<system>.json`, one file per system. Code holds no inline numbers other than 0, 1 and mathematical constants.
- Each file maps to an `ITunables` record in Core, read through `TuningJson.Parse`. Names are `snake_case`. A missing value, an unknown name or an out-of-range number fails the load with every problem listed.
- Plain JSON only, no comments, so Godot and any JSON tool can read the files. A vector is an object, `{ "x": 0, "y": 0, "z": 1 }`, and every component is required.
- Input bindings are data too: `Data/controls.json` binds every action, and the help overlay lists them from that file.
- The game and the tests read the same files. Tests never keep their own copies of real tunables.

## 5. Godot layer rules

- **Nodes are adapters.** A node script reads input and engine state, calls Core, and writes the result back into nodes. It holds no thresholds, grades or rule branches.
- **Convert at the edge.** Godot and `System.Numerics` vectors convert through `Game/Common` helpers, never inline.
- **Data at startup.** A node reads its data file once, through the shared loader, and hands the parsed record to Core.
- **Scenes.** Keep scenes small. Build repeated geometry from data in code. Reference scripts by path. Commit every `.uid` and `.import` file.
- **Exports.** `[Export]` wires nodes together in a scene. Tunables never go in `[Export]` fields: they go in `Data/`.
- **Presentation is a scene resource.** Materials, colours, meshes and other looks live as resources in the scene and reach code through `[Export]`. They change how the game looks, never how it plays, so they are not tunables.
- **Engine-only behaviour** (physics bodies, raycasts, rendering) is checked with the headless smoke run in section 8.
- **Scripted checks.** A scene in `Game/Smoke/` drives the game through `Game/Smoke/SmokeChecks` the way a player would (`Hold` for held controls, `Tap` for a key press, which goes through `Input.ParseInputEvent` because `Input.ActionPress` sends no input event) and `Game/Smoke/SmokeGui` (`Click` for a button, `Type` for words, after `SizeWindow`, because a headless window is 64 x 64 pixels), throws on a failed expectation, and prints `SMOKE OK: <scene name>` at the end. The smoke run runs every one.

## 6. Tests

- Every public Core type is tested through its public API. Test files mirror Core's folders, one `<Type>Tests` class per type.
- Test methods are `static`. Shared setup lives in static builders under `UnitTests/Support/`.
- Names read `Method_Condition_ExpectedResult`. Arrange, act and assert are separated by blank lines. One behaviour per test.
- A theory never takes an expected `bool`. Write one theory for the accepted cases and one for the rejected ones.
- Invariants get property tests with FsCheck: conservation of mass and area, determinism, order independence.
- Each data file has a test that loads the real file and checks it parses and validates.
- No sleeps, no clocks, no unseeded randomness, no file access beyond the copied `Data/` files.

## 7. Style

- `dotnet format` and `.editorconfig` decide layout. File-scoped namespaces, namespaces match folders, private fields are `_camelCase`.
- Comments explain why, never what. Write `ASSUMPTION: <what and why>` on a line that guesses beyond the design, and list it in the pull request.
- Source, docs and commit messages are ASCII only: no em dashes, curly quotes or arrows. This machine double-encodes them.

## 8. Local checks

Run these before every push. They are the commands CI runs.

```powershell
dotnet build WriteOff.sln -c Release -warnaserror
dotnet format WriteOff.sln --verify-no-changes --exclude addons/
dotnet test UnitTests/WriteOff.UnitTests.csproj -c Release -p:CollectCoverage=true
```

Then scan the changed files with quality-guard, and run the headless smoke run. It works in a copy of the project, so it is safe while the editor is open:

```powershell
node tools/godot-smoke/smoke.mjs --godot=<Godot .NET console exe> --copy-sidecars
```

`--copy-sidecars` copies the `.uid` files the import made for new scripts back into the project, ready to commit.

## 9. Review checklist

- Does any node decide something about the game? Move it to Core.
- Is every new number in `Data/`?
- Is every new Core type tested, including its failure paths?
- Is any public member used only by tests, or by nothing?
- Are the `ASSUMPTION:` lines listed in the pull request?
- Did the local checks and the quality scan pass at the pushed head?
