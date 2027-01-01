using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>The shuttle's field of drifting haulers and debris.</summary>
public partial class RingField : Node3D
{
    private readonly List<Wreck> _wrecks = [];
    private readonly List<WreckBody> _bodies = [];
    private RingConstruction? _construction;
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
        if (_construction is not null)
        {
            return;
        }

        _construction = new RingConstruction(this, savedSeeds is null
            ? new RingFrameBudget(this) : RingFrameBudget.ForRestore(this));
        Position = _construction.Origin;
        NextSeed = _construction.NextSeed;
        await _construction.Build(savedSeeds, restore);
    }
    /// <summary>Limits only inbound travel outside the ring until all its wreck physics are ready.</summary>
    public Vector3 LimitApproach(Vector3 position, Vector3 velocity, double delta)
    {
        if (IsBuilt || _construction is null || delta <= 0)
        {
            return velocity;
        }

        var offset = position - GlobalPosition;
        var allowed = Mathf.Max(0, (offset.Length() - _construction.ApproachRadius) / (float)delta);
        return RingApproachLimit.Constrain(offset, velocity, allowed);
    }

    /// <summary>Sets the hauler of <paramref name="seed"/> adrift where the ring file's first wreck lies.</summary>
    public WreckBody AddFresh(int seed) => Add(_construction!.Fresh(seed));

    /// <summary>Takes <paramref name="body"/> out of the ring for the jaws, which draw it in and free it.</summary>
    public void Take(WreckBody body)
    {
        var number = _bodies.IndexOf(body);
        _wrecks.RemoveAt(number);
        _bodies.RemoveAt(number);
    }
    internal WreckBody Add(RingWreck ready)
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
