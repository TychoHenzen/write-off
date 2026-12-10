using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The generated hauler's modules are rooms a player can tell apart.</summary>
public sealed class GeneratedShipRoomsTests
{
    private static readonly string[] Rooms = ["bridge1", "quarters2", "cargo3", "reactor4", "drive5"];

    [Theory]
    [Trait("Example", "E2")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_Seed_PutsTheRoomsFrontToBackAlongTheSpine(int seed)
    {
        var ship = Hauled.Definition(seed);

        var places = Rooms.Select(room => Part(ship, $"{room}-ring0-floor").Center.Z).ToList();

        Assert.Equal(places.Order(), places);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SeedOne_GivesEveryRoomItsOwnWidthAndHeight()
    {
        var ship = Hauled.Definition(1);

        var widths = Rooms.Select(room => Part(ship, $"{room}-ring0-floor").Size.X).Distinct();
        var heights = Rooms.Select(room => Part(ship, $"{room}-ring0-roof").Center.Y).Distinct();

        Assert.Equal((Rooms.Length, Rooms.Length), (widths.Count(), heights.Count()));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SeedOne_GivesOnlyTheBridgeAndQuartersAnAirlockOutToStarboard()
    {
        var ship = Hauled.Definition(1);

        var hatches = ship.Parts.Where(part => part.Id.Contains("-airlock-hatch-", StringComparison.Ordinal)).ToList();

        Assert.Equal(["bridge1", "quarters2"], hatches.Select(hatch => hatch.Id.Split('-')[0]));
        Assert.All(hatches, hatch => Assert.True(
            hatch.Center.X > Part(ship, $"{hatch.Id.Split('-')[0]}-ring0-starboard").Center.X + 1));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SeedOne_WritesEveryRoomsNameOverItAndOverBothAirlocks()
    {
        var names = Signs(Hauled.Definition(1)).Where(sign => sign.Facing == SignFacing.Up).Select(sign => sign.Text);

        Assert.Equal(
            ["Airlock", "Airlock", "Bridge", "Cargo", "Drive", "Quarters", "Reactor"],
            names.Order(StringComparer.Ordinal));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SeedOne_NamesTheRoomBeyondOnBothSidesOfEveryDoorway()
    {
        var ship = Hauled.Definition(1);

        var intoQuarters = Part(ship, "bridge1-ring2-roof").Signs.Single(sign => sign.Facing == SignFacing.Fore);
        var intoBridge = Part(ship, "quarters2-ring0-roof").Signs.Single(sign => sign.Facing == SignFacing.Aft);

        Assert.Equal(("Quarters", "Bridge"), (intoQuarters.Text, intoBridge.Text));
        var beams = ship.Parts.Where(part => part.Kind == PartKind.Frame).SelectMany(part => part.Signs);
        Assert.Equal(8, beams.Count(sign => sign.Facing is SignFacing.Fore or SignFacing.Aft));
    }

    [Theory]
    [Trait("Example", "E2")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_Seed_WallsOffEveryRoomAroundAnOpenDoorway(int seed)
    {
        var ship = Hauled.Definition(seed);

        Assert.All(Enumerable.Range(1, Rooms.Length - 1), number =>
        {
            var lintel = Part(ship, $"wall{number}-lintel");
            var inDoorway = new Vector3(0, lintel.Center.Y - lintel.Size.Y, lintel.Center.Z);
            Assert.DoesNotContain(ship.Parts, part => Hauled.Bounds(part).Contains(inDoorway));
            Assert.True(Part(ship, $"wall{number}-port").Center.X < 0);
            Assert.True(Part(ship, $"wall{number}-starboard").Center.X > 0);
        });
    }

    private static PartDefinition Part(ShipDefinition ship, string id) => ship.Parts.Single(part => part.Id == id);

    private static IEnumerable<PartSign> Signs(ShipDefinition ship) => ship.Parts.SelectMany(part => part.Signs);
}
