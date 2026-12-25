using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The module of another maker that a Corvane ship carries looks like its maker's work inside: its plating, floor and
/// frames are that maker's metal, in place of the Corvane steel round it, and every fitting in it carries a stencil.
/// </summary>
public sealed class CorvaneSurfaceTests
{
    private const string Steel = "ferrous";
    private const string Aluminium = "light_alloy";

    private static IEnumerable<GeneratedShip> WithMeridian => Refits.Corvane.Where(Has(ShipMaker.MeridianKinetic));

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_AMeridianModuleOnACorvaneShip_IsPlatedFloorBoundAndFramedInAluminium() =>
        Assert.All(WithMeridian, ship =>
        {
            var own = SurfaceParts(ship).Where(part => Belongs(RoomOf(ship), part.Id)).ToList();

            Assert.Contains(own, part => part.Kind == PartKind.Plate && part.Id.Contains("-deck-", Ord));
            Assert.Contains(own, part => part.Kind == PartKind.Plate && part.Id.Contains("-roof-", Ord));
            Assert.Contains(own, part => part.Kind == PartKind.Frame);
            Assert.All(own, part => Assert.Equal(Aluminium, part.Materials.Single().MaterialId));
        });

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_ARefittedModule_LeavesTheRestOfTheCorvaneShipInSteel() =>
        Assert.All(WithMeridian, ship =>
        {
            var rest = SurfaceParts(ship).Where(part => !Belongs(RoomOf(ship), part.Id)).ToList();

            Assert.NotEmpty(rest);
            Assert.All(rest, part => Assert.Equal(Steel, part.Materials.Single().MaterialId));
        });

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_AHalvorsenModuleOnACorvaneShip_KeepsHalvorsensSteel() =>
        Assert.All(
            Refits.Corvane.Where(Has(ShipMaker.HalvorsenYards)),
            ship => Assert.All(SurfaceParts(ship), part => Assert.Equal(Steel, part.Materials.Single().MaterialId)));

    // A bridge that Meridian built has no joint in front of it and no reactor, so it holds no fitting at all.
    [Fact]
    [Trait("Example", "E1")]
    public static void Define_EveryFittingInAMeridianModule_CarriesItsStencil()
    {
        var inside = WithMeridian.SelectMany(ship => ship.Fittings.Where(fitting => Inside(ship, fitting))).ToList();

        Assert.True(inside.Count >= 10);
        Assert.All(inside, fitting => Assert.Equal(fitting.Kind.ToString().ToUpperInvariant(), fitting.Label));
    }

    private static StringComparison Ord => StringComparison.Ordinal;

    private static Func<GeneratedShip, bool> Has(ShipMaker maker) =>
        ship => ship.Modules.Any(module => module.Maker == maker);

    private static bool Inside(GeneratedShip ship, ShipFitting fitting) =>
        ship.Modules[fitting.Fore].Maker == ShipMaker.MeridianKinetic
        || ship.Modules[fitting.Aft].Maker == ShipMaker.MeridianKinetic;

    private static IEnumerable<PartDefinition> SurfaceParts(GeneratedShip ship) =>
        Hauled.Definition(ship.Seed).Parts.Where(part => part.Kind is PartKind.Plate or PartKind.Frame
            && part.Look.Length == 0 && part.Materials.Count == 1 && !part.Id.StartsWith("skin-", Ord));

    private static Room RoomOf(GeneratedShip ship) =>
        HullPlan.Of(ship, Hauled.Tunables).Rooms.Single(room => room.Module.Maker == ShipMaker.MeridianKinetic);

    private static bool Belongs(Room room, string id) =>
        id.StartsWith($"{room.Id}-", Ord)
        || id.StartsWith($"wall{room.Index}-", Ord)
        || id.StartsWith($"wall{room.Index + 1}-", Ord);
}
