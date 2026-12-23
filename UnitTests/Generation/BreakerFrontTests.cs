using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// A breaker's lever and panel look away from the wall it is bolted to: aft behind a doorway, into the room inside a
/// module and out from the hull at a pod. A doorway or pod breaker stands thin across the way it faces.
/// </summary>
public sealed class BreakerFrontTests
{
    private static readonly int[] Seeds = [.. Enumerable.Range(1, 40)];

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_AnyHauler_FacesDoorwayAndPodBreakersAlongTheWayTheirBoxIsThin()
    {
        var breakers = Seeds.SelectMany(seed => Hauled.Definition(seed).Parts).Where(part => part.Look == "breaker");

        Assert.All(breakers.Where(part => part.Front == PartFront.Aft), part => Assert.True(part.Size.Z < part.Size.X));
        Assert.All(
            breakers.Where(part => part.Front == PartFront.Outward), part => Assert.True(part.Size.X < part.Size.Z));
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Define_HaulersOfManySeeds_PutABreakerAtEachSite()
    {
        var fronts = Seeds.SelectMany(seed => Hauled.Definition(seed).Parts)
            .Where(part => part.Look == "breaker").Select(part => part.Front ?? PartFront.Room).Distinct();

        Assert.Equal([PartFront.Room, PartFront.Aft, PartFront.Outward], fronts.Order());
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Assemble_HaulerOfSeed1234_KeepsEveryBreakersFront()
    {
        var made = Hauled.Definition(1234).Parts.Where(part => part.Look == "breaker").ToDictionary(part => part.Id);

        var graph = Hauled.Graph(1234).Parts.Where(part => part.Look == "breaker").ToList();

        Assert.Equal(made.Count, graph.Count);
        Assert.All(graph, part => Assert.Equal(made[part.Id.Value].Front ?? PartFront.Room, part.Front));
        Assert.Contains(graph, part => part.Front == PartFront.Outward);
    }
}
