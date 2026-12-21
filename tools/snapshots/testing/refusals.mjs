// Cases of record.test.mjs in which record.mjs must stop before it writes.
import assert from "node:assert/strict";
import { readdirSync } from "node:fs";
import { STALE, createWorld, read, record, recordWith } from "./world.mjs";

function refused(done, folder, mentions) {
  assert.notEqual(done.status, 0, done.output);
  for (const text of mentions) assert.match(done.output, text);
  assert.equal(read(folder, "seed-1234.json"), STALE);
}

export function refusesAStrangeName(scratch) {
  const { root, folder } = createWorld(scratch, "strange", {
    "seed-1234.json": STALE,
    "notes.txt": "x",
    "seed-7.json.bak": "y",
  });
  refused(record(root), folder, [/notes\.txt/, /seed-7\.json\.bak/]);
  assert.equal(readdirSync(folder).length, 3);
}

export function refusesALeadingZero(scratch) {
  const { root, folder } = createWorld(scratch, "zero", {
    "seed-1234.json": STALE,
    "seed-007.json": STALE,
  });
  refused(record(root), folder, [/seed-007\.json/]);
  assert.equal(read(folder, "seed-007.json"), STALE);
  assert.equal(readdirSync(folder).length, 2);
}

export function refusesAMalformedOption(scratch) {
  const { root, folder } = createWorld(scratch, "option", {
    "seed-1234.json": STALE,
  });
  const cases = [
    [["--root", root], /unknown argument --root/],
    [[`--root=${root}`, `--root=${root}`], /--root is given twice/],
    [[`--root=${root}`, "--project"], /unknown argument --project/],
    [[`--root=${root}`, "--proyect=x"], /unknown argument --proyect=x/],
    [[`--root=${root}`, "--project="], /--project= has no value/],
    [[`--root=${root}`, "stray"], /unknown argument stray/],
  ];
  for (const [args, expected] of cases) {
    refused(recordWith(args), folder, [expected]);
  }
}
