using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Station;

public sealed class UpkeepShareTests
{
    private static readonly IReadOnlyList<DayLedger> Run = NinetyDays.Run();

    [Fact]
    [Trait("Measured", "upkeep-share")]
    public static void Run_Days1To15_SpendsSixtyToSeventyPercentOfIncomeOnUpkeep() =>
        Assert.InRange(Share(1, 15), 0.60, 0.70);

    [Fact]
    [Trait("Measured", "upkeep-share")]
    public static void Run_Days16To60_SpendsFortyFiveToFiftyFivePercentOfIncomeOnUpkeep() =>
        Assert.InRange(Share(16, 60), 0.45, 0.55);

    [Fact]
    [Trait("Measured", "upkeep-share")]
    public static void Run_Days61To90_SpendsThirtyToFortyPercentOfIncomeOnUpkeep() =>
        Assert.InRange(Share(61, 90), 0.30, 0.40);

    [Fact]
    [Trait("Measured", "upkeep-share")]
    public static void Run_AnyThirtyDaysFromDay30_NeverSpendsLessThanThirtyPercentOfIncomeOnUpkeep()
    {
        var shares = Enumerable.Range(30, NinetyDays.Length - 29).Select(end => Share(end - 29, end));

        Assert.All(shares, share => Assert.True(share >= 0.30, $"a share of {share:P1}"));
    }

    [Fact]
    public static void Run_EveryModule_IsBuiltAndNoMoneyIsLostOnTheWay()
    {
        Assert.Equal(Trading.Modules.Modules.Count, Run[^1].Modules);
        Assert.All(Run, entry => Assert.True(entry.Upkeep >= 0 && entry.Income >= 0));
    }

    private static double Share(int first, int last)
    {
        var days = Run.Where(entry => entry.Day >= first && entry.Day <= last).ToList();
        return days.Sum(entry => entry.Upkeep) / days.Sum(entry => entry.Income);
    }
}
