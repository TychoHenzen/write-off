using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.UnitTests.Support;

/// <summary>How the bay's boxes and beams keep clear of one another.</summary>
internal static class Clearances
{
    /// <summary>
    /// The widest gap between the boxes along any one axis, negative when they overlap. The true distance between them
    /// is never less.
    /// </summary>
    public static float Gap(Box first, Box second)
    {
        var gaps = Vector3.Abs(first.Center - second.Center) - ((first.Size + second.Size) / 2);
        return MathF.Max(gaps.X, MathF.Max(gaps.Y, gaps.Z));
    }

    /// <summary>Whether the box holds any point of the line, tried every quarter of a metre or closer.</summary>
    public static bool Crosses(Box box, Vector3 from, Vector3 to)
    {
        var steps = (int)MathF.Ceiling(Vector3.Distance(from, to) * 4);
        return Enumerable.Range(0, steps + 1).Any(step => box.Contains(Vector3.Lerp(from, to, step / (float)steps)));
    }
}
