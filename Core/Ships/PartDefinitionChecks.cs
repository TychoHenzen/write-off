using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

internal static class PartDefinitionChecks
{
    public static IEnumerable<string> Problems(PartDefinition part)
    {
        var materials = part.Materials ?? [];
        var fluids = part.Fluids ?? [];
        var empty = materials.Count == 0 ? [$"{part.Id} has no materials"] : Array.Empty<string>();
        var held = fluids.Count > 0 && part.Kind != PartKind.Component
            ? [$"{part.Id} holds fluid, but only a component can"]
            : Array.Empty<string>();
        return TuningChecks.Positive($"{part.Id}.size", part.Size)
            .Concat(empty)
            .Concat(materials.SelectMany(entry => TuningChecks.Positive($"{part.Id}.{entry.MaterialId}", entry.Mass)))
            .Concat(TuningChecks.Repeated(part.Id, materials.Select(entry => entry.MaterialId)))
            .Concat(Material.Ids.Blank($"{part.Id}.materials", materials.Select(entry => entry.MaterialId)))
            .Concat(held)
            .Concat(fluids.SelectMany(entry => TuningChecks.Positive($"{part.Id}.{entry.FluidId}", entry.Mass)))
            .Concat(TuningChecks.Repeated(part.Id, fluids.Select(entry => entry.FluidId)))
            .Concat(Fluid.Ids.Blank($"{part.Id}.fluids", fluids.Select(entry => entry.FluidId)))
            .Concat(part.Slab?.Problems(part.Id) ?? [])
            .Concat(Kept(part));
    }

    private static IEnumerable<string> Kept(PartDefinition part) =>
        part.Condition is { } kept && !(kept is > 0 and <= 1)
            ? [FormattableString.Invariant($"{part.Id}.condition must be above 0 and at most 1, was {kept}")]
            : [];
}
