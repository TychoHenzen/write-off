using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// The choices a seed makes, each read from the noise at its own whole-numbered point, so one seed always makes the
/// same choice there and each point chooses apart from the others.
/// </summary>
internal static class SeedRoll
{
    /// <summary>A whole number from 0 up to, but not including, <paramref name="count"/>.</summary>
    public static int Below(int count, int seed, Vector3 at)
    {
        var share = (ValueNoise.At(at, seed) + 1) / 2;
        return Math.Min((int)(share * count), count - 1);
    }
}
