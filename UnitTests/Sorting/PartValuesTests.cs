using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// What a part is worth by <see cref="Pricing.Values"/>: ferrous pays 1 a kg and light alloy 4, and a whole part pays 3
/// times its scrap value, lowered by its condition.
/// </summary>
public sealed class PartValuesTests
{
    private static readonly PartValues Values = Pricing.Values;

    private static readonly Part Pump = Drops.Part("pump", 70, 0) with { Condition = 0.8 };

    [Fact]
    public static void Line_ComponentAtEightyPercent_PartValueConditionAndScrapValue() =>
        Assert.Equal("Part value 168 credits at 80% condition, scrap value 70 credits", Values.Line(Pump));

    [Fact]
    public static void Line_ComponentAsNew_ThreeTimesItsScrapValueAtOneHundredPercent() =>
        Assert.Equal(
            "Part value 210 credits at 100% condition, scrap value 70 credits",
            Values.Line(Pump with { Condition = 1 }));

    [Fact]
    public static void Line_ScorchedComponent_NoPartValueButItsScrapValue() =>
        Assert.Equal(
            "Part value none, scorched by the lance, scrap value 70 credits",
            Values.Line(Pump with { Slag = 2 }));

    [Fact]
    public static void Line_Plate_ScrapValueAlone() =>
        Assert.Equal("Scrap value 70 credits", Values.Line(Pump with { Kind = PartKind.Plate }));

    [Fact]
    public static void Line_Frame_ScrapValueAlone() =>
        Assert.Equal("Scrap value 70 credits", Values.Line(Pump with { Kind = PartKind.Frame }));

    [Fact]
    public static void Line_ComponentTheBenchStripped_ScrapValueAlone() =>
        Assert.Equal("Scrap value 70 credits", Values.Line(Pump with { StrippedFrom = new PartId("tank") }));

    [Fact]
    public static void Line_PartHoldingFluid_FluidAddsNothingToScrapOrPartValue()
    {
        var oil = FluidMass.Of(new Fluid("hydraulic_oil"), 15);

        Assert.Equal(
            "Part value 168 credits at 80% condition, scrap value 70 credits",
            Values.Line(Pump with { Fluids = [oil] }));
    }

    [Fact]
    public static void Line_TwoMaterials_EachPaysItsOwnGradeAPrice()
    {
        var panel = Drops.Part("panel", 40, 60) with { Kind = PartKind.Plate };

        Assert.Equal("Scrap value 280 credits", Values.Line(panel));
    }

    [Fact]
    public static void Line_ThousandsOfCredits_WrittenWithAComma() =>
        Assert.Equal(
            "Part value 3,600 credits at 100% condition, scrap value 1,200 credits",
            Values.Line(Drops.Part("engine", 0, 300)));

    [Fact]
    public static void Line_PartValueWithAFraction_RoundedToWholeCredits() =>
        Assert.Equal(
            "Part value 1 credit at 50% condition, scrap value 1 credit",
            Values.Line(Drops.Part("clip", 0.7, 0) with { Condition = 0.5 }));

    [Fact]
    public static void Whole_PartAtEightyPercent_ThreeTimesScrapTimesCondition() =>
        Assert.Equal(168, Values.Whole(Pump), 6);
}
