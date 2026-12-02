import { readFileSync } from "node:fs";
import { join } from "node:path";

const PROJECT = "UnitTests/WriteOff.UnitTests.csproj";

function listOf(xml, tag) {
  const found = xml.match(new RegExp(`<${tag}>([^<]*)</${tag}>`));
  if (!found) throw new Error(`${PROJECT}: no <${tag}> element`);
  return found[1].split(",").map((item) => item.trim());
}

function percent(value) {
  if (!/^\d+(\.\d+)?$/.test(value)) {
    throw new Error(`${PROJECT}: <Threshold> holds "${value}", not a number`);
  }
  return value;
}

export function coverageText(root) {
  const xml = readFileSync(join(root, PROJECT), "utf8");
  const bounds = listOf(xml, "Threshold").map(percent);
  const types = listOf(xml, "ThresholdType");
  if (bounds.length !== types.length) {
    throw new Error(
      `${PROJECT}: <Threshold> holds ${bounds.length} values ` +
        `and <ThresholdType> holds ${types.length}`,
    );
  }
  const parts = bounds.map((bound, at) => `${bound}% ${types[at]}`);
  return `at least ${parts.join(", ")}`;
}
