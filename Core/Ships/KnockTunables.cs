using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>What a hard knock costs a part, read from <c>Data/knocks.json</c>.</summary>
public sealed record KnockTunables : ITunables
{
    /// <summary>How much energy a hit needs to cost a part one point of condition, in joules.</summary>
    public required double JoulesPerPoint { get; init; }

    /// <summary>How much condition one point is: 0.01 is one percent of what the part was worth.</summary>
    public required double Point { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("joules_per_point", JoulesPerPoint)
            .Concat(TuningChecks.Positive("point", Point))
            .Concat(Point <= 1 ? [] : ["point must be at most 1"]);
}
