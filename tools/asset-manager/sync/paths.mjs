import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

export const ADDON = "addons/asset_manager";
export const toolDir = resolve(
  dirname(fileURLToPath(import.meta.url)),
  "..",
);
export const repoRoot = resolve(toolDir, "..", "..");
export const addonDir = join(repoRoot, ADDON);

export function addonFile(path) {
  return join(addonDir, path);
}
