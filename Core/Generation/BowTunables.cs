using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// How a maker rakes its hull's bow: one taper from the bridge's aft wall to a blunt tip, whose width is the share that
/// the nose's single ring gives. The roof stays nearly level and the floor rises, so the bow carries a raked chin.
/// </summary>
public sealed record BowTunables
{
    /// <summary>The tip's height as a share of the height the skin has where the taper starts.</summary>
    public required float Height { get; init; }

    /// <summary>The share of the lost height that comes off the roof. The rest comes off the floor.</summary>
    public required float Roof { get; init; }

    internal IEnumerable<string> Problems(string name, SkinTunables skin) =>
        TuningChecks.Positive($"{name}.height", Height)
            .Concat(Height <= 1 ? [] : [$"{name}.height must be 1 or less"])
            .Concat(Roof is >= 0 and < 1 ? [] : [$"{name}.roof must be 0 or more and under 1"])
            .Concat(skin.Nose.Count == 1 ? [] : [$"{name} needs a nose of one ring, the tip"]);
}
