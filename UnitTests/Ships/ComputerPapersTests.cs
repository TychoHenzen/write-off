using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>Which fragments a ship computer shows: a dead screen shows none, so a player cannot read them.</summary>
public sealed class ComputerPapersTests
{
    private static readonly Part Terminal = Drops.Part("log-terminal", 5, 0) with
    {
        Look = Computers.Terminal,
        Papers = ["pods-away"],
        Signs = [new PartSign("NOTE", Vector3.Zero, SignFacing.Fore) { NeedsPower = true }],
    };

    [Fact]
    [Trait("Example", "E6")]
    public static void PapersShown_ADeadScreen_ShowsNoFragment()
    {
        Assert.Empty(Computers.PapersShown(Terminal));
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void PapersShown_AScreenWithACellPluggedIn_ShowsItsFragments()
    {
        var powered = Terminal with { Powered = true };

        Assert.Equal(["pods-away"], Computers.PapersShown(powered));
    }

    [Fact]
    public static void PapersShown_APartWithNoPapers_ShowsNone()
    {
        Assert.Empty(Computers.PapersShown(Drops.Part("panel", 5, 0) with { Powered = true }));
    }
}
