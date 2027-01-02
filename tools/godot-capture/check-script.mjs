import { runUntil } from "../godot-smoke/command.mjs";

export function checkCaptureScript(godot, place) {
  return runUntil(godot, [
    "--headless",
    "--path",
    ".",
    "--check-only",
    "--script",
    "res://_capture/capture.gd",
  ], place);
}
