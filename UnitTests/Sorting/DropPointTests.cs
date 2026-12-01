using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

public sealed class DropPointTests
{
    [Fact]
    public static void Problems_BinNamingAStream_None() => Assert.Empty(Drops.AlloyBin.Problems());

    [Fact]
    public static void Problems_RackNamingNoStream_None() => Assert.Empty(Drops.Rack.Problems());

    [Fact]
    public static void Problems_BinNamingNoStream_SaysItMust() =>
        Assert.Equal(
            ["ferrous_bin is a bin, so it must name a material"],
            (Drops.FerrousBin with { MaterialId = null }).Problems());

    [Fact]
    public static void Problems_ChuteNamingAStream_SaysItMustNot() =>
        Assert.Equal(
            ["MixedChute is not a bin, so it must not name a material"],
            (Drops.Chute with { MaterialId = "ferrous" }).Problems());

    [Fact]
    public static void Problems_BinOfABlankStream_AsksForAnExample() =>
        Assert.Equal(
            ["ferrous_bin.material: a material must be a non-empty string, such as \"ferrous\""],
            (Drops.FerrousBin with { MaterialId = "" }).Problems());

    [Fact]
    public static void Problems_FlatBox_NamesTheAxis() =>
        Assert.Equal(
            ["TankFarm.size.y must be above 0, was 0"],
            (Drops.TankFarm with { Size = new Vector3(2, 0, 2) }).Problems());

    [Fact]
    public static void Material_Bin_TheStreamItTakes() => Assert.Equal(Streams.LightAlloy, Drops.AlloyBin.Material);

    [Fact]
    public static void Material_NotABin_NoStream() => Assert.Equal(new Material(string.Empty), Drops.Rack.Material);

    [Theory]
    [InlineData(DropKind.PartsRack, "Parts rack")]
    [InlineData(DropKind.MixedChute, "Mixed chute")]
    [InlineData(DropKind.TankFarm, "Tank farm")]
    [InlineData(DropKind.StripBench, "Strip bench")]
    public static void Title_NotABin_TheKindInWords(DropKind kind, string expected) =>
        Assert.Equal(expected, Drops.Point(kind, 0).Title);

    [Fact]
    public static void Title_Bin_TheStreamItTakes() => Assert.Equal("Light alloy bin", Drops.AlloyBin.Title);

    [Fact]
    public static void Box_TheCentreAndSize() =>
        Assert.Equal(new Box(new Vector3(4, 0, 0), new Vector3(2, 2, 2)), Drops.AlloyBin.Box);
}
