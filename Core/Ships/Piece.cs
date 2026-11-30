using System.Numerics;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>Parts held together by joints, which move as one body once they float free.</summary>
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
    }

    /// <summary>The piece's parts, in id order.</summary>
    public IReadOnlyList<Part> Parts { get; }

    /// <summary>The piece's name for readouts: its heaviest part's id. Of two equal ones, the first by id.</summary>
    public string Name =>
        // ASSUMPTION: the design names no pieces, and the heaviest part is what a player sees first.
        Parts.MaxBy(part => part.Mass)!.Id.Value;

    /// <summary>The piece's mass in kg, slag and fluids included.</summary>
    public double Mass => Parts.Sum(part => part.Mass);

    /// <summary>The centre of mass, in metres in the ship's frame. Each part's mass sits at its centroid.</summary>
    public Vector3 CenterOfMass =>
        Parts.Aggregate(Vector3.Zero, (sum, part) => sum + (part.Shape.Centroid * (float)part.Mass)) / (float)Mass;

    /// <summary>What the piece is made of, with its slag and fluids as contamination.</summary>
    public Assay Assay => Assay.Of(Parts.SelectMany(part => part.Composition), Parts.Sum(part => part.Contamination));

    /// <summary>The fluids the piece's parts hold, part by part in id order.</summary>
    public IReadOnlyList<FluidMass> Fluids => Parts.SelectMany(part => part.Fluids).ToList();
}
