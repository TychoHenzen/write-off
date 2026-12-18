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

    /// <summary>
    /// The share of a material's scrap value that each condition point of tearing damage takes off, by material id.
    /// A material with no entry loses nothing.
    /// </summary>
    [JsonPropertyName("tear_loss")]
    public required IReadOnlyDictionary<string, double> TearLoss { get; init; }

    /// <summary>What a whole part pays, as a multiple of its scrap value, before its condition lowers it.</summary>
    [JsonPropertyName("part_multiplier")]
    public required double PartMultiplier { get; init; }

    /// <summary>What a load of this mass in this material's bin pays at this grade, in credits.</summary>
    /// <exception cref="InvalidOperationException">The material has no price.</exception>
    public double BinWorth(Material material, Grade grade, double mass) =>
        grade == Grade.MixedScrap ? ScrapWorth(mass) : mass * PerKg(Materials, material.Id) * Grades.Of(grade);

    /// <summary>
    /// What <paramref name="composition"/> pays once each material is sorted into its own bin at grade A, in credits,
    /// after <paramref name="tearDamage"/> of tearing has lowered each material by its <see cref="TearLoss"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">A material has no price.</exception>
    public double ScrapOf(IEnumerable<MaterialMass> composition, double tearDamage = 0) =>
        composition.Sum(entry => BinWorth(entry.Material, Grade.A, entry.Mass * Kept(entry.Material, tearDamage)));

    /// <summary>
    /// The share of <paramref name="material"/>'s scrap value left after <paramref name="tearDamage"/> of tearing, from
    /// 0 to 1.
    /// </summary>
    public double Kept(Material material, double tearDamage) =>
        Math.Max(0, 1 - (tearDamage * TearLoss.GetValueOrDefault(material.Id)));

    /// <summary>What <paramref name="mass"/> kg of mixed scrap pays, in credits.</summary>
    public double ScrapWorth(double mass) => mass * MixedScrap;

    /// <summary>What <paramref name="fluids"/> pay, in credits.</summary>
    /// <exception cref="InvalidOperationException">A fluid has no price.</exception>
    public double FluidWorth(IEnumerable<FluidMass> fluids) =>
        fluids.Sum(entry => entry.Mass * PerKg(Fluids, entry.FluidId));

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("mixed_scrap", MixedScrap)
            .Concat(TuningChecks.Positive("part_multiplier", PartMultiplier))
            .Concat(PositivePrices("materials", Materials))
            .Concat(PositivePrices("fluids", Fluids))
            .Concat(PositivePrices("tear_loss", TearLoss))
            .Concat(Grades.Problems().Select(problem => $"grade_multipliers.{problem}"));

    private static IEnumerable<string> PositivePrices(string name, IReadOnlyDictionary<string, double> prices) =>
        prices.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .SelectMany(entry => TuningChecks.Positive($"{name}.{entry.Key}", entry.Value));

    private static double PerKg(IReadOnlyDictionary<string, double> prices, string id) =>
        prices.TryGetValue(id, out var price) ? price : throw new InvalidOperationException($"{id} has no price.");
}
