using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// What the air of a room that blew out does to what floats near it: the player, and a loose crate. The weld of
/// <see cref="ShipFiles.KeelAndPlate"/>, at (0, 0.5, 0), holds the plate under <see cref="HeldAir.Room"/>.
/// </summary>
public sealed class BlowoutShoveTests
{
    private static readonly Severance Cut = Severing.Sever(
        ShipFiles.Assemble(HeldAir.Sealed(ShipFiles.KeelAndPlate)), new JointId(0), 0);

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_PlayerOutsideNearACutThatBlewOut_PushesThemAwayFromTheRoomAtTheBlastSpeed()
    {
        // The player floats 1.5 m from the weld, beside the room, so within the 3 m of the cut that #146 says the
        // blast reaches.
        var player = new Vector3(1.5f, 0.5f, 0);

        var shove = Blowout.Shove(Cut, player, Hold.Hazards);

        Assert.Equal(Hold.Hazards.BlastSpeed, shove.Length(), 0.001f);
        var inward = Vector3.Dot(shove, player - HeldAir.Room.Center) > 0;
        Assert.True(inward, $"the shove {shove} points back into the room");
        Assert.True(Vector3.Dot(shove, player - new Vector3(0, 0.5f, 0)) > 0, $"the shove {shove} points at the cut");
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_LooseCrateInsideARoomThatBlewOut_ThrowsItOutThroughTheCutAtTheBlastSpeed()
    {
        // A loose crate at the middle of the room, 1 m above the plate that the weld holds.
        var crate = HeldAir.Room.Center;

        var shove = Blowout.Shove(Cut, crate, Hold.Hazards);

        Assert.Equal(Hold.Hazards.BlastSpeed, shove.Length(), 0.001f);
        Assert.True(Vector3.Dot(shove, new Vector3(0, 0.5f, 0) - crate) > 0, $"the shove {shove} points off the cut");
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_PlayerBeyondTheReachOfTheCut_NotMoved()
    {
        var beyond = new Vector3(0.5f + Hold.Hazards.BlastReach, 0.5f, 0);

        Assert.Equal(Vector3.Zero, Blowout.Shove(Cut, beyond, Hold.Hazards));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Shove_PlayerStandingInFrontOfTheHole_IsDrivenStraightOutOfIt()
    {
        var below = new Vector3(0, 0.5f - 1, 0);

        var shove = Blowout.Shove(Cut, below, Hold.Hazards);

        AssertVector.Near(new Vector3(0, -Hold.Hazards.BlastSpeed, 0), shove);
    }

    [Fact]
    public static void Shove_CutThatBlewNothingOut_NotMoved()
    {
        var plain = Severing.Sever(ShipFiles.Assemble(ShipFiles.KeelAndPlate), new JointId(0), 0);

        Assert.Equal(Vector3.Zero, Blowout.Shove(plain, new Vector3(0, 0.5f, 1), Hold.Hazards));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Flung_CutThatSplitOffThePlateUnderTheRoom_ThrowsItOutOfTheHole()
    {
        var keelFrame = ShipFiles.KeelAndPlate.Parts[0] with { Kind = PartKind.Frame };
        var ship = ShipFiles.KeelAndPlate with { Parts = [keelFrame, ShipFiles.KeelAndPlate.Parts[1]] };
        var cut = Severing.Sever(ShipFiles.Assemble(HeldAir.Sealed(ship)), new JointId(0), 0);

        AssertVector.Near(new Vector3(0, -Hold.Hazards.BlastSpeed, 0), Blowout.Flung(cut, Hold.Hazards));
    }

    [Fact]
    public static void Flung_CutThatSetNothingLoose_Zero() =>
        Assert.Equal(Vector3.Zero, Blowout.Flung(Hold.Cut("cargo3-ring1-port", "cargo3-hull-port-1"), Hold.Hazards));

    [Fact]
    public static void Flung_CutThatBlewNothingOut_Zero()
    {
        var plain = Severing.Sever(ShipFiles.Assemble(ShipFiles.KeelAndPlate), new JointId(0), 0);

        Assert.Equal(Vector3.Zero, Blowout.Flung(plain, Hold.Hazards));
    }
}
