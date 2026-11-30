using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Bay;

public sealed class BayLayoutTests
{
    private static readonly BayLayout Layout = new()
    {
        InteriorSize = new(10, 6, 20),
        WallThickness = 1,
        PlayerSpawn = new(0, 0, 5),
    };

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
