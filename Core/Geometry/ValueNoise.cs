using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// Smooth noise in space: a random value at every whole-numbered point, blended smoothly between them.
/// </summary>
public static class ValueNoise
{
    // Large odd numbers that spread neighbouring lattice points far apart before the bits are mixed.
    private const uint SpreadX = 73856093;
    private const uint SpreadY = 19349663;
    private const uint SpreadZ = 83492791;
    private const uint SpreadSeed = 2654435761;
    private const uint Mix = 0x5bd1e995;
    private const int FirstShift = 13;
    private const int SecondShift = 15;

    private static readonly Vector3[] Corners =
    [
        new(0, 0, 0), new(1, 0, 0), new(0, 1, 0), new(1, 1, 0),
        new(0, 0, 1), new(1, 0, 1), new(0, 1, 1), new(1, 1, 1),
    ];

    /// <summary>
    /// The noise at <paramref name="point"/>, between -1 and 1. The same point and seed always give the same value,
    /// and points a small step apart give values a small step apart.
    /// </summary>
    public static float At(Vector3 point, int seed)
    {
        var cell = new Vector3(MathF.Floor(point.X), MathF.Floor(point.Y), MathF.Floor(point.Z));
        var along = Smooth(point - cell);
        return Corners.Sum(corner => Weight(corner, along) * ValueAt(cell + corner, seed));
    }

    // The smoothstep curve, which makes the blend's slope zero at each lattice point so no creases show.
    private static Vector3 Smooth(Vector3 along) => along * along * (new Vector3(3) - (2 * along));

    private static float Weight(Vector3 corner, Vector3 along)
    {
        var toward = (corner * along) + ((Vector3.One - corner) * (Vector3.One - along));
        return toward.X * toward.Y * toward.Z;
    }

    private static float ValueAt(Vector3 lattice, int seed)
    {
        var bits = unchecked(
            ((uint)(int)lattice.X * SpreadX) ^ ((uint)(int)lattice.Y * SpreadY)
            ^ ((uint)(int)lattice.Z * SpreadZ) ^ ((uint)seed * SpreadSeed));
        bits ^= bits >> FirstShift;
        bits = unchecked(bits * Mix);
        bits ^= bits >> SecondShift;
        return (2 * (bits / (float)uint.MaxValue)) - 1;
    }
}
