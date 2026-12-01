using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackMarkdownLogTests
{
    private const string Fence = "```";

    [Fact]
    public static void Render_WithAnImage_NamesTheFile()
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        Assert.Contains("- Screenshot: screenshot.png\n", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_WithoutAnImage_SaysNone()
    {
        var report = Reports.Report();
        var blank = report with { HasScreenshot = false };

        var markdown = FeedbackMarkdown.Render(blank);

        Assert.Contains("- Screenshot: none, the renderer gave no image\n", markdown, StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_WithLogLines_EndsWithThemFenced()
    {
        var report = Reports.Report();

        var markdown = FeedbackMarkdown.Render(report);

        Assert.EndsWith(
            $"## Recent log\n\n{Fence}text\nfirst\nsecond\n{Fence}\n",
            markdown,
            StringComparison.Ordinal);
    }

    [Fact]
    public static void Render_WithNoLogLines_SaysSo()
    {
        var report = Reports.Report();
        var quiet = report with { Log = [] };

        var markdown = FeedbackMarkdown.Render(quiet);

        Assert.EndsWith("## Recent log\n\nNo log lines.\n", markdown, StringComparison.Ordinal);
    }
}
