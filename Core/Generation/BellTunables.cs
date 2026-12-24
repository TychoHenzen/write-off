using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>How one maker shapes the engine bells: a narrow throat at the stern that flares to a round exit.</summary>
public sealed record BellTunables
{
    /// <summary>The shortest a bell is, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The shortest a bell is, as a multiple of its exit's diameter.</summary>
    public required float LengthRatio { get; init; }

    /// <summary>The exit's height as a share of the height of the plate that closes the stern.</summary>
    public required float Mouth { get; init; }

    /// <summary>The exit's width as a multiple of the throat's.</summary>
    public required float Flare { get; init; }

    /// <summary>How soon the bell opens: 1 is a straight cone, and more opens near the throat, then runs on.</summary>
    public required float Curve { get; init; }

    /// <summary>How many slabs go round a bell, an even number.</summary>
    public required int Sides { get; init; }

    /// <summary>The fewest sides that read as a round nozzle and not as a faceted rock.</summary>
    public const int FewestSides = 16;

    /// <summary>The least flare that reads as a nozzle and not as a tube.</summary>
    public const float LeastFlare = 1.8f;

    /// <summary>The least ratio of length to exit diameter that reads as a nozzle and not as a stub.</summary>
    public const float LeastLengthRatio = 1.2f;

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.length", Length)
            .Concat(TuningChecks.Positive($"{name}.mouth", Mouth))
            .Concat(Curve >= 1 ? [] : [$"{name}.curve must be 1 or more"])
            .Concat(Flare >= LeastFlare ? [] : [$"{name}.flare must be 1.8 or more"])
            .Concat(LengthRatio >= LeastLengthRatio ? [] : [$"{name}.length_ratio must be 1.2 or more"])
            .Concat(SidesProblems(name));

    private IEnumerable<string> SidesProblems(string name) =>
        Sides >= FewestSides && Sides % 2 == 0
            ? []
            : [$"{name}.sides must be an even number of {FewestSides} or more"];
}
