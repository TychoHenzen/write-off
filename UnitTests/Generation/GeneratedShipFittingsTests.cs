using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Where the generated hauler's breakers and valves stand, and the words a player reads on it.</summary>
public sealed class GeneratedShipFittingsTests
{
    [Theory]
    [Trait("Example", "E3")]
    [InlineData(2)]
    [InlineData(4)]
    public static void Define_MeridianSeed_PutsALabelledBreakerAndValveAtEveryModuleJoint(int seed)
    {
        var ship = Hauled.Definition(seed);

        Assert.All(Joints(ship), joint =>
        {
            var here = Fittings(ship).Where(part => MathF.Abs(part.Center.Z - joint) < 0.25f).ToList();
            Assert.Equal(["breaker", "valve"], here.Select(part => part.Look));
            Assert.Equal(["BREAKER", "VALVE"], here.SelectMany(part => part.Signs).Select(sign => sign.Text));
        });
        Assert.Equal(2 * Joints(ship).Count, Fittings(ship).Count);
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1)]
    [InlineData(3)]
    public static void Define_HalvorsenSeed_PutsEveryBreakerAndValveWellAwayFromEveryJoint(int seed)
    {
        var ship = Hauled.Definition(seed);

        var fittings = Fittings(ship);

        Assert.Equal(["breaker", "valve"], fittings.Select(part => part.Look));
        Assert.All(fittings, part => Assert.All(Joints(ship), joint => Assert.True(
            MathF.Abs(part.Center.Z - joint) > 2, $"{part.Id} stands at the joint at {joint}")));
        Assert.All(fittings, part => Assert.Empty(part.Signs));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_HalvorsenSeed_StencilsFuelOverAndUnderTheMainInEveryBayOfTheCargo()
    {
        var pipe = Hauled.Definition(1).Parts.Single(part => part.Id == "fuel-pipe-cargo3");
        var (top, bottom) = (pipe.Center.Y + (pipe.Size.Y / 2), pipe.Center.Y - (pipe.Size.Y / 2));

        var over = pipe.Signs.Where(sign => sign.Facing == SignFacing.Topside).ToList();
        var under = pipe.Signs.Where(sign => sign.Facing == SignFacing.Underside).ToList();

        Assert.Equal((3, 3, 6), (over.Count, under.Count, pipe.Signs.Count));
        Assert.All(pipe.Signs, sign => Assert.Equal("FUEL", sign.Text));
        Assert.All(over, sign => Assert.InRange(sign.At.Y, top, Hauled.Tunables.DeckLevel));
        Assert.All(under, sign => Assert.True(sign.At.Y < bottom));
        Assert.All(pipe.Signs, sign => Assert.True(MathF.Abs(sign.At.Z - pipe.Center.Z) < pipe.Size.Z / 2));
    }

    private static IReadOnlyList<PartDefinition> Fittings(ShipDefinition ship) =>
        ship.Parts.Where(part => part.Look is "breaker" or "valve").OrderBy(part => part.Look).ToList();

    // Where along Z two modules join: the middle of the wall between them.
    private static IReadOnlyList<float> Joints(ShipDefinition ship) =>
        Hauled.Named(ship, "wall").Where(part => part.Id.EndsWith("-lintel", StringComparison.Ordinal))
            .Select(lintel => lintel.Center.Z)
            .ToList();
}
