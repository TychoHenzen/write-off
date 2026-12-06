// Runs smoke.mjs on a tiny stand-in project, with stand-ins for dotnet and
// Godot, and checks its sidecar check, its stop on Ctrl+C and that no run,
// however it ends, leaves its copy in the temp folder.
// Usage: node tools/godot-smoke/smoke.test.mjs
import assert from "node:assert/strict";
import { CASES } from "./testing/cases.mjs";
import { copiesLeft, makeWorld, removeWorld } from "./testing/world.mjs";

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

for (const [name, check] of Object.entries(CASES)) {
  await runCase(name, check);
}
console.log("smoke fixture passed");
