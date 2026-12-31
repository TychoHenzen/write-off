// Renders frames of the real bay, so a person or a reviewer can see what a
// change looks like in the game. Like the smoke run, it works in a throwaway
// copy of the project, because the editor may have this folder's .godot/ open,
// and it removes the copy however it ends, Ctrl+C included.
// It builds the C# project, imports, then runs the capture scene in a window,
// because a headless run renders nothing, and saves one PNG per shot, named
// NN-<shot name>.png. It exits non-zero when a shot fails to save or Godot
// reports an error. It also
// prints each "CAPTURE miss" line of a shot that no longer looks at what it
// names, which leaves the exit code as it is.
//
//   node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe>
//     --shots=<shots.json> --out=<folder> [--project=<folder>]
//
// capture.gd describes the shots file. --project (default: this folder) renders
// another checkout, such as a branch's base, with this one's capture scene.
// GODOT can hold the Godot path. --fixed-fps steps one physics tick per frame,
// so the same shots give the same frames. The run plays no sound.
import { copyFileSync, mkdirSync, readdirSync, rmSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { ctrlC, runUntil } from "../godot-smoke/command.mjs";
import { copyProject, removeCopy } from "../godot-smoke/copy.mjs";
import { BUILD, errorLines } from "../godot-smoke/godot.mjs";
import { readOptions, shotCount } from "./options.mjs";

const HERE = dirname(fileURLToPath(import.meta.url));
const SCENE_FILES = ["capture.gd", "capture.tscn", "sight.gd"];
const WINDOW = ["--resolution", "1280x720", "--windowed"];
const SILENT = ["--audio-driver", "Dummy"];
const IMPORT = ["--headless", "--path", ".", "--import"];

function missLines(output) {
  const lines = output.split(/\r?\n/);
  return lines.filter((line) => line.startsWith("CAPTURE miss "));
}

function stateLines(output) {
  const lines = output.split(/\r?\n/);
  return lines.filter((line) => line.startsWith("CAPTURE state ")
    || line.startsWith("CAPTURE tool ")
    || line.startsWith("CAPTURE input ")
    || line.startsWith("CAPTURE profile ")
    || line.startsWith("CAPTURE workload:")
    || line.startsWith("CAPTURE route "));
}

function reportOutput(output) {
  const errors = errorLines(output);
  for (const line of errors) console.error(line);
  for (const line of stateLines(output)) console.log(line);
  for (const line of missLines(output)) console.log(line);
  return errors.length === 0;
}
function pngsIn(folder) {
  return readdirSync(folder).filter((name) => name.endsWith(".png"));
}

function clearPngs(folder) {
  mkdirSync(folder, { recursive: true });
  for (const name of pngsIn(folder)) rmSync(join(folder, name));
}

async function capture(copy, options) {
  const place = { cwd: copy, stop: options.stop };
  mkdirSync(join(copy, "_capture"), { recursive: true });
  for (const file of SCENE_FILES) {
    copyFileSync(join(HERE, file), join(copy, "_capture", file));
  }
  await runUntil("dotnet", BUILD, place);
  await runUntil(options.godot, IMPORT, place);
  copyFileSync(join(HERE, "override.cfg"), join(copy, "override.cfg"));
  const pacing = options.realtime ? [] : ["--fixed-fps", "60"];
  const scene = [
    ...WINDOW,
    ...pacing,
    ...SILENT,
    "--log-file",
    join(options.out, "godot.log"),
    "res://_capture/capture.tscn",
  ];
  const user = ["--", `--shots=${options.shots}`, `--out=${options.out}`];
  return runUntil(options.godot, ["--path", ".", ...scene, ...user], place);
}

async function main() {
  const options = readOptions(process.argv.slice(2));
  const wanted = shotCount(options.shots);
  const stop = ctrlC("Capture run");
  clearPngs(options.out);
  const copy = copyProject(options.project);
  try {
    const output = await capture(copy, { ...options, stop });
    const saved = pngsIn(options.out).length;
    const noErrors = reportOutput(output);
    console.log(`Saved ${saved} of ${wanted} shots in ${options.out}.`);
    process.exitCode = saved === wanted && noErrors ? 0 : 1;
  } finally {
    await removeCopy(copy);
  }
}

main().catch((error) => {
  console.error(error.message);
  process.exitCode = 1;
});
