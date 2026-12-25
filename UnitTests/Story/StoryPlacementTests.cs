using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryPlacementTests
{
    private const string FirstNote =
        "That's the fourth Halvorsen with the same signature on the dump tag. Who signs off on that many ships?";

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedsOneAndTwo_HoldTheSameFragmentWordForWord()
    {
        var first = Storied.HostOf(Storied.Worlds[0], "note-1").Held.Single(held => held.Id == "note-1");
        var second = Storied.HostOf(Storied.Worlds[1], "note-1").Held.Single(held => held.Id == "note-1");

        Assert.Equal(FirstNote, first.Text);
        Assert.Equal(first.Text, second.Text);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedsOneAndTwo_PutTheFragmentInDifferentWrecks()
    {
        var first = Storied.HostOf(Storied.Worlds[0], "note-1");
        var second = Storied.HostOf(Storied.Worlds[1], "note-1");

        Assert.NotEqual(first.Spot.Seed, second.Spot.Seed);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_SeedsOneAndTwo_ReshuffleMostFragments()
    {
        var moved = Storied.Story.Scattered.Count(fragment =>
            Storied.HostOf(Storied.Worlds[0], fragment.Id).Spot.Seed !=
            Storied.HostOf(Storied.Worlds[1], fragment.Id).Spot.Seed);

        Assert.True(moved > Storied.Story.Scattered.Count() / 2, $"only {moved} fragments moved");
    }


    [Fact]
    [Trait("Example", "E7")]
    public static void Of_AWorldSeed_IsKeptOnTheWorldSoASaveCanBuildItAgain()
    {
        Assert.Equal(7, Storied.World(7).Seed);
        Assert.Equal(Storied.World(7).Spots, Storied.World(Storied.World(7).Seed).Spots);
    }

    [Fact]
    public static void Of_TheSameSeedTwice_GivesTheSameWorld()
    {
        Assert.Equal(
            Storied.World(7).Spots.Select(spot => spot.Seed),
            Storied.World(7).Spots.Select(spot => spot.Seed));
    }
}
