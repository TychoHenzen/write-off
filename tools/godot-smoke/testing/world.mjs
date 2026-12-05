// A tiny stand-in project, with a temp folder of its own, that the smoke
// fixture runs smoke.mjs on with stand-ins for dotnet and Godot.
import { spawnSync } from "node:child_process";
import { mkdirSync, mkdtempSync, readdirSync, writeFileSync } from "node:fs";
import { rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

const FAKES = new URL("./fakes.mjs", import.meta.url).href;
const SMOKE = fileURLToPath(new URL("../smoke.mjs", import.meta.url));

export const UID = join("Game", "Thing.cs.uid");

export function makeWorld() {
  const root = mkdtempSync(join(tmpdir(), "smoke-fixture-"));
  const project = join(root, "project");
  const temp = join(root, "temp");
  mkdirSync(join(project, "Game", "Smoke"), { recursive: true });
  mkdirSync(temp);
  writeFileSync(join(project, "Game", "Thing.cs"), "// a script\n");
  writeFileSync(join(project, UID), "uid://thing\n");
  writeFileSync(join(project, "Game", "Smoke", "FakeSmoke.tscn"), "");
  return { root, project, temp, busy: join(root, "busy") };
}

// How to start smoke.mjs on the world. fake holds the stand-ins' settings.
export function smokeCall(world, fake) {
  const temp = { TEMP: world.temp, TMP: world.temp, TMPDIR: world.temp };
  const env = { ...process.env, ...temp, FAKE_BUSY: world.busy, ...fake };
  const args = ["--import", FAKES, SMOKE, "--godot=godot"];
  return { args, options: { cwd: world.project, env } };
}

export function runSmoke(world, fake = {}, flags = []) {
  const { args, options } = smokeCall(world, fake);
  const limits = { encoding: "utf8", windowsHide: true, timeout: 60000 };
  const all = [...args, ...flags];
  return spawnSync(process.execPath, all, { ...options, ...limits });
}

export function copiesLeft(world) {
  const names = readdirSync(world.temp);
  return names.filter((name) => name.startsWith("write-off-smoke-"));
}

// Waits for a folder still held after a case failed, so that the removal does
// not hide the failure.
export function removeWorld(world) {
  const retries = { maxRetries: 10, retryDelay: 200 };
  return rm(world.root, { recursive: true, force: true, ...retries });
}
