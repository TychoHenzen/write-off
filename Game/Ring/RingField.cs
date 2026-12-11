using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>
/// The stretch of the ring's middle band the shuttle flies out to: grains of rock and ice around generated haulers
/// adrift. It is built the first time the shuttle launches, so a bay that never launches never pays for it.
/// </summary>
public partial class RingField : Node3D
{
    private readonly List<Wreck> _wrecks = [];
    private readonly List<Vector3> _middles = [];
    private RingLayout? _layout;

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

    /// <summary>Where each wreck's middle is, in the world.</summary>
    public IReadOnlyList<Vector3> Middles => _middles;

    /// <summary>Where a launched shuttle arrives, in the world.</summary>
    public Vector3 Arrival => ToGlobal(_layout!.Arrival.ToGodot());

    /// <summary>Builds the ring from the data files, unless it is built already.</summary>
    public void Build()
    {
        if (_layout is not null)
        {
            return;
        }

        _layout = DataFiles.Load<RingLayout>("ring.json");
        Position = _layout.Origin.ToGodot();
        var grains = _layout.Grains();
        AddChild(Scatter([.. grains.Where(grain => grain.Kind == GrainKind.Rock)], Rock));
        AddChild(Scatter([.. grains.Where(grain => grain.Kind == GrainKind.Ice)], Ice));
        var wrecker = new Wrecker(
            DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile),
            DataFiles.Load<ScanTunables>("scanning.json").Hazards,
            Art);
        foreach (var spot in _layout.Wrecks)
        {
            var (wreck, body) = wrecker.Build(spot);
            _wrecks.Add(wreck);
            AddChild(body);
            _middles.Add(ToGlobal(spot.Position.ToGodot()));
        }
    }

    private static MultiMeshInstance3D Scatter(IReadOnlyList<Grain> grains, Mesh mesh)
    {
        var many = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = mesh };
        many.InstanceCount = grains.Count;
        for (var number = 0; number < grains.Count; number++)
        {
            var grain = grains[number];
            var basis = new Basis(grain.Turn.ToGodot()) * Basis.FromScale(grain.Size.ToGodot());
            many.SetInstanceTransform(number, new Transform3D(basis, grain.Position.ToGodot()));
        }

        return new MultiMeshInstance3D { Multimesh = many };
    }
}
