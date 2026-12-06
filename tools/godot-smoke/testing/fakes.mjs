// The smoke fixture preloads this into smoke.mjs. It sends the dotnet and
// godot commands to tool.mjs, and FAKE_COPY_ERROR makes the copy of the
// project fail partway with that message.
import childProcess from "node:child_process";
import fs from "node:fs";
import { syncBuiltinESMExports } from "node:module";
import { fileURLToPath } from "node:url";

const TOOL = fileURLToPath(new URL("./tool.mjs", import.meta.url));
const FAKED = new Set(["dotnet", "godot"]);
const { spawn } = childProcess;
const { cpSync } = fs;

childProcess.spawn = (command, args, options) => {
  if (!FAKED.has(command)) return spawn(command, args, options);
  return spawn(process.execPath, [TOOL, command, ...args], options);
};

fs.cpSync = (from, to, options) => {
  const message = process.env.FAKE_COPY_ERROR;
  if (!message) return cpSync(from, to, options);
  let seen = 0;
  const filter = (path) => {
    seen += 1;
    if (seen > 3) throw new Error(message);
    return options.filter(path);
  };
  return cpSync(from, to, { ...options, filter });
};

syncBuiltinESMExports();
