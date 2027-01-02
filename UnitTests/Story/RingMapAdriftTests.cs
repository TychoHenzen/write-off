using System.Numerics;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

/// <summary>Which wrecks the ring map marks: those still adrift, and never an anchor wreck no fragment named.</summary>
public sealed class RingMapAdriftTests
{
    private static readonly StoryWorld World = Storied.World(Storied.Story.WorldSeed);

    private static IReadOnlyList<AdriftWreck> Adrift => RingMap.Scattered(World, RingMap.InFiles(Storied.Ring, World));

    [Fact]
    [Trait("Example", "E6")]
    public static void Of_AWreckTheJawsTook_LeavesTheMap()
    {
        var taken = Adrift[0];
        var left = Adrift.Where(wreck => wreck != taken).ToList();

        var marks = RingMap.Of(new RingMap.Snapshot(Storied.Ring, left, new StoryLog(Storied.Story), []));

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
}
