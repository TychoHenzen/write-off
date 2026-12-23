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
    public static void Skin_OfAMeridianHauler_IsATubeOfManySidesAtOtherAngles()
    {
        var sides = Hauled.Tunables.Makers.MeridianKinetic.Skin.Sides;

        Assert.All(Rings(Meridian), ring => Assert.Equal(sides, ring.Count));
        Assert.Contains(Rings(Meridian).SelectMany(SkinRings.Angles), angle => Math.Abs((angle % 45) - 22.5f) < 20);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Skin_OfAMeridianHauler_ThickensToACollarAtEveryJoint()
    {
        var (_, run, rings) = Spine(Meridian);

        foreach (var (fore, aft) in run.Rooms.Zip(run.Rooms.Skip(1)))
        {
            var collar = SkinRings.Width(SkinRings.At(rings, aft.Start));
            var around = Math.Max(SkinRings.Width(SkinRings.At(rings, (fore.Start + fore.End) / 2)),
                SkinRings.Width(SkinRings.At(rings, (aft.Start + aft.End) / 2)));

            Assert.True(collar > around, $"the joint of {fore.Id} and {aft.Id} is no wider than the modules");
        }
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(Halvorsen)]
    [InlineData(Meridian)]
    public static void Skin_OfEitherMaker_KeepsEachModulesOwnSectionBetweenItsJoints(int seed)
    {
        var (_, run, rings) = Spine(seed);

        foreach (var room in run.Rooms)
        {
            var length = room.End - room.Start;
            var early = SkinRings.At(rings, room.Start + (length * 0.35f));
            var late = SkinRings.At(rings, room.Start + (length * 0.65f));

            Assert.Equal(SkinRings.Width(early), SkinRings.Width(late), 0.001f);
        }
    }

    private static IEnumerable<SkinRing> Rings(int seed) => SkinRings.Of(seed).Runs.SelectMany(each => each.Rings);

    private static Spined Spine(int seed)
    {
        var (plan, runs) = SkinRings.Of(seed);
        return new Spined(plan, runs[0].Run, runs[0].Rings);
    }

    private sealed record Spined(HullPlan Plan, Core.Generation.Hull.SkinRun Run, IReadOnlyList<SkinRing> Rings);
}
