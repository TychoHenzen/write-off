// How the capture fixture starts capture.mjs on a stand-in world, with
// stand-ins for dotnet and Godot, and which frames the stand-in Godot saves.
import { readdirSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { FAKES, runCall, worldEnv } from "../../godot-smoke/testing/world.mjs";

const CAPTURE = fileURLToPath(new URL("../capture.mjs", import.meta.url));

export const SHOTS = [{ name: "spawn" }, { name: "overview" }];
export const FRAMES = ["00-spawn.png", "01-overview.png"];

function outOf(world) {
  return join(world.root, "frames");
}

// flags are the options after the two that every run needs: --shots and --out.
// A run that does not say where Godot is gets the stand-in's name.
export function captureCall(world, fake = {}, flags = ["--godot=godot"]) {
  const shots = join(world.root, "shots.json");
  writeFileSync(shots, JSON.stringify(SHOTS));
  const options = { cwd: world.project, env: worldEnv(world, fake) };
  const needed = [`--shots=${shots}`, `--out=${outOf(world)}`];
  return { args: ["--import", FAKES, CAPTURE, ...needed, ...flags], options };
}

export function runCapture(world, fake = {}, flags = ["--godot=godot"]) {
  return runCall(captureCall(world, fake, flags));
}

export function framesOf(world) {
  return readdirSync(outOf(world)).sort();
}
