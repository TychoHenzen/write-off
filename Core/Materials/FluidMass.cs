namespace WriteOff.Core.Materials;

/// <summary>How much of one fluid a part holds.</summary>
public sealed record FluidMass
{
    public required Fluid Fluid { get; init; }

    /// <summary>The mass, in kilograms.</summary>
    public required double Mass { get; init; }
}
