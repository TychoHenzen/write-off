using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolReadoutRemainsTests
{
    [Fact]
    [Trait("Example", "E10")]
    public static void Of_AimedAtRemainsWithATape_NamesTheCrewMemberAndGivesNoPartValue()
    {
        var graph = Hauled.Graph(Remained.Named);
        var suit = graph.Parts.First(part => Remains.Is(part) && part.Signs.Count > 0);

        var lines = Lines(graph, suit);

        Assert.Contains($"Crew remains: {suit.Signs[0].Text}, named by the tape on the sleeve", lines);
        Assert.DoesNotContain(lines, line => line.StartsWith("Part value", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Of_AimedAtRemainsWithNoTape_SaysNobodyOnTheRosterMatches()
    {
        var graph = Hauled.Graph(Remained.Bare);
        var suit = graph.Parts.First(part => Remains.Is(part) && part.Signs.Count == 0);

        Assert.Contains("Crew remains: no name tape matches the ship's crew roster", Lines(graph, suit));
    }

    private static string[] Lines(StructureGraph graph, Part part)
    {
        var hand = ToolNumbers.Hand();
        hand.Step(graph, new Aim(part.Id, part.Shape.Bounds().Center, System.Numerics.Vector3.UnitX), 0);
        return ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');
    }
}
