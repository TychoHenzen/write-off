namespace WriteOff.Core.Feedback;

/// <summary>A <c>gh</c> command that failed, with what it printed about it.</summary>
public sealed class GitHubCliException(int exitCode, string message) : Exception(message)
{
    // The exit code gh documents for a command that needs a login.
    private const int NoLoginExitCode = 4;

    // Not one of gh's codes, because a gh that never ran gave none.
    private const int NotStartedExitCode = -1;

    // What gh prints when it cannot reach GitHub. "Could not resolve host" is spelled out in full, because GitHub's
    // own refusals say "Could not resolve to a Repository".
    private static readonly string[] NoNetworkSigns =
    [
        "error connecting to", "dial tcp", "connectex", "proxyconnect", "no such host", "timeout",
        "could not resolve host",
    ];

    /// <summary>What went wrong, in words for the player and never in gh's own.</summary>
    public string Reason => exitCode switch
    {
        NoLoginExitCode => "no GitHub login on this machine",
        NotStartedExitCode => "the GitHub command-line tool (gh) is not installed",
        _ when SaysNoNetwork => "no network connection",
        _ => $"GitHub refused the request (gh exit {exitCode})",
    };

    private bool SaysNoNetwork =>
        NoNetworkSigns.Any(sign => Message.Contains(sign, StringComparison.OrdinalIgnoreCase));

    /// <summary>The failure of a <c>gh</c> that did not start.</summary>
    // ASSUMPTION: a gh that cannot start is not installed, which is the usual cause on a player's machine.
    public static GitHubCliException NotStarted(string cause) => new(NotStartedExitCode, $"gh did not start: {cause}");
}
