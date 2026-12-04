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
/// The jaws: a cluster of tractor beam emitters round the work area, standing where the beams file says. Each
/// emitter's beam holds the clamp point. Each physics frame the beams push the awake loose pieces that nothing else
/// moves back toward the work area, and a tow beam runs from the nearest emitter to each piece outside it.
/// </summary>
public partial class TractorBeams : Node3D
{
    private readonly List<Node3D> _emitters = [];
    private BeamTunables? _beams;
    private Box _workArea;
    private TowBeams _tows = null!;

    /// <summary>
    /// One emitter: a mount whose Mount node is a post one metre long down from the head, a Foot node at the post's
    /// foot, a Head node that turns its Y axis toward the clamp point, and the Beam, a beam mesh.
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
    /// Stands each emitter of <paramref name="beams"/> at <paramref name="site"/>, then pushes from the next frame.
    /// </summary>
    public void Build(BeamTunables beams, BeamSite site)
    {
        _beams = beams;
        _workArea = beams.WorkArea(site.Wreck);
        var holds = beams.HoldPoints(site.Clamp);
        for (var index = 0; index < holds.Count; index++)
        {
            _emitters.Add(Stand(beams.Emitters[index].ToGodot(), holds[index].ToGodot(), site.Floor));
        }

        _tows = new TowBeams(this, TowBeam);
        SetPhysicsProcess(true);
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

    // The emitter's head at head, its beam running to hold, and its mount reaching down to the floor.
    private Node3D Stand(Vector3 head, Vector3 hold, float floor)
    {
        var emitter = Emitter.Instantiate<Node3D>();
        emitter.Name = $"Emitter{_emitters.Count + 1}";
        emitter.Position = head;
        AddChild(emitter);
        emitter.GetNode<Node3D>("Mount").Scale = new Vector3(1, head.Y - floor, 1);
        emitter.GetNode<Node3D>("Foot").Position = new Vector3(0, floor - head.Y, 0);
        emitter.GetNode<Node3D>("Head").Basis = BeamLines.Along(hold - head);
        BeamLines.Run(emitter.GetNode<GeometryInstance3D>("Beam"), Vector3.Zero, hold - head);
        return emitter;
    }
}
