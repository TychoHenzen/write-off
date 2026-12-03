// Each way the check can fail to read one of its two files: the change to a
// throwaway world that brings it about, and the cause the message must name.
import { DOC, GATE_STEP, WORKFLOW } from "./world.mjs";

const cannotRun = ({ file, find, replace }, cause) => ({
  changes: [{ file, find, replace }],
  status: 2,
  patterns: [/cannot run/, cause],
});

const inWorkflow = (find, replace) => ({ file: WORKFLOW, find, replace });

const BUILD = "dotnet build A.sln --no-restore";

export const FAILURES = [
  cannotRun(
    { file: DOC, find: "## 8. Local checks", replace: "## 8. Checks" },
    /Local checks/,
  ),
  cannotRun(
    inWorkflow(GATE_STEP.join("\n"), "      - {run: x}"),
    /step with no uses or run/,
  ),
  cannotRun(
    inWorkflow(`${BUILD} `, `${BUILD}\n          `),
    /the value continues below/,
  ),
  cannotRun(inWorkflow("  audit:", "  audit: # x"), /not a job line/),
  cannotRun(
    inWorkflow("  audit:", "  audit:\n    uses: >-"),
    /cannot read the called workflow/,
  ),
];
