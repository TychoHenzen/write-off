import assert from "node:assert/strict";
import { readdirSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";
import { readOptions, shotCount } from "../options.mjs";

function optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder() {
  const cwd = resolve("work");
  const argv = ["--godot=g", "--shots=s.json", "--out=o", "--project=p"];
  assert.deepEqual(readOptions(argv, cwd), {
    godot: "g",
    shots: resolve(cwd, "s.json"),
    out: resolve(cwd, "o"),
    project: resolve(cwd, "p"),
  });
}

function missingShots_NamesTheOption() {
  const argv = ["--godot=g", "--out=o"];
  assert.throws(() => readOptions(argv, resolve("work")), /Pass --shots=/);
}

function publishedHealthAndSurgeShots_AreAccepted() {
  const folder = resolve("tools/godot-capture");
  assert.equal(shotCount(resolve(folder, "health.json")), 12);
  assert.equal(shotCount(resolve(folder, "surge.json")), 3);
  const shotFiles = readdirSync(folder)
    .filter((name) => name.endsWith(".json"));
  for (const file of shotFiles) {
    shotCount(resolve(folder, file));
  }
}

function unknownShotKey_IsRejected(world) {
  const shotsFile = resolve(world.root, "unknown-shot-key.json");
  const shot = { name: "test", unknown_key: true };
  writeFileSync(shotsFile, JSON.stringify([shot]));
  assert.throws(
    () => shotCount(shotsFile),
    /shot 1 has unknown key 'unknown_key'/,
  );
}

export const SHOT_OPTION_CASES = {
  optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder,
  missingShots_NamesTheOption,
  publishedHealthAndSurgeShots_AreAccepted,
  unknownShotKey_IsRejected,
};
