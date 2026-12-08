namespace WriteOff.Core.Feedback;

/// <summary>The GitHub issue a feedback report is filed as.</summary>
public static class FeedbackIssue
{
    /// <summary>The issue's title, which carries the player's words.</summary>
    public static string Title(FeedbackReport report) => $"Feedback: {report.Text}";
}
