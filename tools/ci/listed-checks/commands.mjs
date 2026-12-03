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
const AFTER_COMMAND = /\s(?:\d?>|\||;|&&)/;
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

function scriptCommands(step) {
  const found = scriptLines(step.script).flatMap((line) => {
    const command = line.match(SCRIPT_COMMAND)?.[1];
    return command ? [command.split(AFTER_COMMAND)[0]] : [];
  });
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
