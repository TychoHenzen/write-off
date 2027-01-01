import assert from "node:assert/strict";
import { mkdirSync, readFileSync, readdirSync, writeFileSync } from "node:fs";
import { join, resolve } from "node:path";
import { readOptions, shotCount } from "../options.mjs";
import { framesOf, runCapture } from "./call.mjs";

function optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder() {
  const cwd = resolve("work");
  const argv = ["--godot=g", "--shots=s.json", "--out=o", "--project=p"];
  assert.deepEqual(readOptions(argv, cwd), {
    godot: "g",
    shots: resolve(cwd, "s.json"),
    out: resolve(cwd, "o"),
    resolution: "1280x720",
    project: resolve(cwd, "p"),
    timeoutMs: 600000,
  });
}

function resolutionOfTheCommandLine_IsPassedThrough() {
  const options = readOptions(["--godot=g", "--shots=s.json", "--out=o", "--resolution=1920x1080"]);
  assert.equal(options.resolution, "1920x1080");
}

function invalidResolution_NamesTheExpectedFormat() {
  const argv = ["--godot=g", "--shots=s.json", "--out=o", "--resolution=wide"];
  assert.throws(() => readOptions(argv), /--resolution must be WIDTHxHEIGHT/);
}

function missingShots_NamesTheOption() {
  const argv = ["--godot=g", "--out=o"];
  assert.throws(() => readOptions(argv, resolve("work")), /Pass --shots=/);
}

function publishedHealthAndSurgeShots_AreAccepted() {
  const folder = resolve("tools/godot-capture");
  assert.equal(shotCount(resolve(folder, "health.json")), 12);
  assert.equal(shotCount(resolve(folder, "surge.json")), 5);
  const shotFiles = readdirSync(folder)
    .filter((name) => name.endsWith(".json"));
  for (const file of shotFiles) {
    shotCount(resolve(folder, file));
  }
}

function toolAndStateCapture_UseStableExportAndPrimitiveBridge() {
  const script = readFileSync("tools/godot-capture/capture.gd", "utf8");
  const hud = readFileSync("Game/Hud/Hud.tscn", "utf8");
  const stores = readFileSync("Game/Bay/StationStores.cs", "utf8");
  assert.match(hud, /Tool = NodePath\("Tool"\)/);
  assert.match(script, /hud\.Tool\.text/);
  assert.match(stores, /public double CaptureHealth\(\)/);
  assert.match(stores, /public double CaptureMedicalTreatments\(\)/);
  assert.match(script, /stores\.CaptureHealth\(\)/);
  assert.match(script, /stores\.CaptureMedicalTreatments\(\)/);
  assert.doesNotMatch(script, /Stores\.Today\.Stored|Hud\/ToolSlot/);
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

function unknownNestedKey_IsRejectedBeforeOutputOrBuild(world) {
  const output = join(world.root, "frames");
  mkdirSync(output, { recursive: true });
  writeFileSync(join(output, "sentinel.png"), "keep");
  const invalidObjects = [
    { field: "impact", value: { mass: 1, prt: true } },
    { field: "rock", value: { at: [0, 0, 0], raduis: 1 } },
    { field: "wreck", value: { at: [0, 0, 0], spins: [0, 0, 0] } },
  ];
  for (const invalid of invalidObjects) {
    const shots = [{ name: "test", [invalid.field]: invalid.value }];
    const run = runCapture(world, {}, { shots });
    assert.equal(run.status, 1, run.stdout);
    assert.match(run.stderr, /has unknown key/);
    assert.deepEqual(framesOf(world), ["sentinel.png"]);
  }
}

export const SHOT_OPTION_CASES = {
  optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder,
  resolutionOfTheCommandLine_IsPassedThrough,
  invalidResolution_NamesTheExpectedFormat,
  missingShots_NamesTheOption,
  publishedHealthAndSurgeShots_AreAccepted,
  toolAndStateCapture_UseStableExportAndPrimitiveBridge,
  unknownShotKey_IsRejected,
  unknownNestedKey_IsRejectedBeforeOutputOrBuild,
};
