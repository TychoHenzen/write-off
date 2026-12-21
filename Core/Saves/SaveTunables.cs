using WriteOff.Core.Tuning;

namespace WriteOff.Core.Saves;

/// <summary>Where saves are kept and how long a notice about them shows, from <c>Data/saves.json</c>.</summary>
public sealed record SaveTunables : ITunables
{
    private const string UserFolder = "user://";

    /// <summary>The folder of the saves, a folder of Godot's user data.</summary>
    public required string Folder { get; init; }

    public required double NoticeSeconds { get; init; }

    public IEnumerable<string> Problems()
    {
        var problems = TuningChecks.Positive("notice_seconds", NoticeSeconds);
        return Folder.StartsWith(UserFolder, StringComparison.Ordinal) && Folder.Length > UserFolder.Length
            ? problems
            : problems.Append($"folder must be a folder under {UserFolder}, was {Folder}");
    }
}
