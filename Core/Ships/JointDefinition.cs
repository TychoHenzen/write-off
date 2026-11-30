using System.Numerics;

namespace WriteOff.Core.Ships;

/// <summary>One joint as a ship file writes it. Joints are numbered in file order, from 0.</summary>
public sealed record JointDefinition
{
    public required JointKind Kind { get; init; }

    /// <summary>The id of one part the joint holds.</summary>
    public required string A { get; init; }

    /// <summary>The id of the other part the joint holds.</summary>
    public required string B { get; init; }

    /// <summary>Where the joint sits, in metres in the ship's frame.</summary>
    public required Vector3 At { get; init; }

    internal IEnumerable<string> Problems(int number, IReadOnlySet<string> parts)
    {
        var unknown = new[] { A, B }.Where(end => !parts.Contains(end)).Distinct();
        var itself = A == B ? [$"joint {number} joins {A} to itself"] : Array.Empty<string>();
        return unknown.Select(end => $"joint {number} names unknown part {end}").Concat(itself);
    }
}
