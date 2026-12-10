namespace WriteOff.Core.Feedback;

/// <summary>How filing a report as a GitHub issue went: either the new issue's address or why none was filed.</summary>
public sealed record FeedbackFiling
{
    private FeedbackFiling(string? address, string? problem)
    {
        Address = address;
        Problem = problem;
    }

    /// <summary>The new issue's address, or null when none was filed.</summary>
    public string? Address { get; }

    /// <summary>Why no issue was filed, or null when one was.</summary>
    public string? Problem { get; }

    /// <summary>Why the filed issue could not be set to Backlog on the board, or null.</summary>
    public string? BoardProblem { get; private init; }

    /// <summary>A report that became the issue at the address.</summary>
    public static FeedbackFiling Filed(string address, string? boardProblem) =>
        new(address, problem: null) { BoardProblem = boardProblem };

    /// <summary>A report that became no issue, for the reason given.</summary>
    public static FeedbackFiling Unfiled(string problem) => new(address: null, problem);

    /// <summary>The line that tells the player how filing the report saved in the folder went.</summary>
    public string Notice(string folder) =>
        Problem is null ? FeedbackIssue.FiledNotice(folder, Address!) : FeedbackIssue.UnfiledNotice(folder, Problem);
}
