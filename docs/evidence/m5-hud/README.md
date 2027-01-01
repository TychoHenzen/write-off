# M5 HUD captures

The fresh-start captures show the actual bay and suit/tool instruments at
1280x720 and 1920x1080. The white reticle has a dark outline and remains compact
against the bright, speckled workshop bench and the dark bay wall.

Run the same shots with the existing bounded capture tool:

```powershell
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-reticle.json --out=docs/evidence/m5-hud
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-reticle.json --out=docs/evidence/m5-hud/fresh-1920 --resolution=1920x1080
```

- `00-m5-fresh-start.png` and `fresh-1920/00-m5-fresh-start.png`: the same fresh-start bright bench view, with the controls sheet closed.
- `01-m5-dark-wall.png` and `fresh-1920/01-m5-dark-wall.png`: the actual dark wall viewed from the same spawn.

The 720p and 1080p captures each saved 2/2 images with no capture misses or errors;
the actual selected tool was Driver and health was 100 throughout. The
`HelpPlacementSmoke` checks the centered, non-intercepting reticle and instrument
bounds at both sizes. A focused `InputOwnershipSmoke` additionally confirmed the
actual Windows 1920x1080 pointer returned to `Captured` after Escape.

The aimed interaction captures are retained from the preceding source revision `b2dc5428`, whose Tool/Work placement is unchanged by the reticle correction. They use `tools/godot-capture/m5-interaction.json`.
Run the same shots at each supported review size:

```powershell
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-interaction.json --out=docs/evidence/m5-hud/interaction-1280
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-interaction.json --out=docs/evidence/m5-hud/interaction-1920 --resolution=1920x1080
```

- `interaction-1280/` and `interaction-1920/` show a live cutter action in progress and an invalid drain-kit action.
