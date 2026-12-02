import { git, requireOk } from "./git.mjs";
import { ADDON, repoRoot } from "./paths.mjs";

const PATHSPEC = ["--pathspec-from-file=-", "--pathspec-file-nul"];

const toPath = (path) => `${ADDON}/${path}`;

function unstage(removed) {
  const args = ["rm", "-q", "--cached", "--ignore-unmatch", ...PATHSPEC];
  requireOk(git(repoRoot, args, removed.map(toPath).join("\0")), "git rm");
}

// The fork commits its .uid sidecars, and -f stages them even where *.uid
// is ignored.
function addAll(paths) {
  const args = ["add", "-f", ...PATHSPEC];
  requireOk(git(repoRoot, args, paths.join("\0")), "git add");
}

/** Stages the copied files and the pin, and unstages the removed files. */
export function stage(files, removed) {
  if (removed.length > 0) unstage(removed);
  addAll([
    ...Object.keys(files).map(toPath),
    "tools/asset-manager/pin.json",
  ]);
}
