// The count and validation of shots in capture.mjs's shots file.
import { readFileSync } from "node:fs";
export { readOptions } from "./command-options.mjs";

const SHOT_KEYS = new Set([
  "name",
  "examples",
  "face_nearest_wreck",
  "eye",
  "target",
  "ship_frame",
  "shuttle",
  "beside_wreck",
  "wreck",
  "rock",
  "setup",
  "impact",
  "aim_impact",
  "capture_eye",
  ...["press", "hold", "press_held", "finish_press"],
  ...["wait", "wait_for_ring", "expect_scan", "expect_tow"],
  ...["expect_docked", "expect_exit", "expect_reload"],
  ...["minimum_pad_clearance", "minimum_pad_distance", "maximum_ring_distance"],
  ...["maximum_wreck_distance", "maximum_pad_distance"],
  "shows",
  "expect_health",
  "expect_treatments",
]);

const NESTED_SHOT_KEYS = new Map([
  ["impact", new Set(["mass", "distance", "speed", "part", "scale"])],
  ["rock", new Set(["at", "radius"])],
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
  for (const [field, allowedKeys] of NESTED_SHOT_KEYS) {
    if (shot[field] !== undefined) {
      validateNested(shot[field], allowedKeys, field);
    }
  }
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
