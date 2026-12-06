// Starts smoke.mjs and presses Ctrl+C once the FAKE_BUSY file shows that a
// stand-in tool is busy.
import { spawn } from "node:child_process";
import { once } from "node:events";
import { existsSync } from "node:fs";
import { text } from "node:stream/consumers";
import { setTimeout as pause } from "node:timers/promises";
import { fileURLToPath } from "node:url";

const HOST = fileURLToPath(new URL("./ctrl-c-host.ps1", import.meta.url));
const POWERSHELL = ["-NoProfile", "-NonInteractive"];
POWERSHELL.push("-ExecutionPolicy", "Bypass", "-File", HOST);

// On Windows a script can only raise Ctrl+C on its own console, so a
// PowerShell host starts the run in a hidden console and raises it there.
function startHosted({ args, options }) {
  const quoted = args.map((arg) => `"${arg}"`).join(" ");
  const hosted = { HOSTED_PROGRAM: process.execPath, HOSTED_ARGUMENTS: quoted };
  const env = { ...options.env, ...hosted };
  const spawned = { ...options, env, windowsHide: true };
  return spawn("powershell", POWERSHELL, spawned);
}

async function pressWhenBusy(child, busy) {
  while (!existsSync(busy) && child.exitCode === null) await pause(50);
  child.kill("SIGINT");
}

function startSignalled({ args, options }) {
  const child = spawn(process.execPath, args, options);
  pressWhenBusy(child, options.env.FAKE_BUSY);
  return child;
}

export async function interrupted(call) {
  const start = process.platform === "win32" ? startHosted : startSignalled;
  const child = start(call);
  const [stdout, stderr, [status]] = await Promise.all([
    text(child.stdout),
    text(child.stderr),
    once(child, "close"),
  ]);
  return { status, stdout, stderr };
}
