import { readFileSync } from "node:fs";
import { join } from "node:path";

const PROJECT = "UnitTests/WriteOff.UnitTests.csproj";

// MSBuild applies nothing inside an XML comment.
const withoutComments = (xml) => xml.replace(/<!--[\s\S]*?-->/g, "");

// Counts every opening tag, with attributes too and in any case, as MSBuild
// reads property names, so no element it could apply goes unseen.
function listOf(xml, tag) {
  const opened = xml.match(new RegExp(`<${tag}(?=[\\s/>])`, "gi")) ?? [];
  if (opened.length !== 1) {
    throw new Error(
      `${PROJECT}: expected one <${tag}> element, found ${opened.length}`,
    );
  }
  const found = xml.match(new RegExp(`<${tag}>([^<]*)</${tag}>`, "i"));
  if (!found) throw new Error(`${PROJECT}: <${tag}> must be a plain element`);
  return found[1].split(",").map((item) => item.trim());
}

function percent(value) {
  if (!/^\d+(\.\d+)?$/.test(value)) {
    throw new Error(`${PROJECT}: <Threshold> holds "${value}", not a number`);
  }
  return value;
}

export function coverageText(root) {
  const xml = withoutComments(readFileSync(join(root, PROJECT), "utf8"));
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
