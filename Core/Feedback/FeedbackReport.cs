namespace WriteOff.Core.Feedback;

/// <summary>One feedback report: what the player wrote, and the scene it was written in.</summary>
public sealed record FeedbackReport
{
    /// <summary>The file in the report's folder that holds the report as Markdown.</summary>
    public const string ReportFile = "report.md";

    /// <summary>The player's words, as typed.</summary>
    public required string Text { get; init; }

    public required FeedbackScene Scene { get; init; }
}
