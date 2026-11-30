using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// What the parts rack takes: an intact part of a kind it lists, on its own, drained, and never cut by the lance.
/// </summary>
public sealed record RackRule
{
    /// <summary>The kinds of part the rack takes.</summary>
    public required IReadOnlyList<PartKind> Kinds { get; init; }

    /// <summary>Why the rack refuses <paramref name="piece"/>, or null when it takes it.</summary>
    public string? Refusal(Piece piece)
    {
        var part = piece.Parts[0];
        if (piece.Parts.Count > 1)
        {
            return $"{piece.Name} is still joined to {Wording.Counted(piece.Parts.Count - 1, "part")}";
        }

        if (!Kinds.Contains(part.Kind))
        {
            return $"{piece.Name} is a {Wording.Words(part.Kind)}, which the rack does not take";
        }

        // ASSUMPTION: a part the lance cut free is scorched, so the rack does not count it as intact.
        var held = part.Fluids.Select(entry => Wording.Invariant($"{entry.Mass:0} kg {entry.Fluid.Name}"));
        return part.Fluids.Count > 0 ? $"{piece.Name} still holds {string.Join(" and ", held)}; drain it first"
            : part.Slag > 0 ? $"{piece.Name} is scorched by the lance"
            : null;
    }

    internal IEnumerable<string> Problems() =>
        Kinds.Count == 0 ? ["parts_rack.kinds must list at least one kind of part"] : [];
}
