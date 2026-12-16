using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The six drop points of <see cref="Drops"/>, 2 m boxes along x at 0, 4, 8, 12, 16 and 20.</summary>
public sealed class DropSurveyTests
{
    [Fact]
    public static void Reports_NoPieces_OneReportPerPointInFileOrder() =>
        Assert.Equal(
            Drops.Rules.DropPoints,
            Surveys.Of().Reports.Select(report => report.Point));

    [Fact]
    public static void Reports_PieceInEachPoint_EachReportsItsOwn()
    {
        var reports = Surveys.Of(
            Drops.At(Drops.Lump("beam", 100, 0), 0.9f),
            Drops.At(Drops.Lump("deck", 0, 300), 4),
            Drops.At(Drops.Lump("pump", 70, 0), 8),
            Drops.At(Drops.Lump("panel", 12, 48), 12)).Reports;

        Assert.Equal(1, ((BinReport)reports[0]).Count);
        Assert.Equal(300, ((BinReport)reports[1]).Mass);
        Assert.Equal(["pump"], ((RackReport)reports[2]).Taken);
        Assert.Equal(60, ((ChuteReport)reports[3]).Mass);
    }

    [Fact]
    public static void Reports_PieceBetweenPoints_InNone()
    {
        var reports = Surveys.Of(Drops.At(Drops.Lump("beam", 100, 0), 2)).Reports;

        Assert.Equal(0, ((BinReport)reports[0]).Count);
        Assert.Equal(0, ((BinReport)reports[1]).Count);
        Assert.Empty(((RackReport)reports[2]).Taken);
        Assert.Equal(0, ((ChuteReport)reports[3]).Count);
    }

    [Fact]
    public static void Reports_TankFarm_ShowsWhatTheTanksHold()
    {
        var tanks = new TankFarm();
        tanks.Pump([FluidMass.Of(Tanks.Fuel, 400)]);

        var report = (TankReport)Surveys.Of(tanks, new StripBench(Drops.Rules)).Reports[4];

        Assert.Equal([FluidMass.Of(Tanks.Fuel, 400)], report.Contents);
    }

    [Fact]
    public static void Reports_TankFarmText_EachFluidOrEmpty()
    {
        var tanks = new TankFarm();
        var survey = Surveys.Of(tanks, new StripBench(Drops.Rules));
        var empty = survey.Reports[4].Text;
        tanks.Pump([FluidMass.Of(Tanks.Water, 8), FluidMass.Of(new Fluid("hydraulic_oil"), 15)]);

        var full = survey.Reports[4].Text;

        Assert.Equal("Tank farm\nEmpty", empty);
        Assert.Equal("Tank farm\n15 kg hydraulic oil\n8 kg water\nWorth 92 credits", full);
    }

    [Fact]
    public static void Reports_UnknownKindOfPoint_Throws()
    {
        var odd = Drops.Point((DropKind)99, 24);
        var rules = Drops.Rules with { DropPoints = [.. Drops.Rules.DropPoints, odd] };
        var survey = new DropSurvey(rules, Pricing.List, new Stations(new TankFarm(), new StripBench(rules)));

        Assert.Throws<ArgumentOutOfRangeException>(() => survey.Reports);
    }

    [Fact]
    public static void Constructor_PriceListLeavesOutAMaterial_ThrowsNamingIt()
    {
        var prices = Pricing.List with { Materials = new Dictionary<string, double> { ["ferrous"] = 1 } };
        var stations = new Stations(new TankFarm(), new StripBench(Drops.Rules));

        var thrown = Assert.Throws<InvalidDataException>(() => new DropSurvey(Drops.Rules, prices, stations));

        Assert.Contains("materials.light_alloy is listed in sorting.json but has no price", thrown.Message);
    }
}
