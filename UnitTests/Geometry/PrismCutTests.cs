using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>
/// A wall panel 0.1 m thick along X, 3 m tall along Y and 4 m long along Z, centered on the origin. Its outline runs
/// along Y and Z.
/// </summary>
public sealed class PrismCutTests
{
    private static readonly Prism Panel = Prism.FromBox(Vector3.Zero, new Vector3(0.1f, 3, 4));

    private static readonly Plane AtZ1 = new(Vector3.UnitZ, -1);

    [Fact]
    public static void Of_PlaneAcrossThePanel_FrontAndBackHalves()
    {
        var cut = PrismCut.Of(Panel, AtZ1)!;

        Assert.Equal(3, cut.Front.Outline.Area, 5);
        Assert.Equal(9, cut.Back.Outline.Area, 5);
        Assert.Equal(Panel.Thickness, cut.Front.Thickness);
        Assert.Equal(Panel.Origin, cut.Back.Origin);
    }

    [Fact]
    public static void Of_PlaneAcrossThePanel_LengthIsTheCutAcrossTheOutline() =>
        Assert.Equal(3, PrismCut.Of(Panel, AtZ1)!.Length, 5);

    [Fact]
    public static void Of_PlaneAlongThePanel_Null() => Assert.Null(PrismCut.Of(Panel, new Plane(Vector3.UnitX, 0)));

    [Fact]
    public static void Of_PlaneBeyondThePanel_Null() => Assert.Null(PrismCut.Of(Panel, new Plane(Vector3.UnitZ, -5)));

    [Fact]
    public static void Of_ObliquePlane_CutsWhereItMeetsTheMidPlane()
    {
        var cut = PrismCut.Of(Panel, new Plane(Vector3.Normalize(new Vector3(1, 0, 1)), 0))!;

        Assert.Equal(6, cut.Front.Outline.Area, 5);
        Assert.Equal(3, cut.Length, 5);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(1)]
    public static void InFront_PointOnOrPastTheCut_InFront(float z) =>
        Assert.True(PrismCut.Of(Panel, AtZ1)!.InFront(new Vector3(0.05f, 0.5f, z)));

    [Fact]
    public static void InFront_PointBehindTheCut_NotInFront() =>
        Assert.False(PrismCut.Of(Panel, AtZ1)!.InFront(new Vector3(0.05f, 0.5f, 0)));
}
