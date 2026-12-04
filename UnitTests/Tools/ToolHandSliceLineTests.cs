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
}
