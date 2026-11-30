using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The tool hand with the grapple out, which works apart from the joint tools.</summary>
public sealed class ToolHandGrappleTests
{
    private static readonly Aim OnTheBolt = new(new PartId("b-bracket"), new Vector3(0, 0.65f, 0), Vector3.UnitX);

    [Fact]
    public static void Step_GrappleOut_JointToolsSeeNothing()
    {
        var hand = Grappling();

        Assert.Null(hand.Step(ShipFiles.Chain, OnTheBolt, 100));
        Assert.Null(hand.Target);
        Assert.Null(hand.Job);
        Assert.Null(hand.AimedPiece);
        Assert.Null(hand.Progress);
    }

    [Fact]
    public static void Press_AnotherTool_LetsGoOfThePiece()
    {
        var hand = Grappling();

        hand.Press(ToolControls.SelectDriver);

        Assert.Null(hand.Grapple.Tether);
    }

    [Fact]
    public static void Press_UseToolWithTheGrappleOut_KeepsThePiece()
    {
        var hand = Grappling();

        hand.Press(ToolControls.UseTool);

        Assert.Equal("light", hand.Grapple.Tether?.Part.Value);
    }

    [Theory]
    [InlineData(ToolControls.ReelIn, 3.5f)]
    [InlineData(ToolControls.ReelOut, 4.5f)]
    public static void Press_ReelWithTheGrappleOut_TurnsTheReelANotch(string action, float length)
    {
        var hand = Grappling();

        hand.Press(action);

        Assert.Equal(length, hand.Grapple.Tether?.Length);
    }

    [Fact]
    public static void ReelNotches_AnythingButTheReel_None() => Assert.Equal(0, ToolControls.ReelNotches("jump"));

    // The grapple out and holding the light cube of the yard, from 4 m.
    private static ToolHand Grappling()
    {
        var hand = ToolNumbers.Hand();
        hand.Press(ToolControls.SelectGrapple);
        hand.Grapple.Step(Yard.Graph, Yard.On("light", 4), 0.1f);
        return hand;
    }
}
