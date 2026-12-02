import { readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";

const DOC = "docs/CODING_STANDARD.md";
const BEGIN = "<!-- gate-limits:begin -->";
const END = "<!-- gate-limits:end -->";

function markerIndex(lines, marker) {
  const found = lines.flatMap((line, at) =>
    line.trim() === marker ? [at] : [],
  );
  if (found.length !== 1) {
    throw new Error(
      `${DOC}: expected one ${marker} line, found ${found.length}`,
    );
  }
  return found[0];
}

export function readRegion(root) {
  const path = join(root, DOC);
  const lines = readFileSync(path, "utf8").split("\n");
  const from = markerIndex(lines, BEGIN);
  const to = markerIndex(lines, END);
  if (to < from) throw new Error(`${DOC}: ${BEGIN} must come before ${END}`);
  return { path, lines, from, to, rows: lines.slice(from + 1, to) };
}

const labelOf = (line) => line.split("|")[1]?.trim();

function differences(rows, expected) {
  const labels = new Set(expected.map(labelOf));
  const stale = expected
    .filter((line) => !rows.includes(line))
    .map((line) => `stale row "${labelOf(line)}", expected: ${line}`);
  const unknown = rows
    .filter((row) => !labels.has(labelOf(row)))
    .map((row) => `unknown line: ${row}`);
  return [...stale, ...unknown];
}

export function staleRows(rows, expected) {
  if (rows.join("\n") === expected.join("\n")) return [];
  const found = differences(rows, expected);
  return found.length > 0 ? found : ["rows are repeated or out of order"];
}

export function writeRegion({ path, lines, from, to }, expected) {
  const head = lines.slice(0, from + 1);
  const next = [...head, ...expected, ...lines.slice(to)];
  writeFileSync(path, next.join("\n"));
}
