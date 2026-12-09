namespace WriteOff.Core.Feedback;

/// <summary>A <c>gh</c> command that failed, with what it printed about it.</summary>
public sealed class GitHubCliException(int exitCode, string message) : Exception(message)
{
    // The exit code gh documents for a command that needs a login.
    private const int NoLoginExitCode = 4;

    /// <summary>What went wrong, in words for the player.</summary>
    // ASSUMPTION: for any other failure, such as no network, the first line gh prints says what went wrong.
    public string Reason =>
        exitCode == NoLoginExitCode ? "no GitHub login on this machine" : Message.Trim().Split('\n')[0];
}
