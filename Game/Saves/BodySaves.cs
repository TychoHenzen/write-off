using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Common;

namespace WriteOff.Game.Saves;

/// <summary>Where a body is and how it moves, taken for a save and given back from one.</summary>
public static class BodySaves
{
    public static SavedBody Of(RigidBody3D body) => Of(body.Transform, body.LinearVelocity, body.AngularVelocity) with
    {
        Asleep = body.Sleeping,
    };

    public static SavedBody Of(Transform3D place, Vector3 linear, Vector3 angular) => new()
    {
        Position = place.Origin.ToNumerics(),
        Rotation = place.Basis.GetRotationQuaternion().ToNumerics(),
        Linear = linear.ToNumerics(),
        Angular = angular.ToNumerics(),
        Asleep = false,
    };

    public static Transform3D Place(SavedBody saved) =>
        new(new Basis(saved.Rotation.ToGodot().Normalized()), saved.Position.ToGodot());

    /// <summary>Puts <paramref name="body"/> where <paramref name="saved"/> had it, moving as it moved.</summary>
    public static void Give(RigidBody3D body, SavedBody saved)
    {
        body.Transform = Place(saved);
        body.LinearVelocity = saved.Linear.ToGodot();
        body.AngularVelocity = saved.Angular.ToGodot();
    }
}
