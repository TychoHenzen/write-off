using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// What freeing the hand-built hauler's console with the driver does to it, by the shipped data files, and what the
/// tool panel then reads. The hauler arrives with the console at 80% condition, held by two bolts.
/// </summary>
public sealed class HaulerSurgeTests
{
    private static readonly PartId Console = new("console");
    private static readonly ToolTunables Tools = DataFile.Load<ToolTunables>("tools.json");

    [Fact]
    [Trait("Example", "E12")]
    public static void Panel_AfterTheDriverUndoesBothBoltsOfAPoweredConsole_FortyPercentAndItsPartValue()
    {
        var freed = Undo(Computers.Plug(Shipped.Hauler(), Console).Graph, 2);

        Assert.Equal(
            "Part value 342 credits at 40% condition, scrap value 285 credits",
            Shipped.Panel(freed, "console")[^1]);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Perform_TheLastBoltOfAPoweredConsole_SaysWhichPartSurged()
    {
        var held = Undo(Computers.Plug(Shipped.Hauler(), Console).Graph, 1);

        var last = Driver(held).Perform(held);

        Assert.Equal([Console], last.Surged);
    }

    [Fact]
    [Trait("Example", "E12")]
    public static void Panel_AfterTheDriverUndoesTheFirstBoltOfAPoweredConsole_StillEightyPercent()
    {
        var held = Undo(Computers.Plug(Shipped.Hauler(), Console).Graph, 1);

        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(held, "console")[^1]);
    }

    [Fact]
    [Trait("Keeps", "unplugging the cell before the last bolt frees the console at its condition")]
    public static void Panel_AfterTheCellIsUnpluggedAndBothBoltsUndone_StillEightyPercent()
    {
        var powered = Computers.Plug(Shipped.Hauler(), Console).Graph;
        var dead = Computers.Unplug(powered, Console).Graph;

        var freed = Undo(dead, 2);

        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(freed, "console")[^1]);
    }

    [Fact]
    [Trait("Keeps", "freeing a console that was never powered costs it nothing")]
    public static void Panel_AfterBothBoltsOfADeadConsoleAreUndone_StillEightyPercent()
    {
        var freed = Undo(Shipped.Hauler(), 2);

        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(freed, "console")[^1]);
    }

    // The ship after the driver has undone the first <paramref name="bolts"/> bolts still holding the console.
    private static StructureGraph Undo(StructureGraph ship, int bolts) =>
        Enumerable.Range(0, bolts).Aggregate(ship, (graph, _) => Driver(graph).Perform(graph).Graph);

    private static SeverJob Driver(StructureGraph graph) =>
        SeverJob.For(ToolSelection.Start, graph.JointsOf(Console)[0], Tools)!;
}
