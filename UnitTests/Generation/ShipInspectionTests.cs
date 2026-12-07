using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipInspectionTests
{
    private static readonly ShipInspection Sound = new()
    {
        ClampPoint = "keel",
        PartsHeld = 214,
        Parts = 214,
        RoomsReachable = 7,
        Rooms = 7,
        Value = 21043.4,
        Band = new ValueTunables { Prices = [], MinValue = 10000, MaxValue = 60000 },
        Rejected = 2,
    };

    [Fact]
    public static void Readout_SoundShip_SaysClampRoomsValueAndRebuildsOnALineEach() =>
        Assert.Equal(
            "Clamp point: keel joins all 214 parts\n" +
            "Rooms reachable: 7 of 7\n" +
            "Value: 21,043 cr, band 10,000-60,000 cr\n" +
            "Ships rebuilt first: 2",
            Sound.Readout);

    [Fact]
    public static void Readout_ClampPointShortOfAPart_SaysHowManyPartsItJoins()
    {
        var split = Sound with { PartsHeld = 213 };

        Assert.StartsWith("Clamp point: keel joins 213 of 214 parts\n", split.Readout, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_SeedOne_TheKeelJoinsEveryPart()
    {
        var parts = Hauled.Definition(1).Parts.Count;

        var found = ShipInspection.Of(ShipGenerator.Generate(1), Hauled.Tunables);

        Assert.Equal(("keel", parts, parts), (found.ClampPoint, found.PartsHeld, found.Parts));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedOne_AllFiveRoomsAndBothAirlocksAreReachable()
    {
        var found = ShipInspection.Of(ShipGenerator.Generate(1), Hauled.Tunables);

        Assert.Equal((7, 7), (found.RoomsReachable, found.Rooms));
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Of_SeedOne_ValuesEveryMaterialAtItsPrice()
    {
        var prices = Hauled.Tunables.Value.Prices.ToDictionary(price => price.Material, price => price.Price);
        var worth = Hauled.Definition(1).Parts.SelectMany(part => part.Materials)
            .Sum(mass => mass.Mass * prices.GetValueOrDefault(mass.Material));

        var found = ShipInspection.Of(ShipGenerator.Generate(1), Hauled.Tunables);

        Assert.Equal(worth, found.Value, 0.001);
        Assert.Equal(Hauled.Tunables.Value, found.Band);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Of_RebuiltShip_CountsTheShipsThrownAway()
    {
        // As in the generator's tests, a top of 30,000 credits rejects seed 2's first draft.
        var tunables = Hauled.Tunables with { Value = Hauled.Tunables.Value with { MaxValue = 30000 } };

        var found = ShipInspection.Of(ShipGenerator.Generate(2, tunables), tunables);

        Assert.Equal(1, found.Rejected);
    }
}
