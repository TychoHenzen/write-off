namespace WriteOff.Core.Generation;

/// <summary>A ship that <see cref="ShipGenerator"/> made from a seed. Its modules are listed front to back.</summary>
public sealed record GeneratedShip(ShipStats Stats, IReadOnlyList<ShipModule> Modules, IReadOnlyList<ShipLine> Lines)
{
    /// <summary>The ship's breakers and valves.</summary>
    public required IReadOnlyList<ShipFitting> Fittings { get; init; }
}
