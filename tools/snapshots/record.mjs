// Writes every saved expected-output file of the unit tests again from the
// code. Run it when a change means to alter what such a file holds. The Archon
// build runs it for that too.
import { spawnSync } from "node:child_process";
import { fileURLToPath } from "node:url";

const project = "tools/snapshots/Recorder.csproj";
const args = ["run", "--project", project, "-c", "Release"];
const run = spawnSync("dotnet", args, {
  cwd: fileURLToPath(new URL("../..", import.meta.url)),
  stdio: "inherit",
  windowsHide: true,
});
process.exit(run.status ?? 1);
