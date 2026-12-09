using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Feedback;

/// <summary>Runs the machine's own <c>gh</c> command, so the game holds no GitHub login of its own.</summary>
public sealed class GitHubCli : IGitHubCli
{
    public string Run(IReadOnlyList<string> arguments)
    {
        using var gh = Start(arguments);
        var error = gh.StandardError.ReadToEndAsync();
        var output = gh.StandardOutput.ReadToEnd();
        gh.WaitForExit();
        return gh.ExitCode == 0 ? output : throw new GitHubCliException(gh.ExitCode, error.Result);
    }

    private static Process Start(IReadOnlyList<string> arguments)
    {
        var start = new ProcessStartInfo("gh", arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        try
        {
            return Process.Start(start)!;
        }
        catch (Win32Exception failure)
        {
            // 1 is gh's exit code for a general failure. The system's own number could read as another gh code.
            var cause = new Win32Exception(failure.NativeErrorCode).Message;
            throw new GitHubCliException(1, $"gh did not start: {cause}");
        }
    }
}
