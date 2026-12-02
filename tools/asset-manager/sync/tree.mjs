import { fail } from "./fail.mjs";
import { git, requireOk } from "./git.mjs";
import { ADDON } from "./paths.mjs";

/** The addon's files at the commit: path below the addon folder and bytes. */
export function readAddon(source, commit) {
  const entries = treeAt(source, commit);
  const blobs = readBlobs(source, entries.map((entry) => entry.blob));
  return entries.map((entry, i) => ({ path: entry.path, bytes: blobs[i] }));
}

function treeAt(source, commit) {
  const listing = git(source,
    ["ls-tree", "-r", "-z", "--full-tree", commit, "--", ADDON]);
  requireOk(listing, "git ls-tree");
  const records = listing.stdout.toString("utf8").split("\0")
    .filter(Boolean);
  const entries = records.map(parseRecord);
  if (entries.length === 0) fail(`${commit} has no ${ADDON} folder`);
  return entries;
}

function parseRecord(record) {
  const [meta, path] = record.split("\t");
  const [mode, type, blob] = meta.split(" ");
  if (type !== "blob" || mode === "120000") {
    fail(`${path} is a ${type} with mode ${mode}; `
      + "only plain files are copied");
  }
  return { path: path.slice(ADDON.length + 1), blob };
}

/** Reads every blob through one git cat-file process. */
function readBlobs(source, blobs) {
  const run = git(source, ["cat-file", "--batch"], blobs.join("\n") + "\n");
  requireOk(run, "git cat-file");
  const out = run.stdout;
  const contents = [];
  let at = 0;
  for (const blob of blobs) {
    const lineEnd = out.indexOf(10, at);
    const [id, type, size] = out.subarray(at, lineEnd).toString().split(" ");
    if (id !== blob || type !== "blob") {
      fail(`git cat-file returned ${id} ${type} for ${blob}`);
    }
    const start = lineEnd + 1;
    contents.push(out.subarray(start, start + Number(size)));
    at = start + Number(size) + 1;
  }
  return contents;
}
