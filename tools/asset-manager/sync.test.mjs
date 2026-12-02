// Runs sync.mjs against a throwaway fork and a throwaway copy of this
// repository, so it needs no network and no clone of the real fork.
// Usage: node tools/asset-manager/sync.test.mjs
import { mkdtempSync, realpathSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, sep } from "node:path";
import {
  committedAdditionStopsSync,
  committedEditStopsSync,
  droppedFileIsRemovedAndStaged,
  firstSyncCopiesAndStages,
} from "./testing/cases.mjs";
import { createWorld } from "./testing/world.mjs";

const scratch = realpathSync(
  mkdtempSync(join(tmpdir(), "asset-manager-sync-test-")));
const cases = [
  firstSyncCopiesAndStages,
  committedAdditionStopsSync,
  committedEditStopsSync,
  droppedFileIsRemovedAndStaged,
];
try {
  const world = createWorld(scratch);
  for (const runCase of cases) {
    runCase(world);
  }
} finally {
  // ASSUMPTION: only the folder mkdtemp made for this run is removed; the
  // check guards against a changed tmpdir.
  if (scratch.startsWith(realpathSync(tmpdir()) + sep)
    && scratch.includes("asset-manager-sync-test-")) {
    rmSync(scratch, { recursive: true, force: true });
  }
}

console.log(`sync.mjs fixture: ${cases.length} cases passed`);
