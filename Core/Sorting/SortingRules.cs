using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>What the bay sorts into and how it grades, read from <c>Data/sorting.json</c>.</summary>
public sealed record SortingRules : ITunables
{
    /// <summary>The material streams the game knows, one bin each.</summary>
    public required IReadOnlyList<Material> Materials { get; init; }

    /// <summary>The fluids the game knows, one tank each in the tank farm.</summary>
    public required IReadOnlyList<Fluid> Fluids { get; init; }

    /// <summary>The lowest purity each grade accepts.</summary>
    public required GradeScale Grades { get; init; }

    public IEnumerable<string> Problems()
    {
        var none = Materials.Count == 0 ? ["materials must list at least one stream"] : Array.Empty<string>();
        return none
            .Concat(TuningChecks.Repeated("materials", Materials))
            .Concat(TuningChecks.Repeated("fluids", Fluids))
            .Concat(Grades.Problems().Select(problem => $"grades.{problem}"));
    }

    /// <summary>A problem for each material or fluid in <paramref name="ship"/> that this file does not list.</summary>
    public IEnumerable<string> Unlisted(ShipDefinition ship)
    {
        var materials = from part in ship.Parts
                        from entry in part.Materials ?? []
                        where !Materials.Contains(entry.Material)
                        select $"{part.Id} is made of {entry.Material}, which is not a listed material";
        var fluids = from part in ship.Parts
                     from entry in part.Fluids ?? []
                     where !Fluids.Contains(entry.Fluid)
                     select $"{part.Id} holds {entry.Fluid}, which is not a listed fluid";
        return materials.Concat(fluids);
    }
}
