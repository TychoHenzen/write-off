using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_IsAHauler() =>
        Assert.Equal(ShipRole.Hauler, ShipGenerator.Generate(1).Stats.Role);

    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_IsThirtyToEightyMetresLong() =>
        Assert.InRange(ShipGenerator.Generate(1).Stats.Length, 30f, 80f);

    [Fact]
    [Trait("Example", "E1")]
    public static void Generate_SeedOne_NamesHalvorsenEarlyOrMeridianMiddle()
    {
        var stats = ShipGenerator.Generate(1).Stats;

        Assert.Contains(
            (stats.Maker, stats.Era),
            new[] { (ShipMaker.HalvorsenYards, ShipEra.Early), (ShipMaker.MeridianKinetic, ShipEra.Middle) });
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Generate_SeedsOneTo200_AreClassOneUpTo30MetresOrClassTwoFrom30To80Metres()
    {
        var stats = Enumerable.Range(1, 200).Select(seed => ShipGenerator.Generate(seed).Stats).ToArray();

        Assert.Contains(stats, ship => ship.Class == ShipClass.One);
        Assert.Contains(stats, ship => ship.Class == ShipClass.Two);
        Assert.All(stats, ship =>
        {
            var (shortest, longest) = ship.Class == ShipClass.One ? (0f, 30f) : (30f, 80f);
            Assert.InRange(ship.Length, shortest, longest);
            Assert.NotEqual(0f, ship.Length);
        });
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Generate_SeedsOneTo200_BridgeAndQuartersForwardCargoMidshipsReactorAndDriveAft() =>
        Assert.All(Enumerable.Range(1, 200), seed =>
        {
            var kinds = ShipGenerator.Generate(seed).Modules.Select(module => module.Kind).ToArray();

            Assert.Equal([ModuleKind.Bridge, ModuleKind.Quarters], kinds[..2]);
            Assert.Contains(ModuleKind.Cargo, kinds[2..^2]);
            Assert.Equal([ModuleKind.Reactor, ModuleKind.Drive], kinds[^2..]);
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Generate_SeedsOneTo200_BridgeAndQuartersHaveAnAirlock() =>
        Assert.All(Enumerable.Range(1, 200), seed =>
        {
            var modules = ShipGenerator.Generate(seed).Modules;

            Assert.True(modules[0].HasAirlock, $"seed {seed}: the bridge has no airlock");
            Assert.True(modules[1].HasAirlock, $"seed {seed}: the quarters have no airlock");
        });

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_SeedsOneToAThousand_KeepEveryRuleAndCountNoRejects() =>
        Assert.All(Enumerable.Range(1, 1000), seed =>
        {
            var ship = ShipGenerator.Generate(seed, Hauled.Tunables);
            var definition = GeneratedShipAssembly.Define(ship, Hauled.Tunables);

            Assert.Empty(ShipValidation.BrokenRules(definition, Hauled.Tunables));
            Assert.Equal(0, ship.Stats.Rejected);
        });

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_SeedOne_StatsShowNoShipWasRejectedFirst() =>
        Assert.Equal(0, ShipGenerator.Generate(1).Stats.Rejected);

    [Fact]
    [Trait("Example", "E9")]
    public static void Generate_FirstDraftOverTheBand_IsRebuiltAndCountsTheReject()
    {
        // Seed 2's first draft is a Meridian hauler worth about 43,500 credits; a Halvorsen one is worth about 21,000.
        var tunables = Hauled.Tunables with { Value = Hauled.Tunables.Value with { MaxValue = 30000 } };

        var ship = ShipGenerator.Generate(2, tunables);

        Assert.Empty(ShipValidation.BrokenRules(GeneratedShipAssembly.Define(ship, tunables), tunables));
        Assert.NotEqual(0, ship.Stats.Rejected);
    }
}
