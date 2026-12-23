using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>A report is built again when the tanks or the bench's work changed.</summary>
public sealed class DropSurveyStaleTests
{
    [Fact]
    public static void Reports_TanksPumped_RebuildsOnlyTheTankFarm()
    {
        var tanks = new TankFarm();
        var survey = Surveys.Of(tanks, new StripBench(Drops.Rules));
        var before = survey.Reports;

        tanks.Pump([FluidMass.Of(Tanks.Water, 8)]);

        Assert.Equal([0, 1, 2, 3, 5, 6, 7], Surveys.Kept(before, survey.Reports));
        Assert.Equal("Tank farm\n8 kg water\nWorth 32 credits", survey.Reports[4].Text);
    }

    [Fact]
    public static void Reports_NothingChangedSinceTheLastLook_SameList()
    {
        var tanks = new TankFarm();
        var survey = Surveys.Of(tanks, new StripBench(Drops.Rules));
        tanks.Pump([FluidMass.Of(Tanks.Water, 8)]);
        var before = survey.Reports;

        Assert.Same(before, survey.Reports);
    }

    [Fact]
    public static void Reports_BenchWorks_RebuildsOnlyTheBench()
    {
        var ship = Benches.Ship();
        var bench = new StripBench(Drops.Rules);
        var survey = Surveys.Of(new TankFarm(), bench, Benches.At(ship, "panel", 20));
        var before = survey.Reports;

        bench.Step(ship, survey.OnBench(), 2);

        Assert.Equal([0, 1, 2, 3, 4, 6, 7], Surveys.Kept(before, survey.Reports));
        Assert.Equal("Strip bench\nStripping panel: 29%", survey.Reports[5].Text);
    }

    [Fact]
    public static void OnBench_PiecesNotedOutOfOrder_InNameOrder()
    {
        var survey = Surveys.Of(
            Drops.At(Drops.Lump("b", 5, 5), 20),
            Drops.At(Drops.Lump("a", 5, 5), 20),
            Drops.At(Drops.Lump("c", 5, 5), 12));

        Assert.Equal(["a", "b"], survey.OnBench().Select(entry => entry.Piece.Name));
    }
}
