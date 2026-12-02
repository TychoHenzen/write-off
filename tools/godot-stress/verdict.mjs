// What a watched stress run means: the line that shows a C# script was lost,
// and the message and exit code the stress command then ends with.
export const SCRIPT_LOST = /Cannot instantiate C# script/;

const STOP_MESSAGE = [
  "Stopped Godot: a C# script did not load, so the stress scene would",
  "never end. Godot loads the Debug build, not the Release build of the",
  "solution. Drop --no-build, or run dotnet build WriteOff.csproj first.",
].join(" ");

// A matched line fails the run whatever status the stopped Godot left.
export function verdict(result) {
  if (result.matched !== null) return { code: 1, message: STOP_MESSAGE };
  return { code: result.status ?? 1, message: null };
}
