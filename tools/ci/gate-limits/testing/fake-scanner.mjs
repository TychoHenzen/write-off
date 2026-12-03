// A stand-in for the dod-guard scanner, holding only what
// tools/ci/gate-limits.mjs reads from the real one.
import { mkdirSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";

const SCRIPTS = "packages/quality-guard/skills/quality-refactor/scripts";

const THRESHOLDS = {
  "line-length": { medium: 80, high: 120 },
  "file-length": { medium: 100, high: 300 },
  "function-length": { medium: 30, high: 60 },
  complexity: { medium: 5, high: 10 },
  "param-count": { medium: 3, high: 7 },
  "nesting-depth": { medium: 3, high: 5 },
  "types-per-file": { medium: null, high: 1 },
  "duplicate-block": { medium: 1, high: 2 },
};

const CONFIG = [
  "export const DUPLICATE_WINDOW = 6;",
  `export const DEFAULT_THRESHOLDS = ${JSON.stringify(THRESHOLDS)};`,
];

const WIDTHS = [
  "export const createWidthResolver = () => (file) => ({",
  '  width: file.endsWith(".cs") ? 120 : null,',
  "});",
];

const GATE_ARGS = [
  "export function parseArgs(argv) {",
  '  const bad = argv.find((arg) => !arg.startsWith("--base="));',
  '  const gate = { blockOn: "medium", ruleBlockOn: {} };',
  "  const quota = { fixMediumHigh: 1, fixLow: 3 };",
  '  const error = bad && "unknown argument " + bad;',
  "  return { ...gate, ...quota, error };",
  "}",
];

// Flags every file of --root with more split lines than the number in the
// file `limit` beside the script.
const SCAN = [
  'import { readdirSync, readFileSync } from "node:fs";',
  'import { join } from "node:path";',
  'const flag = process.argv.find((arg) => arg.startsWith("--root="));',
  'const root = flag.slice("--root=".length);',
  'const read = (path) => readFileSync(path, "utf8");',
  'const limit = Number(read(new URL("limit", import.meta.url)));',
  'const count = (file) => read(join(root, file)).split("\\n").length;',
  "const files = readdirSync(root);",
  "const violations = files",
  "  .filter((file) => count(file) > limit)",
  '  .map((file) => ({ file, severity: "medium" }));',
  "console.log(JSON.stringify({ fileCount: files.length, violations }));",
];

export function writeTree(folder, files) {
  for (const [name, lines] of Object.entries(files)) {
    const path = join(folder, name);
    mkdirSync(dirname(path), { recursive: true });
    writeFileSync(path, lines.join("\n"));
  }
}

export function writeFakeScanner(checkout) {
  writeTree(join(checkout, SCRIPTS), {
    "lib/config.mjs": CONFIG,
    "lib/formatter-width.mjs": WIDTHS,
    "lib/pr-gate-args.mjs": GATE_ARGS,
    "quality-scan.mjs": SCAN,
    limit: ["100"],
  });
}
