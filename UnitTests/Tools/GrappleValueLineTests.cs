using System.Numerics;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The value line on the tool panel with the grapple out, on a 100 kg steel pump bolted to the plate at y 0.6, which
/// the parts rack takes, and on the loose plates of <see cref="Yard"/>, which it does not.
/// </summary>
public sealed class GrappleValueLineTests
{
    private static readonly PartId Pump = new("pump");

    private static readonly StructureGraph Bolted = ShipFiles.Assemble(
        ShipFiles.With(
            [ShipFiles.Box("pump", new(0, 0.85f, 0), new(0.5f, 0.5f, 0.5f)) with { Kind = PartKind.Component }],
            [ShipFiles.Joint(JointKind.Bolt, ("plate", "pump"), new Vector3(0, 0.6f, 0))]));

    private static GrappleTarget OnPump(float distance) => new(Pump, new Vector3(0, 0.85f, 0), distance);

    [Fact]
    public static void ToolReadout_GrappleOnABoltedPart_ItsPartValueAndScrapValueLast()
    {
        var hand = HandOn(Worn.At(Bolted, "pump", 0.8), 0);

        Assert.Equal(
            "Part value 240 credits at 80% condition, scrap value 100 credits",
            Lines(hand)[^1]);
    }

    [Fact]
    public static void ToolReadout_GrappleHoldingAPartItTore_TheWornPartsValueLast()
    {
        var hand = HandOn(Bolted, 1);

        var lines = Lines(hand);

        Assert.Equal("Holding at 3 m", lines[1]);
        Assert.Equal("Part value 235 credits at 80% condition, scrap value 98 credits", lines[^1]);
    }

    [Fact]
    public static void ToolReadout_GrappleOnALoosePlate_ItsScrapValueAlone()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectGrapple);

        hand.Grapple.Step(Yard.Graph, Yard.On("light", 4), 0);

        Assert.Equal("Scrap value 60 credits", Lines(hand)[^1]);
    }

    [Fact]
    public static void ToolReadout_GrappleOnNothingAfterAPart_TheToolAlone()
    {
        var hand = HandOn(Bolted, 0);

        hand.Grapple.Step(Bolted, null, 0);

        Assert.Equal("Grapple", ToolReadout.Of(hand, ToolNumbers.Panel));
    }

    [Theory]
    [InlineData(ToolControls.SelectDriver)]
    [InlineData(ToolControls.SelectCutter)]
    [InlineData(ToolControls.SwitchCutterMode)]
    public static void ToolReadout_DriverCutterAndLanceOnAPart_StillShowTheirValueLine(string select)
    {
        var hand = ToolNumbers.Hand();
        hand.Press(select);

        hand.Step(Bolted, new Aim(Pump, new Vector3(0, 0.6f, 0), Vector3.UnitX), 0);

        Assert.Equal(
            "Part value 300 credits at 100% condition, scrap value 100 credits",
            Lines(hand)[^1]);
    }

    private static ToolHand HandOn(StructureGraph ship, float heldSeconds)
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectGrapple);
        hand.Grapple.Step(ship, OnPump(3), heldSeconds);
        return hand;
    }

    private static string[] Lines(ToolHand hand) => ToolReadout.Of(hand, ToolNumbers.Panel).Split('\n');
}
