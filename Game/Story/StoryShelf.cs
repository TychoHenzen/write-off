using System.Linq;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>Places the story's fragments in the world of the data files, for the bay and the ring alike.</summary>
public static class StoryShelf
{
    /// <summary>
    /// The story of the world <c>Data/story.json</c> names. The bay's own seed and the ring file's wrecks keep their
    /// ships, so no scattered wreck takes their seeds.
    /// </summary>
    public static StoryWorld WorldOf(GeneratorTunables generator) =>
        WorldOf(generator, DataFiles.Load<StoryTunables>("story.json").WorldSeed);

    /// <summary>The story of the world built from <paramref name="worldSeed"/>, a new game of that seed.</summary>
    public static StoryWorld WorldOf(GeneratorTunables generator, int worldSeed)
    {
        var story = DataFiles.Load<StoryTunables>("story.json");
        var ring = DataFiles.Load<RingLayout>("ring.json");
        var reserved = new[] { generator.Seed }.Concat(ring.Wrecks.Select(wreck => wreck.Seed)).ToList();
        return StoryPlacement.Of(worldSeed, new StorySetting(story, generator, reserved));
    }
}
