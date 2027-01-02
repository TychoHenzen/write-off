using System.Numerics;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryLogTests
{
    [Fact]
    public static void Reads_ANewFragment_ReturnsItOnce()
    {
        var log = new StoryLog(Storied.Story);

        var first = log.Reads(["note-1"]);
        var again = log.Reads(["note-1"]);

        Assert.Equal(["note-1"], first.Select(fragment => fragment.Id));
        Assert.Empty(again);
    }

    [Fact]
    public static void Reads_AnUnknownId_IsIgnored()
    {
        var log = new StoryLog(Storied.Story);

        Assert.Empty(log.Reads(["no-such-fragment"]));
        Assert.Empty(log.Read);
    }

    [Fact]
    public static void Places_FragmentsThatNameNoPlace_ListNone()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["note-1", "tally-bunk"]);

        Assert.Empty(log.Places);
    }

    [Fact]
    public static void Places_AFragmentNamingAPlace_ListsItsAnchor()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);

        Assert.Equal(["beacon"], log.Places.Select(anchor => anchor.Id));
    }

    private static AnchorWreck? BeaconSeenFrom(StoryLog log, float metres) =>
        log.PlaceNear(
            Storied.Story.AnchorOf("beacon").Spot.Position + new Vector3(metres, 0, 0), Storied.Story.NearMetres);

    [Fact]
    [Trait("Example", "E6")]
    public static void PlaceNear_ByAMarkedAnchorWreck_NamesThePlace()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);

        var near = BeaconSeenFrom(log, Storied.Story.NearMetres / 2);

        Assert.Equal("Old salvage beacon", near!.Name);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void PlaceNear_ByAnAnchorWreckNoFragmentNamed_NamesNothing()
    {
        Assert.Null(BeaconSeenFrom(new StoryLog(Storied.Story), 0));
    }

    [Fact]
    public static void PlaceNear_FartherThanTheRange_NamesNothing()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);

        Assert.Null(BeaconSeenFrom(log, Storied.Story.NearMetres * 2));
    }

    [Fact]
    public static void PlaceNear_UsesTheWrecksCurrentPhysicalPose()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);
        var beacon = Storied.Story.AnchorOf("beacon");
        var moved = beacon.Spot.Position + new Vector3(500, 0, 0);

        var found = log.PlaceNear(moved, 1, new Dictionary<int, Vector3> { [beacon.Spot.Seed] = moved });

        Assert.Equal(beacon.Id, found?.Id);
    }
}
