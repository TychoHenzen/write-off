using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;

namespace WriteOff.UnitTests.Support;

/// <summary>What the player sees of the hand-built hauler, by the shipped data files.</summary>
internal static class Shipped
{
    private static readonly SortingRules Sorting = DataFile.Load<SortingRules>("sorting.json");

    public static readonly PriceList Prices = DataFile.Load<PriceList>("prices.json");

    public static readonly PartValues Values = new(Sorting.PartsRack, Prices);

    /// <summary>The purity each grade accepts, which the bins grade by.</summary>
    public static GradeScale Grades => Sorting.Grades;

    /// <summary>The ids of the hauler's six components.</summary>
    public static IReadOnlyList<string> Components { get; } =
        ["console", "battery-bank", "pump", "fuel-tank", "air-handler", "drive"];

    /// <summary>The hauler as the bay builds it, which is the same each time.</summary>
    public static StructureGraph Hauler() => Haulers.Graph("hand-built");

    /// <summary>The tool panel with the driver out and the crosshair on <paramref name="part"/>.</summary>
    public static string[] Panel(StructureGraph ship, string part)
    {
        var id = new PartId(part);
        var hand = ToolNumbers.Hand();

        hand.Step(ship, new Aim(id, ship.Part(id).Shape.Centroid, Vector3.UnitX), 0);

        return ToolReadout.Of(hand, new PanelTerms(Sorting.Grades, Values)).Split('\n');
    }
}
