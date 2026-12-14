using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

public sealed class BayLayoutTests
{
    private static readonly BayLayout Layout = BayLayouts.Small;

    [Fact]
    public static void Problems_SpawnInside_None() => Assert.Empty(Layout.Problems());

    public static TheoryData<Vector3, string> SpawnsOutside { get; } = new()
    {
        { new(0, 0, 10), "player_spawn [0, 0, 10] is not inside the interior" },
        { new(-5.5f, 0, 0), "player_spawn [-5.5, 0, 0] is not inside the interior" },
        { new(0, 3, 0), "player_spawn [0, 3, 0] is not inside the interior" },
    };

    [Theory]
    [MemberData(nameof(SpawnsOutside))]
    public static void Problems_SpawnOnOrPastAWall_NamesIt(Vector3 spawn, string expected) =>
        Assert.Equal([expected], (Layout with { PlayerSpawn = spawn }).Problems());

    [Fact]
    public static void Problems_FlatInteriorAndNoWalls_NamesBoth()
    {
        var flat = Layout with { InteriorSize = new(10, 0, 20), WallThickness = 0, PlayerSpawn = Vector3.Zero };

        var names = flat.Problems().Select(problem => problem.Split(' ')[0]).ToList();

        Assert.Equal(["interior_size.y", "wall_thickness", "player_spawn"], names);
    }

    [Fact]
    public static void Problems_FlatCaptureZone_NamesTheAxis() =>
        Assert.Equal(
            ["capture_zone_size.y"],
            (Layout with { CaptureZoneSize = new(20, 0, 20) }).Problems().Select(problem => problem.Split(' ')[0]));

    // The ship's keel is 1 by 1 by 10 m at its origin, and a 2 m square plate 0.1 m thick rests on top of it. The
    // assembly trims every part by the 0.01 m clearance on each side.
    [Fact]
    public static void BeamSiteFor_Ship_ItsKeelAndBoundsInTheBayFrame()
    {
        var site = Layout.BeamSiteFor(ShipFiles.Assemble(ShipFiles.KeelAndPlate));

        AssertVector.Near(new(1, 0, -2), site.Clamp.Center);
        AssertVector.Near(new(0.98f, 0.98f, 9.98f), site.Clamp.Size);
        AssertVector.Near(new(1, 0.05f, -2), site.Wreck.Center);
        AssertVector.Near(new(1.98f, 1.08f, 9.98f), site.Wreck.Size);
    }

    [Fact]
    public static void Walls_Always_EncloseTheInteriorWithOverlappingCorners() =>
        Assert.Equal(
            [
                new Box(new(5.5f, 0, 0), new(1, 8, 22)),
                new Box(new(-5.5f, 0, 0), new(1, 8, 22)),
                new Box(new(0, 3.5f, 0), new(12, 1, 22)),
                new Box(new(0, -3.5f, 0), new(12, 1, 22)),
                new Box(new(0, 0, 10.5f), new(12, 8, 1)),
                new Box(new(0, 0, -10.5f), new(12, 8, 1)),
            ],
            Layout.Walls());
}
