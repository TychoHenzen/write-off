import { spawn } from "node:child_process";
import { writeFileSync } from "node:fs";

// Like an MSBuild worker node, a child of its own works in the same folder and
// holds the same output pipes.
export function stayBusy() {
  const wait = ["-e", "setTimeout(() => {}, 60000)"];
  const helper = spawn(process.execPath, wait, { stdio: "inherit" });
  helper.on("spawn", () => writeFileSync(process.env.FAKE_BUSY, "busy"));
}

// Out of reach of any stop, and working in the same folder for a few more
// seconds, as a process that is still ending does.
export function linger() {
  const hold = ["-e", "setTimeout(() => {}, 3000)"];
  spawn(process.execPath, hold, { detached: true, stdio: "ignore" }).unref();
}
