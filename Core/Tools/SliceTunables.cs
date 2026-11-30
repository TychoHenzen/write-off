using WriteOff.Core.Tuning;

namespace WriteOff.Core.Tools;

/// <summary>How the cutter slices a plate in two.</summary>
public sealed record SliceTunables
{
    /// <summary>Seconds per metre of cut in precision mode.</summary>
    public required float Precision { get; init; }

    /// <summary>Seconds per metre of cut in lance mode.</summary>
    public required float Lance { get; init; }

    /// <summary>The smallest half a slice may leave, in square metres. A thinner sliver cannot be cut off.</summary>
    public required double MinArea { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("cutter.slice.precision", Precision)
            .Concat(TuningChecks.Positive("cutter.slice.lance", Lance))
            .Concat(TuningChecks.Positive("cutter.slice.min_area", MinArea));
}
