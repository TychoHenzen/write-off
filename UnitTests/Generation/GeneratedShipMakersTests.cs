using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Each maker's metal and quirk show in the parts of its hauler.</summary>
public sealed class GeneratedShipMakersTests
{
    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1, "ferrous")]
    [InlineData(2, "light_alloy")]
    public static void Define_Seed_BuildsEveryFrameAndPlateInTheMakersMetal(int seed, string metal)
    {
        var hull = Hauled.Definition(seed).Parts.Where(part => part.Kind != PartKind.Component);

        var metals = hull.SelectMany(part => part.Materials).Select(entry => entry.MaterialId).Distinct();

        Assert.Equal([metal], metals);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_HalvorsenAndMeridian_GivesHalvorsenTheHeavierFrames()
    {
        var halvorsen = Hauled.Definition(1).Parts.Single(part => part.Id == "cargo3-ring0-roof");
        var meridian = Hauled.Definition(2).Parts.Single(part => part.Id == "cargo3-ring0-roof");

        Assert.True(halvorsen.Size.Y > meridian.Size.Y);
        Assert.True(halvorsen.Materials[0].Mass > meridian.Materials[0].Mass);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_HalvorsenSeed_RunsTheFuelMainUnderTheCargoDeckWhereAChannelShowsIt()
    {
        var ship = Hauled.Definition(1);

        var main = ship.Parts.Single(part => part.Id == "fuel-pipe-cargo3");
        var decks = Hauled.Named(ship, "cargo3-deck").ToList();

        Assert.All(decks, deck => Assert.True(main.Center.Y + (main.Size.Y / 2) < deck.Center.Y));
        Assert.DoesNotContain(
            decks,
            deck => MathF.Abs(deck.Center.X - main.Center.X) < deck.Size.X / 2);
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_Seed_PutsEveryBreakerAndValveWhereTwoModulesJoin(int seed)
    {
        var ship = Hauled.Definition(seed);
        var walls = Hauled.Named(ship, "wall").Select(wall => wall.Center.Z).ToList();

        var fittings = ship.Parts.Where(part => part.Look is "breaker" or "valve").ToList();

        Assert.Equal(["breaker", "valve"], fittings.Select(part => part.Look));
        Assert.All(fittings, fitting => Assert.Contains(walls, wall => MathF.Abs(fitting.Center.Z - wall) < 0.25f));
    }
}
