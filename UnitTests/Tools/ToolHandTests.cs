using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// <see cref="ShipFiles.Chain"/>: weld 0 at y 0.5, bolt 1 at y 0.6, clip 2 at y 0.9. The driver takes 1.5 s on a bolt.
/// </summary>
public sealed class ToolHandTests
{
    private static readonly StructureGraph Chain = ShipFiles.Chain;

    private static readonly Aim OnTheBolt = new(new PartId("b-bracket"), new Vector3(0, 0.65f, 0), Vector3.UnitX);

    private static readonly Aim OnTheWeld = new(new PartId("plate"), new Vector3(0.3f, 0.5f, 0), Vector3.UnitX);

    [Fact]
    public static void Step_NoAim_NoTargetAndNoPiece()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        Assert.Null(hand.Step(Chain, null, 1));
        Assert.Null(hand.Target);
        Assert.Null(hand.AimedPiece);
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Step_AimNearABolt_TargetsItWithTheDriversJob()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        hand.Step(Chain, OnTheBolt, 0);

        Assert.Equal(1, hand.Target?.Id.Value);
        Assert.Equal(new SeverJob(new JointId(1), 1.5f, 0), hand.Job);
        Assert.Equal(4, hand.AimedPiece?.Parts.Count);
    }

    [Fact]
    public static void Step_HeldForTheJobsTime_ReturnsTheCutAndStartsOver()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        Assert.Null(hand.Step(Chain, OnTheBolt, 1));
        Assert.Equal(new JointId(1), Assert.IsType<Severance>(hand.Step(Chain, OnTheBolt, 0.5f)).Severed.Id);
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Step_KeyLetGo_LosesTheWork()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        hand.Step(Chain, OnTheBolt, 1);
        hand.Step(Chain, OnTheBolt, 0);
        hand.Step(Chain, OnTheBolt, 1);

        Assert.Equal(1, hand.Progress?.Seconds);
    }

    [Fact]
    public static void Step_DriverOnAWeld_NoJobAndNoProgress()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        Assert.Null(hand.Step(Chain, OnTheWeld, 100));
        Assert.Equal(JointKind.Weld, hand.Target?.Kind);
        Assert.Null(hand.Job);
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Press_SwitchCutterMode_LanceTakesTheWeldWithSlag()
    {
        var hand = new ToolHand(ToolNumbers.Set);

        hand.Press(ToolControls.SwitchCutterMode);
        hand.Step(Chain, OnTheWeld, 0);

        Assert.Equal(new SeverJob(new JointId(0), 2, 4), hand.Job);
    }

    [Fact]
    public static void Reach_FromTheTunables() => Assert.Equal(3, new ToolHand(ToolNumbers.Set).Reach);
}
