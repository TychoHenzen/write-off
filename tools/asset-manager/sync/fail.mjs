export function fail(message) {
  console.error(`sync.mjs: ${message}`);
  process.exit(1);
}
