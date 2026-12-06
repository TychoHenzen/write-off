# Runs HOSTED_PROGRAM in this script's console, waits for the FAKE_BUSY file,
# then raises a real Ctrl+C there, as a person at the terminal does. It exits
# with the program's exit code. Exit 90 says the program ended before it was
# busy, and 91 that Ctrl+C could not be raised.
$ErrorActionPreference = 'Stop'
Add-Type -Namespace Fixture -Name Console -MemberDefinition @'
[DllImport("kernel32.dll")]
public static extern bool SetConsoleCtrlHandler(System.IntPtr to, bool add);
[DllImport("kernel32.dll")]
public static extern bool GenerateConsoleCtrlEvent(uint code, uint group);
'@
$start = New-Object System.Diagnostics.ProcessStartInfo
$start.FileName = $env:HOSTED_PROGRAM
$start.Arguments = $env:HOSTED_ARGUMENTS
$start.UseShellExecute = $false
$none = [System.IntPtr]::Zero
# A tool or a service can start this script with Ctrl+C switched off, and the
# program would inherit that.
[void][Fixture.Console]::SetConsoleCtrlHandler($none, $false)
$program = [System.Diagnostics.Process]::Start($start)
# From here on this script ignores the Ctrl+C that it raises itself.
[void][Fixture.Console]::SetConsoleCtrlHandler($none, $true)
while (-not (Test-Path $env:FAKE_BUSY)) {
    if ($program.HasExited) { exit 90 }
    Start-Sleep -Milliseconds 50
}
if (-not [Fixture.Console]::GenerateConsoleCtrlEvent(0, 0)) { exit 91 }
$program.WaitForExit()
exit $program.ExitCode
