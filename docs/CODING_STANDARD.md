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
| Coverage | Core keeps the line and branch coverage in the table below. |
| quality-guard | A pull request adds no finding that blocks, and meets the fix quota when the files it changes already hold findings. The table below gives both. |

The numbers the coverage and quality-guard gates apply:

<!-- gate-limits:begin -->
| Limit | Value |
| --- | --- |
| Line length, C# | at most 120 characters |
| Line length, other scanned files | at most 80 characters |
| File length | at most 99 lines by `wc -l` (the scanner's own limit is 100) |
| Method length | at most 30 lines |
| Cyclomatic complexity | at most 5 |
| Nesting depth | at most 3 |
| Parameters per method | at most 3 |
| Top-level types per file | at most 1 |
| Repeated block | a 6-line block may occur this many times: 1 |
| Core coverage | at least 95% line, 90% branch |
| Findings that block a pull request | new ones of severity medium or higher |
| Fix quota, when changed files already hold findings | remove 1 medium or high, or 3 low |
<!-- gate-limits:end -->

`node tools/ci/gate-limits.mjs --scanner=<dod-guard checkout at the ci.yml pin>` checks the table above and `--write` rewrites it, so never edit it by hand. It reads the pinned scanner (thresholds, line widths from `.editorconfig`, gate defaults), the gate step in `.github/workflows/ci.yml` and `Threshold` in `UnitTests/WriteOff.UnitTests.csproj`. CI runs it on every pull request.

The quality-guard rules for C#, so code is written to them from the start:

- Keep lines, files and methods within the table, along with its other limits.
- The file limit counts test files too. Its `wc -l` figure is below the scanner's own because the gate counts the empty line after the final newline. Split along a real responsibility, never into `partial` files.
- Bundle parameters that travel together into a record.
- Name each file like its top-level type. Nested private types are fine.
- No `else` after an `if`. Return early with a guard clause, or use a ternary or a switch expression.
- No boolean parameter that switches behaviour. Split the method or pass a named enum.
- No unnamed tuple in a signature. Declare a `readonly record struct`.
- No public member that nothing uses, and none that only tests use. Add a member together with its first production caller.
- No instance method that never touches instance state. Make it `static`.
- Do not repeat a block of lines. The table gives the block size.
- No commented-out code, no comment that restates the code, no bare `TODO`.

The gate scans the `.mjs` scripts under `tools/` as well. It holds each non-C# source file it scans, here those scripts, to the table's line length for other scanned files, not the C# one. A script keeps the file length, method length, complexity, nesting, parameter and `else` limits, with the same numbers.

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
- **Scripted checks.** A scene in `Game/Smoke/` drives the game through `Game/Smoke/SmokeChecks` the way a player would (`Hold` for held controls, `Tap` for a key press, which goes through `Input.ParseInputEvent` because `Input.ActionPress` sends no input event) and `Game/Smoke/SmokeGui` (`Click` for a button, `Type` for words, after `SizeWindow`, because a headless window is 64 x 64 pixels), throws on a failed expectation, and prints `SMOKE OK: <scene name>` at the end. The smoke run runs every one. The bay starts with the generated hauler, so a check that drives parts by id sets the bay's `ShipFile` to `hauler.json`, the hand-built ship.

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

Run these before every push. Each block below is one job of `.github/workflows/ci.yml`, in its order, so together they are every check `ci.yml` runs. `ci.yml` is the source of truth: a change to a job there changes this section in the same pull request, and a version or commit a command names is the one `ci.yml` names. This section is the one written list of those checks: `node tools/ci/listed-checks.mjs` fails CI when a job of `ci.yml` has no block here, or runs a command that its block does not give with the same words. The words that may differ on purpose, such as `--no-restore`, are in `tools/ci/listed-checks/commands.mjs`.

`.github/workflows/codeql.yml` (CodeQL) runs on GitHub only and has no local command.

Build (job `build`):

```powershell
dotnet build WriteOff.sln -c Release -warnaserror
```

Format check (job `format`). The first line tests the retry wrapper that CI runs `dotnet format` through:

```powershell
node tools/ci/retry-known-flake.test.mjs
dotnet format WriteOff.sln --verify-no-changes --exclude addons/
```

Unit tests with the coverage gate (job `unit-tests`). The coverlet collector measures Core, and `UnitTests/Coverage.targets` fails the run when it wrote no coverage report or Core is under its bounds:

```powershell
dotnet test UnitTests/WriteOff.UnitTests.csproj -c Release --collect "XPlat Code Coverage"
```

Smoke script fixture and the headless smoke run (job `godot-smoke`). The fixture runs the smoke script against stand-ins for dotnet and Godot. The run works in a copy of the project, so it is safe while the editor is open:

```powershell
node tools/godot-smoke/smoke.test.mjs
node tools/godot-smoke/smoke.mjs --godot=<Godot .NET console exe> --copy-sidecars
```

`--copy-sidecars` copies the `.uid` and `.import` files the import made for new sources back into the project, ready to commit. CI runs without it, so there the run fails on each such file the commit lacks.

NuGet vulnerability check (job `dependency-audit`). Run it after the build above, which restores the packages. The command exits 0 even when it finds a vulnerable package, and CI fails when a package line carries a severity (Critical, High, Moderate or Low) and an advisory URL, so read the output for such a line:

```powershell
dotnet list WriteOff.sln package --vulnerable --include-transitive
```

Asset Manager sync, smoke script, capture script, stress watcher, gate limits, listed checks and saved ship recorder fixtures (the last builds and runs `tools/snapshots` with the .NET SDK), then the check that this section gives every CI check (job `tool-fixtures`):

```powershell
node tools/asset-manager/sync.test.mjs
node tools/godot-smoke/smoke.test.mjs
node tools/godot-capture/capture.test.mjs
node tools/godot-stress/watch.test.mjs
node tools/ci/gate-limits.test.mjs
node tools/ci/listed-checks.test.mjs
node tools/snapshots/record.test.mjs
node tools/ci/listed-checks.mjs
```

Workflow lint (job `actionlint`), which needs Go on the path:

```powershell
go run github.com/rhysd/actionlint/cmd/actionlint@v1.7.12
```

Quality scan and gate limits check (job `quality-guard`, which CI runs on pull requests only). The gate scans the committed changes between `origin/main` and `HEAD`, so commit first. Exit 0 is a pass, 1 lists the findings that block, and 2 means it could not run. The job then checks that the gate limits table in section 2 matches its sources, even when the gate failed: exit 0 is a match, 1 names each stale row, and 2 means it could not read a source. The same command with `--write` rewrites the table. `.dod-guard/` is ignored by git. When the pin in `ci.yml` moves, run `git -C .dod-guard fetch origin`, then both the `$pin` line and the checkout line again:

```powershell
# Once: get the scanner at the commit pinned in the "Check out dod-guard quality-guard gate" step of ci.yml.
git clone https://github.com/TychoHenzen/dod-guard .dod-guard
$pin = (Select-String -Path .github/workflows/ci.yml -Pattern '^\s+ref: ([0-9a-f]{40})\s*$').Matches[0].Groups[1].Value
git -C .dod-guard checkout $pin
# Every time: commit your work, then scan it against main.
git fetch origin main
node .dod-guard/packages/quality-guard/skills/quality-refactor/scripts/quality-pr-gate.mjs --base=origin/main
# Every time: check the gate limits table in section 2.
node tools/ci/gate-limits.mjs --scanner=.dod-guard
```

## 9. Review checklist

- Does any node decide something about the game? Move it to Core.
- Is every new number in `Data/`?
- Is every new Core type tested, including its failure paths?
- Is any public member used only by tests, or by nothing?
- Are the `ASSUMPTION:` lines listed in the pull request?
- Did the local checks and the quality scan pass at the pushed head?
