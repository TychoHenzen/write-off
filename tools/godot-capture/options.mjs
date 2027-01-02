// The count and validation of shots in capture.mjs's shots file.
import { readFileSync } from "node:fs";
export { readOptions } from "./command-options.mjs";

const SHOT_KEYS = new Set([
  "name",
  "examples",
  "flight_waypoints",
  "expect_tow_released",
  "eye",
  "target",
  "ship_frame",
  "shuttle",
  "shuttle_target",
  "beside_wreck",
  "wreck",
  "rock",
  "tow_crush",
  "setup",
  "impact",
  "aim_impact",
  "capture_eye",
  ...["press", "hold", "press_held", "finish_press"],
  ...["wait", "wait_for_ring", "expect_scan", "expect_tow"],
  ...["expect_docked", "expect_exit", "expect_reload", "expect_ring_ready"],
  ...["minimum_pad_clearance", "minimum_pad_distance", "maximum_ring_distance"],
  ...["maximum_wreck_distance", "maximum_pad_distance"],
  "shows",
  "expect_health",
  "expect_treatments",
]);

const NESTED_SHOT_KEYS = new Map([
  ["impact", new Set(["mass", "distance", "speed", "part", "scale"])],
  ["rock", new Set(["at", "radius"])],
  ["tow_crush", new Set(["radius", "approach_gap"])],
  ["wreck", new Set(["at", "spin", "velocity"])],
]);

export function shotCount(shotsFile) {
  const shots = JSON.parse(readFileSync(shotsFile, "utf8"));
  if (!Array.isArray(shots) || shots.length === 0) {
    throw new Error(`${shotsFile} holds no list of shots.`);
  }
  shots.forEach((shot, index) => validateShot(shot, index + 1, shotsFile));
  return shots.length;
}

function validateShot(shot, number, shotsFile) {
  if (!isShotObject(shot)) {
    throw new Error(`${shotsFile} shot ${number} is not an object.`);
  }
  validateKeys(shot, SHOT_KEYS, `${shotsFile} shot ${number}`);
  if (shot.flight_waypoints !== undefined) validateFlightWaypoints(shot);
  for (const [field, allowedKeys] of NESTED_SHOT_KEYS) {
    if (shot[field] !== undefined) {
      validateNested(shot[field], allowedKeys, field);
    }
  }
}

function validateFlightWaypoints(shot) {
  if (!validWaypointNames(shot.flight_waypoints)) {
    throw new Error("flight_waypoints must name real ring or pad waypoints.");
  }
  if (!Number.isInteger(shot.wait) || shot.wait < 6 || hasPlacement(shot)) {
    throw new Error("flight_waypoints require a tick budget, not placement.");
  }
}

function validWaypointNames(waypoints) {
  const allowed = ["ring-approach", "pad-above", "pad-approach"];
  return Array.isArray(waypoints) && waypoints.length > 0 &&
    waypoints.every((point) => allowed.includes(point));
}

function hasPlacement(shot) {
  return ["hold", "shuttle", "beside_wreck", "eye", "wreck"].some(
    (key) => key in shot,
  );
}

function validateNested(value, allowedKeys, field) {
  if (!isShotObject(value)) throw new Error(`${field} is not an object.`);
  validateKeys(value, allowedKeys, field);
}

function validateKeys(value, allowedKeys, description) {
  for (const key of Object.keys(value)) {
    if (!allowedKeys.has(key)) {
      throw new Error(`${description} has unknown key '${key}'.`);
    }
  }
}

function isShotObject(shot) {
  return shot != null && typeof shot === "object" && !Array.isArray(shot);
}
