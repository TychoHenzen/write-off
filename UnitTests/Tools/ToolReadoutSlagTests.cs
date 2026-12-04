using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The tool panel's work line names the slag a lance cut leaves, on <see cref="ShipFiles.Chain"/>, whose plate is
/// welded to the keel at its middle.
/// </summary>
public sealed class ToolReadoutSlagTests
{
    private static readonly GradeScale Grades = new() { A = 0.98, B = 0.9, C = 0.75 };

    private static readonly Aim NearTheWeld = new(new PartId("plate"), new Vector3(0.3f, 0.5f, 0), Vector3.UnitX);

    private static readonly Aim ClearOfJoints = new(new PartId("plate"), new Vector3(0.7f, 0.6f, 0), Vector3.UnitX);

    [Fact]
    [Trait("Example", "E5")]
    public static void Of_LanceOnAWeld_NamesTheSlagItLeaves() =>
        Assert.Equal("Weld: 2 s, leaves 4 kg slag", WorkLine(ToolControls.SwitchCutterMode, NearTheWeld));

    [Fact]
    [Trait("Example", "E5")]
    public static void Of_LanceOnAPlate_NamesTheSlagItLeaves() =>
        Assert.Equal("Slice: 1.5 s, leaves 4 kg slag", WorkLine(ToolControls.SwitchCutterMode, ClearOfJoints));

    [Fact]
    [Trait("Example", "E5")]
    public static void Of_PrecisionOnAWeld_NamesNoSlag() =>
        Assert.Equal("Weld: 6 s", WorkLine(ToolControls.SelectCutter, NearTheWeld));

    private static string WorkLine(string press, Aim aim)
    {
        var hand = ToolNumbers.Hand();
        hand.Press(press);
        hand.Step(ShipFiles.Chain, aim, 0);
        return ToolReadout.Of(hand, Grades).Split('\n')[1];
    }
}
