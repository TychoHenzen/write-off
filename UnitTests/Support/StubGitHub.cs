using WriteOff.Core.Feedback;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// Stands in for the <c>gh</c> command: records every call, and answers each with the reply given for its first
/// argument, or nothing.
/// </summary>
internal sealed class StubGitHub(IReadOnlyDictionary<string, string> replies) : IGitHubCli
{
    private readonly List<IReadOnlyList<string>> _calls = [];

    /// <summary>The arguments of every call, oldest first.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Calls => _calls;

    public string Run(IReadOnlyList<string> arguments)
    {
        _calls.Add(arguments);
        return replies.GetValueOrDefault(arguments[0], string.Empty);
    }
}
