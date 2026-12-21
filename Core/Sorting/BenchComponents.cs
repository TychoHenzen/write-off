using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// The loose components the strip bench leaves in a part's place: a block of each material, as big as its mass needs,
/// laid out in a grid across the middle of the old part, so that no two overlap.
/// </summary>
internal static class BenchComponents
{
    /// <summary>The components of the part <paramref name="stripped"/> took out of <paramref name="before"/>.</summary>
    public static IReadOnlyList<Part> Of(StructureGraph before, Stripped stripped, StripRule rule)
    {
        var whole = before.Part(stripped.Part);
        var sides = stripped.Materials.Select(material => rule.Side(material.Mass)).ToList();
        var cell = sides.Max() + rule.ComponentGap;
        var columns = (int)MathF.Ceiling(MathF.Sqrt(sides.Count));
        var rows = (sides.Count + columns - 1) / columns;
        var middle = new Vector2(columns - 1, rows - 1) / 2;
        return stripped.Materials.Select((material, index) => new Part
        {
            Id = before.FirstFreeId($"{whole.Id.Value}-{material.MaterialId}-"),

            // ASSUMPTION: nothing says what kind a component is, so it keeps the whole part's, and one out of a panel
            // can still be sliced like the panel.
            Kind = whole.Kind,
            Shape = Block(whole.Shape, (new Vector2(index % columns, index / columns) - middle) * cell, sides[index]),
            Composition = [material],
            StrippedFrom = whole.Id,

            // A torn part's materials keep what tearing cost them, so they pay less in the bins.
            TearDamage = whole.TearDamage,
        }).ToList();
    }

    // A cube lying the way the old part did, its middle at `offset` metres across the old part's face from its centre.
    private static Prism Block(Prism whole, Vector2 offset, float side) => new Prism
    {
        Origin = whole.Centroid + (whole.U * offset.X) + (whole.V * offset.Y),
        U = whole.U,
        V = whole.V,
        Outline = ConvexOutline.Rectangle(new Vector2(side, side)),
        Thickness = side,
    };
}
