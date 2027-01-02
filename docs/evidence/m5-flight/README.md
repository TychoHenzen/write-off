# M5 shuttle flight recovery: measured before/after

This is the actual real-time graphical comparison for #250, not the fixed-FPS headless smoke suite. The final player-facing acceptance is still #249.

- Before: `4e218d17309408fc52c3179a7a35be5247889c9c` (the rejected M5 build).
- After runtime source and capture: `c5717c62ea59d624dfe69bb4afc7b9ce501877cd` (`b7a7a032e8a6ce91b8788c4f3f84ea417a0845b8`), protected base `254b36b385abcd6df9f37124424bdca9137948e4`.
- Same Assets gitlink `3a576f355a4a0f7d29f25348be0eefc1f870ff3a` and 78 verified asset files; same `flight-profile.json` and byte-identical capture components/override on both runs (SHA-256 in `manifest.json`).
- Actual Windows NVIDIA RTX 4060 Laptop GPU, Godot 4.7.1 .NET, D3D12 Forward+, 1280×720, physics 60Hz, normal real-time pacing, dummy audio, off-screen no-focus capture window, separate isolated empty save folders. No concurrent graphical workload or owner game. Physical memory at launch was 6907 MiB after and 6788 MiB before; available commit headroom 24.57/24.02 GiB. Normal background applications remained running.
- Both commands exited 0 with 9/9 real screenshots. Before/after telemetry includes measured CPU, GPU, physics, memory, object/draw counts and actual input timings. The baseline predates the typed health bridge, so its health line is explicitly unavailable rather than fabricated. No health acceptance is inferred from that line.

## Measured frame pacing (milliseconds)

| Phase | Before p95 / p99 | After p95 / p99 | Before >100ms / repeated runs | After >100ms / repeated runs |
|---|---:|---:|---:|---:|
| cold-launch | 531.586 / 9501.512 | 14.203 / 18.677 | 8 / 1 | 0 / 0 |
| bay-clearance | 199.282 / 202.461 | 34.069 / 46.514 | 61 / 1 | 0 / 0 |
| vertical-braking | 208.486 / 211.212 | 38.29 / 50.842 | 29 / 1 | 0 / 0 |
| steady-flight | 191.506 / 206.801 | 15.523 / 29.157 | 502 / 2 | 0 / 0 |
| scan-pass | 172.557 / 377.907 | 9.18 / 9.689 | 72 / 3 | 1 / 0 |
| tow-near-debris | 174.322 / 271.237 | 9.007 / 9.824 | 78 / 1 | 1 / 0 |
| return-flight | 177.669 / 185.613 | 12.015 / 14.079 | 535 / 1 | 7 / 2 |
| docking | 183.775 / 183.775 | 11.818 / 21.898 | 8 / 1 | 0 / 0 |
| exit-save-reload | 19079.546 / 19079.546 | 47.545 / 59.02 | 17 / 1 | 3 / 0 |

Steady-flight acceptance is p95 ≤20 ms, p99 ≤33 ms, no repeated frames over 100 ms. The candidate records 15.523/29.157 ms (7,305 real rendered frames) with zero >100 ms; the baseline records 191.506/206.801 ms (511 frames), 502 >100 ms. The input route is identical, and measured physics-frame deltas are 4,037 vs 4,034 because the slow baseline groups up to eight physics ticks per rendered frame. The actual waypoints/physical state match. Steady p95 draw calls fall from 19,055 to 1,487 (92.2%) and p99 from 19,057 to 1,583. Render CPU p95 falls 56.960→5.489 ms, GPU p95 36.761→3.694 ms; memory p95 373.400→348.123 MiB. This is measured pacing, not a change to simulated acceleration or a claim that average FPS alone suffices.

Cold launch no longer blocks a frame for seconds. The after ring admits its ten physical wrecks in 1,742 actual physics ticks after launch (limit 2,000), before the ordinary player reaches the conservative 1,400 m approach. The baseline synchronously creates all ten before its next rendered view, producing a 9.5 s cold p99. During candidate generation this trades a smooth immediate launch for a background construction period; clearance and braking still have 34–51 ms percentiles, not the steady-flight target. Both approach actual steady position near ring (139 m) and more than 2,518 m from pad. Normal scan/close-pass and tow controls lock the same 48,818.4609375 kg wreck (1,284 parts), then release, navigate to the pad, dock and exit. No shot-specific camera or shuttle placement, target teleport, hidden ring wait or debug input is used by this route.

The candidate reload takes 21.722 s wall clock vs 21.868 s baseline; it removes the baseline's 19.08 s single-frame freeze rather than claiming a wall-time speed win. Real save/load/resave preserves seed 1, all ten physical wreck identities `[2,1,37,52,3,84,11,20,91,78]`, next seed 92, final pad position. The loading notice tracks actual readiness. Both save files were observed after real key events, with no synthetic save or retry. Return remains a disclosed residual: 7 >100 ms frames grouped into 2 repeated runs in 8,583 rendered frames, despite p95/p99 12.015/14.079 ms. The aggregate physics monitor p99 was 184.472 ms while GPU p99 3.230 ms; the data does not establish a specific per-frame cause. The issue's no-repeat threshold explicitly concerns steady flight; owner playtest #249 remains the place to judge the residual.

## Causal evidence and fidelity

The original full ring generated individual render meshes and colliders synchronously, with approximately 19,000 draw calls and repeated eight-tick catch-up. A measured intermediate exact batching prototype reduced draw calls to ~1,563 and steady p95 from 188.607 to 51.137 ms; retaining redundant live source render transforms still cost CPU. Replacing only the duplicated rendering with batched surfaces/dormant source transforms (actual part and collision nodes retained and restored on detach) reduced a further actual steady pass to 9.974/10.884 ms. The initial incremental generation still failed strict 2,000-tick readiness. A separate instrumented diagnostic identified 7.200 s of actual SurfaceTool append across 758 material groups, 4.778 s source mesh work across 7,929 parts, and 1.481 s signs. The final direct-array static batching preserves original triangle/material/paint/attribute streams and existing normal/tangent encoding tolerance; progressive section batching and managed planning keep the measured real-time construction budget bounded. It retains original unsupported-surface fallback and the actual colliders, body transforms, identities and detached parts. No geometry/density reduction, physics disable or visibility shortcut was used.

Native `WreckBatchSmoke` measured all ten actual wrecks, 7,929 parts and 758 groups, and original triangle/material/paint parity after removal on the 1,284-part wreck; progressive and aborted generation/restore checks retain physical ownership and clean up partial bodies; save/load, tow-crush, field, map, docking, shortage, and input/station checks use genuine native fixtures. Tow-crush begins at an actual transformed hull clearance rather than an overlapping fixed-distance fixture and demonstrates physical contact/positive crush/value loss. These checks complement the graphical route (no collision in its tow snapshot), rather than fabricating a collision in the route.

An earlier unchanged-helper candidate passed steady 16.327/32.876 with readiness 1,782 and 9/9; the corresponding baseline completed eight real phases but failed the save observation. The slow baseline can advance eight physics ticks within a rendered frame while the previous input helper observed only three ticks per event. The corrected helper explicitly delivers save/load events through a rendered process frame and waits up to 5s for the actual files; it does not retry, synthesize or change production input. A separate real baseline launch/dock/save/reload probe proved actual saves and same identities; the full matched repeat used the corrected helper identically on both revisions and produced the final 9/9 pair above. The earlier failed run and diagnostic are retained for audit rather than silently counted as a pass.

## Reproduction

Use the exact candidate's `tools/godot-capture/capture.gd`, `capture.tscn`, `sight.gd`, `override.cfg` and `flight-profile.json` (see manifest) in two independent disposable project copies of the before and after commits. Build Debug, import assets with Godot .NET, then use the same bounded real capture entry point as the guarded tooling: no `--fixed-fps`, `--resolution 1280x720`, `--windowed`, `--audio-driver Dummy`, `res://_capture/capture.tscn`, `-- --shots=<absolute shared manifest> --out=<isolated output>`. Use the candidate's `tools/godot-smoke/command.mjs` `runUntil` with a 1,200-second deadline per run; separate fresh APPDATA for both, no-focus override, never run beside owner gameplay. The capture component files are copied into `_capture` in each disposable checkout; do not overwrite a working user's checkout. This evidence folder includes the real PNGs and path-redacted telemetry, not raw user paths or save data. File hashes and raw-log/save hashes support verification without publishing the private output paths.

## Local exact-source tests

Release Core unit suite at `c5717c6`: 3,758/3,758 passed, zero failed/skipped (5.5035 min, TRX SHA-256 `4236514DF27C5B879672B451BACB84D969F737D7571D4E71648E807F11B2615C`); local test run did not collect coverage. Exact hosted coverage remains required in guarded CI. The evidence-only documentation commit does not change runtime, tests, capture components or simulation data.
