import { spawnSync } from "node:child_process";
import { mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { basename, join } from "node:path";

const OFFSETS = [-2, -1, 0, 1];

const probeName = (size) => `probe-${size}.mjs`;

function scanFolder(scan, dir) {
  const flags = ["--format=json", "--no-config", "--rules=file-length"];
  const args = [scan, ".", `--root=${dir}`, ...flags];
  const options = { cwd: dir, encoding: "utf8", windowsHide: true };
  const run = spawnSync(process.execPath, args, options);
  if (run.status !== 0) {
    throw new Error(
      `file probe: ${scan} exited ${run.status}: ${run.stderr}`,
    );
  }
  return JSON.parse(run.stdout);
}

function scanProbes(scan, sizes) {
  const dir = mkdtempSync(join(tmpdir(), "gate-limits-"));
  try {
    for (const size of sizes) {
      writeFileSync(join(dir, probeName(size)), "x\n".repeat(size));
    }
    return scanFolder(scan, dir);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
}

function flaggedNames(violations, level) {
  const counted = violations.filter(
    (violation) => level !== "high" || violation.severity === "high",
  );
  return new Set(counted.map((violation) => basename(violation.file)));
}

function isBracketed(passing, failing) {
  if (passing.length === 0 || failing.length === 0) return false;
  return Math.max(...passing) < Math.min(...failing);
}

// The scanner counts lines its own way, so the largest file that passes,
// in `wc -l` terms, is measured by scanning files around the nominal bound.
export function largestPassingFile({ scan, nominal, level }) {
  const sizes = OFFSETS.map((offset) => nominal + offset);
  const report = scanProbes(scan, sizes);
  const flagged = flaggedNames(report.violations, level);
  const failing = sizes.filter((size) => flagged.has(probeName(size)));
  const passing = sizes.filter((size) => !failing.includes(size));
  const seen = report.fileCount === sizes.length;
  if (!seen || !isBracketed(passing, failing)) {
    throw new Error(`file probe missed the limit of ${nominal}`);
  }
  return Math.max(...passing);
}
