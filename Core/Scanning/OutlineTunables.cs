using WriteOff.Core.Tuning;

namespace WriteOff.Core.Scanning;

/// <summary>How finely the long-range scan draws a wreck's silhouette, read from <c>Data/scanning.json</c>.</summary>
public sealed record OutlineTunables
{
    /// <summary>The side of one cell of the drawing, in metres.</summary>
    public required float Cell { get; init; }

    /// <summary>
    /// How far the wreck's true edge may lie from the edge the drawing shows for sure, in metres. The drawing rounds it
    /// to whole cells, and to no less than one.
    /// </summary>
    public required float Blur { get; init; }

    /// <summary>The blur in whole cells.</summary>
    public int BlurCells => Math.Max(1, (int)MathF.Round(Blur / Cell));

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.cell", Cell).Concat(TuningChecks.Positive($"{name}.blur", Blur));
}
