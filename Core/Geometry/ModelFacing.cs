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
    /// The transform from the model's frame into <paramref name="part"/>'s box, with the model's front where
    /// <see cref="Part.Front"/> says: toward the middle line, or as <see cref="ModelFit.Upright"/> places it when
    /// the part stands on that line, or else toward the stern, or away from the middle line.
    /// </summary>
    public static Matrix4x4 Into(Part part, Box model)
    {
        var box = part.Shape.Bounds();
        var side = MathF.Sign(box.Center.X);
        return part.Front switch
        {
            PartFront.Aft => ModelFit.Standing(model, box, Matrix4x4.Identity),
            PartFront.Outward when side != 0 => ModelFit.Standing(model, box, Quarter(side)),
            PartFront.Room when side != 0 => ModelFit.Standing(model, box, Quarter(-side)),
            _ => ModelFit.Upright(model, box),
        };
    }

    // A quarter turn about Y that sends the front (+Z) toward +X for a positive side and toward -X for a negative one.
    private static Matrix4x4 Quarter(int side) => Matrix4x4.CreateRotationY(side * MathF.PI / 2);

    // ASSUMPTION: the bow lies toward -Z, because a room's Fore is its smaller Z in every kit.
    /// <summary>
    /// The transform from the model's frame into <paramref name="part"/>'s box, with the model's front (+Z) toward
    /// the ship's bow (-Z), as a chair faces the console ahead of it.
    /// </summary>
    public static Matrix4x4 Fore(Part part, Box model) =>
        ModelFit.Standing(model, part.Shape.Bounds(), Matrix4x4.CreateRotationY(MathF.PI));
}
