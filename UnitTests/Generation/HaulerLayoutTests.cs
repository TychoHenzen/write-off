using System.Globalization;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Every hauler gets its own layout: its length, its cargo holds and the pods beside its spine.</summary>
public sealed class HaulerLayoutTests
{
    // The batch of seeds the owner judges.
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    [Fact]
    [Trait("Example", "E4")]
    public static void Generate_SeedsOneToTwelve_NoTwoShareALayout()
    {
        var layouts = Batch.Select(Layout).ToList();

        var shared = Pairs(layouts.Count)
            .Where(pair => layouts[pair.First] == layouts[pair.Second])
            .Select(pair => $"seeds {Batch[pair.First]} and {Batch[pair.Second]}");

        Assert.Empty(shared);
    }

    [Theory]
    [Trait("Example", "E5")]
    [InlineData(ShipMaker.HalvorsenYards)]
    [InlineData(ShipMaker.MeridianKinetic)]
    public static void Generate_ClassTwoHaulersOfOneMakerAmongSeedsOneToTwelve_ComeInThreeLengthsOrMore(ShipMaker maker)
    {
        var lengths = Batch.Where(seed => Hauled.Ship(seed).Stats.Maker == maker)
            .Where(seed => Hauled.Ship(seed).Stats.Class == ShipClass.Two)
            .Select(BuiltLength)
            .ToList();

        Assert.All(lengths, length => Assert.InRange(length, 30f, 80f));
        Assert.True(lengths.Distinct().Count() >= 3, string.Join(", ", lengths));
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Generate_SeedsOneToFour_DifferInLengthHoldsOrPods()
    {
        var seen = Enumerable.Range(1, 4).Select(Hauled.Ship)
            .Select(ship => (
                ship.Stats.Length,
                Holds: Hauled.Holds(ship),
                Pods: string.Join(';', ship.Pods.Select(pod => $"{pod.Kind} {pod.Side}"))))
            .ToList();

        Assert.Equal(4, seen.Distinct().Count());
    }

    [Fact]
    public static void Define_SeedsOneToTwelveTwice_GiveTheSameShips() =>
        Assert.All(Batch, seed => Assert.Equal(Described(seed), Described(seed)));

    private static float BuiltLength(int seed)
    {
        var parts = Hauled.Definition(seed).Parts;
        return Box.Around(parts.SelectMany(part =>
            new[] { part.Center - (part.Size / 2), part.Center + (part.Size / 2) })).Size.Z;
    }

    // Which modules the ship has, in their order, which stand beside the spine, its keel, and how big each module is.
    private static string Layout(int seed)
    {
        var plan = HullPlan.Of(Hauled.Ship(seed), Hauled.Tunables);
        var keel = Hauled.Definition(seed).Parts.Single(part => part.Id == "keel");
        var rooms = plan.AllRooms.Select(room => string.Create(
            CultureInfo.InvariantCulture,
            $"{room.Module.Kind} {MathF.Sign(room.Across)} {room.End - room.Start:0.0} {room.Shape.Width:0.0}"));
        return string.Create(CultureInfo.InvariantCulture, $"keel {keel.Size.Z:0.0}; {string.Join("; ", rooms)}");
    }

    private static string Described(int seed)
    {
        var definition = Hauled.Definition(seed);
        var parts = definition.Parts.Select(part => $"{part.Id} {part.Center} {part.Size}");
        var joints = definition.Joints.Select(joint => $"{joint.Kind} {joint.A} {joint.B} {joint.At}");
        return string.Join('\n', parts.Concat(joints));
    }

    private static IEnumerable<(int First, int Second)> Pairs(int count) => Enumerable.Range(0, count)
        .SelectMany(first => Enumerable.Range(first + 1, count - first - 1).Select(second => (first, second)));
}
