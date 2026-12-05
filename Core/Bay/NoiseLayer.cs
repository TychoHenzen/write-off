using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>One size of lumps on a rock's surface, read from <c>Data/crater.json</c>.</summary>
public sealed record NoiseLayer
{
    /// <summary>The most the lumps rise above or sink below the smooth surface, in metres.</summary>
    public required float Height { get; init; }

    /// <summary>The distance between neighbouring lumps, in metres.</summary>
    public required float Spacing { get; init; }

    /// <summary>How far this layer raises the surface at <paramref name="point"/>, in metres.</summary>
    internal float LiftAt(Vector3 point, int seed) => Height * ValueNoise.At(point / Spacing, seed);

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.height", Height).Concat(TuningChecks.Positive($"{name}.spacing", Spacing));
}
