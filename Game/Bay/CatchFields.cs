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
/// piece in until its centre of mass is in the box, where the survey counts it.
/// </summary>
public sealed class CatchFields
{
    private readonly List<Area3D> _fields = [];
    private readonly List<Box> _boxes = [];
    private readonly CatchField _catch;

    public CatchFields(CatchField catchField) => _catch = catchField;

    /// <summary>Makes the field of <paramref name="point"/>, for the caller to add to the drop points' node.</summary>
    public Area3D Add(DropPoint point)
    {
        var field = DropPointNodes.Field(point, _catch);
        _fields.Add(field);
        _boxes.Add(point.Box);
        return field;
    }

    /// <summary>Each free piece that touches a field, and so is being drawn in.</summary>
    public IEnumerable<RigidBody3D> Caught() =>
        _fields.SelectMany(field => field.GetOverlappingBodies()).OfType<RigidBody3D>();

    /// <summary>
    /// Pulls each piece in a field towards its box. The boxes are in the local frame of <paramref name="frame"/>.
    /// </summary>
    public void DrawIn(Node3D frame)
    {
        for (var index = 0; index < _fields.Count; index++)
        {
            DrawIn(frame, _fields[index], _boxes[index]);
        }
    }

    private void DrawIn(Node3D frame, Area3D field, Box box)
    {
        foreach (var body in field.GetOverlappingBodies().OfType<RigidBody3D>())
        {
            var pull = _catch.PullOn(box, PieceBodies.CenterIn(frame, body).ToNumerics()).ToGodot();
            if (pull != Vector3.Zero)
            {
                body.ApplyCentralForce(frame.GlobalBasis * pull * body.Mass);
            }
        }
    }
}
