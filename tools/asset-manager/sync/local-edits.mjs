import { existsSync, readFileSync } from "node:fs";
import { fail } from "./fail.mjs";
import { gitText } from "./git.mjs";
import { contentHash } from "./hash.mjs";
import { ADDON, addonFile, repoRoot } from "./paths.mjs";
import { trackedAddonFiles } from "./pin.mjs";

/**
 * Refuses while the addon differs from the pin it was synced to: that
 * difference is an edit that belongs in the fork.
 */
export function refuseLocalEdits(oldPin) {
  refuseUncommitted();
  if (oldPin) refuseDrift(oldPin);
}

function refuseUncommitted() {
  const status = gitText(repoRoot, ["status", "--porcelain", "--", ADDON]);
  if (status) {
    fail(`${ADDON} has uncommitted changes. Make them in the fork, `
      + `then sync:\n${status}`);
  }
}

function driftedFiles(oldPin) {
  return Object.entries(oldPin.files).filter(([path, hash]) => {
    const file = addonFile(path);
    return !existsSync(file) || contentHash(readFileSync(file)) !== hash;
  }).map(([path]) => path);
}

/**
 * A committed file the pin lacks counts too, because the removal pass
 * deletes every tracked file the new commit lacks.
 */
function refuseDrift(oldPin) {
  const unpinned = trackedAddonFiles()
    .filter((path) => !(path in oldPin.files));
  const local = [...driftedFiles(oldPin), ...unpinned].sort();
  if (local.length > 0) {
    fail(`these files differ from the pinned commit ${oldPin.commit} `
      + "or are not in it. Move them to the fork first:\n"
      + local.map((path) => `  ${ADDON}/${path}`).join("\n"));
  }
}
