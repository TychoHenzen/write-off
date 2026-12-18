using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// A small price list for the sorting file of <see cref="Drops"/>: ferrous pays 1 credit a kg and light alloy 4 at
/// grade A, every fluid pays 4, and mixed scrap pays 0.5. Grades B and C pay 0.6 and 0.3 of the price, and a whole
/// part pays 3 times its scrap value.
/// </summary>
internal static class Pricing
{
    public static readonly PriceList List = new PriceList
    {
        MixedScrap = 0.5,
        PartMultiplier = 3,
        Materials = new Dictionary<string, double> { ["ferrous"] = 1, ["light_alloy"] = 4 },
        Fluids = new Dictionary<string, double> { ["fuel"] = 4, ["water"] = 4, ["hydraulic_oil"] = 4 },
        TearLoss = new Dictionary<string, double> { ["ferrous"] = 0.1, ["light_alloy"] = 0.5 },
        Grades = new GradeMultipliers { A = 1, B = 0.6, C = 0.3 },
    };

    /// <summary>The 98, 90 and 75% scale of <see cref="Drops"/>, paid by <see cref="List"/>.</summary>
    public static readonly BinTerms Terms = new BinTerms(Drops.Grades, List);

    /// <summary>The parts rack of <see cref="Drops"/>, paid by <see cref="List"/>.</summary>
    public static readonly PartValues Values = new PartValues(Drops.Rules.PartsRack, List);
}
