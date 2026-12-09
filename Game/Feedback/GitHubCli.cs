using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Feedback;

/// <summary>Runs the machine's own <c>gh</c> command, so the game holds no GitHub login of its own.</summary>
public sealed class GitHubCli(string command = "gh") : IGitHubCli
{
    public string Run(IReadOnlyList<string> arguments, string input = "")
    {
        using var gh = Start(arguments);
        var error = gh.StandardError.ReadToEndAsync();
        Give(gh, input);
        var output = gh.StandardOutput.ReadToEnd();
        gh.WaitForExit();
        return gh.ExitCode == 0 ? output : throw new GitHubCliException(gh.ExitCode, error.Result);
    }

    private static void Give(Process gh, string input)
    {
        try
        {
            gh.StandardInput.Write(input);
            gh.StandardInput.Close();
        }
        catch (IOException)
        {
            // gh gave up before it read all of it, as it does with no login, and its exit code says why.
        }
    }

    private Process Start(IReadOnlyList<string> arguments)
    {
        var start = new ProcessStartInfo(command, arguments)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            // No byte-order mark, which would become the first character of the issue's body.
            StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            CreateNoWindow = true,
        };
        try
        {
            return Process.Start(start)!;
        }
        catch (Win32Exception failure)
        {
            // Not failure.Message, which names the folder the game runs in.
            throw GitHubCliException.NotStarted(new Win32Exception(failure.NativeErrorCode).Message);
        }
    }
}
