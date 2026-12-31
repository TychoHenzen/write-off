// The options of capture.mjs, read from its command line and environment, and
// the count of shots its shots file holds.
import { readFileSync } from "node:fs";
import { resolve } from "node:path";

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

function flagsOf(argv) {
  return new Map(
    argv.map((arg) => {
      const at = arg.indexOf("=");
      if (at < 0) return [arg.replace(/^--/, ""), ""];
      return [arg.slice(2, at), arg.slice(at + 1)];
    }),
  );
}

export function readOptions(argv, cwd = process.cwd()) {
  const flags = flagsOf(argv);
  const seconds = Number(flags.has("timeout-seconds") ? flags.get("timeout-seconds") : 600);
  if (!Number.isInteger(seconds) || seconds < 1 || seconds > 3600) {
    throw new Error("--timeout-seconds must be a whole number from 1 to 3600.");
  }
  const options = {
    godot: flags.get("godot") || process.env.GODOT,
    shots: flags.get("shots"),
    out: flags.get("out"),
    project: resolve(cwd, flags.get("project") || "."),
    timeoutMs: seconds * 1000,
  };
  for (const name of ["godot", "shots", "out"]) {
    if (!options[name]) throw new Error(`Pass --${name}=<value>.`);
  }
  const shots = resolve(cwd, options.shots);
  return { ...options, shots, out: resolve(cwd, options.out) };
}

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
