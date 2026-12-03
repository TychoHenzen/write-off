// Each way the check can fail to read a source: what its message must name,
// and the change to a throwaway world that brings it about.
import { writeFileSync } from "node:fs";
import { join } from "node:path";
import { BEGIN, CSPROJ, DOC, END, editing } from "./world.mjs";

const LIMIT = "packages/quality-guard/skills/quality-refactor/scripts/limit";

// MSBuild can apply a later element, whatever its attributes or the case of
// its name, so a second one leaves no single value to state.
const adding = (tag, element) =>
  editing(CSPROJ, `</${tag}>`, `</${tag}>${element}`);

export const FAILURES = [
  [/WriteOff\.UnitTests\.csproj/, editing(CSPROJ, "<Threshold>95,90", "")],
  [
    /expected one <Threshold> element, found 2/,
    adding("Threshold", '<Threshold Label="later">80,70</Threshold>'),
  ],
  [
    /expected one <ThresholdType> element, found 2/,
    adding("ThresholdType", "<thresholdtype>line</thresholdtype>"),
  ],
  [
    /<Threshold> must be a plain element/,
    editing(CSPROJ, "<Threshold>", '<Threshold Condition="false">'),
  ],
  [/gate-limits:begin/, editing(DOC, BEGIN, "")],
  [/gate-limits:end/, editing(DOC, END, `${END}\n${END}`)],
  [
    /file probe missed/,
    (world) => writeFileSync(join(world.scanner, LIMIT), "1000"),
  ],
  [
    /ci\.yml/,
    editing(".github/workflows/ci.yml", "quality-pr-gate", "another"),
  ],
];
