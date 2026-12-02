import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { mkdirSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";

export const ADDON = "addons/asset_manager";

export function git(cwd, ...args) {
  const run = spawnSync("git", ["-C", cwd, "-c", "user.name=sync-test",
    "-c", "user.email=sync-test@example.invalid",
    "-c", "core.autocrlf=false", ...args],
  { encoding: "utf8", windowsHide: true });
  assert.equal(run.status, 0, `git ${args.join(" ")} failed: ${run.stderr}`);
  return run.stdout.trim();
}

export function write(root, path, text) {
  mkdirSync(dirname(join(root, path)), { recursive: true });
  writeFileSync(join(root, path), text);
}

/**
 * Commits the fork's files and points its origin/main at the commit, as a
 * fetch of the real fork would.
 */
export function forkCommit(fork, message) {
  git(fork, "add", "-A");
  git(fork, "commit", "-q", "-m", message);
  git(fork, "update-ref", "refs/remotes/origin/main", "HEAD");
  return git(fork, "rev-parse", "HEAD");
}
