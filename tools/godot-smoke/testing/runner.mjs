// Runs a fixture's cases, each in a fresh world, and fails a case that leaves a
// project copy in the temp folder, however its tool ended.
import assert from "node:assert/strict";
import { copiesLeft, makeWorld, removeWorld } from "./world.mjs";

async function runCase(name, check) {
  const world = makeWorld();
  try {
    await check(world);
    assert.deepEqual(copiesLeft(world), [], `${name} left a copy`);
    console.log(`ok ${name}`);
  } finally {
    await removeWorld(world);
  }
}

export async function runCases(cases, done) {
  for (const [name, check] of Object.entries(cases)) {
    await runCase(name, check);
  }
  console.log(done);
}
