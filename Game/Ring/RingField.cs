using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>The shuttle's field of drifting haulers and debris.</summary>
public partial class RingField : Node3D
{
    private readonly List<Wreck> _wrecks = [];
    private readonly List<WreckBody> _bodies = [];
    private RingLayout? _layout;
    private Wrecker _wrecker = null!;
    private Task? _buildTask;
    private float _approachRadius;
    // Margin outside the debris diagonal and authored wreck positions, including full hauler hulls.
    private const float ApproachMargin = 200;

    /// <summary>How the wrecks' parts are drawn, the same art as the bay's ship.</summary>
    [Export]
    public ShipArt Art { get; set; } = null!;
    /// <summary>The mesh, with its material, of a grain of rock one metre across.</summary>
    [Export]
    public Mesh Rock { get; set; } = null!;
    /// <summary>The mesh, with its material, of a grain of ice one metre across.</summary>
    [Export]
    public Mesh Ice { get; set; } = null!;
    /// <summary>The truths of each wreck, in the order of the ring file.</summary>
    public IReadOnlyList<Wreck> Wrecks => _wrecks;
    /// <summary>The body of each wreck, in the same order.</summary>
    public IReadOnlyList<WreckBody> Bodies => _bodies;
    /// <summary>The seed the next wreck the dump tug brings comes from. Set once the ring is built.</summary>
    public int NextSeed { get; set; }
    public bool IsBuilt => _buildTask?.IsCompletedSuccessfully == true;
    public bool IsBuilding => _buildTask is { IsCompleted: false };
    public bool IsBuildFailed => _buildTask is { IsFaulted: true };
    /// <summary>Where each wreck's middle is now, in the world, for a wreck drifts and tumbles.</summary>
    public IReadOnlyList<Vector3> Middles => [.. _bodies.Select(body => body.Middle)];
    /// <summary>Builds the ring from the data files, unless it is built already.</summary>
    public Task BuildAsync() => _buildTask ??= Build(null, null);

    /// <summary>Builds only the saved wrecks, avoiding a second generation of the original ring vessels.</summary>
    public Task RestoreAsync(IReadOnlyList<int> seeds, Action<WreckBody, int> restore)
    {
        if (_buildTask is not null)
        {
            throw new InvalidOperationException("Restoring a ring requires a fresh bay.");
        }

        return _buildTask = Build(seeds, restore);
    }

    private async Task Build(IReadOnlyList<int>? savedSeeds, Action<WreckBody, int>? restore)
    {
        if (_layout is not null)
        {
            return;
        }

        _layout = DataFiles.Load<RingLayout>("ring.json");
        Position = _layout.Origin.ToGodot();
        _wrecker = Wrecker.Loaded(Art, GetParent<BreakingBay>().Berth.Yard);
        var budget = new RingFrameBudget(this);
        var worldSpots = _wrecker.World.Spots;
        var furthest = _layout.Wrecks.Concat(worldSpots).Max(spot => spot.Position.Length());
        _approachRadius = Math.Max(furthest, _layout.Debris.Band.Length() / 2) + ApproachMargin;
        var layout = _layout;
        var grains = await Task.Run(() => layout.Grains(worldSpots));
        await budget.Checkpoint();
        AddChild(await GrainScatter.Of([.. grains.Where(grain => grain.Kind == GrainKind.Rock)], Rock, budget));
        AddChild(await GrainScatter.Of([.. grains.Where(grain => grain.Kind == GrainKind.Ice)], Ice, budget));
        await GrainBodies.AddTo(this, grains, budget);
        var original = layout.Wrecks.Concat(worldSpots).ToList();
        NextSeed = original.Max(spot => spot.Seed) + 1;
        var spots = savedSeeds is null ? original : savedSeeds.Select(seed => layout.Wrecks[0] with { Seed = seed }).ToList();
        for (var index = 0; index < spots.Count; index++)
        {
            var ready = await _wrecker.BuildAsync(spots[index], this, budget);
            var body = Add(ready);
            restore?.Invoke(body, index);
            body.ProcessMode = ProcessModeEnum.Inherit;
            await budget.Checkpoint();
        }
    }

    /// <summary>Allows free flight everywhere outside a conservative boundary until all wreck physics are ready.</summary>
    public Vector3 LimitApproach(Vector3 position, Vector3 velocity, double delta) =>
        IsBuilt || _approachRadius == 0 ? velocity
            : RingApproachLimit.Constrain(position - GlobalPosition, velocity, _approachRadius, delta);

    /// <summary>Sets the hauler of <paramref name="seed"/> adrift where the ring file's first wreck lies.</summary>
    public WreckBody AddFresh(int seed) => Add(_layout!.Wrecks[0] with { Seed = seed });


    /// <summary>Takes <paramref name="body"/> out of the ring for the jaws, which draw it in and free it.</summary>
    public void Take(WreckBody body)
    {
        var number = _bodies.IndexOf(body);
        _wrecks.RemoveAt(number);
        _bodies.RemoveAt(number);
    }

    private WreckBody Add(WreckSpot spot) => Add(_wrecker.Build(spot));

    private WreckBody Add(RingWreck ready)
    {
        var (wreck, body) = ready;
        _wrecks.Add(wreck);
        _bodies.Add(body);
        if (body.GetParent() is null)
        {
            AddChild(body);
        }

        return body;
    }
}
