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
}
