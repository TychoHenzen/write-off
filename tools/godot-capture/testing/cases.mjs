// What capture.test.mjs checks, one case per name, each in a fresh world.
import assert from "node:assert/strict";
import { interrupted } from "../../godot-smoke/testing/interrupt.mjs";
import { captureCall, framesOf, FRAMES, runCapture } from "./call.mjs";
import { SHOT_OPTION_CASES } from "./shot-options.mjs";
import { TIMEOUT_CASES } from "./timeouts.mjs";

const SAVED_ALL = /Saved 2 of 2 shots in /;

function unchangedRun_SavesEveryShotAndExitsZero(world) {
  const run = runCapture(world);
  assert.equal(run.status, 0, run.stderr);
  assert.match(run.stdout, SAVED_ALL);
  assert.deepEqual(framesOf(world), FRAMES);
}

function missedShot_IsPrintedAndStillExitsZero(world) {
  const miss = "CAPTURE miss overview: should show pump but reaches nothing";
  const run = runCapture(world, { FAKE_MISS: miss });
  assert.equal(run.status, 0, run.stderr);
  assert.ok(run.stdout.includes(miss), run.stdout);
  assert.match(run.stdout, SAVED_ALL);
  assert.deepEqual(framesOf(world), FRAMES);
}

function profilingDiagnostics_AreForwarded(world) {
  const lines = [
    "CAPTURE profile dock: frames=20 gpu-p95-ms=2",
    "CAPTURE input launch: 7 ms",
  ];
  const telemetry = [...lines, "unrelated line"].join("\n");
  const run = runCapture(world, { FAKE_TELEMETRY: telemetry });
  assert.equal(run.status, 0, run.stderr);
  for (const line of lines) assert.ok(run.stdout.includes(line), run.stdout);
  assert.doesNotMatch(run.stdout, /unrelated line/);
}

function godotFromEnvironment_SavesEveryShot(world) {
  const run = runCapture(world, { GODOT: "godot" }, { flags: [] });
  assert.equal(run.status, 0, run.stderr);
  assert.match(run.stdout, SAVED_ALL);
}

function missingGodot_FailsAndNamesTheOption(world) {
  const run = runCapture(world, { GODOT: "" }, { flags: [] });
  assert.equal(run.status, 1, run.stdout);
  assert.match(run.stderr, /Pass --godot=<value>/);
}

function renderSavesNoShot_ExitsOne(world) {
  const run = runCapture(world, { FAKE_FAIL: "scene" });
  assert.equal(run.status, 1, run.stderr);
  assert.match(run.stdout, /Saved 0 of 2 shots in /);
}

function godotReportsAnError_FailsEvenWhenEveryShotSaved(world) {
  const run = runCapture(world, { FAKE_ERROR: "scene" });
  assert.equal(run.status, 1, run.stdout);
  assert.match(run.stderr, /ERROR: fake scene error/);
  assert.match(run.stdout, SAVED_ALL);
}

function failingBuild_ExitsOneAndNamesTheCommand(world) {
  const run = runCapture(world, { FAKE_FAIL: "build" });
  assert.equal(run.status, 1, run.stdout);
  assert.match(run.stderr, /dotnet build .* exited with 1/);
}

// A run that did not end the busy stand-in would wait for it to end by itself,
// and the folder it works in could not be removed on Windows meanwhile.
function ctrlCDuring(phase) {
  return async (world) => {
    const run = await interrupted(captureCall(world, { FAKE_HANG: phase }));
    assert.equal(run.status, 1, `${run.stdout}${run.stderr}`);
    assert.match(run.stderr, /Capture run stopped by Ctrl\+C/);
    assert.doesNotMatch(run.stdout, /Saved /);
  };
}

export const CASES = {
  unchangedRun_SavesEveryShotAndExitsZero,
  missedShot_IsPrintedAndStillExitsZero,
  profilingDiagnostics_AreForwarded,
  godotFromEnvironment_SavesEveryShot,
  missingGodot_FailsAndNamesTheOption,
  renderSavesNoShot_ExitsOne,
  godotReportsAnError_FailsEvenWhenEveryShotSaved,
  failingBuild_ExitsOneAndNamesTheCommand,
  ...SHOT_OPTION_CASES,
  ...TIMEOUT_CASES,
  ctrlCDuringBuild_Stops: ctrlCDuring("build"),
  ctrlCDuringImport_Stops: ctrlCDuring("import"),
  ctrlCDuringRender_Stops: ctrlCDuring("scene"),
};
