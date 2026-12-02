import assert from "node:assert/strict";
import { existsSync, readFileSync, rmSync } from "node:fs";
import { join } from "node:path";
import { ADDON, forkCommit, git, write } from "./repo.mjs";
import { runSync } from "./world.mjs";

// 1. A first sync copies the fork's addon, writes the pin and stages both.
export function firstSyncCopiesAndStages(world) {
  const { fork, project } = world;
  write(fork, `${ADDON}/plugin.gd`, "extends EditorPlugin\n");
  write(fork, `${ADDON}/old.gd`, "extends Node\n");
  const first = forkCommit(fork, "first");
  const run = runSync(world);
  assert.equal(run.status, 0, run.output);
  const pinFile = join(project, "tools/asset-manager/pin.json");
  const pin = JSON.parse(readFileSync(pinFile, "utf8"));
  assert.equal(pin.commit, first);
  assert.deepEqual(Object.keys(pin.files), ["old.gd", "plugin.gd"]);
  git(project, "commit", "-q", "-m", "sync first");
}

// 2. A file committed here that the pin lacks stops the sync, and stays
// tracked and on disk.
export function committedAdditionStopsSync(world) {
  const { project } = world;
  write(project, `${ADDON}/custom.gd`, "extends Node\n");
  git(project, "add", "-A");
  git(project, "commit", "-q", "-m", "local addition");
  const run = runSync(world);
  assert.notEqual(run.status, 0,
    "a sync over a committed local addition must fail");
  assert.match(run.output, /addons\/asset_manager\/custom\.gd/);
  assert.ok(existsSync(join(project, `${ADDON}/custom.gd`)));
  assert.equal(git(project, "status", "--porcelain"), "");
  git(project, "rm", "-q", `${ADDON}/custom.gd`);
  git(project, "commit", "-q", "-m", "drop local addition");
}

// 3. A committed edit to a pinned file stops the sync too.
export function committedEditStopsSync(world) {
  const { project } = world;
  write(project, `${ADDON}/plugin.gd`, "extends EditorPlugin\n# local\n");
  git(project, "commit", "-q", "-am", "local edit");
  const run = runSync(world);
  assert.notEqual(run.status, 0,
    "a sync over a committed local edit must fail");
  assert.match(run.output, /addons\/asset_manager\/plugin\.gd/);
  git(project, "revert", "--no-edit", "HEAD");
}

// 4. A file the new fork commit drops is removed here and staged as removed.
export function droppedFileIsRemovedAndStaged(world) {
  const { fork, project } = world;
  rmSync(join(fork, `${ADDON}/old.gd`));
  write(fork, `${ADDON}/new.gd`, "extends Node\n");
  forkCommit(fork, "second");
  const run = runSync(world);
  assert.equal(run.status, 0, run.output);
  assert.ok(!existsSync(join(project, `${ADDON}/old.gd`)));
  const staged = git(project, "diff", "--cached", "--no-renames",
    "--name-status").split("\n").sort();
  assert.deepEqual(staged, [`A\t${ADDON}/new.gd`, `D\t${ADDON}/old.gd`,
    "M\ttools/asset-manager/pin.json"]);
}
