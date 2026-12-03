// Changes to a throwaway world that the check can read: the edits, the exit
// status they lead to and what the output must name.
import { DOC, WORKFLOW } from "./world.mjs";

const inWorkflow = (find, replace) => ({ file: WORKFLOW, find, replace });
const inDoc = (find, replace) => ({ file: DOC, find, replace });
const before = (next, lines) => inWorkflow(next, [...lines, next].join("\n"));

const gaps = (changes, ...patterns) => ({ changes, status: 1, patterns });
const passes = (...changes) => ({
  changes,
  status: 0,
  patterns: [/gives every check/],
});

const RELEASE = "--no-restore -c Release";
const FORMATTING = "      - name: Check formatting";
const FORMAT_LINE = "dotnet format A.sln\n";
const LIST_LINE = "dotnet list A.sln package --vulnerable\n";
const THROW_LINE = '          throw "dotnet list package failed"';

const NEW_STEP = before(FORMATTING, [
  "      - name: New check",
  "        run: node tools/new.test.mjs",
]);
const NEW_JOB = before("  audit:", [
  "  lint:",
  "    steps:",
  "      - run: node tools/lint.mjs",
]);
const SHELL_STEP = before("      - name: Gate", [
  "      - name: Shell only",
  "        run: |",
  "          pwsh tools/x.ps1",
]);
const ACTION = before(FORMATTING, ["      - uses: some/lint-action@v1"]);
const BARE_STEP = ["      -", "        run: node tools/bare.mjs"];
const DOWNLOAD = "      - name: Download Godot .NET";

const CALLED = "./.github/workflows/lint.yml";
const CALL_JOB = before("  audit:", ["  lint:", `    uses: ${CALLED} # x`]);
const lintBlock = (line) => inDoc("## 9.", `${line}\n## 9.`);

const scriptLine = (line) =>
  inWorkflow(THROW_LINE, `${THROW_LINE}\n          ${line}`);
const RESTORE_CHAIN = "dotnet restore A.sln && node tools/chained.mjs";
const LONG_CHAIN =
  "dotnet restore A.sln ; node tools/a.mjs || node tools/b.mjs";
const LISTED = "dotnet list A.sln package --vulnerable";

export const CASES = [
  passes(),
  gaps([NEW_STEP], /job `build`/, /New check/, /node tools\/new\.test\.mjs/),
  gaps([NEW_JOB], /job `lint` of ci\.yml has no block/),
  gaps([inWorkflow(RELEASE, `${RELEASE} -warnaserror`)], /step "Build"/),
  gaps([inWorkflow(RELEASE, "--no-restore")], /step "Build"/),
  gaps([inDoc("dotnet build A.sln -c Release\n", "")], /step "Build"/),
  gaps(
    [inDoc(FORMAT_LINE, ""), inDoc(LIST_LINE, LIST_LINE + FORMAT_LINE)],
    /step "Check formatting"/,
  ),
  gaps(
    [inWorkflow(THROW_LINE, `${THROW_LINE}\n          node tools/extra.mjs`)],
    /node tools\/extra\.mjs/,
  ),
  gaps([SHELL_STEP], /no dotnet, node or go line/),
  gaps([ACTION], /some\/lint-action/),
  passes(ACTION, inDoc("(job `build`):", "(job `build`), some/lint-action:")),
  passes(
    NEW_STEP,
    inDoc(FORMAT_LINE, `${FORMAT_LINE}node tools/new.test.mjs\n`),
  ),
  gaps([before(FORMATTING, BARE_STEP)], /does not give: node tools\/bare/),
  gaps([before(DOWNLOAD, BARE_STEP)], /does not give: node tools\/bare/),
  gaps(
    [CALL_JOB, lintBlock("Lint (job `lint`):")],
    /job `lint`.*does not name the action \.\/\.github\/workflows\/lint\.yml/,
  ),
  passes(CALL_JOB, lintBlock(`Lint (job \`lint\`), ${CALLED}:`)),
  gaps([scriptLine(RESTORE_CHAIN)], /does not give: node tools\/chained\.mjs/),
  gaps([scriptLine(LONG_CHAIN)], /node tools\/a\.mjs/, /node tools\/b\.mjs/),
  gaps([scriptLine(`${LISTED} | node tools/c.mjs`)], /node tools\/c\.mjs/),
  passes(scriptLine(`dotnet restore A.sln && ${LISTED} > audit.txt`)),
];
