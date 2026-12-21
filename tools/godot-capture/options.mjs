// The options of capture.mjs, read from its command line and environment, and
// the count of shots its shots file holds.
import { readFileSync } from "node:fs";
import { resolve } from "node:path";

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
  const options = {
    godot: flags.get("godot") || process.env.GODOT,
    shots: flags.get("shots"),
    out: flags.get("out"),
    project: resolve(cwd, flags.get("project") || "."),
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
  return shots.length;
}
