using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Some haulers carry pods beside the spine, each where the rules put its kind.</summary>
public sealed class HaulerPodTests
{
    // Two boxes that reach no further into one another than this, in metres, only touch.
    private const float Slack = 0.02f;

    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    private static readonly IReadOnlyList<int> Seeds = [.. Enumerable.Range(1, 200)];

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
            var parts = Hauled.BoxParts(seed);
            var overlapping = parts.SelectMany((part, at) => parts.Skip(at + 1)
                .Where(other => Clearances.Gap(Hauled.Bounds(part), Hauled.Bounds(other)) < -Slack)
                .Select(other => $"seed {seed}: {part.Id} and {other.Id}"));
            Assert.Empty(overlapping);
        }
    }

    [Theory]
    [InlineData(ModuleKind.Cargo)]
    [InlineData(ModuleKind.Drive)]
    public static void Define_FireInAPodsKindOfModule_MeltsThePodsPowerFeed(ModuleKind kind)
    {
        var ship = Enumerable.Range(1, 200).Select(Hauled.Ship)
            .First(each => each.Pods.Any(pod => pod.Kind == kind));
        var sound = GeneratedShipAssembly.Define(ship with { History = [] }, Hauled.Tunables);
        var pod = $"{kind.ToString().ToLowerInvariant()}pod";
        ServiceEvent[] fire = [new(ServiceEventKind.Fire, kind)];

        // No generated past holds a fire outside engineering, and only engineering holds the records of one, so the
        // marks are asked for alone.
        var parts = Scorching.Mark(sound, HullPlan.Of(ship, Hauled.Tunables), fire).Parts;

        var feeds = parts.Where(part => part.Id.StartsWith($"power-feed-{pod}", StringComparison.Ordinal)).ToList();
        Assert.NotEmpty(feeds);
        Assert.All(feeds, feed => Assert.Contains(PartMark.MeltedInsulation, feed.Marks));
    }
}
