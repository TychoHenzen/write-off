using WriteOff.Core.Grappling;
using WriteOff.Core.Materials;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The grapple's lines on the tool panel, with the test grapple in <see cref="Yard"/>.</summary>
public sealed class GrappleReadoutTests
{
    private static readonly GradeScale Grades = new() { A = 0.98, B = 0.9, C = 0.75 };

    [Fact]
    public static void Of_RayOnNothing_Empty() => Assert.Empty(GrappleReadout.Of(new Grapple(ToolNumbers.Grapple)));

    [Theory]
    [InlineData("light", "Hold to hook")]
    [InlineData("plate", "Held by the beams")]
    [InlineData("heavy", "Too heavy: the grapple moves up to 500 kg")]
    public static void Of_RayOnAPiece_WhatTheGrappleCanDo(string part, string expected)
    {
        var grapple = new Grapple(ToolNumbers.Grapple);

        grapple.Step(Yard.Graph, Yard.On(part, 4), 0);

        Assert.Equal(expected, GrappleReadout.Of(grapple));
    }

    [Fact]
    public static void Of_Holding_TheTetherLength()
    {
        var grapple = Yard.Hooking("light");

        grapple.Reel(1);

        Assert.Equal("Holding at 3.5 m", GrappleReadout.Of(grapple));
    }

    [Fact]
    public static void ToolReadout_GrappleOnALoosePiece_ToolLineAndPiece()
    {
        var hand = ToolNumbers.Hand();

        hand.Press(ToolControls.SelectGrapple);
        hand.Grapple.Step(Yard.Graph, Yard.On("light", 4), 0);

        Assert.Equal("Grapple\nHold to hook\n60 kg, ferrous 100%, grade A", ToolReadout.Of(hand, Grades));
    }

    [Fact]
    public static void ToolReadout_GrappleOnNothing_TheToolAlone()
    {
        var hand = ToolNumbers.Hand();

        hand.Press(ToolControls.SelectGrapple);

        Assert.Equal("Grapple", ToolReadout.Of(hand, Grades));
    }
}
