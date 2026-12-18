// Runs record.mjs on throwaway copies of the saved ship folder, with the real
// .NET SDK, and checks that it writes every seed-<number>.json again, leaves a
// file that is already right as it is, and writes nothing when a file is
// misnamed or misspelled on the command line, the build fails or the
// generator throws, and that it follows a changed Data/generator.json.
// Usage: node tools/snapshots/record.test.mjs
import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import {
  refusesALeadingZero, refusesAMalformedOption, refusesAStrangeName,
} from "./testing/refusals.mjs";
import {
  COMMITTED, STALE, brokenProject, changeTunable, createWorld, read, record,
} from "./testing/world.mjs";

function recordsEverySeed(scratch) {
  const committed = readFileSync(COMMITTED, "utf8");
  const { root, folder } = createWorld(scratch, "every", {
    "seed-1234.json": STALE,
    "seed-7.json": committed,
  });
  const done = record(root);
  assert.equal(done.status, 0, done.output);
  assert.equal(read(folder, "seed-1234.json"), committed);
  const first = JSON.parse(read(folder, "seed-1234.json"));
  const other = JSON.parse(read(folder, "seed-7.json"));
  assert.notDeepEqual(other.stats, first.stats, "seed 7 kept the stats");
  assert.ok(other.ship.name.endsWith(`, ${other.stats.length} m`));
  assert.notEqual(other.ship.name, first.ship.name);
}

function followsAChangedTunable(scratch) {
  const committed = readFileSync(COMMITTED, "utf8");
  const { root, folder } = createWorld(scratch, "tunable", {
    "seed-1234.json": committed,
  });
  changeTunable(root, '"mass_per_metre": 280', '"mass_per_metre": 281');
  const done = record(root);
  assert.equal(done.status, 0, done.output);
  const keel = (t) => t.split("\n").find((l) => l.includes('"id":"keel"'));
  const recorded = read(folder, "seed-1234.json");
  assert.match(keel(committed), /"mass":15400/);
  assert.match(keel(recorded), /"mass":15455/);
}

function leavesFilesWhenTheBuildFails(scratch) {
  const { root, folder } = createWorld(scratch, "build", {
    "seed-1234.json": STALE,
  });
  const done = record(root, [`--project=${brokenProject(scratch)}`]);
  assert.notEqual(done.status, 0);
  assert.match(done.output, /error CS/);
  assert.equal(read(folder, "seed-1234.json"), STALE);
}

function leavesFilesWhenTheGeneratorFails(scratch) {
  const { root, folder } = createWorld(scratch, "throws", {
    "seed-1234.json": STALE,
    "seed-99999999999.json": STALE,
  });
  const done = record(root);
  assert.notEqual(done.status, 0);
  assert.match(done.output, /99999999999|too large|Overflow/i);
  assert.equal(read(folder, "seed-1234.json"), STALE);
  assert.equal(read(folder, "seed-99999999999.json"), STALE);
}

const scratch = mkdtempSync(join(tmpdir(), "record-test-"));
try {
  refusesAStrangeName(scratch);
  refusesALeadingZero(scratch);
  refusesAMalformedOption(scratch);
  leavesFilesWhenTheBuildFails(scratch);
  recordsEverySeed(scratch);
  followsAChangedTunable(scratch);
  leavesFilesWhenTheGeneratorFails(scratch);
} finally {
  rmSync(scratch, { recursive: true, force: true });
}
console.log("record fixture: all cases passed");
