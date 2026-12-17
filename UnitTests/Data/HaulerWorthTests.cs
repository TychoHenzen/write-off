using System.Globalization;
using System.Text.RegularExpressions;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// What the player reads of the hand-built hauler's parts, by the shipped data files: the console at 80% condition,
/// the rack's worth line, and the tool panel's part value and scrap value.
/// </summary>
public sealed class HaulerWorthTests
{
    [Fact]
    [Trait("Example", "E4")]
    public static void Rack_HoldingTheConsole_WorthItsPartValue()
    {
        var console = new Piece([Shipped.Hauler().Part(new PartId("console"))]);

        var report = RackReport.Of(Drops.Rack, [console], Shipped.Values);

        Assert.Equal("Parts rack\n1 part: console\nWorth 684 credits", report.Text);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void Panel_AimedAtTheConsole_ItsPartValueAndItsScrapValue() =>
        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(Shipped.Hauler(), "console")[^1]);

    [Fact]
    [Trait("Example", "E6")]
    public static void Panel_AimedAtAWallPanel_ScrapValueAndNoPartValue()
    {
        var lines = Shipped.Panel(Shipped.Hauler(), "panel-port-1a");

        Assert.Equal("Scrap value 213 credits", lines[^1]);
        Assert.DoesNotContain(lines, line => line.StartsWith("Part value", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Panel_AimedAtTheLanceCutConsole_NoPartValueScorchedByTheLance()
    {
        var cut = LanceCut(Shipped.Hauler(), "console");

        Assert.Equal(
            "Part value none, scorched by the lance, scrap value 285 credits",
            Shipped.Panel(cut, "console")[^1]);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Rack_HoldingTheLanceCutConsole_RefusesItAndIsWorthNothing()
    {
        var cut = LanceCut(Shipped.Hauler(), "console");

        var report = RackReport.Of(Drops.Rack, [new Piece([cut.Part(new PartId("console"))])], Shipped.Values);

        Assert.Equal("Parts rack\nNo parts\nRefused: console is scorched by the lance", report.Text);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Panel_AimedAtEachComponent_ConditionBetweenFiftyAndOneHundredButNotAllTheSame()
    {
        var conditions = Conditions(Shipped.Hauler());

        Assert.Equal(Shipped.Components.Count, conditions.Count);
        Assert.All(conditions, condition => Assert.InRange(condition, 50, 100));
        Assert.True(conditions.Distinct().Count() > 1);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Panel_TheHaulerBuiltAgain_EachComponentShowsTheSameCondition() =>
        Assert.Equal(Conditions(Shipped.Hauler()), Conditions(Shipped.Hauler()));

    // The percent each component's tool panel line gives, in the order of Shipped.Components.
    private static List<int> Conditions(StructureGraph hauler) =>
        [.. Shipped.Components.Select(part => Regex.Match(Shipped.Panel(hauler, part)[^1], @"at (\d+)% condition"))
            .Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture))];

    private static StructureGraph LanceCut(StructureGraph ship, string part) =>
        ship.JointsOf(new PartId(part)).Aggregate(ship, (graph, joint) => Severing.Sever(graph, joint.Id, 4).Graph);
}
