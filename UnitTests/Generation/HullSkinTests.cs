using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Generation.Hull;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Generation;

/// <summary>One skin wraps a generated hauler end to end, so it reads as one spaceship, not a row of boxes.</summary>
public sealed class HullSkinTests
{
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_HoldsEverySkinPartToTheKeel()
    {
        foreach (var seed in Batch)
        {
            var graph = Hauled.Graph(seed);
            var held = graph.ConnectedTo(graph.Keel);
            var loose = graph.Parts.Where(part => SkinParts.Is(part.Id.Value) && !held.Contains(part.Id));

            Assert.Empty(loose.Select(part => $"seed {seed}: {part.Id}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_JoinsNoSkinPartToAnythingThatHoldsAirOrFuel()
    {
        foreach (var seed in Batch)
        {
            var graph = Hauled.Graph(seed);
            var live = graph.Joints.Where(joint => SkinParts.Is(joint.A.Value) || SkinParts.Is(joint.B.Value))
                .Where(joint => LiveCut.Of(graph, joint).IsLive);

            Assert.Empty(live.Select(joint => $"seed {seed}: {joint.A} and {joint.B}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_WrapsEveryModuleInTheSkinWithoutCuttingIt()
    {
        foreach (var seed in Batch)
        {
            var (plan, runs) = SkinRings.Of(seed);
            var outside = runs.SelectMany(run => run.Run.Rooms.SelectMany(room => Sections(room, run.Rings, plan)))
                .Where(each => !SkinRings.Holds(each.Ring, each.Corner));

            Assert.Empty(outside.Select(each => $"seed {seed}: {each.Corner} at {each.Ring.Z}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_PutsANoseNarrowerThanTheBridgeAheadOfIt()
    {
        foreach (var seed in Batch)
        {
            var (_, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var bridge = SkinRings.At(rings, run.Rooms[0].Start);

            Assert.True(rings[0].Z < run.Rooms[0].Start, $"seed {seed}: the nose stands ahead of the bridge");
            Assert.True(SkinRings.Width(rings[0]) < SkinRings.Width(bridge) / 2, $"seed {seed}: the nose narrows");
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_ASeedTwice_GivesTheSameSkin()
    {
        Assert.Equal(Skin(Hauled.Definition(2)), Skin(Hauled.Definition(2)));
        Assert.NotEqual(Skin(Hauled.Definition(1)), Skin(Hauled.Definition(2)));
    }

    private static string Skin(ShipDefinition definition) => string.Join(
        ";",
        definition.Parts.Where(part => part.Slab is not null)
            .Select(part => part.Id + string.Join(",", part.Slab!.Corners)));

    // The corners of the module's plating, and the skin's ring at the module's ends and middle.
    private static IEnumerable<(SkinRing Ring, Vector2 Corner)> Sections(
        Room room,
        IReadOnlyList<SkinRing> rings,
        HullPlan plan)
    {
        var cross = Cross.Of(room, plan);
        return new[] { room.Start, (room.Start + room.End) / 2, room.End }
            .SelectMany(z => cross.Corners.Select(corner => (SkinRings.At(rings, z), corner)));
    }
}
