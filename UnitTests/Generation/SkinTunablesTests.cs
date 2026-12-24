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
