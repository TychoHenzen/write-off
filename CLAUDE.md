# Write-Off

First-person ship-salvage game: a freelance breaking yard on an asteroid in a planetary ring. Design: `docs/GDD.md`. MVP plan: `docs/MVP_PROMPT.md`.

## Code layout and standard

- Game rules are plain C# in `Core/` (`WriteOff.Core.csproj`), which has no Godot reference. Godot nodes and scenes in `Game/` read and drive it. Tunables live in `Data/*.json`, one file per system. Tests of Core are in `UnitTests/`. `docs/ARCHITECTURE.md` explains the split.
- `docs/CODING_STANDARD.md` is the coding standard for all of it: the limits the CI gates enforce, the Core and Godot layer rules, the test rules, and the review checklist. Read it before writing code.

## Stack and commands

- Godot 4.7.1 .NET, C# on net8.0 (`WriteOff.csproj`; the SDK is pinned in `global.json`), Jolt physics, Direct3D 12 on Windows.
- Godot binary: `C:\Development\Godot_v4.7.1-stable_mono_win64\Godot_v4.7.1-stable_mono_win64_console.exe`. The console build prints to the terminal.
- Build: `dotnet build WriteOff.sln -c Release -warnaserror`. The solution holds the game, `Core/` and `UnitTests/`.
- Test: `dotnet test UnitTests/WriteOff.UnitTests.csproj -c Release --collect "XPlat Code Coverage"`. Without `--collect` the run skips the coverage gate. The coverlet collector writes the report to `UnitTests/TestResults/coverage.cobertura.xml`.
- Smoke: `node tools/godot-smoke/smoke.mjs --godot=<godot console exe> --copy-sidecars`. It builds, imports and runs the main scene and every scripted check in `Game/Smoke/` in a throwaway copy, each for 600 physics frames unless its scene's root node sets `metadata/smoke_frames`,, so it is safe while the editor is open, and copies new `.uid` and `.import` sidecars back. Without `--copy-sidecars`, as in CI, it fails on each sidecar the project lacks. It removes its copy however it ends, Ctrl+C included. `node tools/godot-smoke/smoke.test.mjs` tests the script against stand-ins for dotnet and Godot.
- Capture: `node tools/godot-capture/capture.mjs --godot=<godot console exe> --shots=<shots.json> --out=<folder>` renders frames of the real bay so you can see what a change looks like in the game. Passing tests do not show that a player can see a change, so look at these frames before you call a player-facing change done. The tool builds, imports and runs the bay in a 1280x720 window in a throwaway copy of the project, because a headless run renders nothing, and saves one PNG per shot. `tools/godot-capture/capture.gd` describes the shots file. A shot written to show one solid thing names it in `shows`, and the run prints a `CAPTURE miss` line when the middle of its frame no longer reaches it, so re-aim the shot when a layout change prints one. `tools/godot-capture/baseline.json` holds four overview shots. `tools/godot-capture/dock.json` holds the shots of a towed wreck docking in the jaws (it starts with `clear_berth`, because the jaws hold one wreck at a time). `tools/godot-capture/rescue.json` holds the shots of the Tender's rescue after a distress call: the sorted stock before and after, the notice on the screen, and the suit air countdown. Its `press` lists use three input actions that exist only in debug builds and have no key: `dev_sort_stock` (cuts a plate, two parts and their fluid out of the wreck in the jaws and sorts them into a bin, the parts rack and the tank farm), `dev_stores_20_days` (20 days of food and water, no station oxygen) and `dev_suit_air_low` (the suit air drops to its last 3 minutes). `tools/godot-capture/shortage.json` shows E2 of #135: the player sleeps the supplies away, tows the seed 2 hauler into the jaws on suit air and runs out, so its frames show the dawn page that tells of the rescue and of the dump tug's fresh hauler, that hauler at the ring's origin, and the night screen of day 7. It uses only shot keys and inputs that the default branch has, so the render check can run it on the base too. `tools/godot-capture/bins.json` shows E1, E2, E3 and E5 of #148, the worth lines on the signs of the light alloy bin (clean, then with a dirty piece beside the clean one), the mixed chute, a spoiled foam bin and the tank farm: its E2 shot presses the debug-build input `dev_bin_mixed_piece`, which drops a 2.3 kg cable piece of the seed 1 ship into the light alloy bin, because every small piece without light alloy sits inside the hull. `tools/godot-capture/knock.json` shows E9 of #150, the wall panel panel-port-1a thrown at the console: it docks the hand-built hauler of `Data/hauler.json` with its console bolted at 90% through the debug-build input `dev_dock_worn_hauler`, cuts the panel's two clips with the driver, hooks the panel, reels it in and swings it in front of the console, then throws it at the grapple's 6 m/s and aims the driver at the console, which reads 80% condition. The debug-build inputs `dev_hold_use_tool` and `dev_release_use_tool` keep use_tool down between shots, so the shots can tap `reel_in` and `throw_piece` while the grapple holds the panel. The file uses only keys that the default branch's `capture.gd` reads, because the render check refuses the others. A shot's `press_held` list also taps actions after its holds go down. `tools/godot-capture/tear.json` shows E11, E12 and E13 of #151: the electronics bin sign empty, then with the electronics of an untouched 60 kg part in it ("Worth 240 credits"), the bridge console before, during and after the pull (the driver panel on the bolted console at 80% condition, the grapple reading "Hold to tear it loose", the grapple reading "Tearing loose: N%", and then the tool panel aimed at the torn console, "Part value 465 credits at 60% condition, scrap value 258 credits"), the seed 1 ship's pump before, during and after the pull (the driver panel on the bolted pump at 80% condition, "Part value 372 credits at 80% condition, scrap value 155 credits", the grapple holding it, and then the panel aimed at the pump torn out of both bolts, "Part value 178 credits at 40% condition, scrap value 148 credits"), and the electronics of the torn console in the emptied bin ("Worth 216 credits"). Its `press` lists use five debug-build input actions with no key, all from `Game/Bay/TearDevKeys.cs`: `dev_console_last_bolt` (sets the console to the 80% condition E11 starts from and undoes its bolts but the last through `Severing.Sever`, so it stays bolted where it stands), `dev_tear_console` (the same when it has not run, then tears the last bolt through `Tearing`, and leaves the console where it hung at 60%), `dev_pump_arrival_condition` (sets the pump the E12 shots aim at to the 80% condition E12 starts from, where the seed 1 ship arrives with it at 87%, without moving it or undoing a bolt), `dev_bin_intact_electronics` (empties the electronics bin, lays the reactor room's log terminal, which holds 60 kg of electronics like the console, on the strip bench, and drops the block of electronics the bench leaves into the bin) and `dev_bin_torn_console_electronics` (the same for the torn console). The real bench does the stripping in its own time, so those two shots wait 600 frames, and `Game/Smoke/TearDevKeysSmoke.cs` checks all five inputs, the pump's through `Game/Smoke/PumpArrivalCheck.cs` and the console's two through `Game/Smoke/ConsoleTearCheck.cs`. `tools/godot-capture/panel.json` shows E2 of #165, the tool panel in the top right corner while the crosshair rests on the docked hauler: its one shot looks down at the hull from just above it, because the driver reaches 3 m. `tools/godot-capture/released.json` shows E1, E2 and E3 of #189 with inputs the default branch already has, so the render check can run it on the base too. It cuts with the player's own lance (`select_cutter`, `switch_cutter_mode`, `use_tool` held), aimed from below the hull within the 3 m reach: on the seed 1 ship the fuel pipe's clip, which lights it, and then the weld of the cargo room, which blows it out, then an outside view with the flames and the air jet, then `next_hauler` and the same view with the new hauler. On that seed 2 hauler it cuts the same two kinds of joint, and shows the emptied berth from the cuts' places in world coordinates after `clear_berth`. The release comes within 3 s of the tank's cut and 2 s of the room's, so the base still shows the flames and the jet. `--project=<folder>` renders another checkout, such as the base of a branch, so you can compare before and after. The same commit and shots give byte-identical frames. Like the smoke run, it removes its copy however it ends, Ctrl+C included, and `node tools/godot-capture/capture.test.mjs` tests the script against stand-ins for dotnet and Godot.
- Physics stress: `node tools/godot-stress/stress.mjs --godot=<godot console exe>` runs `dotnet build WriteOff.csproj` first, because Godot loads the Debug build, not the Release build above, and then runs `res://Game/Stress/PhysicsStress.tscn` headless at a fixed 60 fps. The scene halves the hauler's plates again and again and prints a table of frame times against piece count, with every piece awake and under the cap in `Data/physics.json`. When the scene's C# scripts did not load, the command stops with a message and exit code 1 instead of waiting. `--no-build` skips the build. It is not part of the smoke run. While the editor is open, run it in a copy of the project.
- Saved ship: `node tools/snapshots/record.mjs` writes every `UnitTests/Generation/Snapshots/seed-<number>.json` again from the code (any other file name in that folder, such as seed-007.json with a leading zero, stops it before it writes), and `node tools/snapshots/record.test.mjs` tests it. Run it only when a change means to alter the generated ship, and read the diff it leaves.
- Headless import, which also writes the `.uid` sidecar of a new script:
  `node -e "const r=require('child_process').spawnSync('<godot console exe>',['--headless','--path','.','--import'],{stdio:'inherit',windowsHide:true});process.exit(r.status??1)"`
- The user often has the editor open on this folder. Two Godot processes importing into the same `.godot/` can clash, so while the editor is open, run headless checks in a copy of the project.

## The design doc

`docs/GDD.md` is an export of the online design doc linked at its top. The online doc is the master copy: change it there, then export it here again, so the two never drift.

## Player feedback

- F2 in the game pauses play and opens the feedback form. Send saves one folder per report under `user://feedback/` (on Windows `%APPDATA%\Godot\app_userdata\Write-off\feedback\`), named by the UTC time the form opened.
- Send then files the report as a GitHub issue through the machine's own `gh` login and sets it to Backlog on the Project board. The line at the bottom of the screen names the issue, or says why none was filed.
- Read `report.md` first: the player's words, then the machine, the bay's state (which ship was docked, with its seed when it is a generated hauler) and the newest lines of Godot's log. `screenshot.png` beside it is the frame the player saw; a headless run saves none.
- `Data/feedback.json` sets the folder, how many log lines a report keeps, and how long the saved notice shows.

## Saves

- F5 saves while the shuttle is parked, and F9 lists the saves, newest first, to load one. Each save is a new JSON file under `user://saves/` (set in `Data/saves.json`), so every earlier one stays.
- A save keeps each wreck as its seed plus what changed (`Core/Saves/ShipRecord.cs`). A change to how the generator builds a ship therefore changes what an old save loads.
- Loading builds a fresh `Bay.tscn` in place of the old one, so state that a save does not name starts over.

## Godot files in git

- Commit every `.uid` and `.import` file next to its source. They hold the UIDs that scenes reference, and a missing one breaks references on a fresh clone.
- `.godot/` is cache and stays ignored.

## Assets submodule

All art, models and audio live in the private repo `TychoHenzen/write-off-assets`, a git submodule mounted at `Assets/`, so `res://Assets/...` resolves there.

- Clone with `git clone --recurse-submodules`, or run `git submodule update --init` in an existing clone. An empty `Assets/` means the submodule is not initialised.
- Changing an asset takes two commits: commit and push inside `Assets/` first, then commit the updated `Assets` pointer here. A pointer to a commit that is not on GitHub breaks every fresh clone.
- `Z:\Tycho\Projects\Assets` is the internal asset collection and the Asset Manager's workspace. Look there first when an asset is needed. Export the individual assets you need through the Asset Manager editor tab, which writes into `res://Assets/<Type>/` (the export roots are under `[asset_manager]` in `project.godot`). Never copy a whole source pack into the repo.

## Asset Manager addon

`addons/asset_manager` is one commit of our fork `TychoHenzen/Asset-Manager` (upstream `Kivylius/Asset-Manager`), the same commit CardCleaner uses. Never edit it here: every change, ours included, is made in the fork first.

- `node tools/asset-manager/sync.mjs` copies the fork's `origin/main` (or `--commit=<ref>`) from a local clone (`--source=<dir>`, by default `../asset-manager`), `.uid` sidecars included. It stages the copy and records the commit and every file's hash in `tools/asset-manager/pin.json`. It refuses while the addon here differs from the pin.
- `node tools/asset-manager/sync.test.mjs` tests the sync script against a throwaway fork and project.
- The plugin writes its catalog, tags and thumbnails to `.assetmanager/`, which is ignored.

## Workflow (dod-guard)

Work moves through the GitHub Project linked to this repository:

- `dod-guard:add-backlog-idea` adds an idea as a **Backlog** issue.
- `dod-guard:refine-backlog-item` researches it, writes its step plan, and moves the refined PBI to **Todo**.
- `dod-guard:next-ticket` implements one issue on one issue branch and pushes it.
- `dod-guard:submit-draft-pr` opens the draft pull request.
- `dod-guard:review-pr` reviews it. Review needs no approval from the user. The reviewer posts its findings, the agent then makes one fix pass on the findings that hold up, and `dod-guard:complete-pr` merges the pull request once the required checks pass. The cap on how many findings a review posts still applies.
- `dod-guard:complete-pr` alone marks it ready, merges it, confirms the linked issue, and deletes the branch.

`main` is protected: every change lands through a pull request whose checks pass on its current head.

## CI

- `.github/workflows/ci.yml`: the checks CI runs. Section 8 of `docs/CODING_STANDARD.md` is the one written list of them, with the local command for each: run those before pushing. `tools/ci/listed-checks.mjs` fails CI when that section misses a job or a command of `ci.yml`. Every step of job `tool-fixtures` reports under the check `Asset Manager sync fixture`, whichever tool it tests. The name is kept on purpose, because branch protection on `main` requires it, so when that check fails, the failed step names the tool.
- The `quality-guard` job runs on pull requests only. It fails when a pull request adds a medium or high finding, or removes too few of the findings already in the files it changes. `.quality-guard.json` excludes `addons/` and `.dod-guard/`, the scanner's checkout, and the gate reads it from the merge base.
- `.github/workflows/codeql.yml` analyses C# and JavaScript, leaving out `addons/`.
- Dependabot updates NuGet packages and GitHub Actions weekly. Its nuget updater clones submodules, so the `github-assets` registry (`type: git`) lends it the Dependabot secret `ASSETS_READ_TOKEN`: a fine-grained token with Contents read-only on this repository and `write-off-assets`, the same token CardCleaner uses. When it expires, store a new one with `gh secret set ASSETS_READ_TOKEN --app dependabot --repo TychoHenzen/write-off`. `Godot.NET.Sdk`, `GodotSharp` and `Godot.SourceGenerators` are ignored: they move only with an editor upgrade.
- CI does not check out `Assets/`. When a test needs the assets (gdUnit4 scene tests), add a read-only deploy key and a checkout step the way CardCleaner's `.github/actions/checkout-assets` does.
