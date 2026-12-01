using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The six drop points of <see cref="Drops"/>, 2 m boxes along x at 0, 4, 8, 12, 16 and 20.</summary>
public sealed class DropSurveyTests
{
    [Fact]
    public static void Survey_NoPieces_OneReportPerPointInFileOrder() =>
        Assert.Equal(
            Drops.Rules.DropPoints,
            Survey().Select(report => report.Point));

    [Fact]
    public static void Survey_PieceInEachPoint_EachReportsItsOwn()
    {
        var reports = Survey(
            Drops.At(Drops.Lump("beam", 100, 0), 0.9f),
            Drops.At(Drops.Lump("deck", 0, 300), 4),
            Drops.At(Drops.Lump("pump", 70, 0), 8),
            Drops.At(Drops.Lump("panel", 12, 48), 12));

        Assert.Equal(1, ((BinReport)reports[0]).Count);
        Assert.Equal(300, ((BinReport)reports[1]).Mass);
        Assert.Equal(["pump"], ((RackReport)reports[2]).Taken);
        Assert.Equal(60, ((ChuteReport)reports[3]).Mass);
    }

    [Fact]
    public static void Survey_PieceBetweenPoints_InNone()
    {
        var reports = Survey(Drops.At(Drops.Lump("beam", 100, 0), 2));

        Assert.Equal(0, ((BinReport)reports[0]).Count);
        Assert.Equal(0, ((BinReport)reports[1]).Count);
        Assert.Empty(((RackReport)reports[2]).Taken);
        Assert.Equal(0, ((ChuteReport)reports[3]).Count);
    }

    [Fact]
    public static void Survey_TankFarm_ShowsWhatTheTanksHold()
    {
        var tanks = new TankFarm();
        tanks.Pump([FluidMass.Of(Tanks.Fuel, 400)]);

        var report = (TankReport)new DropSurvey(Drops.Rules, tanks, new StripBench(Drops.Rules)).Survey([])[4];

        Assert.Equal([FluidMass.Of(Tanks.Fuel, 400)], report.Contents);
    }

    [Fact]
    public static void Survey_TankFarmText_EachFluidOrEmpty()
    {
        var tanks = new TankFarm();
        var survey = new DropSurvey(Drops.Rules, tanks, new StripBench(Drops.Rules));
        var empty = survey.Survey([])[4].Text;
        tanks.Pump([FluidMass.Of(Tanks.Water, 8), FluidMass.Of(new Fluid("hydraulic_oil"), 15)]);

        var full = survey.Survey([])[4].Text;

        Assert.Equal("Tank farm\nEmpty", empty);
        Assert.Equal("Tank farm\n15 kg hydraulic oil\n8 kg water", full);
    }

    [Fact]
    public static void Survey_UnknownKindOfPoint_Throws()
    {
        var odd = Drops.Point((DropKind)99, 24);
        var rules = Drops.Rules with { DropPoints = [.. Drops.Rules.DropPoints, odd] };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new DropSurvey(rules, new TankFarm(), new StripBench(rules)).Survey([]));
    }

    private static IReadOnlyList<DropReport> Survey(params LoosePiece[] loose) =>
        new DropSurvey(Drops.Rules, new TankFarm(), new StripBench(Drops.Rules)).Survey(loose);
}
