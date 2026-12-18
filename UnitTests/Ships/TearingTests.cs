using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>Tearing the hand-built hauler's console, which two bolts hold to the deck, off its deck.</summary>
public sealed class TearingTests
{
    private static readonly PartId Console = new("console");

    [Fact]
    public static void Tear_PartOnTwoBolts_TearsOutTheFirstAndCostsTwentyPoints()
    {
        var hauler = Shipped.Hauler();

        var tear = Tearing.Tear(hauler, Console, 0.2);

        Assert.Equal(hauler.JointsOf(Console)[0], tear.Severed);
        Assert.Equal(hauler.JointsOf(Console).Skip(1), tear.Graph.JointsOf(Console));
        Assert.Equal(0.6, tear.Graph.Part(Console).Condition, 6);
        Assert.Equal(0.2, tear.Graph.Part(Console).TearDamage, 6);
    }

    [Fact]
    public static void Tear_TornTwice_TheDamageAdds()
    {
        var once = Tearing.Tear(Shipped.Hauler(), Console, 0.2).Graph;

        var twice = Tearing.Tear(once, Console, 0.2);

        Assert.Equal(0.4, twice.Graph.Part(Console).TearDamage, 6);
        Assert.Empty(twice.Graph.JointsOf(Console));
        Assert.Equal(new PartId("console"), twice.Split?.Leaving.Single());
    }

    [Fact]
    public static void Tear_LessConditionLeftThanTheTear_StopsAtZeroAndKeepsOnlyWhatItCost()
    {
        var part = Tearing.Tear(WithConsoleAt(0.1), Console, 0.2).Graph.Part(Console);

        Assert.Equal(0, part.Condition, 6);
        Assert.Equal(0.1, part.TearDamage, 6);
    }

    [Fact]
    public static void Tear_AJointOfTheTorn_LeavesNoSlagOnEitherPart()
    {
        var tear = Tearing.Tear(Shipped.Hauler(), Console, 0.2);

        Assert.All([Console, tear.Severed.Other(Console)], part => Assert.Equal(0, tear.Graph.Part(part).Slag));
    }

    [Fact]
    public static void Tear_PartNoJointHolds_Throws()
    {
        var free = Pulls.Driven(Shipped.Hauler(), "console", 2);

        Assert.Throws<ArgumentException>(() => Tearing.Tear(free, Console, 0.2));
    }

    private static StructureGraph WithConsoleAt(double condition)
    {
        var hauler = Shipped.Hauler();
        var parts = hauler.Parts.Select(part => part.Id == Console ? part with { Condition = condition } : part);
        return new StructureGraph(hauler.Keel, parts, hauler.Joints);
    }
}
