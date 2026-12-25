using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;
using static WriteOff.UnitTests.Support.Roled;

namespace WriteOff.UnitTests.Generation;

/// <summary>A tanker wears its tanks on its hull, and no ship wears tanks or portholes without their module.</summary>
public sealed class ShipRoleOutfitTests
{
    private static OutfitTunables Outfit => Hauled.Tunables.Outfit;

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ATanker_WearsATankOnEachSideOfEveryTankModule() =>
        Assert.All(OfRole(ShipRole.Tanker), ship =>
        {
            var tanks = Parts(ship).Where(part => part.Look == "outer-tank").ToList();

            Assert.Equal(2 * Count(ship, ModuleKind.Tank), tanks.Count);
            Assert.All(tanks, tank =>
            {
                Assert.NotNull(tank.Slab);
                Assert.Equal(PartKind.Component, tank.Kind);
                Assert.True(tank.Fluids.Sum(fluid => fluid.Mass) > 0);
            });
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ATanksTank_StandsOnTheOutsideOfTheSkinAndIsBoltedToIt() =>
        Assert.All(OfRole(ShipRole.Tanker), ship =>
        {
            var definition = Hauled.Definition(ship.Seed);
            foreach (var tank in definition.Parts.Where(part => part.Look == "outer-tank"))
            {
                var held = definition.Joints.Where(joint => joint.A == tank.Id || joint.B == tank.Id)
                    .Select(joint => joint.A == tank.Id ? joint.B : joint.A).ToList();

                Assert.NotEmpty(held);
                Assert.All(held, id => Assert.StartsWith("skin-", id, StringComparison.Ordinal));
                Assert.True(Math.Abs(tank.Center.X) > Outfit.Tank.Radius, $"{tank.Id} sits on the middle line");
            }
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_EveryRole_WearsTanksAndPortholesOnlyWhereItCarriesTankAndCabinModules() =>
        Assert.All(Enum.GetValues<ShipRole>().SelectMany(OfRole), ship =>
        {
            var parts = Parts(ship);
            var (tanks, decks) = (Count(ship, ModuleKind.Tank), Count(ship, ModuleKind.Cabins));

            Assert.Equal(2 * tanks, parts.Count(part => part.Look == "outer-tank"));
            Assert.Equal(2 * decks * Outfit.Porthole.Count, parts.Count(part => part.Look == SkinParts.PortholeLook));
        });

    [Fact]
    [Trait("Example", "E3")]
    public static void Define_ATanksTank_IsABigCylinderWithCapsAndStrapsBoltedToIt() =>
        Assert.All(OfRole(ShipRole.Tanker), ship =>
        {
            var parts = Hauled.Definition(ship.Seed).Parts;
            var top = parts.Max(part => part.Center.Y + (part.Size.Y / 2));
            var bottom = parts.Min(part => part.Center.Y - (part.Size.Y / 2));
            var joints = Hauled.Definition(ship.Seed).Joints;
            foreach (var tank in parts.Where(part => part.Look == "outer-tank"))
            {
                var held = joints.SelectMany(joint => new[] { (joint.A, joint.B), (joint.B, joint.A) });

                Assert.True(
                    tank.Size.Y >= 0.3 * (top - bottom),
                    $"{tank.Id} is {tank.Size.Y} m tall in a hull {top - bottom} m tall");
                Assert.Equal(
                    4,
                    parts.Count(part => part.Look == "outer-tank-cap"
                        && part.Id.StartsWith(tank.Id, StringComparison.Ordinal)));
                Assert.Equal(
                    3,
                    held.Count(pair => pair.Item1 == tank.Id
                        && pair.Item2.Contains("-strap-", StringComparison.Ordinal)));
            }
        });
}
