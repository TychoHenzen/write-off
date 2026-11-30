// Headless smoke run. It works in a throwaway copy of the project, because
// the editor may have this folder's .godot/ open. It builds the C# project,
// imports, runs the main scene and then every scripted check in Game/Smoke/,
// and fails on any error line.
//
//   node tools/godot-smoke/smoke.mjs --godot=<Godot .NET console exe>
//     [--frames=600] [--copy-sidecars]
//
// The Godot path can also come from the GODOT environment variable.
// --copy-sidecars copies the .uid and .import files the import made for new
// sources back into the project, ready to commit.
import { rmSync } from "node:fs";
import { copyProject, reportSidecars } from "./copy.mjs";
import { errorLines, run, runScene, scriptedChecks } from "./godot.mjs";

function readOptions(argv) {
  const flags = new Map(argv.map((arg) => arg.replace(/^--/, "").split("=")));
  return {
    godot: flags.get("godot") ?? process.env.GODOT,
    frames: flags.get("frames") ?? "600",
    copySidecars: flags.has("copy-sidecars"),
    project: process.cwd(),
  };
}

function smoke(copy, options) {
  run("dotnet", ["build", "WriteOff.csproj", "-nologo", "-v:q"], copy);
  const importArgs = ["--headless", "--path", ".", "--import"];
  const errors = errorLines(run(options.godot, importArgs, copy));
  reportSidecars(copy, options);
  for (const check of [null, ...scriptedChecks(copy)]) {
    console.log(`Running ${check ?? "the main scene"}`);
    errors.push(...runScene(copy, options, check));
  }
  return errors;
}

function main() {
  const options = readOptions(process.argv.slice(2));
  if (!options.godot) {
    throw new Error("Pass --godot=<Godot .NET console exe> or set GODOT.");
  }
  const copy = copyProject(options.project);
  try {
    const errors = smoke(copy, options);
    for (const line of errors) console.error(line);
    const failed = `Smoke run failed: ${errors.length} error lines.`;
    console.log(errors.length === 0 ? "Smoke run passed." : failed);
    process.exitCode = errors.length === 0 ? 0 : 1;
  } finally {
    rmSync(copy, { recursive: true, force: true });
  }
}

main();
