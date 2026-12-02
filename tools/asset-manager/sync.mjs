// Copies addons/asset_manager from one commit of our fork of the Asset Manager into this repository, stages the copy,
// and records the commit and a hash of every file in pin.json beside this script. Every change to the addon, ours
// included, is made in the fork, and an upstream release is merged into the fork, where git keeps our edits or shows
// the conflict. AssetManagerVendorPinTest fails when the addon here differs from pin.json.
//
// Usage: node tools/asset-manager/sync.mjs [--source=<fork clone>] [--commit=<ref>] [--allow-unmerged]
//   --source          a local clone of the fork (default: ../asset-manager beside this repository)
//   --commit          the commit to copy (default: origin/main of that clone, so fetch it first)
//   --allow-unmerged  accept a commit that origin/main does not contain, to try a fork pull request here
//
// The files come from git objects at the commit, never from the clone's working tree, so whatever branch or local
// edit the clone is on cannot leak in. Only files the old pin or git lists under the addon are ever deleted.
import { existsSync, mkdirSync, readdirSync, rmSync, rmdirSync, writeFileSync } from "node:fs";
import { dirname } from "node:path";
import { parseArgs } from "./sync/args.mjs";
import { fail } from "./sync/fail.mjs";
import { forkRepository, resolveCommit } from "./sync/fork.mjs";
import { git } from "./sync/git.mjs";
import { contentHash } from "./sync/hash.mjs";
import { refuseLocalEdits } from "./sync/local-edits.mjs";
import { ADDON, addonDir, addonFile, repoRoot } from "./sync/paths.mjs";
import { readPin, trackedAddonFiles, writePin } from "./sync/pin.mjs";
import { readAddon } from "./sync/tree.mjs";

function removeEmptyParents(file) {
  for (let dir = dirname(file); dir.startsWith(addonDir) && dir !== addonDir; dir = dirname(dir)) {
    if (!existsSync(dir) || readdirSync(dir).length > 0) return;
    rmdirSync(dir);
  }
}

function main() {
  const options = parseArgs(process.argv.slice(2));
  const commit = resolveCommit(options);
  const repository = forkRepository(options.source);

  const oldPin = readPin();
  refuseLocalEdits(oldPin);

  const entries = readAddon(options.source, commit);
  const files = {};
  entries.forEach((entry) => {
    const target = addonFile(entry.path);
    mkdirSync(dirname(target), { recursive: true });
    writeFileSync(target, entry.bytes);
    files[entry.path] = contentHash(entry.bytes);
  });

  const tracked = trackedAddonFiles();
  const removed = [...new Set([...tracked, ...Object.keys(oldPin?.files ?? {})])].filter((path) => !(path in files));
  for (const path of removed) {
    const file = addonFile(path);
    if (existsSync(file)) rmSync(file);
    removeEmptyParents(file);
  }

  const sorted = Object.fromEntries(Object.keys(files).sort().map((path) => [path, files[path]]));
  const pin = { repository, commit, path: ADDON, files: sorted };
  writePin(pin);

  // The fork commits its .uid sidecars. The copy is added with -f so it is staged even where *.uid is ignored.
  const toPath = (path) => `${ADDON}/${path}`;
  if (removed.length > 0) {
    const rm = git(repoRoot, ["rm", "-q", "--cached", "--ignore-unmatch", "--pathspec-from-file=-",
      "--pathspec-file-nul"], removed.map(toPath).join("\0"));
    if (rm.status !== 0) fail(`git rm failed: ${rm.stderr.toString().trim()}`);
  }
  const added = [...Object.keys(sorted).map(toPath), "tools/asset-manager/pin.json"];
  const add = git(repoRoot, ["add", "-f", "--pathspec-from-file=-", "--pathspec-file-nul"], added.join("\0"));
  if (add.status !== 0) fail(`git add failed: ${add.stderr.toString().trim()}`);

  console.log(`Synced ${ADDON} from ${repository} at ${commit}: ${entries.length} files, ${removed.length} removed.`);
  console.log(`Staged. Review it with: git diff --cached --stat -- ${ADDON}`);
}

main();
