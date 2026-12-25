using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A module a Corvane ship carries from another maker is furnished from that maker's kits.</summary>
public sealed class CorvaneKitTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Define_ARefittedMeridianBunkroom_IsFurnishedFromMeridiansKits()
    {
        var crewed = Hauled.Tunables with
        {
            Crew = new CrewSetTunables { ClassOne = Fixed(), ClassTwo = Fixed() },
        };
        var refitted = Refits.Refitted(ShipMaker.MeridianKinetic, ModuleKind.Quarters);
        var ship = Refits.Corvane.First(each => each.Stats.Class == ShipClass.Two && each.Modules.Any(refitted));

        var made = Furnished.Arrangement(GeneratedShipAssembly.Define(ship, crewed), "quarters2");

        Assert.Contains(made, Arrangements(ShipMaker.MeridianKinetic, crewed));
        Assert.DoesNotContain(made, Arrangements(ShipMaker.HalvorsenYards, crewed));
    }

    private static IEnumerable<string> Arrangements(ShipMaker maker, GeneratorTunables crewed) =>
        Refits.Ships
            .Where(ship => ship.Stats.Maker == maker && ship.Stats.Class == ShipClass.Two)
            .Where(ship => ship.Modules.All(module => module.Maker is null))
            .Take(60)
            .Select(ship => Furnished.Arrangement(GeneratedShipAssembly.Define(ship, crewed), "quarters2"));

    private static CrewTunables Fixed() => new() { Fewest = 3, Most = 3 };
}
