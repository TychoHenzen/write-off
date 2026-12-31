// A busy fake tool has a child that holds its pipes and project directory.
// The deadline must end both, return the actual diagnostic, and clean up.
import assert from "node:assert/strict";
import { readOptions } from "../options.mjs";
import { runCapture } from "./call.mjs";

function timeoutOption_IsBounded() {
  const base = ["--godot=g", "--shots=s.json", "--out=o"];
  const options = readOptions([...base, "--timeout-seconds=120"]);
  assert.equal(options.timeoutMs, 120000);
  for (const bad of ["", "0", "-1", "1.5", "NaN", "3601"]) {
    const invalid = [...base, `--timeout-seconds=${bad}`];
    assert.throws(() => readOptions(invalid), /whole number/);
  }
}

function deadlineDuring(phase, command) {
  return (world) => {
    const started = Date.now();
    const fake = { FAKE_HANG: phase, FAKE_ERROR: phase };
    const flags = ["--godot=godot", "--timeout-seconds=1"];
    const run = runCapture(world, fake, { flags });
    assert.equal(run.status, 1, `${run.stdout}${run.stderr}`);
    assert.match(run.stderr, command);
    assert.match(run.stderr, /timed out after 1s/);
    assert.match(run.stderr, /ERROR: fake scene error/);
    assert.doesNotMatch(run.stdout, /Saved /);
    const elapsed = Date.now() - started;
    assert.ok(elapsed < 15000, "deadline left the fake tree running");
  };
}

export const TIMEOUT_CASES = {
  timeoutOption_IsBounded,
  deadlineDuringBuild_Stops: deadlineDuring("build", /dotnet build/),
  deadlineDuringImport_Stops: deadlineDuring("import", /godot .*--import/),
  deadlineDuringRender_Stops: deadlineDuring("scene", /godot .*capture\.tscn/),
};
