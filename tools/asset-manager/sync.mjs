// Copies addons/asset_manager from one commit of our fork of the Asset Manager
// into this repository, stages the copy, and records the commit and a hash of
// every file in pin.json beside this script. Every change to the addon, ours
// included, is made in the fork, and an upstream release is merged into the
// fork, where git keeps our edits or shows the conflict. A sync refuses while
// the addon here differs from pin.json.
//
// Usage: node tools/asset-manager/sync.mjs [--source=<fork clone>]
//   [--commit=<ref>] [--allow-unmerged]
//   --source          a local clone of the fork (default: ../asset-manager
//                     beside this repository)
//   --commit          the commit to copy (default: origin/main of that clone,
//                     so fetch it first)
//   --allow-unmerged  accept a commit that origin/main does not contain, to
//                     try a fork pull request here
//
// The files come from git objects at the commit, never from the clone's
// working tree, so whatever branch or local edit the clone is on cannot leak
// in. Only files the old pin or git lists under the addon are ever deleted.
import { removeStale, writeAddon } from "./sync/addon.mjs";
import { parseArgs } from "./sync/args.mjs";
import { forkRepository, resolveCommit } from "./sync/fork.mjs";
import { refuseLocalEdits } from "./sync/local-edits.mjs";
import { ADDON } from "./sync/paths.mjs";
import { readPin, writePin } from "./sync/pin.mjs";
import { stage } from "./sync/stage.mjs";
import { readAddon } from "./sync/tree.mjs";

function main() {
  const options = parseArgs(process.argv.slice(2));
  const commit = resolveCommit(options);
  const repository = forkRepository(options.source);

  const oldPin = readPin();
  refuseLocalEdits(oldPin);

  const entries = readAddon(options.source, commit);
  const files = writeAddon(entries);
  const removed = removeStale(files, oldPin);
  writePin({ repository, commit, path: ADDON, files });
  stage(files, removed);

  console.log(`Synced ${ADDON} from ${repository} at ${commit}: `
    + `${entries.length} files, ${removed.length} removed.`);
  console.log(
    `Staged. Review it with: git diff --cached --stat -- ${ADDON}`,
  );
}

main();
