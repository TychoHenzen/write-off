// Stands in for dotnet and Godot in the smoke and capture fixtures. A phase is
// build, import or scene. FAKE_FAIL names the phase that fails: a build exits
// 1, a smoke scene never says it passed and the capture scene saves no shot.
// FAKE_HANG names the phase that stays busy until something ends it, and
// writes the FAKE_BUSY file once it is. FAKE_LINGER names the phase that leaves
// a process behind in its folder. FAKE_ERROR names the phase that prints an
// ERROR line, and a scene that does so still prints SMOKE OK. A smoke scene
// given fewer frames than FAKE_NEEDS_FRAMES quits before it says it passed.
import { existsSync, readdirSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { linger, stayBusy } from "./processes.mjs";

const [tool, ...args] = process.argv.slice(2);
const CAPTURE_SCENE = "res://_capture/capture.tscn";

function phaseOf() {
  if (tool === "dotnet") return "build";
  if (args.includes("--check-only")) return "check";
  return args.includes("--import") ? "import" : "scene";
}

// Godot's import writes a .uid file beside each script that has none.
function writeUids(folder) {
  for (const entry of readdirSync(folder, { withFileTypes: true })) {
    const path = join(folder, entry.name);
    if (entry.isDirectory()) writeUids(path);
    if (!path.endsWith(".cs") || existsSync(`${path}.uid`)) continue;
    writeFileSync(`${path}.uid`, "uid://new\n");
  }
}

function enoughFrames() {
  if (process.env.FAKE_NEEDS_WALL) return !args.includes("--quit-after");
  const given = Number(args[args.indexOf("--quit-after") + 1]);
  return !(given < Number(process.env.FAKE_NEEDS_FRAMES ?? 0));
}

function passScene() {
  const check = args.at(-1).match(/Smoke\/(\w+)\.tscn$/)?.[1];
  if (check && enoughFrames()) console.log(`SMOKE OK: ${check}`);
}

// The capture scene saves one PNG per shot of --shots into the --out folder,
// and prints FAKE_MISS as the line of a shot that missed what it should show.
function saveShots() {
  const flag = (name) => args.find((arg) => arg.startsWith(`--${name}=`));
  const shots = JSON.parse(readFileSync(flag("shots").slice(8), "utf8"));
  const out = flag("out").slice(6);
  const file = (shot, at) => `${String(at).padStart(2, "0")}-${shot.name}.png`;
  shots.forEach((shot, at) => writeFileSync(join(out, file(shot, at)), ""));
  console.log(`CAPTURE profile fixed-fps=${args.includes("--fixed-fps")}`);
  const resolution = args[args.indexOf("--resolution") + 1];
  console.log(`CAPTURE profile resolution=${resolution}`);
  if (process.env.FAKE_MISS) console.log(process.env.FAKE_MISS);
  if (process.env.FAKE_PROFILE) console.log(process.env.FAKE_PROFILE);
  if (process.env.FAKE_TELEMETRY) console.log(process.env.FAKE_TELEMETRY);
}

function playScene() {
  if (args.includes(CAPTURE_SCENE)) return saveShots();
  return passScene();
}

const WORK = {
  build: () => {},
  import: () => writeUids(process.cwd()),
  check: () => {},
  scene: playScene,
};

// A failing scene prints 30 lines and stops, so a report of its last lines
// holds the end of them and none of the start.
function fail(phase) {
  process.exitCode = ["build", "check"].includes(phase) ? 1 : 0;
  if (phase !== "scene") return;
  for (let line = 1; line <= 30; line += 1) {
    console.log(`fake godot line ${line}`);
  }
}

function hangsHere(phase) {
  const check = `/Smoke/${process.env.FAKE_HANG_CHECK}.tscn`;
  return process.env.FAKE_HANG === phase
    || (phase === "scene" && args.at(-1)?.endsWith(check));
}

function act(phase) {
  if (process.env.FAKE_ERROR === phase) console.log("ERROR: fake scene error");
  if (hangsHere(phase)) return stayBusy();
  if (process.env.FAKE_FAIL === phase) return fail(phase);
  if (process.env.FAKE_LINGER === phase) linger();
  return WORK[phase]();
}

act(phaseOf());
