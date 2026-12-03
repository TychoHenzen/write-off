// The throwaway copy of the project that the smoke run works in, and the
// .uid and .import sidecars its import creates for new sources.
import {
  copyFileSync,
  cpSync,
  existsSync,
  mkdtempSync,
  readdirSync,
} from "node:fs";
import { tmpdir } from "node:os";
import { basename, join, relative } from "node:path";

const SKIPPED = new Set([
  ".git",
  ".godot",
  ".assetmanager",
  ".dod-guard",
  "bin",
  "obj",
  "TestResults",
]);
const SIDECAR = /\.(uid|import)$/;

export function copyProject(project) {
  const copy = mkdtempSync(join(tmpdir(), "write-off-smoke-"));
  const filter = (path) => !SKIPPED.has(basename(path));
  cpSync(project, copy, { recursive: true, filter });
  return copy;
}

function newSidecars(copy, project, dir = copy) {
  return readdirSync(dir, { withFileTypes: true }).flatMap((entry) => {
    const path = join(dir, entry.name);
    if (entry.isDirectory()) {
      return SKIPPED.has(entry.name) ? [] : newSidecars(copy, project, path);
    }
    const file = relative(copy, path);
    const missing = !existsSync(join(project, file));
    return SIDECAR.test(entry.name) && missing ? [file] : [];
  });
}

// Lists the sidecars the project lacks, and copies them in when asked to.
export function reportSidecars(copy, options) {
  const verb = options.copySidecars ? "copied" : "not in the project";
  for (const file of newSidecars(copy, options.project)) {
    if (options.copySidecars) {
      copyFileSync(join(copy, file), join(options.project, file));
    }
    console.log(`${verb}: ${file}`);
  }
}
