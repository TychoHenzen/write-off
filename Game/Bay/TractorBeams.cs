using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The cluster of tractor beams round the work area. Each node under it is one emitter, and the emitter's Beam node is
/// its beam, drawn with a mesh one metre long along Y. Each physics frame the beams push the awake loose pieces that no
/// drop point's field has caught, with the point they aim at as the centre.
/// </summary>
public partial class TractorBeams : Node3D
{
    private Vector3 _centre;
    private TractorPush _push = null!;
    private FreePieces _pieces = null!;
    private DropPoints _drops = null!;

    public IReadOnlyList<Node3D> Emitters => GetChildren().OfType<Node3D>().ToList();

    /// <summary>Runs each emitter's beam from the emitter to <paramref name="target"/>, in the world frame.</summary>
    public void Aim(Vector3 target)
    {
        _centre = target;
        foreach (var emitter in Emitters)
        {
            Stretch(emitter.GetNode<Node3D>("Beam"), emitter.ToLocal(target));
        }
    }

    /// <summary>
    /// Sets the push the beams give, the loose <paramref name="pieces"/> they give it to, and the
    /// <paramref name="drops"/> whose fields take pieces out of their reach.
    /// </summary>
    public void PushLoose(TractorPush push, FreePieces pieces, DropPoints drops)
    {
        _push = push;
        _pieces = pieces;
        _drops = drops;
    }

    public override void _PhysicsProcess(double delta)
    {
        var centre = _centre.ToNumerics();
        foreach (var body in TractorPush.InReach(_pieces.Awake, _drops.Caught()))
        {
            var position = PieceBodies.CenterOf(body).ToNumerics();
            var push = _push.PushOn(centre, position, body.LinearVelocity.ToNumerics());
            body.ApplyCentralForce(push.ToGodot() * body.Mass);
        }
    }

    // Stretches the beam's Y axis to the length of the line to its end, then turns that axis onto the line.
    private static void Stretch(Node3D beam, Vector3 end)
    {
        var turn = new Basis(new Quaternion(Vector3.Up, end.Normalized()));
        beam.Transform = new Transform3D(turn * Basis.FromScale(new Vector3(1, end.Length(), 1)), end / 2);
    }
}
