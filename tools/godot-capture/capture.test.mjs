// Runs capture.mjs on a tiny stand-in project, with stand-ins for dotnet and
// Godot, and checks its options, its shots and exit codes, its stop on Ctrl+C
// during the build, the import and the render, and that no run, however it
// ends, leaves its copy in the temp folder.
// Usage: node tools/godot-capture/capture.test.mjs
import { runCases } from "../godot-smoke/testing/runner.mjs";
import { CASES } from "./testing/cases.mjs";

await runCases(CASES, "capture fixture passed");
