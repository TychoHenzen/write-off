import { readFileSync } from "node:fs";
import { join } from "node:path";
import { commandKey } from "./commands.mjs";

const DOC = "docs/CODING_STANDARD.md";
const HEADING = "## 8. Local checks";
const FENCE = "```";

// Each line with `fenced` set when it is inside a code fence, and the
// fence lines themselves marked as `fence`.
function marked(lines) {
  let open = false;
  return lines.map((line) => {
    const fence = line.startsWith(FENCE);
    const fenced = open && !fence;
    open = open !== fence;
    return { line, fence, fenced };
  });
}

function sectionLines(lines) {
  const found = lines.flatMap((line, at) => (line === HEADING ? [at] : []));
  if (found.length !== 1) {
    throw new Error(
      `${DOC}: expected one "${HEADING}" line, found ${found.length}`,
    );
  }
  const body = marked(lines.slice(found[0] + 1));
  const end = body.findIndex(
    ({ line, fenced }) => !fenced && line.startsWith("## "),
  );
  return end < 0 ? body : body.slice(0, end);
}

function jobLines(body) {
  const jobs = new Map();
  let current;
  for (const entry of body) {
    const named = !entry.fenced && entry.line.match(/\(job `([\w-]+)`/);
    if (named) current = named[1];
    if (!current) continue;
    jobs.set(current, [...(jobs.get(current) ?? []), entry]);
  }
  return jobs;
}

const isCommand = ({ line, fenced }) =>
  fenced && line.trim() !== "" && !line.startsWith("#");

function block(entries) {
  const commands = entries.filter(isCommand);
  return {
    text: entries.map(({ line }) => line).join("\n"),
    keys: new Set(commands.map(({ line }) => commandKey(line))),
  };
}

export function readBlocks(root) {
  const lines = readFileSync(join(root, DOC), "utf8").split(/\r?\n/);
  const jobs = jobLines(sectionLines(lines));
  if (jobs.size === 0) {
    throw new Error(`${DOC}: "${HEADING}" has no (job \`<id>\`) block`);
  }
  return new Map([...jobs].map(([id, entries]) => [id, block(entries)]));
}
