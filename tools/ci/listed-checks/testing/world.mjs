// A throwaway project with a small workflow and its section 8, edits to its
// files, and a runner that points tools/ci/listed-checks.mjs at it.
import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdirSync, mkdtempSync, readFileSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const TOOL = fileURLToPath(new URL("../../listed-checks.mjs", import.meta.url));

export const WORKFLOW = ".github/workflows/ci.yml";
export const DOC = "docs/CODING_STANDARD.md";

const BUILD_JOB = [
  "  build:",
  "    runs-on: windows-latest",
  "    steps:",
  "      - name: Check out repository",
  "        uses: actions/checkout@abc # v1",
  "      - name: Restore dependencies",
  "        run: dotnet restore A.sln",
  "      # Builds what was restored above.",
  "      - name: Build",
  "        run: dotnet build A.sln --no-restore -c Release",
  "      - name: Check formatting",
  "        shell: bash",
  "        run: >-",
  '          node tools/ci/retry-known-flake.mjs --match="a b" --attempts=3 --',
  "          dotnet format A.sln --no-restore",
];

export const GATE_STEP = [
  "      - name: Gate",
  "        run: >-",
  "          node tools/gate.mjs",
  "          --base=${{ github.event.pull_request.base.sha }} --report=r.md",
];

const AUDIT_JOB = [
  "  audit:",
  "    runs-on: windows-latest",
  "    steps:",
  "      - name: Download Godot .NET",
  "        run: |",
  "          curl -fsSL x",
  "      - name: Audit",
  "        run: |",
  "          $output = dotnet list A.sln package --vulnerable 2>&1" +
    " | Out-String",
  '          throw "dotnet list package failed"',
  ...GATE_STEP,
];

const STANDARD = [
  "# Standard",
  "## 8. Local checks",
  "Build (job `build`):",
  "```powershell",
  "# A comment.",
  "dotnet build A.sln -c Release",
  "dotnet format A.sln",
  "```",
  "Audit (job `audit`):",
  "```powershell",
  "dotnet list A.sln package --vulnerable",
  "node tools/gate.mjs --base=origin/main",
  "```",
  "## 9. Review checklist",
];

const FILES = {
  [WORKFLOW]: ["name: CI", "", "jobs:", ...BUILD_JOB, "", ...AUDIT_JOB],
  [DOC]: STANDARD,
};

export function createWorld(scratch) {
  const world = mkdtempSync(join(scratch, "world-"));
  for (const [name, lines] of Object.entries(FILES)) {
    const path = join(world, name);
    mkdirSync(dirname(path), { recursive: true });
    writeFileSync(path, [...lines, ""].join("\n"));
  }
  return world;
}

export function edit(world, { file, find, replace }) {
  const path = join(world, file);
  const text = readFileSync(path, "utf8");
  assert.ok(text.includes(find), `${path} does not hold ${find}`);
  writeFileSync(path, text.replace(find, () => replace));
}

export function runTool(world, flags) {
  const args = [TOOL, `--root=${world}`, ...flags];
  const options = { encoding: "utf8", windowsHide: true };
  const run = spawnSync(process.execPath, args, options);
  return { status: run.status, output: run.stdout + run.stderr };
}
