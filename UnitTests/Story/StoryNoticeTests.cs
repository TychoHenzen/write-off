using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryNoticeTests
{
    [Fact]
    [Trait("Example", "E6")]
    public static void Of_AFragmentNamingAPlace_SaysThePlaceIsOnTheRingMap()
    {
        var notice = StoryNotice.Of(Storied.Story, [Storied.Fragment("pods-away")]);

        Assert.Contains("Old salvage beacon", notice, StringComparison.Ordinal);
        Assert.Contains("marked on your ring map", notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_AFragmentNamingNoPlace_OnlySaysItWasRead()
    {
        var notice = StoryNotice.Of(Storied.Story, [Storied.Fragment("note-1")]);

        Assert.DoesNotContain("ring map", notice, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_NothingNew_SaysNothing() => Assert.Empty(StoryNotice.Of(Storied.Story, []));
}
