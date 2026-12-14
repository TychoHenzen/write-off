using WriteOff.Core.Shuttle;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>The shuttle's reaction mass, with the numbers in <c>Data/shuttle.json</c>.</summary>
public sealed class ShuttleFuelTests
{
    // A wreck 2 km out and back, in metres.
    private const float RoundTrip = 4000;

    private static readonly ShuttleFuel Fuel = new(DataFile.Load<ShuttleTunables>("shuttle.json"));

    [Fact]
    [Trait("Example", "E9")]
    public static void Burn_TripTwiceAsFarWithNothingInTow_BurnsTwiceTheFuel()
    {
        var near = Fuel.Burn(RoundTrip, 0);

        var far = Fuel.Burn(2 * RoundTrip, 0);

        Assert.Equal(2, far / near, 1e-5);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Burn_SameTripTowingAWreck_BurnsMoreThanWithNothingInTow()
    {
        var empty = Fuel.Burn(RoundTrip, 0);

        var towing = Fuel.Burn(RoundTrip, 200_000);

        Assert.True(towing > empty, $"Towing burned {towing} kg, with nothing in tow {empty} kg.");
    }
}
