using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

/// <summary>
/// What filing does with a board reply that cannot name the issue's item. The issue exists by then, so the report
/// still counts as filed and the reply's shape must never fault the filing.
/// </summary>
public sealed class FeedbackBoardReplyTests
{
    private const string Folder = "user://feedback/20261201-133012-345";
    private const string Address = "https://github.com/TychoHenzen/write-off/issues/131";
    private const string NotOnBoard = "the issue is not on the Write-Off board";

    [Theory]
    [Trait("Example", "E1")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("""{"data":{"resource":null}}""")]
    public static void File_ReplyWithNoItems_SaysTheIssueIsNotOnTheBoard(string itemsReply)
    {
        Assert.Equal(NotOnBoard, BoardProblemOfFiling(itemsReply));
    }

    [Theory]
    [Trait("Example", "E1")]
    [InlineData("""{"project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}""")]
    [InlineData("""{"id":null,"project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}""")]
    [InlineData("""{"id":"","project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}""")]
    public static void File_BoardItemWithNoId_SaysTheIssueIsNotOnTheBoard(string item)
    {
        Assert.Equal(NotOnBoard, BoardProblemOfFiling(Nodes(item)));
    }

    [Theory]
    [Trait("Example", "E1")]
    [InlineData("5")]
    [InlineData("""{"id":7,"project":{"id":"PVT_kwHOAFboXs4Bt4_-"}}""")]
    [InlineData("""{"id":"PVTI_feedback","project":7}""")]
    public static void File_BoardItemOfTheWrongShape_GivesABoardProblem(string item)
    {
        Assert.NotNull(BoardProblemOfFiling(Nodes(item)));
    }

    private static string Nodes(string item) =>
        """{"data":{"resource":{"projectItems":{"nodes":[""" + item + "]}}}}";

    // Files a report whose board reply is the one given, and checks that the report still counts as filed and that
    // no Backlog was set. Returns why the Backlog could not be set.
    private static string? BoardProblemOfFiling(string itemsReply)
    {
        var replies = new Dictionary<string, string> { ["issue"] = Address + "\n", ["api"] = itemsReply };
        var gitHub = new StubGitHub(replies);

        var filing = FeedbackIssue.File(Reports.Report(), Folder, gitHub);

        Assert.Equal("Feedback saved to here and filed as issue #131", filing.Notice("here"));
        Assert.DoesNotContain(gitHub.Calls, call => call[0] == "project");
        return filing.BoardProblem;
    }
}
