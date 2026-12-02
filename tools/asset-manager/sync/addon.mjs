import {
  existsSync,
  mkdirSync,
  readdirSync,
  rmdirSync,
  rmSync,
  writeFileSync,
} from "node:fs";
import { dirname } from "node:path";
import { contentHash } from "./hash.mjs";
import { addonDir, addonFile } from "./paths.mjs";
import { trackedAddonFiles } from "./pin.mjs";

/**
 * Writes each entry into the addon folder and returns the hash of every
 * file by path, with the keys sorted.
 */
export function writeAddon(entries) {
  const hashes = {};
  entries.forEach((entry) => {
    const target = addonFile(entry.path);
    mkdirSync(dirname(target), { recursive: true });
    writeFileSync(target, entry.bytes);
    hashes[entry.path] = contentHash(entry.bytes);
  });
  return Object.fromEntries(
    Object.keys(hashes).sort().map((path) => [path, hashes[path]]),
  );
}

/**
 * Deletes every file the old pin or git lists under the addon that the new
 * commit lacks, and returns their paths below the addon folder.
 */
export function removeStale(files, oldPin) {
  const known = [
    ...trackedAddonFiles(),
    ...Object.keys(oldPin?.files ?? {}),
  ];
  const removed = [...new Set(known)].filter((path) => !(path in files));
  for (const path of removed) {
    const file = addonFile(path);
    if (existsSync(file)) rmSync(file);
    removeEmptyParents(file);
  }
  return removed;
}

function removeEmptyParents(file) {
  for (
    let dir = dirname(file);
    dir.startsWith(addonDir) && dir !== addonDir;
    dir = dirname(dir)
  ) {
    if (!existsSync(dir) || readdirSync(dir).length > 0) return;
    rmdirSync(dir);
  }
}
