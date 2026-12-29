using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The checks the drop point list passes, on <see cref="Drops.Rules"/> with its list changed.</summary>
public sealed class DropPointChecksTests
{
    [Fact]
    public static void Problems_OneBinPerStreamAndOneOfEachOther_None() => Assert.Empty(Drops.WithRecovery.Problems());

    [Fact]
    public static void Problems_StreamWithNoBin_NamesTheStream() =>
        Assert.Equal(["drop_points has no bin for light_alloy"], With([Drops.FerrousBin, .. Drops.Others]));

    [Fact]
    public static void Problems_BinOfAnUnlistedStream_NamesTheStream() =>
        Assert.Equal(
            ["drop_points has a bin for copper, which is not a listed material"],
            With([Drops.FerrousBin, Drops.AlloyBin, Drops.Bin("copper", 20), .. Drops.Others]));

    [Fact]
    public static void Problems_TwoBinsOfOneStream_SaysSo() =>
        Assert.Equal(
            ["drop_points lists ferrous_bin more than once", "drop_points bins lists ferrous more than once"],
            With([Drops.FerrousBin, Drops.FerrousBin, Drops.AlloyBin, .. Drops.Others]));

    [Fact]
    public static void Problems_NoChuteAndTwoRacks_NamesBoth() =>
        Assert.Equal(
            [
                "drop_points lists PartsRack more than once",
                "drop_points must hold exactly one parts rack",
                "drop_points must hold exactly one mixed chute",
                "drop_points must hold exactly one strip bench",
                "drop_points must hold exactly one workshop bench",
                "drop_points must hold exactly one shredder",
                "drop_points must hold exactly one recovery bay",
                "drop_points must hold exactly one hazmat locker",
            ],
            With([Drops.FerrousBin, Drops.AlloyBin, Drops.Rack, Drops.Rack, Drops.TankFarm]));

    [Fact]
    public static void Problems_BadPoint_PrefixedWithDropPoints() =>
        Assert.Equal(
            ["drop_points.PartsRack is not a bin, so it must not name a material"],
            With(
            [
                Drops.FerrousBin, Drops.AlloyBin, Named(Drops.Rack), Drops.Chute, Drops.TankFarm, Drops.Bench,
                Drops.Workshop, Drops.Shredder, Drops.Recovery, Drops.Hazmat,
            ]));

    private static DropPoint Named(DropPoint point) => point with { MaterialId = "x" };

    private static IEnumerable<string> With(IReadOnlyList<DropPoint> points) =>
        (Drops.Rules with { DropPoints = points }).Problems();
}
