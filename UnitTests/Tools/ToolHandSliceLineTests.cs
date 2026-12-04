using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The line the cutter shows where a slice will run. <see cref="ShipFiles.Chain"/>'s plate, pulled in by the part
/// clearance, spans x and z from -0.99 to 0.99 and has its top face at y = 0.59.
/// </summary>
public sealed class ToolHandSliceLineTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    private static readonly Aim ClearOfJoints = new(new PartId("plate"), new Vector3(0.7f, 0.6f, 0), Vector3.UnitX);

    [Fact]
    [Trait("Example", "E1")]
    public static void Step_CutterOnAPlate_LineRunsUpTheViewEdgeToEdgeOnTheAimedFace()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);

        hand.Step(Chain, ClearOfJoints, 0);

        var ends = new[] { hand.SliceLine!.From, hand.SliceLine.To }.OrderBy(end => end.Z).ToList();
        AssertVector.Near(new Vector3(0.7f, 0.59f, -0.99f), ends[0]);
        AssertVector.Near(new Vector3(0.7f, 0.59f, 0.99f), ends[1]);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Step_CutterUnderAPlate_LineFacesOutOfTheBottomFace()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);

        hand.Step(Chain, new Aim(new PartId("plate"), new Vector3(0.7f, 0.51f, 0), Vector3.UnitX), 0);

        AssertVector.Near(-Vector3.UnitY, hand.SliceLine!.Facing);
    }

    // The view's right-hand side tips 45 degrees out of the plate, as when the player looks at it from an angle.
    [Fact]
    [Trait("Example", "E1")]
    public static void Step_ViewTippedAgainstThePlate_LineStillRunsThroughTheCrosshair()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectCutter);
        var tipped = new Aim(new PartId("plate"), new Vector3(0.7f, 0.59f, 0), Vector3.Normalize(new Vector3(1, 1, 0)));

        hand.Step(Chain, tipped, 0);

        var ends = new[] { hand.SliceLine!.From, hand.SliceLine.To }.OrderBy(end => end.Z).ToList();
        AssertVector.Near(new Vector3(0.7f, 0.59f, -0.99f), ends[0]);
        AssertVector.Near(new Vector3(0.7f, 0.59f, 0.99f), ends[1]);
    }
}
