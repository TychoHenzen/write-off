using WriteOff.Core.Grappling;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>Where the grapple tears nothing, and what its sight and panel line say of a component.</summary>
public sealed class GrappleTearEdgeTests
{
    private static readonly StructureGraph Hauler = Shipped.Hauler();
    private static readonly PartId Console = new("console");
    private static readonly IReadOnlyList<MaterialMass> Heavy = [MaterialMass.Of(Streams.Ferrous, 2000)];

    [Fact]
    public static void Step_HoldingAFreePiece_TearsNothingWithTheRayOnAComponent()
    {
        var free = Pulls.Driven(Hauler, "console", 2);
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        grapple.Step(free, Pulls.Aimed(free, "console"), 0.25f);

        var torn = grapple.Step(free, Pulls.Aimed(free, "pump"), 2);

        Assert.Null(torn);
        Assert.Equal(Console, grapple.Tether?.Part);
    }

    [Fact]
    public static void Step_KeyStillDownAfterARelease_TearsNothing()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        grapple.Release();

        Assert.Null(grapple.Step(Hauler, Pulls.Aimed(Hauler, "console"), 2));
    }

    [Fact]
    public static void Of_ComponentOverTheCap_TooHeavy()
    {
        var parts = Hauler.Parts.Select(part => part.Id == Console ? part with { Composition = Heavy } : part);
        var heavy = new StructureGraph(Hauler.Keel, parts, Hauler.Joints);

        var sight = GrappleSight.Of(heavy, Pulls.Aimed(heavy, "console"), Pulls.Tunables);

        Assert.Equal(HookVerdict.TooHeavy, sight.Verdict);
    }

    [Fact]
    public static void Readout_ComponentJoinedToTheShip_SaysToHoldAndThenHowFarTheJointHasTorn()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        grapple.Step(Hauler, Pulls.Aimed(Hauler, "console"), 0);
        var idle = GrappleReadout.Of(grapple);

        grapple.Step(Hauler, Pulls.Aimed(Hauler, "console"), 0.25f);

        Assert.Equal(("Hold to tear it loose", "Tearing loose: 25%"), (idle, GrappleReadout.Of(grapple)));
    }
}
