using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>One edge of the structure graph: a weld, bolt or clip holding two parts together.</summary>
public sealed record Joint
{
    public required JointId Id { get; init; }

    public required JointKind Kind { get; init; }

    public required PartId A { get; init; }

    public required PartId B { get; init; }

    /// <summary>Where the joint sits, in metres in the ship's frame, on the contact between its two parts.</summary>
    public required Vector3 Position { get; init; }

    /// <summary>Whether <paramref name="part"/> is one of the two parts the joint holds together.</summary>
    public bool Holds(PartId part) => part == A || part == B;

    /// <summary>The part across the joint from <paramref name="part"/>.</summary>
    public PartId Other(PartId part) => part == A ? B : A;
}
