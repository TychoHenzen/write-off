using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// What the air of a blown-out room leaves alone: a crate's bolt to the deck, a weld of two frames, a plate with no
/// crate before it, a cut that blew nothing out, and the room once it is empty. Same hold as
/// <see cref="BlowoutTearTests"/>.
/// </summary>
public sealed class BlowoutTearLimitsTests
{
    private const string Ring = "cargo3-ring1-port";
    private const string Wall = "cargo3-hull-port-1";
    private const string Crate = "cargo3-crate-2";

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_SecondCutIntoTheRoomThatBlewOut_BlowsNothingOut()
    {
        var after = Hold.AfterTheBlast(Hold.Cut(Ring, Wall));
        var next = after.JointsOf(new PartId("cargo3-hull-port-2"))[0];

        Assert.False(Severing.Sever(after, next.Id, 0).BlewOut);
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_BoltOfACrateToTheDeck_TearsNoPlateOffTheShell()
    {
        var crateCut = Hold.Cut(Crate, "cargo3-deck-port-1");

        Assert.True(crateCut.BlewOut);
        Assert.Empty(Blowout.Tear(crateCut, Hold.Hazards));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_WeldOfTwoFramesOfTheShell_OpensNoHoleToTearOut()
    {
        var weld = Hold.Cut(Ring, "cargo3-ring1-roof");

        Assert.True(weld.BlewOut);
        Assert.Empty(Blowout.Tear(weld, Hold.Hazards));
    }

    [Fact]
    [Trait("Example", "E14")]
    public static void Tear_WallPlateWithNoCrateBeforeItOnItsSideOfTheRoom_ThrowsNoCrate()
    {
        var tears = Blowout.Tear(Hold.Cut("cargo3-ring0-starboard", "cargo3-hull-starboard-0"), Hold.Hazards);

        var freed = tears.Select(torn => torn.Cut.Split).OfType<PieceSplit>().SelectMany(split => split.Leaving);
        Assert.Equal(["cargo3-hull-starboard-0"], freed.Select(part => part.Value));
    }

    [Fact]
    public static void Tear_CutThatBlewNothingOut_NothingTorn()
    {
        var line = Hold.Graph.Parts.First(part => part.Id.Value.StartsWith("fuel-pipe-", StringComparison.Ordinal));
        var cut = Severing.Sever(Hold.Graph, Hold.Graph.JointsOf(line.Id)[0].Id, 0);

        Assert.Empty(Blowout.Tear(cut, Hold.Hazards));
    }
}
