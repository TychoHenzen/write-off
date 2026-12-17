using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

/// <summary>Which ship a report names, so a reader needs no screenshot to tell what it is about.</summary>
public sealed class FeedbackMarkdownShipTests
{
    [Fact]
    public static void Render_GeneratedHauler_NamesItAndTheSeedItWasGeneratedFrom()
    {
        var docked = new DockedShip { Name = "Meridian Kinetic, middle, 55 m", Seed = 2 };

        var markdown = FeedbackMarkdown.Render(Reports.Report(docked));

        const string Line = "\n- Docked ship: Meridian Kinetic, middle, 55 m, seed 2\n";
        Assert.Contains(Line, markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_HandBuiltShip_NamesItAndSaysItHasNoSeed()
    {
        var docked = new DockedShip { Name = "Halvorsen hauler, hand-built" };

        var markdown = FeedbackMarkdown.Render(Reports.Report(docked));

        Assert.Contains("\n- Docked ship: Halvorsen hauler, hand-built, no seed\n", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_EmptyJaws_SaysNoShipIsDocked()
    {
        var markdown = FeedbackMarkdown.Render(Reports.Report(docked: null));

        Assert.Contains("\n- Docked ship: none\n", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_SeedZero_IsASeedAndNotNoSeed()
    {
        var docked = new DockedShip { Name = "Halvorsen Yards, early, 55 m", Seed = 0 };

        var markdown = FeedbackMarkdown.Render(Reports.Report(docked));

        Assert.Contains("\n- Docked ship: Halvorsen Yards, early, 55 m, seed 0\n", markdown, StringComparison.Ordinal);
    }
}
