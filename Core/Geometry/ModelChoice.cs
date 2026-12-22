using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// Which of several models of one thing, drawn at different proportions, stands for a box. Crates differ in height, so
/// a tall crate wears the tall model rather than a short one pulled out of shape.
/// </summary>
public static class ModelChoice
{
    /// <summary>
    /// The index of the model that <see cref="ModelFit.Upright"/> would fill the most of <paramref name="part"/> with,
    /// so its proportions are the closest to the box's. The first of equals wins.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="models"/> is empty.</exception>
    public static int Best(IReadOnlyList<Box> models, Box part)
    {
        if (models.Count == 0)
        {
            throw new ArgumentException("There is no model to choose from.", nameof(models));
        }

        var best = 0;
        for (var at = 1; at < models.Count; at++)
        {
            best = Fill(models[at], part) > Fill(models[best], part) ? at : best;
        }

        return best;
    }

    // The volume of the model once Upright has grown it, as a share of the box's volume.
    private static float Fill(Box model, Box part)
    {
        var fit = ModelFit.Upright(model, part);
        var grown = Vector3.Abs(Vector3.TransformNormal(model.Size, fit));
        return grown.X * grown.Y * grown.Z / (part.Size.X * part.Size.Y * part.Size.Z);
    }
}
