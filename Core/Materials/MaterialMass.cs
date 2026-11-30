namespace WriteOff.Core.Materials;

/// <summary>How much of one material a part holds.</summary>
public sealed record MaterialMass
{
    public required Material Material { get; init; }

    /// <summary>The mass, in kilograms.</summary>
    public required double Mass { get; init; }
}
