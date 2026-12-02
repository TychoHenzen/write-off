// Runs gate-limits.mjs against a throwaway project and a fake scanner.
// Usage: node tools/ci/gate-limits.test.mjs
import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { createWorld, runTool } from "./gate-limits/testing/world.mjs";

const BEGIN = "<!-- gate-limits:begin -->";
const END = "<!-- gate-limits:end -->";
const DOC = "docs/CODING_STANDARD.md";
const LIMIT = "packages/quality-guard/skills/quality-refactor/scripts/limit";

const TABLE = [
  "| Limit | Value |",
  "| --- | --- |",
  "| Line length, C# | at most 120 characters |",
  "| Line length, other scanned files | at most 80 characters |",
  "| File length | at most 99 lines by `wc -l` " +
    "(the scanner's own limit is 100) |",
  "| Method length | at most 30 lines |",
  "| Cyclomatic complexity | at most 5 |",
  "| Nesting depth | at most 3 |",
  "| Parameters per method | at most 3 |",
  "| Top-level types per file | at most 1 |",
  "| Repeated block | a 6-line block may occur this many times: 1 |",
  "| Core coverage | at least 95% line, 90% branch |",
  "| Findings that block a pull request " +
    "| new ones of severity medium or higher |",
  "| Fix quota, when changed files already hold findings " +
    "| remove 1 medium or high, or 3 low |",
];

const WRITTEN = ["intro", BEGIN, ...TABLE, END, "outro", ""].join("\n");

const read = (path) => readFileSync(path, "utf8");

function edit(path, find, replacement) {
  const text = read(path);
  assert.ok(text.includes(find), `${path} does not hold ${find}`);
  writeFileSync(path, text.replace(find, replacement));
}

const editing = (name, find, replacement) => (world) =>
  edit(join(world.project, name), find, replacement);

function expectRun(world, flags, status) {
  const run = runTool(world, flags);
  assert.equal(run.status, status, run.output);
  return run.output;
}

function expectWrite(world) {
  expectRun(world, ["--write"], 0);
  assert.equal(read(world.doc), WRITTEN);
}

function renderStaleAndRecover(world) {
  expectWrite(world);
  expectRun(world, [], 0);
  edit(world.doc, "at most 30 lines", "at most 40 lines");
  const stale = read(world.doc);
  const output = expectRun(world, [], 1);
  assert.ok(output.includes('stale row "Method length"'), output);
  assert.equal(read(world.doc), stale);
  expectWrite(world);
}

const FAILURES = [
  [
    /WriteOff\.UnitTests\.csproj/,
    editing("UnitTests/WriteOff.UnitTests.csproj", "<Threshold>95,90", ""),
  ],
  [/gate-limits:begin/, editing(DOC, BEGIN, "")],
  [/gate-limits:end/, editing(DOC, END, `${END}\n${END}`)],
  [
    /file probe missed/,
    (world) => writeFileSync(join(world.scanner, LIMIT), "1000"),
  ],
  [
    /ci\.yml/,
    editing(".github/workflows/ci.yml", "quality-pr-gate", "another"),
  ],
];

const scratch = mkdtempSync(join(tmpdir(), "gate-limits-test-"));
try {
  renderStaleAndRecover(createWorld(scratch));
  const missing = [`--scanner=${join(scratch, "none")}`];
  assert.match(expectRun(createWorld(scratch), missing, 2), /scanner/);
  for (const [pattern, spoil] of FAILURES) {
    const world = createWorld(scratch);
    spoil(world);
    assert.match(expectRun(world, [], 2), pattern);
  }
} finally {
  rmSync(scratch, { recursive: true, force: true });
}
console.log("gate-limits fixture: all cases passed");
