// Headless smoke run. It works in a throwaway copy of the project, because
// the editor may have this folder's .godot/ open. It builds the C# project,
// imports, runs the main scene and then every scripted check in Game/Smoke/,
// and fails on any error line. It removes the copy however it ends, Ctrl+C
// included.
//
//   node tools/godot-smoke/smoke.mjs --godot=<Godot .NET console exe>
//     [--frames=600] [--copy-sidecars]
//
// The Godot path can also come from the GODOT environment variable.
// --copy-sidecars copies the .uid and .import files the import made for new
// sources back into the project, ready to commit. Without it, each such file
// the project lacks fails the run.
import { setTimeout as pause } from "node:timers/promises";
import { runUntil } from "./command.mjs";
import { checkSidecars, copyProject, removeCopy } from "./copy.mjs";
import { errorLines, runScene, scriptedChecks } from "./godot.mjs";

// Without node reuse every MSBuild worker is a child of this build, so ending
// the build ends them and none is left working in the copy.
const BUILD = ["build", "WriteOff.csproj", "-nologo", "-v:q"];
BUILD.push("-nodeReuse:false");

function readOptions(argv) {
  const flags = new Map(argv.map((arg) => arg.replace(/^--/, "").split("=")));
  return {
    godot: flags.get("godot") ?? process.env.GODOT,
    frames: flags.get("frames") ?? "600",
    copySidecars: flags.has("copy-sidecars"),
    project: process.cwd(),
  };
}

// Without a listener, Ctrl+C ends Node where it stands and the copy stays.
function ctrlC() {
  const stop = new AbortController();
  const reason = new Error("Smoke run stopped by Ctrl+C.");
  process.on("SIGINT", () => stop.abort(reason));
  return stop.signal;
}

async function smoke(copy, options) {
  const place = { cwd: copy, stop: options.stop };
  await runUntil("dotnet", BUILD, place);
  const importArgs = ["--headless", "--path", ".", "--import"];
  const errors = errorLines(await runUntil(options.godot, importArgs, place));
  errors.push(...checkSidecars(copy, options));
  for (const check of [null, ...scriptedChecks(copy)]) {
    console.log(`Running ${check ?? "the main scene"}`);
    errors.push(...(await runScene(copy, options, check)));
  }
  // A Ctrl+C that came as the last scene ended may still be on its way.
  await pause(100);
  options.stop.throwIfAborted();
  return errors;
}

function report(errors) {
  for (const line of errors) console.error(line);
  const failed = `Smoke run failed: ${errors.length} error lines.`;
  console.log(errors.length === 0 ? "Smoke run passed." : failed);
  process.exitCode = errors.length === 0 ? 0 : 1;
}

async function main() {
  const options = readOptions(process.argv.slice(2));
  if (!options.godot) {
    throw new Error("Pass --godot=<Godot .NET console exe> or set GODOT.");
  }
  const stop = ctrlC();
  const copy = copyProject(options.project);
  try {
    report(await smoke(copy, { ...options, stop }));
  } finally {
    await removeCopy(copy);
  }
}

main().catch((error) => {
  console.error(error.message);
  process.exitCode = 1;
});
