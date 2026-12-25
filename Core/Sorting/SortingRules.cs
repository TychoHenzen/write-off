using System.Text.Json.Serialization;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>What the bay sorts into and how it grades, read from <c>Data/sorting.json</c>.</summary>
public sealed record SortingRules : ITunables
{
    /// <summary>The material streams the game knows, one bin each, and each one's material overlay colour.</summary>
    [JsonPropertyName("materials")]
    public required IReadOnlyList<MaterialListing> Catalog { get; init; }

    /// <summary>The ids of the fluids the game knows, one tank each in the tank farm, such as <c>fuel</c>.</summary>
    [JsonPropertyName("fluids")]
    public required IReadOnlyList<string> FluidIds { get; init; }

    /// <summary>The lowest purity each grade accepts.</summary>
    public required GradeScale Grades { get; init; }

    /// <summary>What the parts rack takes.</summary>
    public required RackRule PartsRack { get; init; }

    /// <summary>What the strip bench takes and how long it works.</summary>
    public required StripRule StripBench { get; init; }

    /// <summary>What the recovery bay takes and pays.</summary>
    public required RecoveryRule RecoveryBay { get; init; }

    /// <summary>How each drop point slows what drifts into it.</summary>
    public required CatchField Catch { get; init; }

    /// <summary>The bins, parts rack, mixed chute, tank farm and strip bench, where the bay's pieces go.</summary>
    public required IReadOnlyList<DropPoint> DropPoints { get; init; }

    /// <summary>The ids of the material streams, such as <c>ferrous</c>, in the order the file lists them.</summary>
    [JsonIgnore]
    public IReadOnlyList<string> MaterialIds => this.Catalog.Select(entry => entry.Id).ToList();

    /// <summary>The material streams the game knows, in the order the file lists them.</summary>
    [JsonIgnore]
    public IReadOnlyList<Material> Materials => this.MaterialIds.Select(id => new Material(id)).ToList();

    /// <summary>The fluids the game knows, in the order the file lists them.</summary>
    [JsonIgnore]
    public IReadOnlyList<Fluid> Fluids => this.FluidIds.Select(id => new Fluid(id)).ToList();

    public IEnumerable<string> Problems()
    {
        var none = MaterialIds.Count == 0 ? ["materials must list at least one stream"] : Array.Empty<string>();
        return none
            .Concat(Material.Ids.Blank("materials", MaterialIds))
            .Concat(Fluid.Ids.Blank("fluids", FluidIds))
            .Concat(TuningChecks.Repeated("materials", MaterialIds))
            .Concat(Catalog.SelectMany(entry => entry.Problems()))
            .Concat(TuningChecks.Repeated("fluids", FluidIds))
            .Concat(Grades.Problems().Select(problem => $"grades.{problem}"))
            .Concat(PartsRack.Problems())
            .Concat(StripBench.Problems())
            .Concat(RecoveryBay.Problems())
            .Concat(Catch.Problems())
            .Concat(DropPointChecks.Of(this));
    }

    /// <summary>A problem for each material or fluid in <paramref name="ship"/> that this file does not list.</summary>
    public IEnumerable<string> Unlisted(ShipDefinition ship)
    {
        var materials = from part in ship.Parts
                        from entry in part.Materials ?? []
                        where !MaterialIds.Contains(entry.MaterialId)
                        select $"{part.Id} is made of {entry.MaterialId}, which is not a listed material";
        var fluids = from part in ship.Parts
                     from entry in part.Fluids ?? []
                     where !FluidIds.Contains(entry.FluidId)
                     select $"{part.Id} holds {entry.FluidId}, which is not a listed fluid";
        return materials.Concat(fluids);
    }

    /// <summary>
    /// A problem for each material or fluid this file lists that <paramref name="prices"/> leaves unpriced, and for
    /// each one it prices that this file does not list.
    /// </summary>
    public IEnumerable<string> PriceProblems(PriceList prices) =>
        Mismatches("materials", MaterialIds, prices.Materials.Keys)
            .Concat(Mismatches("fluids", FluidIds, prices.Fluids.Keys));

    private static IEnumerable<string> Mismatches(string name, IEnumerable<string> listed, IEnumerable<string> priced)
    {
        var unpriced = listed.Except(priced).Select(id => $"{name}.{id} is listed in sorting.json but has no price");
        var unlisted = priced.Except(listed).Order(StringComparer.Ordinal)
            .Select(id => $"{name}.{id} is priced but sorting.json does not list it");
        return unpriced.Concat(unlisted);
    }
}
