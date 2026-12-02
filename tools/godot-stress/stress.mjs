// Runs the physics stress scene headless at a fixed 60 fps. It builds the
// game first, because Godot loads the Debug build, and it stops Godot when a
// C# script did not load, because the scene would then never end.
//
//   node tools/godot-stress/stress.mjs --godot=<Godot .NET console exe>
//     [--no-build]
//
// The Godot path can also come from the GODOT environment variable.
import { run } from "../godot-smoke/godot.mjs";
import { SCRIPT_LOST, verdict } from "./verdict.mjs";
import { watch } from "./watch.mjs";

const SCENE = "res://Game/Stress/PhysicsStress.tscn";

function readOptions(argv) {
  const flags = new Map(argv.map((arg) => arg.replace(/^--/, "").split("=")));
  return {
    godot: flags.get("godot") ?? process.env.GODOT,
    build: !flags.has("no-build"),
  };
}

function report(result) {
  const { code, message } = verdict(result);
  if (message !== null) console.error(message);
  process.exitCode = code;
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
