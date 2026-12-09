namespace WriteOff.Core.Feedback;

/// <summary>The <c>gh</c> command, which acts with the GitHub login of the machine it runs on.</summary>
public interface IGitHubCli
{
    /// <summary>
    /// Runs <c>gh</c> with the arguments, gives it the input on its standard input, and returns what it printed.
    /// </summary>
    /// <exception cref="GitHubCliException"><c>gh</c> did not start, or exited with an error.</exception>
    string Run(IReadOnlyList<string> arguments, string input = "");
}
