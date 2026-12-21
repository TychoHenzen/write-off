// What smoke.test.mjs checks, one case per name, each in a fresh world.
import assert from "node:assert/strict";
import { existsSync, rmSync } from "node:fs";
import { join } from "node:path";
import { FRAME_CASES } from "./frames.mjs";
import { interrupted } from "./interrupt.mjs";
import { runSmoke, smokeCall, UID } from "./world.mjs";

const PASSED = /Smoke run passed\./;

function unchangedProject_Passes(world) {
  const run = runSmoke(world);
  assert.equal(run.status, 0, run.stderr);
  assert.match(run.stdout, PASSED);
}

function silentCheck_Fails(world) {
  const run = runSmoke(world, { FAKE_FAIL: "scene" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stderr, /FakeSmoke never printed SMOKE OK/);
}

function silentCheck_ReportsTheEndOfItsOutput(world) {
  const run = runSmoke(world, { FAKE_FAIL: "scene" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stderr, /fake godot line 30\b/);
  assert.match(run.stderr, /fake godot line 11\b/);
  assert.doesNotMatch(run.stderr, /fake godot line 10\b/);
  assert.match(run.stdout, /Smoke run failed: 1 error lines\./);
}

function sceneErrorLine_FailsEvenAfterSmokeOk(world) {
  const run = runSmoke(world, { FAKE_ERROR: "scene" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stderr, /ERROR: fake scene error/);
  assert.doesNotMatch(run.stderr, /never printed SMOKE OK/);
  assert.doesNotMatch(run.stdout, PASSED);
}

function failingBuild_Fails(world) {
  const run = runSmoke(world, { FAKE_FAIL: "build" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stderr, /exited with 1/);
}

function copyStillHeld_PassesAndIsRemovedOnceFree(world) {
  const run = runSmoke(world, { FAKE_LINGER: "scene" });
  assert.equal(run.status, 0, run.stderr);
}

function copyFailsPartway_FailsWithItsError(world) {
  const run = runSmoke(world, { FAKE_COPY_ERROR: "forced copy error" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stderr, /forced copy error/);
}

function missingUid_FailsAndNamesIt(world) {
  rmSync(join(world.project, UID));
  const run = runSmoke(world);
  assert.equal(run.status, 1, run.stdout);
  assert.ok(run.stderr.includes(UID), run.stderr);
  assert.doesNotMatch(run.stdout, PASSED);
}

function missingUidWithCopySidecars_CopiesItAndPasses(world) {
  rmSync(join(world.project, UID));
  const run = runSmoke(world, {}, ["--copy-sidecars"]);
  assert.equal(run.status, 0, run.stderr);
  assert.ok(existsSync(join(world.project, UID)), run.stdout);
}

// The busy stand-in would take 60 seconds, so an early end shows that the run
// ended it.
function ctrlCDuring(phase) {
  return async (world) => {
    const started = Date.now();
    const run = await interrupted(smokeCall(world, { FAKE_HANG: phase }));
    assert.equal(run.status, 1, `${run.stdout}${run.stderr}`);
    assert.match(run.stderr, /stopped by Ctrl\+C/);
    assert.doesNotMatch(run.stdout, PASSED);
    assert.ok(Date.now() - started < 30000, "the busy tool kept running");
  };
}

export const CASES = {
  unchangedProject_Passes,
  silentCheck_Fails,
  silentCheck_ReportsTheEndOfItsOutput,
  ...FRAME_CASES,
  sceneErrorLine_FailsEvenAfterSmokeOk,
  failingBuild_Fails,
  copyStillHeld_PassesAndIsRemovedOnceFree,
  copyFailsPartway_FailsWithItsError,
  missingUid_FailsAndNamesIt,
  missingUidWithCopySidecars_CopiesItAndPasses,
  ctrlCDuringBuild_Stops: ctrlCDuring("build"),
  ctrlCDuringImport_Stops: ctrlCDuring("import"),
  ctrlCDuringScene_Stops: ctrlCDuring("scene"),
};
