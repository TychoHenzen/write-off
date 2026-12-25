using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;
using static WriteOff.UnitTests.Support.Roled;

namespace WriteOff.UnitTests.Generation;

/// <summary>A liner wears a row of portholes along each deck of cabins and a door on each cabin.</summary>
public sealed class ShipLinerOutfitTests
{
    private static OutfitTunables Outfit => Hauled.Tunables.Outfit;

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ALiner_WearsARowOfPortholesAlongBothSidesOfEveryDeckOfCabins() =>
        Assert.All(OfRole(ShipRole.Liner), ship =>
        {
            var windows = Parts(ship).Where(part => part.Look == SkinParts.PortholeLook).ToList();
            var decks = Count(ship, ModuleKind.Cabins);

            Assert.True(decks >= 2);
            Assert.Equal(decks * 2 * Outfit.Porthole.Count, windows.Count);
            Assert.All(windows, window => Assert.Equal(PartKind.Plate, window.Kind));
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ALinersPortholes_RunInOneLineAtOneHeightOnEachSide() =>
        Assert.All(OfRole(ShipRole.Liner), ship =>
        {
            var rows = Parts(ship).Where(part => part.Look == SkinParts.PortholeLook)
                .GroupBy(part => part.Id[..part.Id.LastIndexOf('-')])
                .ToList();

            Assert.Equal(Count(ship, ModuleKind.Cabins) * 2, rows.Count);
            Assert.All(rows, row => Assert.True(Spread(row) < 0.01f));
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ALiner_HangsADoorOnTheAisleSideOfEveryCabin() =>
        Assert.All(OfRole(ShipRole.Liner), ship =>
        {
            var definition = Hauled.Definition(ship.Seed);
            var cabins = definition.Parts.Where(part => part.Look == "cabin").ToList();

            Assert.True(cabins.Count >= 8);
            Assert.All(cabins, cabin =>
            {
                var door = Assert.Single(definition.Parts, part => part.Id == $"{cabin.Id}-door");

                Assert.Equal("cabin-door", door.Look);
                Assert.True(Math.Abs(door.Center.X) < Math.Abs(cabin.Center.X), $"{door.Id} is on the hull side");
                Assert.Contains(
                    definition.Joints,
                    joint => joint.Kind == JointKind.Bolt && joint.A == cabin.Id && joint.B == door.Id);
            });
        });

    private static float Spread(IEnumerable<PartDefinition> row) =>
        row.Max(part => part.Center.Y) - row.Min(part => part.Center.Y);
}
