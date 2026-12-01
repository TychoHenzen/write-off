using WriteOff.Core.Tuning;

namespace WriteOff.Core.Feedback;

/// <summary>
/// Where the feedback form saves its reports and how much of the log they keep, read from <c>Data/feedback.json</c>.
/// </summary>
public sealed record FeedbackTunables : ITunables
{
    private const string UserFolder = "user://";

    /// <summary>
    /// The folder that holds one folder per report. It must be directly under <c>user://</c>, the one place a
    /// shipped game may write, because the writer makes this folder but not any missing folder above it.
    /// </summary>
    public required string Folder { get; init; }

    /// <summary>How many of the newest lines of the game's log a report keeps.</summary>
    public required int LogLines { get; init; }

    /// <summary>How many seconds the line that says where a report was saved stays on screen.</summary>
    public required double NoticeSeconds { get; init; }

    public IEnumerable<string> Problems() =>
        FolderProblems()
            .Concat(TuningChecks.Positive("log_lines", LogLines))
            .Concat(TuningChecks.Positive("notice_seconds", NoticeSeconds));

    private IEnumerable<string> FolderProblems()
    {
        if (!Folder.StartsWith(UserFolder, StringComparison.Ordinal))
        {
            yield return $"folder must start with {UserFolder}, was {Folder}";
            yield break;
        }

        if (Folder[UserFolder.Length..].TrimEnd('/').Contains('/', StringComparison.Ordinal))
        {
            yield return $"folder must be directly under {UserFolder}, was {Folder}";
        }
    }
}
