using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Grappling;

/// <summary>
/// The grapple pulling on the hand-built hauler's console, which two bolts hold, and on its pump, which two others do.
/// </summary>
public sealed class GrappleTearTests
{
    private static readonly StructureGraph Hauler = Shipped.Hauler();
    private static readonly PartId Console = new("console");

    [Fact]
    public static void Step_PullingOnAComponent_TearsOutOneJointForEachSecond()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        var target = Pulls.Aimed(Hauler, "console");

        var early = Enumerable.Range(0, 3).Select(_ => grapple.Step(Hauler, target, 0.25f)).ToList();
        var torn = grapple.Step(Hauler, target, 0.25f);

        Assert.All(early, Assert.Null);
        Assert.Single(torn!.Graph.JointsOf(Console));
    }

    [Fact]
    public static void Step_LettingGoBeforeTheJointTears_LosesTheWorkOnIt()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        var target = Pulls.Aimed(Hauler, "console");

        grapple.Step(Hauler, target, 0.75f);
        grapple.Step(Hauler, target, 0);

        Assert.Null(grapple.TearFraction);
        Assert.Null(grapple.Step(Hauler, target, 0.75f));
        Assert.Equal(0.75f, grapple.TearFraction);
    }

    [Fact]
    public static void Step_AimingAtAnotherComponent_LosesTheWorkOnTheFirst()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);

        grapple.Step(Hauler, Pulls.Aimed(Hauler, "console"), 0.75f);

        Assert.Null(grapple.Step(Hauler, Pulls.Aimed(Hauler, "pump"), 0.75f));
    }

    [Fact]
    public static void Step_TheLastJointTears_HooksTheFreedPartAtOnce()
    {
        var grapple = new Grapple(Pulls.Tunables, ToolNumbers.Set.Surge);
        var driven = Pulls.Driven(Hauler, "console", 1);

        var torn = grapple.Step(driven, Pulls.Aimed(driven, "console"), 1);

        Assert.Equal(HookVerdict.Hookable, grapple.Sight?.Verdict);
        Assert.Equal(Console, grapple.Tether?.Part);
        Assert.True(torn?.Severed.Holds(Console));
    }

}
