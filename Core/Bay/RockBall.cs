using System.Globalization;
using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>
/// A lumpy ball of rock: a sphere whose surface rises and sinks by layers of noise, stretched along the axes of the
/// bay's frame, read from <c>Data/crater.json</c>.
/// </summary>
public sealed record RockBall
{
    // A ring needs three points to enclose anything.
    private const int LeastSegments = 3;

    /// <summary>The ball's centre, in metres in the bay's frame.</summary>
    public required Vector3 Center { get; init; }

    /// <summary>The sphere's radius before the lumps, in metres.</summary>
    public required float Radius { get; init; }

    /// <summary>Picks the lumps. Another seed gives other lumps of the same sizes.</summary>
    public required int Seed { get; init; }

    public required IReadOnlyList<NoiseLayer> Lumps { get; init; }

    /// <summary>
    /// How far the ball is stretched along each axis of the bay's frame, as a factor of its radius. The default,
    /// (1, 1, 1), leaves it round.
    /// </summary>
    public Vector3 Stretch { get; init; } = Vector3.One;

    /// <summary>The number of rings of points between the poles of the ball's mesh.</summary>
    public required int Rings { get; init; }

    /// <summary>The number of points around each ring of the ball's mesh.</summary>
    public required int Segments { get; init; }

    /// <summary>The furthest the surface can stand from the centre along each axis, in metres.</summary>
    internal Vector3 Reach => Stretch * (Radius + Rise);

    private float Rise => Lumps.Sum(layer => layer.Height);

    /// <summary>The ball's surface as a closed mesh, in the bay's frame.</summary>
    public IndexedMesh Mesh() => SphereGrid.Build(Rings, Segments, SurfaceAt);

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.radius", Radius)
            .Concat(TuningChecks.Positive($"{name}.stretch", Stretch))
            .Concat(Lumps.SelectMany((layer, index) => layer.Problems($"{name}.lumps[{index}]")))
            .Concat(AtLeast($"{name}.rings", Rings, 1))
            .Concat(AtLeast($"{name}.segments", Segments, LeastSegments))
            .Concat(Rise < Radius ? [] : [$"{name}.lumps are as tall as its radius, which turns the ball inside out"]);

    private static IEnumerable<string> AtLeast(string name, int value, int least) =>
        value >= least
            ? []
            : [string.Create(CultureInfo.InvariantCulture, $"{name} must be at least {least}, was {value}")];

    private Vector3 SurfaceAt(Vector3 direction)
    {
        var smooth = direction * Radius;
        var lift = Lumps.Select((layer, index) => layer.LiftAt(smooth, Seed + index)).Sum();
        return Center + (Stretch * direction * (Radius + lift));
    }
}
