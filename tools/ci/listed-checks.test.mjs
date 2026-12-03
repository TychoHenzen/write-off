// Runs listed-checks.mjs against a throwaway project.
// Usage: node tools/ci/listed-checks.test.mjs
import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { CASES } from "./listed-checks/testing/cases.mjs";
import { FAILURES } from "./listed-checks/testing/failures.mjs";
import {
  DOC,
  WORKFLOW,
  createWorld,
  edit,
  runTool,
} from "./listed-checks/testing/world.mjs";

function expectRun(world, flags, { status, patterns }) {
  const run = runTool(world, flags);
  assert.equal(run.status, status, run.output);
  for (const pattern of patterns) assert.match(run.output, pattern);
}

function runCase(world, expected) {
  for (const change of expected.changes) edit(world, change);
  expectRun(world, [], expected);
}

function toCrlf(world) {
  for (const file of [WORKFLOW, DOC]) {
    const path = join(world, file);
    const text = readFileSync(path, "utf8").replaceAll("\n", "\r\n");
    writeFileSync(path, text);
  }
  return world;
}

const scratch = mkdtempSync(join(tmpdir(), "listed-checks-test-"));
try {
  for (const expected of [...CASES, ...FAILURES]) {
    runCase(createWorld(scratch), expected);
  }
  const passing = { status: 0, patterns: [/gives every check/] };
  expectRun(toCrlf(createWorld(scratch)), [], passing);
  const refused = { status: 2, patterns: [/unknown argument --nope/] };
  expectRun(createWorld(scratch), ["--nope"], refused);
} finally {
  rmSync(scratch, { recursive: true, force: true });
}
console.log("listed-checks fixture: all cases passed");
