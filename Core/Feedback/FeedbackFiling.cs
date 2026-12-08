namespace WriteOff.Core.Feedback;

/// <summary>How filing a report as a GitHub issue went.</summary>
/// <param name="Problem">Why no issue was filed, or null when one was.</param>
public sealed record FeedbackFiling(string? Problem);
