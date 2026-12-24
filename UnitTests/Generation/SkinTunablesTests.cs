using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>What a maker's skin must say before the generator can build with it.</summary>
public sealed class SkinTunablesTests
{
    private static readonly SkinTunables Slabs = Hauled.Tunables.Makers.HalvorsenYards.Skin;

    private static readonly SkinTunables Tubes = Hauled.Tunables.Makers.MeridianKinetic.Skin;

    [Fact]
    public static void Problems_AnEmptyNose_SaysItNeedsARing() =>
        Assert.Contains("skin.nose needs at least one ring", (Slabs with { Nose = [] }).Problems("skin"));

    [Fact]
    public static void Problems_TheShippedSkins_AreNone()
    {
        Assert.Empty(Slabs.Problems("skin").Concat(Slabs.SlabProblems("skin")));
        Assert.Empty(Tubes.Problems("skin").Concat(Tubes.TubeProblems("skin")));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Slabs_RampEachChangeOverFiveMetresOrAThirdOfTheShorterModule()
    {
        Assert.True(Slabs.RampLength >= 5);
        Assert.InRange(Slabs.RampShare ?? 0, 0.33f, 0.5f);
        Assert.Null(Tubes.RampLength);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Slabs_NarrowTheBowOverAtLeastThreeRingsToAboutAThirdOfTheBridge()
    {
        var rings = Slabs.Nose.OrderBy(ring => ring.Along).ToList();

        Assert.True(rings.Count >= 3);
        Assert.Equal(1, rings[^1].Along);
        Assert.InRange(rings[^1].Scale, 0.3f, 0.5f);
        Assert.All(rings.Zip(rings.Skip(1)), pair => Assert.True(pair.First.Scale - pair.Second.Scale > 0.1f));
        Assert.Equal(rings.OrderByDescending(ring => ring.Scale), rings.OrderBy(ring => ring.Along));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -0.1f)]
    public static void Problems_ANegativeRamp_SaysItMustBeZeroOrMore(float length, float share) =>
        Assert.Contains(
            "skin.ramp_length and ramp_share must be 0 or more",
            (Slabs with { RampLength = length, RampShare = share }).Problems("skin"));

    [Fact]
    public static void SlabProblems_NoChamfer_SaysItMustBeAboveZero() =>
        Assert.Contains("skin.chamfer must be above 0, was 0", (Tubes with { Chamfer = null }).SlabProblems("skin"));

    [Fact]
    public static void SlabProblems_NoBottomChamfer_SaysItMustBeAboveZero() =>
        Assert.Contains(
            "skin.bottom_chamfer must be above 0, was 0",
            (Slabs with { BottomChamfer = null }).SlabProblems("skin"));

    [Fact]
    public static void TubeProblems_NoSidesOrRoundness_SaysBothMustBeAboveZero()
    {
        var problems = (Slabs with { Sides = null, Roundness = null }).TubeProblems("skin").ToList();

        Assert.Equal(2, problems.Count);
    }
}
