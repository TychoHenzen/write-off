using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Generation;

/// <summary>A hauler's hull tells its maker by its outline alone: Halvorsen's slabs, Meridian's tubes.</summary>
public sealed class HullSkinMakerTests
{
    // Seed 1 is a Halvorsen hauler and seed 2 a Meridian one.
    private const int Halvorsen = 1;
    private const int Meridian = 2;

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAHalvorsenHauler_IsFlatSlabsAtRightAnglesAndFortyFiveDegrees()
    {
        var angles = Rings(Halvorsen).SelectMany(SkinRings.Angles);

        Assert.All(angles, angle => Assert.InRange(Math.Abs(angle - (45 * MathF.Round(angle / 45))), 0, 0.01f));
        Assert.All(Rings(Halvorsen), ring => Assert.Equal(8, ring.Count));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAMeridianHauler_IsATubeOfAtLeastTwentySidesAtOtherAngles()
    {
        var sides = Hauled.Tunables.Makers.MeridianKinetic.Skin.Sides;

        Assert.InRange(sides ?? 0, 20, 64);
        Assert.All(Rings(Meridian), ring => Assert.Equal(sides, ring.Count));
        Assert.Contains(Rings(Meridian).SelectMany(SkinRings.Angles), angle => Math.Abs((angle % 45) - 22.5f) < 20);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAMeridianHauler_WearsARaisedRingOnTheTubeAtEveryJoint()
    {
        var scale = Hauled.Tunables.Makers.MeridianKinetic.Skin.JointScale;
        var (_, _, bare) = Spine(Meridian, SkinRings.NoCollars(Hauled.Tunables));
        var (_, run, rings) = Spine(Meridian, Hauled.Tunables);

        foreach (var aft in run.Rooms.Skip(1))
        {
            var joint = SkinRings.Width(SkinRings.At(rings, aft.Start));
            var tube = SkinRings.Width(SkinRings.At(bare, aft.Start));

            Assert.Equal(scale, joint / tube, 0.002f);
        }

        Assert.InRange(scale, 1.1f, 1.15f);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAHalvorsenHauler_HasAFlatRoofAndSidesAndALargeChineBelow()
    {
        var skin = Hauled.Tunables.Makers.HalvorsenYards.Skin;

        Assert.True(skin.BottomChamfer > 3 * skin.Chamfer);
        Assert.All(Rings(Halvorsen), ring =>
        {
            Assert.Equal(ring.Corner(3).Y, ring.Corner(4).Y, 0.01f);
            Assert.Equal(ring.Corner(1).X, ring.Corner(2).X, 0.01f);
            Assert.True(ring.Corner(1).Y - ring.Corner(0).Y > 3 * (ring.Corner(3).Y - ring.Corner(2).Y));
        });
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAHalvorsenHauler_WearsNoCollarAtItsJoints()
    {
        var (_, run, rings) = Spine(Halvorsen, Hauled.Tunables);
        var (_, _, bare) = Spine(Halvorsen, SkinRings.NoCollars(Hauled.Tunables));

        Assert.All(run.Rooms.Skip(1), aft => Assert.Equal(
            SkinRings.Width(SkinRings.At(bare, aft.Start)),
            SkinRings.Width(SkinRings.At(rings, aft.Start)),
            0.001f));
    }

    private static IEnumerable<SkinRing> Rings(int seed) => SkinRings.Of(seed).Runs.SelectMany(each => each.Rings);

    private static Spined Spine(int seed, GeneratorTunables tunables)
    {
        var (plan, runs) = SkinRings.Of(seed, tunables);
        return new Spined(plan, runs[0].Run, runs[0].Rings);
    }

    private sealed record Spined(HullPlan Plan, Core.Generation.Hull.SkinRun Run, IReadOnlyList<SkinRing> Rings);
}
