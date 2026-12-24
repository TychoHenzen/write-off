using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Geometry;

/// <summary>
/// Where a model shows: a transform from the model's own frame into the frame of the box it stands for, such as a
/// ship's part or a drop point, which takes the model's bounds into that box. Like all of <c>System.Numerics</c> it
/// multiplies row vectors. The box keeps its collision shape, so the model changes only how the box looks.
/// </summary>
public static class ModelFit
{
    private static readonly int[] Axes = [0, 1, 2];

    /// <summary>
    /// A frame is a beam, so its model lies along the beam and stretches to fill it. Any other part's model stands
    /// upright at its own proportions on the floor of the part's box.
    /// </summary>
    public static Matrix4x4 Into(Part part, Box model) => part.Kind == PartKind.Frame
        ? Lengthwise(model, part.Shape.Bounds())
        : Upright(model, part.Shape.Bounds());

    /// <summary>
    /// Keeps the model's Y axis up and its proportions. It turns a quarter turn about Y when that lets it grow
    /// larger, then grows until it meets the box, centred across the box and resting on its floor.
    /// </summary>
    public static Matrix4x4 Upright(Box model, Box part)
    {
        Require(model);
        var straight = Growth(model.Size, part.Size);
        var turned = Growth(new Vector3(model.Size.Z, model.Size.Y, model.Size.X), part.Size);
        return Standing(model, part, turned > straight ? Matrix4x4.CreateRotationY(MathF.PI / 2) : Matrix4x4.Identity);
    }

    /// <summary>
    /// Keeps the model's Y axis up and its proportions, turns it by <paramref name="turn"/>, a whole number of quarter
    /// turns about Y, then grows it until it meets the box, centred across the box and resting on its floor.
    /// </summary>
    internal static Matrix4x4 Standing(Box model, Box part, Matrix4x4 turn)
    {
        Require(model);
        var size = Vector3.Abs(Vector3.TransformNormal(model.Size, turn));
        var growth = Growth(size, part.Size);
        var floor = part.Center - (Vector3.UnitY * ((part.Size.Y - (size.Y * growth)) / 2));
        return Matrix4x4.CreateTranslation(-model.Center) * turn * Matrix4x4.CreateScale(growth) *
            Matrix4x4.CreateTranslation(floor);
    }

    /// <summary>
    /// Lays the model's longest axis along the box's longest, its middle along the middle and its shortest along the
    /// shortest, and stretches each to fill the box. When that would mirror the model, its shortest axis is flipped
    /// instead, so the model is never turned inside out.
    /// </summary>
    public static Matrix4x4 Lengthwise(Box model, Box part)
    {
        Require(model);
        var from = Ranked(model.Size);
        var to = Ranked(part.Size);
        var linear = Matrix4x4.CreateScale(0, 0, 0);
        foreach (var rank in Axes)
        {
            linear[from[rank], to[rank]] = part.Size[to[rank]] / model.Size[from[rank]];
        }

        var last = Axes.Length - 1;
        linear[from[last], to[last]] *= MathF.Sign(linear.GetDeterminant());
        return Matrix4x4.CreateTranslation(-model.Center) * linear * Matrix4x4.CreateTranslation(part.Center);
    }

    /// <summary>
    /// Stretches the model axis for axis to fill the box: its X along the box's X, its Y along Y and its Z along Z,
    /// whatever the box's proportions, so a model made to lie across the box never turns on its side.
    /// </summary>
    public static Matrix4x4 Stretched(Box model, Box part)
    {
        Require(model);
        return Matrix4x4.CreateTranslation(-model.Center) * Matrix4x4.CreateScale(part.Size / model.Size) *
            Matrix4x4.CreateTranslation(part.Center);
    }

    // How much the model can grow, unturned, before it meets the box on some axis.
    private static float Growth(Vector3 model, Vector3 part) =>
        MathF.Min(part.X / model.X, MathF.Min(part.Y / model.Y, part.Z / model.Z));

    // The axes from longest to shortest. A tie keeps X before Y before Z.
    private static int[] Ranked(Vector3 size) => [.. Axes.OrderByDescending(axis => size[axis])];

    private static void Require(Box model)
    {
        if (model.Size.X <= 0 || model.Size.Y <= 0 || model.Size.Z <= 0)
        {
            throw new ArgumentException($"A model needs some size on each axis, not {model.Size}.", nameof(model));
        }
    }
}
