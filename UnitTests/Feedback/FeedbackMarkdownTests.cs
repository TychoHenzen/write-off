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
    [InlineData("- Renderer: Test GPU (d3d12)\n")]
    [InlineData("- Viewport: 1152 x 648 px\n")]
    [InlineData("- Frame rate: 59.9 fps\n")]
    public static void Render_Report_ListsTheContext(string line)
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        Assert.Contains(line, markdown, StringComparison.Ordinal);
    }
}
