using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// What the crosshair is on: a ray from the camera, read back as a part of the ship and a point on it.
/// </summary>
public static class ToolAim
{
    /// <summary>Casts the crosshair ray of a steady hand: see <see cref="Cast(AimRay, float, Rid)"/>.</summary>
    public static Godot.Collections.Dictionary Cast(Camera3D camera, float reach, Rid suit) =>
        Cast(new AimRay(camera, System.Numerics.Vector2.Zero), reach, suit);

    /// <summary>
    /// Casts the crosshair ray <paramref name="reach"/> metres ahead along <paramref name="ray"/>, past the suit's own
    /// body and through the bay's invisible fence. The result is empty when the ray hits nothing solid.
    /// </summary>
    public static Godot.Collections.Dictionary Cast(AimRay ray, float reach, Rid suit)
    {
        var from = ray.Camera.GlobalPosition;
        var to = from + (ray.Ahead * reach);
        using var query = PhysicsRayQueryParameters3D.Create(from, to, PhysicsLayers.Solid, [suit]);
        return ray.Camera.GetWorld3D().DirectSpaceState.IntersectRay(query);
    }

    /// <summary>
    /// The part the ray hit, the point it hit and the view's <paramref name="right"/>, all in the ship's frame, or
    /// null when it hit nothing of <paramref name="ship"/>. A body's local frame is the ship's frame, so converting
    /// into the body's frame is all it takes.
    /// </summary>
    public static Aim? Of(ShipView ship, Godot.Collections.Dictionary hit, Vector3 right)
    {
        if (hit.Count == 0 || hit["collider"].AsGodotObject() is not CollisionObject3D body || body.GetParent() != ship)
        {
            return null;
        }

        var owner = (Node)body.ShapeOwnerGetOwner(body.ShapeFindOwner(hit["shape"].AsInt32()));
        var point = body.ToLocal(hit["position"].AsVector3());
        var across = body.GlobalBasis.Inverse() * right;
        return new Aim(new PartId(owner.Name), point.ToNumerics(), across.ToNumerics());
    }

    /// <summary>
    /// Where the grapple's ray met <paramref name="ship"/>, measured from <paramref name="eye"/>, or null when it hit
    /// nothing of the ship.
    /// </summary>
    public static GrappleTarget? HookOf(ShipView ship, Godot.Collections.Dictionary hit, Vector3 eye)
    {
        var aim = Of(ship, hit, Vector3.Right);
        return aim is null ? null : new GrappleTarget(aim.Part, aim.Point, eye.DistanceTo(hit["position"].AsVector3()));
    }
}
