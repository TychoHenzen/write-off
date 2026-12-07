namespace WriteOff.Core.Generation;

/// <summary>The band a ship's value must fall in, and the prices that value is counted at.</summary>
internal sealed record ValueTunables
{
    /// <summary>What a kilogram of each material is worth, in credits.</summary>
    public required IReadOnlyList<MaterialPrice> Prices { get; init; }

    /// <summary>The least a ship may be worth, in credits.</summary>
    public required double MinValue { get; init; }

    /// <summary>The most a ship may be worth, in credits.</summary>
    public required double MaxValue { get; init; }
}
