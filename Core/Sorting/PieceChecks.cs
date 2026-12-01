using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The refusals the parts rack and the strip bench share: each takes one part on its own, drained.</summary>
internal static class PieceChecks
{
    /// <summary>Why a piece of several parts is refused, or null for a piece of one part.</summary>
    public static string? Joined(Piece piece) =>
        piece.Parts.Count > 1
            ? $"{piece.Name} is still joined to {Wording.Counted(piece.Parts.Count - 1, "part")}"
            : null;

    /// <summary>Why a piece that holds fluid is refused, or null for a dry one.</summary>
    public static string? Holding(Piece piece)
    {
        var held = piece.Fluids.Select(entry => Wording.Invariant($"{entry.Mass:0} kg {entry.Fluid.Name}"));
        return piece.Fluids.Count > 0 ? $"{piece.Name} still holds {string.Join(" and ", held)}; drain it first" : null;
    }
}
