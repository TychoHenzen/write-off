using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>
/// What the parts rack of <see cref="Drops"/> is worth by <see cref="Pricing.Values"/>: three times the scrap value of
/// each part it takes, lowered by the part's condition.
/// </summary>
public sealed class RackWorthTests
{
    private static readonly Part Pump = Drops.Part("pump", 70, 0);

    private static readonly Part Console = Drops.Part("console", 60, 0);

    [Fact]
    public static void Of_TwoParts_WorthAddsUpEachWholeValue()
    {
        var report = Rack(Pump, Console with { Condition = 0.5 });

        Assert.Equal(300, report.Worth, 6);
        Assert.Equal("Parts rack\n2 parts: console, pump\nWorth 300 credits", report.Text);
    }

    [Fact]
    public static void Of_PartAtEightyPercent_ConditionLowersTheWorth() =>
        Assert.Equal(168, Rack(Pump with { Condition = 0.8 }).Worth, 6);

    [Fact]
    public static void Of_ScorchedPart_RefusedAndNotCounted()
    {
        var report = Rack(Pump with { Slag = 2 }, Console);

        Assert.Equal(180, report.Worth, 6);
        Assert.Equal(["pump is scorched by the lance"], report.Refused);
    }

    [Fact]
    public static void Of_NothingTaken_NoWorthLine()
    {
        var report = Rack(Pump with { Slag = 2 });

        Assert.Equal(0, report.Worth);
        Assert.Equal("Parts rack\nNo parts\nRefused: pump is scorched by the lance", report.Text);
    }

    private static RackReport Rack(params Part[] parts) =>
        RackReport.Of(Drops.Rack, [.. parts.Select(part => new Piece([part]))], Pricing.Values);
}
