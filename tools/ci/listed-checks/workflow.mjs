import { readFileSync } from "node:fs";
import { join } from "node:path";

const WORKFLOW = ".github/workflows/ci.yml";

// A step starts at its dash, which may stand alone above the step's keys.
const STEP_START = /^ {6}-(?:\s|$)/;
const CALL_LINE = /^ {4}uses:/;
const CALLED = /^ {4}uses:\s*([\w.][^\s#]*)(?:\s+#.*)?$/;

const isContent = (line) => !/^\s*(?:#|$)/.test(line);
const indentOf = (line) => line.search(/\S/);

function fail(detail) {
  throw new Error(`${WORKFLOW}: ${detail}`);
}

// The lines before the next content line indented `indent` or less.
function upTo(lines, indent) {
  const end = lines.findIndex(
    (line) => isContent(line) && indentOf(line) <= indent,
  );
  return end < 0 ? lines : lines.slice(0, end);
}

// Each chunk runs from a line that matches `start` to the next one.
function chunks(lines, start) {
  const at = lines.flatMap((line, index) => (start.test(line) ? [index] : []));
  return at.map((from, index) => lines.slice(from, at[index + 1]));
}

function blockLines(rest) {
  const end = rest.findIndex((line) => !/^(?: {10}|\s*$)/.test(line));
  const taken = end < 0 ? rest : rest.slice(0, end);
  return taken.map((line) => line.trim()).filter(Boolean);
}

function plainValue(value, rest, line) {
  const next = rest.find(isContent) ?? "";
  if (/^ {9}/.test(next)) fail(`the value continues below: ${line.trim()}`);
  return value;
}

function readKey(step, key) {
  const pattern = new RegExp(`^(?: {6}- | {8})${key}:\\s*(.*)$`);
  const at = step.findIndex((line) => pattern.test(line));
  if (at < 0) return {};
  const value = step[at].match(pattern)[1];
  const rest = step.slice(at + 1);
  if (!/^[|>][+-]?$/.test(value)) {
    return { [key]: plainValue(value, rest, step[at]) };
  }
  const block = blockLines(rest);
  if (key === "run" && value.startsWith("|")) return { script: block };
  return { [key]: block.join(" ") };
}

function readStep(chunk) {
  const keys = ["name", "uses", "run"].map((key) => readKey(chunk, key));
  const step = Object.assign({}, ...keys);
  if (!step.uses && !step.run && !step.script) {
    fail(`step with no uses or run: ${chunk[0].trim()}`);
  }
  return step;
}

function readSteps(body) {
  const at = body.findIndex((line) => /^ {4}steps:\s*$/.test(line));
  if (at < 0) return [];
  return chunks(upTo(body.slice(at + 1), 4), STEP_START).map(readStep);
}

// A job that calls a reusable workflow has its own uses: and no steps. The
// call is read as a step, so section 8 has to name the called workflow.
function readCall(line) {
  const uses = line.match(CALLED)?.[1];
  if (!uses) fail(`cannot read the called workflow: ${line.trim()}`);
  return { uses };
}

function readJob([head, ...body]) {
  const id = head.match(/^ {2}([\w-]+):\s*$/)?.[1];
  if (!id) fail(`not a job line: ${head.trim()}`);
  const calls = body.filter((line) => CALL_LINE.test(line)).map(readCall);
  const steps = [...calls, ...readSteps(body)];
  if (steps.length === 0) fail(`job ${id} has no step`);
  return { id, steps };
}

export function readJobs(root) {
  const lines = readFileSync(join(root, WORKFLOW), "utf8").split(/\r?\n/);
  const at = lines.findIndex((line) => /^jobs:\s*$/.test(line));
  const section = at < 0 ? [] : upTo(lines.slice(at + 1), 0);
  const jobs = chunks(section, /^ {2}(?!#)\S/).map(readJob);
  if (jobs.length === 0) fail("no job found after a jobs: line");
  return jobs;
}
