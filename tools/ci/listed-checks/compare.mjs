import { commandKey, stepCommands } from "./commands.mjs";

// Actions a local run has no need to repeat: they fetch the sources and
// tools, or keep a run's files.
const IMPLIED_ACTIONS = new Set([
  "actions/checkout",
  "actions/setup-dotnet",
  "actions/setup-go",
  "actions/upload-artifact",
]);

function actionGaps(step, block) {
  const action = step.uses.split("@")[0];
  if (IMPLIED_ACTIONS.has(action) || block.text.includes(action)) return [];
  return [`section 8 does not name the action ${action}`];
}

function commandGaps(step, block) {
  const commands = stepCommands(step);
  if (!commands) {
    return ["its script has no dotnet, node or go line to compare"];
  }
  return commands
    .filter((command) => !block.keys.has(commandKey(command)))
    .map((command) => `section 8 does not give: ${command}`);
}

function stepGaps(step, block) {
  return step.uses ? actionGaps(step, block) : commandGaps(step, block);
}

function jobGaps({ id, steps }, blocks) {
  const block = blocks.get(id);
  if (!block) return [`job \`${id}\` of ci.yml has no block in section 8`];
  return steps.flatMap((step) => {
    // ASSUMPTION: a script step with no name is called by its first line.
    const label = step.name ?? step.uses ?? step.run ?? step.script[0];
    return stepGaps(step, block).map(
      (gap) => `job \`${id}\`, step "${label}": ${gap}`,
    );
  });
}

export function missingItems(jobs, blocks) {
  return jobs.flatMap((job) => jobGaps(job, blocks));
}
