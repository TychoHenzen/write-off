using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>How long the generator goes on rebuilding, and which seed it stops at.</summary>
public sealed class ShipGeneratorRebuildTests
{
    // Seed 2's Meridian hauler is worth about 43,500 credits, so a top of 30,000 rejects it, and seed 4's Corvane
    // hauler is worth less and stays.
    private static readonly GeneratorTunables HalvorsenOnly =
        Hauled.Tunables with { Value = Hauled.Tunables.Value with { MaxValue = 30000 } };

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_NoHaulerInTheBand_FailsNamingTheFileAndTheBrokenRule()
    {
        var band = Hauled.Tunables.Value with { MinValue = 70000, MaxValue = 90000 };

        var error = Assert.Throws<InvalidDataException>(() =>
            ShipGenerator.Generate(1, Hauled.Tunables with { Value = band }));

        Assert.StartsWith("generator.json: no ship of seeds 1 to 21 ", error.Message, StringComparison.Ordinal);
        Assert.EndsWith("broke: Value", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_AsManyRejectsAsTheLimit_StillGivesTheShip()
    {
        var ship = ShipGenerator.Generate(2, HalvorsenOnly with { MaxRejects = 1 });

        Assert.Equal(1, ship.Stats.Rejected);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_TheSeedAfterARebuiltShips_GivesALaterShip()
    {
        var docked = ShipGenerator.Generate(2, HalvorsenOnly);

        var next = ShipGenerator.Generate(docked.Seed + 1, HalvorsenOnly);

        Assert.Equal((3, 4), (docked.Seed, next.Seed));
    }
}
