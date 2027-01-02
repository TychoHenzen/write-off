using System.Numerics;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class RingMapTests
{
    private static readonly StoryWorld World = Storied.World(Storied.Story.WorldSeed);

    private static IReadOnlyList<MapMark> Marks(StoryLog log) =>
        RingMap.Of(Storied.Ring, RingMap.Scattered(World, RingMap.InFiles(Storied.Ring, World)), log);

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_BeforeAnyFragmentIsRead_MarksNoPlace()
    {
        var marks = Marks(new StoryLog(Storied.Story));

        Assert.DoesNotContain(marks, mark => mark.Kind == MapMarkKind.Place);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_AfterAFragmentNamingAPlaceIsRead_MarksThePlaceWhereItsWreckLies()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);

        var mark = Assert.Single(Marks(log), candidate => candidate.Kind == MapMarkKind.Place);

        var beacon = Storied.Story.AnchorOf("beacon");
        Assert.Equal(beacon.Name, mark.Label);
        var physical = Storied.Ring.OnBand(beacon.Spot).Position;
        Assert.Equal(new Vector2(physical.X, physical.Z), mark.At);
        Assert.Equal($"place:{beacon.Id}", mark.Id);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_AtTheMarkedPlace_AnAnchorWreckHoldsTheNextKeyFragment()
    {
        var named = Storied.Fragment("pods-away").Place!;
        var anchor = Storied.Story.AnchorOf(named);

        var host = Assert.Single(World.Hosts, candidate => candidate.Spot.Position == anchor.Spot.Position);

        Assert.Equal(named, host.Anchor);
        Assert.Contains(host.Held, held => held.Id == "beacon-ledger");
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_FollowingTheStoryFromWreckToWreck_MarksEachPlaceTheFragmentsNamed()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away", "beacon-ledger"]);

        var places = Marks(log).Where(mark => mark.Kind == MapMarkKind.Place).Select(mark => mark.Label);

        Assert.Equal(["Old salvage beacon", "Scratched tally"], places);
    }

    [Fact]
    public static void Of_AnyLog_MarksTheStationAndEveryWreckAdrift()
    {
        var marks = Marks(new StoryLog(Storied.Story));

        var scattered = World.Hosts.Count(host => host.Anchor is null);
        Assert.Single(marks, mark => mark.Kind == MapMarkKind.Station);
        Assert.Equal(Storied.Ring.Wrecks.Count + scattered, marks.Count(mark => mark.Kind == MapMarkKind.Wreck));
    }

    [Fact]
    public static void Of_TheStation_LiesWhereTheBayIsFromTheRingsOrigin()
    {
        var station = Marks(new StoryLog(Storied.Story)).Single(mark => mark.Kind == MapMarkKind.Station);

        Assert.Equal(new Vector2(-Storied.Ring.Origin.X, -Storied.Ring.Origin.Z), station.At);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void ShuttleAt_AShuttleInTheRing_MarksWhereItFlies()
    {
        var mark = RingMap.ShuttleAt(new Vector3(-700, 5, 710));

        Assert.Equal(MapMarkKind.Shuttle, mark.Kind);
        Assert.Equal(new Vector2(-700, 710), mark.At);
        Assert.Equal("shuttle", mark.Id);
    }

    [Fact]
    public static void Band_IsTheRingFilesBandAroundItsOrigin()
    {
        var band = RingMap.Band(Storied.Ring);

        Assert.True(band.Corners.Count > 4);
        var radii = band.Corners.Select(point => MathF.Sqrt(
            point.X * point.X + (point.Y + Storied.Ring.Debris.Radius) * (point.Y + Storied.Ring.Debris.Radius)));
        Assert.Equal(Storied.Ring.Debris.Radius - Storied.Ring.Debris.Band.X / 2, radii.Min(), 2);
        Assert.Equal(Storied.Ring.Debris.Radius + Storied.Ring.Debris.Band.X / 2, radii.Max(), 2);
    }

    [Fact]
    public static void Of_AdriftWrecks_UsesStableSeedIdsEvenWhenLabelsMatch() =>
        Assert.Equal(
            Storied.Ring.Wrecks.Select(wreck => wreck.Seed)
                .Concat(World.Hosts.Where(host => host.Anchor is null).Select(host => host.Spot.Seed))
                .Select(seed => $"wreck:{seed}").Order(),
            Marks(new StoryLog(Storied.Story))
                .Where(mark => mark.Kind == MapMarkKind.Wreck).Select(mark => mark.Id).Order());
}
