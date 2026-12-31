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
    /// <summary>Whether the ring build task has finished successfully.</summary>
    public bool IsBuildComplete() => IsBuilt;
    /// <summary>How many wrecks have been registered so far.</summary>
    public int WreckCount() => _wrecks.Count;
    /// <summary>Where each wreck's middle is now, in the world, for a wreck drifts and tumbles.</summary>
    public IReadOnlyList<Vector3> Middles => [.. _bodies.Select(body => body.Middle)];
    /// <summary>Builds the ring from the data files, unless it is built already.</summary>
    public Task BuildAsync() => _buildTask ??= Build();

    private async Task Build()
    {
        if (_layout is not null)
        {
            return;
        }

        _layout = DataFiles.Load<RingLayout>("ring.json");
        Position = _layout.Origin.ToGodot();
        _wrecker = Wrecker.Loaded(Art, GetParent<BreakingBay>().Story.World.Seed);
        var grains = _layout.Grains(_wrecker.World.Spots);
        AddChild(GrainScatter.Of([.. grains.Where(grain => grain.Kind == GrainKind.Rock)], Rock));
        AddChild(GrainScatter.Of([.. grains.Where(grain => grain.Kind == GrainKind.Ice)], Ice));
        await GrainBodies.AddTo(this, grains);
        var spots = _layout.Wrecks.Concat(_wrecker.World.Spots).ToList();
        NextSeed = spots.Max(spot => spot.Seed) + 1;
        foreach (var spot in spots)
        {
            Add(spot);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }

    /// <summary>Sets the hauler of <paramref name="seed"/> adrift where the ring file's first wreck lies.</summary>
    public WreckBody AddFresh(int seed) => Add(_layout!.Wrecks[0] with { Seed = seed });

    /// <summary>Takes every wreck out of the ring.</summary>
    public void Clear()
    {
        Nodes.Discard([.. _bodies]);
        _bodies.Clear();
        _wrecks.Clear();
    }

    /// <summary>Takes <paramref name="body"/> out of the ring for the jaws, which draw it in and free it.</summary>
    public void Take(WreckBody body)
    {
        var number = _bodies.IndexOf(body);
        _wrecks.RemoveAt(number);
        _bodies.RemoveAt(number);
    }

    private WreckBody Add(WreckSpot spot)
    {
        var (wreck, body) = _wrecker.Build(spot);
        _wrecks.Add(wreck);
        _bodies.Add(body);
        AddChild(body);
        return body;
    }
}
