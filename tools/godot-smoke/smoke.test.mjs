// Runs smoke.mjs on a tiny stand-in project, with stand-ins for dotnet and
// Godot, and checks its sidecar check, its stop on Ctrl+C and that no run,
// however it ends, leaves its copy in the temp folder.
// Usage: node tools/godot-smoke/smoke.test.mjs
import { CASES } from "./testing/cases.mjs";
import { runCases } from "./testing/runner.mjs";

await runCases(CASES, "smoke fixture passed");
