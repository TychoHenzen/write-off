using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A longer hauler carries more cargo holds.</summary>
public sealed class HaulerHoldTests
{
    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

    [Fact]
    [Trait("Example", "E6")]
    public static void Generate_SeedsOneTo200_TheShortestCarryOneHoldAndTheLongestThree()
    {
        var haulers = Seeds.Select(Hauled.Ship).ToList();
        var (shortest, longest) = (haulers.Min(ship => ship.Stats.Length), haulers.Max(ship => ship.Stats.Length));

        Assert.All(haulers.Where(ship => ship.Stats.Length == shortest), ship => Assert.Equal(1, Hauled.Holds(ship)));
        Assert.All(haulers.Where(ship => ship.Stats.Length == longest), ship => Assert.Equal(3, Hauled.Holds(ship)));
        Assert.All(haulers, ship => Assert.Contains(ship.Modules, module => module.Kind == ModuleKind.Cargo));
    }

    [Theory]
    [Trait("Example", "E6")]
    [InlineData(ShipMaker.HalvorsenYards)]
    [InlineData(ShipMaker.MeridianKinetic)]
    public static void Generate_SeedsOneTo200_NoHaulerCarriesFewerHoldsThanAShorterOneOfItsMaker(ShipMaker maker)
    {
        var holds = Seeds.Select(Hauled.Ship)
            .Where(ship => ship.Stats.Maker == maker)
            .OrderBy(ship => ship.Stats.Length)
            .ThenBy(Hauled.Holds)
            .Select(Hauled.Holds)
            .ToList();

        Assert.Equal(holds.Order(), holds);
    }
}
