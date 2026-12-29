using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>The configured surge of a grapple tearing the last joint of a powered computer.</summary>
public sealed class GrappleTearSurgeTests
{
    private static readonly StructureGraph Hauler = Shipped.Hauler();
    private static readonly PartId Console = new("console");

    [Fact]
    public static void Step_TheLastJointOfAPoweredConsole_TearsItAndAppliesTheConfiguredSurge()
    {
        var graph = Computers.Plug(ConsoleAt(0.8, 1), Console).Graph;
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);

        var torn = grapple.Step(graph, Pulls.Aimed(graph, Console.Value), 1)!;

        Assert.Equal(0.2, torn.Graph.Part(Console).Condition, 12);
        Assert.Equal([Console], torn.Surged);
    }

    [Fact]
    public static void Step_APoweredConsoleStaysAttached_TakesOnlyOrdinaryTearDamage()
    {
        var graph = Computers.Plug(ConsoleAt(0.8), Console).Graph;
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);

        var torn = grapple.Step(graph, Pulls.Aimed(graph, Console.Value), 1)!;

        Assert.Equal(0.6, torn.Graph.Part(Console).Condition, 12);
        Assert.Empty(torn.Surged);
    }

    [Fact]
    public static void Step_TheLastJointOfAnUnpoweredConsole_AppliesOnlyTearDamage()
    {
        var graph = ConsoleAt(0.8, 1);
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);

        var torn = grapple.Step(graph, Pulls.Aimed(graph, Console.Value), 1)!;

        Assert.Equal(0.6, torn.Graph.Part(Console).Condition, 12);
        Assert.Empty(torn.Surged);
    }

    [Fact]
    public static void Step_TheLastJointOfANonElectronicPart_AppliesOnlyTearDamage()
    {
        var pump = new PartId("pump");
        var graph = Hauler;
        var parts = graph.Parts.Select(part => part.Id == pump ? part with { Condition = 0.8 } : part);
        graph = new StructureGraph(graph.Keel, parts, graph.Joints);
        while (graph.JointsOf(pump).Count > 1)
        {
            graph = Severing.Sever(graph, graph.JointsOf(pump)[0].Id, 0).Graph;
        }

        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        var torn = grapple.Step(graph, Pulls.Aimed(graph, pump.Value), 1)!;

        Assert.Equal(0.6, torn.Graph.Part(pump).Condition, 12);
        Assert.Empty(torn.Surged);
    }

    private static StructureGraph ConsoleAt(double condition, int bolts = 2)
    {
        var graph = Hauler;
        var parts = graph.Parts.Select(part => part.Id == Console ? part with { Condition = condition } : part);
        graph = new StructureGraph(graph.Keel, parts, graph.Joints);
        while (graph.JointsOf(Console).Count > bolts)
        {
            graph = Severing.Sever(graph, graph.JointsOf(Console)[0].Id, 0).Graph;
        }

        return graph;
    }
}
