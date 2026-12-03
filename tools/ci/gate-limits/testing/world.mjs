// A throwaway project beside the fake scanner, edits to its files, and a
// runner that points tools/ci/gate-limits.mjs at both.
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdtempSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { writeFakeScanner, writeTree } from "./fake-scanner.mjs";

const TOOL = fileURLToPath(new URL("../../gate-limits.mjs", import.meta.url));

export const DOC = "docs/CODING_STANDARD.md";
export const CSPROJ = "UnitTests/WriteOff.UnitTests.csproj";
export const BEGIN = "<!-- gate-limits:begin -->";
export const END = "<!-- gate-limits:end -->";

// The second step is there so that the script can be seen to stop reading
// at the end of the gate step.
const WORKFLOW = [
  '      - run: >-',
  '          node .dod-guard/packages/quality-guard/skills/' +
    'quality-refactor/scripts/quality-pr-gate.mjs',
  '          --base=${{ github.event.pull_request.base.sha }}',
  '',
  '      - run: >-',
  '          node other.mjs',
  '          --body=other.md',
  '',
];

const TEST_PROJECT = [
  "<Project>",
  "  <PropertyGroup>",
  "    <Threshold>95,90</Threshold>",
  "    <ThresholdType>line,branch</ThresholdType>",
  "  </PropertyGroup>",
  "</Project>",
  "",
];

const STANDARD = ["intro", BEGIN, END, "outro", ""];

export function createWorld(scratch) {
  const folder = mkdtempSync(join(scratch, "world-"));
  const scanner = join(folder, "scanner");
  const project = join(folder, "project");
  writeFakeScanner(scanner);
  writeTree(project, {
    ".github/workflows/ci.yml": WORKFLOW,
    [CSPROJ]: TEST_PROJECT,
    [DOC]: STANDARD,
  });
  return { project, scanner, doc: join(project, DOC) };
}

export const read = (path) => readFileSync(path, "utf8");

export function edit(path, find, replacement) {
  const text = read(path);
  assert.ok(text.includes(find), `${path} does not hold ${find}`);
  writeFileSync(path, text.replace(find, replacement));
}

export const editing = (name, find, replacement) => (world) =>
  edit(join(world.project, name), find, replacement);

export function runTool(world, flags) {
  const places = [`--scanner=${world.scanner}`, `--root=${world.project}`];
  const args = [TOOL, ...places, ...flags];
  const options = { encoding: "utf8", windowsHide: true };
  const run = spawnSync(process.execPath, args, options);
  return { status: run.status, output: run.stdout + run.stderr };
}
