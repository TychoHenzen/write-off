import { blockingBound, lineLimit } from "./limits.mjs";

const LAYERS = ["Core", "Game", "UnitTests"];

const COUNTS = [
  ["Cyclomatic complexity", "complexity"],
  ["Nesting depth", "nesting-depth"],
  ["Parameters per method", "param-count"],
  ["Top-level types per file", "types-per-file"],
];

function csharpWidth(sources) {
  const limits = LAYERS.map((layer) =>
    lineLimit(sources, `${layer}/Probe.cs`),
  );
  if (new Set(limits).size === 1) return `at most ${limits[0]} characters`;
  const named = limits.map((limit, at) => `${limit} in ${LAYERS[at]}`);
  return `at most ${named.join(", ")} characters`;
}

function fileRows(sources) {
  const other = lineLimit(sources, "tools/ci/probe.mjs");
  const nominal = blockingBound(sources, "file-length");
  const length =
    `at most ${sources.fileLines} lines by \`wc -l\` ` +
    `(the scanner's own limit is ${nominal})`;
  return [
    ["Line length, C#", csharpWidth(sources)],
    ["Line length, other scanned files", `at most ${other} characters`],
    ["File length", length],
  ];
}

function codeRows(sources) {
  const method = blockingBound(sources, "function-length");
  const copies = blockingBound(sources, "duplicate-block");
  const counts = COUNTS.map(([label, rule]) => [
    label,
    `at most ${blockingBound(sources, rule)}`,
  ]);
  const block = `a ${sources.window}-line block may occur this many times`;
  return [
    ["Method length", `at most ${method} lines`],
    ...counts,
    ["Repeated block", `${block}: ${copies}`],
  ];
}

function blockingText({ blockOn, ruleBlockOn }) {
  const rules = Object.entries(ruleBlockOn).map(
    ([rule, level]) => `; ${rule}: ${level} or higher`,
  );
  return `new ones of severity ${blockOn} or higher${rules.join("")}`;
}

function gateRows({ coverage, gate }) {
  const { fixMediumHigh, fixLow } = gate;
  const quota = `remove ${fixMediumHigh} medium or high, or ${fixLow} low`;
  return [
    ["Core coverage", coverage],
    ["Findings that block a pull request", blockingText(gate)],
    ["Fix quota, when changed files already hold findings", quota],
  ];
}

export function tableLines(sources) {
  const rows = [
    ["Limit", "Value"],
    ["---", "---"],
    ...fileRows(sources),
    ...codeRows(sources),
    ...gateRows(sources),
  ];
  return rows.map(([label, value]) => `| ${label} | ${value} |`);
}
