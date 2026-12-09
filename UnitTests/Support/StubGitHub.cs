using WriteOff.Core.Feedback;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// Stands in for the <c>gh</c> command: records every call, and answers each with the reply given for its first
/// argument, or nothing. A call whose first argument is <paramref name="failing"/> fails instead.
/// </summary>
internal sealed class StubGitHub(IReadOnlyDictionary<string, string> replies, string failing = "") : IGitHubCli
{
    private readonly List<IReadOnlyList<string>> _calls = [];
    private readonly Dictionary<string, string> _inputs = [];

    /// <summary>The arguments of every call, oldest first.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Calls => _calls;

    /// <summary>What the last call with that first argument got on its standard input.</summary>
    public string InputOf(string command) => _inputs[command];

    public string Run(IReadOnlyList<string> arguments, string input = "")
    {
        _calls.Add(arguments);
        _inputs[arguments[0]] = input;
        return arguments[0] == failing
            ? throw new GitHubCliException(1, "HTTP 502: Bad Gateway")
            : replies.GetValueOrDefault(arguments[0], string.Empty);
    }
}
