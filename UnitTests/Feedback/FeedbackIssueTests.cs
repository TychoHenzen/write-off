using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackIssueTests
{
    private const string Folder = "user://feedback/20261201-133012-345";

    private const string SavedTo =
        @"C:\Users\player\AppData\Roaming\Godot\app_userdata\Write-off\feedback\20261201-133012";

    [Theory]
    [Trait("Example", "E1")]
    [InlineData("The jaws let go of the hauler", "Feedback: The jaws let go of the hauler")]
    [InlineData("  The cutter stalled.\nThen the lance went out.", "Feedback: The cutter stalled.")]
    [InlineData("\n\nThe jaws let go\r\nof the hauler", "Feedback: The jaws let go")]
    public static void Title_Words_IsFeedbackAndTheirFirstLine(string words, string expected)
    {
        var report = Reports.Report() with { Text = words };

        var title = FeedbackIssue.Title(report);

        Assert.Equal(expected, title);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Title_LongFirstLine_KeepsEightyCharactersOfIt()
    {
        var report = Reports.Report() with { Text = new string('a', 80) + "b" };

        var title = FeedbackIssue.Title(report);

        Assert.Equal("Feedback: " + new string('a', 80), title);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void Body_Report_HoldsTheSavedReportAndNamesItsFolder()
    {
        var report = Reports.Report();

        var body = FeedbackIssue.Body(report, Folder);

        Assert.Contains(FeedbackMarkdown.Render(report), body, StringComparison.Ordinal);
        Assert.Contains(
            @"%APPDATA%\Godot\app_userdata\Write-off\feedback\20261201-133012-345",
            body,
            StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void File_LongLog_GivesGhTheWholeBodyOnItsInput()
    {
        // Longer than the 32,767 characters a Windows command line holds.
        var report = Reports.Report() with { Log = [new string('x', 40_000)] };
        var gitHub = new StubGitHub(new Dictionary<string, string>());

        FeedbackIssue.File(report, Folder, gitHub);

        Assert.Equal(FeedbackIssue.Body(report, Folder), gitHub.InputOf("issue"));
        Assert.Contains(("--body-file", "-"), gitHub.Calls[0].Zip(gitHub.Calls[0].Skip(1)));
    }

    [Fact]
    [Trait("Example", "E1")]
    public static void FiledNotice_IssueAddress_NamesTheFolderAndTheIssueNumber()
    {
        var notice = FeedbackIssue.FiledNotice(SavedTo, "https://github.com/TychoHenzen/write-off/issues/131\n");

        Assert.Equal($"Feedback saved to {SavedTo} and filed as issue #131", notice);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void UnfiledNotice_Reason_NamesTheFolderAndWhyNoIssueWasFiled()
    {
        var notice = FeedbackIssue.UnfiledNotice(SavedTo, "no GitHub login on this machine");

        Assert.Equal(
            $"Feedback saved to {SavedTo}, but no GitHub issue was filed: no GitHub login on this machine",
            notice);
    }
}
