using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>Material grade and fluids of the piece in the crosshair.</summary>
internal static class ToolPieceReadout
{
    internal static string Piece(Piece? piece, GradeScale grades)
    {
        if (piece is null)
        {
            return string.Empty;
        }

        var assay = piece.Assay;
        var purity = assay.Purity(assay.Main);
        var grade = grades.GradeOf(purity);
        return Wording.Invariant($"{piece.Mass:0} kg, {assay.Main.Name} {purity * 100:0.#}%, {Wording.Of(grade)}");
    }

    // The fluids of the whole piece, added up for each fluid, most first, so the line stays short on a whole ship.
    internal static string Holds(Piece? piece)
    {
        var held = (piece?.Fluids ?? [])
            .GroupBy(entry => entry.FluidId)
            .Select(group => (Id: group.Key, Mass: group.Sum(entry => entry.Mass)))
            .OrderByDescending(fluid => fluid.Mass)
            .ThenBy(fluid => fluid.Id, StringComparer.Ordinal)
            .Select(fluid => Wording.Invariant($"{fluid.Mass:0} kg {new Fluid(fluid.Id).Name}"))
            .ToList();
        return held.Count == 0 ? string.Empty : $"Holds {string.Join(", ", held)}";
    }
}
