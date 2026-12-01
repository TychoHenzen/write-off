namespace WriteOff.Core.Feedback;

/// <summary>One feedback report: what the player wrote, and the scene it was written in.</summary>
public sealed record FeedbackReport
{
    /// <summary>The file in the report's folder that holds the report as Markdown.</summary>
    public const string ReportFile = "report.md";

    /// <summary>The file in the report's folder that holds the last frame, when the renderer gave one.</summary>
    public const string ScreenshotFile = "screenshot.png";

    /// <summary>The player's words, as typed.</summary>
    public required string Text { get; init; }

    public required FeedbackScene Scene { get; init; }

    /// <summary>Whether the report's folder holds <see cref="ScreenshotFile"/>.</summary>
    public required bool HasScreenshot { get; init; }

    /// <summary>The newest lines of the game's log, oldest first.</summary>
    public required IReadOnlyList<string> Log { get; init; }
}
