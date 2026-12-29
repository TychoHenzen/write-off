using System.Numerics;
using WriteOff.Core.Grappling;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>
/// What the grapple does with the piece it holds, and after it lets go. The test grapple reels 0.5 m a notch, and
/// throws at 6 m/s or with 600 N s, whichever is less.
/// </summary>
public sealed class GrappleThrowTests
{
    private static readonly TetherEnds HookAMetreClose = new()
    {
        Hand = Vector3.Zero,
        Aim = -Vector3.UnitZ,
        HandVelocity = Vector3.Zero,
        Hook = new Vector3(0, 0, -3),
        HookVelocity = Vector3.Zero,
    };

    [Theory]
    [InlineData(1, 3.5f)]
    [InlineData(-1, 4.5f)]
    public static void Reel_Holding_MovesTheTetherLength(int notches, float expected)
    {
        var grapple = Yard.Hooking("light");

        grapple.Reel(notches);

        Assert.Equal(expected, grapple.Tether?.Length);
    }

    [Fact]
    public static void Reel_HoldingNothing_StillHoldsNothing()
    {
        var grapple = new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge);

        grapple.Reel(1);

        Assert.Null(grapple.Tether);
    }

    [Theory]
    [InlineData("light", 6)]
    [InlineData("middling", 1.5f)]
    public static void Throw_Holding_KicksAlongTheAimAndLetsGo(string part, float speed)
    {
        var grapple = Yard.Hooking(part);

        AssertVector.Near(new Vector3(0, 0, -speed), grapple.Throw(-Vector3.UnitZ));
        Assert.Null(grapple.Tether);
    }

    [Fact]
    public static void Throw_HoldingNothing_NoKick() =>
        Assert.Equal(Vector3.Zero, new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge).Throw(Vector3.UnitX));

    [Fact]
    public static void Release_KeyStillDown_DoesNotHookTheSamePieceBack()
    {
        var grapple = Yard.Hooking("light");

        grapple.Release();
        grapple.Step(Yard.Graph, Yard.On("light", 4), 0.1f);

        Assert.Null(grapple.Tether);
    }

    [Fact]
    public static void Step_KeyUpAndDownAgainAfterAThrow_HooksAgain()
    {
        var grapple = Yard.Hooking("light");
        grapple.Throw(-Vector3.UnitZ);

        grapple.Step(Yard.Graph, Yard.On("light", 4), 0);
        grapple.Step(Yard.Graph, Yard.On("light", 4), 0.1f);

        Assert.Equal("light", grapple.Tether?.Part.Value);
    }

    [Fact]
    public static void Pull_Holding_TheTethersPullOnThePiece() =>
        AssertVector.Near(new Vector3(0, 0, -60), Yard.Hooking("light").Pull(HookAMetreClose));

    [Fact]
    public static void Pull_HoldingNothing_NoForce() =>
        Assert.Equal(Vector3.Zero, new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge).Pull(HookAMetreClose));
}
