using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolTunablesTests
{
    private static readonly ToolTunables Set = ToolNumbers.Set;

    [Fact]
    public static void Problems_ShippedShape_None() => Assert.Empty(Set.Problems());

    [Fact]
    public static void Problems_DriverWithAWeldTime_SaysTheDriverCannotUndoWelds() =>
        Assert.Equal(
            ["driver.weld must be left out: the driver cannot undo a weld"],
            (Set with { Driver = Set.Driver with { Weld = 1 } }).Problems());

    [Fact]
    public static void Problems_CutterModeWithoutAWeldTime_NamesTheMode()
    {
        var cutter = Set.Cutter with { Precision = Set.Driver, Lance = Set.Driver };

        Assert.Equal(
            ["cutter.precision.weld is missing", "cutter.lance.weld is missing"],
            (Set with { Cutter = cutter }).Problems());
    }

    [Fact]
    public static void Problems_EveryNumberZero_NamesEachOne()
    {
        var none = new JointSeconds { Weld = 0, Bolt = 0, Clip = 0 };
        var slice = new SliceTunables { Precision = 0, Lance = 0, MinArea = 0 };
        var cutter = new CutterTunables { Precision = none, Lance = none, LanceSlag = 0, Slice = slice };
        var driver = none with { Weld = null };
        var drain = new DrainTunables { Hookup = 0, Rate = 0 };
        var broken = new ToolTunables
        {
            Reach = 0,
            PickRadius = 0,
            Driver = driver,
            Surge = 0,
            Cutter = cutter,
            DrainKit = drain,
        };

        Assert.Equal(
            [
                "reach", "pick_radius", "surge", "driver.bolt", "driver.clip", "cutter.precision.weld",
                "cutter.precision.bolt",
                "cutter.precision.clip", "cutter.lance.weld", "cutter.lance.bolt", "cutter.lance.clip",
                "cutter.lance_slag", "cutter.slice.precision", "cutter.slice.lance", "cutter.slice.min_area",
                "drain_kit.hookup", "drain_kit.rate",
            ],
            broken.Problems().Select(problem => problem.Split(' ')[0]));
    }

    [Theory]
    [InlineData(JointKind.Weld, null)]
    [InlineData(JointKind.Bolt, 1.5f)]
    [InlineData(JointKind.Clip, 0.5f)]
    public static void For_DriverTimes_ByKind(JointKind kind, float? expected) =>
        Assert.Equal(expected, Set.Driver.For(kind));

    [Fact]
    public static void For_UnknownKind_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Set.Driver.For((JointKind)9));
}
