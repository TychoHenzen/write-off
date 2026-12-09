using WriteOff.Core.Feedback;

namespace WriteOff.UnitTests.Support;

/// <summary>Stands in for a <c>gh</c> command that fails on every call with the same error.</summary>
internal sealed class FailingGitHub(Exception failure) : IGitHubCli
{
    public string Run(IReadOnlyList<string> arguments, string input = "") => throw failure;
}
