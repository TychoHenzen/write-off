using WriteOff.Core.Tuning;

namespace WriteOff.Core.Grappling;

/// <summary>The grapple's numbers, read from <c>Data/grapple.json</c>.</summary>
public sealed record GrappleTunables : ITunables
{
    /// <summary>How far the hook flies, and the longest the tether pays out, in metres.</summary>
    public required float Range { get; init; }

    /// <summary>The shortest the reel takes the tether in to, in metres.</summary>
    public required float MinLength { get; init; }

    /// <summary>How much one notch of the reel takes in or pays out, in metres.</summary>
    public required float ReelStep { get; init; }

    /// <summary>The strongest pull the tether gives, in newtons.</summary>
    public required float MaxPull { get; init; }

    /// <summary>The slowest the full pull may speed up a piece, in m/s^2. It sets <see cref="MaxMass"/>.</summary>
    public required float MinAcceleration { get; init; }

    /// <summary>How fast the tether springs back to its length, in swings a second.</summary>
    public required float Frequency { get; init; }

    /// <summary>How hard the tether damps a swing: at 1 it settles without overshoot, below 1 it bounces.</summary>
    public required float DampingRatio { get; init; }

    /// <summary>The speed a throw gives a light piece, in m/s.</summary>
    public required float ThrowSpeed { get; init; }

    /// <summary>The most push a throw has, in newton seconds, so a heavy piece leaves slower.</summary>
    public required float ThrowImpulse { get; init; }

    /// <summary>How long a pull tears one joint out of a part it holds, in seconds.</summary>
    public required float TearSeconds { get; init; }

    /// <summary>What tearing one joint costs the part, as a share of full condition: 0.2 is 20 points.</summary>
    public required double TearCondition { get; init; }

    /// <summary>
    /// The heaviest piece the grapple moves, in kg: the one the full pull speeds up at <see cref="MinAcceleration"/>.
    /// Lance slag is not counted against it, so a slagged piece may speed up a little slower than that.
    /// </summary>
    public double MaxMass => MaxPull / MinAcceleration;

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("range", Range)
            .Concat(TuningChecks.Positive("min_length", MinLength))
            .Concat(MinLength < Range ? [] : ["min_length must be shorter than range"])
            .Concat(TuningChecks.Positive("reel_step", ReelStep))
            .Concat(TuningChecks.Positive("max_pull", MaxPull))
            .Concat(TuningChecks.Positive("min_acceleration", MinAcceleration))
            .Concat(TuningChecks.Positive("frequency", Frequency))
            .Concat(TuningChecks.Positive("damping_ratio", DampingRatio))
            .Concat(TuningChecks.Positive("throw_speed", ThrowSpeed))
            .Concat(TuningChecks.Positive("throw_impulse", ThrowImpulse))
            .Concat(TuningChecks.Positive("tear_seconds", TearSeconds))
            .Concat(TuningChecks.Positive("tear_condition", TearCondition));
}
