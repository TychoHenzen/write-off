using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// Aimed at <see cref="ShipFiles.Chain"/>'s plate 0.7 m from its joints, past the pick radius, the hand slices the
/// plate instead. Its outline runs to 0.99, so the cut runs 1.98 m, which takes the precision cutter 3.96 s.
/// </summary>
public sealed class ToolHandSliceTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    private static readonly Aim ClearOfJoints = new(new PartId("plate"), new Vector3(0.7f, 0.6f, 0), Vector3.UnitX);

    [Fact]
    public static void Step_CutterOnAPlate_SlicesAfterTheJobsTime()
    {
        var hand = Cutter();

        Assert.Null(hand.Step(Chain, ClearOfJoints, 2));
        Assert.Equal(new PartId("plate-cut1"), Assert.IsType<Sliced>(hand.Step(Chain, ClearOfJoints, 2)).Offcut);
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Step_AimDriftsWhileHeld_CutStaysWhereItStarted()
    {
        var hand = Cutter();
        // Built anew: a `with` copy would keep the first aim's slice plane.
        var drifted = new Aim(ClearOfJoints.Part, new Vector3(0.75f, 0.6f, 0), ClearOfJoints.Right);

        hand.Step(Chain, ClearOfJoints, 2);
        var sliced = Assert.IsType<Sliced>(hand.Step(Chain, drifted, 2));

        Assert.Equal(0.29 * 1.98, sliced.Graph.Part(sliced.Offcut).Shape.Outline.Area, 4);
    }

    [Fact]
    public static void Step_AimMovesToTheKeelWhileHeld_TheCutIsLost()
    {
        var hand = Cutter();

        hand.Step(Chain, ClearOfJoints, 2);

        Assert.Null(hand.Step(Chain, new Aim(Chain.Keel, new Vector3(0, 0.5f, 3), Vector3.UnitX), 2));
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Step_CutterOnTheKeel_NoJob()
    {
        var hand = Cutter();

        Assert.Null(hand.Step(Chain, new Aim(Chain.Keel, new Vector3(0, 0.5f, 3), Vector3.UnitX), 100));
        Assert.Null(hand.Job);
    }

    [Fact]
    public static void Step_DriverOnAPlate_NoJob()
    {
        var hand = ToolNumbers.Hand();

        Assert.Null(hand.Step(Chain, ClearOfJoints, 100));
        Assert.Null(hand.Target);
        Assert.Null(hand.Job);
    }

    private static ToolHand Cutter()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);
        return hand;
    }
}
