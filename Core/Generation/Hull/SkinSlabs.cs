using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Makes the plates of the skin, weighed by their area.</summary>
internal static class SkinSlabs
{
    /// <summary>One slab with these corners, counter-clockwise seen from outside, in <paramref name="look"/>.</summary>
    public static void Add(Skinning ctx, string id, IReadOnlyList<Vector3> corners, string look = "")
    {
        var shape = new SlabShape { Corners = corners, Thickness = ctx.Skin.Thickness };
        var face = PolygonPrism.Of(corners, ctx.Skin.Thickness).Outline.Area;
        var part = Stock.Part(PartKind.Plate, id, shape.Bounds());
        var steel = MaterialMass.Of(ctx.Plan.Stats.PlateMaterial, face * MassPerArea(ctx));
        ctx.Draft.Add(part with { Slab = shape, Materials = [steel], Look = look });
    }

    /// <summary>The mass of a slab of the skin for each square metre of its face, in kilograms.</summary>
    public static double MassPerArea(Skinning ctx) => ctx.Skin.MassPerSquareMetre;
}
