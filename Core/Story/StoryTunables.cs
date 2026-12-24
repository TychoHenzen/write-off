using WriteOff.Core.Tuning;

namespace WriteOff.Core.Story;

/// <summary>The ring's story: fragments, anchors and how a world scatters them, from <c>Data/story.json</c>.</summary>
public sealed record StoryTunables : ITunables
{
    /// <summary>The number a new game's world is built from.</summary>
    public required int WorldSeed { get; init; }

    /// <summary>How many fragments one scattered wreck holds at most.</summary>
    public required int PerWreck { get; init; }

    /// <summary>The ship seeds a scattered wreck may be built from, 1 up to and including this.</summary>
    public required int SeedSpan { get; init; }

    /// <summary>How long the notice that a fragment was read stays up, in seconds.</summary>
    public required float NoticeSeconds { get; init; }

    /// <summary>How close the shuttle must fly to a marked anchor wreck for its HUD to name the place, in metres.</summary>
    public required float NearMetres { get; init; }

    /// <summary>The places scattered wrecks take, in order.</summary>
    public required IReadOnlyList<HostSpot> HostSpots { get; init; }

    public required IReadOnlyList<AnchorWreck> Anchors { get; init; }

    public required IReadOnlyList<Fragment> Fragments { get; init; }

    /// <summary>The fragments the world scatters, in the order of the file.</summary>
    public IEnumerable<Fragment> Scattered => Fragments.Where(fragment => fragment.Anchor is null);

    /// <summary>The anchor wreck called <paramref name="id"/>.</summary>
    public AnchorWreck AnchorOf(string id) => Anchors.Single(anchor => anchor.Id == id);

    public IEnumerable<string> Problems() => Counts().Concat(Names()).Concat(References());

    private IEnumerable<string> Counts() =>
        TuningChecks.Positive("story.per_wreck", PerWreck)
            .Concat(TuningChecks.Positive("story.seed_span", SeedSpan))
            .Concat(TuningChecks.Positive("story.notice_seconds", NoticeSeconds))
            .Concat(TuningChecks.Positive("story.near_metres", NearMetres))
            .Concat(HostSpots.Count < Scattered.Count()
                ? ["story.host_spots needs a spot for each scattered fragment"] : []);

    private IEnumerable<string> Names() =>
        Duplicates("story.anchors", Anchors.Select(anchor => anchor.Id))
            .Concat(Duplicates("story.fragments", Fragments.Select(fragment => fragment.Id)));

    private IEnumerable<string> References() =>
        Fragments.SelectMany(fragment => new[] { fragment.Anchor, fragment.Place }.OfType<string>()
            .Where(id => Anchors.All(anchor => anchor.Id != id))
            .Select(id => $"story.fragments {fragment.Id} names the anchor {id}, which story.anchors lacks"))
            .Concat(Anchors.Where(anchor => Fragments.All(fragment => fragment.Anchor != anchor.Id))
                .Select(anchor => $"story.anchors {anchor.Id} carries no fragment"));

    private static IEnumerable<string> Duplicates(string where, IEnumerable<string> ids) =>
        ids.GroupBy(id => id).Where(group => group.Count() > 1).Select(group => $"{where} lists {group.Key} twice");
}
