// Writes every saved ship of the unit tests again from the code. Run it when a
// change means to alter the generated ship. The Archon build runs it for that
// too. Needs the .NET SDK, not Godot.
//
// Usage: node tools/snapshots/record.mjs [--root=<dir>] [--project=<csproj>]
//   --root     the folder holding Data/ and UnitTests/ (default: this repo)
//   --project  the recorder's project (default: its own Recorder.csproj)
//
// Every file named seed-<number>.json in UnitTests/Generation/Snapshots/ is
// written again as that seed's ship. A file with any other name stops the
// command before it builds or writes anything. A failed build or a generator
// error leaves every saved file as it was and exits non-zero.
import { spawnSync } from "node:child_process";
import { existsSync, readdirSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const SNAPSHOTS = join("UnitTests", "Generation", "Snapshots");
const SAVED_SHIP = /^seed-(\d+)\.json$/;

function fail(message) {
  console.error(`record: ${message}`);
  process.exit(1);
}

function option(name, fallback) {
  const prefix = `--${name}=`;
  const given = process.argv.slice(2).find((arg) => arg.startsWith(prefix));
  return given === undefined ? fallback : given.slice(prefix.length);
}

function seedsIn(folder) {
  if (!existsSync(folder)) fail(`the saved ship folder ${folder} is missing`);
  const names = readdirSync(folder);
  const strangers = names.filter((name) => !SAVED_SHIP.test(name));
  if (strangers.length > 0) {
    const list = strangers.join(", ");
    fail(`${list} in ${folder} is not named seed-<number>.json. Rename it.`);
  }
  if (names.length === 0) fail(`${folder} holds no seed-<number>.json`);
  return names.map((name) => SAVED_SHIP.exec(name)[1]);
}

function dotnet(args, cwd) {
  const options = { cwd, stdio: "inherit", windowsHide: true };
  const run = spawnSync("dotnet", args, options);
  if (run.status !== 0) {
    const why = run.error?.message ?? `exit ${run.status}`;
    fail(`dotnet ${args[0]} failed (${why}), so no saved ship was written`);
  }
}

const repository = fileURLToPath(new URL("../..", import.meta.url));
const root = resolve(option("root", repository));
const standard = join(repository, "tools", "snapshots", "Recorder.csproj");
const project = resolve(option("project", standard));
const folder = join(root, SNAPSHOTS);

const seeds = seedsIn(folder);
const build = ["build", project, "-c", "Release", "--nologo", "-v", "q"];
const run = ["run", "--no-build", "--project", project, "-c", "Release"];
dotnet(build, dirname(project));
dotnet([...run, "--", folder, ...seeds], root);
