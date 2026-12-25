using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// A junction box reads as one once the trim is off: a body in a colour of its own, a lid with its stencil on the
/// underside, and a stub of cable out of each side.
/// </summary>
public sealed class SatoBrandtJunctionBoxTests
{
    private const int Seeds = 200;

    private static IEnumerable<GeneratedShip> Sato => Enumerable.Range(1, Seeds).Select(Hauled.Ship)
        .Where(ship => ship.Stats.Maker == ShipMaker.SatoBrandt);

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_EachJunctionBox_IsABodyInItsOwnLookWithALidAndTwoStubs() =>
        Assert.All(Sato, ship =>
        {
            var parts = Hauled.Definition(ship.Seed).Parts;
            var boxes = parts.Where(part => part.Look == "junction-box").ToList();

            Assert.NotEmpty(boxes);
            Assert.All(boxes, box =>
            {
                var room = box.Id[..box.Id.IndexOf("-junction-box-", StringComparison.Ordinal)];
                Assert.Single(parts, part => part.Look == "junction-lid" && part.Id.StartsWith(room, Ord));
                Assert.Equal(2, parts.Count(part => part.Id.StartsWith($"{room}-junction-stub-", Ord)));
            });
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_TheLid_SitsUnderTheBodyAndCarriesTheJunctionStencilFacingDown() =>
        Assert.All(Sato, ship =>
        {
            var parts = Hauled.Definition(ship.Seed).Parts;
            foreach (var lid in parts.Where(part => part.Look == "junction-lid"))
            {
                var box = parts.Single(part => part.Id == lid.Id.Replace("lid", "box", Ord));
                var sign = Assert.Single(lid.Signs);

                Assert.True(lid.Center.Y < box.Center.Y);
                Assert.Equal("JUNCTION", sign.Text);
                Assert.Equal(SignFacing.Lid, sign.Facing);
                Assert.True(sign.At.Y <= lid.Center.Y);
            }
        });

    [Fact]
    [Trait("Example", "E2")]
    public static void Define_TheStubs_ReachOutOfBothSidesOfTheBodyAndAreClippedToIt() =>
        Assert.All(Sato, ship =>
        {
            var definition = Hauled.Definition(ship.Seed);
            foreach (var box in definition.Parts.Where(part => part.Look == "junction-box"))
            {
                var stubs = definition.Parts.Where(part => part.Id.StartsWith(Stubs(box), Ord)).ToList();

                Assert.Equal(2, stubs.Count);
                Assert.Contains(stubs, stub => stub.Center.X < box.Center.X);
                Assert.Contains(stubs, stub => stub.Center.X > box.Center.X);
                Assert.All(stubs, stub => Assert.Contains(
                    definition.Joints,
                    joint => joint.Kind == JointKind.Clip && joint.A == box.Id && joint.B == stub.Id));
            }
        });

    private static StringComparison Ord => StringComparison.Ordinal;

    private static string Stubs(PartDefinition box) => string.Concat(box.Id[..box.Id.IndexOf("box", Ord)], "stub-");
}
