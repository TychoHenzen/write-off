# M5 HUD captures

This is a rendered frame from the real bay using the capture shot in
`tools/godot-capture/m5-fresh-start.json`.

Run them with:

```powershell
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-fresh-start.json --out=docs/evidence/m5-hud
```

- `00-m5-fresh-start.png` shows the fresh-start view and suit/tool instruments.

The aimed interaction captures use `tools/godot-capture/m5-interaction.json`.
Run the same shots at each supported review size:

```powershell
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-interaction.json --out=docs/evidence/m5-hud/interaction-1280
node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe> --shots=tools/godot-capture/m5-interaction.json --out=docs/evidence/m5-hud/interaction-1920 --resolution=1920x1080
```

- `interaction-1280/` and `interaction-1920/` show a live cutter action in progress and an invalid drain-kit action.
