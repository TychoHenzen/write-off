using WriteOff.Core.Grappling;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>What the test grapple, which moves up to 500 kg, makes of each piece in <see cref="Yard"/>.</summary>
public sealed class GrappleSightTests
{
    [Theory]
    [InlineData("keel", HookVerdict.HeldByJaws)]
    [InlineData("plate", HookVerdict.HeldByJaws)]
    [InlineData("light", HookVerdict.Hookable)]
    [InlineData("at-cap", HookVerdict.Hookable)]
    [InlineData("heavy", HookVerdict.TooHeavy)]
    public static void Of_Part_VerdictByJawsAndMass(string part, HookVerdict expected) =>
        Assert.Equal(expected, Sight(part).Verdict);

    [Fact]
    public static void Of_LoosePiece_CarriesTheTargetAndThePiece()
    {
        var sight = Sight("middling");

        Assert.Equal(Yard.On("middling", 4), sight.Target);
        Assert.Equal(400, sight.Piece.Mass);
    }

    private static GrappleSight Sight(string part) =>
        GrappleSight.Of(Yard.Graph, Yard.On(part, 4), ToolNumbers.Grapple);
}
