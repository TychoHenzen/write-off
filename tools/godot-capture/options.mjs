// The count and validation of shots in capture.mjs's shots file.
import { readFileSync } from "node:fs";
export { readOptions } from "./command-options.mjs";

const SHOT_KEYS = new Set([
  "name",
  "examples",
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
  "press",
  "hold",
  "press_held",
  "wait",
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
  if (!isShotObject(value)) {
    throw new Error(`${field} is not an object.`);
  }
  validateKeys(value, allowedKeys, field);
}

function validateKeys(value, allowedKeys, description) {
  for (const key of Object.keys(value)) {
    if (!allowedKeys.has(key)) {
      const message = `${description} has unknown key '${key}'.`;
      throw new Error(message);
    }
  }
}

function isShotObject(shot) {
  return shot !== null && typeof shot === "object" && !Array.isArray(shot);
}
