using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>What the bay sorts into and how it grades, read from <c>Data/sorting.json</c>.</summary>
public sealed record SortingRules : ITunables
{
    /// <summary>The material streams the game knows, one bin each.</summary>
    public required IReadOnlyList<Material> Materials { get; init; }

    /// <summary>The lowest purity each grade accepts.</summary>
    public required GradeScale Grades { get; init; }

    public IEnumerable<string> Problems()
    {
        var none = Materials.Count == 0 ? ["materials must list at least one stream"] : Array.Empty<string>();
        var repeated = Materials.GroupBy(material => material).Where(group => group.Count() > 1)
            .Select(group => $"materials lists {group.Key} more than once");
        return none.Concat(repeated).Concat(Grades.Problems().Select(problem => $"grades.{problem}"));
    }

    /// <summary>A problem for each material in <paramref name="ship"/> that is not a listed stream.</summary>
    public IEnumerable<string> Unlisted(ShipDefinition ship) =>
        from part in ship.Parts
        from entry in part.Materials ?? []
        where !Materials.Contains(entry.Material)
        select $"{part.Id} is made of {entry.Material}, which is not a listed material";
}
