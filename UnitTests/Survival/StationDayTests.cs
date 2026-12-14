using WriteOff.Core.Survival;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class StationDayTests
{
    [Theory]
    [InlineData(Diet.RationBricks, Diet.FreshFood)]
    [InlineData(Diet.FreshFood, Diet.RationBricks)]
    public static void WithOtherDiet_EitherFood_ChoosesTheOtherFood(Diet eating, Diet expected)
    {
        var today = new StationDay
        {
            Number = 1,
            Stored = new Supplies { FoodKcal = 1, WaterLitres = 1, OxygenKg = 1 },
            Morale = 0,
            Diet = eating,
            FoodSpent = 0,
        };

        var switched = today.WithOtherDiet();

        Assert.Equal(today with { Diet = expected }, switched);
    }
}
