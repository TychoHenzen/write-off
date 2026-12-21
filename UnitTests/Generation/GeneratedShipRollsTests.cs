using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A seed chooses a hauler's furniture apart from what it chooses for the wreck.</summary>
public sealed class GeneratedShipRollsTests
{
    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_PairEveryBridgeKitWithYoungAndOldShips()
    {
        var pairings = Seeds.Select(seed => (Chairs: BridgeChairs(seed), Old: IsInTheOlderHalfOfItsEra(seed)));

        Assert.Equal(4, pairings.Distinct().Count());
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_MoveTheBridgeConsoleBothWaysInBurntAndUnburntShips()
    {
        var consoles = Seeds.Where(seed => Hauled.Ship(seed).Stats.Class == ShipClass.Two)
            .Select(seed => (Burnt: Hauled.Ship(seed).History.Count > 0, Along: ConsoleAlong(seed)))
            .ToList();
        var middle = consoles.Select(console => console.Along).Order().ElementAt(consoles.Count / 2);

        var pairings = consoles.Select(console => (console.Burnt, Aft: console.Along >= middle));

        Assert.Equal(4, pairings.Distinct().Count());
    }

    private static int BridgeChairs(int seed) =>
        Hauled.Named(Hauled.Definition(seed), "bridge1-").Count(part => part.Look == "chair");

    private static float ConsoleAlong(int seed) =>
        Hauled.Definition(seed).Parts.Single(part => part.Id == "bridge1-console-0").Center.Z;

    private static bool IsInTheOlderHalfOfItsEra(int seed)
    {
        var ship = Hauled.Ship(seed);
        var condition = Hauled.Tunables.History.Condition;
        var ages = ship.Stats.Era == ShipEra.Early ? condition.EarlyAge : condition.MiddleAge;
        return ship.Condition.Age > (ages.From + ages.To) / 2;
    }
}
