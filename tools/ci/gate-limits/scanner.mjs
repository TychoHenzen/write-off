import { existsSync } from "node:fs";
import { join } from "node:path";
import { pathToFileURL } from "node:url";

const SCRIPTS = "packages/quality-guard/skills/quality-refactor/scripts";

const EXPORTS = [
  ["thresholds", "lib/config.mjs", "DEFAULT_THRESHOLDS"],
  ["window", "lib/config.mjs", "DUPLICATE_WINDOW"],
  ["widthResolver", "lib/formatter-width.mjs", "createWidthResolver"],
  ["parseGateArgs", "lib/pr-gate-args.mjs", "parseArgs"],
];

async function readExport(folder, [key, file, name]) {
  const loaded = await import(pathToFileURL(join(folder, file)).href);
  if (loaded[name] === undefined) {
    throw new Error(`scanner: ${join(folder, file)} has no export ${name}`);
  }
  return [key, loaded[name]];
}

export async function loadScanner(checkout) {
  const folder = join(checkout, SCRIPTS);
  const scan = join(folder, "quality-scan.mjs");
  if (!existsSync(scan)) {
    throw new Error(`scanner: no quality-scan.mjs under ${folder}`);
  }
  const reads = EXPORTS.map((entry) => readExport(folder, entry));
  return { ...Object.fromEntries(await Promise.all(reads)), scan };
}
