// Runs watch.mjs against small Node scripts that stand in for Godot, and
// checks what verdict.mjs makes of a run.
// Usage: node tools/godot-stress/watch.test.mjs
import assert from "node:assert/strict";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { SCRIPT_LOST, verdict } from "./verdict.mjs";
import { watch } from "./watch.mjs";

async function runScript(script) {
  const lines = [];
  const args = ["-e", script];
  const spec = { command: process.execPath, args, pattern: SCRIPT_LOST };
  const result = await watch(spec, (line) => lines.push(line));
  return { result, lines };
}

async function watch_ErrorLineThenHang_StopsAtTheLine() {
  const line = "ERROR: Cannot instantiate C# script x";
  const print = `console.error(${JSON.stringify(line)});`;
  const hang = "setTimeout(() => {}, 20000);";
  const { result, lines } = await runScript(`${print} ${hang}`);
  assert.equal(result.matched, line);
  assert.notEqual(result.status, 0);
  assert.deepEqual(lines, [line]);
}

async function watch_CleanRun_PassesLinesAndStatus() {
  const printed = ["| Pieces | Awake |", "| 58 | 58 |"];
  const script = `for (const l of ${JSON.stringify(printed)}) console.log(l);`;
  const { result, lines } = await runScript(script);
  assert.deepEqual(lines, printed);
  assert.equal(result.matched, null);
  assert.equal(result.status, 0);
}

async function watch_FailingStatus_ReportsIt() {
  const { result } = await runScript('console.log("boom"); process.exit(3);');
  assert.equal(result.status, 3);
  assert.equal(result.matched, null);
}

async function watch_LastLineWithoutNewline_IsStillRead() {
  const line = "ERROR: Cannot instantiate C# script";
  const script = `process.stdout.write(${JSON.stringify(line)});`;
  const { result } = await runScript(script);
  assert.equal(result.matched, line);
}

async function watch_MissingCommand_Rejects() {
  const command = join(tmpdir(), "no-such-watch-command");
  const spec = { command, args: [], pattern: SCRIPT_LOST };
  await assert.rejects(
    watch(spec, () => {}),
    /ENOENT/,
  );
}

function verdict_ScriptLost_FailsAndNamesTheBuild() {
  const matched = "ERROR: Cannot instantiate C# script";
  const { code, message } = verdict({ status: 0, matched });
  assert.equal(code, 1);
  assert.match(message, /dotnet build WriteOff\.csproj/);
}

function verdict_NoMatch_KeepsGodotsStatus() {
  const clean = verdict({ status: 0, matched: null });
  const failed = verdict({ status: 3, matched: null });
  assert.deepEqual(clean, { code: 0, message: null });
  assert.deepEqual(failed, { code: 3, message: null });
}

function verdict_NoStatus_Fails() {
  assert.equal(verdict({ status: null, matched: null }).code, 1);
}

await watch_ErrorLineThenHang_StopsAtTheLine();
await watch_CleanRun_PassesLinesAndStatus();
await watch_FailingStatus_ReportsIt();
await watch_LastLineWithoutNewline_IsStillRead();
await watch_MissingCommand_Rejects();
verdict_ScriptLost_FailsAndNamesTheBuild();
verdict_NoMatch_KeepsGodotsStatus();
verdict_NoStatus_Fails();
console.log("watch fixture passed");
