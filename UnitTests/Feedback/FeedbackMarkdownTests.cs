using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackMarkdownTests
{
    [Fact]
    public static void Render_Report_HeadingThenTrimmedWords()
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        Assert.StartsWith(
            "# Feedback 20261201-133012-345\n\n## What the player wrote\n\nThe cutter stalled.\n\n## Context\n",
            markdown,
            StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("- Taken: 2026-12-01 13:30:12 UTC\n")]
    [InlineData("- Engine: 4.7.1.stable.mono\n")]
    [InlineData("- OS: Windows 11\n")]
    [InlineData("- Renderer: Test GPU (d3d12)\n")]
    [InlineData("- Viewport: 1152 x 648 px\n")]
    [InlineData("- Frame rate: 59.9 fps\n")]
    public static void Render_Report_ListsTheContext(string line)
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        Assert.Contains(line, markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_Report_ListsTheBay()
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        // The blank first and last lines make the block start on a line of its own and end with a line end.
        Assert.Contains(
            """

            ## Bay

            - Player position: (1.00, 2.50, -3.00) m
            - Player velocity: (0.00, 0.25, 0.00) m/s
            - Player facing: (0.00, 0.00, -1.00)
            - Docked ship: Halvorsen Yards, early, 55 m, seed 2
            - Ship: 120 parts, 1 joint
            - Free pieces: 12, 3 awake, cap 200

            Tool panel:

            ```text
            Cutter, precision
            Weld: 40%
            ```

            """,
            markdown,
            StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_Report_PutsTheBayAfterTheContext()
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        var context = markdown.IndexOf("## Context", StringComparison.Ordinal);
        Assert.True(context < markdown.IndexOf("## Bay", StringComparison.Ordinal));
    }
}
