import { resolve } from "node:path";
import { fileURLToPath } from "node:url";

const REPOSITORY = resolve(
  fileURLToPath(new URL("../../..", import.meta.url)),
);

const SETTERS = new Map([
  ["--scanner", (value) => value && { scanner: resolve(value) }],
  ["--root", (value) => value && { root: resolve(value) }],
  ["--write", (value) => value === undefined && { write: true }],
]);

function readArg(arg) {
  const [flag, value] = arg.split(/=(.*)/s, 2);
  const change = SETTERS.get(flag)?.(value);
  if (!change) throw new Error(`arguments: unknown argument ${arg}`);
  return change;
}

export function parseArgs(argv) {
  const defaults = { scanner: undefined, root: REPOSITORY, write: false };
  const options = Object.assign(defaults, ...argv.map(readArg));
  if (!options.scanner) {
    throw new Error("arguments: missing --scanner=<dod-guard checkout>");
  }
  return options;
}
