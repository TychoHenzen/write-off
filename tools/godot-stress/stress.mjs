// Runs the physics stress scene headless at a fixed 60 fps. It builds the
// game first, because Godot loads the Debug build, and it stops Godot when a
// C# script did not load, because the scene would then never end.
//
//   node tools/godot-stress/stress.mjs --godot=<Godot .NET console exe>
//     [--no-build]
//
// The Godot path can also come from the GODOT environment variable.
import { run } from "../godot-smoke/godot.mjs";
import { watch } from "./watch.mjs";

const SCRIPT_LOST = /Cannot instantiate C# script/;
const SCENE = "res://Game/Stress/PhysicsStress.tscn";

function readOptions(argv) {
  const flags = new Map(argv.map((arg) => arg.replace(/^--/, "").split("=")));
  return {
    godot: flags.get("godot") ?? process.env.GODOT,
    build: !flags.has("no-build"),
  };
}

function stopMessage() {
  return [
    "Stopped Godot: a C# script did not load, so the stress scene would",
    "never end. Godot loads the Debug build, not the Release build of the",
    "solution. Drop --no-build, or run dotnet build WriteOff.csproj first.",
  ].join(" ");
}

function report(result) {
  if (result.matched !== null) {
    console.error(stopMessage());
    process.exitCode = 1;
    return;
  }
  process.exitCode = result.status ?? 1;
}

async function main() {
  const options = readOptions(process.argv.slice(2));
  if (!options.godot) {
    throw new Error("Pass --godot=<Godot .NET console exe> or set GODOT.");
  }
  if (options.build) {
    const build = ["build", "WriteOff.csproj", "-nologo", "-v:q"];
    run("dotnet", build, process.cwd());
  }
  const args = ["--headless", "--path", ".", "--fixed-fps", "60", SCENE];
  const spec = { command: options.godot, args, pattern: SCRIPT_LOST };
  report(await watch(spec, console.log));
}

main().catch((error) => {
  console.error(error.message);
  process.exitCode = 1;
});
