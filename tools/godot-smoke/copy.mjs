// The throwaway copy of the project that the smoke run works in, and the
// .uid and .import sidecars its import creates for new sources.
import {
  copyFileSync,
  cpSync,
  existsSync,
  mkdtempSync,
  readdirSync,
  rmSync,
} from "node:fs";
import { rm } from "node:fs/promises";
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

// Retries, because Windows can hold the folder for a moment after a process
// that worked in it was ended. rmSync does not wait for that.
export function removeCopy(copy) {
  const retries = { maxRetries: 10, retryDelay: 200 };
  return rm(copy, { recursive: true, force: true, ...retries });
}

export function copyProject(project) {
  const copy = mkdtempSync(join(tmpdir(), "write-off-smoke-"));
  const filter = (path) => !SKIPPED.has(basename(path));
  try {
    cpSync(project, copy, { recursive: true, filter });
  } catch (error) {
    rmSync(copy, { recursive: true, force: true });
    throw error;
  }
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

// Copies the sidecars the project lacks into it when asked to. Otherwise each
// one is an error line, because a commit without it breaks references.
export function checkSidecars(copy, options) {
  const missing = newSidecars(copy, options.project);
  if (!options.copySidecars) {
    const hint = "run with --copy-sidecars and commit it";
    return missing.map((file) => `ERROR: no ${file} in the project, ${hint}`);
  }
  for (const file of missing) {
    copyFileSync(join(copy, file), join(options.project, file));
    console.log(`copied: ${file}`);
  }
  return [];
}
