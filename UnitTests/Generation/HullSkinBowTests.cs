using WriteOff.Core.Generation;
using WriteOff.Core.Generation.Hull;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A Halvorsen bow is one taper from the bridge's aft wall to a blunt tip with a raked chin.</summary>
public sealed class HullSkinBowTests
{
    // An odd seed gives a Halvorsen hauler.
    private static readonly IReadOnlyList<int> Halvorsen = [1, 3, 5, 7, 9, 11];

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_StartsTheNoseTaperAtTheBridgesAftWallAndEndsItAtTheTip()
    {
        foreach (var seed in Halvorsen)
        {
            var (plan, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var bow = SkinBow.Of(Skinning.For(new ShipDraft(plan.Tunables.BoltInset), plan), run)!;
            var straight = SkinRings.Of(seed, WithoutBow()).Runs[0].Rings;

            Assert.Equal(run.Rooms[0].End, bow.Aft);
            Assert.Equal(rings[0].Z, bow.Tip, 0.01f);
            Assert.Contains(rings, ring => Math.Abs(ring.Z - bow.Aft) < 0.01f);
            var (flat, tapered) = (SkinRings.At(straight, bow.Aft), SkinRings.At(rings, bow.Aft));
            Assert.Equal(SkinRings.Width(flat), SkinRings.Width(tapered), 0.01f);
            Assert.InRange((bow.Aft - bow.Tip) / run.Length, 0.15f, 0.25f);
            Assert.True(SkinRings.Width(rings[0]) / SkinRings.Width(SkinRings.At(rings, bow.Aft)) < 0.45f);
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_NarrowsSteadilyFromTheAftWallToTheTip()
    {
        foreach (var seed in Halvorsen)
        {
            var (_, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var taper = rings.Where(ring => ring.Z <= run.Rooms[0].End + 0.01f).ToList();

            Assert.True(taper.Count >= 3, $"seed {seed}: {taper.Count} stations in the taper");
            Assert.All(taper.Zip(taper.Skip(1)), pair => Assert.True(
                SkinRings.Width(pair.First) < SkinRings.Width(pair.Second),
                $"seed {seed}: the taper widens at {pair.First.Z}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_KeepsTheRoofNearlyLevelAheadOfTheBridgeAndRaisesTheFloor()
    {
        foreach (var seed in Halvorsen)
        {
            var (_, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var (tip, front) = (rings[0], SkinRings.At(rings, run.Rooms[0].Start));

            Assert.True(Math.Abs(tip.Apex - front.Apex) < 0.5f, $"seed {seed}: the roof drops over the nose");
            var chin = tip.Ring.Min(corner => corner.Y) - front.Ring.Min(corner => corner.Y);
            Assert.True(chin > 2, $"seed {seed}: the floor rises only {chin} m");
        }
    }

    private static GeneratorTunables WithoutBow() => Hauled.Tunables with
    {
        Makers = Hauled.Tunables.Makers with
        {
            HalvorsenYards = Hauled.Tunables.Makers.HalvorsenYards with
            {
                Skin = Hauled.Tunables.Makers.HalvorsenYards.Skin with { Bow = null },
            },
        },
    };
}
