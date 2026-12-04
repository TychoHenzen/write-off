using WriteOff.Core.Grappling;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>What the test grapple, which moves up to 500 kg, makes of each piece in <see cref="Yard"/>.</summary>
public sealed class GrappleSightTests
{
    [Theory]
    [InlineData("keel", HookVerdict.HeldByBeams)]
    [InlineData("plate", HookVerdict.HeldByBeams)]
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

    [Fact]
    public static void Of_PieceAtTheCapWithLanceSlagOnTop_Hookable()
    {
        var sight = SightAtCap(part => part with { Slag = 8 });

        Assert.Equal(HookVerdict.Hookable, sight.Verdict);
    }

    [Fact]
    public static void Of_PieceAtTheCapWithFluidOnTop_TooHeavy()
    {
        var sight = SightAtCap(part => part with { Fluids = [FluidMass.Of(Tanks.Fuel, 8)] });

        Assert.Equal(HookVerdict.TooHeavy, sight.Verdict);
    }

    private static GrappleSight Sight(string part) =>
        GrappleSight.Of(Yard.Graph, Yard.On(part, 4), ToolNumbers.Grapple);

    // The sight on the 500 kg cube once load has added to it.
    private static GrappleSight SightAtCap(Func<Part, Part> load)
    {
        var yard = Yard.Graph;
        var parts = yard.Parts.Select(part => part.Id.Value == "at-cap" ? load(part) : part);
        var graph = new StructureGraph(yard.Keel, parts, yard.Joints);
        return GrappleSight.Of(graph, Yard.On("at-cap", 4), ToolNumbers.Grapple);
    }
}
