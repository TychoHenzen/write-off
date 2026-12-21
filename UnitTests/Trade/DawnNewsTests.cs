using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class DawnNewsTests
{
    private const string Answered = "Your distress call was answered.\n"
        + "You wake with at least 2 days of food, water and oxygen.";

    private const string Fresh = "The dump tug left a fresh hauler in the ring to tow home.";

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_RescueWithTheTug_TellsOfBoth()
    {
        var news = News(new Overnight(Waking.Rescued, FreshHauler: true), Stores(days: 2));

        Assert.Equal($"{Answered}\n{Fresh}", news);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_RescueWithoutTheTug_NamesNoHauler()
    {
        var news = News(new Overnight(Waking.Rescued, FreshHauler: false), Stores(days: 2));

        Assert.Equal(Answered, news);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_RescueWithUnevenStores_CountsTheScarcestInWholeDays()
    {
        var stored = Stores(days: 9) with { WaterLitres = 2.5 * Trading.Survival.DailyWaterLitres };

        var news = News(new Overnight(Waking.Rescued, FreshHauler: false), stored);

        Assert.Equal(Answered, news);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Of_SleepWithTheTug_TellsOnlyOfTheHauler()
    {
        var news = News(new Overnight(Waking.Slept, FreshHauler: true), Stores(days: 2));

        Assert.Equal(Fresh, news);
    }

    [Fact]
    public static void Of_SleepWithoutTheTug_SaysNothing()
    {
        var news = News(new Overnight(Waking.Slept, FreshHauler: false), Stores(days: 2));

        Assert.Empty(news);
    }

    private static string News(Overnight night, Supplies stored) => DawnNews.Of(night, stored, Trading.Survival);

    private static Supplies Stores(int days) => new()
    {
        FoodKcal = days * Trading.Survival.DailyFoodKcal,
        WaterLitres = days * Trading.Survival.DailyWaterLitres,
        OxygenKg = days * Trading.Survival.DailyOxygenKg,
    };
}
