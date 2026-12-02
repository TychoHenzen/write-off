import { resolve } from "node:path";
import { fail } from "./fail.mjs";
import { repoRoot } from "./paths.mjs";

const SETTERS = new Map([
  ["--source", (value) => value && { source: resolve(value) }],
  ["--commit", (value) => value && { commit: value }],
  [
    "--allow-unmerged",
    (value) => value === undefined && { allowUnmerged: true },
  ],
]);

export function parseArgs(argv) {
  const options = {
    source: resolve(repoRoot, "..", "asset-manager"),
    commit: "origin/main",
    allowUnmerged: false,
  };
  for (const arg of argv) {
    const [key, value] = arg.split(/=(.*)/s, 2);
    const change = SETTERS.get(key)?.(value);
    if (!change) fail(`unknown argument ${arg}`);
    Object.assign(options, change);
  }
  return options;
}
