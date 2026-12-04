using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// The shipped crater holds the work area in open space and has a chamber the suit fits in. A point counts as dug
/// out only when even the lowest lumps of the bite reach past it, so these checks hold whatever the noise does.
/// </summary>
public sealed class CraterFileTests
{
    // The chamber is meant to be big enough for the suit to fly in and turn round.
    private const float LeastChamberWidth = 8;

    private static readonly CraterLayout Crater = DataFile.Load<CraterLayout>("crater.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    private static readonly Vector3[] Signs =
    [
        new(-1, -1, -1), new(1, -1, -1), new(-1, 1, -1), new(1, 1, -1),
        new(-1, -1, 1), new(1, -1, 1), new(-1, 1, 1), new(1, 1, 1),
    ];

    [Fact]
    public static void CraterJson_Spawn_IsDugOut() => Assert.True(DugOut(Bay.PlayerSpawn));

    [Fact]
    public static void CraterJson_Hauler_IsDugOut()
    {
        var hauler = ShipAssembly.Assemble(
            DataFile.Load<ShipDefinition>("hauler.json"),
            DataFile.Load<StructureTunables>("structure.json"),
            "hauler.json");

        var corners = hauler.Parts.SelectMany(part => part.Shape.Corners()).Select(corner => corner + Bay.ShipOrigin);

        Assert.All(corners, corner => Assert.True(DugOut(corner), $"{corner} may be in rock."));
    }

    [Fact]
    public static void CraterJson_DropPoints_AreDugOut()
    {
        var buried = DataFile.Load<SortingRules>("sorting.json").DropPoints
            .Where(point => !Corners(point.Box).All(DugOut))
            .Select(point => point.Id);

        Assert.Empty(buried);
    }

    [Fact]
    public static void CraterJson_Chamber_WideEnoughToTurnRoundIn() =>
        Assert.True(Vector3.Min(Crater.ChamberSize, new Vector3(LeastChamberWidth)) == new Vector3(LeastChamberWidth));

    [Fact]
    public static void CraterJson_Chamber_OpensOntoTheCraterAndEndsInRock()
    {
        var half = new Vector3(0, 0, Crater.ChamberSize.Z / 2);

        Assert.True(DugOut(Crater.ChamberCenter + half));
        Assert.True(SolidRock(Crater.ChamberCenter - half));
    }

    private static bool DugOut(Vector3 point) =>
        point.Y > Bay.Floor && Spread(Crater.Bite, point) < Crater.Bite.Radius - Rise(Crater.Bite);

    private static bool SolidRock(Vector3 point) =>
        Spread(Crater.Asteroid, point) < Crater.Asteroid.Radius - Rise(Crater.Asteroid)
        && Spread(Crater.Bite, point) > Crater.Bite.Radius + Rise(Crater.Bite);

    // How far the point is from the ball's centre once the ball's stretch is undone, which a lump moves by at most its
    // height.
    private static float Spread(RockBall ball, Vector3 point) => ((point - ball.Center) / ball.Stretch).Length();

    private static float Rise(RockBall ball) => ball.Lumps.Sum(layer => layer.Height);

    private static IEnumerable<Vector3> Corners(Box box) => Signs.Select(sign => box.Center + (sign * box.Size / 2));
}
