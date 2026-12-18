// Throwaway project roots for the record fixture: a Data/generator.json copy
// and a saved ship folder holding the files a case names.
import { spawnSync } from "node:child_process";
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

export const REPOSITORY = fileURLToPath(new URL("../../..", import.meta.url));
export const COMMITTED = join(
  REPOSITORY, "UnitTests", "Generation", "Snapshots", "seed-1234.json");
export const STALE = "stale\n";
const RECORD = join(REPOSITORY, "tools", "snapshots", "record.mjs");

export function createWorld(scratch, name, files) {
  const root = join(scratch, name);
  const folder = join(root, "UnitTests", "Generation", "Snapshots");
  mkdirSync(folder, { recursive: true });
  mkdirSync(join(root, "Data"));
  const generator = join("Data", "generator.json");
  copyFileSync(join(REPOSITORY, generator), join(root, generator));
  for (const [file, text] of Object.entries(files)) {
    writeFileSync(join(folder, file), text);
  }
  return { root, folder };
}

export function record(root, extra = []) {
  const args = [RECORD, `--root=${root}`, ...extra];
  const done = spawnSync("node", args, { encoding: "utf8", windowsHide: true });
  return { status: done.status, output: `${done.stdout}${done.stderr}` };
}

export function read(folder, name) {
  return readFileSync(join(folder, name), "utf8");
}

export function brokenProject(scratch) {
  const folder = join(scratch, "broken");
  mkdirSync(folder);
  const sdk = '<Project Sdk="Microsoft.NET.Sdk">';
  const props = "<OutputType>Exe</OutputType><TargetFramework>net8.0";
  writeFileSync(
    join(folder, "Recorder.csproj"),
    `${sdk}<PropertyGroup>${props}</TargetFramework></PropertyGroup>` +
      "</Project>\n",
  );
  writeFileSync(join(folder, "Recorder.cs"), "this is not C#;\n");
  return join(folder, "Recorder.csproj");
}
