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

    [Fact]
    public static void Generate_SealedChanceOfNone_EveryRoomVented() =>
        Assert.All(Enumerable.Range(1, 50), seed => Assert.All(
            ShipGenerator.Generate(seed, Odds(sealedChance: 0)).Condition.Rooms,
            air => Assert.Equal(RoomAir.Vented, air)));

    [Fact]
    public static void Generate_EveryRoomSealsAndHoldsAir_EveryRoomPressurised() =>
        Assert.All(Enumerable.Range(1, 50), seed => Assert.All(
            ShipGenerator.Generate(seed, Odds(sealedChance: 1)).Condition.Rooms,
            air => Assert.Equal(RoomAir.Pressurised, air)));

    private static SpanTunables Span(GeneratedShip ship) =>
        ship.Stats.Era == ShipEra.Early ? Shipped.EarlyAge : Shipped.MiddleAge;

    // The chance a room seals, with every room that seals still holding its air.
    private static HistoryTunables Odds(float sealedChance) => Hauled.Tunables.History with
    {
        Condition = Shipped with { SealedChance = sealedChance, PressurisedChance = 1 },
    };
}
