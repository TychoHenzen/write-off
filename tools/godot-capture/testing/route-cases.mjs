import assert from "node:assert/strict";
import { readFileSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";
import { shotCount } from "../options.mjs";

function flightProfile_RequiresCompletedRecoveryRoute() {
  const path = resolve("tools/godot-capture/flight-profile.json");
  const shots = JSON.parse(readFileSync(path, "utf8"));
  const byName = new Map(shots.map((shot) => [shot.name, shot]));
  const steady = byName.get("steady-flight");
  assertReadyWithoutWait(shots, steady);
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
  assert.deepEqual(byName.get("scan-pass").press,
    ["long_range_scan", "close_pass"]);
  assert.equal(byName.get("scan-pass").expect_scan, true);
  assertTowCrush(byName.get("tow-near-debris"));
  assertReturning(byName);
  assertNoPlacement(shots);
}

function assertTowCrush(tow) {
  assert.equal(tow.expect_tow, true);
  assert.deepEqual(tow.press,
    ["long_range_scan", "tow_lock", "tow_pulse", "tow_pulse", "tow_pulse"]);
  assert.deepEqual(tow.tow_crush, { radius: 6, approach_gap: 12 });
}

function assertReadyWithoutWait(shots, steady) {
  assert.ok(shots.every((shot) => !shot.wait_for_ring));
  for (const shot of shots.slice(shots.indexOf(steady))) {
    assert.equal(shot.expect_ring_ready, true);
  }
}

function assertReturning(byName) {
  const returning = byName.get("return-flight");
  assert.deepEqual(returning.flight_waypoints, ["pad-above", "pad-approach"]);
  assert.equal(returning.maximum_pad_distance, 20);
  assert.equal(returning.expect_tow_released, true);
  assert.equal(byName.get("docking").expect_docked, true);
  assert.equal(byName.get("exit-save-reload").expect_reload, true);
}

function assertNoPlacement(shots) {
  for (const shot of shots) {
    for (const key of ["shuttle", "beside_wreck", "eye", "wreck"]) {
      assert.equal(shot[key], undefined, `route must not set ${key}`);
    }
  }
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

export const ROUTE_CASES = {
  flightProfile_RequiresCompletedRecoveryRoute,
  flightWaypoints_RejectPlacementAndMissingBudget,
};
