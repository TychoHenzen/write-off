using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Makes the plates of the skin, weighed by their area.</summary>
internal static class SkinSlabs
{
    /// <summary>One plate of the skin, in the look it names.</summary>
    public static void Add(Skinning ctx, SkinSlab slab)
    {
        var shape = new SlabShape { Corners = slab.Corners, Thickness = ctx.Skin.Thickness };
        var face = PolygonPrism.Of(slab.Corners, ctx.Skin.Thickness).Outline.Area;
        var part = Stock.Part(PartKind.Plate, slab.Id, shape.Bounds());
        var steel = MaterialMass.Of(ctx.Plan.Stats.PlateMaterial, face * MassPerArea(ctx));
        ctx.Draft.Add(part with { Slab = shape, Materials = [steel], Look = slab.Look });
    }

    /// <summary>The mass of a slab of the skin for each square metre of its face, in kilograms.</summary>
    public static double MassPerArea(Skinning ctx) => ctx.Skin.MassPerSquareMetre;
}
