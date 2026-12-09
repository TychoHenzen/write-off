namespace WriteOff.Core.Feedback;

/// <summary>How filing a report as a GitHub issue went.</summary>
/// <param name="Address">The new issue's address, or null when none was filed.</param>
/// <param name="Problem">Why no issue was filed, or null when one was.</param>
public sealed record FeedbackFiling(string? Address, string? Problem)
{
    /// <summary>The line that tells the player how filing the report saved in the folder went.</summary>
    public string Notice(string folder) =>
        Problem is null ? FeedbackIssue.FiledNotice(folder, Address!) : FeedbackIssue.UnfiledNotice(folder, Problem);
}
