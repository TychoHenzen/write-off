import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { runCapture } from "./call.mjs";

function profileAndInputTimings_ArePrinted(world) {
  const profile = "CAPTURE profile flight: frame-p95-ms=18.2";
  const input = "CAPTURE input launch_shuttle: 120 ms";
  const run = runCapture(world, { FAKE_PROFILE: `${profile}\n${input}` });
  assert.equal(run.status, 0, run.stderr);
  assert.ok(run.stdout.includes(profile), run.stdout);
  assert.ok(run.stdout.includes(input), run.stdout);
}

function profilingDiagnostics_AreForwarded(world) {
  const lines = [
    "CAPTURE profile dock: frames=20 gpu-p95-ms=2",
    "CAPTURE input launch: 7 ms",
    "CAPTURE workload: seed=1",
    "CAPTURE route dock: pad-distance=0",
  ];
  const telemetry = [...lines, "unrelated line"].join("\n");
  const run = runCapture(world, { FAKE_TELEMETRY: telemetry });
  assert.equal(run.status, 0, run.stderr);
  for (const line of lines) assert.ok(run.stdout.includes(line), run.stdout);
  assert.doesNotMatch(run.stdout, /unrelated line/);
}

function realtimePacing_DoesNotSetAFixedFrameRate(world) {
  const run = runCapture(world, {}, {
    flags: ["--godot=godot", "--realtime", "--resolution=1920x1080"],
  });
  assert.equal(run.status, 0, run.stderr);
  assert.ok(run.stdout.includes("CAPTURE profile fixed-fps=false"), run.stdout);
  assert.match(run.stdout, /CAPTURE profile resolution=1920x1080/);
}

function defaultPacing_UsesFixedFrameRateAnd720p(world) {
  const run = runCapture(world);
  assert.equal(run.status, 0, run.stderr);
  assert.ok(run.stdout.includes("CAPTURE profile fixed-fps=true"), run.stdout);
  assert.match(run.stdout, /CAPTURE profile resolution=1280x720/);
}

function toolAndStateCapture_UseStableExportAndPrimitiveBridge() {
  const script = readFileSync("tools/godot-capture/capture.gd", "utf8");
  const hud = readFileSync("Game/Hud/Hud.tscn", "utf8");
  const stores = readFileSync("Game/Bay/StationStores.cs", "utf8");
  assert.match(hud, /Tool = NodePath\("Tool"\)/);
  assert.match(script, /hud\.Tool\.text/);
  assert.match(stores, /public double CaptureHealth\(\)/);
  assert.match(stores, /public double CaptureMedicalTreatments\(\)/);
  assert.match(script, /stores\.CaptureHealth\(\)/);
  assert.match(script, /stores\.CaptureMedicalTreatments\(\)/);
  assert.doesNotMatch(script, /Stores\.Today\.Stored|Hud\/ToolSlot/);
}

export const PROFILE_CASES = {
  profileAndInputTimings_ArePrinted,
  profilingDiagnostics_AreForwarded,
  realtimePacing_DoesNotSetAFixedFrameRate,
  defaultPacing_UsesFixedFrameRateAnd720p,
  toolAndStateCapture_UseStableExportAndPrimitiveBridge,
};
