import { existsSync } from "node:fs";
import { join } from "node:path";
import { fail } from "./fail.mjs";
import { git, gitText } from "./git.mjs";

export function resolveCommit(options) {
  if (!existsSync(join(options.source, ".git"))) {
    fail(`${options.source} is not a git clone of the fork; pass --source`);
  }
  const commit = gitText(options.source,
    ["rev-parse", "--verify", `${options.commit}^{commit}`]);
  if (!options.allowUnmerged) requireOnMain(options.source, commit);
  return commit;
}

function requireOnMain(source, commit) {
  const merged = git(source,
    ["merge-base", "--is-ancestor", commit, "origin/main"]);
  if (merged.status === 0) return;
  fail(`${commit} is not on origin/main of ${source}. Merge the fork pull `
    + "request and fetch, or pass --allow-unmerged to try a branch.");
}

export function forkRepository(source) {
  return gitText(source, ["remote", "get-url", "origin"])
    .replace(/\.git$/, "");
}
