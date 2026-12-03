import { coverageText } from "./coverage.mjs";
import { largestPassingFile } from "./file-probe.mjs";
import { gateOptions } from "./gate-step.mjs";
import { blockingBound, blockingLevel } from "./limits.mjs";

export function readSources(root, scanner) {
  const { thresholds, window, scan } = scanner;
  const gate = gateOptions(root, scanner.parseGateArgs);
  const widthOf = scanner.widthResolver(root);
  const sources = { thresholds, window, widthOf, gate };
  const fileLines = largestPassingFile({
    scan,
    nominal: blockingBound(sources, "file-length"),
    level: blockingLevel(gate, "file-length"),
  });
  return { ...sources, fileLines, coverage: coverageText(root) };
}
