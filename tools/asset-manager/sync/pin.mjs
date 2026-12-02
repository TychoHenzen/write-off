import { existsSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { gitText } from "./git.mjs";
import { ADDON, repoRoot, toolDir } from "./paths.mjs";

const pinFile = join(toolDir, "pin.json");

export function readPin() {
  if (!existsSync(pinFile)) return null;
  return JSON.parse(readFileSync(pinFile, "utf8"));
}

export function writePin(pin) {
  writeFileSync(pinFile, JSON.stringify(pin, null, 2) + "\n");
}

/** The addon's files that git tracks here, as paths below the addon folder. */
export function trackedAddonFiles() {
  return gitText(repoRoot, ["ls-files", "-z", "--", ADDON])
    .split("\0").filter(Boolean)
    .map((path) => path.slice(ADDON.length + 1));
}
