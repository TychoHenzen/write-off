// Reruns a command only while its output holds a known flake text.
// It exists because the SDK 8.0.4xx `dotnet format` precheck can race
// (dotnet/format#2000 and dotnet/sdk#44957). Delete it once the SDK pin
// reaches 9.0.2xx, which drops the check (dotnet/sdk#44958).
// Usage: node retry-known-flake.mjs --match=<text> [--attempts=3]
//   [--delay-ms=5000] -- <command> [args...]
import { spawnSync } from "node:child_process";

const USAGE =
  "usage: retry-known-flake.mjs --match=<text> [--attempts=<n>] " +
  "[--delay-ms=<n>] -- <command> [args...]";

function readFlags(flagArgs) {
  const flags = new Map([["attempts", "3"], ["delay-ms", "5000"]]);
  for (const flag of flagArgs) {
    const [name, ...rest] = flag.replace(/^--/, "").split("=");
    flags.set(name, rest.join("="));
  }
  return flags;
}

function isCount(value, min) {
  return Number.isInteger(value) && value >= min;
}

function isValid({ match, command, attempts, delayMs }) {
  return (
    Boolean(match && command) &&
    isCount(attempts, 1) &&
    isCount(delayMs, 0)
  );
}

function parseArgs(argv) {
  const split = argv.indexOf("--");
  if (split < 0) return null;
  const flags = readFlags(argv.slice(0, split));
  const [command, ...args] = argv.slice(split + 1);
  const options = {
    match: flags.get("match"),
    attempts: Number(flags.get("attempts")),
    delayMs: Number(flags.get("delay-ms")),
    command, args,
  };
  return isValid(options) ? options : null;
}

function runOnce(command, args) {
  const result = spawnSync(command, args, {
    encoding: "utf8",
    windowsHide: true,
    maxBuffer: 64 * 1024 * 1024,
  });
  if (result.error) {
    console.error(result.error.message);
    return { status: 1, output: "" };
  }
  process.stdout.write(result.stdout);
  process.stderr.write(result.stderr);
  const output = result.stdout + result.stderr;
  return { status: result.status ?? 1, output };
}

function pause(milliseconds) {
  const cell = new Int32Array(new SharedArrayBuffer(4));
  Atomics.wait(cell, 0, 0, milliseconds);
}

function isFlake(run, match) {
  return run.status !== 0 && run.output.includes(match);
}

function retryOnMatch(options) {
  const { match, attempts, delayMs, command, args } = options;
  for (let attempt = 1; ; attempt++) {
    const run = runOnce(command, args);
    console.log(
      `retry-known-flake: attempt ${attempt} of ${attempts} ` +
        `exited ${run.status}`,
    );
    if (attempt >= attempts || !isFlake(run, match)) return run.status;
    console.log(
      `::warning::${command} printed "${match}" on attempt ` +
        `${attempt} of ${attempts}; retrying`,
    );
    pause(delayMs);
  }
}

function main(argv) {
  const options = parseArgs(argv);
  if (!options) {
    console.error(USAGE);
    return 64;
  }
  return retryOnMatch(options);
}

process.exitCode = main(process.argv.slice(2));
