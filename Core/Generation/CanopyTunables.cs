using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// How a maker raises a cockpit over the bridge: a low angular block on the roof, with a sloped front and a dark band
/// of windows across its front and sides.
/// </summary>
public sealed record CanopyTunables
{
    /// <summary>The block's width as a share of the skin's width where the block ends.</summary>
    public required float Width { get; init; }

    /// <summary>The block's length as a share of the bridge module's length.</summary>
    public required float Length { get; init; }

    /// <summary>How far the block's roof stands above the roof of the skin at its aft end, in metres.</summary>
    public required float Height { get; init; }

    /// <summary>How many metres along the ship the sloped front takes to rise to the block's roof.</summary>
    public required float Rake { get; init; }

    /// <summary>The share of the block's height above the roof that its window band takes.</summary>
    public required float Window { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.width", Width)
            .Concat(Width <= 1 ? [] : [$"{name}.width must be 1 or less"])
            .Concat(TuningChecks.Positive($"{name}.length", Length))
            .Concat(Length <= 1 ? [] : [$"{name}.length must be 1 or less"])
            .Concat(TuningChecks.Positive($"{name}.height", Height))
            .Concat(TuningChecks.Positive($"{name}.rake", Rake))
            .Concat(TuningChecks.Positive($"{name}.window", Window))
            .Concat(Window < 1 ? [] : [$"{name}.window must be under 1"]);
}
