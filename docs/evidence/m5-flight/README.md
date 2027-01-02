# M5 shuttle flight recovery: matched graphical evidence

This evidence is for TychoHenzen/write-off issue #250, “M5 recovery: profile and fix real shuttle flight lag.” It compares the rejected baseline with the candidate on the same Windows machine using the same real-time graphical route. The player-facing decision remains with recovery gate #249.

- Baseline: `4e218d17309408fc52c3179a7a35be5247889c9c`.
- Candidate capture and route: `f3f1e22c2162e58c66c21d8249743475716c5433`.
- Both runs used Assets gitlink `3a576f355a4a0f7d29f25348be0eefc1f870ff3a`, seed 1, Godot 4.7.1 .NET, D3D12 Forward+, 1280×720, 60 Hz physics, dummy audio, windowed no-focus capture, and real-time pacing. Each used a fresh project copy, APPDATA, output folder, and save folder. The runs were sequential.
- Each project was built and imported. The actual Godot executable passed `--headless --check-only --script res://_capture/capture.gd` before its graphical route. Both routes exited 0 and saved all 9 frames.
- A process check before and after each run found no Minecraft game JVM. The launcher process was present without a running game.
- `manifest.json` records tested component hashes, exact revisions, normalized frame and telemetry hashes, Godot log hashes, and save-file hashes. The telemetry is path-redacted; raw save data is not included.

## Measured frame pacing

Times are milliseconds. The repeated-spike column counts runs of consecutive frames above 100 ms.

| Phase | Baseline p95 / p99 | Candidate p95 / p99 | Baseline >100 ms / runs | Candidate >100 ms / runs |
|---|---:|---:|---:|---:|
| Cold launch | 388.267 / 5173.464 | 16.995 / 32.884 | 8 / 1 | 0 / 0 |
| Bay clearance | 168.471 / 179.090 | 34.693 / 48.772 | 61 / 1 | 0 / 0 |
| Vertical braking | 143.303 / 148.071 | 39.383 / 47.505 | 31 / 1 | 0 / 0 |
| Steady flight | 168.524 / 177.549 | 9.139 / 15.666 | 507 / 7 | 0 / 0 |
| Scan pass | 164.358 / 338.764 | 9.089 / 9.509 | 69 / 3 | 1 / 0 |
| Tow near debris | 150.939 / 264.862 | 9.359 / 10.142 | 55 / 6 | 2 / 0 |
| Return flight | 194.650 / 202.909 | 9.747 / 11.977 | 511 / 8 | 1 / 0 |
| Docking | 183.048 / 183.048 | 11.982 / 25.546 | 8 / 1 | 0 / 0 |
| Save and reload | 14184.008 / 14184.008 | 51.026 / 61.053 | 17 / 1 | 3 / 0 |

Candidate steady flight meets the stated limits: p95 9.139 ms, p99 15.666 ms, and no frame above 100 ms. The baseline p95 and p99 exceed the limits and include 507 frames above 100 ms across 7 repeated runs. Candidate steady-flight p95 draw calls fell from 19,055 to 1,477. Render CPU p95 fell from 49.165 to 4.137 ms, GPU p95 from 27.584 to 2.707 ms, and memory p95 from 367.785 to 345.278 MiB. Full per-phase measurements, including CPU, GPU, physics, memory, object and draw-call data, are in the profile and telemetry files.

## Route and fidelity

Both runs followed cold launch, clearance, braking, steady flight, scan/pass, tow near debris, return, docking, and save/reload using normal game inputs. The scan completed, the same ten wrecks loaded, return and docking completed, and save/reload preserved seed 1, wreck identities `[2,1,37,52,3,84,11,20,91,78]`, and next seed 92.

The tow route locks the wreck, uses three ordinary tow-pulse controls to settle its spin, and places a Grain-layer test rock from the locked wreck’s live transformed collision hull along its approach toward the shuttle, with the 12 m clearance used by `Game/Smoke/TowCrushSmoke.cs`. The real route logged rock contact while the beam remained locked. The cockpit changed from 0 to 54 crushed parts and 55,014 to 55,013 credits on the baseline; the candidate changed from 0 to 16 crushed parts and 55,014 to 54,496 credits. The saved tow frames show the changed cockpit readout. Existing fixed-position rock fixtures remain supported.

The baseline predates the typed health bridge, so its health reading is marked unavailable; no health comparison is inferred from it. Both versions retain their normal wreck, debris, collision, scan, tow, docking and save behavior.

## Reproduction

Use separate fresh project copies of the baseline and candidate commits, the same `tools/godot-capture/flight-profile.json`, Assets gitlink, Godot executable, and settings above. Run `tools/godot-capture/capture.mjs` with `--realtime`, `--resolution=1280x720`, separate output folders, and a 1,200-second command-stage limit. The capture runner builds, imports, checks the capture script with Godot, then opens the graphical route. The recorded runs used isolated APPDATA and were independent of any previous `%TEMP%` project copy.
