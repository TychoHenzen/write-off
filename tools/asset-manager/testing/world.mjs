import { spawnSync } from "node:child_process";
import { copyFileSync, cpSync, mkdirSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { git, write } from "./repo.mjs";

const toolDir = resolve(dirname(fileURLToPath(import.meta.url)), "..");

export function createWorld(scratch) {
  const fork = join(scratch, "fork");
  const project = join(scratch, "project");
  mkdirSync(fork);
  mkdirSync(project);
  git(fork, "init", "-q", "-b", "main");
  git(fork, "remote", "add", "origin",
    "https://example.invalid/Asset-Manager.git");
  git(project, "init", "-q", "-b", "main");
  write(project, "README.md", "project\n");
  const target = join(project, "tools/asset-manager");
  mkdirSync(target, { recursive: true });
  copyFileSync(join(toolDir, "sync.mjs"), join(target, "sync.mjs"));
  cpSync(join(toolDir, "sync"), join(target, "sync"), { recursive: true });
  git(project, "add", "-A");
  git(project, "commit", "-q", "-m", "project");
  return { fork, project };
}

export function runSync(world) {
  const script = join(world.project, "tools/asset-manager/sync.mjs");
  const run = spawnSync(process.execPath, [script, `--source=${world.fork}`],
    { encoding: "utf8", windowsHide: true });
  return { status: run.status, output: run.stdout + run.stderr };
}
