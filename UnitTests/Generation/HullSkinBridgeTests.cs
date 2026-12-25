using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A canopy with a dark window band stands on a Halvorsen bridge, in the skin and above its roof.</summary>
public sealed class HullSkinBridgeTests
{
    private static readonly IReadOnlyList<int> Halvorsen = Hauled.HaulerSeeds(ShipMaker.HalvorsenYards, 12);

    private const string Canopy = "skin-hull-canopy-";

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_HoldsTheBridgeRoomAndItsFittingsInsideTheSkin()
    {
        foreach (var seed in Halvorsen)
        {
            var (_, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var bridge = run.Rooms[0];
            var boxes = Hauled.BoxParts(seed).Select(Hauled.Bounds)
                .Where(box => box.Center.Z > bridge.Start && box.Center.Z < bridge.End);
            var outside = boxes.SelectMany(Corners)
                .Where(corner => !SkinRings.Holds(SkinRings.At(rings, corner.Z), new Vector2(corner.X, corner.Y)));

            Assert.NotEmpty(boxes);
            Assert.Empty(outside.Select(corner => $"seed {seed}: {corner}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_StandsACanopyAboveTheMainRoofOverTheBridgeRoom()
    {
        foreach (var seed in Halvorsen)
        {
            var (_, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var bridge = run.Rooms[0];
            var corners = Slab(seed, "top").Slab!.Corners;
            var (front, back) = (corners.Min(corner => corner.Z), corners.Max(corner => corner.Z));
            var roof = SkinRings.At(rings, back);

            Assert.InRange(front, bridge.Start, bridge.End);
            Assert.InRange(back, bridge.Start, bridge.End);
            Assert.All(corners, corner => Assert.True(corner.Y > SkinRings.At(rings, corner.Z).Apex + 0.5f));
            var width = corners.Max(corner => corner.X) - corners.Min(corner => corner.X);
            Assert.InRange(width / SkinRings.Width(roof), 0.4f, 0.6f);
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_PutsADarkWindowBandAcrossTheCanopysFrontAndSides()
    {
        foreach (var seed in Halvorsen)
        {
            var windows = Hauled.Definition(seed).Parts.Where(part => part.Look == SkinParts.WindowLook).ToList();

            Assert.Equal(
                [$"{Canopy}front-window", $"{Canopy}left-window", $"{Canopy}right-window"],
                windows.Select(part => part.Id).Order());
            Assert.All(windows, part => Assert.Equal(PartKind.Plate, part.Kind));
            Assert.All(windows, part => Assert.NotNull(part.Slab));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAMeridianHauler_HasNoCanopy()
    {
        foreach (var seed in Hauled.HaulerSeeds(ShipMaker.MeridianKinetic, 12))
        {
            var parts = Hauled.Definition(seed).Parts;

            Assert.DoesNotContain(parts, part => part.Id.StartsWith(Canopy, StringComparison.Ordinal));
        }
    }

    private static PartDefinition Slab(int seed, string name) =>
        Hauled.Definition(seed).Parts.Single(part => part.Id == $"{Canopy}{name}");

    private static IEnumerable<Vector3> Corners(WriteOff.Core.Geometry.Box box) =>
        Enumerable.Range(0, 8).Select(at => box.Center + (box.Size / 2 * new Vector3(
            (at & 1) == 0 ? -1 : 1, (at & 2) == 0 ? -1 : 1, (at & 4) == 0 ? -1 : 1)));
}
