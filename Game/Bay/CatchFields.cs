using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The drop points' catch fields. A field's own damping slows any piece that touches it; the pull here carries the
/// piece in, unless the grapple holds it, until its centre of mass is in the box, where the survey counts it. Each
/// field keeps the bodies that touch it from its enter and exit signals, so reading them costs nothing per frame. It
/// also notes which bodies entered or left a field since the survey last looked, for <see cref="TakeTouched"/>.
/// </summary>
public sealed class CatchFields
{
    private readonly List<Box> _boxes = [];
    private readonly List<HashSet<RigidBody3D>> _bodies = [];
    private readonly HashSet<RigidBody3D> _touched = [];
    private readonly CatchField _catch;

    public CatchFields(CatchField catchField) => _catch = catchField;

    /// <summary>Makes the field of <paramref name="point"/>, for the caller to add to the drop points' node.</summary>
    public Area3D Add(DropPoint point)
    {
        var field = DropPointNodes.Field(point, _catch);
        var bodies = new HashSet<RigidBody3D>();
        field.BodyEntered += body => Enter(bodies, body);
        field.BodyExited += body => Exit(bodies, body);
        _boxes.Add(point.Box);
        _bodies.Add(bodies);
        return field;
    }

    /// <summary>Each body that touches a field, and so is being drawn in, once even if it touches two.</summary>
    public IEnumerable<RigidBody3D> Caught() => _bodies.SelectMany(bodies => bodies).Distinct();

    /// <summary>Whether <paramref name="body"/> touches any field.</summary>
    public bool Catches(RigidBody3D body) => _bodies.Exists(bodies => bodies.Contains(body));

    /// <summary>
    /// The bodies that entered or left a field since the last call. Clears the record, so each is read once.
    /// </summary>
    public IReadOnlyList<RigidBody3D> TakeTouched()
    {
        var touched = _touched.ToList();
        _touched.Clear();
        return touched;
    }

    /// <summary>
    /// Pulls each awake piece in a field towards its box, but not <paramref name="held"/>, the body on the grapple, so
    /// the player can take it back out. The boxes are in the local frame of <paramref name="frame"/>.
    /// </summary>
    public void DrawIn(Node3D frame, IReadOnlySet<RigidBody3D> awake, CollisionObject3D? held)
    {
        for (var index = 0; index < _boxes.Count; index++)
        {
            DrawIn(frame, _boxes[index], _bodies[index].Where(body => body != held && awake.Contains(body)));
        }
    }

    // A push wakes a sleeping body, so pulling one would undo the piece budget, which stops pieces over its cap.
    // ASSUMPTION: the pull over the field's damping is far above the speed at which the engine lets a body sleep, so
    // a piece asleep in a field is in its box already, was stopped by the budget, or is held where it is.
    private void DrawIn(Node3D frame, Box box, IEnumerable<RigidBody3D> bodies)
    {
        foreach (var body in bodies)
        {
            var pull = _catch.PullOn(box, PieceBodies.CenterIn(frame, body).ToNumerics()).ToGodot();
            if (pull != Vector3.Zero)
            {
                body.ApplyCentralForce(frame.GlobalBasis * pull * body.Mass);
            }
        }
    }

    private void Enter(HashSet<RigidBody3D> bodies, Node3D body)
    {
        if (body is RigidBody3D rigid)
        {
            bodies.Add(rigid);
            _touched.Add(rigid);
        }
    }

    private void Exit(HashSet<RigidBody3D> bodies, Node3D body)
    {
        if (body is RigidBody3D rigid)
        {
            bodies.Remove(rigid);
            _touched.Add(rigid);
        }
    }
}
