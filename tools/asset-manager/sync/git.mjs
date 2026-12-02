import { spawnSync } from "node:child_process";
import { fail } from "./fail.mjs";

export function git(cwd, args, input) {
  const run = spawnSync("git", ["-C", cwd, ...args], {
    input,
    maxBuffer: 1 << 30,
    windowsHide: true,
  });
  if (run.error) throw run.error;
  return run;
}

export function gitText(cwd, args) {
  const run = git(cwd, args);
  if (run.status !== 0) {
    fail(`git ${args.join(" ")} failed in ${cwd}: `
      + `${run.stderr.toString().trim()}`);
  }
  return run.stdout.toString().trim();
}

export function requireOk(run, command) {
  if (run.status !== 0) {
    fail(`${command} failed: ${run.stderr.toString().trim()}`);
  }
}
