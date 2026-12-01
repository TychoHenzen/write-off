namespace WriteOff.Core.Feedback;

/// <summary>Picks the newest lines out of the text of a log file.</summary>
public static class RecentLog
{
    /// <summary>
    /// The last <paramref name="count"/> lines of <paramref name="log"/> that hold any text, oldest first. Lines may
    /// end in LF or CRLF.
    /// </summary>
    public static IReadOnlyList<string> Tail(string log, int count) =>
        log.Split('\n')
            .Select(line => line.TrimEnd('\r'))
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .TakeLast(count)
            .ToList();
}
