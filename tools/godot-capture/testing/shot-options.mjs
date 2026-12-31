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
    project: resolve(cwd, "p"),
    realtime: false,
    timeoutMs: 600000,
  });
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

function flightProfile_RequiresCompletedRecoveryRoute() {
  const path = resolve("tools/godot-capture/flight-profile.json");
  const shots = JSON.parse(readFileSync(path, "utf8"));
  const byName = new Map(shots.map((shot) => [shot.name, shot]));
  const steady = byName.get("steady-flight");
  assert.equal(steady.wait_for_ring, true);
  assert.equal(steady.minimum_pad_distance, 2000);
  const { pad } = JSON.parse(readFileSync("Data/shuttle.json", "utf8"));
  const { origin } = JSON.parse(readFileSync("Data/ring.json", "utf8"));
  const padToRing = Math.hypot(
    pad.x - origin.x, pad.y - origin.y, pad.z - origin.z,
  );
  assert.ok(steady.maximum_ring_distance > 0 &&
    steady.maximum_ring_distance < padToRing);
  assert.equal(steady.maximum_ring_distance, 200);
  assert.ok(byName.get("scan-pass").maximum_wreck_distance > 0);
  assert.ok(byName.get("tow-near-debris").maximum_wreck_distance > 0);
  assert.equal(byName.get("bay-clearance").minimum_pad_clearance, 200);
  assert.deepEqual(byName.get("vertical-braking").hold, ["brake"]);
  assert.deepEqual(steady.flight_waypoints, ["ring-approach"]);
  assert.deepEqual(byName.get("scan-pass").press, ["long_range_scan", "close_pass"]);
  assert.equal(byName.get("scan-pass").expect_scan, true);
  assert.equal(byName.get("tow-near-debris").expect_tow, true);
  const returning = byName.get("return-flight");
  assert.deepEqual(returning.flight_waypoints, ["pad-above", "pad-approach"]);
  assert.equal(returning.maximum_pad_distance, 20);
  assert.equal(returning.expect_tow_released, true);
  for (const shot of shots) {
    for (const key of ["shuttle", "beside_wreck", "eye", "wreck"]) {
      assert.equal(shot[key], undefined, `route must not set ${key}`);
    }
  }
  assert.equal(byName.get("docking").expect_docked, true);
  assert.equal(byName.get("exit-save-reload").expect_reload, true);
}

function flightWaypoints_RejectPlacementAndMissingBudget(world) {
  const path = resolve(world.root, "waypoints.json");
  const shot = { name: "test", flight_waypoints: ["ring-approach"] };
  for (const invalid of [
    shot,
    { ...shot, wait: 60, shuttle: [0, 0, 0] },
    { ...shot, wait: 60, flight_waypoints: ["nowhere"] },
  ]) {
    writeFileSync(path, JSON.stringify([invalid]));
    assert.throws(() => shotCount(path), /flight_waypoints/);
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
  missingShots_NamesTheOption,
  publishedHealthAndSurgeShots_AreAccepted,
  flightProfile_RequiresCompletedRecoveryRoute,
  flightWaypoints_RejectPlacementAndMissingBudget,
  unknownShotKey_IsRejected,
  unknownNestedKey_IsRejectedBeforeOutputOrBuild,
};
