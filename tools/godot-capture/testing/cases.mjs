// What capture.test.mjs checks, one case per name, each in a fresh world.
import assert from "node:assert/strict";
import { resolve } from "node:path";
import { interrupted } from "../../godot-smoke/testing/interrupt.mjs";
import { readOptions } from "../options.mjs";
import { captureCall, framesOf, FRAMES, runCapture } from "./call.mjs";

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

function godotFromEnvironment_SavesEveryShot(world) {
  const run = runCapture(world, { GODOT: "godot" }, []);
  assert.equal(run.status, 0, run.stderr);
  assert.match(run.stdout, SAVED_ALL);
}

function missingGodot_FailsAndNamesTheOption(world) {
  const run = runCapture(world, { GODOT: "" }, []);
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

function optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder() {
  const cwd = resolve("work");
  const argv = ["--godot=g", "--shots=s.json", "--out=o", "--project=p"];
  assert.deepEqual(readOptions(argv, cwd), {
    godot: "g",
    shots: resolve(cwd, "s.json"),
    out: resolve(cwd, "o"),
    project: resolve(cwd, "p"),
  });
}

function missingShots_NamesTheOption() {
  const argv = ["--godot=g", "--out=o"];
  assert.throws(() => readOptions(argv, resolve("work")), /Pass --shots=/);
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
  godotFromEnvironment_SavesEveryShot,
  missingGodot_FailsAndNamesTheOption,
  renderSavesNoShot_ExitsOne,
  godotReportsAnError_FailsEvenWhenEveryShotSaved,
  failingBuild_ExitsOneAndNamesTheCommand,
  optionsOfTheCommandLine_ResolveAgainstTheWorkingFolder,
  missingShots_NamesTheOption,
  ctrlCDuringBuild_Stops: ctrlCDuring("build"),
  ctrlCDuringImport_Stops: ctrlCDuring("import"),
  ctrlCDuringRender_Stops: ctrlCDuring("scene"),
};
