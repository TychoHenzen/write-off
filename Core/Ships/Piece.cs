using System.Numerics;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// Parts held together by joints, which move as one body once they float free. Parts never change, so neither does a
/// piece: its totals are worked out once, when it is made, however often the drop points read them.
/// </summary>
public sealed class Piece
{
    /// <exception cref="ArgumentException"><paramref name="parts"/> is empty.</exception>
    public Piece(IEnumerable<Part> parts)
    {
        Parts = parts.OrderBy(part => part.Id.Value, StringComparer.Ordinal).ToList();
        if (Parts.Count == 0)
        {
            throw new ArgumentException("A piece needs at least one part.", nameof(parts));
        }

        // ASSUMPTION: the design names no pieces, and the heaviest part is what a player sees first.
        Name = Parts.MaxBy(part => part.Mass)!.Id.Value;
        Mass = Parts.Sum(part => part.Mass);
        CenterOfMass = Parts.Aggregate(Vector3.Zero, (sum, part) => sum + (part.Shape.Centroid * (float)part.Mass)) /
            (float)Mass;
        Assay = Assay.Of(Parts.SelectMany(part => part.Composition), Parts.Sum(part => part.Contamination));
        Fluids = Parts.SelectMany(part => part.Fluids).ToList();
    }

    /// <summary>The piece's parts, in id order.</summary>
    public IReadOnlyList<Part> Parts { get; }

    /// <summary>The piece's name for readouts: its heaviest part's id. Of two equal ones, the first by id.</summary>
    public string Name { get; }

    /// <summary>The piece's mass in kg, slag and fluids included.</summary>
    public double Mass { get; }

    /// <summary>The centre of mass, in metres in the ship's frame. Each part's mass sits at its centroid.</summary>
    public Vector3 CenterOfMass { get; }

    /// <summary>What the piece is made of, with its slag and fluids as contamination.</summary>
    public Assay Assay { get; }

    /// <summary>The fluids the piece's parts hold, part by part in id order.</summary>
    public IReadOnlyList<FluidMass> Fluids { get; }
}
