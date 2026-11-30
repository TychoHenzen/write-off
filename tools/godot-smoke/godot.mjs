// Runs commands and Godot in the project copy, and reads error lines and
// scripted-check results out of their output.
import { spawnSync } from "node:child_process";
import { existsSync, readdirSync } from "node:fs";
import { join } from "node:path";

const ERROR_LINE = /^(ERROR|SCRIPT ERROR|USER ERROR)\b|Unhandled exception/;
const LINE_BREAK = /\r?\n/;
const SPAWN = { encoding: "utf8", windowsHide: true, maxBuffer: 1 << 26 };

export function run(command, args, cwd) {
  const result = spawnSync(command, args, { ...SPAWN, cwd });
  const output = `${result.stdout ?? ""}${result.stderr ?? ""}`;
  if (result.status !== 0) {
    const call = [command, ...args].join(" ");
    const tail = output.slice(-4000);
    throw new Error(`${call} exited with ${result.status}\n${tail}`);
  }
  return output;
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
export function runScene(copy, options, check) {
  const args = ["--headless", "--path", ".", "--fixed-fps", "60"];
  args.push("--quit-after", options.frames);
  if (check) args.push(`res://Game/Smoke/${check}.tscn`);
  const output = run(options.godot, args, copy);
  const passed = !check || output.includes(`SMOKE OK: ${check}`);
  const silent = passed ? [] : [`${check} never printed SMOKE OK`];
  return [...errorLines(output), ...silent];
}
