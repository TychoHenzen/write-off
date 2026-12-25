using WriteOff.Core.Generation;
using WriteOff.Core.Story;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Story;

public sealed class StoryFileTests
{
    [Fact]
    public static void Load_TheShippedFile_HoldsTheTenApprovedNotesAndTheAnchorChain()
    {
        Assert.Equal(13, Storied.Story.Fragments.Count);
        Assert.Equal(2, Storied.Story.Anchors.Count);
    }

    [Theory]
    [InlineData("\"per_wreck\": 2", "\"per_wreck\": 0", "per_wreck")]
    [InlineData("\"seed_span\": 200", "\"seed_span\": 0", "seed_span")]
    [InlineData("\"notice_seconds\": 8", "\"notice_seconds\": 0", "notice_seconds")]
    [InlineData("\"place\": \"beacon\"", "\"place\": \"nowhere\"", "nowhere")]
    [InlineData("\"id\": \"tally\",", "\"id\": \"beacon\",", "beacon twice")]
    [InlineData("\"id\": \"note-2\"", "\"id\": \"note-1\"", "note-1 twice")]
    [InlineData("\"anchor\": \"tally\"", "\"anchor\": \"beacon\"", "tally carries no fragment")]
    public static void Load_ABrokenValue_FailsNamingIt(string find, string replace, string expected)
    {
        var message = DataFile.ProblemOf<StoryTunables>("story.json", new DataFile.Edit(find, replace));

        Assert.Contains(expected, message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Load_FewerSpotsThanScatteredFragments_FailsNamingTheSpots()
    {
        var text = DataFile.Text("story.json").ReplaceLineEndings("\n");
        var cut = text.IndexOf("    { \"position\": { \"x\": -60", StringComparison.Ordinal);
        var end = text.IndexOf("\n  ],\n  \"anchors\"", StringComparison.Ordinal);
        var json = text.Remove(cut, end - cut).Replace("},\n  ],", "}\n  ],", StringComparison.Ordinal);

        var error = Assert.Throws<InvalidDataException>(() =>
            TuningJson.Parse<StoryTunables>(json, "story.json"));

        Assert.Contains("host_spots", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_AnAnchorWhoseShipMissesAFragmentsNeeds_FailsNamingBoth()
    {
        var anchorMaker = Hauled.Ship(Storied.Story.AnchorOf("tally").Spot.Seed).Stats.Maker;
        var other = anchorMaker == ShipMaker.HalvorsenYards ? ShipMaker.MeridianKinetic : ShipMaker.HalvorsenYards;
        var setting = Storied.Asking("tally-bunk", new FragmentNeeds { Maker = other });

        var error = Assert.Throws<InvalidDataException>(() => StoryPlacement.Of(1, setting));

        Assert.Contains("tally", error.Message, StringComparison.Ordinal);
        Assert.Contains("tally-bunk", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void Of_AFragmentNoShipFits_FailsNamingIt()
    {
        var needs = new FragmentNeeds { Era = ShipEra.Middle, Maker = ShipMaker.HalvorsenYards };

        var error = Assert.Throws<InvalidDataException>(() =>
            StoryPlacement.Of(1, Storied.Asking("note-1", needs)));

        Assert.Contains("note-1", error.Message, StringComparison.Ordinal);
    }
}
