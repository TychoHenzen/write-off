using System.Numerics;
using WriteOff.Core.Ring;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ring;

public sealed class RingLayoutTests
{
    private static readonly RingLayout Ring = DataFile.Load<RingLayout>("ring.json");

    private static readonly IReadOnlyList<Grain> Grains = Ring.Grains([]);

    [Fact]
    public static void RingJson_Loads_FarOutsideTheBay() => Assert.True(Ring.Origin.Length() > 1000);

    [Fact]
    public static void Grains_Twice_TheSameGrains() => Assert.Equal(Grains, Ring.Grains([]));

    [Fact]
    public static void Grains_Shipped_MostOfTheCountSurvivesTheClearSpots() =>
        Assert.InRange(Grains.Count, Ring.Debris.Count * 9 / 10, Ring.Debris.Count);

    [Fact]
    public static void Grains_Shipped_AllInsideTheCurvedAnnulus() =>
        Assert.All(Grains, grain =>
        {
            var radial = MathF.Sqrt(MathF.Pow(grain.Position.X, 2)
                + MathF.Pow(grain.Position.Z + Ring.Debris.Radius, 2));
            var along = MathF.Atan2(grain.Position.X, grain.Position.Z + Ring.Debris.Radius) * Ring.Debris.Radius;
            Assert.InRange(radial,
                Ring.Debris.Radius - Ring.Debris.Band.X / 2,
                Ring.Debris.Radius + Ring.Debris.Band.X / 2);
            Assert.InRange(MathF.Abs(grain.Position.Y), 0, Ring.Debris.Band.Y / 2);
            Assert.InRange(MathF.Abs(along), 0, Ring.Debris.Band.Z / 2);
        });

    [Fact]
    public static void Grains_Shipped_NoneNearAWreck() => ExpectClearance(Grains, Ring.Wrecks);

    [Fact]
    public static void Grains_Shipped_SomeIceAndSomeRock() =>
        Assert.Equal([GrainKind.Rock, GrainKind.Ice], Grains.Select(grain => grain.Kind).Distinct().Order());

    [Fact]
    public static void Grains_Shipped_MostAreSmall()
    {
        var middle = (Ring.Debris.Smallest + Ring.Debris.Largest) / 2;

        var small = Grains.Count(grain => MathF.Max(grain.Size.X, MathF.Max(grain.Size.Y, grain.Size.Z)) < middle);

        Assert.True(small > Grains.Count / 2, $"{small} of {Grains.Count} grains are small");
    }

    [Theory]
    [InlineData("\"count\": 4000", "\"count\": 0", "debris.count must be above 0")]
    [InlineData("\"radius\": 2200", "\"radius\": 0", "debris.radius must be above 0")]
    [InlineData("\"largest\": 9", "\"largest\": 0.1", "debris.largest must not be below debris.smallest")]
    [InlineData("\"ice_share\": 0.35", "\"ice_share\": 2", "debris.ice_share must be from 0 to 1")]
    [InlineData("\"ice_share\": 0.35", "\"ice_share\": -0.5", "debris.ice_share must be from 0 to 1")]
    [InlineData("\"clearance\": 45", "\"clearance\": 0", "debris.clearance must be above 0")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<RingLayout>("ring.json", new(find, replace)),
            StringComparison.Ordinal);

    [Fact]
    public static void Parse_NoWrecks_FailsNamingThem()
    {
        var broken = Ring with { Wrecks = [] };

        Assert.Equal(["wrecks must list at least one wreck"], broken.Problems());
    }

    [Fact]
    public static void Grains_BesideTheStorysWrecks_NoneNearOne()
    {
        var story = Storied.World(Storied.Story.WorldSeed).Spots;

        var grains = Ring.Grains(story);

        ExpectClearance(grains, story);
    }

    private static void ExpectClearance(IReadOnlyList<Grain> grains, IEnumerable<WreckSpot> wrecks)
    {
        var spots = wrecks.Select(wreck => Ring.Debris.OnBand(wreck.Position)).ToList();
        Assert.All(grains, grain =>
            Assert.All(spots, spot => Assert.True(Vector3.Distance(spot, grain.Position) > Ring.Debris.Clearance)));
    }
}
