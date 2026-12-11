using WriteOff.Core.Tuning;

namespace WriteOff.Core.Scanning;

/// <summary>How far the long-range scan reaches and how closely it reads, from <c>Data/scanning.json</c>.</summary>
public sealed record LongRangeTunables
{
    private const string Name = "long_range";

    /// <summary>How far away a wreck can be for the scan to read it, in metres.</summary>
    public required float Reach { get; init; }

    /// <summary>How far off the line of sight a wreck can be for the scan to pick it, in radians.</summary>
    public required float Cone { get; init; }

    /// <summary>How closely the scan reads mass, in kg.</summary>
    public required ReadingTunables Mass { get; init; }

    /// <summary>How closely the scan reads the silhouette's length, in metres.</summary>
    public required ReadingTunables Length { get; init; }

    /// <summary>How closely the scan reads the silhouette's width, in metres.</summary>
    public required ReadingTunables Width { get; init; }

    /// <summary>How finely the scan draws the silhouette.</summary>
    public required OutlineTunables Outline { get; init; }

    /// <summary>How closely the scan reads age, in years.</summary>
    public required ReadingTunables Age { get; init; }

    /// <summary>How closely the scan reads the power signature, in kilowatts.</summary>
    public required ReadingTunables Power { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive($"{Name}.reach", Reach)
            .Concat(TuningChecks.Positive($"{Name}.cone", Cone))
            .Concat(Mass.Problems($"{Name}.mass"))
            .Concat(Length.Problems($"{Name}.length"))
            .Concat(Width.Problems($"{Name}.width"))
            .Concat(Outline.Problems($"{Name}.outline"))
            .Concat(Age.Problems($"{Name}.age"))
            .Concat(Power.Problems($"{Name}.power"));
}
