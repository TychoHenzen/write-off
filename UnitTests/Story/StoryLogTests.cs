using WriteOff.Core.Story;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryLogTests
{
    [Fact]
    public static void Reads_ANewFragment_ReturnsItOnce()
    {
        var log = new StoryLog(Storied.Story);

        var first = log.Reads(["note-1"]);
        var again = log.Reads(["note-1"]);

        Assert.Equal(["note-1"], first.Select(fragment => fragment.Id));
        Assert.Empty(again);
    }

    [Fact]
    public static void Reads_AnUnknownId_IsIgnored()
    {
        var log = new StoryLog(Storied.Story);

        Assert.Empty(log.Reads(["no-such-fragment"]));
        Assert.Empty(log.Read);
    }

    [Fact]
    public static void Places_FragmentsThatNameNoPlace_ListNone()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["note-1", "tally-bunk"]);

        Assert.Empty(log.Places);
    }

    [Fact]
    public static void Places_AFragmentNamingAPlace_ListsItsAnchor()
    {
        var log = new StoryLog(Storied.Story);
        log.Reads(["pods-away"]);

        Assert.Equal(["beacon"], log.Places.Select(anchor => anchor.Id));
    }
}
