// The smoke cases about how many physics frames a scene runs for.
import assert from "node:assert/strict";
import { writeFileSync } from "node:fs";
import { join } from "node:path";
import { runSmoke } from "./world.mjs";

function sceneNamingItsFrames_RunsForThatMany(world) {
  const scene = join(world.project, "Game", "Smoke", "FakeSmoke.tscn");
  const lines = ['[node name="FakeSmoke"]', "metadata/smoke_frames = 900", ""];
  writeFileSync(scene, lines.join("\r\n"));
  const run = runSmoke(world, { FAKE_NEEDS_FRAMES: "900" });
  assert.equal(run.status, 0, run.stderr);
}

function sceneNamingNoFrames_RunsForTheUsualNumber(world) {
  const run = runSmoke(world, { FAKE_NEEDS_FRAMES: "900" });
  assert.equal(run.status, 1, run.stdout);
  assert.match(run.stderr, /FakeSmoke never printed SMOKE OK/);
}

export const FRAME_CASES = {
  sceneNamingItsFrames_RunsForThatMany,
  sceneNamingNoFrames_RunsForTheUsualNumber,
};
