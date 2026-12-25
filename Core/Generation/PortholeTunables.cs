using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The portholes along one deck of cabins: a round window every so far, on each side of the hull.</summary>
public sealed record PortholeTunables
{
    /// <summary>The radius of a window, in metres.</summary>
    public required float Radius { get; init; }

    /// <summary>How many windows there are on each side of the module.</summary>
    public required int Count { get; init; }

    /// <summary>How much of the module's length the row takes, above 0 and up to 1.</summary>
    public required float SpanShare { get; init; }

    /// <summary>How far above the hull's middle line the row runs, in metres.</summary>
    public required float Lift { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.radius", Radius)
            .Concat(Count > 0 ? [] : [$"{name}.count must be above 0"])
            .Concat(TuningChecks.Positive($"{name}.span_share", SpanShare))
            .Concat(SpanShare <= 1 ? [] : [$"{name}.span_share must be at most 1"]);
}
