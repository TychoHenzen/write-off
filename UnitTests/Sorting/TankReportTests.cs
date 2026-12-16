using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The tank farm of <see cref="Drops"/>, where every fluid pays 4 credits a kg.</summary>
public sealed class TankReportTests
{
    private static readonly Fluid Oil = new("hydraulic_oil");

    [Fact]
    [Trait("Example", "E5")]
    public static void Of_FifteenKgOfOil_WorthSixtyAndSaysSo()
    {
        var report = TankReport.Of(Drops.TankFarm, [FluidMass.Of(Oil, 15)], Pricing.List);

        Assert.Equal(60, report.Worth);
        Assert.Equal("Tank farm\n15 kg hydraulic oil\nWorth 60 credits", report.Text);
    }

    [Fact]
    public static void Of_TwoFluids_OneWorthLineForAllOfThem()
    {
        var report = TankReport.Of(Drops.TankFarm, [FluidMass.Of(Oil, 15), FluidMass.Of(Tanks.Water, 8)], Pricing.List);

        Assert.Equal("Tank farm\n15 kg hydraulic oil\n8 kg water\nWorth 92 credits", report.Text);
    }

    [Fact]
    public static void Of_NothingPumped_EmptyAndNoWorthLine()
    {
        var report = TankReport.Of(Drops.TankFarm, [], Pricing.List);

        Assert.Equal(0, report.Worth);
        Assert.Equal("Tank farm\nEmpty", report.Text);
    }
}
