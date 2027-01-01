# M5 E1 / E3 rendered and behavioral acceptance

Runtime source verified at `1611895cd873458c5149f020d9e0b33055ffa1d7`.
The earlier E2 interaction captures remain unchanged; this evidence covers the
fresh view, on-demand controls, warning states, and input ownership.

## Reproduction

Use `tools/godot-capture/m5-e1-e3.json` with the bounded capture tool at both
review sizes. The actual run used the same `capture.gd`, `capture.tscn`, `sight.gd`,
no-focus override, engine arguments and bounded command runner in an isolated,
previously built/imported project. Each engine command had a 600-second deadline.

```powershell
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-e1-e3.json --out=<720p-output> --resolution=1280x720
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-e1-e3.json --out=<1080p-output> --resolution=1920x1080
```

Both actual runs saved 7/7 frames with zero engine errors and zero capture
misses. The fresh frame in each was byte-identical to the already committed
reticle evidence. The other six per resolution are retained here. The F1 frame
shows all categorized controls, and the Escape frame returns to the same
unobstructed bright-workbench view. The injury frame has health 60/100 and two
medical treatments; low-air has 2% reserve and health 100; rescue has health
50/100, the distinct distress/dawn page, and the amber notice after actual Enter.
The transient rescue notice border touches the crosshair; all warning text is
readable. The station economic page is the existing station recovery scope.

## Real input and inertial continuity

`HelpPlacementSmoke`, `InputOwnershipSmoke`, `RescueNoticeSmoke`, `SuppliesSmoke`,
`ToolSmoke`, `CutterSmoke`, `RingMapSmoke`, `StructureOverlaySmoke` and
`MaterialOverlaySmoke` passed their actual scene assertions. `InputOwnershipSmoke`
also ran with a focused graphical Windows window at 1920×1080 and logged
`FOCUSED INPUT: Windows, (1920, 1080), Captured` after Escape. The test verifies
held thrust/cutting, queued mouse motion, hidden tool selection, stale drain and
remapped bindings, and fresh deliberate input after release. Headless checks
also verify the structure/material overlay Escape routes.

`RingMapSmoke` compared two actual 60-tick shuttle physics sequences under the
open map, one neutral and one with hidden controls held. Both yielded exactly:

| Observable | Neutral | Held |
| --- | --- | --- |
| Position | (4.7, 1300, -2600.3901) | (4.7, 1300, -2600.3901) |
| Velocity | (12, 0, -1) | (12, 0, -1) |
| Facing quaternion | (0, 0, 0, 1) | (0, 0, 0, 1) |
| Actual slide collision ticks | 39 | 39 |

Both samples drifted and the live marker followed actual position within the
existing 0.3-unit tolerance; taking a real scattered wreck removed its live
marker while the map remained open. Hidden launch/land could not change flight;
Escape restored input, stale held thrust did not apply, and a fresh press did.
No gameplay action or physics was mocked. A small number of headless runs
reported the existing engine-exit two-instance ObjectDB warning; there were no
ERROR lines or failed scene assertions, and the focused pointer run was clean.

## Actual image hashes (SHA-256)

| Frame | Dimensions | SHA-256 |
| --- | --- | --- |
| [00-m5-fresh-start.png](00-m5-fresh-start.png) | 1280×720 | `2114d1b4593b8b5dafb4c6cc153b1b2d0ed14659f9179bbf13750c21e0ad7619` |
| [acceptance-1280/01-m5-controls-open.png](acceptance-1280/01-m5-controls-open.png) | 1280×720 | `921feaabdea5537f5fef9c5446d566f5245deadafb5615e54279dd47e5d04ad1` |
| [acceptance-1280/02-m5-escape-return.png](acceptance-1280/02-m5-escape-return.png) | 1280×720 | `3afa27965ff26cba46f0ffeee7229fb04b6211ab0a1af724cbdb93d386f563c3` |
| [acceptance-1280/03-injury.png](acceptance-1280/03-injury.png) | 1280×720 | `47ce5612a108a2c2e904020b42050e7c7285eb97a63838729ebe92cbcce03576` |
| [acceptance-1280/04-low-air.png](acceptance-1280/04-low-air.png) | 1280×720 | `2aee5af35ceb4acc0b0c82019d6df11da402040770ad8a03740b164c17e7ec4a` |
| [acceptance-1280/05-rescue.png](acceptance-1280/05-rescue.png) | 1280×720 | `beb4ef6647d1e6015540721ec99c79fce62af679a3ccf51a313be86d8e790690` |
| [acceptance-1280/06-m5-rescue-notice.png](acceptance-1280/06-m5-rescue-notice.png) | 1280×720 | `1e060a2973b0217d68ca9aa7a44ce377731b12f17c4bc86d2bfeb6a6a900fcb0` |
| [fresh-1920/00-m5-fresh-start.png](fresh-1920/00-m5-fresh-start.png) | 1920×1080 | `da06d0fd42fbed202b1c287cf876352c28efdc452334cdf06a8b00e04d225b5a` |
| [acceptance-1920/01-m5-controls-open.png](acceptance-1920/01-m5-controls-open.png) | 1920×1080 | `8295529e85cdf896cff2f2a2f6b7ef78d4c5d839ddcf76cb72359ee6f30fb272` |
| [acceptance-1920/02-m5-escape-return.png](acceptance-1920/02-m5-escape-return.png) | 1920×1080 | `02b2b646f85cba6fd929c35e76085d8479ef7a03af0249c9b4f5098acfd79009` |
| [acceptance-1920/03-injury.png](acceptance-1920/03-injury.png) | 1920×1080 | `514f6bc66ac02ad186515aa1b2c3377fe92d15324a14f3809178dd27767280a8` |
| [acceptance-1920/04-low-air.png](acceptance-1920/04-low-air.png) | 1920×1080 | `2c3e932316744e113081e1211624c13513a5ac76d93cbffdc02daa90d681c0df` |
| [acceptance-1920/05-rescue.png](acceptance-1920/05-rescue.png) | 1920×1080 | `64d167082bf5f667d22a44c8f44a742fa831e4e667e0e8d90d41cfa9646caf50` |
| [acceptance-1920/06-m5-rescue-notice.png](acceptance-1920/06-m5-rescue-notice.png) | 1920×1080 | `a5efed26961cc9481b5d62ed252ab5c2c6e809bc4ad13546bea2eb4c2613dc8e` |
