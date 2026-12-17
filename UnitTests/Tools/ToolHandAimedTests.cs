using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The part and the piece in the crosshair, on <see cref="ShipFiles.Chain"/>.</summary>
public sealed class ToolHandAimedTests
{
    private static readonly Aim OnTheBracket = new(new PartId("b-bracket"), new Vector3(0, 0.65f, 0), Vector3.UnitX);

    [Fact]
    public static void Step_AimOnAPartOfAJoinedPiece_AimedIsThatPartAndTheWholePiece()
    {
        var hand = ToolNumbers.Hand();

        hand.Step(ShipFiles.Chain, OnTheBracket, 0);

        Assert.Equal(new PartId("b-bracket"), hand.Aimed?.Part.Id);
        Assert.Equal(4, hand.Aimed?.Piece.Parts.Count);
    }

    [Fact]
    public static void Step_AimTakenAway_NothingAimed()
    {
        var hand = ToolNumbers.Hand();
        hand.Step(ShipFiles.Chain, OnTheBracket, 0);

        hand.Step(ShipFiles.Chain, null, 0);

        Assert.Null(hand.Aimed);
    }
}
