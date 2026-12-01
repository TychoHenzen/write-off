// Runs retry-known-flake.mjs against a fake command that replays a plan.
// Usage: node tools/ci/retry-known-flake.test.mjs
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import {
  existsSync,
  mkdtempSync,
  readFileSync,
  rmSync,
  writeFileSync,
} from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const wrapper = join(
  dirname(fileURLToPath(import.meta.url)),
  "retry-known-flake.mjs",
);

const FAKE = `
import { existsSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
const dir = process.argv[2];
const plan = JSON.parse(readFileSync(join(dir, "plan.json"), "utf8"));
const file = join(dir, "count");
const count = existsSync(file) ? Number(readFileSync(file, "utf8")) : 0;
const step = plan[count];
console.log(step.text);
writeFileSync(file, String(count + 1));
process.exit(step.status);
`;

function writeFake(dir) {
  writeFileSync(join(dir, "fake.mjs"), FAKE);
  return join(dir, "fake.mjs");
}

function runWrapper(plan, attempts, options = {}) {
  const dir = mkdtempSync(join(tmpdir(), "rkf-"));
  writeFileSync(join(dir, "plan.json"), JSON.stringify(plan));
  const fake = writeFake(dir);
  const command = options.command ?? [process.execPath, fake, dir];
  const flags = [`--attempts=${attempts}`, "--delay-ms=0"];
  if (options.match !== false) flags.unshift("--match=FLAKE");
  const result = spawnSync(
    process.execPath,
    [wrapper, ...flags, "--", ...command],
    { encoding: "utf8", windowsHide: true },
  );
  const counter = join(dir, "count");
  const runs = existsSync(counter) ? Number(readFileSync(counter, "utf8")) : 0;
  rmSync(dir, { recursive: true, force: true });
  return { status: result.status, stdout: result.stdout, runs };
}

const flake = { status: 4, text: "FLAKE" };
const ok = { status: 0, text: "fine" };
const warnings = (out) =>
  out.split("\n").filter((line) => line.startsWith("::warning::")).length;

const a = runWrapper([flake, flake, ok], 3);
assert.deepEqual([a.status, a.runs, warnings(a.stdout)], [0, 3, 2]);
const b = runWrapper([flake, flake, flake], 3);
assert.deepEqual([b.status, b.runs, warnings(b.stdout)], [4, 3, 2]);
const c = runWrapper([{ status: 2, text: "diff" }], 3);
assert.deepEqual([c.status, c.runs, warnings(c.stdout)], [2, 1, 0]);
const d = runWrapper([ok], 3);
assert.deepEqual([d.status, d.runs], [0, 1]);
const e = runWrapper([ok], 3, { match: false });
assert.deepEqual([e.status, e.runs], [64, 0]);
const f = runWrapper([ok], 3, { command: ["does-not-exist-xyz"] });
assert.deepEqual([f.status, f.runs, warnings(f.stdout)], [1, 0, 0]);
console.log("retry-known-flake: all cases passed");
