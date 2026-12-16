using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>The rigid bodies of the components the strip bench leaves behind.</summary>
public static class ComponentBodies
{
    /// <summary>
    /// Takes away the body of the stripped part, and gives each of its components a body of its own where that one
    /// was, moving as it moved.
    /// </summary>
    public static void Replace(ShipBodies bodies, Stripped stripped, PartLooks looks)
    {
        var whole = bodies.Of(stripped.Part);
        var before = PieceBodies.StateOf(whole);
        foreach (var component in stripped.Components)
        {
            var part = stripped.Graph.Part(component);
            var body = PieceBodies.Create(whole);
            whole.GetParent().AddChild(body);
            PartNodes.Add(body, part, looks.For(part));
            bodies.Put(component, body);
            bodies.Settle(body, stripped.Graph.PieceOf(component), before);
        }

        bodies.Discard(new HashSet<CollisionObject3D> { whole });
    }

    /// <summary>
    /// Moves the components <paramref name="bench"/> just left, together, so each one's centre of mass is in its box,
    /// which is in the local frame of <paramref name="frame"/>. A part resting by a face would leave some outside it.
    /// </summary>
    public static void MoveInto(StripBench bench, Node3D frame, IReadOnlyList<RigidBody3D> components)
    {
        var centers = components.Select(body => PieceBodies.CenterIn(frame, body).ToNumerics()).ToList();
        var shift = frame.GlobalBasis * bench.ShiftInto(centers).ToGodot();
        foreach (var body in components)
        {
            body.GlobalPosition += shift;
        }
    }
}
