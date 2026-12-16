using System.Text.Json.Serialization;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>
/// What sorted loads sell for, in credits, read from <c>Data/prices.json</c>. A material pays a price for each kg at
/// grade A, and a lower grade multiplies it. Below grade C, and for anything unsorted, a load pays as mixed scrap.
/// </summary>
public sealed record PriceList : ITunables
{
    /// <summary>What a kg of mixed scrap pays, in credits.</summary>
    public required double MixedScrap { get; init; }

    /// <summary>What a kg of each material stream pays at grade A, in credits, by material id.</summary>
    public required IReadOnlyDictionary<string, double> Materials { get; init; }

    /// <summary>What a kg of each fluid pays, in credits, by fluid id.</summary>
    public required IReadOnlyDictionary<string, double> Fluids { get; init; }

    /// <summary>What each grade multiplies its material's price by.</summary>
    [JsonPropertyName("grade_multipliers")]
    public required GradeMultipliers Grades { get; init; }

    /// <summary>What a load of <paramref name="mass"/> kg at <paramref name="grade"/> pays, in credits.</summary>
    /// <param name="material">The stream of the bin the load is in.</param>
    /// <param name="grade">The grade the bin's purity earns.</param>
    /// <param name="mass">The whole load, in kg.</param>
    /// <exception cref="InvalidOperationException">The material has no price.</exception>
    public double BinWorth(Material material, Grade grade, double mass) =>
        grade == Grade.MixedScrap ? ScrapWorth(mass) : mass * PerKg(Materials, material.Id) * Grades.Of(grade);

    /// <summary>What <paramref name="mass"/> kg of mixed scrap pays, in credits.</summary>
    public double ScrapWorth(double mass) => mass * MixedScrap;

    /// <summary>What <paramref name="fluids"/> pay, in credits.</summary>
    /// <exception cref="InvalidOperationException">A fluid has no price.</exception>
    public double FluidWorth(IEnumerable<FluidMass> fluids) =>
        fluids.Sum(entry => entry.Mass * PerKg(Fluids, entry.FluidId));

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("mixed_scrap", MixedScrap)
            .Concat(PositivePrices("materials", Materials))
            .Concat(PositivePrices("fluids", Fluids))
            .Concat(Grades.Problems().Select(problem => $"grade_multipliers.{problem}"));

    private static IEnumerable<string> PositivePrices(string name, IReadOnlyDictionary<string, double> prices) =>
        prices.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .SelectMany(entry => TuningChecks.Positive($"{name}.{entry.Key}", entry.Value));

    private static double PerKg(IReadOnlyDictionary<string, double> prices, string id) =>
        prices.TryGetValue(id, out var price) ? price : throw new InvalidOperationException($"{id} has no price.");
}
