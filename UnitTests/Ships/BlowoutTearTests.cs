using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// What the air of a blown-out room tears loose, on the cargo hold of the seed 1 hauler. The cut is a bolt of its port
/// wall plate, which stands between rings 1 and 2 with crate 2 in front of it, and the other crates and tank elsewhere.
/// </summary>
public sealed class BlowoutTearTests
{
    private const string Ring = "cargo3-ring1-port";
    private const string Wall = "cargo3-hull-port-1";
    private const string Crate = "cargo3-crate-2";

    private static readonly Severance WallCut = Hold.Cut(Ring, Wall);

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfTheHoldsWallPlate_TearsThePlateOffAndThrowsItStraightOut()
    {
        var plate = Leaving(Wall);

        AssertVector.Near(new Vector3(-Hold.Hazards.BlastSpeed, 0, 0), plate.Velocity);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfTheHoldsWallPlate_ThrowsTheNearestCrateOutThroughTheHole()
    {
        var crate = Leaving(Crate);

        var from = Hold.Graph.Part(new PartId(Crate)).Shape.Centroid;
        var hole = Opening.Of(WallCut);
        var arrival = from + (crate.Velocity * ((hole.Center.X - from.X) / crate.Velocity.X));
        Assert.Equal(Hold.Hazards.BlastSpeed, crate.Velocity.Length(), 0.001f);
        Assert.True(hole.Fronts(arrival), $"The crate reaches the wall plane at {arrival}, past the hole's edge.");
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfTheHoldsWallPlate_LeavesEveryOtherCrateAndTheTankBolted()
    {
        var after = Hold.AfterTheBlast(WallCut);

        string[] stayers = ["crate-1", "crate-3", "crate-4", "crate-5", "fuel-tank-0"];
        Assert.All(
            stayers.Select(stayer => new PartId($"cargo3-{stayer}")),
            id => Assert.Equal(Hold.Graph.JointsOf(id).Count, after.JointsOf(id).Count));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfTheHoldsWallPlate_LeavesTheDeckBoltedToItsRings()
    {
        var after = Hold.AfterTheBlast(WallCut);

        var deck = after.JointsOf(new PartId("cargo3-deck-port-1"));

        Assert.Equal(4, deck.Count);
        Assert.All(deck, joint => Assert.StartsWith("cargo3-ring", joint.Other(new("cargo3-deck-port-1")).Value));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfTheHoldsWallPlate_FreesBothOnTheirOwnPieces()
    {
        var after = Hold.AfterTheBlast(WallCut);

        Assert.Equal([Wall], after.PieceOf(new PartId(Wall)).Parts.Select(part => part.Id.Value));
        Assert.Equal([Crate], after.PieceOf(new PartId(Crate)).Parts.Select(part => part.Id.Value));
    }

    private static Torn Leaving(string part) => Blowout.Tear(WallCut, Hold.Hazards)
        .Single(torn => torn.Cut.Split is { } split && split.Leaving.Contains(new PartId(part)));
}
