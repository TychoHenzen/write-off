// Renders the real bay in a window and saves one PNG per shot as
// NN-<shot name>.png. It builds and imports a throwaway project copy and
// removes it on exit. Each stage has its own wall-clock deadline.
// Godot errors and failed saves exit non-zero; CAPTURE miss is diagnostic.
//
//   node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe>
//     --shots=<shots.json> --out=<folder> [--project=<folder>]
//     [--resolution=1280x720] [--realtime] [--timeout-seconds=600]
// capture.gd describes the shots. GODOT can hold the Godot path.
// By default each frame advances one physics tick; --realtime measures
// actual pacing.
// The run plays no sound.
import { copyFileSync, mkdirSync, readdirSync, rmSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { ctrlC, runUntil } from "../godot-smoke/command.mjs";
import { copyProject, removeCopy } from "../godot-smoke/copy.mjs";
import { BUILD, errorLines } from "../godot-smoke/godot.mjs";
import { readOptions, shotCount } from "./options.mjs";

const HERE = dirname(fileURLToPath(import.meta.url));
const SCENE_FILES = ["capture.gd", "capture.tscn", "sight.gd"];
const WINDOW = (resolution) => ["--resolution", resolution, "--windowed"];
const SILENT = ["--audio-driver", "Dummy"];
const IMPORT = ["--headless", "--path", ".", "--import"];

function missLines(output) {
  const lines = output.split(/\r?\n/);
  return lines.filter((line) => line.startsWith("CAPTURE miss "));
}

function diagnosticLines(output) {
  return output.split(/\r?\n/).filter((line) =>
    /^CAPTURE (?:state |tool |input |profile |workload:|route |tow-crush )/.test(line));
}
function reportOutput(output) {
  const errors = errorLines(output);
  for (const line of errors) console.error(line);
  for (const line of diagnosticLines(output)) console.log(line);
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
  const place = { cwd: copy, stop: options.stop, timeoutMs: options.timeoutMs };
  mkdirSync(join(copy, "_capture"), { recursive: true });
  for (const file of SCENE_FILES) {
    copyFileSync(join(HERE, file), join(copy, "_capture", file));
  }
  await runUntil("dotnet", BUILD, place);
  await runUntil(options.godot, IMPORT, place);
  await runUntil(options.godot, [
    "--headless",
    "--path",
    ".",
    "--check-only",
    "--script",
    "res://_capture/capture.gd",
  ], place);
  copyFileSync(join(HERE, "override.cfg"), join(copy, "override.cfg"));
  const pacing = options.realtime ? [] : ["--fixed-fps", "60"];
  const scene = [
    ...WINDOW(options.resolution),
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
