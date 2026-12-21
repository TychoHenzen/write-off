using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Trade;
/// <summary>The night screen: its headline, the runway, and the small lines of the day below it.</summary>
public sealed class NightReadoutTests
{
    private static readonly StationDay First = Trading.FirstDay();

    [Fact]
    [Trait("Example", "E15")]
    public static void Headline_Night_NamesTheRunwayInDays()
    {
        var runway = Trading.Runway.Days(First, Trading.Relay.Board(1));

        var headline = NightReadout.Headline(runway);

        Assert.Equal($"Runway: {runway} days", headline);
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Headline_OneDayLeft_SaysDayNotDays()
    {
        Assert.Equal("Runway: 1 day", NightReadout.Headline(1));
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Night_StartsWithTheDayAndLeavesTheRunwayToTheHeadline()
    {
        var lines = NightReadout.Of(First, Trading.Trade).Split('\n');

        Assert.Equal("Night, day 1", lines[0]);
        Assert.DoesNotContain(lines, line => line.Contains("Runway", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E15")]
    public static void Of_Night_ShowsCreditsAndWhenTheTenderCallsNext()
    {
        var text = NightReadout.Of(First, Trading.Trade);

        Assert.Contains("Credits: 100 cr", text, StringComparison.Ordinal);
        Assert.Contains("The Tender calls on day 3", text, StringComparison.Ordinal);
    }
}
