// A GitHub expression or a <placeholder> after = holds spaces and stays in
// its word.
const WORD = /(?:\$\{\{.*?\}\}|=<[^>]*>|\S)+/g;

// These words differ between CI and a local run on purpose. CI restores in
// its own step, and only a local run copies the .uid sidecars back.
const LOCAL_WORDS = new Set(["--no-restore", "--copy-sidecars"]);

// CI takes Godot's path from the GODOT variable, scans against the pull
// request's base commit, and writes the report, comment and link that only
// a CI run publishes.
const LOCAL_PREFIXES = [
  "--godot=",
  "--base=",
  "--report=",
  "--comment=",
  "--report-link=",
];

const SCRIPT_COMMAND = /^(?:\$\w+\s*=\s*)?((?:dotnet|node|go)\s.*)$/;
// Where one command on a script line ends and the next may start.
const NEXT_COMMAND = /\s(?:&&|\|\|?|;)\s*/;
const REDIRECT = /\s\d?>/;
const WRAPPER = /^node tools\/ci\/retry-known-flake\.mjs .*? -- /;

// Commands that only prepare a job or publish its result.
const SETUP = [
  "dotnet restore ",
  "node .dod-guard/packages/quality-guard/skills/quality-refactor/" +
    "scripts/quality-pr-gate-comment.mjs ",
];

const isShared = (word) =>
  !LOCAL_WORDS.has(word) &&
  !LOCAL_PREFIXES.some((prefix) => word.startsWith(prefix));

export function commandKey(command) {
  const words = command.match(WORD) ?? [];
  return words.filter(isShared).sort().join(" ");
}

function scriptLines(script) {
  return script.join("\n").replace(/ \\\n/g, " ").split("\n");
}

// A line that starts with a command may chain or pipe into more of them, and
// each one is compared on its own.
function lineCommands(line) {
  if (!SCRIPT_COMMAND.test(line)) return [];
  return line.split(NEXT_COMMAND).flatMap((part) => {
    const command = part.match(SCRIPT_COMMAND)?.[1];
    return command ? [command.split(REDIRECT)[0]] : [];
  });
}

function scriptCommands(step) {
  const found = scriptLines(step.script).flatMap(lineCommands);
  if (found.length > 0) return found;
  // The download step is shell only: it fetches the engine CI runs.
  return step.name === "Download Godot .NET" ? [] : undefined;
}

const isSetup = (command) =>
  !/&&|;|\|/.test(command) &&
  SETUP.some((start) => command.startsWith(start));

export function stepCommands(step) {
  const commands = step.run ? [step.run] : scriptCommands(step);
  return commands
    ?.map((command) => command.replace(WRAPPER, ""))
    .filter((command) => !isSetup(command));
}
