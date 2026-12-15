using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Makes a generated ship's parts, weighed by their size.</summary>
internal static class Stock
{
    public static PartDefinition Frame(HullPlan plan, string id, Box box)
    {
        var mass = Longest(box) * plan.Maker.FrameMassPerMetre;
        return Part(PartKind.Frame, id, box) with { Materials = [MaterialMass.Of(plan.Stats.FrameMaterial, mass)] };
    }

    public static PartDefinition Plate(HullPlan plan, string id, Box box)
    {
        var size = box.Size;
        var face = size.X * size.Y * size.Z / MathF.Min(size.X, MathF.Min(size.Y, size.Z));
        var mass = face * plan.Maker.PlateMassPerSquareMetre;
        return Part(PartKind.Plate, id, box) with { Materials = [MaterialMass.Of(plan.Stats.PlateMaterial, mass)] };
    }

    /// <summary>
    /// A stretch of cable or pipe, made of as much of each material, and holding as much of each fluid, as its length
    /// takes.
    /// </summary>
    public static PartDefinition Run(LineTunables line, string id, Box box)
    {
        var length = Longest(box);
        var materials = line.MaterialsPerMetre
            .Select(entry => entry with { Mass = entry.Mass * length })
            .ToList();
        var fluids = line.FluidsPerMetre
            .Select(entry => entry with { Mass = entry.Mass * length })
            .ToList();
        return Part(PartKind.Component, id, box) with { Materials = materials, Fluids = fluids };
    }

    public static PartDefinition Part(PartKind kind, string id, Box box) =>
        new PartDefinition { Id = id, Kind = kind, Center = box.Center, Size = box.Size, Materials = [] };

    private static float Longest(Box box) => MathF.Max(box.Size.X, MathF.Max(box.Size.Y, box.Size.Z));
}
