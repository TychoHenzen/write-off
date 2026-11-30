using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// The shipped tool and grade numbers give the trade the design asks for: the lance is fast but dirty.
/// </summary>
public sealed class ToolsFileTests
{
    private static readonly ToolTunables Tools = DataFile.Load<ToolTunables>("tools.json");

    private static readonly GradeScale Grades = DataFile.Load<GradeScale>("grades.json");

    private static readonly StructureGraph Hauler = ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json");

    private static readonly PartId Deck = new("deck-1");

    [Theory]
    [InlineData(JointKind.Weld)]
    [InlineData(JointKind.Bolt)]
    [InlineData(JointKind.Clip)]
    public static void ToolsJson_EveryJointKind_LanceFasterThanPrecision(JointKind kind) =>
        Assert.True(Tools.Cutter.Lance.For(kind) < Tools.Cutter.Precision.For(kind));

    [Fact]
    public static void ToolsJson_Slice_LanceFasterThanPrecision() =>
        Assert.True(Tools.Cutter.Slice.Lance < Tools.Cutter.Slice.Precision);

    [Fact]
    public static void ToolsJson_DriverOnBoltsAndClips_FasterThanThePrecisionCutter() =>
        Assert.All(
            [JointKind.Bolt, JointKind.Clip],
            kind => Assert.True(Tools.Driver.For(kind) < Tools.Cutter.Precision.For(kind)));

    [Fact]
    public static void GradesJson_Loads_TheScaleTheDesignNames() =>
        Assert.Equal(new GradeScale { A = 0.98, B = 0.9, C = 0.75 }, Grades);

    [Fact]
    public static void Precision_EveryJointOfADeck_DeckStaysGradeA() =>
        Assert.Equal(Grade.A, GradeOfDeck(CutFree(0)));

    [Fact]
    public static void Lance_EveryJointOfADeck_DeckDropsBelowGradeA() =>
        Assert.True(GradeOfDeck(CutFree(Tools.Cutter.LanceSlag)) > Grade.A);

    private static StructureGraph CutFree(double slag) =>
        Hauler.JointsOf(Deck).Aggregate(Hauler, (graph, joint) => Severing.Sever(graph, joint.Id, slag).Graph);

    private static Grade GradeOfDeck(StructureGraph graph)
    {
        var assay = graph.PieceOf(Deck).Assay;
        return Grades.GradeOf(assay.Purity(assay.Main));
    }
}
