using System;
using System.Linq;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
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
        WorldOf(generator, FileSeed);

    /// <summary>The world seed <c>Data/story.json</c> names, which the checks and the capture build from.</summary>
    public static int FileSeed => DataFiles.Load<StoryTunables>("story.json").WorldSeed;

    /// <summary>
    /// Seeds the world of the game <paramref name="bay"/> starts, and returns <paramref name="yard"/>.
    /// ASSUMPTION: a bay that is the running scene is a new game, which draws its world seed, so each game hides
    /// the fragments in other wrecks. A bay inside a check or a capture keeps the file's seed, so they repeat.
    /// </summary>
    public static Shipyard Begin(BreakingBay bay, Shipyard yard, int? restoreSeed = null)
    {
        if (restoreSeed is { } seed)
        {
            yard.Reseed(seed);
            return yard;
        }

        if (bay.GetTree().CurrentScene == bay)
        {
            yard.Reseed(Random.Shared.Next(1, int.MaxValue));
        }

        return yard;
    }

    /// <summary>Builds the world of <paramref name="bay"/> again from <paramref name="worldSeed"/>.</summary>
    public static void Reseed(BreakingBay bay, int worldSeed)
    {
        bay.Berth.Yard.Reseed(worldSeed);
        bay.Story.Reset(bay.Berth.Yard.World);
    }

    /// <summary>The story of the world built from <paramref name="worldSeed"/>, a new game of that seed.</summary>
    public static StoryWorld WorldOf(GeneratorTunables generator, int worldSeed)
    {
        var story = DataFiles.Load<StoryTunables>("story.json");
        var ring = DataFiles.Load<RingLayout>("ring.json");
        var reserved = new[] { generator.Seed }.Concat(ring.Wrecks.Select(wreck => wreck.Seed)).ToList();
        return StoryPlacement.Of(worldSeed, new StorySetting(story, generator, reserved));
    }
}
