// Capture command flags and the per-command wall-clock deadline.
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

function timeoutOf(flags) {
  const seconds = Number(flags.get("timeout-seconds") ?? 600);
  if (!Number.isInteger(seconds) || seconds < 1 || seconds > 3600) {
    throw new Error("--timeout-seconds must be a whole number from 1 to 3600.");
  }
  return seconds * 1000;
}

function resolutionOf(flags) {
  const resolution = flags.get("resolution") || "1280x720";
  if (!/^[1-9]\d*x[1-9]\d*$/.test(resolution)) {
    throw new Error("--resolution must be positive WIDTHxHEIGHT integers.");
  }
  return resolution;
}

export function readOptions(argv, cwd = process.cwd()) {
  const flags = flagsOf(argv);
  const options = {
    godot: flags.get("godot") || process.env.GODOT,
    shots: flags.get("shots"),
    out: flags.get("out"),
    resolution: resolutionOf(flags),
    project: resolve(cwd, flags.get("project") || "."),
    realtime: flags.has("realtime"),
    timeoutMs: timeoutOf(flags),
  };
  for (const name of ["godot", "shots", "out"]) {
    if (!options[name]) throw new Error(`Pass --${name}=<value>.`);
  }
  const shots = resolve(cwd, options.shots);
  return { ...options, shots, out: resolve(cwd, options.out) };
}
