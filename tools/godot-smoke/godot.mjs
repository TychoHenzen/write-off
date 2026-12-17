// Runs commands and Godot in the project copy, and reads error lines and
// scripted-check results out of their output.
import { spawnSync } from "node:child_process";
import { existsSync, readdirSync } from "node:fs";
import { join } from "node:path";
import { checked, runUntil } from "./command.mjs";

const ERROR_LINE = /^(ERROR|SCRIPT ERROR|USER ERROR)\b|Unhandled exception/;
const LINE_BREAK = /\r?\n/;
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

// --fixed-fps steps one physics tick per frame, as fast as the machine
// allows, so frame counts are exact. A scripted check must print SMOKE OK.
export async function runScene(copy, options, check) {
  const args = ["--headless", "--path", ".", "--fixed-fps", "60"];
  args.push("--quit-after", options.frames);
  if (check) args.push(`res://Game/Smoke/${check}.tscn`);
  const place = { cwd: copy, stop: options.stop };
  const output = await runUntil(options.godot, args, place);
  const passed = !check || output.includes(`SMOKE OK: ${check}`);
  const silent = passed ? [] : [`${check} never printed SMOKE OK`];
  return [...errorLines(output), ...silent];
}
