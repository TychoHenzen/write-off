# Write-Off

A first-person ship-salvage game. You run your own breaking yard on an asteroid in a planetary ring that doubles as a ship graveyard: fly out, tow a wreck home, take it apart, and sort what you cut so the money keeps you fed, watered and breathing.

- Design: [docs/GDD.md](docs/GDD.md)
- MVP plan: [docs/MVP_PROMPT.md](docs/MVP_PROMPT.md)

## Getting started

1. Clone with the private assets submodule: `git clone --recurse-submodules <repo url>`. In an existing clone, run `git submodule update --init`.
2. Build the C# project once: `dotnet build WriteOff.csproj`. It needs the .NET 8 SDK, pinned in `global.json`.
3. Open `project.godot` in Godot 4.7.1 .NET.

Working rules for contributors and agents are in [CLAUDE.md](CLAUDE.md).
