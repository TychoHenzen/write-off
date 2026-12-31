using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolReadoutTests
{
    private static readonly Aim OnTheBolt = new(new PartId("b-bracket"), new Vector3(0, 0.65f, 0), Vector3.UnitX);

    private static readonly Aim OnThePlate = new(new PartId("plate"), new Vector3(0.3f, 0.5f, 0), Vector3.UnitX);

    [Fact]
    public static void Of_NothingAimed_TheToolAlone() =>
        Assert.Equal("Driver", ToolReadout.Of(ToolNumbers.Hand(), ToolNumbers.Panel));

    [Fact]
    public static void Of_DriverOnABolt_TheTimeItTakesThePieceAndThePartsScrapValue() =>
        Assert.Equal(
            ["Driver", "Bolt: 1.5 s", "400 kg, ferrous 100%, grade A", "Scrap value 100 credits"],
            Lines(ShipFiles.Chain, OnTheBolt, 0));

    [Fact]
    public static void Of_WhileWorking_HowFarAlong() =>
        Assert.Equal("Bolt: 67%", Lines(ShipFiles.Chain, OnTheBolt, 1)[1]);

    [Fact]
    public static void Of_DriverOnAWeld_SaysItNeedsTheCutter() =>
        Assert.Equal("Weld: needs the cutter", Lines(ShipFiles.Chain, OnThePlate, 0)[1]);

    [Fact]
    public static void Of_DriverOnAPlate_ExplainsWhyItCannotAct() =>
        Assert.Contains("Driver: aim at a joint", Lines(ShipFiles.Assemble(ShipFiles.KeelAndPlate), OnThePlate, 0));

    [Fact]
    public static void Of_CutterOnAPlate_TheTimeTheSliceTakes()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);

        hand.Step(ShipFiles.Chain, new Aim(new PartId("plate"), new Vector3(0.7f, 0.6f, 0), Vector3.UnitX), 0);

        Assert.Equal("Slice: 4 s", ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n')[1]);
    }

    [Fact]
    public static void Of_Lance_NamesTheMode()
    {
        var hand = ToolNumbers.Hand();

        hand.Press(ToolControls.SwitchCutterMode);

        Assert.Equal("Cutter, lance", ToolReadout.Of(hand, ToolNumbers.Panel));
    }

    [Theory]
    [InlineData(95, 5, "200 kg, ferrous 97.5%, grade B")]
    [InlineData(40, 60, "200 kg, ferrous 70%, mixed scrap")]
    public static void Of_MixedPiece_MainMaterialPurityAndGrade(double ferrous, double copper, string expected) =>
        Assert.Contains(expected, Lines(PlateOf(ferrous, copper), OnThePlate, 0));

    private static string[] Lines(StructureGraph graph, Aim aim, float held)
    {
        var hand = ToolNumbers.Hand();
        hand.Step(graph, aim, held);
        return ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');
    }

    private static StructureGraph PlateOf(double ferrous, double copper)
    {
        var parts = ShipFiles.KeelAndPlate.Parts;
        var plate = parts[1] with
        {
            Materials = [Mass(Streams.Ferrous, ferrous), Mass(Streams.Copper, copper)],
        };
        return ShipFiles.Assemble(ShipFiles.KeelAndPlate with { Parts = [parts[0], plate] });
    }

    private static MaterialMass Mass(Material material, double mass) =>
        MaterialMass.Of(material, mass);
}
