using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>The fragments the player has read, and so the places they have been told of.</summary>
public sealed class StoryLog(StoryTunables story)
{
    private readonly HashSet<string> _read = new(StringComparer.Ordinal);

    /// <summary>The fragments read so far, in the order of the story file.</summary>
    public IReadOnlyList<Fragment> Read => [.. story.Fragments.Where(fragment => _read.Contains(fragment.Id))];

    /// <summary>The anchor wrecks the fragments read so far name, in the order of the story file.</summary>
    public IReadOnlyList<AnchorWreck> Places =>
        [.. story.Anchors.Where(anchor => Read.Any(fragment => fragment.Place == anchor.Id))];

    /// <summary>The marked place within <paramref name="metres"/> of <paramref name="at"/>, if any.</summary>
    public AnchorWreck? PlaceNear(Vector3 at, float metres) =>
        Places.FirstOrDefault(place => Vector3.Distance(place.Spot.Position, at) <= metres);

    /// <summary>The marked place near <paramref name="at"/>, using its independently measured physical position.</summary>
    public AnchorWreck? PlaceNear(Vector3 at, float metres, IReadOnlyDictionary<int, Vector3> positions) =>
        Places.FirstOrDefault(place => IsNear(place, at, metres, positions));

    /// <summary>Notes that the player read <paramref name="ids"/>, and returns the fragments new to the log.</summary>
    public IReadOnlyList<Fragment> Reads(IEnumerable<string> ids) =>
        [.. story.Fragments.Where(fragment => ids.Contains(fragment.Id) && _read.Add(fragment.Id))];

    private static bool IsNear(AnchorWreck place, Vector3 at, float metres, IReadOnlyDictionary<int, Vector3> positions) =>
        positions.TryGetValue(place.Spot.Seed, out var position) && Vector3.Distance(position, at) <= metres;
}
