using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class FeedbackSceneTests
{
    [Fact]
    public static void FolderName_TakenAtPlusTwo_UtcToTheMillisecond()
    {
        var scene = Reports.Scene();

        var name = scene.FolderName;

        Assert.Equal("20261201-133012-345", name);
    }
}
