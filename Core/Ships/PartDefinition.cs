using System.Numerics;
using System.Text.Json;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>One part as a ship file writes it: an axis-aligned box and what it is made of.</summary>
public sealed record PartDefinition
{
    public required string Id { get; init; }

    public required PartKind Kind { get; init; }

    /// <summary>The box's center, in metres in the ship's frame.</summary>
    public required Vector3 Center { get; init; }

    /// <summary>
    /// The box's full size along each axis, in metres. Neighbouring boxes touch; assembly opens the gaps.
    /// </summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    internal IEnumerable<string> Problems()
    {
        var materials = Materials ?? [];
        var empty = materials.Count == 0 ? [$"{Id} has no materials"] : Array.Empty<string>();
        var repeated = materials.GroupBy(entry => entry.Material).Where(group => group.Count() > 1)
            .Select(group => $"{Id} lists {Name(group.Key)} more than once");
        return TuningChecks.Positive($"{Id}.size", Size)
            .Concat(empty)
            .Concat(materials.SelectMany(entry => TuningChecks.Positive($"{Id}.{Name(entry.Material)}", entry.Mass)))
            .Concat(repeated);
    }

    private static string Name(Material material) => JsonNamingPolicy.SnakeCaseLower.ConvertName($"{material}");
}
