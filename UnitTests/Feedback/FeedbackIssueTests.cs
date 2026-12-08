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

    [Fact]
    [Trait("Example", "E2")]
    public static void BacklogArguments_BoardItem_SetItsStatusToBacklog()
    {
        var arguments = FeedbackIssue.BacklogArguments("PVTI_lAHOAFboXs4Bt4_-zgfeedback");

        // The Write-Off board, its Status field, and that field's Backlog option, as GitHub names them.
        string[] expected =
        [
            "project", "item-edit",
            "--id", "PVTI_lAHOAFboXs4Bt4_-zgfeedback",
            "--project-id", "PVT_kwHOAFboXs4Bt4_-",
            "--field-id", "PVTSSF_lAHOAFboXs4Bt4_-zhsAHVc",
            "--single-select-option-id", "9e5e1259",
        ];
        Assert.Equal(expected, arguments);
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void File_NewIssue_SetsItsItemOnTheWriteOffBoardToBacklog()
    {
        var gitHub = new StubGitHub(
            new Dictionary<string, string>
            {
                ["issue"] = "https://github.com/TychoHenzen/write-off/issues/131\n",
                ["api"] = """
                    {"data":{"resource":{"projectItems":{"nodes":[
                    {"id":"PVTI_elsewhere","project":{"id":"PVT_kwHOAFboXs4BiVn2"}},
                    {"id":"PVTI_feedback","project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}]}}}}
                    """,
            });

        FeedbackIssue.File(Reports.Report(), "user://feedback/20261201-133012-345", gitHub);

        var backlog = FeedbackIssue.BacklogArguments("PVTI_feedback");
        Assert.Contains(gitHub.Calls, call => call.SequenceEqual(backlog));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void UnfiledNotice_Reason_NamesTheFolderAndWhyNoIssueWasFiled()
    {
        const string folder = @"C:\Users\player\AppData\Roaming\Godot\app_userdata\Write-off\feedback\20261201-133012";

        var notice = FeedbackIssue.UnfiledNotice(folder, "no GitHub login on this machine");

        Assert.Equal(
            $"Feedback saved to {folder}, but no GitHub issue was filed: no GitHub login on this machine",
            notice);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void File_NoGitHubLogin_GivesTheReasonInsteadOfFailing()
    {
        // gh exits with code 4 when the machine has no GitHub login.
        var gitHub = new FailingGitHub(
            new GitHubCliException(4, "To get started with GitHub CLI, please run:  gh auth login"));

        FeedbackFiling filing = FeedbackIssue.File(Reports.Report(), "user://feedback/20261201-133012-345", gitHub);

        Assert.Equal("no GitHub login on this machine", filing.Problem);
    }
}
