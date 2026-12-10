using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackBoardTests
{
    private const string Folder = "user://feedback/20261201-133012-345";
    private const string Address = "https://github.com/TychoHenzen/write-off/issues/131";

    private const string ItemsReply = """
        {"data":{"resource":{"projectItems":{"nodes":[
        {"id":"PVTI_elsewhere","project":{"id":"PVT_kwHOAFboXs4BiVn2"}},
        {"id":"PVTI_feedback","project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}]}}}}
        """;

    [Fact]
    [Trait("Example", "E2")]
    public static void CreateArguments_Report_PutTheIssueOnTheWriteOffBoard()
    {
        var arguments = FeedbackIssue.CreateArguments(Reports.Report());

        Assert.Contains(("--project", "Write-Off"), arguments.Zip(arguments.Skip(1)));
    }

    [Fact]
    [Trait("Example", "E2")]
    public static void BacklogArguments_BoardItem_SetItsStatusToBacklog()
    {
        var arguments = FeedbackBoard.BacklogArguments("PVTI_lAHOAFboXs4Bt4_-zgfeedback");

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
        var gitHub = new StubGitHub(Replies(ItemsReply));

        var filing = FeedbackIssue.File(Reports.Report(), Folder, gitHub);

        var backlog = FeedbackBoard.BacklogArguments("PVTI_feedback");
        Assert.Contains(gitHub.Calls, call => call.SequenceEqual(backlog));
        Assert.Null(filing.BoardProblem);
    }

    [Theory]
    [Trait("Example", "E1")]
    [InlineData("api", ItemsReply)]
    [InlineData("project", ItemsReply)]
    [InlineData("", """{"data":{"resource":{"projectItems":{"nodes":[]}}}}""")]
    [InlineData("", "not json")]
    public static void File_BacklogNotSet_StillNamesTheIssueThatWasFiled(string failing, string itemsReply)
    {
        var gitHub = new StubGitHub(Replies(itemsReply), failing);

        var filing = FeedbackIssue.File(Reports.Report(), Folder, gitHub);

        Assert.Equal("Feedback saved to here and filed as issue #131", filing.Notice("here"));
        Assert.NotNull(filing.BoardProblem);
    }

    private static Dictionary<string, string> Replies(string itemsReply) =>
        new Dictionary<string, string> { ["issue"] = Address + "\n", ["api"] = itemsReply };
}
