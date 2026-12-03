// Each way the check can fail to read one of its two files: the change to a
// throwaway world that brings it about, and what the message must hold.
import { DOC, GATE_STEP, WORKFLOW } from "./world.mjs";

const cannotRun = (file, find, replace) => ({
  changes: [{ file, find, replace }],
  status: 2,
  patterns: [/cannot run/],
});

const BUILD = "dotnet build A.sln --no-restore";

const renamed = cannotRun(DOC, "## 8. Local checks", "## 8. Checks");

export const FAILURES = [
  { ...renamed, patterns: [/cannot run/, /Local checks/] },
  cannotRun(WORKFLOW, GATE_STEP.join("\n"), "      - {run: x}"),
  cannotRun(WORKFLOW, `${BUILD} `, `${BUILD}\n          `),
  cannotRun(WORKFLOW, "  audit:", "  audit: # x"),
];
