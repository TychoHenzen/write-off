using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The driver's and cutter's configured surge when they free a powered computer.</summary>
public sealed class SeverJobSurgeTests
{
    private static readonly PartId Console = new("console");

    [Theory]
    [InlineData(ToolKind.Driver, CutterMode.Precision)]
    [InlineData(ToolKind.Cutter, CutterMode.Precision)]
    [InlineData(ToolKind.Cutter, CutterMode.Lance)]
    public static void Perform_TheLastJointOfAPoweredConsole_AppliesTheConfiguredSurge(
        ToolKind tool,
        CutterMode mode)
    {
        var graph = ConsoleAt(0.8);
        graph = Severing.Sever(graph, graph.JointsOf(Console)[0].Id, 0).Graph;
        graph = Computers.Plug(graph, Console).Graph;
        var joint = graph.JointsOf(Console)[0];
        var job = SeverJob.For(new ToolSelection(tool, mode), joint, ToolNumbers.Set)!;

        var cut = job.Perform(graph);

        Assert.Equal(0.4, cut.Graph.Part(Console).Condition, 12);
        Assert.Equal([Console], cut.Surged);
    }

    private static StructureGraph ConsoleAt(double condition)
    {
        var graph = Shipped.Hauler();
        var parts = graph.Parts.Select(part => part.Id == Console ? part with { Condition = condition } : part);
        return new StructureGraph(graph.Keel, parts, graph.Joints);
    }
}
