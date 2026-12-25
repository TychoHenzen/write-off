using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A Sato-Brandt ship hides each room's junction box behind ceiling trim, and no wall hides one.</summary>
public sealed class SatoBrandtJunctionTests
{
    private const int Seeds = 200;

    private static IEnumerable<GeneratedShip> Sato => Enumerable.Range(1, Seeds).Select(Hauled.Ship)
        .Where(ship => ship.Stats.Maker == ShipMaker.SatoBrandt);

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SatoBrandtShips_HaveAJunctionBoxAndATrimStripInEveryRoomThatFitsOne() =>
        Assert.All(Sato, ship =>
        {
            var plan = HullPlan.Of(ship, Hauled.Tunables);
            var bays = plan.AllRooms.Select(room => room.MiddleBay);
            var rooms = bays.Where(bay => JunctionBoxes.Fits(plan, bay)).ToList();
            var parts = Hauled.Definition(ship.Seed).Parts;

            Assert.NotEmpty(rooms);
            Assert.Equal(rooms.Select(JunctionBoxes.BoxId), parts.Where(Is("junction-box")).Select(part => part.Id));
            Assert.Equal(rooms.Select(JunctionBoxes.TrimId), parts.Where(Is("ceiling-trim")).Select(part => part.Id));
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SatoBrandtShips_CoverEachJunctionBoxFromBelowWithItsTrim() =>
        Assert.All(Sato, ship =>
        {
            var parts = Hauled.Definition(ship.Seed).Parts;
            foreach (var box in parts.Where(Is("junction-box")))
            {
                var trimId = box.Id.Replace("junction-box", "ceiling-trim", StringComparison.Ordinal);
                var trim = parts.Single(part => part.Id == trimId);
                var (below, above) = (Hauled.Bounds(trim), Hauled.Bounds(box));

                Assert.True(below.Center.Y + (below.Size.Y / 2) <= above.Center.Y - (above.Size.Y / 2) + 0.001f);
                Assert.True(Covers(below, above), $"seed {ship.Seed}: {trim.Id} does not cover {box.Id}");
                Assert.Equal(PartKind.Plate, trim.Kind);
            }
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SatoBrandtShips_ClipTheTrimOnAndBoltTheBoxToTheRoofSoPullingTheTrimBaresIt() =>
        Assert.All(Sato, ship =>
        {
            var definition = Hauled.Definition(ship.Seed);
            foreach (var box in definition.Parts.Where(Is("junction-box")))
            {
                var trimId = box.Id.Replace("junction-box", "ceiling-trim", StringComparison.Ordinal);
                var boxJoints = definition.Joints.Where(joint => joint.A == box.Id || joint.B == box.Id)
                    .Where(joint => !JunctionParts.OnTheBox(joint)).ToList();
                var trimJoints = definition.Joints.Where(joint => joint.A == trimId || joint.B == trimId).ToList();

                Assert.NotEmpty(trimJoints);
                Assert.All(trimJoints, joint => Assert.Equal(JointKind.Clip, joint.Kind));
                Assert.All(boxJoints, joint => Assert.Equal(JointKind.Bolt, joint.Kind));
                Assert.DoesNotContain(boxJoints, joint => joint.A == trimId || joint.B == trimId);
            }
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_SatoBrandtShips_BoltNoJunctionBoxToAWall() =>
        Assert.All(Sato, ship =>
        {
            var definition = Hauled.Definition(ship.Seed);
            var held = definition.Parts.Where(Is("junction-box")).SelectMany(box => definition.Joints
                .Where(joint => joint.A == box.Id || joint.B == box.Id)
                .Select(joint => joint.A == box.Id ? joint.B : joint.A))
                .Where(id => !JunctionParts.OnTheBox(id));

            Assert.All(held, id => Assert.Contains("-roof-", id, StringComparison.Ordinal));
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_ShipsOfTheOtherMakers_HideNoJunctionBoxBehindTrim() =>
        Assert.All(
            Enumerable.Range(1, Seeds).Select(Hauled.Ship).Where(ship => ship.Stats.Maker != ShipMaker.SatoBrandt),
            ship => Assert.DoesNotContain(
                Hauled.Definition(ship.Seed).Parts,
                part => Is("junction-box")(part) || Is("ceiling-trim")(part)));

    private static Func<PartDefinition, bool> Is(string name) =>
        part => part.Id.Contains($"-{name}-", StringComparison.Ordinal);

    private static bool Covers(Box under, Box over) =>
        Math.Abs(under.Center.X - over.Center.X) + (over.Size.X / 2) <= (under.Size.X / 2) + 0.001f &&
        Math.Abs(under.Center.Z - over.Center.Z) + (over.Size.Z / 2) <= (under.Size.Z / 2) + 0.001f;
}
