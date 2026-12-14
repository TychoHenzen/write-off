using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped crater holds the work area in open space and has a chamber the suit fits in.</summary>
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
    public static void CraterJson_Spawn_IsDugOut() => Assert.True(CraterRock.DugOut(Bay.PlayerSpawn));

    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void CraterJson_Hauler_IsDugOut(string name)
    {
        var hauler = Haulers.Graph(name);

        var corners = hauler.Parts.SelectMany(part => part.Shape.Corners()).Select(corner => corner + Bay.ShipOrigin);

        Assert.All(corners, corner => Assert.True(CraterRock.DugOut(corner), $"{corner} may be in rock."));
    }

    [Fact]
    public static void CraterJson_DropPoints_AreDugOut()
    {
        var buried = DataFile.Load<SortingRules>("sorting.json").DropPoints
            .Where(point => !Corners(point.Box).All(CraterRock.DugOut))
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

        Assert.True(CraterRock.DugOut(Crater.ChamberCenter + half));
        Assert.True(CraterRock.Solid(Crater.ChamberCenter - half));
    }

    [Fact]
    public static void CraterJson_CaptureZone_HoldsNoSolidRock()
    {
        var points = Corners(Bay.CaptureZone).Append(Bay.CaptureZone.Center);

        Assert.All(points, point => Assert.False(CraterRock.Solid(point), $"{point} may be in rock."));
    }

    [Fact]
    public static void CraterJson_CaptureZone_StandsOverTheBaysMouth()
    {
        var overShip = new Vector3(Bay.ShipOrigin.X, Bay.CaptureZone.Center.Y, Bay.ShipOrigin.Z);

        Assert.True(Bay.CaptureZone.Contains(overShip));
    }

    private static IEnumerable<Vector3> Corners(Box box) => Signs.Select(sign => box.Center + (sign * box.Size / 2));
}
