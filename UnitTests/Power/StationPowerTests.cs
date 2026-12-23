using WriteOff.Core.Power;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Power;

/// <summary>
/// A day played through the shadow pass on the shipped <c>Data/power.json</c>: 10 minutes after dawn, 4 hours of a
/// minute each, fuel cells for 3 of them and a battery bank for 2 more.
/// </summary>
public sealed class StationPowerTests
{
    private const int Dawn = 0;
    private const int PassStarts = 600;
    private const int FuelCellsOut = PassStarts + 180;
    private const int SunReturns = PassStarts + 240;

    private static readonly StationPower Power = new(DataFile.Load<PowerTunables>("power.json"));

    [Fact]
    [Trait("Example", "E6")]
    public static void At_WithNoBatteryBank_FloodlightsOffForTheLastHourOfThePass()
    {
        Assert.Equal(ShadowPhase.Sunlit, Power.At(Dawn, 0));
        Assert.Equal(ShadowPhase.Sunlit, Power.At(PassStarts - 1, 0));
        Assert.All(Seconds(PassStarts, FuelCellsOut), at => Assert.Equal(ShadowPhase.Powered, Power.At(at, 0)));
        Assert.All(Seconds(FuelCellsOut, SunReturns), at => Assert.Equal(ShadowPhase.Dark, Power.At(at, 0)));
        Assert.Equal(ShadowPhase.Sunlit, Power.At(SunReturns, 0));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void At_WithABatteryBank_FloodlightsOnThroughTheWholePass()
    {
        Assert.All(Seconds(PassStarts, SunReturns), at => Assert.Equal(ShadowPhase.Powered, Power.At(at, 1)));
        Assert.Equal(ShadowPhase.Sunlit, Power.At(SunReturns, 1));
    }

    [Theory]
    [InlineData(0, FuelCellsOut)]
    [InlineData(1, SunReturns)]
    [InlineData(2, SunReturns)]
    public static void RunsOut_WithBanks_WhenTheLightsGoOutOrTheSunReturns(int banks, int seconds) =>
        Assert.Equal(seconds, Power.RunsOut(banks));

    [Fact]
    public static void ShadowStartsAndEnds_AreTheShippedPass()
    {
        Assert.Equal(PassStarts, Power.ShadowStarts);
        Assert.Equal(SunReturns, Power.ShadowEnds);
    }

    [Theory]
    [InlineData(0, "Power through the shadow: 3 h of 4 h")]
    [InlineData(1, "Power through the shadow: 4 h of 4 h, 1 h to spare")]
    [InlineData(2, "Power through the shadow: 4 h of 4 h, 3 h to spare")]
    public static void Line_WithBanks_HowMuchOfThePassThePowerLasts(int banks, string line) =>
        Assert.Equal(line, Power.Line(banks));

    private static IEnumerable<int> Seconds(int from, int to) => Enumerable.Range(from, to - from);
}
