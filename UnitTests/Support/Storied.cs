using WriteOff.Core.Ring;
using WriteOff.Core.Story;

namespace WriteOff.UnitTests.Support;

/// <summary>The story and the ring built from the shipped data files, and the worlds placed against them.</summary>
internal static class Storied
{
    public static readonly StoryTunables Story = DataFile.Load<StoryTunables>("story.json");

    public static readonly RingLayout Ring = DataFile.Load<RingLayout>("ring.json");

    /// <summary>The seeds the bay and the ring file's wrecks already use, which no scattered wreck takes.</summary>
    public static IReadOnlyList<int> Reserved { get; } =
        [.. new[] { Hauled.Tunables.Seed }.Concat(Ring.Wrecks.Select(wreck => wreck.Seed)).Distinct()];

    public static StorySetting Setting { get; } = new(Story, Hauled.Tunables, Reserved);

    /// <summary>The story of the world built from <paramref name="worldSeed"/>.</summary>
    public static StoryWorld World(int worldSeed) => StoryPlacement.Of(worldSeed, Setting);

    /// <summary>The fragment called <paramref name="id"/>.</summary>
    public static Fragment Fragment(string id) => Story.Fragments.Single(fragment => fragment.Id == id);

    /// <summary>The wreck of <paramref name="world"/> that holds the fragment called <paramref name="id"/>.</summary>
    public static Host HostOf(StoryWorld world, string id) =>
        world.Hosts.Single(host => host.Held.Any(held => held.Id == id));

    /// <summary>The worlds of seeds 1 to 200, each placed once however many tests read them.</summary>
    public static IReadOnlyList<StoryWorld> Worlds => AllWorlds.Value;

    private static readonly Lazy<IReadOnlyList<StoryWorld>> AllWorlds = new(() =>
        [.. Enumerable.Range(1, 200).Select(World)]);

    /// <summary>The setting with fragment <paramref name="id"/> asking <paramref name="needs"/> instead.</summary>
    public static StorySetting Asking(string id, FragmentNeeds needs)
    {
        var asked = Story.Fragments.Select(fragment => fragment.Id == id ? fragment with { Needs = needs } : fragment);
        return Setting with { Story = Story with { Fragments = [.. asked] } };
    }
}
