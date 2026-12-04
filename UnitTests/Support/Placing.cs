using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Builders and checks for placing models into parts' boxes.</summary>
internal static class Placing
{
    /// <summary>A part of no material whose box is <paramref name="size"/>, centred 4 m below the origin.</summary>
    public static Part Part(PartKind kind, Vector3 size) => new Part
    {
        Id = new PartId("part"),
        Kind = kind,
        Shape = Prism.FromBox(new Vector3(0, -4, 0), size),
        Composition = [],
    };

    /// <summary>The box the corners of <paramref name="model"/> land in, placed by <paramref name="fit"/>.</summary>
    public static Box Placed(Matrix4x4 fit, Box model)
    {
        var half = model.Size / 2;
        var corners = Enumerable.Range(0, 8)
            .Select(bits => new Vector3((bits & 1) == 0 ? -1 : 1, (bits & 2) == 0 ? -1 : 1, (bits & 4) == 0 ? -1 : 1))
            .Select(sign => Vector3.Transform(model.Center + (sign * half), fit))
            .ToList();
        var min = corners.Aggregate(Vector3.Min);
        var max = corners.Aggregate(Vector3.Max);
        return new Box((min + max) / 2, max - min);
    }

    public static void Near(Box expected, Box actual)
    {
        AssertVector.Near(expected.Center, actual.Center);
        AssertVector.Near(expected.Size, actual.Size);
    }
}
