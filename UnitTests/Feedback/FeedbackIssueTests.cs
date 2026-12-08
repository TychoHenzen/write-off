using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackIssueTests
{
    [Fact]
    [Trait("Example", "E1")]
    public static void Title_Report_IsFeedbackAndThePlayersWords()
    {
        var report = new FeedbackReport
        {
            Text = "The jaws let go of the hauler",
            Scene = Reports.Scene(),
            HasScreenshot = true,
            Log = [],
        };

        var title = FeedbackIssue.Title(report);

        Assert.Equal("Feedback: The jaws let go of the hauler", title);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Body_Report_HoldsTheSavedReportAndNamesItsFolder()
    {
        var report = Reports.Report();

        var body = FeedbackIssue.Body(report, "user://feedback/20261201-133012-345");

        Assert.Contains(FeedbackMarkdown.Render(report), body, StringComparison.Ordinal);
        Assert.Contains(
            @"%APPDATA%\Godot\app_userdata\Write-off\feedback\20261201-133012-345",
            body,
            StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void FiledNotice_IssueAddress_NamesTheFolderAndTheIssueNumber()
    {
        const string folder = @"C:\Users\player\AppData\Roaming\Godot\app_userdata\Write-off\feedback\20261201-133012";

        var notice = FeedbackIssue.FiledNotice(folder, "https://github.com/TychoHenzen/write-off/issues/131\n");

        Assert.Equal($"Feedback saved to {folder} and filed as issue #131", notice);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void CreateArguments_Report_PutTheIssueOnTheWriteOffBoard()
    {
        var report = Reports.Report();

        var arguments = FeedbackIssue.CreateArguments(report, "user://feedback/20261201-133012-345");

        Assert.Contains(("--project", "Write-Off"), arguments.Zip(arguments.Skip(1)));
    }
}
