using System.Collections.Generic;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>Stands in for a <c>gh</c> command that fails on every call with the same error, so no issue is filed.</summary>
public sealed class FailingGh(GitHubCliException failure) : IGitHubCli
{
    public string Run(IReadOnlyList<string> arguments, string input = "") => throw failure;
}
