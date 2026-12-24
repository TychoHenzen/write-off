using System.Numerics;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class RingMapTests
{
    private static readonly StoryWorld World = Storied.World(Storied.Story.WorldSeed);

    private static IReadOnlyList<AdriftWreck> Adrift => RingMap.Scattered(World, RingMap.InFiles(Storied.Ring, World));

    private static IReadOnlyList<MapMark> Marks(StoryLog log) => RingMap.Of(Storied.Ring, Adrift, log);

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
        Assert.Equal(new Vector2(beacon.Spot.Position.X, beacon.Spot.Position.Z), mark.At);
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
    [Trait("Example", "E6")]
    public static void Of_AWreckTheJawsTook_LeavesTheMap()
    {
        var taken = Adrift[0];
        var left = Adrift.Where(wreck => wreck != taken).ToList();

        var marks = RingMap.Of(Storied.Ring, left, new StoryLog(Storied.Story));

        Assert.Equal(Adrift.Count - 1, marks.Count(mark => mark.Kind == MapMarkKind.Wreck));
        var where = new Vector2(taken.At.X, taken.At.Z);
        Assert.DoesNotContain(marks, mark => mark.Kind == MapMarkKind.Wreck && mark.At == where);
    }

    [Fact]
    public static void Scattered_EveryWreckInTheFiles_LeavesOutTheAnchorWrecks()
    {
        var anchors = World.Hosts.Where(host => host.Anchor is not null).Select(host => host.Spot.Seed).ToList();

        var shown = RingMap.Scattered(World, RingMap.InFiles(Storied.Ring, World));

        Assert.NotEmpty(anchors);
        Assert.All(shown, wreck => Assert.DoesNotContain(wreck.Seed, anchors));
        Assert.Equal(Storied.Ring.Wrecks.Count + World.Hosts.Count(host => host.Anchor is null), shown.Count);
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
    }

    [Fact]
    public static void Band_IsTheRingFilesBandAroundItsOrigin()
    {
        var band = RingMap.Band(Storied.Ring);

        Assert.Equal(new Vector2(-Storied.Ring.Debris.Band.X, -Storied.Ring.Debris.Band.Z) / 2, band.Low);
        Assert.Equal(-band.Low, band.High);
    }
}
