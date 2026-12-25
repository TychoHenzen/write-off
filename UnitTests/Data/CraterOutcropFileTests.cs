using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// The shipped outcrop, the rock the evidence board hangs on, stands inside the fence behind the workshop bench, and
/// stays clear of everything the player flies to or works at. It is judged by the box its lumps can reach, so the
/// checks hold whatever the noise does.
/// </summary>
public sealed class CraterOutcropFileTests
{
    private static readonly CraterLayout Crater = DataFile.Load<CraterLayout>("crater.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    private static readonly Box Reach = new(Crater.Outcrop.Center, Crater.Outcrop.Reach * 2);

    private static readonly IReadOnlyList<DropPoint> DropPoints =
        DataFile.Load<SortingRules>("sorting.json").DropPoints;

    [Fact]
    public static void CraterJson_Outcrop_StandsInsideTheFence()
    {
        var interior = new Box(Vector3.Zero, Bay.InteriorSize);

        Assert.True(interior.Contains(Reach.Center - (Reach.Size / 2)));
        Assert.True(interior.Contains(Reach.Center + (Reach.Size / 2)));
    }

    [Fact]
    public static void CraterJson_Outcrop_StandsBehindTheWorkshopBench()
    {
        var bench = DropPoints.Single(point => point.Id == "workshop_bench").Box;

        Assert.True(Reach.Center.Z - (Reach.Size.Z / 2) > bench.Center.Z + (bench.Size.Z / 2));
    }

    [Fact]
    public static void CraterJson_Outcrop_LeavesEveryDropPointClear()
    {
        var crowded = DropPoints.Where(point => point.Box.Overlaps(Reach)).Select(point => point.Id);

        Assert.Empty(crowded);
    }

    [Fact]
    public static void CraterJson_Outcrop_LeavesTheSpawnAndTheCaptureZoneClear()
    {
        Assert.False(Reach.Contains(Bay.PlayerSpawn));
        Assert.False(Reach.Overlaps(Bay.CaptureZone));
    }

    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void CraterJson_Outcrop_LeavesTheDockedHaulerClear(string name)
    {
        var corners = Haulers.Graph(name).Parts.SelectMany(part => part.Shape.Corners());

        var wreck = Box.Around(corners.Select(corner => corner + Bay.ShipOrigin));

        Assert.False(Reach.Overlaps(wreck), $"{name} may reach the outcrop.");
    }
}
