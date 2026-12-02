import { readFileSync } from "node:fs";
import { join } from "node:path";

const WORKFLOW = ".github/workflows/ci.yml";
const SCRIPT = "scripts/quality-pr-gate.mjs";

function isGateLine(line) {
  return !line.trim().startsWith("#") && line.includes(SCRIPT);
}

function gateLineIndex(lines) {
  const found = lines.flatMap((line, at) => (isGateLine(line) ? [at] : []));
  if (found.length !== 1) {
    throw new Error(
      `${WORKFLOW}: expected one line running ${SCRIPT}, ` +
        `found ${found.length}`,
    );
  }
  return found[0];
}

function leadingFlagLines(lines) {
  const end = lines.findIndex((line) => !line.trim().startsWith("--"));
  return end < 0 ? lines : lines.slice(0, end);
}

function gateArgs(text) {
  const lines = text.split("\n");
  const at = gateLineIndex(lines);
  const rest = lines[at].slice(lines[at].indexOf(SCRIPT) + SCRIPT.length);
  return [rest, ...leadingFlagLines(lines.slice(at + 1))]
    .join(" ")
    .replace(/\$\{\{.*?\}\}/g, "x")
    .split(/\s+/)
    .filter(Boolean);
}

export function gateOptions(root, parseGateArgs) {
  const text = readFileSync(join(root, WORKFLOW), "utf8");
  const options = parseGateArgs(gateArgs(text));
  if (options.error) {
    throw new Error(`${WORKFLOW}: gate step: ${options.error}`);
  }
  return options;
}
