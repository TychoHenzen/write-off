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
    public string? Refusal(Piece piece) =>
        PieceChecks.Joined(piece) ?? Sorted(piece.Parts[0]) ?? Unlisted(piece.Parts[0])
        ?? PieceChecks.Holding(piece) ?? Scorched(piece.Parts[0]);

    internal IEnumerable<string> Problems() =>
        Kinds.Count == 0 ? ["parts_rack.kinds must list at least one kind of part"] : [];

    // A bench component keeps the kind of the part it came out of, so its kind cannot tell it apart.
    private static string? Sorted(Part part) =>
        part.StrippedFrom is null ? null : $"{part.Name} is sorted material, not an intact part";

    private string? Unlisted(Part part) =>
        Kinds.Contains(part.Kind) ? null : $"{part.Id} is a {Wording.Words(part.Kind)}, which the rack does not take";

    // ASSUMPTION: a part the lance cut free is scorched, so the rack does not count it as intact.
    private static string? Scorched(Part part) => part.Slag > 0 ? $"{part.Id} is scorched by the lance" : null;
}
