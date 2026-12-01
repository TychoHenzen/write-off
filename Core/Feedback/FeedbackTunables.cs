using WriteOff.Core.Tuning;

namespace WriteOff.Core.Feedback;

/// <summary>Where the feedback form saves its reports, read from <c>Data/feedback.json</c>.</summary>
public sealed record FeedbackTunables : ITunables
{
    private const string UserFolder = "user://";

    /// <summary>
    /// The folder that holds one folder per report. It must be under <c>user://</c>, the one place a shipped
    /// game may write.
    /// </summary>
    public required string Folder { get; init; }

    public IEnumerable<string> Problems()
    {
        if (!Folder.StartsWith(UserFolder, StringComparison.Ordinal))
        {
            yield return $"folder must start with {UserFolder}, was {Folder}";
        }
    }
}
