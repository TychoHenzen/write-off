using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>
/// Hooking and letting go in <see cref="Yard"/>. The test grapple reaches 15 m and moves up to 500 kg.
/// </summary>
public sealed class GrappleTests
{
    [Fact]
    public static void Step_KeyDownOnALooseLightPiece_HooksItAtItsDistance()
    {
        var anchor = Yard.On("light", 4).Anchor;
        var expected = new Tether { Part = new PartId("light"), Anchor = anchor, Length = 4, Mass = 60 };

        Assert.Equal(expected, Yard.Hooking("light").Tether);
    }

    [Fact]
    public static void Step_HookFurtherThanTheRange_TetherPaidOutToTheRange()
    {
        var grapple = new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge);

        grapple.Step(Yard.Graph, Yard.On("light", 20), 0.1f);

        Assert.Equal(15, grapple.Tether?.Length);
    }

    [Theory]
    [InlineData("plate", HookVerdict.HeldByBeams)]
    [InlineData("heavy", HookVerdict.TooHeavy)]
    public static void Step_KeyDownOnAPieceItCannotTake_HoldsNothing(string part, HookVerdict verdict)
    {
        var grapple = Yard.Hooking(part);

        Assert.Null(grapple.Tether);
        Assert.Equal(verdict, grapple.Sight?.Verdict);
    }

    [Fact]
    public static void Step_KeyUp_LetsGo()
    {
        var grapple = Yard.Hooking("light");

        grapple.Step(Yard.Graph, Yard.On("light", 4), 0);

        Assert.Null(grapple.Tether);
    }

    [Fact]
    public static void Step_KeyKeptDownAsTheRaySweepsOn_KeepsTheFirstPiece()
    {
        var grapple = Yard.Hooking("light");

        grapple.Step(Yard.Graph, Yard.On("middling", 6), 0.1f);

        Assert.Equal("light", grapple.Tether?.Part.Value);
        Assert.Equal(400, grapple.Sight?.Piece.Mass);
    }

    [Fact]
    public static void Step_HookedPartStripped_LetsGoAndHooksNothingWhileTheKeyStaysDown()
    {
        var grapple = Yard.Hooking("light");

        grapple.Step(Stripping.Strip(Yard.Graph, new PartId("light")).Graph, Yard.On("middling", 6), 0.1f);

        Assert.Null(grapple.Tether);
    }

    [Fact]
    public static void Step_RayOnNothing_NoSightAndNothingHooked()
    {
        var grapple = new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge);

        grapple.Step(Yard.Graph, null, 0.1f);

        Assert.Null(grapple.Sight);
        Assert.Null(grapple.Tether);
    }

    [Fact]
    public static void RangeAndMaxMass_FromTheTunables()
    {
        var grapple = new Grapple(ToolNumbers.Grapple, ToolNumbers.Set.Surge);

        Assert.Equal(15, grapple.Range);
        Assert.Equal(500, grapple.MaxMass);
    }
}
