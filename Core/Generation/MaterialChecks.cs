using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The checks on a list of materials in <c>Data/generator.json</c>.</summary>
internal static class MaterialChecks
{
    public static IEnumerable<string> Of(string name, IReadOnlyList<MaterialMass> materials) =>
        (materials.Count == 0 ? [$"{name} has no materials"] : Array.Empty<string>())
            .Concat(materials.SelectMany(entry => TuningChecks.Positive($"{name}.{entry.MaterialId}", entry.Mass)))
            .Concat(Material.Ids.Blank($"{name}.materials", materials.Select(entry => entry.MaterialId)));
}
