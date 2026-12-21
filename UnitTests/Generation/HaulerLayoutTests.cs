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

    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

    // Two boxes that reach no further into one another than this, in metres, only touch.
    private const float Slack = 0.02f;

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
    [Trait("Example", "E6")]
    public static void Generate_SeedsOneTo200_TheShortestCarryOneHoldAndTheLongestThree()
    {
        var haulers = Seeds.Select(Hauled.Ship).ToList();
        var (shortest, longest) = (haulers.Min(ship => ship.Stats.Length), haulers.Max(ship => ship.Stats.Length));

        Assert.All(haulers.Where(ship => ship.Stats.Length == shortest), ship => Assert.Equal(1, Holds(ship)));
        Assert.All(haulers.Where(ship => ship.Stats.Length == longest), ship => Assert.Equal(3, Holds(ship)));
        Assert.All(haulers, ship => Assert.Contains(ship.Modules, module => module.Kind == ModuleKind.Cargo));
    }

    [Theory]
    [Trait("Example", "E6")]
    [InlineData(ShipMaker.HalvorsenYards)]
    [InlineData(ShipMaker.MeridianKinetic)]
    public static void Generate_SeedsOneTo200_NoHaulerCarriesFewerHoldsThanAShorterOneOfItsMaker(ShipMaker maker)
    {
        var holds = Seeds.Select(Hauled.Ship)
            .Where(ship => ship.Stats.Maker == maker)
            .OrderBy(ship => ship.Stats.Length)
            .ThenBy(Holds)
            .Select(Holds)
            .ToList();

        Assert.Equal(holds.Order(), holds);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Generate_SeedsOneToTwelve_FourOrMoreCarryPodsAndFourOrMoreCarryNone()
    {
        var pods = Batch.Select(seed => Hauled.Ship(seed).Pods.Count).ToList();

        Assert.InRange(pods.Count(count => count > 0), 4, 8);
        Assert.InRange(pods.Count(count => count == 0), 4, 8);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Define_SeedsOneTo200_StandCargoPodsBesideAHoldAndDrivePodsBesideTheDriveOffTheSpine()
    {
        foreach (var seed in Seeds)
        {
            var ship = Hauled.Ship(seed);
            var plan = HullPlan.Of(ship, Hauled.Tunables);

            foreach (var (pod, room) in ship.Pods.Zip(plan.Pods))
            {
                var host = plan.Rooms[pod.Host];
                Assert.Equal(pod.Kind, host.Module.Kind);
                Assert.True(pod.Kind is ModuleKind.Cargo or ModuleKind.Drive, $"seed {seed}: {pod.Kind} pod");
                Assert.True(pod.Kind != ModuleKind.Drive || pod.Host == ship.Modules.Count - 1);
                var clear = MathF.Abs(room.Across) - room.Outer - host.Outer;
                Assert.True(clear > 0.5f, $"seed {seed}: {room.Id} stands {clear} m out from {host.Id}");
            }
        }
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Define_SeedsOneTo200_HoldEveryPodToTheKeelAndOverlapNothing()
    {
        foreach (var seed in Seeds.Where(seed => Hauled.Ship(seed).Pods.Count > 0))
        {
            var definition = Hauled.Definition(seed);
            var graph = Hauled.Graph(seed);

            Assert.Equal(graph.Parts.Count, graph.ConnectedTo(graph.Keel).Count);
            var parts = definition.Parts;
            var overlapping = parts.SelectMany((part, at) => parts.Skip(at + 1)
                .Where(other => Clearances.Gap(Hauled.Bounds(part), Hauled.Bounds(other)) < -Slack)
                .Select(other => $"seed {seed}: {part.Id} and {other.Id}"));
            Assert.Empty(overlapping);
        }
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Generate_SeedsOneToFour_DifferInLengthHoldsOrPods()
    {
        var seen = Enumerable.Range(1, 4).Select(Hauled.Ship)
            .Select(ship => (
                ship.Stats.Length,
                Holds: Holds(ship),
                Pods: string.Join(';', ship.Pods.Select(pod => $"{pod.Kind} {pod.Side}"))))
            .ToList();

        Assert.Equal(4, seen.Distinct().Count());
    }

    [Fact]
    public static void Define_SeedsOneToTwelveTwice_GiveTheSameShips() =>
        Assert.All(Batch, seed => Assert.Equal(Described(seed), Described(seed)));

    private static int Holds(GeneratedShip ship) =>
        ship.Modules.Count(module => module.Kind == ModuleKind.Cargo) +
        ship.Pods.Count(pod => pod.Kind == ModuleKind.Cargo);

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
