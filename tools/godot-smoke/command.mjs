// Runs a command without blocking Node, so that Node can still act while it is
// busy and can end it partway, and checks how commands ended.
import { spawn, spawnSync } from "node:child_process";
import { once } from "node:events";
import { text } from "node:stream/consumers";

const WINDOWS = process.platform === "win32";

export function checked(call, status, output) {
  if (status === 0) return output;
  const tail = output.slice(-4000);
  throw new Error(`${call.join(" ")} exited with ${status}\n${tail}`);
}

// The AbortSignal that a Ctrl+C fires, with a reason that names what was
// stopped. Without a listener, Ctrl+C ends Node where it stands and the
// project copy stays.
export function ctrlC(what) {
  const stop = new AbortController();
  const reason = new Error(`${what} stopped by Ctrl+C.`);
  process.on("SIGINT", () => stop.abort(reason));
  return stop.signal;
}

// Ends the command and all it started, such as MSBuild's worker nodes: on
// Windows, one left running keeps the folder it works in from being removed.
function killTree(child) {
  if (WINDOWS) {
    const args = ["/pid", String(child.pid), "/t", "/f"];
    spawnSync("taskkill", args, { windowsHide: true });
    return;
  }
  try {
    process.kill(-child.pid, "SIGKILL");
  } catch (error) {
    // ESRCH says the whole group has ended already.
    if (error.code !== "ESRCH") throw error;
  }
}

async function ended(child) {
  const [stdout, stderr, [status]] = await Promise.all([
    text(child.stdout),
    text(child.stderr),
    once(child, "close"),
  ]);
  return { status, output: `${stdout}${stderr}` };
}

// place holds the folder to run in, cwd, and the AbortSignal that ends the
// command, stop. An optional timeoutMs bounds this command independently.
// Once stop has fired, the call throws its reason.
export async function runUntil(command, args, place) {
  const { cwd, stop, timeoutMs } = place;
  stop.throwIfAborted();
  // A process group of its own lets killTree reach all the command started.
  const spawned = { cwd, windowsHide: true, detached: !WINDOWS };
  const child = spawn(command, args, spawned);
  let timedOut = false;
  const deadline = timeoutMs === undefined ? undefined : setTimeout(() => {
    timedOut = true;
    killTree(child);
  }, timeoutMs);
  const end = () => {
    clearTimeout(deadline);
    killTree(child);
  };
  stop.addEventListener("abort", end);
  const result = ended(child).finally(() => {
    clearTimeout(deadline);
    stop.removeEventListener("abort", end);
  });
  const { status, output } = await result;
  stop.throwIfAborted();
  if (timedOut) {
    const tail = output.slice(-4000) || "No command output.";
    const call = [command, ...args].join(" ");
    const seconds = timeoutMs / 1000;
    throw new Error(`${call} timed out after ${seconds}s\n${tail}`);
  }
  return checked([command, ...args], status, output);
}
