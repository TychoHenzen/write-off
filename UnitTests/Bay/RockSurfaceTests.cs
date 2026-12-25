using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>A smooth ball of radius 10 m around (1, 2, 3), with a mesh fine enough to sit within 0.1 m of it.</summary>
public sealed class RockSurfaceTests
{
    private static readonly RockBall Smooth = Rocks.Ball with { Lumps = [], Rings = 24, Segments = 48 };

    private static readonly RockSurface Surface = new(Smooth);

    private static readonly Vector3 Slant = Vector3.Normalize(new Vector3(1, 0.3f, 0.2f));

    [Fact]
    public static void Reach_FromTheCentreOutward_IsTheRadius() =>
        Assert.InRange(Surface.Reach(Smooth.Center, Slant).GetValueOrDefault(), 9.9f, 10f);

    [Fact]
    public static void Reach_FromOutsideTowardTheBall_StopsAtTheNearSide() =>
        Assert.InRange(Surface.Reach(Smooth.Center - (30 * Slant), Slant).GetValueOrDefault(), 20f, 20.1f);

    [Fact]
    public static void Reach_FromOutsideAwayFromTheBall_IsNull() =>
        Assert.Null(Surface.Reach(Smooth.Center + (30 * Slant), Slant));

    [Fact]
    public static void Reach_StretchedTwiceAlongX_ReachesTwiceAsFarAlongX()
    {
        var wide = new RockSurface(Smooth with { Stretch = new(2, 1, 1) });

        var reach = wide.Reach(Smooth.Center, Vector3.Normalize(new(1, 0.01f, 0.01f)));

        Assert.InRange(reach.GetValueOrDefault(), 19.8f, 20f);
    }

    [Fact]
    public static void Reach_LumpyBall_FollowsTheLumps()
    {
        var lumpy = new RockSurface(Rocks.Ball);

        var reach = lumpy.Reach(Rocks.Ball.Center, Slant).GetValueOrDefault();

        Assert.InRange(reach, 8f, 12f);
    }
}
