// Checks that the gate limits table in docs/CODING_STANDARD.md states what
// the pinned scanner, the gate step in ci.yml and the test project set.
//
// Usage: node tools/ci/gate-limits.mjs --scanner=<dod-guard checkout>
//   [--root=<project>] [--write]
//   --write  rewrite the table instead of checking it
//
// Exit 0: the table matches, or --write wrote it. Exit 1: the table is
// stale, and each difference is named. Exit 2: the check could not run.
import { parseArgs } from "./gate-limits/args.mjs";
import { readRegion, staleRows, writeRegion } from "./gate-limits/region.mjs";
import { loadScanner } from "./gate-limits/scanner.mjs";
import { readSources } from "./gate-limits/sources.mjs";
import { tableLines } from "./gate-limits/table.mjs";

const PREFIX = "gate-limits: docs/CODING_STANDARD.md: ";

function report(messages) {
  for (const message of messages) console.error(PREFIX + message);
  if (messages.length > 0) return 1;
  console.log(`${PREFIX}the gate limits table matches its sources`);
  return 0;
}

async function main(argv) {
  const options = parseArgs(argv);
  const scanner = await loadScanner(options.scanner);
  const expected = tableLines(readSources(options.root, scanner));
  const region = readRegion(options.root);
  if (!options.write) return report(staleRows(region.rows, expected));
  writeRegion(region, expected);
  console.log(`${PREFIX}wrote the gate limits table`);
  return 0;
}

try {
  process.exitCode = await main(process.argv.slice(2));
} catch (error) {
  console.error(`gate-limits: ${error.message}`);
  process.exitCode = 2;
}
