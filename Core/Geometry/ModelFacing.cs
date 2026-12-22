using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Geometry;

/// <summary>
/// Where the model of a thing with a front shows, such as a locker or a galley counter, whose front looks along the
/// model's own +Z axis: standing as <see cref="ModelFit.Upright"/> stands it, but turned so its front faces the ship's
/// middle line, the way a thing set against a side wall faces into its room.
/// </summary>
public static class ModelFacing
{
    // ASSUMPTION: a thing to one side of the middle line stands against that side's wall, because every room kit sets
    // the things that have a front against a side wall.
    /// <summary>
    /// The transform from the model's frame into <paramref name="part"/>'s box, with the model's front toward the
    /// middle line, or as <see cref="ModelFit.Upright"/> places it when the part stands on that line.
    /// </summary>
    public static Matrix4x4 Into(Part part, Box model)
    {
        var box = part.Shape.Bounds();
        var side = MathF.Sign(box.Center.X);
        return side == 0
            ? ModelFit.Upright(model, box)
            : ModelFit.Standing(model, box, Matrix4x4.CreateRotationY(-side * MathF.PI / 2));
    }

    // ASSUMPTION: the ship's bow lies toward -Z, because a room's Fore is its smaller Z and the bridge's main console
    // stands fore of its chairs in every kit, so a chair turned to the bow faces that console.
    /// <summary>
    /// The transform from the model's frame into <paramref name="part"/>'s box, with the model's front, along its
    /// +Z axis, toward the ship's bow (-Z): a chair facing the console ahead of it, or a terminal whose screen faces
    /// the way its records are shown.
    /// </summary>
    public static Matrix4x4 Fore(Part part, Box model) =>
        ModelFit.Standing(model, part.Shape.Bounds(), Matrix4x4.CreateRotationY(MathF.PI));
}
