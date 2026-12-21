using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;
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
    private readonly List<WreckBody> _bodies = [];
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

    /// <summary>The body of each wreck, in the same order.</summary>
    public IReadOnlyList<WreckBody> Bodies => _bodies;

    /// <summary>Where each wreck's middle is now, in the world, for a wreck drifts and tumbles.</summary>
    public IReadOnlyList<Vector3> Middles => [.. _bodies.Select(body => body.Middle)];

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
        AddChild(GrainBodies.Of(grains));
        var rules = new WreckRules(
            DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile),
            DataFiles.Load<ScanTunables>("scanning.json").Hazards,
            DataFiles.Load<TowTunables>("towing.json"));
        var wrecker = new Wrecker(rules, Art, DataFiles.Load<FieldTunables>("field.json"));
        foreach (var spot in _layout.Wrecks)
        {
            var (wreck, body) = wrecker.Build(spot);
            _wrecks.Add(wreck);
            _bodies.Add(body);
            AddChild(body);
        }
    }

    /// <summary>
    /// Takes <paramref name="body"/> and its wreck out of the ring, because the jaws hold it now. The body stays in
    /// the scene for the jaws to draw in, and they free it.
    /// </summary>
    public void Take(WreckBody body)
    {
        var number = _bodies.IndexOf(body);
        _wrecks.RemoveAt(number);
        _bodies.RemoveAt(number);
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
