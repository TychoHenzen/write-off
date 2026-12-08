namespace WriteOff.Core.Feedback;

/// <summary>A <c>gh</c> command that exited with an error, with what it printed about it.</summary>
public sealed class GitHubCliException(int exitCode, string message) : Exception(message)
{
    public int ExitCode { get; } = exitCode;
}
