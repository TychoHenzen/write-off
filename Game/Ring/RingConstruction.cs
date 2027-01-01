using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>Builds exact debris and wrecks progressively, then registers only complete and active bodies.</summary>
internal sealed class RingConstruction
{
    private const float ApproachMargin = 200;
    private readonly RingField _ring;
    private readonly RingLayout _layout;
    private readonly Wrecker _wrecker;
    private readonly IReadOnlyList<WreckSpot> _worldSpots;
    private readonly IReadOnlyList<WreckSpot> _original;
    private readonly RingFrameBudget _budget;

    public RingConstruction(RingField ring, bool restoring)
    {
        _ring = ring;
        _layout = DataFiles.Load<RingLayout>("ring.json");
        _wrecker = Wrecker.Loaded(ring.Art, ring.GetParent<BreakingBay>().Berth.Yard);
        _worldSpots = _wrecker.World.Spots;
        _original = _layout.Wrecks.Concat(_worldSpots).ToList();
        // During a disabled save restore, use more of each frame; live flight retains its 4 ms budget.
        var loading = restoring && ring.GetParent<BreakingBay>().ProcessMode == Node.ProcessModeEnum.Disabled;
        _budget = loading ? new RingFrameBudget(ring, 12) : new RingFrameBudget(ring);
        var furthest = _original.Max(spot => spot.Position.Length());
        // Leave a margin outside the debris diagonal and authored wreck positions, including whole hauler hulls.
        ApproachRadius = Math.Max(furthest, _layout.Debris.Band.Length() / 2) + ApproachMargin;
    }

    public Vector3 Origin => _layout.Origin.ToGodot();
    public int NextSeed => _original.Max(spot => spot.Seed) + 1;
    public float ApproachRadius { get; }
    public RingWreck Fresh(int seed) => _wrecker.Build(_layout.Wrecks[0] with { Seed = seed });

    public async Task Build(IReadOnlyList<int>? savedSeeds, Action<WreckBody, int>? restore)
    {
        await BuildGrains();
        var spots = savedSeeds is null
            ? _original : savedSeeds.Select(seed => _layout.Wrecks[0] with { Seed = seed }).ToList();
        for (var index = 0; index < spots.Count; index++)
        {
            var ready = await _wrecker.BuildAsync(spots[index], _ring, _budget);
            var body = _ring.Add(ready);
            restore?.Invoke(body, index);
            body.ProcessMode = Node.ProcessModeEnum.Inherit;
            await _budget.Checkpoint();
        }
    }

    private async Task BuildGrains()
    {
        var grains = await Task.Run(() => _layout.Grains(_worldSpots));
        await _budget.Checkpoint();
        _ring.AddChild(await GrainScatter.Of(
            [.. grains.Where(grain => grain.Kind == GrainKind.Rock)], _ring.Rock, _budget));
        _ring.AddChild(await GrainScatter.Of(
            [.. grains.Where(grain => grain.Kind == GrainKind.Ice)], _ring.Ice, _budget));
        await GrainBodies.AddTo(_ring, grains, _budget);
    }
}
