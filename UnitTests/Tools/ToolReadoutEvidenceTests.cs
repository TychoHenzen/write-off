using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolReadoutEvidenceTests
{
    [Fact]
    [Trait("Example", "E5")]
    public static void Of_AimedAtTheCrewsPhoto_ShowsTheCaptionOnThePanel()
    {
        var graph = Hauled.Graph(Hauled.Honest);
        var bunk = graph.Parts.First(part => part.Evidence.Count > 0 && part.Look == "bunk");

        var lines = Lines(graph, bunk);

        Assert.Equal(bunk.Evidence[0].Split('\n'), lines[^2..]);
    }

    [Fact]
    public static void Of_AimedAtALogTerminal_LeavesItsWordsToTheScreen()
    {
        var graph = Hauled.Graph(Hauled.Burnt);
        var terminal = graph.Parts.Single(part => part.Look == "log-terminal");

        Assert.DoesNotContain(Lines(graph, terminal), line => line.StartsWith("DAMAGE", StringComparison.Ordinal));
    }

    [Fact]
    public static void Of_AimedAtAPartWithNothingToFind_ShowsNoPhotoLine()
    {
        var graph = Hauled.Graph(Hauled.Honest);
        var wall = graph.Parts.First(part => part.Id.Value == "bow-wall");

        Assert.DoesNotContain(Lines(graph, wall), line => line.StartsWith("PHOTO", StringComparison.Ordinal));
    }

    private static string[] Lines(StructureGraph graph, Part part) => Shipped.Panel(graph, part.Id.Value);
}
