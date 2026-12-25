using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

/// <summary>A player finds a part's evidence only where its words show: a dark screen holds nothing to find.</summary>
public sealed class ShownEvidenceTests
{
    private static readonly PartSign Screen = new("records", Vector3.Zero, SignFacing.Fore) { NeedsPower = true };

    [Fact]
    [Trait("Example", "E5")]
    public static void On_ADeadTerminalWithLogs_GivesNothing()
    {
        Assert.Empty(ShownEvidence.On(Terminal()));
    }

    [Fact]
    [Trait("Example", "E5")]
    public static void On_APoweredTerminalWithLogs_GivesItsLogs()
    {
        Assert.Equal(["LOG\nfire", "LOG\nleak"], ShownEvidence.On(Terminal() with { Powered = true }));
    }

    [Fact]
    public static void On_APhotoWithNoSign_GivesItsEvidence()
    {
        var photo = Drops.Part("bunk", 5, 0) with { Evidence = ["PHOTO\ncrew"] };

        Assert.Equal(["PHOTO\ncrew"], ShownEvidence.On(photo));
    }

    [Fact]
    public static void On_ADeadSignStoredInsideThePart_DoesNotHideItsEvidence()
    {
        var stored = new PartSign("hidden", Vector3.Zero, SignFacing.Stored) { NeedsPower = true };
        var part = Drops.Part("crate", 5, 0) with { Signs = [stored], Evidence = ["MANIFEST\ncrates"] };

        Assert.Equal(["MANIFEST\ncrates"], ShownEvidence.On(part));
    }

    private static Part Terminal() =>
        Drops.Part("log-terminal", 20, 0) with { Signs = [Screen], Evidence = ["LOG\nfire", "LOG\nleak"] };
}
