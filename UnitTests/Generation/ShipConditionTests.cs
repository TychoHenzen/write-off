using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipConditionTests
{
    private static readonly ConditionTunables Shipped = Hauled.Tunables.History.Condition;

    private static IEnumerable<GeneratedShip> Haulers => Enumerable.Range(1, 200).Select(Hauled.Ship);

    [Fact]
    public static void Generate_SeedsOneTo200_EachAgeInItsErasSpan() =>
        Assert.All(Haulers, ship => Assert.InRange(ship.Condition.Age, Span(ship).From, Span(ship).To));

    [Fact]
    public static void Generate_SeedsOneTo200_AgesDiffer() =>
        Assert.True(Haulers.Select(ship => ship.Condition.Age).Distinct().Count() > 100);

    [Fact]
    public static void Generate_SeedsOneTo200_EachPowerInItsSpan() =>
        Assert.All(Haulers, ship => Assert.InRange(ship.Condition.Power, Shipped.Power.From, Shipped.Power.To));

    [Fact]
    public static void Generate_Hauler_OneRoomAirForEachModule()
    {
        var ship = Hauled.Ship(1);

        Assert.Equal(ship.Modules.Count, ship.Condition.Rooms.Count);
    }

    [Fact]
    public static void Generate_SeedsOneTo200_SomeRoomsOfEachAir() =>
        Assert.Equal(
            Enum.GetValues<RoomAir>(),
            Haulers.SelectMany(ship => ship.Condition.Rooms).Distinct().Order());

    // Rolling each room alone leaves 39 of seeds 1 to 200 with none that holds air, such as 9, 11, 18, 22 and 23.
    [Fact]
    [Trait("Example", "E13")]
    public static void Generate_SeedsOneTo200_EveryHaulerHasARoomThatHoldsAir() =>
        Assert.All(Haulers, ship => Assert.Contains(RoomAir.Pressurised, ship.Condition.Rooms));

    [Theory]
    [Trait("Example", "E13")]
    [InlineData(9)]
    [InlineData(11)]
    [InlineData(18)]
    [InlineData(22)]
    [InlineData(23)]
    public static void Generate_SeedWhoseRoomsAllRolledNoAir_TheRoomsTheScanAndTheShipFileCallPressurisedAgree(int seed)
    {
        var rooms = Hauled.Ship(seed).Condition.Rooms;

        var held = Hauled.Definition(seed).Pressurised;

        Assert.Equal(rooms.Count(air => air == RoomAir.Pressurised), Scanned.Wreck(seed).PressurisedRooms);
        Assert.Equal(Scanned.Wreck(seed).PressurisedRooms, held.Count);
        Assert.NotEmpty(held);
    }

    [Fact]
    [Trait("Example", "E13")]
    public static void Generate_EveryRoomSealsButNoneHoldsAir_OnlyTheRoomNearestSealingHoldsIt() =>
        Assert.All(Enumerable.Range(1, 50), seed => Assert.Single(
            ShipGenerator.Draft(seed, Odds(sealedChance: 1, pressurisedChance: 0)).Condition.Rooms,
            air => air == RoomAir.Pressurised));

    [Fact]
    public static void Generate_SealedChanceOfNone_EveryRoomVented() =>
        Assert.All(Enumerable.Range(1, 50), seed => Assert.All(
            ShipGenerator.Draft(seed, Odds(sealedChance: 0)).Condition.Rooms,
            air => Assert.Equal(RoomAir.Vented, air)));

    [Fact]
    public static void Generate_EveryRoomSealsAndHoldsAir_EveryRoomPressurised() =>
        Assert.All(Enumerable.Range(1, 50), seed => Assert.All(
            ShipGenerator.Draft(seed, Odds(sealedChance: 1)).Condition.Rooms,
            air => Assert.Equal(RoomAir.Pressurised, air)));

    private static SpanTunables Span(GeneratedShip ship) => ship.Stats.Era switch
    {
        ShipEra.Early => Shipped.EarlyAge,
        ShipEra.Middle => Shipped.MiddleAge,
        _ => Shipped.LateAge,
    };

    // The chance a room seals, with every room that seals still holding its air.
    private static GeneratorTunables Odds(float sealedChance, float pressurisedChance = 1)
    {
        var condition = Shipped with { SealedChance = sealedChance, PressurisedChance = pressurisedChance };
        return Hauled.Tunables with { History = Hauled.Tunables.History with { Condition = condition } };
    }
}
