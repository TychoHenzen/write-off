// Checks that section 8 of docs/CODING_STANDARD.md, the local checks, has a
// block for every job of .github/workflows/ci.yml and gives the commands and
// names the actions that the job's steps run.
//
// Usage: node tools/ci/listed-checks.mjs [--root=<project>]
//
// Exit 0: section 8 gives every check. Exit 1: it misses some, and each gap
// is named. Exit 2: the check could not run.
import { fileURLToPath } from "node:url";
import { missingItems } from "./listed-checks/compare.mjs";
import { readBlocks } from "./listed-checks/section.mjs";
import { readJobs } from "./listed-checks/workflow.mjs";

const PREFIX = "listed-checks: ";
const REPOSITORY = fileURLToPath(new URL("../..", import.meta.url));

function readRoot(argv) {
  const roots = argv.map((arg) => {
    const root = arg.match(/^--root=(.+)$/)?.[1];
    if (!root) throw new Error(`unknown argument ${arg}`);
    return root;
  });
  return roots.at(-1) ?? REPOSITORY;
}

function report(gaps) {
  for (const gap of gaps) console.error(PREFIX + gap);
  if (gaps.length > 0) return 1;
  console.log(`${PREFIX}section 8 gives every check ci.yml runs`);
  return 0;
}

try {
  const root = readRoot(process.argv.slice(2));
  process.exitCode = report(missingItems(readJobs(root), readBlocks(root)));
} catch (error) {
  console.error(`${PREFIX}cannot run: ${error.message}`);
  process.exitCode = 2;
}
