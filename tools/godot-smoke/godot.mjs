// Runs commands and Godot in the project copy, and reads error lines and
// scripted-check results out of their output.
import { spawnSync } from "node:child_process";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import { join } from "node:path";
import { checked, runUntil } from "./command.mjs";

const ERROR_LINE = /^(ERROR|SCRIPT ERROR|USER ERROR)\b|Unhandled exception/;
const LINE_BREAK = /\r?\n/;
const TAIL_LINES = 20;
const FRAMES_OF = /^metadata\/smoke_frames = (\d+)\r?$/m;
const WALL_OF = /^metadata\/smoke_wall_seconds = (\d+)\r?$/m;
const SPAWN = { encoding: "utf8", windowsHide: true, maxBuffer: 1 << 26 };

// Without node reuse every MSBuild worker is a child of this build, so ending
// the build ends them and none is left working in the copy.
export const BUILD = [
  "build",
  "WriteOff.csproj",
  "-nologo",
  "-v:q",
  "-nodeReuse:false",
];

export function run(command, args, cwd) {
  const result = spawnSync(command, args, { ...SPAWN, cwd });
  const output = `${result.stdout ?? ""}${result.stderr ?? ""}`;
  return checked([command, ...args], result.status, output);
}

export function errorLines(output) {
  return output.split(LINE_BREAK).filter((line) => ERROR_LINE.test(line));
}

export function scriptedChecks(copy) {
  const folder = join(copy, "Game", "Smoke");
  if (!existsSync(folder)) return [];
  return readdirSync(folder)
    .filter((name) => name.endsWith(".tscn"))
    .map((name) => name.replace(/\.tscn$/, ""));
}

// How a scene that never printed SMOKE OK is reported: with the end of its
// Godot output, because the lines before it rarely say why it stopped. One
// entry, so the run still counts one failure for the scene.
export function silentReport(check, output) {
  const lines = output.split(LINE_BREAK).filter((line) => line.trim() !== "");
  const tail = lines.slice(-TAIL_LINES).map((line) => `    ${line}`);
  const head = `${check} never printed SMOKE OK`;
  if (tail.length === 0) return `${head}, and Godot printed nothing.`;
  return [`${head}. Last lines of its Godot output:`, ...tail].join("\n");
}

// --fixed-fps steps one physics tick per frame, as fast as the machine
// allows, so frame counts are exact. A scripted check must print SMOKE OK.
// Most checks name a simulated frame budget. An asynchronous ring check names a
// bounded wall-clock deadline instead: a disabled fresh bay can run thousands
// of fixed frames while real ship generation proceeds. In either case it must
// actually print SMOKE OK; the gameplay's fixed physics step is unchanged.
function timingOf(copy, check, frames) {
  if (!check) return { frames };
  const scene = join(copy, "Game", "Smoke", `${check}.tscn`);
  const content = readFileSync(scene, "utf8");
  const wall = WALL_OF.exec(content)?.[1];
  if (wall === undefined) {
    return { frames: FRAMES_OF.exec(content)?.[1] ?? frames };
  }
  const seconds = Number(wall);
  if (seconds < 1 || seconds > 600) {
    throw new Error(`${check}: smoke_wall_seconds must be 1..600`);
  }
  return { timeoutMs: seconds * 1000 };
}

export async function runScene(copy, options, check) {
  const args = ["--headless", "--path", ".", "--fixed-fps", "60"];
  const timing = timingOf(copy, check, options.frames);
  if (timing.frames !== undefined) args.push("--quit-after", timing.frames);
  if (check) args.push(`res://Game/Smoke/${check}.tscn`);
  const place = { cwd: copy, stop: options.stop, timeoutMs: timing.timeoutMs };
  const output = await runUntil(options.godot, args, place);
  const passed = !check || output.includes(`SMOKE OK: ${check}`);
  const silent = passed ? [] : [silentReport(check, output)];
  return [...errorLines(output), ...silent];
}
