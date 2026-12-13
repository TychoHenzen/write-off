// Renders frames of the real bay, so a person or a reviewer can see what a
// change looks like in the game. Like the smoke run, it works in a throwaway
// copy of the project, because the editor may have this folder's .godot/ open.
// It builds the C# project, imports, then runs the capture scene in a window,
// because a headless run renders nothing, and saves one PNG per shot, named
// NN-<shot name>.png. It exits non-zero unless every shot was saved.
//
//   node tools/godot-capture/capture.mjs --godot=<Godot .NET console exe>
//     --shots=<shots.json> --out=<folder> [--project=<folder>]
//
// capture.gd describes the shots file. --project renders another checkout,
// such as the base of a branch, with this checkout's capture scene; it
// defaults to the current folder. The Godot path can also come from the GODOT
// environment variable. --fixed-fps steps one physics tick per frame, so the
// same commit and shots give the same frames.
import { copyFileSync, mkdirSync, readFileSync } from "node:fs";
import { readdirSync, rmSync, writeFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { copyProject } from "../godot-smoke/copy.mjs";
import { errorLines, run } from "../godot-smoke/godot.mjs";

const HERE = dirname(fileURLToPath(import.meta.url));
const SCENE_FILES = ["capture.gd", "capture.tscn"];
const WINDOW = ["--resolution", "1280x720", "--windowed", "--fixed-fps", "60"];
// The window must exist, but it must not disturb whoever is at the machine, so
// it cannot take the keyboard focus, which also keeps the game from capturing
// the mouse, and capture.gd moves it outside every screen. Godot reads
// override.cfg in the project root over project.godot.
export const OUT_OF_THE_WAY = [
  "[display]",
  "",
  "window/size/no_focus=true",
  "",
].join("\n");

function flagsOf(argv) {
  return new Map(
    argv.map((arg) => {
      const at = arg.indexOf("=");
      if (at < 0) return [arg.replace(/^--/, ""), ""];
      return [arg.slice(2, at), arg.slice(at + 1)];
    }),
  );
}

export function readOptions(argv, cwd = process.cwd()) {
  const flags = flagsOf(argv);
  const options = {
    godot: flags.get("godot") || process.env.GODOT,
    shots: flags.get("shots"),
    out: flags.get("out"),
    project: resolve(cwd, flags.get("project") || "."),
  };
  for (const name of ["godot", "shots", "out"]) {
    if (!options[name]) throw new Error(`Pass --${name}=<value>.`);
  }
  const shots = resolve(cwd, options.shots);
  return { ...options, shots, out: resolve(cwd, options.out) };
}

export function shotCount(shotsFile) {
  const shots = JSON.parse(readFileSync(shotsFile, "utf8"));
  if (!Array.isArray(shots) || shots.length === 0) {
    throw new Error(`${shotsFile} holds no list of shots.`);
  }
  return shots.length;
}

function pngsIn(folder) {
  return readdirSync(folder).filter((name) => name.endsWith(".png"));
}

function clearPngs(folder) {
  mkdirSync(folder, { recursive: true });
  for (const name of pngsIn(folder)) rmSync(join(folder, name));
}

function capture(copy, options) {
  mkdirSync(join(copy, "_capture"), { recursive: true });
  for (const file of SCENE_FILES) {
    copyFileSync(join(HERE, file), join(copy, "_capture", file));
  }
  run("dotnet", ["build", "WriteOff.csproj", "-nologo", "-v:q"], copy);
  run(options.godot, ["--headless", "--path", ".", "--import"], copy);
  writeFileSync(join(copy, "override.cfg"), OUT_OF_THE_WAY);
  const scene = ["--path", ".", ...WINDOW, "res://_capture/capture.tscn"];
  const user = ["--", `--shots=${options.shots}`, `--out=${options.out}`];
  return run(options.godot, [...scene, ...user], copy);
}

function main() {
  const options = readOptions(process.argv.slice(2));
  const wanted = shotCount(options.shots);
  clearPngs(options.out);
  const copy = copyProject(options.project);
  try {
    const output = capture(copy, options);
    const saved = pngsIn(options.out).length;
    for (const line of errorLines(output)) console.error(line);
    console.log(`Saved ${saved} of ${wanted} shots in ${options.out}.`);
    process.exitCode = saved === wanted ? 0 : 1;
  } finally {
    rmSync(copy, { recursive: true, force: true });
  }
}

const entry = process.argv[1] && resolve(process.argv[1]);
if (entry === fileURLToPath(import.meta.url)) main();
