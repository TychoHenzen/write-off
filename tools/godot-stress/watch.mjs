// Runs a command, passes its output on line by line, and kills it at the
// first line that matches a pattern. It exists for Godot: a C# script that did
// not load never ends on its own, because only the script's _Ready quits.
import { spawn } from "node:child_process";

const LINE_BREAK = /\r?\n/;

function lineReader(onLine) {
  let carried = "";
  return {
    push(chunk) {
      const pieces = `${carried}${chunk}`.split(LINE_BREAK);
      carried = pieces.pop();
      for (const line of pieces) onLine(line);
    },
    flush() {
      if (carried !== "") onLine(carried);
      carried = "";
    },
  };
}

export function watch(spec, onLine) {
  return new Promise((resolve, reject) => {
    const child = spawn(spec.command, spec.args, { windowsHide: true });
    let matched = null;
    const read = (line) => {
      onLine(line);
      if (matched !== null || !spec.pattern.test(line)) return;
      matched = line;
      child.kill();
    };
    const readers = [child.stdout, child.stderr].map((stream) => {
      const reader = lineReader(read);
      stream.setEncoding("utf8").on("data", (chunk) => reader.push(chunk));
      return reader;
    });
    child.on("error", reject);
    child.on("close", (status) => {
      for (const reader of readers) reader.flush();
      resolve({ status, matched });
    });
  });
}
