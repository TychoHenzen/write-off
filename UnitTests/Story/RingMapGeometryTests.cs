using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class RingMapGeometryTests
{
    private static readonly StoryWorld World = Storied.World(Storied.Story.WorldSeed);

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
    public static void Of_AdriftWrecks_UsesStableSeedIdsEvenWhenLabelsMatch()
    {
        var seeds = Storied.Ring.Wrecks.Select(wreck => wreck.Seed)
            .Concat(World.Hosts.Where(host => host.Anchor is null).Select(host => host.Spot.Seed));
        var expected = seeds.Select(seed => $"wreck:{seed}").Order();
        var adrift = RingMap.InFiles(Storied.Ring, World);
        var marks = RingMap.Scattered(World, adrift);
        var actual = RingMap.Of(new RingMap.Snapshot(Storied.Ring, marks, new StoryLog(Storied.Story), []))
            .Where(mark => mark.Kind == MapMarkKind.Wreck).Select(mark => mark.Id).Order();

        Assert.Equal(expected, actual);
    }
}
