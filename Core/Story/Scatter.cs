using System.Numerics;
using WriteOff.Core.Generation;

namespace WriteOff.Core.Story;

/// <summary>The scattered wrecks of one world while its fragments are being placed.</summary>
internal sealed class Scatter(int world, StorySetting setting)
{
    // The row of noise points the search start reads, apart from every other seeded roll: the point (n, row, 0).
    private const int StartRow = 31;

    private readonly Dictionary<int, GeneratedShip> _built = [];
    private readonly HashSet<int> _taken = [.. setting.Reserved, .. setting.Story.Anchors.Select(a => a.Spot.Seed)];
    private readonly List<Wreck> _open = [];

    /// <summary>The wrecks opened so far, each at the next spot the story lists.</summary>
    public IReadOnlyList<Host> Hosts => [.. _open.Select(Hosted)];

    public void Place(Fragment fragment)
    {
        var room = _open.Where(wreck => wreck.Held.Count < setting.Story.PerWreck)
            .FirstOrDefault(wreck => fragment.Needs.Fits(_built[wreck.Seed]));
        var wreck = room ?? Open(fragment);
        wreck.Held.Add(fragment);
    }

    private Wreck Open(Fragment fragment)
    {
        var span = setting.Story.SeedSpan;
        var start = SeedRoll.Below(span, world, new Vector3(_open.Count, StartRow, 0));
        var seed = Enumerable.Range(0, span).Select(step => 1 + ((start + step) % span))
            .FirstOrDefault(candidate => !_taken.Contains(candidate) && fragment.Needs.Fits(Built(candidate)));
        if (seed == 0)
        {
            throw new InvalidDataException(
                $"story.json: no ship of seeds 1 to {span} fits fragment {fragment.Id}, apart from the taken ones");
        }

        _taken.Add(seed);
        _open.Add(new Wreck(seed));
        return _open[^1];
    }

    private GeneratedShip Built(int seed)
    {
        if (!_built.TryGetValue(seed, out var ship))
        {
            ship = ShipGenerator.Generate(seed, setting.Generator);
            _built[seed] = ship;
        }

        return ship;
    }

    private Host Hosted(Wreck wreck, int index) =>
        new(setting.Story.HostSpots[index].Of(wreck.Seed), _built[wreck.Seed], wreck.Held);

    private sealed class Wreck(int seed)
    {
        public int Seed { get; } = seed;

        public List<Fragment> Held { get; } = [];
    }
}
