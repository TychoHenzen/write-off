using WriteOff.Core.Generation;
using WriteOff.Core.Grappling;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A longer hauler carries more cargo holds.</summary>
public sealed class HaulerHoldTests
{
    private static readonly IReadOnlyList<int> Seeds = [.. Hauled.Haulers(200).Select(ship => ship.Seed)];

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

    // A long hold, on the spine or in a pod, gets more bays and not heavier plates.
    [Fact]
    public static void Define_SeedsOneTo200_NoPartButTheKeelOutweighsWhatTheGrappleMoves()
    {
        var most = DataFile.Load<GrappleTunables>("grapple.json").MaxMass;

        foreach (var seed in Seeds)
        {
            var graph = Hauled.Graph(seed);
            var heavy = graph.Parts.Where(part => part.Id != graph.Keel && part.Mass - part.Slag > most);

            Assert.True(!heavy.Any(), $"seed {seed}: {string.Join(", ", heavy.Select(part => part.Id.Value))}");
        }
    }
}
