namespace WriteOff.Core.Ships;

/// <summary>The two halves of a piece that came apart. Both list part ids in order.</summary>
public sealed record PieceSplit
{
    /// <summary>The half that keeps the piece's body.</summary>
    public required IReadOnlyList<PartId> Staying { get; init; }

    /// <summary>The half that gets a body of its own.</summary>
    public required IReadOnlyList<PartId> Leaving { get; init; }

    /// <summary>
    /// How <paramref name="a"/> and <paramref name="b"/> came apart, or null when they are still one piece. The half
    /// holding the keel stays in the jaws; otherwise the heavier half keeps the body, and of two equal halves the one
    /// with the first part id does.
    /// </summary>
    public static PieceSplit? Between(StructureGraph graph, PartId a, PartId b)
    {
        var first = graph.PieceOf(a);
        if (first.Parts.Any(part => part.Id == b))
        {
            return null;
        }

        var second = graph.PieceOf(b);
        return Keeps(graph.Keel, first, second)
            ? new PieceSplit { Staying = Ids(first), Leaving = Ids(second) }
            : new PieceSplit { Staying = Ids(second), Leaving = Ids(first) };
    }

    private static bool Keeps(PartId keel, Piece a, Piece b)
    {
        if (a.Parts.Concat(b.Parts).Any(part => part.Id == keel))
        {
            return a.Parts.Any(part => part.Id == keel);
        }

        var firstId = string.CompareOrdinal(a.Parts[0].Id.Value, b.Parts[0].Id.Value) < 0;
        return a.Mass != b.Mass ? a.Mass > b.Mass : firstId;
    }

    private static List<PartId> Ids(Piece piece) => piece.Parts.Select(part => part.Id).ToList();
}
