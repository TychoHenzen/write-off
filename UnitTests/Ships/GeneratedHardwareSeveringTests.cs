using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// A generated hauler's breakers, valves and airlock hatches are drawn as models of their own, and their joints still
/// sever and tear as they did when the three were plain boxes.
/// </summary>
public sealed class GeneratedHardwareSeveringTests
{
    private const double Damage = 0.2;

    public static TheoryData<int, string> Hardware { get; } = new()
    {
        { 1, "breaker" },
        { 1, "valve" },
        { 1, AirlockEnds.HatchLook },
        { 2, "breaker" },
        { 2, "valve" },
        { 2, AirlockEnds.HatchLook },
    };

    [Theory]
    [Trait("Keeps", "severing")]
    [MemberData(nameof(Hardware))]
    public static void Sever_AJointOfGeneratedHardware_RemovesThatJointOnly(int seed, string look)
    {
        var graph = Hauled.Graph(seed);

        var joints = HardwareParts.Looking(graph, look).SelectMany(part => graph.JointsOf(part.Id)).ToList();

        Assert.NotEmpty(joints);
        Assert.All(joints, joint => Assert.Equal(
            graph.Joints.Select(other => other.Id.Value).Where(id => id != joint.Id.Value).Order(),
            Severing.Sever(graph, joint.Id, 0).Graph.Joints.Select(other => other.Id.Value).Order()));
    }

    [Theory]
    [Trait("Keeps", "tearing")]
    [MemberData(nameof(Hardware))]
    public static void Tear_GeneratedHardware_CostsItsConditionTheDamage(int seed, string look)
    {
        var graph = Hauled.Graph(seed);

        var held = Held(graph, look);

        Assert.NotEmpty(held);
        Assert.All(held, part => Assert.Equal(
            part.Condition - Math.Min(Damage, part.Condition),
            Tearing.Tear(graph, part.Id, Damage).Graph.Part(part.Id).Condition,
            6));
    }

    [Theory]
    [Trait("Keeps", "tearing")]
    [MemberData(nameof(Hardware))]
    public static void Tear_GeneratedHardware_LeavesItsLookAndFront(int seed, string look)
    {
        var graph = Hauled.Graph(seed);

        var torn = Held(graph, look).Select(part => Tearing.Tear(graph, part.Id, Damage).Graph.Part(part.Id)).ToList();

        Assert.NotEmpty(torn);
        Assert.All(torn, part => Assert.Equal(look, part.Look));
        Assert.All(torn, part => Assert.Equal(graph.Part(part.Id).Front, part.Front));
    }

    private static List<Part> Held(StructureGraph graph, string look) =>
        [.. HardwareParts.Looking(graph, look).Where(part => graph.JointsOf(part.Id).Count > 0)];
}
