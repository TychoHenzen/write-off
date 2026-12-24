using WriteOff.Core.Generation;

namespace WriteOff.Core.Story;

/// <summary>
/// Places the story's fragments in a world. The anchor wrecks are fixed, and each must fit the fragments it carries.
/// Every other fragment goes into the first open wreck it fits, or into a new wreck whose ship is searched for from a
/// point the world seed picks, so another world seed gives another ship.
/// </summary>
public static class StoryPlacement
{
    /// <summary>The story of the world built from <paramref name="worldSeed"/>.</summary>
    /// <exception cref="InvalidDataException">An anchor wreck or a search finds no ship a fragment fits.</exception>
    public static StoryWorld Of(int worldSeed, StorySetting setting)
    {
        var anchors = setting.Story.Anchors.Select(anchor => Anchored(anchor, setting));
        var scatter = new Scatter(worldSeed, setting);
        foreach (var fragment in setting.Story.Scattered)
        {
            scatter.Place(fragment);
        }

        return new StoryWorld(setting.Story, [.. anchors, .. scatter.Hosts], worldSeed);
    }

    private static Host Anchored(AnchorWreck anchor, StorySetting setting)
    {
        var ship = ShipGenerator.Generate(anchor.Spot.Seed, setting.Generator);
        var held = setting.Story.Fragments.Where(fragment => fragment.Anchor == anchor.Id).ToList();
        var misfit = held.FirstOrDefault(fragment => !fragment.Needs.Fits(ship));
        return misfit is null
            ? new Host(anchor.Spot, ship, held, anchor.Id)
            : throw new InvalidDataException(
                $"story.json: the ship of anchor {anchor.Id} (seed {anchor.Spot.Seed}) misses fragment {misfit.Id}");
    }
}
