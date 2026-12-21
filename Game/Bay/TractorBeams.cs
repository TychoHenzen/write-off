using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The jaws: a cluster of tractor beam emitters held out from the rock on arms where the beams file says. Each
/// emitter's beam holds the clamp point. Each physics frame the beams push the awake loose pieces that nothing else
/// moves back toward the work area, and a tow beam runs from the nearest emitter to each piece outside it.
/// </summary>
public partial class TractorBeams : Node3D
{
    private List<Node3D> _emitters = [];
    private BeamTunables? _beams;
    private Box _workArea;
    private TowBeams _tows = null!;

    /// <summary>
    /// One emitter: a Mount node whose arm runs one metre down its Y axis from the head, stretched back to the foot,
    /// a Head node that turns its Y axis toward the clamp point, and the Beam, a beam mesh.
    /// </summary>
    [Export]
    public PackedScene Emitter { get; set; } = null!;

    /// <summary>The mesh of a tow beam, one metre long along Y.</summary>
    [Export]
    public Mesh TowBeam { get; set; } = null!;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public EvaPlayer Player { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    /// <summary>The emitters, in the beams file's order.</summary>
    public IReadOnlyList<Node3D> Emitters => _emitters;

    /// <summary>
    /// Stands each emitter of <paramref name="beams"/> at <paramref name="site"/>, in place of any built before, aims
    /// its beam at its hold point on the clamp point, and pushes from the next frame.
    /// </summary>
    public void Build(BeamTunables beams, BeamSite site)
    {
        Stand(beams, site.Clamp.Center.ToGodot());
        _workArea = beams.WorkArea(site.Wreck);
        foreach (var (emitter, hold) in _emitters.Zip(beams.HoldPoints(site.Clamp)))
        {
            EmitterNodes.Aim(emitter, hold.ToGodot());
        }

        SetPhysicsProcess(true);
    }

    /// <summary>Stands each emitter anew, aimed at <paramref name="rest"/> with its beam off.</summary>
    public void Stand(BeamTunables beams, Vector3 rest)
    {
        Nodes.Discard(GetChildren());
        _beams = beams;
        _emitters = EmitterNodes.Row(Emitter, beams.Emitters, rest);
        foreach (var emitter in _emitters)
        {
            AddChild(emitter);
        }

        _tows = new TowBeams(this, TowBeam);
    }

    public override void _Ready() => SetPhysicsProcess(_beams is not null);

    public override void _PhysicsProcess(double delta)
    {
        var inUse = PiecesInUse.Of(Drops, Player, Ship.Bodies);
        var outside = new List<Vector3>();
        foreach (var body in Ship.Bodies.Free.Awake.Where(body => !inUse.Contains(body)).ToList())
        {
            var motion = new PieceMotion(
                ToLocal(PieceBodies.CenterOf(body)).ToNumerics(),
                (GlobalBasis.Inverse() * body.LinearVelocity).ToNumerics());
            var push = _beams!.PushOn(_workArea, motion, (float)delta).ToGodot();
            body.ApplyCentralForce(GlobalBasis * push * body.Mass);
            if (!_workArea.Contains(motion.Center))
            {
                outside.Add(motion.Center.ToGodot());
            }
        }

        _tows.Show(outside, _emitters);
    }
}
